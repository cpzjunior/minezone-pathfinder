using System;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.Xna.Framework;
using MinezonePathfinder.Core.Campaign;
using MinezonePathfinder.Core.Generation;
using MinezonePathfinder.Core.Rules;
using MinezonePathfinder.Rendering;
using MinezonePathfinder.UI;

namespace MinezonePathfinder.Scenes;

/// <summary>
/// The page before a mission: what is new, the equipment and the star goals. The map is built
/// meanwhile, a little in each frame, so a crowded quick mission never freezes the game.
/// </summary>
public sealed class BriefingScene : Scene
{
    /// <summary>Widest the texts may be.</summary>
    internal const float TextWidth = 1000f;

    /// <summary>Text size of the story and of the tip.</summary>
    internal const float TextScale = 0.7f;

    /// <summary>Text size of the star goals.</summary>
    internal const float StarsScale = 0.62f;

    /// <summary>The same with the buttons for fingers on the screen.</summary>
    internal const float TouchStarsScale = 0.54f;

    /// <summary>Share of a frame (16.7 ms) spent building the map.</summary>
    private static readonly TimeSpan BuildTime = TimeSpan.FromMilliseconds(9);

    private readonly IEnumerator<MissionMap?> _search;
    private readonly MissionSetup _setup;
    private readonly Menu _menu;
    private MissionMap? _map;

    /// <summary>Starts building the map.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="setup">What to play.</param>
    public BriefingScene(GameServices services, MissionSetup setup)
        : base(services)
    {
        _setup = setup;
        _search = MapGenerator.Search(setup.Rules, setup.Seed).GetEnumerator();
        _menu = new Menu { Top = 560f, RowHeight = 50f, OnBack = GoBack }
            .Add(new ButtonItem(() => Text.Get(_map is null ? "briefing.preparing" : "briefing.start"), Start, enabled: () => _map is not null))
            .Add(new ButtonItem(() => Text.Get("briefing.back"), GoBack));
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        Services.Backdrop.Update(deltaSeconds);
        BuildMap();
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

        if (_map is { } map)
        {
            // With a finger, the buttons of the menu stand on both sides of this line.
            var scale = Input.UsingTouch ? TouchStarsScale : StarsScale;
            renderer.DrawText(font, Text.Format("briefing.stars", map.ParSteps, map.ParScans), new Vector2(640f, 510f), theme.Accent, TextAlign.Center, scale);
        }

        _menu.Draw(renderer);
        ScreenDrawing.DrawFooter(renderer, Services.Hint("menu.hint"));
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

        if (_map?.StepLimit is { } limit)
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

    /// <summary>Works on the map for a moment, until it is ready.</summary>
    private void BuildMap()
    {
        var start = Stopwatch.GetTimestamp();
        while (_map is null && Stopwatch.GetElapsedTime(start) < BuildTime && _search.MoveNext())
        {
            _map = _search.Current;
        }
    }

    private void Start()
    {
        if (_map is { } map)
        {
            Services.Scenes.Switch(new MissionScene(Services, _setup, map));
        }
    }

    private void GoBack() => Services.Scenes.Switch(_setup.ReturnTo);
}
