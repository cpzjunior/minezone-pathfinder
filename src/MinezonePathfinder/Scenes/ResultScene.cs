using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using MinezonePathfinder.Audio;
using MinezonePathfinder.Core.Campaign;
using MinezonePathfinder.Core.Rules;
using MinezonePathfinder.Rendering;
using MinezonePathfinder.UI;

namespace MinezonePathfinder.Scenes;

/// <summary>
/// After a mission: what happened, the numbers, the stars (revealed one by one) and what was
/// unlocked. The progress is recorded and saved when the screen opens.
/// </summary>
public sealed class ResultScene : Scene
{
    /// <summary>Pause between two stars appearing.</summary>
    private const float StarInterval = 0.45f;

    /// <summary>Distance between the stars, wide enough for the longest label under them.</summary>
    internal const float StarSpacing = 200f;

    /// <summary>Text size of the star labels.</summary>
    internal const float StarLabelScale = 0.5f;

    private readonly MissionSetup _setup;
    private readonly MissionResult _result;
    private readonly CampaignUpdate? _update;
    private readonly Menu _menu;
    private float _time;
    private int _starsShown;

    /// <summary>Records the result and builds the screen.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="setup">What was played.</param>
    /// <param name="map">The map, to try it again.</param>
    /// <param name="result">How it ended.</param>
    public ResultScene(GameServices services, MissionSetup setup, MissionMap map, MissionResult result)
        : base(services)
    {
        _setup = setup;
        _result = result;
        if (setup.Mission is { } played)
        {
            _update = Services.Campaign.Record(played, result);
            Services.SaveCampaign();
        }

        _menu = new Menu { Top = 520f, Width = 760f, RowHeight = 48f, TextScale = 0.85f, OnBack = GoBack };
        if (result.Won && setup.Mission is { } id && MissionCatalog.Next(id) is { } next)
        {
            _menu.Add(new ButtonItem(
                () => Text.Format("result.next", Text.Get($"mission.{next}")),
                () => Services.Scenes.Switch(new BriefingScene(Services, MissionSetup.ForCampaign(next, setup.ReturnTo)))));
        }

        _menu.Add(new ButtonItem(() => Text.Get("result.retry"), () => Services.Scenes.Switch(new MissionScene(Services, setup, map))));
        if (setup.Mission is null)
        {
            _menu.Add(new ButtonItem(
                () => Text.Get("result.newMap"),
                () => Services.Scenes.Switch(new BriefingScene(Services, setup with { Seed = GameServices.NewSeed() }))));
        }

        _menu.Add(new ButtonItem(() => Text.Get("result.back"), GoBack));
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        _time += deltaSeconds;
        Services.Backdrop.Update(deltaSeconds);

        var due = Math.Min(_result.Stars, (int)((_time - 0.4f) / StarInterval) + 1);
        if (_time > 0.4f && due > _starsShown)
        {
            _starsShown = due;
            Services.Audio.Play(SoundCue.Star, pitch: 0.15f * _starsShown);
        }

        _menu.Update(Input, Services.Audio);
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        Services.Backdrop.Draw(renderer);
        var theme = renderer.Theme;
        var font = renderer.UiFont;

        renderer.DrawText(renderer.TitleFont, Text.Get($"end.{_result.Cause}"), new Vector2(640f, 40f), _result.Won ? theme.Good : theme.Bad, TextAlign.Center, 0.8f);
        renderer.DrawWrapped(font, Text.Get(ReasonKey()), 640f, 125f, 1000f, theme.Text, 0.7f);
        DrawStars(renderer);

        var y = 330f;
        foreach (var line in Stats())
        {
            renderer.DrawText(font, line, new Vector2(640f, y), theme.Text, TextAlign.Center, 0.75f);
            y += 34f;
        }

        var news = News();
        if (news.Count > 0)
        {
            renderer.DrawText(font, string.Join("  ·  ", news), new Vector2(640f, 470f), theme.Accent, TextAlign.Center, Input.UsingTouch ? 0.55f : 0.65f);
        }

        _menu.Draw(renderer);
        ScreenDrawing.DrawFooter(renderer, Services.Hint("menu.hint"));
    }

    /// <summary>The three stars. Each one has its own place, so a missing star shows what to improve.</summary>
    private void DrawStars(Renderer renderer)
    {
        var stars = new[] { ("result.star.arrival", _result.ArrivalStar), ("result.star.route", _result.RouteStar), ("result.star.thrift", _result.ThriftStar) };
        var earnedSoFar = 0;
        for (var i = 0; i < stars.Length; i++)
        {
            var (label, earned) = stars[i];
            earnedSoFar += earned ? 1 : 0;
            var shown = earned && earnedSoFar <= _starsShown;
            var center = new Vector2(640f + (i - 1) * StarSpacing, 235f);
            ScreenDrawing.DrawStar(renderer, center, 26f, shown ? renderer.Theme.Accent : renderer.Theme.Line);
            renderer.DrawText(renderer.UiFont, Text.Get(label), center + new Vector2(0f, 36f), shown ? renderer.Theme.Accent : renderer.Theme.TextDim, TextAlign.Center, StarLabelScale);
        }
    }

    private IEnumerable<string> Stats()
    {
        yield return Text.Format("result.steps", _result.Steps, _result.ParSteps);
        yield return Text.Format("result.scans", _result.ScansUsed, _result.ParScans);
        if (_result.Hits > 0)
        {
            yield return Text.Format("result.hits", _result.Hits);
        }
    }

    private List<string> News()
    {
        var news = new List<string>();
        if (_update is { NewBestSteps: true })
        {
            news.Add(Text.Get("result.newBest"));
        }

        if (_update?.Unlocked is { } unlocked)
        {
            news.Add(Text.Format("result.unlocked", Text.Get($"mission.{unlocked}")));
        }

        return news;
    }

    /// <summary>The last mission has its own epilogue; other endings depend on the cause.</summary>
    private string ReasonKey() => _result.Won && _setup.Mission is { } id && MissionCatalog.Next(id) is null
        ? "end.campaign"
        : $"end.{_result.Cause}.detail";

    private void GoBack() => Services.Scenes.Switch(_setup.ReturnTo);
}
