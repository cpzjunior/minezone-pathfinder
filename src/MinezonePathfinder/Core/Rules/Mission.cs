using System.Collections.Generic;
using System.Linq;
using MinezonePathfinder.Core.Board;
using MinezonePathfinder.Core.Events;

namespace MinezonePathfinder.Core.Rules;

/// <summary>
/// One attempt at a mission: the state of the board and the rules that change it. It is turn
/// based: nothing happens between two calls of <see cref="Execute"/>. Everything the rest of the
/// game needs to know is published as events.
/// </summary>
public sealed class Mission : IMissionView
{
    private readonly MissionMap _map;
    private readonly Minefield _field;
    private readonly IEventBus _events;
    private readonly bool[] _mines;
    private readonly bool[] _open;
    private readonly bool[] _foundMines;
    private readonly bool[] _craters;
    private readonly bool[] _cracked;
    private readonly bool[] _flags;
    private readonly bool[] _suppliesTaken;
    private readonly List<Cell> _checkpoints;
    private readonly Cell[] _goalOnly;

    /// <summary>Starts a mission. The first squares are open before the player acts.</summary>
    /// <param name="map">Field and rules.</param>
    /// <param name="events">Where to publish what happens.</param>
    public Mission(MissionMap map, IEventBus events)
    {
        _map = map;
        _field = map.Field;
        _events = events;
        var count = Size.Count;
        _mines = Size.All().Select(_field.HasMine).ToArray();
        _open = new bool[count];
        _foundMines = new bool[count];
        _craters = new bool[count];
        _cracked = new bool[count];
        _flags = new bool[count];
        _suppliesTaken = new bool[count];
        _checkpoints = _field.Checkpoints.ToList();
        _goalOnly = new[] { _field.Goal };
        Operator = _field.Start;
        ScansLeft = map.Rules.Scans;
        ArmorLeft = map.Rules.Armor;
        Open(new[] { Operator });
    }

    /// <inheritdoc />
    public MissionRules Rules => _map.Rules;

    /// <inheritdoc />
    public GridSize Size => _field.Size;

    /// <inheritdoc />
    public Cell Operator { get; private set; }

    /// <inheritdoc />
    public int ScansLeft { get; private set; }

    /// <summary>Explosions the operator still survives.</summary>
    public int ArmorLeft { get; private set; }

    /// <summary>Steps taken.</summary>
    public int Steps { get; private set; }

    /// <summary>Scanner charges used.</summary>
    public int ScansUsed { get; private set; }

    /// <summary>Explosions absorbed by the armor.</summary>
    public int Hits { get; private set; }

    /// <inheritdoc />
    public MissionPhase Phase { get; private set; } = MissionPhase.Active;

    /// <summary>Final numbers, once the mission is over.</summary>
    public MissionResult? Result { get; private set; }

    /// <inheritdoc />
    public int Revision { get; private set; }

    /// <summary>Field, star goals and seed.</summary>
    public MissionMap Map => _map;

    /// <inheritdoc />
    public IReadOnlyList<Cell> Targets => _checkpoints.Count > 0 ? _checkpoints : _goalOnly;

    /// <summary>Mines that have not exploded. The counter on screen subtracts the flags from it.</summary>
    public int LiveMines => _mines.Count(mine => mine);

    /// <summary>Squares marked as mines, by the scanner or by the player's flags.</summary>
    public int MarkedMines => Enumerable.Range(0, Size.Count).Count(i => _flags[i] || _foundMines[i]);

    /// <inheritdoc />
    public CellInfo At(Cell cell)
    {
        var index = Size.IndexOf(cell);
        var ground = _field.GroundAt(cell);
        if (ground == Ground.Ruin)
        {
            return new CellInfo(CellStatus.Ruin, -1, false, false, false, Landmark.None);
        }

        var landmark = _field.LandmarkAt(cell);
        if ((landmark == Landmark.Supply && _suppliesTaken[index]) || (landmark == Landmark.Checkpoint && !_checkpoints.Contains(cell)))
        {
            landmark = Landmark.None;
        }

        if (_craters[index])
        {
            return new CellInfo(CellStatus.Crater, -1, false, false, false, Landmark.None);
        }

        var status = _foundMines[index] ? CellStatus.Mine : _open[index] ? CellStatus.Open : CellStatus.Hidden;
        return new CellInfo(
            status,
            status == CellStatus.Open ? NumberAt(cell) : -1,
            ground == Ground.Unstable,
            _cracked[index],
            _flags[index],
            landmark);
    }

    /// <summary>
    /// True if a square still hides a live mine. Only answers after the end, when the screen shows
    /// the player where the mines were.
    /// </summary>
    /// <param name="cell">A square on the board.</param>
    public bool RevealMine(Cell cell) => Phase == MissionPhase.Over && _mines[Size.IndexOf(cell)];

