namespace MinezonePathfinder.Core.Rules;

/// <summary>State of a mission.</summary>
public enum MissionPhase
{
    /// <summary>The operator is on the field.</summary>
    Active,

    /// <summary>Finished, well or badly.</summary>
    Over,
}

/// <summary>Why a mission ended.</summary>
public enum EndCause
{
    /// <summary>The operator reached the destination.</summary>
    RouteOpened,

    /// <summary>An explosion hit the operator without armor.</summary>
    Explosion,

    /// <summary>Craters, ruins and mines closed every way.</summary>
    NoRoute,

    /// <summary>The rations ran out.</summary>
    OutOfRations,
}

/// <summary>Final numbers of a mission.</summary>
/// <param name="Cause">How it ended.</param>
/// <param name="Steps">Steps taken.</param>
/// <param name="ParSteps">Most steps for the route star.</param>
/// <param name="ScansUsed">Scanner charges used.</param>
/// <param name="ParScans">Most scans for the thrift star.</param>
/// <param name="Hits">Explosions the armor absorbed.</param>
public sealed record MissionResult(EndCause Cause, int Steps, int ParSteps, int ScansUsed, int ParScans, int Hits)
{
    /// <summary>True if the route is open.</summary>
    public bool Won => Cause == EndCause.RouteOpened;

    /// <summary>First star: reach the destination.</summary>
    public bool ArrivalStar => Won;

    /// <summary>Second star: a short route.</summary>
    public bool RouteStar => Won && Steps <= ParSteps;

    /// <summary>Third star: few scans.</summary>
    public bool ThriftStar => Won && ScansUsed <= ParScans;

    /// <summary>Stars earned, from 0 to 3.</summary>
    public int Stars => (ArrivalStar ? 1 : 0) + (RouteStar ? 1 : 0) + (ThriftStar ? 1 : 0);
}
