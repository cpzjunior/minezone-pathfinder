using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MinezonePathfinder.Audio;
using MinezonePathfinder.Core.Board;
using MinezonePathfinder.Core.Events;
using MinezonePathfinder.Core.Rules;
using MinezonePathfinder.Input;
using MinezonePathfinder.Rendering;
using MinezonePathfinder.UI;

namespace MinezonePathfinder.Scenes;

/// <summary>
/// Hosts one <see cref="Mission"/>: passes it the commands of the controllers, listens to its
/// events for sound and visual feedback, and draws it. The rules live in Core, not here.
/// </summary>
public sealed class MissionScene : Scene
{
    private const float WinDelaySeconds = 1.6f;
    private const float LossDelaySeconds = 3f;
    private const float SkipAfterSeconds = 0.6f;
    private const float MessageSeconds = 3f;
    private const float WaveSeconds = 0.12f;

    /// <summary>Text size of the control help, which is long in every language.</summary>
    internal const float HelpScale = 0.52f;

    private readonly MissionSetup _setup;
    private readonly EventBus _events = new();
    private readonly Mission _mission;
    private readonly BoardLayout _layout;
    private readonly SceneryArt _surroundings;
    private readonly AimState _aim = new();
    private readonly ButtonController _buttons;
    private readonly WalkQueue _walk = new();
    private readonly MouseController _mouse;
    private readonly TouchController _fingers;
    private readonly Menu _pauseMenu;
    private readonly BoardEffects _effects = new();
    private readonly List<IDisposable> _subscriptions = new();

    private Vector2 _operatorPosition;
    private Direction _facing = Direction.Right;
    private bool _paused;
    private float _time;
    private float _endTimer;
    private string _message = string.Empty;
    private Color _messageColor;
    private float _messageTimer;

    /// <summary>Starts an attempt.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="setup">What to play.</param>
    /// <param name="map">The map, already built.</param>
    public MissionScene(GameServices services, MissionSetup setup, MissionMap map)
        : base(services)
    {
        _setup = setup;
        _mission = new Mission(map, _events);
        _layout = new BoardLayout(map.Field.Size, GameInfo.VirtualWidth);
        _surroundings = new SceneryArt(setup.Scenery, _layout, map.Field, GameInfo.VirtualWidth, setup.Seed);
        _operatorPosition = _layout.CenterOf(_mission.Operator);
        _buttons = new ButtonController(Input, _aim);
        _mouse = new MouseController(Input, _aim, _walk, _layout.CellAt, MissionHud.ScannerButton);
        _fingers = new TouchController(() => Input.Touches, _aim, _walk, _layout.CellAt, MissionHud.ScannerButton);

        _pauseMenu = new Menu { Top = 300f, OnBack = Resume }
            .Add(new ButtonItem(() => Text.Get("pause.resume"), Resume))
            .Add(new ButtonItem(() => Text.Get("pause.restart"), () => Services.Scenes.Switch(new MissionScene(Services, _setup, map))))
            .Add(new ButtonItem(() => Text.Get("pause.howToPlay"), () => Services.Scenes.Switch(new HowToPlayScene(Services, this))))
            .Add(new ButtonItem(() => Text.Get("pause.options"), () => Services.Scenes.Switch(new OptionsScene(Services, this))))
            .Add(new ButtonItem(() => Text.Get("pause.quit"), () => Services.Scenes.Switch(_setup.ReturnTo)));
    }

    /// <inheritdoc />
    public override bool PlaysMenuMusic => _paused;

    /// <summary>Translation key of the control help for a device.</summary>
    /// <param name="device">Which device.</param>
    public static string HelpKey(InputDevice device) => $"help.{device}";

