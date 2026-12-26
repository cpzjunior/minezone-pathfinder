using System.Collections.Generic;
using Microsoft.Xna.Framework;
using MinezonePathfinder.Core.Board;
using MinezonePathfinder.Core.Rules;
using MinezonePathfinder.Input;
using MinezonePathfinder.Rendering;
using MinezonePathfinder.UI;

namespace MinezonePathfinder.Scenes;

/// <summary>The rules on one page: each kind of square, drawn as on the board, and one line about it.</summary>
public sealed class HowToPlayScene : Scene
{
    /// <summary>Left edge of the texts.</summary>
    internal const float TextLeft = 150f;

    /// <summary>Text size of the lines.</summary>
    internal const float TextScale = 0.58f;

    /// <summary>Every line: its key and the square drawn next to it.</summary>
    internal static readonly IReadOnlyList<(string Key, CellInfo Cell)> Lines = new[]
    {
        ("rules.goal", new CellInfo(CellStatus.Open, 0, false, false, false, Landmark.Goal)),
        ("rules.number", new CellInfo(CellStatus.Open, 2, false, false, false, Landmark.None)),
        ("rules.flag", new CellInfo(CellStatus.Hidden, -1, false, false, true, Landmark.None)),
        ("rules.scanner", new CellInfo(CellStatus.Mine, -1, false, false, false, Landmark.None)),
        ("rules.unstable", new CellInfo(CellStatus.Hidden, -1, true, false, false, Landmark.None)),
        ("rules.cracked", new CellInfo(CellStatus.Open, 1, true, true, false, Landmark.None)),
        ("rules.crater", new CellInfo(CellStatus.Crater, -1, false, false, false, Landmark.None)),
        ("rules.checkpoint", new CellInfo(CellStatus.Hidden, -1, false, false, false, Landmark.Checkpoint)),
        ("rules.supply", new CellInfo(CellStatus.Hidden, -1, false, false, false, Landmark.Supply)),
    };

    private readonly Menu _menu;

    /// <summary>Builds the page.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="back">Scene to go back to.</param>
    public HowToPlayScene(GameServices services, IScene back)
        : base(services)
    {
        void GoBack() => Services.Scenes.Switch(back);
        _menu = new Menu { Top = 662f, RowHeight = 48f, Width = 360f, TextScale = 0.85f, OnBack = GoBack }
            .Add(new ButtonItem(() => Text.Get("options.back"), GoBack));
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
        ScreenDrawing.DrawTitle(renderer, Text.Get("rules.title"), 20f);

        var y = 100f;
        foreach (var (key, cell) in Lines)
        {
            BoardArt.DrawCell(renderer, new Rectangle(80, (int)y, 44, 44), cell, false, true);
            renderer.DrawText(renderer.UiFont, Text.Get(key), new Vector2(TextLeft, y + 11f), renderer.Theme.Text, TextAlign.Left, TextScale);
            y += 51f;
        }

        foreach (var device in Input.UsingTouch ? new[] { InputDevice.Touch } : new[] { InputDevice.Keyboard, InputDevice.Mouse, InputDevice.Gamepad })
        {
            renderer.DrawText(renderer.UiFont, Text.Get(MissionScene.HelpKey(device)), new Vector2(640f, y + 6f), renderer.Theme.TextDim, TextAlign.Center, MissionScene.HelpScale);
            y += 28f;
        }

        _menu.Draw(renderer);
    }
}
