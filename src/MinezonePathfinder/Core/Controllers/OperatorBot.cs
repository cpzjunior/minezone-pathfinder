using System;
using System.Collections.Generic;
using System.Linq;
using MinezonePathfinder.Core.Board;
using MinezonePathfinder.Core.Rules;

namespace MinezonePathfinder.Core.Controllers;

/// <summary>
/// The computer operator. It proves what it can (<see cref="Deduction"/>), walks to the target if
/// a proved route exists, and otherwise looks for information where it helps most: the square
/// with the smallest "steps to get there + steps from there to the target", with an extra cost for
/// using the scanner. It tests maps while they are generated and measures the balance.
/// </summary>
public sealed class OperatorBot : IMissionController
{
    /// <summary>Crossing unstable ground burns a bridge, so the bot prefers a small detour.</summary>
    private const int UnstableCost = 5;

    /// <summary>Added when a square does not seem to lead to the target: worth a look only as a last resort.</summary>
    private const int DeadEndCost = 1000;

    private readonly BotProfile _profile;
    private readonly Random _random;
    private readonly Queue<MissionCommand> _plan = new();
    private int _plannedRevision = -1;

    /// <summary>Creates a bot.</summary>
    /// <param name="profile">How well it plays.</param>
    /// <param name="random">Decides its mistakes; seeded, so a simulation can be repeated.</param>
    public OperatorBot(BotProfile profile, Random random)
    {
        _profile = profile;
        _random = random;
    }

    /// <inheritdoc />
    public MissionCommand NextCommand(IMissionView view, float deltaSeconds)
    {
        // A plan stays valid until the board shows something new.
        if (_plan.Count == 0 || _plannedRevision != view.Revision)
        {
            _plan.Clear();
            _plannedRevision = view.Revision;
            MakePlan(view);
        }

        return _plan.Count > 0 ? _plan.Dequeue() : MissionCommand.None;
    }

    private void MakePlan(IMissionView view)
    {
        var known = Deduction.From(view, _profile.ComparesNumbers);
        var walk = RouteMap.From(view.Size, view.Operator, cell => ProvedCost(view, known, cell));

        if (_profile.MistakeChance > 0 && _random.NextDouble() < _profile.MistakeChance && Frontier(view, known, walk).ToArray() is { Length: > 0 } slips)
        {
            Walk(walk, slips[_random.Next(slips.Length)]);
            return;
        }

        var target = view.Targets.Where(walk.Reaches).OrderBy(walk.CostTo).Select(cell => (Cell?)cell).FirstOrDefault();
        if (target is { } reachable)
        {
            Walk(walk, reachable);
            return;
        }

        LookForInformation(view, known, walk);
    }

    private void LookForInformation(IMissionView view, Deduction known, RouteMap walk)
    {
        // The hopeful distance: from each target back to every square, through anything not proved bad.
        var hopes = view.Targets.Select(target => RouteMap.From(view.Size, target, cell => HopefulCost(view, known, cell))).ToArray();
        int Hope(Cell cell) => Math.Min(DeadEndCost, hopes.Min(hope => hope.CostTo(cell)));

        var best = int.MaxValue;
        Action? choice = null;
        foreach (var cell in view.Size.All())
        {
            if (view.At(cell).Status == CellStatus.Hidden && known.IsSafe(cell) && walk.Reaches(cell))
            {
                var score = walk.CostTo(cell) + Hope(cell);
                if (score < best)
                {
                    best = score;
                    choice = () => Walk(walk, cell);
                }
            }
        }

        if (view.ScansLeft > 0)
        {
            foreach (var cell in Frontier(view, known, walk))
            {
                // Scans are made from the closest known square within range.
                var from = view.Size.Within(cell, view.Rules.ScanRange)
                    .Where(position => walk.Reaches(position) && view.At(position).Status == CellStatus.Open)
                    .OrderBy(walk.CostTo)
                    .Select(position => (Cell?)position)
                    .FirstOrDefault();
                if (from is not { } position)
                {
                    continue;
                }

                var score = walk.CostTo(position) + Hope(cell) + _profile.ScanCost;
                if (score < best)
                {
                    best = score;
                    choice = () =>
                    {
                        Walk(walk, position);
                        _plan.Enqueue(MissionCommand.Scan(cell));
                    };
                }
            }
        }

        if (choice is null && _profile.Guesses)
        {
            var guess = Frontier(view, known, walk).OrderBy(known.Risk).ThenBy(Hope).Select(cell => (Cell?)cell).FirstOrDefault();
            if (guess is { } cell)
            {
                choice = () => Walk(walk, cell);
            }
        }

        choice?.Invoke();
    }

    /// <summary>Unknown squares next to the area the bot can walk in.</summary>
    private static IEnumerable<Cell> Frontier(IMissionView view, Deduction known, RouteMap walk) =>
        view.Size.All().Where(cell => known.IsUnknown(cell) && view.Size.Beside(cell).Any(walk.Reaches));

    /// <summary>Queues the steps to a square. An unproved square is entered from its closest neighbor.</summary>
    private void Walk(RouteMap walk, Cell destination)
    {
        if (walk.Reaches(destination))
        {
            foreach (var step in walk.PathTo(destination))
            {
                _plan.Enqueue(MissionCommand.Move(step));
            }

            return;
        }

        var door = Cell.Directions.Select(destination.Step).Where(cell => walk.Contains(cell) && walk.Reaches(cell)).MinBy(walk.CostTo);
        Walk(walk, door);
        _plan.Enqueue(MissionCommand.Move(destination));
    }

    private static int? ProvedCost(IMissionView view, Deduction known, Cell cell)
    {
        var info = view.At(cell);
        if (!info.MayBeWalkable || !known.IsSafe(cell))
        {
            return null;
        }

        return info.Unstable ? UnstableCost : 1;
    }

    private static int? HopefulCost(IMissionView view, Deduction known, Cell cell)
    {
        var info = view.At(cell);
        if (!info.MayBeWalkable || known.IsMine(cell))
        {
            return null;
        }

        return info.Unstable ? UnstableCost : known.IsSafe(cell) ? 1 : 2;
    }
}
