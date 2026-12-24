using System.Collections.Generic;
using System.Linq;
using MinezonePathfinder.Core.Board;
using MinezonePathfinder.Core.Rules;

namespace MinezonePathfinder.Core.Controllers;

/// <summary>
/// What can be proved from the numbers on the board, with the two rules people use when they play
/// Minesweeper by hand. Never guesses: a square is safe, is a mine, or stays unknown.
/// </summary>
public sealed class Deduction
{
    private readonly IMissionView _view;
    private readonly bool[] _safe;
    private readonly bool[] _mines;

    private Deduction(IMissionView view)
    {
        _view = view;
        _safe = new bool[view.Size.Count];
        _mines = new bool[view.Size.Count];
    }

    /// <summary>Works out everything that follows from the visible numbers.</summary>
    /// <param name="view">The mission as the player sees it.</param>
    /// <param name="useSubsets">
    /// True to compare pairs of numbers too. With only single numbers, the result is what a
    /// beginner sees.
    /// </param>
    public static Deduction From(IMissionView view, bool useSubsets = true)
    {
        var deduction = new Deduction(view);
        foreach (var cell in view.Size.All())
        {
            var info = view.At(cell);
            deduction._safe[view.Size.IndexOf(cell)] = info.IsVisiblySafe;
            deduction._mines[view.Size.IndexOf(cell)] = info.Status == CellStatus.Mine;
        }

        deduction.Run(useSubsets);
        return deduction;
    }

    /// <summary>True if the square is proved to have no mine.</summary>
    /// <param name="cell">A square on the board.</param>
    public bool IsSafe(Cell cell) => _safe[_view.Size.IndexOf(cell)];

    /// <summary>True if the square is proved to have a mine.</summary>
    /// <param name="cell">A square on the board.</param>
    public bool IsMine(Cell cell) => _mines[_view.Size.IndexOf(cell)];

    /// <summary>True if nothing is proved about a hidden square.</summary>
    /// <param name="cell">A square on the board.</param>
    public bool IsUnknown(Cell cell) => _view.At(cell).Status == CellStatus.Hidden && !IsSafe(cell) && !IsMine(cell);

    /// <summary>
    /// A rough chance that a square has a mine, for whoever must guess: the worst ratio among the
    /// numbers next to it. Without numbers around, it returns one half.
    /// </summary>
    /// <param name="cell">An unknown square.</param>
    public double Risk(Cell cell)
    {
        var risks = Constraints()
            .Where(constraint => constraint.Cells.Contains(cell))
            .Select(constraint => constraint.Mines / (double)constraint.Cells.Count)
            .ToArray();
        return risks.Length == 0 ? 0.5 : risks.Max();
    }

    private void Run(bool useSubsets)
    {
        while (true)
        {
            var constraints = Constraints();
            if (ApplySingles(constraints))
            {
                continue;
            }

            if (!useSubsets || !ApplySubsets(constraints))
            {
                return;
            }
        }
    }

    /// <summary>One number at a time: "no mines left" and "every square left is a mine".</summary>
    private bool ApplySingles(List<Constraint> constraints)
    {
        var changed = false;
        foreach (var constraint in constraints)
        {
            if (constraint.Mines == 0)
            {
                changed |= Mark(constraint.Cells, _safe);
            }
            else if (constraint.Mines == constraint.Cells.Count)
            {
                changed |= Mark(constraint.Cells, _mines);
            }
        }

        return changed;
    }

    /// <summary>
    /// Pairs of numbers: if every unknown square of A is also around B, the squares that only B
    /// sees hold exactly the difference of their mines.
    /// </summary>
    private bool ApplySubsets(List<Constraint> constraints)
    {
        foreach (var a in constraints)
        {
            foreach (var b in constraints)
            {
                // Farther than two squares apart, two numbers share no neighbor.
                if (a.Cells.Count >= b.Cells.Count || a.Center.KingDistance(b.Center) > 2 || !a.Cells.All(b.Cells.Contains))
                {
                    continue;
                }

                var rest = b.Cells.Except(a.Cells).ToList();
                var mines = b.Mines - a.Mines;
                if (mines == 0)
                {
                    return Mark(rest, _safe);
                }

                if (mines == rest.Count)
                {
                    return Mark(rest, _mines);
                }
            }
        }

        return false;
    }

    /// <summary>One entry per open number that still has unknown squares around it.</summary>
    private List<Constraint> Constraints()
    {
        var constraints = new List<Constraint>();
        foreach (var cell in _view.Size.All())
        {
            var info = _view.At(cell);
            if (info.Status != CellStatus.Open || info.Number == 0)
            {
                continue;
            }

            var unknown = new List<Cell>();
            var mines = info.Number;
            foreach (var neighbor in _view.Size.Around(cell))
            {
                if (IsMine(neighbor))
                {
                    mines--;
                }
                else if (IsUnknown(neighbor))
                {
                    unknown.Add(neighbor);
                }
            }

            if (unknown.Count > 0)
            {
                constraints.Add(new Constraint(cell, unknown, mines));
            }
        }

        return constraints;
    }

    private bool Mark(List<Cell> cells, bool[] facts)
    {
        var changed = false;
        foreach (var index in cells.Select(_view.Size.IndexOf))
        {
            changed |= !facts[index];
            facts[index] = true;
        }

        return changed;
    }

    /// <summary>"Among these squares there are exactly this many mines."</summary>
    private sealed record Constraint(Cell Center, List<Cell> Cells, int Mines);
}
