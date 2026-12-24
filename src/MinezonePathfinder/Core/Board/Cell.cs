using System;
using System.Collections.Generic;

namespace MinezonePathfinder.Core.Board;

/// <summary>The four directions the operator can walk in.</summary>
public enum Direction
{
    /// <summary>Toward the top of the screen (smaller Y).</summary>
    Up,

    /// <summary>Toward the bottom of the screen (larger Y).</summary>
    Down,

    /// <summary>Toward the left (smaller X).</summary>
    Left,

    /// <summary>Toward the right (larger X).</summary>
    Right,
}

/// <summary>Position of one square of the grid. (0, 0) is the top-left corner; Y grows downward.</summary>
/// <param name="X">Column.</param>
/// <param name="Y">Row.</param>
public readonly record struct Cell(int X, int Y)
{
    /// <summary>All directions, in a fixed order, so searches always give the same answer.</summary>
    public static readonly IReadOnlyList<Direction> Directions = new[] { Direction.Up, Direction.Down, Direction.Left, Direction.Right };

    /// <summary>The square next to this one in a direction (it may be outside the board).</summary>
    /// <param name="direction">Where to step.</param>
    public Cell Step(Direction direction) => direction switch
    {
        Direction.Up => new Cell(X, Y - 1),
        Direction.Down => new Cell(X, Y + 1),
        Direction.Left => new Cell(X - 1, Y),
        Direction.Right => new Cell(X + 1, Y),
        _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, "Unknown direction."),
    };

    /// <summary>
    /// Distance counted like a chess king: diagonals cost 1. Numbers and blasts reach the
    /// squares at distance 1, and the scanner range uses the same measure.
    /// </summary>
    /// <param name="other">The other square.</param>
    public int KingDistance(Cell other) => Math.Max(Math.Abs(X - other.X), Math.Abs(Y - other.Y));

    /// <summary>Steps needed on an empty board, where walking is only up, down, left and right.</summary>
    /// <param name="other">The other square.</param>
    public int WalkDistance(Cell other) => Math.Abs(X - other.X) + Math.Abs(Y - other.Y);

    /// <summary>The direction that leads to an adjacent square, or null if it is not adjacent.</summary>
    /// <param name="other">The other square.</param>
    public Direction? DirectionTo(Cell other)
    {
        foreach (var direction in Directions)
        {
            if (Step(direction) == other)
            {
                return direction;
            }
        }

        return null;
    }
}
