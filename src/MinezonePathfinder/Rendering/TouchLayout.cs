using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using MinezonePathfinder.Input;

namespace MinezonePathfinder.Rendering;

/// <summary>Buttons that menus show on the screen for fingers, like the ones of an arcade cabinet.</summary>
public enum MenuButton
{
    /// <summary>Previous row.</summary>
    Up,

    /// <summary>Next row.</summary>
    Down,

    /// <summary>Previous value of the row.</summary>
    Left,

    /// <summary>Next value of the row.</summary>
    Right,

    /// <summary>Choose the row.</summary>
    Confirm,

    /// <summary>Leave the screen.</summary>
    Back,
}

/// <summary>
/// Where the on-screen buttons of the touch controls sit, on the 1280x720 virtual screen.
/// Shared by the drawing and the input, so what is seen is what is touched.
/// </summary>
public static class TouchLayout
{
    /// <summary>Center of the pause button: in the corner, on the bar.</summary>
    public static readonly Vector2 Pause = new(1240f, 38f);

    /// <summary>Drawn radius of the pause button.</summary>
    public const float PauseRadius = 26f;

    /// <summary>Center of the scanner button: beside the board, under the right thumb.</summary>
    public static readonly Vector2 Scanner = new(1230f, 330f);

    /// <summary>Center of the flag button, under the other one.</summary>
    public static readonly Vector2 Flag = new(1230f, 440f);

    /// <summary>Drawn radius of both tools. The largest board ends right before them.</summary>
    public const float ToolRadius = 40f;

    /// <summary>Center of the directional pad of the menus: under the left thumb, beside the rows.</summary>
    public static readonly Vector2 MenuPad = new(106f, 420f);

    /// <summary>Drawn radius of the directional pad.</summary>
    public const float MenuPadRadius = 96f;

    /// <summary>Center of the button that chooses the row: under the right thumb.</summary>
    public static readonly Vector2 MenuConfirm = new(1174f, 450f);

    /// <summary>Drawn radius of the button that chooses the row.</summary>
    public const float MenuConfirmRadius = 70f;

    /// <summary>Center of the button that leaves the screen: above the other one, and smaller.</summary>
    public static readonly Vector2 MenuBack = new(1174f, 290f);

    /// <summary>Drawn radius of the button that leaves the screen.</summary>
    public const float MenuBackRadius = 46f;

    /// <summary>How far down the menu buttons go on screens with something to read above a menu at the bottom.</summary>
    public const float LowMenuShift = 176f;

    /// <summary>Left edge of the widest menu.</summary>
    public const float RowsStart = 210f;

    /// <summary>Widest menu that leaves both sides to the buttons.</summary>
    public const float MenuRoom = 860f;

    /// <summary>The middle of the pad has no direction, so an indecisive tap does nothing.</summary>
    private const float MenuPadDeadZone = 18f;

    /// <summary>Fingers are imprecise: buttons react a little outside their drawing.</summary>
    private const float Margin = 22f;

    /// <summary>The same for the tools, which have the board on one side and each other above and below.</summary>
    private const float ToolMargin = 10f;

    /// <summary>The tool whose button is at a point, or <see cref="AimTool.None"/>.</summary>
    /// <param name="point">Position on the virtual screen.</param>
    public static AimTool ToolAt(Vector2 point) =>
        Vector2.Distance(point, Scanner) <= ToolRadius + ToolMargin ? AimTool.Scanner
        : Vector2.Distance(point, Flag) <= ToolRadius + ToolMargin ? AimTool.Flag
        : AimTool.None;

    /// <summary>True if a point touches the pause button.</summary>
    /// <param name="point">Position on the virtual screen.</param>
    public static bool IsOnPause(Vector2 point) => Vector2.Distance(point, Pause) <= PauseRadius + Margin;

    /// <summary>The menu button that a finger has just pressed, or null.</summary>
    /// <param name="touches">Fingers currently on the screen.</param>
    /// <param name="shift">How far down the buttons are drawn (0 or <see cref="LowMenuShift"/>).</param>
    public static MenuButton? PressedMenuButton(IReadOnlyList<TouchPoint> touches, float shift = 0f)
    {
        foreach (var touch in touches)
        {
            if (touch.Started && MenuButtonAt(touch.Position - new Vector2(0f, shift)) is { } button)
            {
                return button;
            }
        }

        return null;
    }

    /// <summary>
    /// The menu button at a point, or null. The pad is one large circle: the direction is the
    /// side of its center that was touched, so there are no gaps between the arrows.
    /// </summary>
    /// <param name="point">Position on the virtual screen, for buttons that are not shifted.</param>
    public static MenuButton? MenuButtonAt(Vector2 point)
    {
        if (Vector2.Distance(point, MenuConfirm) <= MenuConfirmRadius + Margin)
        {
            return MenuButton.Confirm;
        }

        if (Vector2.Distance(point, MenuBack) <= MenuBackRadius + Margin)
        {
            return MenuButton.Back;
        }

        var side = point - MenuPad;
        if (side.Length() is < MenuPadDeadZone or > MenuPadRadius)
        {
            return null;
        }

        return MathF.Abs(side.X) > MathF.Abs(side.Y)
            ? side.X < 0f ? MenuButton.Left : MenuButton.Right
            : side.Y < 0f ? MenuButton.Up : MenuButton.Down;
    }
}
