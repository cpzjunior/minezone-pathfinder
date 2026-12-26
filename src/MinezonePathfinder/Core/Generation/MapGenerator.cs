using System;
using System.Collections.Generic;
using System.Linq;
using MinezonePathfinder.Core.Board;
using MinezonePathfinder.Core.Controllers;
using MinezonePathfinder.Core.Events;
using MinezonePathfinder.Core.Rules;

namespace MinezonePathfinder.Core.Generation;

/// <summary>
/// Builds random fields that can be crossed without guessing. The idea is "generate and test":
/// place everything at random, let the solver play, and keep the first field it finishes.
/// </summary>
public static class MapGenerator
{
    /// <summary>Fields tried with the exact rules before giving up some mines and ruins.</summary>
    public const int AttemptsPerLevel = 60;

    /// <summary>Share of mines and ruins kept each time the attempts run out.</summary>
    private const double RelaxFactor = 0.85;

    /// <summary>Safety net: no real mission comes close to this many commands.</summary>
    private const int SolverCommandLimit = 5000;

    /// <summary>Builds a field. The same rules and seed always give the same one.</summary>
    /// <param name="rules">Size, mines and everything else.</param>
    /// <param name="seed">Seed of the randomness.</param>
    public static MissionMap Generate(MissionRules rules, int seed) => Search(rules, seed).OfType<MissionMap>().First();

    /// <summary>
    /// The same search in small steps, for whoever must draw a frame between them: null while it is
    /// still looking, and then the map. A browser has a single thread, so there is no background there.
    /// </summary>
    /// <param name="rules">Size, mines and everything else.</param>
    /// <param name="seed">Seed of the randomness.</param>
    public static IEnumerable<MissionMap?> Search(MissionRules rules, int seed)
    {
        var random = new Random(seed);
        var mines = rules.Mines;
        var ruins = rules.Ruins;
        while (true)
        {
            for (var attempt = 0; attempt < AttemptsPerLevel; attempt++)
            {
                yield return null;
                if (TryBuild(rules, mines, ruins, random) is not { } field)
                {
                    continue;
                }

                foreach (var map in Play(field, rules, seed))
                {
                    yield return map;
                    if (map is not null)
                    {
                        yield break;
                    }
                }
            }

            // Some combinations are too crowded. Dropping a few mines always ends: an empty
            // field has an obvious route.
            mines = (int)(mines * RelaxFactor);
            ruins = (int)(ruins * RelaxFactor);
        }
    }

    /// <summary>Plays a field with the solver.</summary>
    /// <param name="field">Field to test.</param>
    /// <param name="rules">Rules of the mission.</param>
    /// <param name="seed">Seed stored in the map.</param>
    /// <returns>The map with the solver's numbers, or null if it needs a guess.</returns>
    public static MissionMap? Solve(Minefield field, MissionRules rules, int seed = 0) => Play(field, rules, seed).LastOrDefault();

    /// <summary>Plays a field with the solver, one command per step: null until the map, if it comes.</summary>
    private static IEnumerable<MissionMap?> Play(Minefield field, MissionRules rules, int seed)
    {
        // The solver plays the real rules, without rations: its steps define them.
        var trial = new Mission(new MissionMap(field, rules with { RationFactor = 0f }, 0, 0, seed), new EventBus());
        var solver = new OperatorBot(BotProfile.Solver, new Random(0));
        for (var i = 0; i < SolverCommandLimit && trial.Phase == MissionPhase.Active; i++)
        {
            var command = solver.NextCommand(trial, 0f);
            if (command.Kind == CommandKind.None)
            {
                yield break;
            }

            trial.Execute(command);
            yield return null;
        }

        if (trial.Result is { Won: true } result)
        {
            yield return new MissionMap(field, rules, result.Steps, result.ScansUsed, seed);
        }
    }

    private static Minefield? TryBuild(MissionRules rules, int mines, int ruins, Random random)
    {
        var size = new GridSize(rules.Width, rules.Height);
        var ground = new Ground[size.Count];
        var landmarks = new Landmark[size.Count];
        var hasMine = new bool[size.Count];

        // The route crosses the whole board, from the left edge to the right one.
        var start = new Cell(0, random.Next(size.Height));
        var goal = new Cell(size.Width - 1, random.Next(size.Height));
        landmarks[size.IndexOf(start)] = Landmark.Start;
        landmarks[size.IndexOf(goal)] = Landmark.Goal;

        // Nothing around the start: the first number is a 0 and opens some ground to read.
        var free = size.All().Where(cell => cell.KingDistance(start) > 1 && cell != goal).ToList();
        Shuffle(free, random);
        var next = 0;
        IEnumerable<Cell> Take(int count)
        {
            var taken = free.Skip(next).Take(count).ToArray();
            next += taken.Length;
            return taken;
        }

        foreach (var cell in Take(rules.Checkpoints))
        {
            landmarks[size.IndexOf(cell)] = Landmark.Checkpoint;
        }

        foreach (var cell in Take(rules.Supplies))
        {
            landmarks[size.IndexOf(cell)] = Landmark.Supply;
        }

        foreach (var cell in Take(ruins))
        {
            ground[size.IndexOf(cell)] = Ground.Ruin;
        }

        foreach (var cell in Take(rules.Unstable))
        {
            ground[size.IndexOf(cell)] = Ground.Unstable;
        }

        foreach (var cell in Take(mines))
        {
            hasMine[size.IndexOf(cell)] = true;
        }

        var field = new Minefield(size, ground, landmarks, hasMine);

        // Cheap test first: most crowded fields have no route at all, and the solver is slow.
        var routes = RouteMap.From(size, start, cell => field.HasMine(cell) || field.GroundAt(cell) == Ground.Ruin ? null : 1);
        return routes.Reaches(goal) && field.Checkpoints.All(routes.Reaches) ? field : null;
    }

    /// <summary>Fisher-Yates shuffle: every order is equally likely.</summary>
    private static void Shuffle(List<Cell> cells, Random random)
    {
        for (var i = cells.Count - 1; i > 0; i--)
        {
            var j = random.Next(i + 1);
            (cells[i], cells[j]) = (cells[j], cells[i]);
        }
    }
}
