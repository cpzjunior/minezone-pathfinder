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
/// The tool in hand and the square it points at. Shared by the button and mouse controllers, so
/// a tool chosen with one can be used with the other, and read by the scene to draw the aim.
/// </summary>
public sealed class AimState
{
    /// <summary>Tool in hand.</summary>
    public AimTool Tool { get; private set; }

    /// <summary>Square it points at.</summary>
    public Cell Cell { get; set; }

    /// <summary>True while a tool is in hand.</summary>
    public bool IsActive => Tool != AimTool.None;

    /// <summary>Takes a tool, or puts it away if it was already in hand.</summary>
    /// <param name="tool">Which tool.</param>
    /// <param name="cell">Where it points first.</param>
    public void Toggle(AimTool tool, Cell cell)
    {
        Tool = Tool == tool ? AimTool.None : tool;
        Cell = cell;
    }

    /// <summary>Puts the tool away.</summary>
    public void Clear() => Tool = AimTool.None;
}
