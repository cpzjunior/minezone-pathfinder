| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 3. How-to recipes

Step-by-step guides for the most common changes, with the files each one touches.

## Add a mission

1. Add a value to `MissionId` in `Core/Campaign/MissionCatalog.cs`, in campaign order.
2. Add its `MissionDefinition` to `MissionCatalog.All`: a seed, a scenery and the rules.
3. Add `mission.{Id}`, `mission.{Id}.story` and `mission.{Id}.tip` to the text table.
4. Try some seeds with the simulator (below) and keep one with the difficulty you want.
5. Run `dotnet test`. It fails if the map lost mines, a text is missing or a text is too long.

```csharp
new MissionDefinition(MissionId.Swamp, 4, Scenery.Swamp, new MissionRules { Width = 14, Height = 9, Mines = 24, Unstable = 10, Scans = 5 }),
```

## Add a scenery

1. Add a value to `Scenery` in `Core/Campaign/MissionCatalog.cs`.
2. In `Rendering/SceneryArt.cs`, give it objects for the margins (`PropsOf`), objects for the
   blocked squares (`BlocksOf`) and a ground color (`GroundOf`).
3. A new object is a method that draws around a center, inside a square of a given size, with
   fractions from -0.5 to 0.5. It then works at any size.

Tests expect one scenery per mission. Keep the rule that protects the player: **inside the board,
large objects only go on blocked squares**. The small marks on the soil depend on the position
alone, so they never hint at a mine. Changing the order of the enum changes the scenery of
quick missions, because the map number picks it.

## Add a rule

1. Add a property to `MissionRules`, with a default that turns it off.
2. Apply it in `Core/Rules/Mission.cs` and publish an event if the player must notice.
3. If the player must see it, add it to `CellInfo` or `IMissionView`.
4. Cover it in `MissionTests` with a field drawn as text.
5. Show it: `BoardArt`, `MissionHud` or the message line of `MissionScene`.

The legend of the test fields (`Minefield.Parse`):

| Character | Square |
|---|---|
| `.` | Soil |
| `*` | Mine |
| `#` | Ruin |
| `~` | Unstable ground |
| `S`, `G` | Start, destination |
| `C`, `+` | Checkpoint, supply crate |

## Tune the difficulty

`BalanceSimulator` plays hundreds of attempts in seconds:

```csharp
var map = MissionCatalog.Get(MissionId.NightWatch).CreateMap();
var report = BalanceSimulator.Measure(map, BotProfile.Medium, runs: 400);
Console.WriteLine($"{report.WinRate:P0} won, {report.Exploded} exploded");
```

