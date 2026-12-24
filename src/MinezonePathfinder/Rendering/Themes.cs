using Microsoft.Xna.Framework;
using MinezonePathfinder.Settings;

namespace MinezonePathfinder.Rendering;

/// <summary>
/// Colors of the menus and the HUD. Scenes ask the <see cref="Renderer"/> for its current
/// theme instead of hard-coding colors, so switching themes is instant. The minefield keeps its
/// own colors (see <see cref="BoardArt"/>), so numbers look the same in every theme.
/// </summary>
/// <param name="Background">Screen background.</param>
/// <param name="Panel">Boxes drawn over everything else (HUD bar, cards).</param>
/// <param name="Line">Quiet decorations and outlines.</param>
/// <param name="Text">Main text.</param>
/// <param name="TextDim">Secondary text (hints, locked items).</param>
/// <param name="Accent">Highlights: selected menu row, titles, stars.</param>
/// <param name="Good">Good news: route open, checkpoint reached.</param>
/// <param name="Bad">Bad news: explosions, nothing left.</param>
public sealed record Theme(
    Color Background,
    Color Panel,
    Color Line,
    Color Text,
    Color TextDim,
    Color Accent,
    Color Good,
    Color Bad);

/// <summary>The available themes, indexed by <see cref="ThemeId"/>.</summary>
public static class ThemeCatalog
{
    /// <summary>Returns the colors of a theme.</summary>
    /// <param name="id">Which theme.</param>
    public static Theme Get(ThemeId id) => id switch
    {
        ThemeId.RetroGreen => new Theme(
            new Color(6, 18, 10), new Color(14, 34, 20), new Color(40, 90, 52), new Color(170, 255, 170),
            new Color(90, 150, 100), new Color(220, 255, 120), new Color(120, 255, 140), new Color(255, 150, 90)),
        ThemeId.Sunset => new Theme(
            new Color(38, 16, 46), new Color(56, 26, 66), new Color(110, 64, 120), new Color(255, 232, 220),
            new Color(190, 150, 170), new Color(255, 176, 84), new Color(140, 230, 150), new Color(255, 92, 122)),
        ThemeId.Paper => new Theme(
            new Color(238, 233, 220), new Color(250, 247, 238), new Color(196, 186, 166), new Color(40, 40, 48),
            new Color(118, 110, 100), new Color(214, 90, 36), new Color(40, 140, 70), new Color(196, 44, 72)),
        _ => new Theme(
            new Color(20, 24, 17), new Color(32, 38, 27), new Color(74, 84, 58), new Color(236, 236, 220),
            new Color(156, 162, 136), new Color(255, 190, 74), new Color(136, 220, 116), new Color(255, 112, 88)),
    };
}
