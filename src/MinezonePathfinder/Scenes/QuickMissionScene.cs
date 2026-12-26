using System;
using System.Threading.Tasks;
using MinezonePathfinder.Rendering;
using MinezonePathfinder.Settings;
using MinezonePathfinder.UI;

namespace MinezonePathfinder.Scenes;

/// <summary>Builds a mission from the player's choices, which are saved for the next time.</summary>
public sealed class QuickMissionScene : Scene
{
    private readonly IScene _back;
    private readonly Menu _menu;
    private readonly TextInputItem _seed;
    private Task<string?>? _seedQuestion;
    private float _time;

    /// <summary>Builds the menu.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="back">Scene to go back to.</param>
    public QuickMissionScene(GameServices services, IScene back)
        : base(services)
    {
        _back = back;
        var quick = services.Settings.QuickMission;
        _seed = new TextInputItem(() => Text.Get("quick.seed"), quick.Seed, QuickMissionSettings.MaxSeedDigits, char.IsAsciiDigit);

        _menu = new Menu { Top = 160f, Width = 860f, RowHeight = 54f, TextScale = 0.9f, OnBack = GoBack, OnTextFieldTapped = AskSeed }
            .Add(new ButtonItem(() => Text.Get("quick.start"), Start))
            .Add(new ChoiceItem<FieldSize>(() => Text.Get("quick.size"), Enum.GetValues<FieldSize>(), () => quick.Size, value => quick.Size = value, value => Text.Get($"size.{value}")))
            .Add(AmountItem("quick.mines", () => quick.Mines, value => quick.Mines = value))
            .Add(AmountItem("quick.scans", () => quick.Scans, value => quick.Scans = value))
            .Add(AmountItem("quick.unstable", () => quick.Unstable, value => quick.Unstable = value))
            .Add(new SliderItem(() => Text.Get("quick.armor"), () => quick.Armor, value => quick.Armor = value, 1, 0, QuickMissionSettings.MaxArmor, value => $"{value}"))
            .Add(_seed)
            .Add(new ButtonItem(() => Text.Get("quick.back"), GoBack));
    }

    /// <inheritdoc />
    public override void Exit()
    {
        Services.Settings.QuickMission.Seed = _seed.Text;
        Services.Settings.QuickMission.Sanitize();
        Services.SaveSettings();
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        _time += deltaSeconds;
        Services.Backdrop.Update(deltaSeconds);
        _seed.ShowCursor = _menu.Selected == _seed && _time % 1f < 0.5f;
        if (_seedQuestion is not null)
        {
            // The on-screen keyboard covers the game: wait for its answer.
            ReadSeedAnswer();
            return;
        }

        _menu.Update(Input, Services.Audio);
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        Services.Backdrop.Draw(renderer);
        ScreenDrawing.DrawTitle(renderer, Text.Get("quick.title"), 50f);
        _menu.Draw(renderer);
        ScreenDrawing.DrawFooter(renderer, Text.Get(_menu.Selected == _seed ? "quick.seed.help" : "quick.help"), 620f);
        ScreenDrawing.DrawFooter(renderer, Services.Hint("menu.hint"));
    }

    private ChoiceItem<Amount> AmountItem(string key, Func<Amount> get, Action<Amount> set) =>
        new(() => Text.Get(key), Enum.GetValues<Amount>(), get, set, value => Text.Get($"{key}.{value}"));

    /// <summary>Opens the on-screen keyboard, on systems that have one.</summary>
    private void AskSeed() => _seedQuestion = Services.Platform.AskTextAsync(Text.Get("quick.seed"), _seed.Text);

    /// <summary>Takes the answer of the on-screen keyboard once it arrives. The field drops what is not a digit.</summary>
    private void ReadSeedAnswer()
    {
        if (_seedQuestion is not { IsCompleted: true } question)
        {
            return;
        }

        _seedQuestion = null;

        // Null: cancelled. A failed question changes nothing either.
        if (question.IsCompletedSuccessfully && question.Result is { } seed)
        {
            _seed.Replace(seed);
        }
    }

    private void Start()
    {
        var quick = Services.Settings.QuickMission;
        quick.Seed = _seed.Text;
        Services.Scenes.Switch(new BriefingScene(Services, new MissionSetup(null, quick.ToRules(), quick.SeedOr(GameServices.NewSeed()), this)));
    }

    private void GoBack() => Services.Scenes.Switch(_back);
}
