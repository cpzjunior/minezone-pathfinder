Add a mission: value in `MissionId` (campaign order), `MissionDefinition` (seed, rules) in `MissionCatalog.All`, texts `mission.{Id}`, `.story`, `.tip`; choose the seed with the simulator; tests check that the map kept all its mines and that texts fit.

Add a rule: property in `MissionRules` whose default disables it, logic and event in `Mission`, visibility through `CellInfo`/`IMissionView`, tests in `MissionTests` with `Minefield.Parse` (`.` soil, `*` mine, `#` ruin, `~` unstable, `S` start, `G` goal, `C` checkpoint, `+` supply), drawing in `BoardArt`, `MissionHud` or the message line.

Tune: `BalanceSimulator.Measure(map, BotProfile.Medium, runs)`. Knobs from gentle to strong: seed, `Scans`, `Unstable`, `RationFactor`, `Mines`.

Texts: edit the table in `scripts/generate-texts.cs` and run `dotnet run scripts/generate-texts.cs`; single-line texts also go to `SingleLines` in `InfrastructureTests.cs`. Languages: new column, `codes`, `LanguageCatalog`, and a `CharacterRegion` beyond Latin-1.

Screens derive from `Scene`, use `Menu` and open with `Services.Scenes.Switch`. Options: `GameSettings` (with `Sanitize`), a `GameServices` method, a row in `OptionsScene`. Sounds: `SoundCue`, synthesis in the `AudioService` constructor, an event handler in `MissionScene`. Icon: `scripts/make-icon.cs`.

Capture: F2 PNG in `Pictures/Minezone Pathfinder`, F3 MP4 in `Videos/Minezone Pathfinder` (home folder as fallback), 1280x720, 60 fps, silent, through an external ffmpeg on the PATH. Stop with F3 or close the window; killing the process can break the file.

Release: keep `<Version>` and `GameInfo.Version` equal, run `scripts/publish.ps1` (PowerShell 7; `-Runtimes`, `-SkipTests`), attach the zips of `artifacts/release/<version>/`.