    /// <summary>Tries to do what a controller asked for.</summary>
    /// <param name="command">The request.</param>
    /// <returns>True if it was allowed (and changed something).</returns>
    public bool Execute(MissionCommand command)
    {
        if (Phase == MissionPhase.Over || command.Kind == CommandKind.None)
        {
            return false;
        }

        return command.Kind switch
        {
            CommandKind.Move => Move(command.Target),
            CommandKind.Scan => Scan(command.Target),
            CommandKind.Flag => ToggleFlag(command.Target),
            _ => false,
        };
    }

    /// <summary>Debug only: ends the mission at once, through the same events as a real end.</summary>
    /// <param name="won">True to win.</param>
    public void ForceEnd(bool won)
    {
        if (Phase == MissionPhase.Active)
        {
            End(won ? EndCause.RouteOpened : EndCause.Explosion);
        }
    }

    private bool Move(Cell target)
    {
        if (!Size.Contains(target) || Operator.DirectionTo(target) is null)
        {
            return Refuse(target, RefusalReason.Blocked);
        }

        var info = At(target);
        if (info.Status is CellStatus.Ruin or CellStatus.Crater)
        {
            return Refuse(target, RefusalReason.Blocked);
        }

        if (info.Status == CellStatus.Mine)
        {
            return Refuse(target, RefusalReason.KnownMine);
        }

        if (info.Flagged)
        {
            return Refuse(target, RefusalReason.Flagged);
        }

        Steps++;
        var index = Size.IndexOf(target);
        if (_mines[index] || _cracked[index])
        {
            // The blast throws the operator back: the square becomes a crater, so nobody can
            // be standing on it.
            Explode(target, operatorTriggeredIt: true);
            CheckForDeadEnd();
            return true;
        }

        var from = Operator;
        Operator = target;
        _events.Publish(new OperatorMoved(from, target));

        if (info.Unstable)
        {
            _cracked[index] = true;
            Revision++;
            _events.Publish(new GroundCracked(target));
        }

        Open(new[] { target });
        CollectLandmark(target, info.Landmark);
        CheckForDeadEnd();
        return true;
    }

    private bool Scan(Cell target)
    {
        if (!Size.Contains(target))
        {
            return Refuse(target, RefusalReason.OutOfRange);
        }

        if (ScansLeft <= 0)
        {
            return Refuse(target, RefusalReason.NoScans);
        }

        if (Operator.KingDistance(target) > Rules.ScanRange)
        {
            return Refuse(target, RefusalReason.OutOfRange);
        }

        // Unstable ground can be scanned even when open: that is how to set it off from afar.
        var info = At(target);
        if (info.Status != CellStatus.Hidden && !info.Unstable)
        {
            return Refuse(target, RefusalReason.NothingToDo);
        }

        ScansLeft--;
        ScansUsed++;
        var index = Size.IndexOf(target);
        _events.Publish(new CellScanned(target, _mines[index]));

        if (info.Unstable)
        {
            Explode(target, operatorTriggeredIt: false);
            CheckForDeadEnd();
        }
        else if (_mines[index])
        {
            _foundMines[index] = true;
            _flags[index] = false;
            Revision++;
        }
        else
        {
            Open(new[] { target });
        }

        return true;
    }

    private bool ToggleFlag(Cell target)
    {
        if (!Size.Contains(target) || At(target).Status != CellStatus.Hidden)
        {
            return Refuse(target, RefusalReason.NothingToDo);
        }

        var index = Size.IndexOf(target);
        _flags[index] = !_flags[index];
        _events.Publish(new FlagChanged(target, _flags[index]));
        return true;
    }

    private void CollectLandmark(Cell cell, Landmark landmark)
    {
        switch (landmark)
        {
            case Landmark.Supply:
                _suppliesTaken[Size.IndexOf(cell)] = true;
                ScansLeft++;
                Revision++;
                _events.Publish(new SupplyCollected(cell, ScansLeft));
                break;
            case Landmark.Checkpoint:
                _checkpoints.Remove(cell);
                Revision++;
                _events.Publish(new CheckpointReached(cell, _checkpoints.Count));
                break;
            case Landmark.Goal when _checkpoints.Count == 0:
                End(EndCause.RouteOpened);
                break;
            case Landmark.Goal:
                _events.Publish(new CommandRefused(cell, RefusalReason.CheckpointsLeft));
                break;
        }
    }

