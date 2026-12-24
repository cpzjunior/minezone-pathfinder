using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using MinezonePathfinder.Core.Campaign;
using MinezonePathfinder.Core.Generation;
using MinezonePathfinder.Core.Rules;
using MinezonePathfinder.Rendering;
using MinezonePathfinder.UI;

namespace MinezonePathfinder.Scenes;

/// <summary>
/// The page before a mission: what is new, the equipment and the star goals. The map is built in
/// the background meanwhile, so a crowded quick mission never freezes the window.
/// </summary>
public sealed class BriefingScene : Scene
{
    /// <summary>Widest the texts may be.</summary>
    internal const float TextWidth = 1000f;

    /// <summary>Text size of the story and of the tip.</summary>
    internal const float TextScale = 0.7f;

    private readonly MissionSetup _setup;
    private readonly Task<MissionMap> _map;
    private readonly Menu _menu;

    /// <summary>Starts building the map.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="setup">What to play.</param>
    public BriefingScene(GameServices services, MissionSetup setup)
        : base(services)
    {
        _setup = setup;
        _map = Task.Run(() => MapGenerator.Generate(setup.Rules, setup.Seed));
        _menu = new Menu { Top = 560f, RowHeight = 50f, OnBack = GoBack }
            .Add(new ButtonItem(() => Text.Get(_map.IsCompleted ? "briefing.start" : "briefing.preparing"), Start, enabled: () => _map.IsCompleted))
            .Add(new ButtonItem(() => Text.Get("briefing.back"), GoBack));
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        Services.Backdrop.Update(deltaSeconds);
        _menu.Update(Input, Services.Audio);
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        Services.Backdrop.Draw(renderer);
        var theme = renderer.Theme;
        var font = renderer.UiFont;
        var over = _setup.Mission is { } id
            ? Text.Format("briefing.number", MissionCatalog.NumberOf(id), MissionCatalog.All.Count)
            : Text.Format("briefing.seed", _setup.Seed);
        renderer.DrawText(font, over, new Vector2(640f, 40f), theme.Accent, TextAlign.Center, 0.75f);
        ScreenDrawing.DrawTitle(renderer, Text.Get(_setup.TitleKey), 70f);

        var y = 170f;
        if (_setup.Mission is { } mission)
        {
            y += renderer.DrawWrapped(font, Text.Get($"mission.{mission}.story"), 640f, y, TextWidth, theme.TextDim, TextScale) + 18f;
            y += renderer.DrawWrapped(font, Text.Get($"mission.{mission}.tip"), 640f, y, TextWidth, theme.Text, TextScale) + 22f;
        }
        else
        {
            y += renderer.DrawWrapped(font, Text.Get("quick.briefing"), 640f, y, TextWidth, theme.Text, TextScale) + 22f;
        }

        foreach (var line in Facts())
        {
            renderer.DrawText(font, line, new Vector2(640f, y), theme.Text, TextAlign.Center, 0.62f);
            y += 28f;
        }

        if (_map.IsCompletedSuccessfully)
        {
            var map = _map.Result;
            renderer.DrawText(font, Text.Format("briefing.stars", map.ParSteps, map.ParScans), new Vector2(640f, 510f), theme.Accent, TextAlign.Center, 0.62f);
        }

        _menu.Draw(renderer);
        ScreenDrawing.DrawFooter(renderer, Text.Get("menu.hint"));
    }

    /// <summary>The equipment and the special conditions, two per line.</summary>
    private List<string> Facts()
    {
        var rules = _setup.Rules;
        var facts = new List<string>
        {
            Text.Format("briefing.mines", rules.Mines),
            Text.Format("briefing.scans", rules.Scans, rules.ScanRange),
        };
        if (rules.Armor > 0)
        {
            facts.Add(Text.Format("briefing.armor", rules.Armor));
        }

        if (rules.VisionRadius > 0)
        {
            facts.Add(Text.Format("briefing.vision", rules.VisionRadius));
        }

        if (_map.IsCompletedSuccessfully && _map.Result.StepLimit is { } limit)
        {
            facts.Add(Text.Format("briefing.rations", limit));
        }

        var lines = new List<string>();
        for (var i = 0; i < facts.Count; i += 2)
        {
            lines.Add(string.Join("  ·  ", facts.GetRange(i, Math.Min(2, facts.Count - i))));
        }

        return lines;
    }

    private void Start() => Services.Scenes.Switch(new MissionScene(Services, _setup, _map.Result));

    private void GoBack() => Services.Scenes.Switch(_setup.ReturnTo);
}
