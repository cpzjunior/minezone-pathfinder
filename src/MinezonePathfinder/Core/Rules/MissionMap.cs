using System;
using MinezonePathfinder.Core.Board;

namespace MinezonePathfinder.Core.Rules;

/// <summary>
/// A field that is ready to play, with the numbers of the solver that proved it can be crossed
/// without guessing. The goals of the stars and the rations come from those numbers.
/// </summary>
/// <param name="Field">Ground, landmarks and mines.</param>
/// <param name="Rules">Rules of the mission.</param>
/// <param name="SolverSteps">Steps the solver took.</param>
/// <param name="SolverScans">Scanner charges the solver used.</param>
/// <param name="Seed">Seed that built the field: the same seed and rules give the same field.</param>
public sealed record MissionMap(Minefield Field, MissionRules Rules, int SolverSteps, int SolverScans, int Seed)
{
    /// <summary>Extra room over the solver's steps for the route star.</summary>
    public const float ParFactor = 1.25f;

    /// <summary>Most steps that still earn the route star.</summary>
    public int ParSteps => (int)MathF.Ceiling(SolverSteps * ParFactor);

    /// <summary>Most scans that still earn the thrift star: one more than the solver.</summary>
    public int ParScans => SolverScans + 1;

    /// <summary>Most steps allowed, or null without a limit.</summary>
    public int? StepLimit => Rules.RationFactor > 0f ? (int)MathF.Ceiling(SolverSteps * Rules.RationFactor) : null;
}
