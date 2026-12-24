using System;
using System.Collections.Generic;
using MinezonePathfinder.Core.Board;

namespace MinezonePathfinder.Core.Controllers;

/// <summary>
/// Cheapest way from one square to all others (Dijkstra's algorithm). One search answers every
/// "how far is it?" question of a turn, which is cheaper than one search per destination.
/// </summary>
public sealed class RouteMap
{
    /// <summary>Cost of a square that cannot be reached.</summary>
    public const int Unreachable = int.MaxValue / 4;

    private readonly GridSize _size;
    private readonly int[] _cost;
    private readonly Cell?[] _previous;

    private RouteMap(GridSize size)
    {
        _size = size;
        _cost = new int[size.Count];
        _previous = new Cell?[size.Count];
        Array.Fill(_cost, Unreachable);
    }

    /// <summary>Searches from a square.</summary>
    /// <param name="size">Board size.</param>
    /// <param name="from">Where to start.</param>
    /// <param name="enterCost">Cost of entering a square, or null if it is closed.</param>
    public static RouteMap From(GridSize size, Cell from, Func<Cell, int?> enterCost)
    {
        var map = new RouteMap(size);
        var queue = new PriorityQueue<Cell, int>();
        map._cost[size.IndexOf(from)] = 0;
        queue.Enqueue(from, 0);
        while (queue.TryDequeue(out var cell, out var cost))
        {
            if (cost > map._cost[size.IndexOf(cell)])
            {
                continue;
            }

            foreach (var next in size.Beside(cell))
            {
                if (enterCost(next) is not { } step)
                {
                    continue;
                }

                var index = size.IndexOf(next);
                if (cost + step < map._cost[index])
                {
                    map._cost[index] = cost + step;
                    map._previous[index] = cell;
                    queue.Enqueue(next, cost + step);
                }
            }
        }

        return map;
    }

    /// <summary>True if the square is on the board.</summary>
    /// <param name="cell">Square to check.</param>
    public bool Contains(Cell cell) => _size.Contains(cell);

    /// <summary>Cost to a square, or <see cref="Unreachable"/>.</summary>
    /// <param name="cell">Destination.</param>
    public int CostTo(Cell cell) => _cost[_size.IndexOf(cell)];

    /// <summary>True if there is a way to the square.</summary>
    /// <param name="cell">Destination.</param>
    public bool Reaches(Cell cell) => CostTo(cell) < Unreachable;

    /// <summary>The squares to walk through, without the first one; empty if there is no way.</summary>
    /// <param name="cell">Destination.</param>
    public IReadOnlyList<Cell> PathTo(Cell cell)
    {
        var path = new List<Cell>();
        if (!Reaches(cell))
        {
            return path;
        }

        Cell? current = cell;
        while (current is { } step && _previous[_size.IndexOf(step)] is not null)
        {
            path.Add(step);
            current = _previous[_size.IndexOf(step)];
        }

        path.Reverse();
        return path;
    }
}
