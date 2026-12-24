using System;
using Microsoft.Xna.Framework;
using MinezonePathfinder.Core.Board;

namespace MinezonePathfinder.Rendering;

/// <summary>
/// Where the board is on screen. Core only knows columns and rows; this is the one place that
/// turns them into pixels and back.
/// </summary>
public sealed class BoardLayout
{
    /// <summary>Height of the bar above the board.</summary>
    public const int HudHeight = 80;

    /// <summary>Top of the line of text under the board.</summary>
    public const int MessageTop = 688;

    private const int Margin = 10;
    private const int LargestCell = 72;

    /// <summary>Fits a board between the HUD and the message line, as large as possible.</summary>
    /// <param name="size">Board size.</param>
    /// <param name="screenWidth">Virtual screen width.</param>
    public BoardLayout(GridSize size, int screenWidth)
    {
        Size = size;
        const int top = HudHeight + Margin;
        const int height = MessageTop - Margin - top;
        CellSize = Math.Min(LargestCell, Math.Min((screenWidth - 2 * Margin) / size.Width, height / size.Height));
        Bounds = new Rectangle(
            (screenWidth - CellSize * size.Width) / 2,
            top + (height - CellSize * size.Height) / 2,
            CellSize * size.Width,
            CellSize * size.Height);
    }

    /// <summary>Board size in squares.</summary>
    public GridSize Size { get; }

    /// <summary>Side of a square in pixels.</summary>
    public int CellSize { get; }

    /// <summary>Area of the board.</summary>
    public Rectangle Bounds { get; }

    /// <summary>Area of a square.</summary>
    /// <param name="cell">The square.</param>
    public Rectangle RectOf(Cell cell) => new(Bounds.X + cell.X * CellSize, Bounds.Y + cell.Y * CellSize, CellSize, CellSize);

    /// <summary>Center of a square.</summary>
    /// <param name="cell">The square.</param>
    public Vector2 CenterOf(Cell cell) => new(Bounds.X + (cell.X + 0.5f) * CellSize, Bounds.Y + (cell.Y + 0.5f) * CellSize);

    /// <summary>The square at a screen position, or null outside the board.</summary>
    /// <param name="position">Position on the virtual screen.</param>
    public Cell? CellAt(Vector2 position)
    {
        var cell = new Cell(
            (int)MathF.Floor((position.X - Bounds.X) / CellSize),
            (int)MathF.Floor((position.Y - Bounds.Y) / CellSize));
        return Size.Contains(cell) ? cell : null;
    }
}
