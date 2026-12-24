namespace MinezonePathfinder.Core.Rules;

/// <summary>
/// The numbers that define a mission. Missions of the campaign and the quick mission are the
/// same code with different rules, created from these defaults with <c>with</c>.
/// </summary>
public sealed record MissionRules
{
    /// <summary>Columns of the board.</summary>
    public int Width { get; init; } = 12;

    /// <summary>Rows of the board.</summary>
    public int Height { get; init; } = 8;

    /// <summary>Hidden mines.</summary>
    public int Mines { get; init; } = 14;

    /// <summary>Ruined walls, which block the way.</summary>
    public int Ruins { get; init; }

    /// <summary>Unstable squares: one crossing each, then they explode.</summary>
    public int Unstable { get; init; }

    /// <summary>Points to visit before the destination.</summary>
    public int Checkpoints { get; init; }

    /// <summary>Crates with one extra scanner charge.</summary>
    public int Supplies { get; init; }

    /// <summary>Scanner charges at the start.</summary>
    public int Scans { get; init; } = 5;

    /// <summary>How far the scanner reaches, as a king distance.</summary>
    public int ScanRange { get; init; } = 3;

    /// <summary>Explosions the operator survives.</summary>
    public int Armor { get; init; }

    /// <summary>
    /// How far the operator reads the numbers, as a king distance; 0 means everywhere. At night
    /// the far numbers go dark, so the player has to remember them.
    /// </summary>
    public int VisionRadius { get; init; }

    /// <summary>
    /// Rations: the step limit as a multiple of the steps the solver needs; 0 means no limit.
    /// Relative to the solver, so the limit is always fair whatever the map.
    /// </summary>
    public float RationFactor { get; init; }
}
