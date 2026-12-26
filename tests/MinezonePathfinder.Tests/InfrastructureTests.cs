using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using MinezonePathfinder.Audio;
using MinezonePathfinder.Core.Campaign;
using MinezonePathfinder.Core.Events;
using MinezonePathfinder.Core.Rules;
using MinezonePathfinder.Input;
using MinezonePathfinder.Localization;
using MinezonePathfinder.Rendering;
using MinezonePathfinder.Scenes;
using MinezonePathfinder.Settings;
using Xunit;

namespace MinezonePathfinder.Tests;

public class EventBusTests
{
    private sealed record Ping(int Value);

    [Fact]
    public void Subscribers_receive_events_until_disposed()
    {
        var bus = new EventBus();
        var received = new List<int>();
        var subscription = bus.Subscribe<Ping>(ping => received.Add(ping.Value));

        bus.Publish(new Ping(1));
        subscription.Dispose();
        bus.Publish(new Ping(2));

        Assert.Equal(new[] { 1 }, received);
    }

    [Fact]
    public void Publishing_without_subscribers_is_a_no_op()
    {
        new EventBus().Publish(new Ping(1));
    }
}

public class LocalizationTests
{
    private static string LangFile(string code) => Path.Combine(AppContext.BaseDirectory, "Lang", $"{code}.json");

    private static IReadOnlyDictionary<string, string> Table(string code)
    {
        using var stream = File.OpenRead(LangFile(code));
        return Localizer.ParseTable(stream);
    }

    private static Localizer LoadLocalizer(string code) =>
        Localizer.Load(language => File.OpenRead(LangFile(language)), code);

    /// <summary>The sprite fonts contain Basic Latin and Latin-1 only (see Content/Fonts/*.spritefont).</summary>
    private static bool IsSupportedByFont(char character) =>
        character is >= ' ' and <= '~' or >= '\u00A0' and <= '\u00FF';

    [Fact]
    public void Every_language_has_exactly_the_same_keys_as_english()
    {
        var englishKeys = Table(LanguageCatalog.English.Code).Keys.OrderBy(k => k).ToArray();

        foreach (var language in LanguageCatalog.All)
        {
            Assert.Equal(englishKeys, Table(language.Code).Keys.OrderBy(k => k).ToArray());
        }
    }

    [Fact]
    public void Placeholders_match_in_every_language()
    {
        var english = Table(LanguageCatalog.English.Code);
        foreach (var language in LanguageCatalog.All)
        {
            var table = Table(language.Code);
            foreach (var (key, text) in english)
            {
                Assert.True(Placeholders(text) == Placeholders(table[key]), $"{language.Code}: '{key}' has different placeholders.");
            }
        }
    }

    [Fact]
    public void Every_key_built_from_game_data_exists()
    {
        // Many keys are built at runtime from enum names (e.g. $"mission.{id}"), so a typo or
        // a new enum value would only show up as [missing.key] on screen. This test lists them all.
        var keys = new List<string>();
        keys.AddRange(Enum.GetValues<MissionId>().SelectMany(id => new[] { $"mission.{id}", $"mission.{id}.story", $"mission.{id}.tip" }));
        keys.AddRange(Enum.GetValues<EndCause>().SelectMany(cause => new[] { $"end.{cause}", $"end.{cause}.detail" }));
        keys.AddRange(Enum.GetValues<RefusalReason>().Select(reason => $"refused.{reason}"));
        keys.AddRange(Enum.GetValues<InputDevice>().Select(MissionScene.HelpKey));
        keys.AddRange(Enum.GetValues<ThemeId>().Select(theme => $"theme.{theme}"));
        keys.AddRange(Enum.GetValues<FieldSize>().Select(size => $"size.{size}"));
        keys.AddRange(Enum.GetValues<Amount>().SelectMany(amount => new[] { $"quick.mines.{amount}", $"quick.scans.{amount}", $"quick.unstable.{amount}" }));
        keys.AddRange(HowToPlayScene.Lines.Select(line => line.Key));
        keys.AddRange(new[] { "capture.screenshotSaved", "capture.recordingStarted", "capture.videoSaved", "capture.ffmpegMissing", "capture.failed" });

        var table = Table(LanguageCatalog.English.Code);
        var missing = keys.Where(key => !table.ContainsKey(key)).ToArray();

        Assert.True(missing.Length == 0, "Missing keys: " + string.Join(", ", missing));
    }

