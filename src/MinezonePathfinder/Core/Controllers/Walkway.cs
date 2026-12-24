using System;
using System.Collections.Generic;
using MinezonePathfinder.Core.Board;
using MinezonePathfinder.Core.Rules;

namespace MinezonePathfinder.Core.Controllers;

/// <summary>
/// The way to a clicked square. It only crosses open, solid ground, so a click can never step on
/// something the player has not decided about; only the last square may be a risk.
/// </summary>
public static class Walkway
{
    /// <summary>The squares to walk through, ending in the target; empty if there is no such way.</summary>
    /// <param name="view">The mission as the player sees it.</param>
    /// <param name="target">Clicked square.</param>
    public static IReadOnlyList<Cell> To(IMissionView view, Cell target)
    {
        if (!view.Size.Contains(target))
        {
            return Array.Empty<Cell>();
        }

        return RouteMap.From(view.Size, view.Operator, cell => cell == target || IsSolid(view.At(cell)) ? 1 : null).PathTo(target);
    }

    /// <summary>Open ground that holds any number of crossings.</summary>
    /// <param name="info">What is known about the square.</param>
    public static bool IsSolid(CellInfo info) => info.Status == CellStatus.Open && !info.Unstable;
}
