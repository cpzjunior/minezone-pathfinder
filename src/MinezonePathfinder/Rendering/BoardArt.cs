using System;
using System.Globalization;
using Microsoft.Xna.Framework;
using MinezonePathfinder.Core.Board;
using MinezonePathfinder.Core.Rules;

namespace MinezonePathfinder.Rendering;

/// <summary>
/// Draws the minefield with primitive shapes. Sizes are fractions of the square, so the same
/// drawings work on a small board, on a large one and as icons on the help screen.
/// </summary>
public static class BoardArt
{
    private static readonly Color HiddenSoil = new(106, 114, 76);
    private static readonly Color HiddenSoilOdd = new(98, 106, 70);
    private static readonly Color OpenSoil = new(206, 194, 160);
    private static readonly Color OpenSoilOdd = new(198, 186, 152);
    private static readonly Color Warning = new(226, 132, 40);
    private static readonly Color Dark = new(34, 32, 28);
    private static readonly Color Steel = new(118, 122, 122);
    private static readonly Color Green = new(60, 160, 80);
    private static readonly Color Blue = new(60, 130, 210);
    private static readonly Color Red = new(208, 52, 44);

    private static readonly Color[] NumberColors =
    {
        Color.Transparent,
        new(28, 84, 176),
        new(26, 112, 48),
        new(186, 36, 36),
        new(96, 44, 150),
        new(136, 60, 12),
        new(0, 106, 116),
        new(30, 30, 30),
        new(90, 90, 90),
    };

    /// <summary>Draws one square with everything on it, except the operator.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="area">Area of the square.</param>
    /// <param name="info">What is known about it.</param>
    /// <param name="odd">True on the darker squares of the checkerboard.</param>
    /// <param name="lit">False when it is too dark to read the number.</param>
    public static void DrawCell(Renderer renderer, Rectangle area, CellInfo info, bool odd, bool lit)
    {
        var center = area.Center.ToVector2();
        var unit = area.Width;
        switch (info.Status)
        {
            case CellStatus.Ruin:
                DrawRuin(renderer, area);
                break;
            case CellStatus.Crater:
                renderer.FillRect(area, odd ? OpenSoilOdd : OpenSoil);
                renderer.FillCircle(center, unit * 0.44f, new Color(120, 100, 76));
                renderer.FillCircle(center, unit * 0.34f, new Color(66, 54, 44));
                renderer.FillCircle(center, unit * 0.2f, Dark);
                break;
            case CellStatus.Open:
                renderer.FillRect(area, odd ? OpenSoilOdd : OpenSoil);
                DrawGround(renderer, area, info);
                break;
            default:
                renderer.FillRect(area, odd ? HiddenSoilOdd : HiddenSoil);

                // A light and a dark edge make unopened squares look raised.
                var edge = Math.Max(2, unit / 14);
                renderer.FillRect(area.X, area.Y, unit, edge, Color.White * 0.16f);
                renderer.FillRect(area.X, area.Y, edge, unit, Color.White * 0.1f);
                renderer.FillRect(area.X, area.Bottom - edge, unit, edge, Color.Black * 0.28f);
                renderer.FillRect(area.Right - edge, area.Y, edge, unit, Color.Black * 0.2f);
                DrawGround(renderer, area, info);
                break;
        }

        if (info.Status is not (CellStatus.Ruin or CellStatus.Crater))
        {
            DrawLandmark(renderer, area, info.Landmark);
        }

        if (info.Status == CellStatus.Mine)
        {
            DrawMine(renderer, center, unit * 0.27f, Red);
        }
        else if (info.Flagged)
        {
            DrawFlag(renderer, center, unit * 0.32f);
        }
        else if (info.Number > 0 && lit)
        {
            DrawNumber(renderer, area, info);
        }

        if (!lit)
        {
            renderer.FillRect(area, new Color(8, 12, 26) * 0.62f);
        }

        renderer.DrawRectOutline(area, Color.Black * 0.16f, 1);
    }