    [Fact]
    public void Every_displayed_text_fits_the_font_character_set()
    {
        var texts = LanguageCatalog.All.SelectMany(language => Table(language.Code).Values)
            .Concat(LanguageCatalog.All.Select(language => language.NativeName))
            .Append(GameInfo.Title);

        foreach (var text in texts)
        {
            var unsupported = text.Where(c => !IsSupportedByFont(c)).ToArray();
            Assert.True(unsupported.Length == 0, $"'{text}' has unsupported characters: {new string(unsupported)}");
        }
    }

    [Fact]
    public void Translates_and_switches_language_at_runtime()
    {
        var localizer = LoadLocalizer("en");
        Assert.Equal("Quick mission", localizer.Get("menu.quickMission"));

        localizer.SetLanguage("pt-BR");

        Assert.Equal("Missão rápida", localizer.Get("menu.quickMission"));
        Assert.Equal("Missão 3 de 12", localizer.Format("briefing.number", 3, 12));
        Assert.Equal("Elige tu idioma", localizer.GetIn("es", "language.choose"));
    }

    [Fact]
    public void Unknown_key_is_shown_in_brackets()
    {
        Assert.Equal("[nope]", LoadLocalizer("en").Get("nope"));
    }

    [Fact]
    public void Unknown_language_falls_back_to_english()
    {
        Assert.Equal(LanguageCatalog.English, LoadLocalizer("xx").Current);
    }

    /// <summary>Keys drawn on a single line, with the space each one has and its text size.</summary>
    public static TheoryData<string, float, float> SingleLines()
    {
        var data = new TheoryData<string, float, float>();
        foreach (var (key, _) in HowToPlayScene.Lines)
        {
            data.Add(key, GameInfo.VirtualWidth - HowToPlayScene.TextLeft - 10f, HowToPlayScene.TextScale);
        }

        foreach (var key in Enum.GetValues<InputDevice>().Select(MissionScene.HelpKey).Concat(new[] { "help.aimScanner", "help.aimScanner.touch", "help.aimFlag", "help.aimFlag.touch" }))
        {
            data.Add(key, 1260f, MissionScene.HelpScale);
        }

        // On the rules page, the OK button stands at the right of this one.
        data.Add(MissionScene.HelpKey(InputDevice.Touch), 920f, MissionScene.HelpScale);
        data.Add("help.againWalk", 1260f, 0.65f);
        data.Add("help.againScan", 1260f, 0.65f);
        data.Add("quit.confirm", 640f, 1f);

        foreach (var key in new[] { "hud.armor", "hud.mines", "hud.checkpoints", "hud.steps", "hud.rations", "hud.scans" })
        {
            data.Add(key, MissionHud.ColumnWidth - 8f, MissionHud.LabelScale);
        }

        foreach (var key in new[] { "result.star.arrival", "result.star.route", "result.star.thrift" })
        {
            data.Add(key, ResultScene.StarSpacing - 16f, ResultScene.StarLabelScale);
        }

        foreach (var id in Enum.GetValues<MissionId>())
        {
            data.Add($"mission.{id}", 400f, 0.75f);

            // The narrow campaign list, with "00  " before the name and the stars after it.
            data.Add($"mission.{id}", 440f - 2f * 58f - 4f * 13f, CampaignScene.TouchRowTextScale);
            data.Add($"mission.{id}", CampaignScene.TouchPanelTextWidth, CampaignScene.TouchPanelTitleScale);
        }

        foreach (var key in new[] { "quick.seed.help", "quick.help", "menu.hint", "menu.hint.touch" })
        {
            data.Add(key, 1260f, 0.7f);
        }

        foreach (var key in Enum.GetValues<RefusalReason>().Select(reason => $"refused.{reason}").Concat(new[] { "say.cracked", "say.checkpointsDone", "say.chain" }))
        {
            data.Add(key, 1260f, 0.65f);
        }

        data.Add("briefing.stars", 1260f, BriefingScene.StarsScale);
        data.Add("briefing.stars", 900f, BriefingScene.TouchStarsScale);
        return data;
    }

