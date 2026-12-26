| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 1. Architecture

This chapter explains **how the code is organized and why**. The goal is a structure simple
enough to follow from `Program.cs` down to the last rule.

## The one rule: Core does not know MonoGame

```mermaid
flowchart TD
    Program --> Game[MinezonePathfinderGame]
    Game -->|creates| Services[GameServices]
    Game --> Scenes
    Scenes --> UI
    Scenes --> Rendering
    Scenes --> Input
    Scenes --> Audio
    Scenes --> Localization
    Scenes --> Settings
    Scenes --> Core
    Input --> Core
    Rendering --> Core
    Settings --> Core
    subgraph Core [Core: pure C#, no MonoGame]
        Mission
        Minefield
        Deduction
        OperatorBot
        MapGenerator
        MissionCatalog
        EventBus
    end
```

Everything in `Core/` is plain C#. The arrows only point **into** Core, never out of it. That
makes the rules:

- **Testable.** `MissionTests` draws a tiny field as text and checks what happens, in
  milliseconds and without a window.
- **Playable by the computer.** The map generator plays each map to the end before showing it.
  That is only possible because a mission is a plain object.
- **Shared.** Campaign and quick missions use the same `Mission` class with other
  `MissionRules`.

## Folder by folder

| Folder | What lives there | Business-app equivalent |
|---|---|---|
| `Core/Board/` | `Cell`, `GridSize`, `Minefield` (the map before anyone steps on it) | Domain |
| `Core/Rules/` | `Mission` (one attempt), `MissionRules`, commands, results and the view | Domain |
| `Core/Controllers/` | `Deduction`, `RouteMap`, `OperatorBot`, `Walkway` | Domain services |
| `Core/Generation/` | `MapGenerator` | Domain service |
| `Core/Campaign/` | The mission catalog and the progress | Domain (another aggregate) |
| `Core/Simulation/` | The balance simulator | Test tooling that ships with the domain |
| `Core/Events/` | The event bus and the mission events | Domain events |
| `Scenes/` | One class per screen, the HUD, effects, the scene state machine | Application / controllers |
| `UI/` | The `Menu` widget used by every screen | UI components |
| `Rendering/` | Primitives, board drawings, themes, frame capture | Infrastructure (output) |
| `Input/` | Device snapshot and the controllers of the player | Infrastructure (input) |
| `Platform/` | What changes between desktop, browser and Android | Infrastructure |
| `Audio/`, `Localization/`, `Settings/` | Synthesizer, translations, JSON files | Infrastructure |
| `MinezonePathfinderGame.cs` | Creates and wires everything | Composition root |

## Two objects for one map

`Minefield` is the map as it was built: immutable, shared by every attempt. `Mission` is what
happened on top of it: opened squares, craters, flags, charges. Trying again creates a new
`Mission` over the same `Minefield`.

## The view: a player that cannot cheat

Controllers never receive the `Mission`. They receive `IMissionView`, where `At(cell)` tells
only what a player may know. The computer operator uses the same view, so if it finishes a map,
a person can too. Business equivalent: an API that returns a DTO, not the entity with its
secrets.

A test guards it: `The_view_never_tells_where_a_mine_is_until_the_end`.

## A turn-based game inside a 60 Hz loop

MonoGame calls `Update` 60 times per second, but the rules only advance when a controller
returns a command. What moves between turns (the operator gliding, particles, the chain
spreading) is drawing, and lives in the scene. The rules resolve a whole explosion in one
call; `BoardEffects` delays each flash by its wave so that the eye can follow.

## One game, several platforms

`Platform/IGamePlatform.cs` lists everything that changes between systems: where the saves go,
whether the game can quit, whether it runs in a window, whether a finger is the usual control.
Scenes ask it questions ("can I quit?") and never check which system they run on.

| Project | Platform class | Saves | Left out |
|---|---|---|---|
| `src/MinezonePathfinder` | `DesktopPlatform` | Files | — |
| `src/MinezonePathfinder.Web` | `WebPlatform` | The browser's `localStorage` | Captures, "Quit" |
| `src/MinezonePathfinder.Android` | `AndroidPlatform` | Files of the app | Captures, window options |

The web and Android projects include the source files of the desktop project, instead of
referencing a library, because each one compiles against a different MonoGame package.

### A finger on a minefield

`Input/TouchController.cs` is one more `IMissionController`, like the mouse. A finger covers more than one
square of a crowded board, and one wrong step ends the mission. So the rule is: **what can be undone takes
one tap, what cannot takes two**.

- Walking over open ground, flagging and everything the rules would refuse happen at once.
- A step on unknown or unstable ground and a scan only mark the square (`AimState.Chosen`). Its row and
  column light up, so it can be told which one it is under the finger, and sliding corrects it.

### No background in the browser

A browser runs the game in a single thread: a long calculation would freeze the page. `MapGenerator.Search`
is an iterator that returns after each command of the solver, and `BriefingScene` advances it for a few
milliseconds per frame. Every platform uses the same code, and a seed gives the same map everywhere.

## Patterns, and where to find them

| Pattern | Where | In one sentence |
|---|---|---|
| Command | `MissionCommand`, `Mission.Execute` | Controllers ask; the rules allow or refuse |
| Strategy | `IMissionController`: buttons, mouse, touch, bot | Same interface, interchangeable players |
| Observer / event bus | `Core/Events/` | The rules do not know who plays sounds |
| State machine | `SceneManager`, `MissionPhase` | One state at a time |
| Composition root | `MinezonePathfinderGame.LoadContent` | All services are created in one place |
| Records changed with `with` | `MissionRules` | A variant is new data, not new code |
| Generate and test | `MapGenerator` | Build at random, keep what passes the proof |
| Seeded randomness | Generator, bots, tests | Same seed, same result |

## Quality rules enforced by the build

They live in `Directory.Build.props` and `MinezonePathfinder.csproj`: warnings are errors, no
implicit usings, nullable reference types and mandatory XML documentation (`CS1591`).

Next: [2. Rules and deduction](../02-rules-and-deduction/README.md)