    /// <summary>
    /// Opens squares and, as in Minesweeper, keeps opening around every 0: with no mine around,
    /// opening the neighbors by hand would only be busywork.
    /// </summary>
    private void Open(IEnumerable<Cell> cells)
    {
        var opened = new List<Cell>();
        var queue = new Queue<Cell>(cells);
        while (queue.Count > 0)
        {
            var cell = queue.Dequeue();
            var index = Size.IndexOf(cell);
            if (_open[index] || _mines[index] || _craters[index] || _field.GroundAt(cell) == Ground.Ruin)
            {
                continue;
            }

            _open[index] = true;
            _flags[index] = false;
            opened.Add(cell);
            if (NumberAt(cell) == 0)
            {
                foreach (var neighbor in Size.Around(cell))
                {
                    queue.Enqueue(neighbor);
                }
            }
        }

        if (opened.Count > 0)
        {
            Revision++;
            _events.Publish(new CellsOpened(opened));
        }
    }

    /// <summary>
    /// Detonates a square and everything explosive around it, wave by wave (a breadth-first
    /// search). Each blast reaches the eight squares around it.
    /// </summary>
    private void Explode(Cell origin, bool operatorTriggeredIt)
    {
        var blasts = new List<Blast>();
        var queue = new Queue<Blast>();
        queue.Enqueue(new Blast(origin, 0));
        _craters[Size.IndexOf(origin)] = true;
        while (queue.Count > 0)
        {
            var blast = queue.Dequeue();
            blasts.Add(blast);
            var index = Size.IndexOf(blast.Cell);
            _mines[index] = false;
            _foundMines[index] = false;
            _flags[index] = false;
            foreach (var neighbor in Size.Around(blast.Cell))
            {
                var next = Size.IndexOf(neighbor);
                var explosive = _mines[next] || _field.GroundAt(neighbor) == Ground.Unstable;
                if (explosive && !_craters[next])
                {
                    _craters[next] = true;
                    queue.Enqueue(new Blast(neighbor, blast.Wave + 1));
                }
            }
        }

        Revision++;
        _events.Publish(new ChainExploded(blasts));

        // Whatever had a mine around the blasts has exploded, so what is left there is safe.
        // Open squares may also have dropped to 0, which opens their neighbors.
        var cleared = blasts.SelectMany(blast => Size.Around(blast.Cell)).Distinct().ToArray();
        Open(cleared);
        Open(cleared.SelectMany(Size.Around).Distinct()
            .Where(cell => _open[Size.IndexOf(cell)] && NumberAt(cell) == 0)
            .SelectMany(Size.Around).Distinct());

        if (operatorTriggeredIt || blasts.Any(blast => blast.Cell.KingDistance(Operator) <= 1))
        {
            HitOperator();
        }
    }

    /// <summary>One chain hurts once, however many blasts were close.</summary>
    private void HitOperator()
    {
        if (ArmorLeft <= 0)
        {
            End(EndCause.Explosion);
            return;
        }

        ArmorLeft--;
        Hits++;
        _events.Publish(new OperatorHit(Operator, ArmorLeft));
    }

    /// <summary>Ends the mission when it can no longer be won, instead of letting the player wander.</summary>
    private void CheckForDeadEnd()
    {
        if (Phase == MissionPhase.Over)
        {
            return;
        }

        if (!RouteExists())
        {
            End(EndCause.NoRoute);
        }
        else if (Steps >= _map.StepLimit)
        {
            End(EndCause.OutOfRations);
        }
    }

    /// <summary>
    /// True if every target can still be reached. It looks at the real mines, but tells the player
    /// nothing: craters only take squares away, so once the answer is no it stays no.
    /// </summary>
    private bool RouteExists()
    {
        var reached = new HashSet<Cell> { Operator };
        var queue = new Queue<Cell>(reached);
        while (queue.Count > 0)
        {
            foreach (var next in Size.Beside(queue.Dequeue()))
            {
                var index = Size.IndexOf(next);
                var closed = _mines[index] || _craters[index] || _cracked[index] || _field.GroundAt(next) == Ground.Ruin;
                if (!closed && reached.Add(next))
                {
                    queue.Enqueue(next);
                }
            }
        }

        return _checkpoints.All(reached.Contains) && reached.Contains(_field.Goal);
    }

    private int NumberAt(Cell cell) => Size.Around(cell).Count(neighbor => _mines[Size.IndexOf(neighbor)]);

    private bool Refuse(Cell cell, RefusalReason reason)
    {
        _events.Publish(new CommandRefused(cell, reason));
        return false;
    }

    private void End(EndCause cause)
    {
        Phase = MissionPhase.Over;
        Result = new MissionResult(cause, Steps, _map.ParSteps, ScansUsed, _map.ParScans, Hits);
        _events.Publish(new MissionEnded(Result, Operator));
    }
}