    [Theory]
    [MemberData(nameof(SingleLines))]
    public void Single_line_texts_fit_their_space_in_every_language(string key, float width, float scale)
    {
        foreach (var language in LanguageCatalog.All)
        {
            var text = Table(language.Code)[key];

            Assert.True(text.Length * UiCharacterWidth * scale <= width, $"{language.Code}: '{key}' is too long ({text.Length} characters).");
        }
    }

    [Fact]
    public void Mission_texts_fit_the_briefing_and_the_campaign_panel_in_every_language()
    {
        foreach (var language in LanguageCatalog.All)
        {
            var table = Table(language.Code);
            foreach (var id in Enum.GetValues<MissionId>())
            {
                var story = table[$"mission.{id}.story"];
                var tip = table[$"mission.{id}.tip"];

                // Between the title and the three lines of facts there is room for seven lines.
                var briefing = Lines(story, BriefingScene.TextWidth, BriefingScene.TextScale) + Lines(tip, BriefingScene.TextWidth, BriefingScene.TextScale);
                var panel = Lines(story, CampaignScene.TouchPanelTextWidth, CampaignScene.PanelTextScale);

                Assert.True(briefing <= 7, $"{language.Code}: the briefing of {id} is too long ({briefing} lines).");
                Assert.True(panel <= 12, $"{language.Code}: the panel text of {id} is too long ({panel} lines).");
            }
        }
    }

    /// <summary>Width of every character of the UI font at scale 1: Anonymous Pro is monospaced.</summary>
    private const float UiCharacterWidth = 20f;

    private static int Lines(string text, float width, float scale) =>
        Renderer.WrapLines(text, width, line => line.Length * UiCharacterWidth * scale).Count;

    private static string Placeholders(string text) =>
        string.Join(",", Regex.Matches(text, @"\{\d+\}").Select(match => match.Value).OrderBy(value => value));
}

public class JsonFileStoreTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "minezone-tests-" + Guid.NewGuid());

    private string FilePath(string name) => Path.Combine(_directory, name);

    private FileSaves Storage() => new(new SaveFolder(_directory, IsTemporary: false));

    private JsonFileStore<GameSettings> SettingsStore() =>
        new(Storage(), "settings.json", settings => settings.Sanitize(LanguageCatalog.Codes));

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [Fact]
    public void Missing_file_returns_defaults_without_language()
    {
        var settings = SettingsStore().Load();

        Assert.Null(settings.Language);
        Assert.Equal(80, settings.MasterVolume);
        Assert.Equal(ThemeId.FieldOps, settings.Theme);
    }

    [Fact]
    public void Settings_round_trip()
    {
        var store = SettingsStore();
        var original = new GameSettings
        {
            Language = "de",
            MasterVolume = 30,
            MusicVolume = 10,
            Theme = ThemeId.Paper,
            VisualEffects = false,
        };
        original.QuickMission.Size = FieldSize.Large;
        original.QuickMission.Mines = Amount.High;
        original.QuickMission.Seed = "4711";
        store.Save(original);

        var loaded = store.Load();

        Assert.Equal("de", loaded.Language);
        Assert.Equal(30, loaded.MasterVolume);
        Assert.Equal(10, loaded.MusicVolume);
        Assert.Equal(ThemeId.Paper, loaded.Theme);
        Assert.False(loaded.VisualEffects);
        Assert.Equal(FieldSize.Large, loaded.QuickMission.Size);
        Assert.Equal(Amount.High, loaded.QuickMission.Mines);
        Assert.Equal(4711, loaded.QuickMission.SeedOr(1));
    }

    [Fact]
    public void Corrupted_file_falls_back_to_defaults()
    {
        Directory.CreateDirectory(_directory);
        File.WriteAllText(FilePath("settings.json"), "{ not json");

        Assert.Equal(80, SettingsStore().Load().SfxVolume);
    }

    [Fact]
    public void Out_of_range_values_are_sanitized()
    {
        Directory.CreateDirectory(_directory);
        File.WriteAllText(
            FilePath("settings.json"),
            """{ "Language": "klingon", "MasterVolume": 400, "SfxVolume": -3, "QuickMission": { "Armor": 99, "Seed": "-5" } }""");

        var settings = SettingsStore().Load();

        Assert.Null(settings.Language);
        Assert.Equal(100, settings.MasterVolume);
        Assert.Equal(0, settings.SfxVolume);
        Assert.Equal(QuickMissionSettings.MaxArmor, settings.QuickMission.Armor);
        Assert.Equal(string.Empty, settings.QuickMission.Seed);
    }

    [Fact]
    public void Campaign_round_trip()
    {
        var store = new JsonFileStore<CampaignProgress>(Storage(), "campaign.json", campaign => campaign.Sanitize());
        var campaign = new CampaignProgress();
        campaign.Record(MissionId.BootCamp, new MissionResult(EndCause.RouteOpened, 20, 25, 3, 1, 0));
        store.Save(campaign);

        var loaded = store.Load();

        Assert.Equal(2, loaded.RecordOf(MissionId.BootCamp).Stars);
        Assert.True(loaded.IsUnlocked(MissionId.FirstSweep));
    }
}

