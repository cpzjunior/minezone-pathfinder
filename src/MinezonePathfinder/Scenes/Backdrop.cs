using System;
using Microsoft.Xna.Framework;
using MinezonePathfinder.Rendering;

namespace MinezonePathfinder.Scenes;

/// <summary>
/// Dim "attract mode" behind the menus: a map grid with a radar sweep. Hidden contacts light up
/// when the beam passes over them and fade slowly.
/// </summary>
public sealed class Backdrop
{
    private const float SweepSpeed = 0.7f;
    private const int Contacts = 14;
    private const int GridStep = 80;

    private readonly int _width;
    private readonly int _height;
    private readonly Vector2 _center;
    private readonly Vector2[] _contacts = new Vector2[Contacts];
    private float _angle;

    /// <summary>Creates the backdrop for a screen size.</summary>
    /// <param name="width">Virtual screen width.</param>
    /// <param name="height">Virtual screen height.</param>
    public Backdrop(int width, int height)
    {
        _width = width;
        _height = height;
        _center = new Vector2(width / 2f, height / 2f);
        var random = new Random(12);
        for (var i = 0; i < Contacts; i++)
        {
            _contacts[i] = new Vector2(
                (random.Next(width / GridStep) + 0.5f) * GridStep,
                (random.Next(height / GridStep) + 0.5f) * GridStep);
        }
    }

    /// <summary>Turns the sweep.</summary>
    /// <param name="deltaSeconds">Frame duration.</param>
    public void Update(float deltaSeconds) => _angle = (_angle + SweepSpeed * deltaSeconds) % MathF.Tau;

    /// <summary>Draws the grid, the sweep and the contacts.</summary>
    /// <param name="renderer">Where to draw.</param>
    public void Draw(Renderer renderer)
    {
        var line = renderer.Theme.Line;
        for (var x = 0; x < _width; x += GridStep)
        {
            renderer.FillRect(x, 0f, 2f, _height, line * 0.25f);
        }

        for (var y = 0; y < _height; y += GridStep)
        {
            renderer.FillRect(0f, y, _width, 2f, line * 0.25f);
        }

        renderer.DrawRing(_center, 200f, 2f, line * 0.35f);
        renderer.DrawRing(_center, 420f, 2f, line * 0.3f);

        // The beam and a short fan of fading lines behind it.
        for (var i = 0; i < 24; i++)
        {
            var angle = _angle - i * 0.018f;
            var end = _center + new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * 760f;
            renderer.DrawLine(_center, end, 3f, renderer.Theme.Good * (0.14f * (1f - i / 24f)));
        }

        foreach (var contact in _contacts)
        {
            var offset = contact - _center;
            var behind = (_angle - MathF.Atan2(offset.Y, offset.X) + 2f * MathF.Tau) % MathF.Tau;
            var glow = MathF.Exp(-behind * 0.9f);
            renderer.FillCircle(contact, 9f, renderer.Theme.Bad * (0.4f * glow));
        }
    }
}

/// <summary>Drawing helpers shared by every screen.</summary>
public static class ScreenDrawing
{
    /// <summary>Darkens everything drawn so far, for overlays and pause screens.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="amount">0 (no change) to 1 (black).</param>
    public static void Dim(Renderer renderer, float amount = 0.65f) =>
        renderer.FillRect(0f, 0f, renderer.Width, renderer.Height, Color.Black * amount);

    /// <summary>Screen title in the standard position.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="title">Text of the title.</param>
    /// <param name="y">Top of the title.</param>
    public static void DrawTitle(Renderer renderer, string title, float y = 60f) =>
        renderer.DrawText(renderer.TitleFont, title, new Vector2(renderer.Width / 2f, y), renderer.Theme.Text, TextAlign.Center, 0.8f);

    /// <summary>Small dim text centered near the bottom of the screen (hints, help).</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="text">Text to draw.</param>
    /// <param name="y">Top of the text.</param>
    /// <param name="scale">Text size.</param>
    public static void DrawFooter(Renderer renderer, string text, float y = 665f, float scale = 0.7f) =>
        renderer.DrawText(renderer.UiFont, text, new Vector2(renderer.Width / 2f, y), renderer.Theme.TextDim, TextAlign.Center, scale);

    /// <summary>
    /// A five-pointed star: five arms made of strips that get narrower toward the tip. The fonts
    /// only have Latin-1 characters, so the stars on screen are drawn, not typed.
    /// </summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="center">Center of the star.</param>
    /// <param name="radius">Distance from the center to a tip.</param>
    /// <param name="color">Fill color.</param>
    public static void DrawStar(Renderer renderer, Vector2 center, float radius, Color color)
    {
        const int strips = 10;
        const float inner = 0.4f;
        for (var i = 0; i < 5; i++)
        {
            var angle = -MathF.PI / 2f + i * MathF.Tau / 5f;
            var direction = new Vector2(MathF.Cos(angle), MathF.Sin(angle));
            for (var strip = 0; strip < strips; strip++)
            {
                // From the center of the star to the tip; the base is as wide as the inner pentagon's side.
                var share = (strip + 0.5f) / strips;
                var width = radius * MathF.Min(inner * 1.176f, 1.176f * inner * (1f - share) / (1f - inner * 0.809f));
                renderer.FillRotatedRect(center + direction * radius * share, new Vector2(radius / strips + 0.7f, width), angle, color);
            }
        }
    }

    /// <summary>A row of stars: earned ones in the accent color, the rest dim.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="left">Center of the first star.</param>
    /// <param name="earned">Stars earned.</param>
    /// <param name="total">Stars in the row.</param>
    /// <param name="radius">Size of each star.</param>
    /// <param name="spacing">Distance between star centers; 0 packs them close together.</param>
    public static void DrawStarRow(Renderer renderer, Vector2 left, int earned, int total, float radius, float spacing = 0f)
    {
        var step = spacing > 0f ? spacing : radius * 2.4f;
        for (var i = 0; i < total; i++)
        {
            var color = i < earned ? renderer.Theme.Accent : renderer.Theme.Line;
            DrawStar(renderer, left + new Vector2(i * step, 0f), radius, color);
        }
    }
}