    /// <inheritdoc />
    public override void Enter()
    {
        // Re-read on every entry: the player may have changed it in pause → options.
        _effects.MotionEnabled = Services.Settings.VisualEffects;

        On<OperatorMoved>(moved =>
        {
            _facing = moved.From.DirectionTo(moved.To) ?? _facing;
            Services.Audio.Play(SoundCue.Step);
        });
        On<CellsOpened>(opened =>
        {
            if (opened.Cells.Count > 1)
            {
                Services.Audio.Play(SoundCue.OpenArea);
            }
        });
        On<CellScanned>(OnScanned);
        On<FlagChanged>(flag => Services.Audio.Play(SoundCue.Flag, pitch: flag.Placed ? 0f : -0.4f));
        On<GroundCracked>(_ =>
        {
            Services.Audio.Play(SoundCue.Crack);
            Say("say.cracked", Theme.Accent);
        });
        On<ChainExploded>(OnExploded);
        On<OperatorHit>(_ =>
        {
            Services.Audio.Play(SoundCue.Hit);
            Say("say.armorHit", Theme.Bad);
        });
        On<CheckpointReached>(reached =>
        {
            Services.Audio.Play(SoundCue.Checkpoint);
            _effects.Burst(_layout.CenterOf(reached.Cell), new Color(110, 180, 255), 18, 150f);
            Say(reached.Left == 0 ? "say.checkpointsDone" : "say.checkpoint", Theme.Good);
        });
        On<SupplyCollected>(supply =>
        {
            Services.Audio.Play(SoundCue.Supply);
            _effects.Float(_layout.CenterOf(supply.Cell), "+1", Theme.Good);
            Say("say.supply", Theme.Good);
        });
        On<CommandRefused>(refused =>
        {
            Services.Audio.Play(SoundCue.Refused);
            Say($"refused.{refused.Reason}", Theme.Accent);
        });
        On<MissionEnded>(ended =>
        {
            _endTimer = 0f;
            _aim.Clear();
            Services.Audio.Play(ended.Result.Won ? SoundCue.Won : SoundCue.Lost);
            if (ended.Result.Won)
            {
                _effects.Burst(_layout.CenterOf(ended.Cell), new Color(140, 255, 150), 40, 220f);
            }
        });
    }

    /// <inheritdoc />
    public override void Exit()
    {
        foreach (var subscription in _subscriptions)
        {
            subscription.Dispose();
        }

        _subscriptions.Clear();
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        if (_paused)
        {
            _pauseMenu.Update(Input, Services.Audio);
            return;
        }

        _time += deltaSeconds;
        _effects.Update(deltaSeconds);
        _messageTimer = MathF.Max(0f, _messageTimer - deltaSeconds);

        // The operator glides to the square where the rules already put it.
        var target = _layout.CenterOf(_mission.Operator);
        _operatorPosition = Vector2.Lerp(target, _operatorPosition, MathF.Exp(-22f * deltaSeconds));

        if (_mission.Result is { } result)
        {
            _endTimer += deltaSeconds;
            var delay = result.Won ? WinDelaySeconds : LossDelaySeconds;
            if (_endTimer > delay || (_endTimer > SkipAfterSeconds && (Input.Confirm || Input.LeftClicked)))
            {
                Services.Scenes.Switch(new ResultScene(Services, _setup, _mission.Map, result));
            }

            return;
        }

        if (_aim.IsActive && Input.Back)
        {
            // The first Esc puts the tool away; the next one pauses.
            _aim.Clear();
            Services.Audio.Play(SoundCue.MenuBack);
            return;
        }

        if (Input.Pause || Input.Touches.Any(touch => touch.Started && TouchLayout.IsOnPause(touch.Position)))
        {
            Pause();
            return;
        }

        if (GameInfo.IsDebugBuild && (Input.DebugForceWin || Input.DebugForceLoss))
        {
            _mission.ForceEnd(Input.DebugForceWin);
            return;
        }

        var command = _buttons.NextCommand(_mission, deltaSeconds);
        if (command.Kind != CommandKind.None)
        {
            _walk.Clear();
            _aim.Unchoose();
        }
        else
        {
            command = Input.UsingTouch ? _fingers.NextCommand(_mission, deltaSeconds) : _mouse.NextCommand(_mission, deltaSeconds);
        }

        _mission.Execute(command);
    }

    /// <summary>Opens the pause menu, unless it is already open or the mission is over.</summary>
    public void Pause()
    {
        if (_paused || _mission.Phase == MissionPhase.Over)
        {
            return;
        }

        _paused = true;
        _walk.Clear();
        _aim.Unchoose();
        _pauseMenu.Select(0);
        Services.Audio.Play(SoundCue.MenuBack);
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        DrawBoard(renderer);
        MissionHud.Draw(renderer, Text, _mission, _setup, _aim.Tool == AimTool.Scanner, Input.UsingTouch);
        if (Input.UsingTouch && _mission.Phase != MissionPhase.Over)
        {
            DrawTouchButtons(renderer);
        }

        if (!_paused)
        {
            DrawMessageLine(renderer);
        }

        if (_mission.Result is { } result)
        {
            DrawEnding(renderer, result);
        }

        if (_paused)
        {
            ScreenDrawing.Dim(renderer, 0.75f);
            renderer.DrawText(renderer.TitleFont, Text.Get("pause.title"), new Vector2(640f, 170f), Color.White, TextAlign.Center, 0.8f);
            _pauseMenu.Draw(renderer);
            ScreenDrawing.DrawFooter(renderer, Text.Get(HelpKey(Input.LastDevice)), scale: HelpScale);
        }
    }

