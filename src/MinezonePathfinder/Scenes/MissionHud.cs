using System;
using System.Globalization;
using Microsoft.Xna.Framework;
using MinezonePathfinder.Core.Campaign;
using MinezonePathfinder.Core.Rules;
using MinezonePathfinder.Localization;
using MinezonePathfinder.Rendering;

namespace MinezonePathfinder.Scenes;

/// <summary>
/// The bar above the board: mission, scanner charges (also a button for the mouse), armor (if any), mines
/// left, checkpoints and steps.
/// </summary>
public static class MissionHud
{
    /// <summary>The scanner button.</summary>
    public static readonly Rectangle ScannerButton = new(430, 8, 190, 62);

    /// <summary>Width of a column of numbers.</summary>
    internal const float ColumnWidth = 140f;

    /// <summary>Text size of the labels.</summary>
    internal const float LabelScale = 0.45f;

    /// <summary>Draws the bar.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="text">Translations.</param>
    /// <param name="mission">The mission.</param>
    /// <param name="setup">What is being played.</param>
    /// <param name="scannerInHand">True while aiming the scanner.</param>
    /// <param name="hasPauseButton">True if the corner belongs to the pause button.</param>
    public static void Draw(Renderer renderer, Localizer text, Mission mission, MissionSetup setup, bool scannerInHand, bool hasPauseButton)
    {
        var theme = renderer.Theme;
        var font = renderer.UiFont;
        renderer.FillRect(0f, 0f, renderer.Width, BoardLayout.HudHeight, theme.Panel);
        renderer.FillRect(0f, BoardLayout.HudHeight - 3f, renderer.Width, 3f, theme.Line);

        renderer.DrawText(font, text.Get(setup.TitleKey), new Vector2(20f, 12f), theme.Text, TextAlign.Left, 0.75f);
        var subtitle = setup.Mission is { } id
            ? text.Format("briefing.number", MissionCatalog.NumberOf(id), MissionCatalog.All.Count)
            : text.Format("briefing.seed", setup.Seed);
        renderer.DrawText(font, subtitle, new Vector2(20f, 44f), theme.TextDim, TextAlign.Left, 0.55f);

        var scanColor = mission.ScansLeft == 0 ? theme.Bad : theme.Accent;
        renderer.FillRect(ScannerButton, theme.Accent * (scannerInHand ? 0.3f : 0.1f));
        renderer.DrawRectOutline(ScannerButton, scannerInHand ? theme.Accent : theme.Line, 2);
        DrawColumn(renderer, ScannerButton.Center.X, text.Get("hud.scans"), Number(mission.ScansLeft), scanColor);

        // Only quick missions can have armor; without it, the other columns move left.
        var x = 700f;
        if (mission.Rules.Armor > 0)
        {
            DrawColumn(renderer, x, text.Get("hud.armor"), Number(mission.ArmorLeft), mission.ArmorLeft > 0 ? theme.Text : theme.TextDim);
            x += ColumnWidth;
        }

        DrawColumn(renderer, x, text.Get("hud.mines"), Number(mission.LiveMines - mission.MarkedMines), theme.Text);
        if (mission.Rules.Checkpoints > 0)
        {
            var left = mission.Targets.Count == 1 && mission.Targets[0] == mission.Map.Field.Goal ? 0 : mission.Targets.Count;
            DrawColumn(renderer, x + ColumnWidth, text.Get("hud.checkpoints"), Number(left), left == 0 ? theme.Good : theme.Text);
        }

        x = hasPauseButton ? 1130f : 1190f;
        if (mission.Map.StepLimit is { } limit)
        {
            var left = Math.Max(0, limit - mission.Steps);
            DrawColumn(renderer, x, text.Get("hud.rations"), Number(left), left <= limit / 5 ? theme.Bad : theme.Text);
            return;
        }

        // The goal of the route star; the number dims once the star is out of reach.
        var par = mission.Map.ParSteps;
        DrawColumn(renderer, x, text.Get("hud.steps"), $"{Number(mission.Steps)}/{Number(par)}", mission.Steps <= par ? theme.Text : theme.TextDim);
    }

    private static void DrawColumn(Renderer renderer, float centerX, string label, string value, Color color)
    {
        renderer.DrawText(renderer.UiFont, label, new Vector2(centerX, 12f), renderer.Theme.TextDim, TextAlign.Center, LabelScale);
        renderer.DrawText(renderer.UiFont, value, new Vector2(centerX, 32f), color, TextAlign.Center, 0.9f);
    }

    private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);
}
