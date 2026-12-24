using MinezonePathfinder.Core.Rules;

namespace MinezonePathfinder.Core.Controllers;

/// <summary>
/// Whoever decides what the operator does: a person with some device, or the computer. All of
/// them see the same <see cref="IMissionView"/> and return the same commands.
/// </summary>
public interface IMissionController
{
    /// <summary>The next request, or <see cref="MissionCommand.None"/>.</summary>
    /// <param name="view">The mission as the player sees it.</param>
    /// <param name="deltaSeconds">Time since the previous call.</param>
    MissionCommand NextCommand(IMissionView view, float deltaSeconds);
}