The quickest way to run it is a test or a small console project. The knobs, from gentle to
strong: the seed, `Scans`, `Unstable`, `RationFactor`, `Mines`. The current numbers are in
[chapter 4](../04-campaign-and-balance/README.md#balance-by-simulation).

## Add a translated text

1. Add a line to the table in `scripts/generate-texts.cs`, with the five languages side by
   side.
2. Run `dotnet run scripts/generate-texts.cs` from the repository root. It rewrites
   `src/MinezonePathfinder/Content/Lang/*.json`; do not edit those by hand.
3. Use it: `Text.Get("my.key")`, or `Text.Format("my.key", value)` for `{0}` placeholders.
4. If it is drawn on a single line, add it to `SingleLines` in `InfrastructureTests.cs`, which
   measures it in every language.

## Add a language

1. Add a column to the table in `scripts/generate-texts.cs` and its code to `codes`.
2. Register it in `Localization/LanguageCatalog.cs`.
3. For characters beyond Latin-1, add a `CharacterRegion` to the `.spritefont` files and use a
   font that contains them.

## Add a screen

1. Create `Scenes/MyScene.cs`, deriving from `Scene`.
2. Build a `Menu` in the constructor and receive the scene to return to.
3. Implement `Update` (calling `_menu.Update(Input, Services.Audio)`) and `Draw`.
4. Open it: `Services.Scenes.Switch(new MyScene(Services, this));`

The switch happens at the start of the next update, so a scene can ask for it in the middle of
its own `Update`.

## Add an option

1. Add the property to `Settings/GameSettings.cs` and check it in `Sanitize`.
2. Add a method to `Scenes/GameServices.cs` that changes, applies and saves it.
3. Add a row to `Scenes/OptionsScene.cs` and its label to the text table.

<table>
<tr>
<td align="center"><img src="../media/images/options.png" alt="Options"><br><sub>Options</sub></td>
<td align="center"><img src="../media/images/how-to-play.png" alt="How to play"><br><sub>How to play</sub></td>
</tr>
</table>

## Add a sound effect

1. Add a value to `SoundCue` in `Audio/AudioService.cs`.
2. Synthesize it in the constructor with `ToneGenerator.Generate`.
3. Play it in an event handler of `MissionScene`: `Services.Audio.Play(SoundCue.MyCue);`

## Change the icon

Change the shapes in `scripts/make-icon.cs` and run `dotnet run scripts/make-icon.cs` from the
repository root. It rewrites `Icon.ico` and `Icon.bmp`.

## Capture screenshots and video

Both work in Debug and Release builds.

- **F2** saves a 1280x720 PNG to `Pictures/Minezone Pathfinder/`.
- **F3** starts and stops an MP4 recording (H.264, 60 fps) in `Videos/Minezone Pathfinder/`. A
  blinking red dot shows on the window, not in the video.

An example of each:

<table>
<tr>
<td align="center"><img src="../media/images/main-menu.png" alt="Screenshot of the main menu"><br><sub>Screenshot of the main menu</sub></td>
<td align="center"><a href="../media/videos/video-20261224-153114.mp4"><img src="../media/images/video-boot-camp.png" alt="Recording of mission 1"></a><br><sub>▶ Recording of mission 1</sub></td>
</tr>
</table>

Where those folders do not exist, the files go to the home folder. Recording needs
[ffmpeg](https://ffmpeg.org) on the `PATH` (on Windows: `winget install Gyan.FFmpeg`, then
reopen the terminal or the IDE). Without it, F3 only shows a message.

How it works (`Rendering/FrameCapture.cs`): after `Renderer.EndFrame`, the frame still sits in
the renderer's `RenderTarget2D`. The screenshot calls `SaveAsPng` on it; the recorder copies it
with `GetData` and writes the raw pixels to the standard input of an `ffmpeg` process.

- The video is silent: MonoGame does not expose the mixed audio. Use
  [OBS Studio](https://obsproject.com) when you need sound.
- Frames are never dropped, but a slow machine plays slower while recording.
- Closing the game finishes the file. The debugger's Stop button kills the process and can
  leave a broken file: stop with F3 first.

## Publish a release

`scripts/publish.ps1` builds the packages players download. It runs on PowerShell 7.4+
(Windows, Linux or macOS):

1. Change the version in **two** places: `<Version>` in `MinezonePathfinder.csproj` and
   `GameInfo.Version` (shown on the menu). The script stops if they disagree.
2. Run `./scripts/publish.ps1` from the repository root. It runs the tests, publishes a
   self-contained Release build per system (players do not need .NET) and packs each one into
   `artifacts/release/<version>/`.
3. Create the `v<version>` tag (for example `v1.1.0`) on GitHub and attach the packages to the release.

The default is every desktop system MonoGame supports: Windows, Linux and macOS, each for x64
and ARM64. Choose fewer with `-Runtimes win-x64, linux-x64`. Release builds do not include the
debug keys (F9/F10). Windows packages are `.zip`; Linux and macOS ones are `.tar.gz`, which
keeps the permission to run the game. The macOS build is not notarized by Apple, so on the
first launch the player has to allow it in the system's privacy and security settings.

The script comes from the skill and finds the project, the name and the version by itself. Its
`-Web` and `-Android` switches need a project for that platform, which this game does not have
yet.

Previous: [2. Rules and deduction](../02-rules-and-deduction/README.md) · Next: [4. Campaign and balance](../04-campaign-and-balance/README.md)
