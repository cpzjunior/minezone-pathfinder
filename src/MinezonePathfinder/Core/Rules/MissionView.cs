using System.Collections.Generic;
using MinezonePathfinder.Core.Board;

namespace MinezonePathfinder.Core.Rules;

/// <summary>What the operator knows about a square.</summary>
public enum CellStatus
{
    /// <summary>Not opened: plain soil may hide a mine.</summary>
    Hidden,

    /// <summary>Opened: no mine, and its number is known.</summary>
    Open,

    /// <summary>The scanner found a mine here.</summary>
    Mine,

    /// <summary>Something exploded here. Nobody can walk on it.</summary>
    Crater,

    /// <summary>A ruined wall.</summary>
    Ruin,
}

/// <summary>Everything the player may know about one square. It never tells where unknown mines are.</summary>
/// <param name="Status">What is known.</param>
/// <param name="Number">Live mines around an open square; -1 if not open.</param>
/// <param name="Unstable">True if the ground is unstable and has not exploded.</param>
/// <param name="Cracked">True if the unstable ground was already crossed once.</param>
/// <param name="Flagged">True if the player put a flag here.</param>
/// <param name="Landmark">Landmark still on the square.</param>
public readonly record struct CellInfo(
    CellStatus Status,
    int Number,
    bool Unstable,
    bool Cracked,
    bool Flagged,
    Landmark Landmark)
{
    /// <summary>
    /// True if the square cannot hide a mine, by the rules of the game alone: it is open, or it is
    /// unstable ground, or it has a landmark.
    /// </summary>
    public bool IsVisiblySafe => Status == CellStatus.Open || (Status == CellStatus.Hidden && (Unstable || Landmark != Landmark.None));

    /// <summary>True if the operator could stand on it, as far as anyone knows.</summary>
    public bool MayBeWalkable => Status is CellStatus.Open or CellStatus.Hidden && !Cracked;
}

/// <summary>
/// The mission as the player sees it. Controllers receive this, never the mines, so a computer
/// player cannot cheat even by accident.
/// </summary>
public interface IMissionView
{
    /// <summary>Rules of the mission.</summary>
    MissionRules Rules { get; }

    /// <summary>Board size.</summary>
    GridSize Size { get; }

    /// <summary>Where the operator stands.</summary>
    Cell Operator { get; }

    /// <summary>Scanner charges left.</summary>
    int ScansLeft { get; }

    /// <summary>State of the mission.</summary>
    MissionPhase Phase { get; }

    /// <summary>Destinations still to visit: the checkpoints first, and the goal once none is left.</summary>
    IReadOnlyList<Cell> Targets { get; }

    /// <summary>Changes whenever something about the squares changes, so plans know when they are old.</summary>
    int Revision { get; }

    /// <summary>What is known about a square.</summary>
    /// <param name="cell">A square on the board.</param>
    CellInfo At(Cell cell);
}
