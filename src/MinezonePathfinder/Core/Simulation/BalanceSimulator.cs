using System;
using System.Collections.Generic;
using System.Linq;
using MinezonePathfinder.Core.Controllers;
using MinezonePathfinder.Core.Events;
using MinezonePathfinder.Core.Rules;

namespace MinezonePathfinder.Core.Simulation;

/// <summary>Summary of many attempts of one bot on one map.</summary>
/// <param name="Bot">Bot profile name.</param>
/// <param name="Runs">Attempts.</param>
/// <param name="WinRate">Fraction won (0 to 1).</param>
/// <param name="AverageStars">Average stars per attempt.</param>
/// <param name="AverageSteps">Average steps of the won attempts.</param>
/// <param name="Exploded">Attempts lost to an explosion.</param>
/// <param name="NoRoute">Attempts lost because every way closed.</param>
/// <param name="OutOfRations">Attempts lost to the step limit.</param>
public sealed record BalanceReport(
    string Bot,
    int Runs,
    double WinRate,
    double AverageStars,
    double AverageSteps,
    int Exploded,
    int NoRoute,
    int OutOfRations);

/// <summary>
/// Plays missions with bots, without graphics, as fast as the CPU allows. Used to tune the
/// numbers: the first mission must be easy even for the weak bot, and the last one still hard
/// for the strong bot.
/// </summary>
public static class BalanceSimulator
{
    private const int CommandLimit = 5000;

    /// <summary>Plays one attempt to the end.</summary>
    /// <param name="map">Map to play.</param>
    /// <param name="bot">Bot profile.</param>
    /// <param name="seed">Seed of the bot's mistakes.</param>
    /// <returns>The result, or null if the bot had nothing left to do.</returns>
    public static MissionResult? PlayOnce(MissionMap map, BotProfile bot, int seed)
    {
        var mission = new Mission(map, new EventBus());
        var controller = new OperatorBot(bot, new Random(seed));
        for (var i = 0; i < CommandLimit && mission.Phase == MissionPhase.Active; i++)
        {
            var command = controller.NextCommand(mission, 0f);
            if (command.Kind == CommandKind.None)
            {
                break;
            }

            mission.Execute(command);
        }

        return mission.Result;
    }

    /// <summary>Plays many attempts with consecutive seeds and summarizes them.</summary>
    /// <param name="map">Map to play.</param>
    /// <param name="bot">Bot profile.</param>
    /// <param name="runs">How many attempts.</param>
    public static BalanceReport Measure(MissionMap map, BotProfile bot, int runs)
    {
        var results = new List<MissionResult?>();
        for (var seed = 1; seed <= runs; seed++)
        {
            results.Add(PlayOnce(map, bot, seed));
        }

        var finished = results.OfType<MissionResult>().ToArray();
        var won = finished.Where(result => result.Won).ToArray();
        return new BalanceReport(
            bot.Name,
            runs,
            won.Length / (double)runs,
            finished.Sum(result => result.Stars) / (double)runs,
            won.Length == 0 ? 0 : won.Average(result => result.Steps),
            finished.Count(result => result.Cause == EndCause.Explosion),
            finished.Count(result => result.Cause == EndCause.NoRoute),
            finished.Count(result => result.Cause == EndCause.OutOfRations));
    }
}
