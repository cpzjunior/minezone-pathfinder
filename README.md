| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# Minezone Pathfinder: Creating the Safe Route

The war is over, but the mines are still there. Read the numbers, use a limited scanner and
mark a safe route across the field. A logic and strategy game inspired by Minesweeper, built
with MonoGame (C#/.NET).

This is a **didactic game**, built with the skill
[create-didactic-monogame](https://github.com/cpzjunior/skills/tree/main/game-development/create-didactic-monogame):
the code is fully documented, and the [documentation](#learn-from-the-code) explains how and
why it is built this way.

## Features

- **A route, not a clean field:** you do not have to find every mine, only a safe way from the
  left edge to the destination.
- **No guessing needed:** a solver plays every map before you do. If it needs a guess, the map
  is thrown away.
- **Limited scanner:** each charge reveals what one nearby square hides.
- **Unstable ground:** holds one crossing. The second one, or a scan, sets it off, and the
  blast spreads to mines and unstable ground next to it. Craters block the way.
- **Campaign:** 12 missions, each with a new idea: ruins, unstable ground, chain
  reactions, checkpoints, supply crates, a weak scanner, night and a step limit. There is no
  second chance: setting off a mine ends the attempt.
- **Stars:** arrive, take a short route and use few scans.
- **Quick mission:** field size, mines, charges, unstable ground, armor and a map number to
  share with a friend.
- **Options:** 5 languages (English, Português, Español, Italiano, Deutsch), three volumes,
  fullscreen, 4 color themes and a switch for motion effects.
- **No image or sound files:** art is primitive shapes, the icon is drawn by a script, and
  effects and music are synthesized in code.

## Screenshots

<table>
<tr>
<td align="center"><img src="docs/media/images/main-menu.png" alt="Main menu"><br><sub>Main menu</sub></td>
<td align="center"><img src="docs/media/images/village.png" alt="First Sweep: the village road"><br><sub>First Sweep: the village road</sub></td>
<td align="center"><img src="docs/media/images/campaign.png" alt="Campaign"><br><sub>Campaign</sub></td>
</tr>
<tr>
<td align="center"><img src="docs/media/images/night-watch.png" alt="Night Watch: far numbers go dark"><br><sub>Night Watch: far numbers go dark</sub></td>
<td align="center"><img src="docs/media/images/chain-after.png" alt="Chain reaction: four craters from one scan"><br><sub>Chain reaction: four craters from one scan</sub></td>
<td align="center"><img src="docs/media/images/mission-failed.png" alt="One mistake ends the mission"><br><sub>One mistake ends the mission</sub></td>
</tr>
</table>

## Videos

> **Note:** the videos have no sound, because the recorder of the game (F3) captures only the picture.

Click an image to open the video.

<table>
<tr>
<td align="center"><a href="docs/media/videos/video-20261224-153114.mp4"><img src="docs/media/images/video-boot-camp.png" alt="Mission 1: Boot Camp"></a><br><sub>▶ Mission 1: Boot Camp</sub></td>
<td align="center"><a href="docs/media/videos/video-20261224-153150.mp4"><img src="docs/media/images/video-first-sweep.png" alt="Mission 2: First Sweep"></a><br><sub>▶ Mission 2: First Sweep</sub></td>
<td align="center"><a href="docs/media/videos/video-20261224-153225.mp4"><img src="docs/media/images/video-old-town.png" alt="Mission 3: Old Town"></a><br><sub>▶ Mission 3: Old Town</sub></td>
</tr>
</table>

## Requirements

The desktop game only needs the [.NET 10 SDK](https://dotnet.microsoft.com/download). The other
versions are optional:

| Version | Project | MonoGame | Install besides .NET |
|---|---|---|---|
| Desktop (Windows, Linux, macOS) | `src/MinezonePathfinder` | DesktopGL 3.8.6.1 | Nothing |
| Browser | `src/MinezonePathfinder.Web` | WebGL2 3.8.7-preview.1 (a preview) | `wasm-tools` workload |
| Android 9 or newer | `src/MinezonePathfinder.Android` | Android 3.8.6.1 | `android` workload, Android SDK and a JDK |

The commands are in [Build the browser and Android versions](docs/03-how-to/README.md#build-the-browser-and-android-versions).

## Run

```bash
dotnet run --project src/MinezonePathfinder
dotnet test
```

The first build restores the MonoGame content tools (`.config/dotnet-tools.json`) and builds
the fonts.

## How to play

Every device works at the same time.

| | Keyboard | Mouse | Gamepad | Touch |
|---|---|---|---|---|
| Walk | Arrows or WASD | Left click on a square | Left stick or D-pad | Tap a square |
| Scan | E, aim, Enter | Middle click, or the SCANNER button and left click | X, aim, A | Scanner button, then tap the square twice |
| Flag | F, aim, Enter | Right click | Y, aim, A | Flag button, then tap the squares |
| Put the tool away | Esc | — | B | Tap its button again |
| Pause | Esc or P | — | Start | Button in the corner |
| Fullscreen | F11 or Alt+Enter | — | — | — |
| Screenshot | F2 | — | — | — |
| Record video (needs ffmpeg) | F3 | — | — | — |

With a finger, a tap walks at once over known ground, but a square that may explode takes **two taps**: the first
one only marks it, and sliding the finger corrects the choice. The menus have a directional pad, an **OK**
and an **X** (back) on the screen.

A number counts the mines in the 8 squares around it. A square without a number has none, so
its neighbors open by themselves. Ruins, unstable ground, crates, checkpoints and the
destination never hide a mine. **How to play**, on the main menu, shows every kind of square.

In Debug builds, **F9** wins and **F10** loses at once. To start over, use **Reset campaign
progress** on the campaign screen.

## Learn from the code

| Chapter | What you will learn |
|---|---|
| [1. Architecture](docs/01-architecture/README.md) | Layers, the "Core does not know MonoGame" rule, patterns |
| [2. Rules and deduction](docs/02-rules-and-deduction/README.md) | The board, chain reactions, the deduction rules, the solver, map generation |
| [3. How-to recipes](docs/03-how-to/README.md) | Add a mission, a rule, a text, a screen, a sound; capture; publish |
| [4. Campaign and balance](docs/04-campaign-and-balance/README.md) | Missions as data, stars, balance by simulation |
| [5. Audio](docs/05-audio/README.md) | How sounds and music are synthesized without files |

Rules enforced by the build: warnings are errors, no implicit usings, nullable reference types
and **mandatory XML documentation** for every public member.

## Release

`scripts/publish.ps1` runs the tests and builds a self-contained package per system in
`artifacts/release/<version>/` ([details](docs/03-how-to/README.md#publish-a-release)).

## Contributing and license

Contributions are welcome: see [CONTRIBUTING](CONTRIBUTING.md). The code is under the
[MIT License](LICENSE).

## Credits

Original concept: [Minezone Pathfinder: Creating the Safe Route](https://github.com/cpzjunior/project-ideas/tree/main/game-concepts/beginner/minezone-pathfinder-creating-the-safe-route),
from the [project-ideas](https://github.com/cpzjunior/project-ideas) repository.

Fonts: [Archivo Black](https://github.com/Omnibus-Type/ArchivoBlack) and Anonymous Pro (Mark
Simonson), both under the SIL Open Font License (see `src/MinezonePathfinder/Content/Fonts`).
Music and sound effects: original, generated by the game's code.
