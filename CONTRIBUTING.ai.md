Contribute only changes that improve Minezone Pathfinder's gameplay, correctness, clarity, accessibility or value as a didactic codebase.

When editing:

* Keep `Core/` free of MonoGame references; communicate through `EventBus` events.
* Document every public member with `/// <summary>` (CS1591 is an error), write every `using` explicitly, and keep the build free of warnings.
* Run `dotnet build` and `dotnet test`; cover rule changes in `MissionTests` with fields drawn as text (`Minefield.Parse`).
* Keep the rules in `Core/Rules/Mission.cs` and missions as data in `MissionCatalog`. Never expose hidden mines through `IMissionView`: the solver's fairness proof depends on it.
* Write code comments in English that explain why, not only what.
* Add every UI text to `scripts/generate-texts.cs` with all five languages (en, pt-BR, es, it, de), then run `dotnet run scripts/generate-texts.cs`; never edit `Content/Lang/*.json` by hand. Latin-1 only; add single-line texts to `SingleLines` in `InfrastructureTests.cs`.
* A change to the generator, the solver or `MissionRules` can change every campaign map: rerun `BalanceSimulator` and update the table in `docs/04-campaign-and-balance`.
* Keep documentation in sync across `.md`, `.pt-BR.md` and `.ai.md`. Documentation must not mention or compare with other games built with the same skill.
* Add no images, sounds, music or fonts without redistribution rights.
* Keep `<Version>` in the csproj and `GameInfo.Version` equal.

For significant changes, open an issue first. Contributions are distributed under the MIT License.
