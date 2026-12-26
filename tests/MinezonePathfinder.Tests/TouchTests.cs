using System;
using System.Collections.Generic;
using MinezonePathfinder.Core.Board;
using MinezonePathfinder.Core.Rules;
using MinezonePathfinder.Input;
using MinezonePathfinder.Rendering;
using Microsoft.Xna.Framework;
using Xunit;

namespace MinezonePathfinder.Tests;

public class TouchControllerTests
{
    private const float Step = 1f / 60f;

    private static readonly MissionRules Rules = new() { Scans = 1, ScanRange = 2 };

    private readonly TestMission _test = new(
        Rules,
        "S....*..",
        ".....*.G",
        "........");

    private readonly AimState _aim = new();
    private readonly BoardLayout _layout;
    private readonly TouchController _controller;
    private IReadOnlyList<TouchPoint> _touches = Array.Empty<TouchPoint>();

    public TouchControllerTests()
    {
        _layout = new BoardLayout(_test.Mission.Size, GameInfo.VirtualWidth);
        _controller = new TouchController(() => _touches, _aim, new WalkQueue(), _layout.CellAt, new Rectangle(430, 8, 190, 62));
    }

    private MissionCommand Touch(Vector2 position, bool started = true)
    {
        _touches = new[] { new TouchPoint(1, started, position) };
        var command = _controller.NextCommand(_test.Mission, Step);
        _test.Mission.Execute(command);
        return command;
    }

    /// <summary>Taps, lifts the finger and lets the operator arrive.</summary>
    private void Tap(Vector2 position)
    {
        Touch(position);
        _touches = Array.Empty<TouchPoint>();
        for (var i = 0; i < 120; i++)
        {
            _test.Mission.Execute(_controller.NextCommand(_test.Mission, Step));
        }
    }

    private void Tap(int x, int y) => Tap(_layout.CenterOf(new Cell(x, y)));

    [Fact]
    public void One_tap_walks_over_open_ground()
    {
        Tap(3, 2);

        Assert.Equal(new Cell(3, 2), _test.Mission.Operator);
        Assert.Null(_aim.Chosen);
    }

    [Fact]
    public void A_square_that_may_explode_takes_two_taps()
    {
        Tap(5, 2);
        Assert.Equal(new Cell(0, 0), _test.Mission.Operator);
        Assert.Equal(new Cell(5, 2), _aim.Chosen);

        Tap(5, 2);
        Assert.Equal(new Cell(5, 2), _test.Mission.Operator);
        Assert.Equal(MissionPhase.Active, _test.Mission.Phase);
    }

    [Fact]
    public void Sliding_corrects_the_choice_and_another_square_replaces_it()
    {
        Touch(_layout.CenterOf(new Cell(5, 0)));
        Touch(_layout.CenterOf(new Cell(5, 1)), started: false);
        Assert.Equal(new Cell(5, 1), _aim.Chosen);

        Tap(5, 2);
        Assert.Equal(new Cell(5, 2), _aim.Chosen);
        Assert.Equal(new Cell(0, 0), _test.Mission.Operator);

        Tap(new Vector2(20f, 400f));
        Assert.Null(_aim.Chosen);
    }

    [Fact]
    public void Scanning_takes_the_button_and_two_taps_and_puts_the_scanner_away()
    {
        Tap(4, 0);
        Tap(TouchLayout.Scanner);
        Assert.Equal(AimTool.Scanner, _aim.Tool);

        Tap(5, 0);
        Assert.Equal(1, _test.Mission.ScansLeft);
        Tap(5, 0);

        Assert.Equal(CellStatus.Mine, _test.At(5, 0).Status);
        Assert.Equal(0, _test.Mission.ScansLeft);
        Assert.False(_aim.IsActive);
    }