    private Theme Theme => Services.Renderer.Theme;

    private void DrawBoard(Renderer renderer)
    {
        var shake = _effects.ShakeOffset;
        var offset = shake.ToPoint();
        var vision = _mission.Rules.VisionRadius;
        _surroundings.Draw(renderer, night: vision > 0);
        foreach (var cell in _mission.Size.All())
        {
            var area = _layout.RectOf(cell);
            area.Offset(offset);

            // The whole field is shown once the mission is over.
            var lit = vision == 0 || _mission.Phase == MissionPhase.Over || cell.KingDistance(_mission.Operator) <= vision;
            BoardArt.DrawCell(renderer, area, _mission.At(cell), (cell.X + cell.Y) % 2 == 1, lit, _setup.Scenery, VariantOf(cell));
            if (_mission.RevealMine(cell))
            {
                BoardArt.DrawMine(renderer, area.Center.ToVector2(), _layout.CellSize * 0.24f, new Color(255, 190, 90));
            }
        }

        renderer.DrawRectOutline(_layout.Bounds, renderer.Theme.Line, 2);
        _effects.DrawParticles(renderer);
        BoardArt.DrawOperator(renderer, _operatorPosition + shake, _layout.CellSize, _facing, _time, _mission.ArmorLeft > 0);
        _effects.DrawExplosions(renderer);
        DrawAim(renderer);
        _effects.DrawTexts(renderer);
    }

    /// <summary>A scattered number for each position, the same on every frame.</summary>
    private static int VariantOf(Cell cell) => ((cell.X * 73) ^ (cell.Y * 151) ^ (cell.X * cell.Y * 7)) & 0xFF;

    private void DrawAim(Renderer renderer)
    {
        if (_mission.Phase == MissionPhase.Over)
        {
            return;
        }

        if (_aim.Chosen is { } chosen)
        {
            DrawChosen(renderer, chosen);
            return;
        }

        if (!_aim.IsActive)
        {
            if (Input.LastDevice == InputDevice.Mouse && _layout.CellAt(Input.MousePosition) is { } hovered)
            {
                BoardArt.DrawReticle(renderer, _layout.RectOf(hovered), Color.White * 0.6f);
            }

            return;
        }

        var inRange = true;
        if (_aim.Tool == AimTool.Scanner)
        {
            var range = _mission.Rules.ScanRange;
            foreach (var cell in _mission.Size.Within(_mission.Operator, range))
            {
                renderer.FillRect(_layout.RectOf(cell), renderer.Theme.Accent * 0.14f);
            }

            inRange = _aim.Cell.KingDistance(_mission.Operator) <= range;
        }

        var color = _aim.Tool == AimTool.Flag ? new Color(255, 90, 80) : inRange ? new Color(255, 230, 90) : Color.Gray;
        BoardArt.DrawReticle(renderer, _layout.RectOf(_aim.Cell), color);
    }

    /// <summary>
    /// The square waiting for a second tap. Its row and column light up too, so it can be told
    /// which one it is even with a finger on top of it.
    /// </summary>
    private void DrawChosen(Renderer renderer, Cell cell)
    {
        var area = _layout.RectOf(cell);
        var color = _aim.Tool == AimTool.Scanner ? new Color(255, 230, 90) : new Color(255, 150, 60);
        renderer.FillRect(new Rectangle(_layout.Bounds.X, area.Y, _layout.Bounds.Width, area.Height), color * 0.12f);
        renderer.FillRect(new Rectangle(area.X, _layout.Bounds.Y, area.Width, _layout.Bounds.Height), color * 0.12f);
        renderer.FillRect(area, color * (0.25f + 0.15f * MathF.Sin(_time * 7f)));
        BoardArt.DrawReticle(renderer, area, color);
    }

