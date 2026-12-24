using System;
using System.Collections.Generic;
using System.Linq;

namespace MinezonePathfinder.Core.Board;

/// <summary>What the ground of a square is. Everything except the mines is visible from the start.</summary>
public enum Ground
{
    /// <summary>Plain ground. It may hide a mine.</summary>
    Soil,

    /// <summary>A ruined wall: blocks the way and never hides a mine.</summary>
    Ruin,

    /// <summary>Holds one crossing; the second one, or a scan, sets it off. Never hides a mine.</summary>
    Unstable,
}

/// <summary>Something useful on a square. Squares with a landmark never hide a mine.</summary>
public enum Landmark
{
    /// <summary>Nothing.</summary>
    None,

    /// <summary>Where the operator starts.</summary>
    Start,

    /// <summary>The destination.</summary>
    Goal,

    /// <summary>A strategic point that must be visited before the destination.</summary>
    Checkpoint,

    /// <summary>A crate with one extra scanner charge.</summary>
    Supply,
}

/// <summary>
/// The map of a mission as it is before anyone steps on it: ground, landmarks and hidden mines.
/// It never changes; <see cref="Rules.Mission"/> keeps what happens on top of it.
/// </summary>
public sealed class Minefield
{
    private readonly Ground[] _ground;
    private readonly Landmark[] _landmarks;
    private readonly bool[] _mines;

    /// <summary>Creates a field and checks that it makes sense.</summary>
    /// <param name="size">Board size.</param>
    /// <param name="ground">Ground of every square, row by row.</param>
    /// <param name="landmarks">Landmark of every square, row by row.</param>
    /// <param name="mines">Mines, row by row.</param>
    public Minefield(GridSize size, Ground[] ground, Landmark[] landmarks, bool[] mines)
    {
        if (ground.Length != size.Count || landmarks.Length != size.Count || mines.Length != size.Count)
        {
            throw new ArgumentException("Every layer needs one value per square.");
        }

        for (var i = 0; i < size.Count; i++)
        {
            if (mines[i] && (ground[i] != Ground.Soil || landmarks[i] != Landmark.None))
            {
                throw new ArgumentException($"Mines can only hide in plain soil: {size.CellAt(i)}.");
            }

            if (landmarks[i] != Landmark.None && ground[i] != Ground.Soil)
            {
                throw new ArgumentException($"Landmarks need plain soil: {size.CellAt(i)}.");
            }
        }

        Size = size;
        _ground = (Ground[])ground.Clone();
        _landmarks = (Landmark[])landmarks.Clone();
        _mines = (bool[])mines.Clone();
        Start = Single(Landmark.Start);
        Goal = Single(Landmark.Goal);
        Checkpoints = size.All().Where(cell => LandmarkAt(cell) == Landmark.Checkpoint).ToArray();
        MineCount = _mines.Count(mine => mine);
    }

    /// <summary>Board size.</summary>
    public GridSize Size { get; }

    /// <summary>Where the operator starts.</summary>
    public Cell Start { get; }

    /// <summary>The destination.</summary>
    public Cell Goal { get; }

    /// <summary>Points to visit before the destination, in any order.</summary>
    public IReadOnlyList<Cell> Checkpoints { get; }

    /// <summary>Number of hidden mines.</summary>
    public int MineCount { get; }

    /// <summary>Ground of a square.</summary>
    /// <param name="cell">A square on the board.</param>
    public Ground GroundAt(Cell cell) => _ground[Size.IndexOf(cell)];

    /// <summary>Landmark of a square.</summary>
    /// <param name="cell">A square on the board.</param>
    public Landmark LandmarkAt(Cell cell) => _landmarks[Size.IndexOf(cell)];

    /// <summary>True if the square hides a mine.</summary>
    /// <param name="cell">A square on the board.</param>
    public bool HasMine(Cell cell) => _mines[Size.IndexOf(cell)];

    /// <summary>
    /// Reads a field from text, one string per row. Tests use it to build exact situations:
    /// <c>.</c> soil, <c>*</c> mine, <c>#</c> ruin, <c>~</c> unstable, <c>S</c> start,
    /// <c>G</c> goal, <c>C</c> checkpoint and <c>+</c> supply.
    /// </summary>
    /// <param name="rows">Rows of equal length.</param>
    public static Minefield Parse(params string[] rows)
    {
        if (rows.Length == 0 || rows.Any(row => row.Length != rows[0].Length))
        {
            throw new FormatException("A field needs rows of equal length.");
        }

        var size = new GridSize(rows[0].Length, rows.Length);
        var ground = new Ground[size.Count];
        var landmarks = new Landmark[size.Count];
        var mines = new bool[size.Count];
        foreach (var cell in size.All())
        {
            var index = size.IndexOf(cell);
            switch (rows[cell.Y][cell.X])
            {
                case '.':
                    break;
                case '*':
                    mines[index] = true;
                    break;
                case '#':
                    ground[index] = Ground.Ruin;
                    break;
                case '~':
                    ground[index] = Ground.Unstable;
                    break;
                case 'S':
                    landmarks[index] = Landmark.Start;
                    break;
                case 'G':
                    landmarks[index] = Landmark.Goal;
                    break;
                case 'C':
                    landmarks[index] = Landmark.Checkpoint;
                    break;
                case '+':
                    landmarks[index] = Landmark.Supply;
                    break;
                default:
                    throw new FormatException($"Unknown character '{rows[cell.Y][cell.X]}' at {cell}.");
            }
        }

        return new Minefield(size, ground, landmarks, mines);
    }

    private Cell Single(Landmark landmark)
    {
        var found = Size.All().Where(cell => LandmarkAt(cell) == landmark).ToArray();
        return found.Length == 1
            ? found[0]
            : throw new ArgumentException($"A field needs exactly one {landmark}, but has {found.Length}.");
    }
}
