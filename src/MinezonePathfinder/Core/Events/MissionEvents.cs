using System.Collections.Generic;
using MinezonePathfinder.Core.Board;
using MinezonePathfinder.Core.Rules;

namespace MinezonePathfinder.Core.Events;

/// <summary>Why a command was refused.</summary>
public enum RefusalReason
{
    /// <summary>A ruin, a crater or the edge of the board.</summary>
    Blocked,

    /// <summary>The square has a flag: remove it first.</summary>
    Flagged,

    /// <summary>The scanner found a mine there.</summary>
    KnownMine,

    /// <summary>No scanner charge left.</summary>
    NoScans,

    /// <summary>Farther than the scanner reaches.</summary>
    OutOfRange,

    /// <summary>Scanning or flagging it would tell nothing.</summary>
    NothingToDo,

    /// <summary>The destination was reached with checkpoints still to visit.</summary>
    CheckpointsLeft,
}

/// <summary>One detonation of a chain.</summary>
/// <param name="Cell">Where.</param>
/// <param name="Wave">0 for the first one, 1 for the ones it set off, and so on.</param>
public readonly record struct Blast(Cell Cell, int Wave);

/// <summary>The operator walked one step.</summary>
/// <param name="From">Previous square.</param>
/// <param name="To">New square.</param>
public readonly record struct OperatorMoved(Cell From, Cell To);

/// <summary>Squares were opened and show their numbers.</summary>
/// <param name="Cells">Which ones.</param>
public readonly record struct CellsOpened(IReadOnlyList<Cell> Cells);

/// <summary>A scanner charge was used.</summary>
/// <param name="Cell">Scanned square.</param>
/// <param name="FoundMine">True if there is a mine.</param>
public readonly record struct CellScanned(Cell Cell, bool FoundMine);

/// <summary>A flag was put or removed.</summary>
/// <param name="Cell">Where.</param>
/// <param name="Placed">True if put.</param>
public readonly record struct FlagChanged(Cell Cell, bool Placed);

/// <summary>Unstable ground was crossed and will not hold a second time.</summary>
/// <param name="Cell">Where.</param>
public readonly record struct GroundCracked(Cell Cell);

/// <summary>Something exploded, alone or in a chain.</summary>
/// <param name="Blasts">Every detonation, in order of wave.</param>
public readonly record struct ChainExploded(IReadOnlyList<Blast> Blasts);

/// <summary>An explosion hit the operator and the armor absorbed it.</summary>
/// <param name="Cell">Where the operator is now.</param>
/// <param name="ArmorLeft">Armor left.</param>
public readonly record struct OperatorHit(Cell Cell, int ArmorLeft);

/// <summary>A checkpoint was visited.</summary>
/// <param name="Cell">Where.</param>
/// <param name="Left">Checkpoints still to visit.</param>
public readonly record struct CheckpointReached(Cell Cell, int Left);

/// <summary>A crate gave one scanner charge.</summary>
/// <param name="Cell">Where.</param>
/// <param name="ScansLeft">Charges now.</param>
public readonly record struct SupplyCollected(Cell Cell, int ScansLeft);

/// <summary>A command was not allowed.</summary>
/// <param name="Cell">Square it was about.</param>
/// <param name="Reason">Why.</param>
public readonly record struct CommandRefused(Cell Cell, RefusalReason Reason);

/// <summary>The mission is over.</summary>
/// <param name="Result">Final numbers.</param>
/// <param name="Cell">Where the operator is.</param>
public readonly record struct MissionEnded(MissionResult Result, Cell Cell);
