using System.Collections.Generic;

namespace MinezonePathfinder.Core.Board;

/// <summary>
/// Width and height of a board, plus the arithmetic every board needs: is a square inside, who
/// are its neighbors, and which index it has in a flat array.
/// </summary>
/// <param name="Width">Columns.</param>
/// <param name="Height">Rows.</param>
public readonly record struct GridSize(int Width, int Height)
{
    /// <summary>Number of squares.</summary>
    public int Count => Width * Height;

    /// <summary>True if the square is on the board.</summary>
    /// <param name="cell">Square to check.</param>
    public bool Contains(Cell cell) => cell.X >= 0 && cell.Y >= 0 && cell.X < Width && cell.Y < Height;

    /// <summary>Index of a square in a flat array, row by row.</summary>
    /// <param name="cell">A square on the board.</param>
    public int IndexOf(Cell cell) => cell.Y * Width + cell.X;

    /// <summary>The square at an index (the opposite of <see cref="IndexOf"/>).</summary>
    /// <param name="index">Index in a flat array.</param>
    public Cell CellAt(int index) => new(index % Width, index / Width);

    /// <summary>Every square, row by row.</summary>
    public IEnumerable<Cell> All()
    {
        for (var index = 0; index < Count; index++)
        {
            yield return CellAt(index);
        }
    }

    /// <summary>The up to eight squares around one: the ones its number counts.</summary>
    /// <param name="cell">Center square (not included).</param>
    public IEnumerable<Cell> Around(Cell cell) => Within(cell, 1);

    /// <summary>Every square up to a king distance, without the center.</summary>
    /// <param name="center">Center square.</param>
    /// <param name="range">Largest king distance.</param>
    public IEnumerable<Cell> Within(Cell center, int range)
    {
        for (var y = center.Y - range; y <= center.Y + range; y++)
        {
            for (var x = center.X - range; x <= center.X + range; x++)
            {
                var cell = new Cell(x, y);
                if (cell != center && Contains(cell))
                {
                    yield return cell;
                }
            }
        }
    }

    /// <summary>The up to four squares one step away.</summary>
    /// <param name="cell">Center square.</param>
    public IEnumerable<Cell> Beside(Cell cell)
    {
        foreach (var direction in Cell.Directions)
        {
            var next = cell.Step(direction);
            if (Contains(next))
            {
                yield return next;
            }
        }
    }
}
