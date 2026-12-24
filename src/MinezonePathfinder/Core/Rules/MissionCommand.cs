using MinezonePathfinder.Core.Board;

namespace MinezonePathfinder.Core.Rules;

/// <summary>What a controller asks for.</summary>
public enum CommandKind
{
    /// <summary>Nothing this frame.</summary>
    None,

    /// <summary>Walk one step to an adjacent square.</summary>
    Move,

    /// <summary>Use one scanner charge on a square.</summary>
    Scan,

    /// <summary>Put or remove a flag.</summary>
    Flag,
}

/// <summary>
/// One request of a player, human or computer. <see cref="Mission.Execute"/> decides whether it
/// is allowed, so every controller lives under the same rules.
/// </summary>
/// <param name="Kind">What to do.</param>
/// <param name="Target">Where.</param>
public readonly record struct MissionCommand(CommandKind Kind, Cell Target)
{
    /// <summary>Does nothing.</summary>
    public static MissionCommand None => default;

    /// <summary>Walks to an adjacent square.</summary>
    /// <param name="target">Square to enter.</param>
    public static MissionCommand Move(Cell target) => new(CommandKind.Move, target);

    /// <summary>Scans a square.</summary>
    /// <param name="target">Square to scan.</param>
    public static MissionCommand Scan(Cell target) => new(CommandKind.Scan, target);

    /// <summary>Puts or removes a flag.</summary>
    /// <param name="target">Square to flag.</param>
    public static MissionCommand Flag(Cell target) => new(CommandKind.Flag, target);
}
