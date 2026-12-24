using MinezonePathfinder.Core.Board;
using MinezonePathfinder.Core.Controllers;
using MinezonePathfinder.Core.Rules;

namespace MinezonePathfinder.Input;

/// <summary>
/// Keyboard and gamepad. Directions walk; with a tool in hand they move the aim instead, and
/// confirm uses the tool.
/// </summary>
public sealed class ButtonController : IMissionController
{
    private const float FirstRepeatSeconds = 0.28f;
    private const float RepeatSeconds = 0.1f;

    private readonly InputState _input;
    private readonly AimState _aim;
    private readonly bool[] _wasHeld = { true, true, true, true };
    private Direction? _held;
    private Direction _facing = Direction.Right;
    private float _repeatTimer;

    /// <summary>Creates the controller.</summary>
    /// <param name="input">Shared input snapshot.</param>
    /// <param name="aim">Shared aim.</param>
    public ButtonController(InputState input, AimState aim)
    {
        _input = input;
        _aim = aim;
    }

    /// <inheritdoc />
    public MissionCommand NextCommand(IMissionView view, float deltaSeconds)
    {
        var (direction, isRepeat) = ReadDirection(deltaSeconds);

        if (_input.ScannerTool || _input.FlagTool)
        {
            var ahead = view.Operator.Step(_facing);
            _aim.Toggle(_input.ScannerTool ? AimTool.Scanner : AimTool.Flag, view.Size.Contains(ahead) ? ahead : view.Operator);
            return MissionCommand.None;
        }

        if (_aim.IsActive)
        {
            return Aim(view, direction);
        }

        if (direction is not { } step)
        {
            return MissionCommand.None;
        }

        _facing = step;
        var next = view.Operator.Step(step);

        // Holding a direction runs over solid open ground, but every risky step needs its own press.
        return isRepeat && (!view.Size.Contains(next) || !Walkway.IsSolid(view.At(next)))
            ? MissionCommand.None
            : MissionCommand.Move(next);
    }

    private MissionCommand Aim(IMissionView view, Direction? direction)
    {
        if (direction is { } step)
        {
            var next = _aim.Cell.Step(step);
            var inRange = _aim.Tool != AimTool.Scanner || next.KingDistance(view.Operator) <= view.Rules.ScanRange;
            if (view.Size.Contains(next) && inRange)
            {
                _aim.Cell = next;
            }
        }

        if (!_input.Confirm)
        {
            return MissionCommand.None;
        }

        if (_aim.Tool == AimTool.Flag)
        {
            // Flags usually come in groups, so the tool stays in hand.
            return MissionCommand.Flag(_aim.Cell);
        }

        _aim.Clear();
        return MissionCommand.Scan(_aim.Cell);
    }

    /// <summary>A direction on the frame it goes down, and again at intervals while it is held.</summary>
    private (Direction? Direction, bool IsRepeat) ReadDirection(float deltaSeconds)
    {
        if (_held is { } held && _input.IsHeld(held))
        {
            _repeatTimer -= deltaSeconds;
            if (_repeatTimer <= 0f)
            {
                _repeatTimer += RepeatSeconds;
                Remember();
                return (held, true);
            }

            // Another direction pressed on top of the held one takes over.
            foreach (var other in Cell.Directions)
            {
                if (other != held && _input.IsHeld(other) && !_wasHeld[(int)other])
                {
                    return Start(other);
                }
            }

            Remember();
            return (null, false);
        }

        _held = null;
        foreach (var direction in Cell.Directions)
        {
            if (_input.IsHeld(direction) && !_wasHeld[(int)direction])
            {
                return Start(direction);
            }
        }

        Remember();
        return (null, false);
    }

    private (Direction? Direction, bool IsRepeat) Start(Direction direction)
    {
        _held = direction;
        _repeatTimer = FirstRepeatSeconds;
        Remember();
        return (direction, false);
    }

    /// <summary>
    /// Keeps what was held this frame. It starts as "everything held", so a key still down from
    /// the previous menu does not walk.
    /// </summary>
    private void Remember()
    {
        foreach (var direction in Cell.Directions)
        {
            _wasHeld[(int)direction] = _input.IsHeld(direction);
        }
    }
}
