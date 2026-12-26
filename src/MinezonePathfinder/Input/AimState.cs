using MinezonePathfinder.Core.Board;

namespace MinezonePathfinder.Input;

/// <summary>What the player is pointing with.</summary>
public enum AimTool
{
    /// <summary>Nothing: directions walk.</summary>
    None,

    /// <summary>The scanner.</summary>
    Scanner,

    /// <summary>The flags.</summary>
    Flag,
}

/// <summary>
/// The tool in hand and the square it points at. Shared by the button, mouse and touch controllers, so
/// a tool chosen with one can be used with the other, and read by the scene to draw the aim.
/// </summary>
public sealed class AimState
{
    /// <summary>Tool in hand.</summary>
    public AimTool Tool { get; private set; }

    /// <summary>Square it points at.</summary>
    public Cell Cell { get; set; }

    /// <summary>
    /// The square a finger chose and has not confirmed yet, or null. A finger covers more than one
    /// square, and a wrong step ends the mission, so what cannot be undone takes a second tap.
    /// </summary>
    public Cell? Chosen { get; private set; }

    /// <summary>True while a tool is in hand.</summary>
    public bool IsActive => Tool != AimTool.None;

    /// <summary>Takes a tool, or puts it away if it was already in hand.</summary>
    /// <param name="tool">Which tool.</param>
    /// <param name="cell">Where it points first.</param>
    public void Toggle(AimTool tool, Cell cell)
    {
        Tool = Tool == tool ? AimTool.None : tool;
        Cell = cell;
        Chosen = null;
    }

    /// <summary>Chooses a square that waits for a second tap.</summary>
    /// <param name="cell">The square.</param>
    public void Choose(Cell cell)
    {
        Cell = cell;
        Chosen = cell;
    }

    /// <summary>Forgets the chosen square, but keeps the tool.</summary>
    public void Unchoose() => Chosen = null;

    /// <summary>Puts the tool away.</summary>
    public void Clear()
    {
        Tool = AimTool.None;
        Chosen = null;
    }
}
