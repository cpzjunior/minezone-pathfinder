| 🇺🇸 [en](CONTRIBUTING.md) | 🇧🇷 [pt-BR](CONTRIBUTING.pt-BR.md) | 🤖 [ai](CONTRIBUTING.ai.md) |
|---|---|---|

# Contributing

Contributions to Minezone Pathfinder are welcome. This is a didactic game, so the code is meant
to be read as much as played.

## Issues

For a bug, provide when possible:

* Game version (shown on the main menu) and operating system
* Device (keyboard, mouse or gamepad)
* Mission, or the map number and options of a quick mission
* Steps to reproduce, what happened and what you expected

For an idea, explain the motivation and how it changes the way the game is played.

## Pull Requests

Keep them focused and explain what changed and why. For new modes, rules or architecture
changes, open an issue first. Before opening one:

* Run `dotnet build` and `dotnet test`. Warnings are errors.
* Play the change at least once: tests do not show whether something is fun.

## Code Guidelines

* Keep `Core/` free of MonoGame.
* Communicate through events (`EventBus`) instead of direct calls between systems.
* Document every public member with `/// <summary>`; the build fails without it.
* Write every `using` explicitly.
* Keep the rules in `Core/Rules/Mission.cs` and cover them in `MissionTests`.
* Never expose hidden mines through `IMissionView`.
* Write code comments in English and explain why, not only what.
* Back balance changes with numbers from the simulator (see
  [How-to recipes](docs/03-how-to/README.md#tune-the-difficulty)).

## Translations

* Game texts live in `scripts/generate-texts.cs`. Change them there and run
  `dotnet run scripts/generate-texts.cs`; do not edit the JSON files by hand.
* Use Latin-1 characters only. Tests measure the texts that must fit on one line.
* A documentation change should reach every language. If you cannot translate it, change the
  English version and say so.

## Assets

Art is primitive shapes, and sound is synthesized. Do not add images, sounds or fonts you do
not have the right to share.

## License

By contributing, you agree that your contributions may be distributed under the project's
[MIT License](LICENSE).