public class SaveFolderTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "minezone-pathfinder-folders-" + Guid.NewGuid());

    private string Place(string name) => Path.Combine(_root, name);

    public void Dispose()
    {
        if (Directory.Exists(_root))
        {
            Directory.Delete(_root, recursive: true);
        }
    }

    [Fact]
    public void The_first_place_that_works_is_used_and_nothing_is_left_behind()
    {
        var folder = SaveFolder.Choose(new[] { () => Place("first"), () => Place("second") }, Place("temporary"));

        Assert.Equal(new SaveFolder(Path.Combine(Place("first"), SaveFolder.FolderName), IsTemporary: false), folder);
        Assert.Empty(Directory.GetFileSystemEntries(folder.FullPath));
        Assert.False(Directory.Exists(Place("second")));
    }

    [Fact]
    public void Empty_failing_and_unusable_places_are_skipped()
    {
        Directory.CreateDirectory(_root);
        File.WriteAllText(Place("file"), "a file cannot hold a folder");

        var folder = SaveFolder.Choose(
            new Func<string>[]
            {
                () => string.Empty,
                () => throw new UnauthorizedAccessException(),
                () => throw new IOException(),
                () => Place("file"),
                () => Place("home"),
            },
            Place("temporary"));

        Assert.False(folder.IsTemporary);
        Assert.StartsWith(Place("home"), folder.FullPath, StringComparison.Ordinal);
    }

    [Fact]
    public void Without_any_place_saves_are_temporary_but_still_work()
    {
        var folder = SaveFolder.Choose(new[] { () => string.Empty }, Place("temporary"));
        var store = new JsonFileStore<GameSettings>(new FileSaves(folder), "settings.json");

        store.Save(new GameSettings { MusicVolume = 10 });

        Assert.True(folder.IsTemporary);
        Assert.Equal(10, store.Load().MusicVolume);
    }
}

public class ToneGeneratorTests
{
    [Fact]
    public void Generates_16_bit_mono_pcm_of_the_requested_length()
    {
        var buffer = ToneGenerator.Generate(440f, 440f, 0.1f);

        Assert.Equal((int)(ToneGenerator.SampleRate * 0.1f) * 2, buffer.Length);
    }

    [Theory]
    [InlineData(Waveform.Square)]
    [InlineData(Waveform.Triangle)]
    [InlineData(Waveform.Noise)]
    public void Samples_stay_within_the_requested_amplitude(Waveform waveform)
    {
        var buffer = ToneGenerator.Generate(300f, 900f, 0.2f, waveform, amplitude: 0.5f);

        for (var i = 0; i < buffer.Length; i += 2)
        {
            var sample = (short)(buffer[i] | (buffer[i + 1] << 8));
            Assert.InRange(Math.Abs((int)sample), 0, (int)(short.MaxValue * 0.5f) + 1);
        }
    }
}
