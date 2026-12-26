using System.Collections.Generic;
using MinezonePathfinder.Core.Board;
using MinezonePathfinder.Core.Controllers;
using MinezonePathfinder.Core.Rules;

namespace MinezonePathfinder.Input;

/// <summary>The rest of a walk to a distant square, one step at a time. Shared by the mouse and the finger.</summary>
public sealed class WalkQueue
{
    private const float StepSeconds = 0.07f;

    private readonly Queue<Cell> _steps = new();
    private float _timer;

    /// <summary>Forgets the rest of the walk, for example after an explosion.</summary>
    public void Clear() => _steps.Clear();

    /// <summary>Starts walking to a square, in place of any other walk.</summary>
    /// <param name="view">The mission as the player sees it.</param>
    /// <param name="target">Where to go.</param>
    /// <returns>The first step.</returns>
    public MissionCommand Start(IMissionView view, Cell target)
    {
        _steps.Clear();
        foreach (var step in Walkway.To(view, target))
        {
            _steps.Enqueue(step);
        }

        // No way there: ask anyway, so the rules refuse it and the player hears why.
        _timer = StepSeconds;
        return MissionCommand.Move(_steps.Count > 0 ? _steps.Dequeue() : target);
    }

    /// <summary>The next step when its time comes.</summary>
    /// <param name="deltaSeconds">Seconds since the last frame.</param>
    public MissionCommand Next(float deltaSeconds)
    {
        _timer -= deltaSeconds;
        if (_steps.Count == 0 || _timer > 0f)
        {
            return MissionCommand.None;
        }

        _timer = StepSeconds;
        return MissionCommand.Move(_steps.Dequeue());
    }
}