    /// <summary>The tools beside the board and the pause button; the tool in hand is lit.</summary>
    private void DrawTouchButtons(Renderer renderer)
    {
        var theme = renderer.Theme;
        foreach (var (tool, center) in new[] { (AimTool.Scanner, TouchLayout.Scanner), (AimTool.Flag, TouchLayout.Flag) })
        {
            var isInHand = _aim.Tool == tool;
            renderer.FillCircle(center, TouchLayout.ToolRadius, isInHand ? theme.Accent : theme.Line);
            renderer.FillCircle(center, TouchLayout.ToolRadius - 4f, theme.Panel);
        }

        var color = _mission.ScansLeft > 0 ? theme.Accent : theme.TextDim * 0.5f;
        renderer.DrawRing(TouchLayout.Scanner, 21f, 4f, color);
        renderer.DrawRing(TouchLayout.Scanner, 11f, 3f, color);
        renderer.FillCircle(TouchLayout.Scanner, 4f, color);
        BoardArt.DrawFlag(renderer, TouchLayout.Flag, 19f);

        // The pole is dark, for the soil; over the button it needs light.
        renderer.FillRect(TouchLayout.Flag.X - 19f * 0.45f, TouchLayout.Flag.Y - 19f, 3f, 38f, theme.Text);

        renderer.FillCircle(TouchLayout.Pause, TouchLayout.PauseRadius, theme.Line);
        renderer.FillRect(TouchLayout.Pause.X - 10f, TouchLayout.Pause.Y - 11f, 7f, 22f, theme.Text);
        renderer.FillRect(TouchLayout.Pause.X + 3f, TouchLayout.Pause.Y - 11f, 7f, 22f, theme.Text);
    }

    /// <summary>The line under the board: the last message, or the controls.</summary>
    private void DrawMessageLine(Renderer renderer)
    {
        var position = new Vector2(640f, BoardLayout.MessageTop);
        if (_aim.Chosen is not null)
        {
            var again = Text.Get(_aim.Tool == AimTool.Scanner ? "help.againScan" : "help.againWalk");
            renderer.DrawText(renderer.UiFont, again, position, renderer.Theme.Accent, TextAlign.Center, 0.65f);
            return;
        }

        if (_messageTimer > 0f)
        {
            renderer.DrawText(renderer.UiFont, _message, position, _messageColor * MathF.Min(1f, _messageTimer * 2f), TextAlign.Center, 0.65f);
            return;
        }

        var help = _aim.Tool switch
        {
            AimTool.Scanner => Services.Hint("help.aimScanner"),
            AimTool.Flag => Services.Hint("help.aimFlag"),
            _ => Text.Get(HelpKey(Input.LastDevice)),
        };
        renderer.DrawText(renderer.UiFont, help, position, renderer.Theme.TextDim, TextAlign.Center, HelpScale);
        if (GameInfo.IsDebugBuild)
        {
            renderer.DrawText(renderer.UiFont, Text.Get("debug.hint"), new Vector2(1272f, 706f), renderer.Theme.TextDim * 0.7f, TextAlign.Right, 0.36f);
        }
    }

    private void DrawEnding(Renderer renderer, MissionResult result)
    {
        var alpha = MathF.Min(1f, _endTimer * 3f);
        var color = result.Won ? new Color(150, 240, 130) : new Color(255, 120, 96);
        renderer.FillRect(0f, 320f, 1280f, 100f, Color.Black * (0.65f * alpha));
        renderer.DrawTextCentered(renderer.TitleFont, Text.Get($"end.{result.Cause}"), new Vector2(640f, 370f), color * alpha, 0.8f);
    }

    private void OnScanned(CellScanned scanned)
    {
        Services.Audio.Play(scanned.FoundMine ? SoundCue.MineFound : SoundCue.Scan);
        var center = _layout.CenterOf(scanned.Cell);
        _effects.Burst(center, scanned.FoundMine ? new Color(255, 90, 80) : new Color(255, 230, 120), 12, 110f);
        if (scanned.FoundMine)
        {
            Say("say.mineFound", Theme.Bad);
        }
    }

    private void OnExploded(ChainExploded chain)
    {
        _walk.Clear();
        _aim.Unchoose();
        Services.Audio.Play(SoundCue.Explosion, pitch: chain.Blasts.Count > 3 ? -0.4f : 0f);
        foreach (var blast in chain.Blasts)
        {
            _effects.Explode(_layout.CenterOf(blast.Cell), _layout.CellSize * 1.5f, blast.Wave * WaveSeconds);
        }

        if (chain.Blasts.Count > 1)
        {
            Say(Text.Format("say.chain", chain.Blasts.Count), Theme.Accent, isKey: false);
        }
    }

    private void Say(string text, Color color, bool isKey = true)
    {
        _message = isKey ? Text.Get(text) : text;
        _messageColor = color;
        _messageTimer = MessageSeconds;
    }

    private void On<TEvent>(Action<TEvent> handler) => _subscriptions.Add(_events.Subscribe(handler));

    private void Resume()
    {
        _paused = false;
        Services.Audio.Play(SoundCue.MenuConfirm);
    }
}
