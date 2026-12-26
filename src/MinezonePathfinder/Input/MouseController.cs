using System;
using Microsoft.Xna.Framework;
using MinezonePathfinder.Core.Board;
using MinezonePathfinder.Core.Controllers;
using MinezonePathfinder.Core.Rules;

namespace MinezonePathfinder.Input;

/// <summary>
/// Mouse: left click walks to a square, right click flags it, and the middle button (or the
/// scanner button of the HUD plus a left click) scans it.
/// </summary>
public sealed class MouseController : IMissionController
{
    private readonly InputState _input;
    private readonly AimState _aim;
    private readonly Func<Vector2, Cell?> _cellUnder;
    private readonly Rectangle _scannerButton;
    private readonly WalkQueue _walk;

    /// <summary>Creates the controller.</summary>
    /// <param name="input">Shared input snapshot.</param>
    /// <param name="aim">Shared aim.</param>
    /// <param name="walk">Shared walk.</param>
    /// <param name="cellUnder">Turns a screen position into a square, or null outside the board.</param>
    /// <param name="scannerButton">Where the scanner button is on screen.</param>
    public MouseController(InputState input, AimState aim, WalkQueue walk, Func<Vector2, Cell?> cellUnder, Rectangle scannerButton)
    {
        _input = input;
        _aim = aim;
        _walk = walk;
        _cellUnder = cellUnder;
        _scannerButton = scannerButton;
    }

    /// <inheritdoc />
    public MissionCommand NextCommand(IMissionView view, float deltaSeconds)
    {
        var hovered = _cellUnder(_input.MousePosition);
        if (_aim.IsActive && _input.MouseMoved && hovered is { } pointed)
        {
            _aim.Cell = pointed;
        }

        if (_input.LeftClicked || _input.RightClicked || _input.MiddleClicked)
        {
            _walk.Clear();
            return Click(view, hovered);
        }

        return _walk.Next(deltaSeconds);
    }

    private MissionCommand Click(IMissionView view, Cell? hovered)
    {
        if (_input.LeftClicked && _scannerButton.Contains(_input.MousePosition))
        {
            _aim.Toggle(AimTool.Scanner, view.Operator);
            return MissionCommand.None;
        }

        if (hovered is not { } cell)
        {
            return MissionCommand.None;
        }

        if (_input.RightClicked)
        {
            return MissionCommand.Flag(cell);
        }

        if (_input.MiddleClicked)
        {
            return MissionCommand.Scan(cell);
        }

        if (_aim.IsActive)
        {
            var command = _aim.Tool == AimTool.Scanner ? MissionCommand.Scan(cell) : MissionCommand.Flag(cell);
            _aim.Clear();
            return command;
        }

        return cell == view.Operator ? MissionCommand.None : _walk.Start(view, cell);
    }
}
