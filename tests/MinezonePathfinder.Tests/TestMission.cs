using System;
using System.Collections.Generic;
using MinezonePathfinder.Core.Board;
using MinezonePathfinder.Core.Events;
using MinezonePathfinder.Core.Rules;

namespace MinezonePathfinder.Tests;

/// <summary>A mission on a hand-drawn field (see <see cref="Minefield.Parse"/>), with helpers to play it.</summary>
internal sealed class TestMission
{
    public TestMission(MissionRules rules, params string[] rows)
        : this(rules, 0, rows)
    {
    }

    public TestMission(MissionRules rules, int solverSteps, params string[] rows)
    {
        Mission = new Mission(new MissionMap(Minefield.Parse(rows), rules, solverSteps, 1, 0), Events);
    }

    public EventBus Events { get; } = new();

    public Mission Mission { get; }

    /// <summary>Collects every event of a type from now on.</summary>
    public List<TEvent> Record<TEvent>()
    {
        var received = new List<TEvent>();
        Events.Subscribe<TEvent>(received.Add);
        return received;
    }

    /// <summary>Walks: U, D, L and R.</summary>
    public void Walk(string steps)
    {
        foreach (var step in steps)
        {
            var direction = step switch
            {
                'U' => Direction.Up,
                'D' => Direction.Down,
                'L' => Direction.Left,
                'R' => Direction.Right,
                _ => throw new ArgumentException($"Unknown step '{step}'."),
            };
            Mission.Execute(MissionCommand.Move(Mission.Operator.Step(direction)));
        }
    }

    public bool Scan(int x, int y) => Mission.Execute(MissionCommand.Scan(new Cell(x, y)));

    public bool Flag(int x, int y) => Mission.Execute(MissionCommand.Flag(new Cell(x, y)));

    public CellInfo At(int x, int y) => Mission.At(new Cell(x, y));
}
