using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MinezonePathfinder.Core.Board;
using MinezonePathfinder.Core.Controllers;
using MinezonePathfinder.Core.Rules;
using MinezonePathfinder.Rendering;

namespace MinezonePathfinder.Input;

/// <summary>
/// Fingers: a tap walks over known ground at once, but only chooses a square that may explode; a
/// second tap on it confirms. While the finger is down it can slide to correct the choice. Two
/// buttons take the scanner and the flag. Apart from the devices, so it can be unit tested.
/// </summary>
public sealed class TouchController : IMissionController
{
    private readonly Func<IReadOnlyList<TouchPoint>> _touches;
    private readonly AimState _aim;
    private readonly WalkQueue _walk;
    private readonly Func<Vector2, Cell?> _cellUnder;
    private readonly Rectangle _scannerButton;
    private int? _choosingFinger;

    /// <summary>Creates the controller.</summary>
    /// <param name="touches">Gives the fingers on the screen in this frame.</param>
    /// <param name="aim">Shared aim.</param>
    /// <param name="walk">Shared walk.</param>
    /// <param name="cellUnder">Turns a screen position into a square, or null outside the board.</param>
    /// <param name="scannerButton">Where the scanner of the HUD is: it works as a button too.</param>
    public TouchController(Func<IReadOnlyList<TouchPoint>> touches, AimState aim, WalkQueue walk, Func<Vector2, Cell?> cellUnder, Rectangle scannerButton)
    {
        _touches = touches;
        _aim = aim;
        _walk = walk;
        _cellUnder = cellUnder;
        _scannerButton = scannerButton;
    }

    /// <inheritdoc />
    public MissionCommand NextCommand(IMissionView view, float deltaSeconds)
    {
        var touches = _touches();
        foreach (var touch in touches)
        {
            if (touch.Started)
            {
                _walk.Clear();
                _choosingFinger = null;
                return Tap(view, touch);
            }
        }

        Slide(view, touches);
        return _walk.Next(deltaSeconds);
    }

    private MissionCommand Tap(IMissionView view, TouchPoint touch)
    {
        var tool = _scannerButton.Contains(touch.Position) ? AimTool.Scanner : TouchLayout.ToolAt(touch.Position);
        if (tool != AimTool.None)
        {
            _aim.Toggle(tool, view.Operator);
            return MissionCommand.None;
        }

        if (_cellUnder(touch.Position) is not { } cell)
        {
            // Outside the board: a way to give up the choice.
            _aim.Unchoose();
            return MissionCommand.None;
        }

        if (_aim.Chosen != cell && NeedsSecondTap(view, cell))
        {
            _aim.Choose(cell);
            _choosingFinger = touch.Id;
            return MissionCommand.None;
        }

        _aim.Unchoose();
        switch (_aim.Tool)
        {
            case AimTool.Flag:
                // Flags usually come in groups, so the tool stays in hand.
                _aim.Cell = cell;
                return MissionCommand.Flag(cell);
            case AimTool.Scanner:
                _aim.Clear();
                return MissionCommand.Scan(cell);
            default:
                return cell == view.Operator ? MissionCommand.None : _walk.Start(view, cell);
        }
    }

    /// <summary>The finger that chose a square moves the choice until it leaves the screen.</summary>
    private void Slide(IMissionView view, IReadOnlyList<TouchPoint> touches)
    {
        if (_choosingFinger is not { } id)
        {
            return;
        }

        if (!touches.Any(touch => touch.Id == id))
        {
            _choosingFinger = null;
            return;
        }

        if (_cellUnder(touches.First(touch => touch.Id == id).Position) is { } cell && cell != _aim.Chosen && NeedsSecondTap(view, cell))
        {
            _aim.Choose(cell);
        }
    }

    /// <summary>
    /// True for what cannot be undone: a scan, which spends a charge, and a step on ground that may
    /// explode or crack. What the rules would refuse goes ahead, so the player hears why at once.
    /// </summary>
    private bool NeedsSecondTap(IMissionView view, Cell cell)
    {
        var info = view.At(cell);
        return _aim.Tool switch
        {
            AimTool.Flag => false,
            AimTool.Scanner => view.ScansLeft > 0
                && cell.KingDistance(view.Operator) <= view.Rules.ScanRange
                && (info.Status == CellStatus.Hidden || info.Unstable),
            _ => !info.Flagged
                && cell != view.Operator
                && (info.Unstable || (info.Status == CellStatus.Hidden && !info.IsVisiblySafe))
                && Walkway.To(view, cell).Count > 0,
        };
    }
}