    /// <summary>Draws a mine.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="center">Center.</param>
    /// <param name="radius">Radius of the body.</param>
    /// <param name="light">Color of the light on top.</param>
    public static void DrawMine(Renderer renderer, Vector2 center, float radius, Color light)
    {
        for (var i = 0; i < 4; i++)
        {
            renderer.FillRotatedRect(center, new Vector2(radius * 2.7f, radius * 0.32f), i * MathF.PI / 4f, Dark);
        }

        renderer.FillCircle(center, radius, new Color(56, 56, 52));
        renderer.FillCircle(center, radius * 0.72f, Dark);
        renderer.FillCircle(center, radius * 0.34f, light);
    }

    /// <summary>Draws a flag on a pole.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="center">Center of the drawing.</param>
    /// <param name="height">Half of the height of the pole.</param>
    public static void DrawFlag(Renderer renderer, Vector2 center, float height)
    {
        var pole = center.X - height * 0.45f;
        renderer.FillRect(pole, center.Y - height, height * 0.16f, height * 2f, Dark);

        // Horizontal strips that get shorter: a triangle without a triangle primitive.
        const int strips = 9;
        for (var i = 0; i < strips; i++)
        {
            var share = 1f - MathF.Abs(i - strips / 2) / (strips / 2 + 1f);
            renderer.FillRect(pole + height * 0.16f, center.Y - height + i * height * 1.1f / strips, height * 1.2f * share, height * 1.1f / strips + 0.5f, Red);
        }
    }

    /// <summary>Draws the operator seen from above: helmet, backpack and the detector ahead.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="center">Center.</param>
    /// <param name="unit">Side of a square.</param>
    /// <param name="facing">Where the operator looks.</param>
    /// <param name="time">Seconds, to swing the detector.</param>
    /// <param name="armored">True to show the armor.</param>
    public static void DrawOperator(Renderer renderer, Vector2 center, float unit, Direction facing, float time, bool armored)
    {
        unit *= 1.25f;
        var angle = facing switch
        {
            Direction.Up => -MathF.PI / 2f,
            Direction.Down => MathF.PI / 2f,
            Direction.Left => MathF.PI,
            _ => 0f,
        };
        var forward = new Vector2(MathF.Cos(angle), MathF.Sin(angle));
        var swing = angle + MathF.Sin(time * 3f) * 0.3f;
        var tip = center + new Vector2(MathF.Cos(swing), MathF.Sin(swing)) * unit * 0.4f;

        renderer.FillCircle(center + new Vector2(2f, 3f), unit * 0.33f, Color.Black * 0.3f);
        renderer.DrawLine(center, tip, unit * 0.06f, Steel);
        renderer.DrawRing(tip, unit * 0.1f, unit * 0.05f, new Color(240, 200, 80));
        renderer.FillRotatedRect(center - forward * unit * 0.2f, new Vector2(unit * 0.22f, unit * 0.36f), angle, new Color(70, 62, 44));
        renderer.FillRotatedRect(center, new Vector2(unit * 0.3f, unit * 0.56f), angle, new Color(64, 92, 150));
        if (armored)
        {
            renderer.DrawRing(center, unit * 0.33f, unit * 0.05f, new Color(130, 210, 255));
        }

        renderer.FillCircle(center, unit * 0.2f, new Color(44, 66, 112));
        renderer.FillCircle(center, unit * 0.16f, new Color(92, 128, 196));
        renderer.FillCircle(center + forward * unit * 0.07f, unit * 0.06f, new Color(230, 240, 255));
    }

    /// <summary>Marks a square with four corners, for the aim and the mouse.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="area">Area to mark.</param>
    /// <param name="color">Color of the marks.</param>
    public static void DrawReticle(Renderer renderer, Rectangle area, Color color)
    {
        var length = area.Width / 3;
        const int width = 4;
        foreach (var x in new[] { area.X, area.Right - length })
        {
            renderer.FillRect(x, area.Y, length, width, color);
            renderer.FillRect(x, area.Bottom - width, length, width, color);
        }

        foreach (var y in new[] { area.Y, area.Bottom - length })
        {
            renderer.FillRect(area.X, y, width, length, color);
            renderer.FillRect(area.Right - width, y, width, length, color);
        }
    }

