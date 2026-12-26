Add a mission: value in `MissionId` (campaign order), `MissionDefinition` (seed, scenery, rules) in `MissionCatalog.All`, texts `mission.{Id}`, `.story`, `.tip`; choose the seed with the simulator; tests check that the map kept all its mines and that texts fit.

Add a scenery: value in `Scenery` (`MissionCatalog.cs`), then margin objects (`PropsOf`), blocked-square objects (`BlocksOf`) and ground color (`GroundOf`) in `Rendering/SceneryArt.cs`; objects are methods drawn in fractions of a given size. Tests expect one scenery per mission. Inside the board, large objects only go on blocked squares, and soil marks depend on position alone, so scenery never hints at mines.

Add a rule: property in `MissionRules` whose default disables it, logic and event in `Mission`, visibility through `CellInfo`/`IMissionView`, tests in `MissionTests` with `Minefield.Parse` (`.` soil, `*` mine, `#` ruin, `~` unstable, `S` start, `G` goal, `C` checkpoint, `+` supply), drawing in `BoardArt`, `MissionHud` or the message line.

Tune: `BalanceSimulator.Measure(map, BotProfile.Medium, runs)`. Knobs from gentle to strong: seed, `Scans`, `Unstable`, `RationFactor`, `Mines`.

Texts: edit the table in `scripts/generate-texts.cs` and run `dotnet run scripts/generate-texts.cs`; single-line texts also go to `SingleLines` in `InfrastructureTests.cs`. Languages: new column, `codes`, `LanguageCatalog`, and a `CharacterRegion` beyond Latin-1.

Screens derive from `Scene`, use `Menu` and open with `Services.Scenes.Switch`. Options: `GameSettings` (with `Sanitize`), a `GameServices` method, a row in `OptionsScene`. Sounds: `SoundCue`, synthesis in the `AudioService` constructor, an event handler in `MissionScene`. Icon: `scripts/make-icon.cs`.

Browser and Android: build the browser version (`src/MinezonePathfinder.Web`, WebAssembly, MonoGame WebGL2 3.8.7-preview.1) with `dotnet workload restore src/MinezonePathfinder.Web/MinezonePathfinder.Web.csproj` and `dotnet publish src/MinezonePathfinder.Web -c Release -o artifacts/web`; the site in `artifacts/web/wwwroot` needs a web server (`dotnet tool install -g dotnet-serve`, then `dotnet serve -d artifacts/web/wwwroot -p 8080`). For the Android version (`src/MinezonePathfinder.Android`, MonoGame Android 3.8.6.1, Android 9+), install `dotnet workload install android` and the Android SDK and JDK with `dotnet build src/MinezonePathfinder.Android -t:InstallAndroidDependencies -f net10.0-android` plus `-p:AndroidSdkDirectory`, `-p:JavaSdkDirectory` and `-p:AcceptAndroidSDKLicenses=True`, point `ANDROID_HOME` and `JAVA_HOME` to them (no Visual Studio needed; error XA5300 means they were not found), then run `dotnet build src/MinezonePathfinder.Android -t:Run` with a phone or emulator. A new system is a new project with its own `IGamePlatform`.

Capture: F2 PNG in `Pictures/Minezone Pathfinder`, F3 MP4 in `Videos/Minezone Pathfinder` (home folder as fallback), 1280x720, 60 fps, silent, through an external ffmpeg on the PATH. Stop with F3 or close the window; killing the process can break the file.

Release: keep `<Version>` and `GameInfo.Version` equal, run `scripts/publish.ps1` (PowerShell 7.4+, copied unchanged from the skill; `-Runtimes`, `-SkipTests`), tag `v<version>` and attach the packages of `artifacts/release/<version>/` (Windows `.zip`, Linux and macOS `.tar.gz`, each x64 and ARM64). `-Web` adds a `.zip` of the browser version and `-Android` a debug-signed `.apk`.

Illustrations in `docs/media/`: images/options.png, images/how-to-play.png, images/main-menu.png and videos/video-20261224-153114.mp4 (example recording, mission 1).
