using System;
using System.Globalization;
using Microsoft.Xna.Framework;
using MinezonePathfinder.Core.Campaign;
using MinezonePathfinder.Rendering;
using MinezonePathfinder.UI;

namespace MinezonePathfinder.Scenes;

/// <summary>
/// The campaign: one row per mission with its stars, a panel about the highlighted one, and the
/// option to erase the progress.
/// </summary>
public sealed class CampaignScene : Scene
{
    private const float MenuTop = 104f;
    private const float RowHeight = 40f;
    private const float ConfirmSeconds = 3f;

    /// <summary>Width of the text in the panel.</summary>
    internal const float PanelTextWidth = 440f;

    /// <summary>Text size in the panel.</summary>
    internal const float PanelTextScale = 0.65f;

    private readonly IScene _back;
    private readonly Menu _menu;
    private float _resetConfirm;

    /// <summary>Builds the mission list.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="back">Scene to go back to.</param>
    public CampaignScene(GameServices services, IScene back)
        : base(services)
    {
        _back = back;
        _menu = new Menu { CenterX = 380f, Top = MenuTop, Width = 680f, RowHeight = RowHeight, TextScale = 0.7f, OnBack = GoBack };
        foreach (var mission in MissionCatalog.All)
        {
            var id = mission.Id;
            _menu.Add(new ButtonItem(
                () => $"{MissionCatalog.NumberOf(id).ToString("00", CultureInfo.InvariantCulture)}  {Text.Get($"mission.{id}")}",
                () => Services.Scenes.Switch(new BriefingScene(Services, MissionSetup.ForCampaign(id, this))),
                () => " ",
                () => Services.Campaign.IsUnlocked(id)));
        }

        _menu.Add(new ButtonItem(() => Text.Get(_resetConfirm > 0f ? "campaign.resetConfirm" : "campaign.reset"), Reset));
        _menu.Add(new ButtonItem(() => Text.Get("campaign.back"), GoBack));
    }

    /// <inheritdoc />
    public override void Enter()
    {
        // Start on the first mission still to win, where the player most likely wants to go.
        for (var i = MissionCatalog.All.Count - 1; i >= 0; i--)
        {
            if (Services.Campaign.IsUnlocked(MissionCatalog.All[i].Id))
            {
                _menu.Select(i);
                return;
            }
        }
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        _resetConfirm = MathF.Max(0f, _resetConfirm - deltaSeconds);
        Services.Backdrop.Update(deltaSeconds);
        _menu.Update(Input, Services.Audio);
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        Services.Backdrop.Draw(renderer);
        ScreenDrawing.DrawTitle(renderer, Text.Get("campaign.title"), 26f);
        _menu.Draw(renderer);

        // Stars on each row (drawn, because the fonts have no star character).
        for (var i = 0; i < MissionCatalog.All.Count; i++)
        {
            var id = MissionCatalog.All[i].Id;
            if (Services.Campaign.IsUnlocked(id))
            {
                var y = MenuTop + i * RowHeight + (RowHeight - 8f) / 2f;
                ScreenDrawing.DrawStarRow(renderer, new Vector2(640f, y), Services.Campaign.RecordOf(id).Stars, MissionCatalog.StarsPerMission, 10f);
            }
        }

        DrawPanel(renderer);
        ScreenDrawing.DrawFooter(renderer, Text.Get("menu.hint"), 678f);
    }

    /// <summary>The right-hand panel: what the highlighted mission is about, and its records.</summary>
    private void DrawPanel(Renderer renderer)
    {
        var theme = renderer.Theme;
        var font = renderer.UiFont;
        var panel = new Rectangle(760, 104, 480, 552);
        renderer.FillRect(panel, theme.Panel * 0.9f);
        renderer.DrawRectOutline(panel, theme.Line, 2);

        var centerX = panel.Center.X;
        ScreenDrawing.DrawStar(renderer, new Vector2(centerX - 60f, 140f), 16f, theme.Accent);
        renderer.DrawText(font, $"{Services.Campaign.TotalStars}/{MissionCatalog.MaxStars}", new Vector2(centerX - 36f, 124f), theme.Text, TextAlign.Left, 0.9f);

        var index = _menu.SelectedIndex;
        if (index >= MissionCatalog.All.Count)
        {
            var key = index == MissionCatalog.All.Count ? "campaign.reset.help" : "campaign.help";
            renderer.DrawWrapped(font, Text.Get(key), centerX, 200f, PanelTextWidth, theme.TextDim, PanelTextScale);
            return;
        }

        var id = MissionCatalog.All[index].Id;
        renderer.DrawText(font, Text.Get($"mission.{id}"), new Vector2(centerX, 190f), theme.Accent, TextAlign.Center, 0.85f);
        if (!Services.Campaign.IsUnlocked(id))
        {
            renderer.DrawWrapped(font, Text.Get("campaign.locked"), centerX, 245f, PanelTextWidth, theme.TextDim, PanelTextScale);
            return;
        }

        renderer.DrawWrapped(font, Text.Get($"mission.{id}.story"), centerX, 245f, PanelTextWidth, theme.Text, PanelTextScale);
        var record = Services.Campaign.RecordOf(id);
        if (record.Attempts > 0)
        {
            renderer.DrawText(font, Text.Format("campaign.attempts", record.Wins, record.Attempts), new Vector2(centerX, 570f), theme.TextDim, TextAlign.Center, 0.62f);
        }

        if (record.Wins > 0)
        {
            renderer.DrawText(font, Text.Format("campaign.best", record.BestSteps), new Vector2(centerX, 604f), theme.Text, TextAlign.Center, 0.62f);
        }
    }

    /// <summary>First press asks for confirmation; the second, within a few seconds, erases the progress.</summary>
    private void Reset()
    {
        if (_resetConfirm <= 0f)
        {
            _resetConfirm = ConfirmSeconds;
            return;
        }

        _resetConfirm = 0f;
        Services.ResetCampaign();
        _menu.Select(0);
    }

    private void GoBack() => Services.Scenes.Switch(_back);
}