    [Fact]
    public void A_scan_out_of_range_is_refused_at_the_first_tap()
    {
        var refused = _test.Record<Core.Events.CommandRefused>();

        Tap(TouchLayout.Scanner);
        Tap(6, 0);

        Assert.Equal(Core.Events.RefusalReason.OutOfRange, Assert.Single(refused).Reason);
        Assert.Equal(1, _test.Mission.ScansLeft);
    }

    [Fact]
    public void Flags_take_one_tap_each_and_stay_in_hand()
    {
        Tap(TouchLayout.Flag);
        Tap(5, 0);
        Tap(5, 1);

        Assert.True(_test.At(5, 0).Flagged && _test.At(5, 1).Flagged);
        Assert.Equal(AimTool.Flag, _aim.Tool);

        Tap(TouchLayout.Flag);
        Assert.False(_aim.IsActive);
    }

    [Fact]
    public void The_buttons_never_cover_the_largest_board()
    {
        var board = new BoardLayout(new GridSize(22, 12), GameInfo.VirtualWidth);
        foreach (var cell in board.Size.All())
        {
            foreach (var corner in new[] { board.RectOf(cell).Location, board.RectOf(cell).Location + new Point(board.CellSize - 1) })
            {
                Assert.Equal(AimTool.None, TouchLayout.ToolAt(corner.ToVector2()));
                Assert.False(TouchLayout.IsOnPause(corner.ToVector2()));
            }
        }

        Assert.Equal(AimTool.Scanner, TouchLayout.ToolAt(TouchLayout.Scanner));
        Assert.Equal(AimTool.Flag, TouchLayout.ToolAt(TouchLayout.Flag));
    }
}

public class TouchMenuButtonTests
{
    [Theory]
    [InlineData(0f, -60f, MenuButton.Up)]
    [InlineData(20f, 60f, MenuButton.Down)]
    [InlineData(-90f, 10f, MenuButton.Left)]
    [InlineData(40f, -30f, MenuButton.Right)]
    public void The_side_of_the_pad_gives_the_direction(float x, float y, MenuButton expected) =>
        Assert.Equal(expected, TouchLayout.MenuButtonAt(TouchLayout.MenuPad + new Vector2(x, y)));

    [Fact]
    public void The_middle_of_the_pad_and_the_rows_are_not_buttons()
    {
        Assert.Null(TouchLayout.MenuButtonAt(TouchLayout.MenuPad));
        for (var y = 0f; y < 720f; y += 4f)
        {
            Assert.Null(TouchLayout.MenuButtonAt(new Vector2(TouchLayout.RowsStart, y)));
            Assert.Null(TouchLayout.MenuButtonAt(new Vector2(TouchLayout.RowsStart + TouchLayout.MenuRoom, y)));
        }
    }

    [Fact]
    public void A_button_counts_once_per_press()
    {
        Assert.Equal(MenuButton.Confirm, TouchLayout.PressedMenuButton(new[] { new TouchPoint(1, true, TouchLayout.MenuConfirm) }));
        Assert.Equal(MenuButton.Back, TouchLayout.PressedMenuButton(new[] { new TouchPoint(1, true, TouchLayout.MenuBack) }));
        Assert.Null(TouchLayout.PressedMenuButton(new[] { new TouchPoint(1, false, TouchLayout.MenuConfirm) }));
    }

    [Fact]
    public void Lowered_buttons_are_pressed_where_they_are_drawn()
    {
        var lowered = new[] { new TouchPoint(1, true, TouchLayout.MenuPad + new Vector2(0f, 60f + TouchLayout.LowMenuShift)) };

        Assert.Equal(MenuButton.Down, TouchLayout.PressedMenuButton(lowered, TouchLayout.LowMenuShift));
        Assert.True(TouchLayout.MenuPad.Y + TouchLayout.LowMenuShift + TouchLayout.MenuPadRadius <= 720f);
        Assert.True(TouchLayout.MenuConfirm.Y + TouchLayout.LowMenuShift + TouchLayout.MenuConfirmRadius <= 720f);
    }
}