    private static void DrawNumber(Renderer renderer, Rectangle area, CellInfo info)
    {
        var font = renderer.UiFont;
        var scale = area.Width / 52f;
        var center = area.Center.ToVector2();
        var text = info.Number.ToString(CultureInfo.InvariantCulture);
        if (info.Unstable || info.Landmark != Landmark.None)
        {
            // Something is drawn underneath: a light disc keeps the number readable.
            renderer.FillCircle(center, area.Width * 0.27f, OpenSoil * 0.94f);
            scale *= 0.85f;
        }

        renderer.DrawTextCentered(font, text, center, NumberColors[info.Number], scale);
    }

    private static void DrawGround(Renderer renderer, Rectangle area, CellInfo info)
    {
        if (!info.Unstable)
        {
            return;
        }

        // Hazard stripes; once crossed, the square turns red and shows the cracks.
        var unit = area.Width;
        var color = info.Cracked ? Red : Warning;
        renderer.FillRect(area, color * 0.22f);
        for (var i = 1; i < 6; i++)
        {
            var offset = unit * i / 3f;
            var from = new Vector2(area.X + MathF.Max(0f, offset - unit), area.Y + MathF.Min(unit, offset));
            var to = new Vector2(area.X + MathF.Min(unit, offset), area.Y + MathF.Max(0f, offset - unit));
            renderer.DrawLine(from, to, unit * 0.07f, color * 0.75f);
        }

        if (!info.Cracked)
        {
            return;
        }

        var points = new[] { new Vector2(0.05f, 0.35f), new Vector2(0.3f, 0.5f), new Vector2(0.42f, 0.28f), new Vector2(0.62f, 0.62f), new Vector2(0.95f, 0.55f) };
        for (var i = 1; i < points.Length; i++)
        {
            renderer.DrawLine(area.Location.ToVector2() + points[i - 1] * unit, area.Location.ToVector2() + points[i] * unit, unit * 0.07f, Dark);
        }
    }

    private static void DrawRuin(Renderer renderer, Rectangle area)
    {
        renderer.FillRect(area, new Color(58, 58, 56));
        var row = area.Height / 3f;
        for (var i = 0; i < 3; i++)
        {
            var split = area.Width * (i % 2 == 0 ? 0.6f : 0.35f);
            var y = area.Y + i * row + 1f;
            renderer.FillRect(area.X + 1f, y, split - 2f, row - 2f, Steel);
            renderer.FillRect(area.X + split + 1f, y, area.Width - split - 2f, row - 2f, new Color(102, 106, 106));
        }
    }

    private static void DrawLandmark(Renderer renderer, Rectangle area, Landmark landmark)
    {
        var center = area.Center.ToVector2();
        var unit = area.Width;
        switch (landmark)
        {
            case Landmark.Start:
                renderer.DrawRing(center, unit * 0.4f, unit * 0.06f, Steel);
                break;
            case Landmark.Goal:
                renderer.FillRect(area, Green * 0.55f);
                renderer.DrawRectOutline(area, Green, Math.Max(3, unit / 12));
                renderer.FillCircle(center, unit * 0.32f, Color.White);
                renderer.FillCircle(center, unit * 0.24f, Green);
                renderer.FillCircle(center, unit * 0.1f, Color.White);
                break;
            case Landmark.Checkpoint:
                renderer.FillRotatedRect(center, new Vector2(unit * 0.58f, unit * 0.58f), MathF.PI / 4f, Color.White);
                renderer.FillRotatedRect(center, new Vector2(unit * 0.46f, unit * 0.46f), MathF.PI / 4f, Blue);
                renderer.FillCircle(center, unit * 0.09f, Color.White);
                break;
            case Landmark.Supply:
                renderer.FillRect(center.X - unit * 0.3f, center.Y - unit * 0.3f, unit * 0.6f, unit * 0.6f, new Color(112, 74, 36));
                renderer.FillRect(center.X - unit * 0.25f, center.Y - unit * 0.25f, unit * 0.5f, unit * 0.5f, new Color(176, 124, 66));
                renderer.FillRect(center.X - unit * 0.05f, center.Y - unit * 0.17f, unit * 0.1f, unit * 0.34f, Color.White);
                renderer.FillRect(center.X - unit * 0.17f, center.Y - unit * 0.05f, unit * 0.34f, unit * 0.1f, Color.White);
                break;
        }
    }
}
