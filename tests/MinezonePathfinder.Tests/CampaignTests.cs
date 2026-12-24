using System;
using System.Collections.Generic;
using System.Linq;
using MinezonePathfinder.Core.Campaign;
using MinezonePathfinder.Core.Controllers;
using MinezonePathfinder.Core.Rules;
using MinezonePathfinder.Core.Simulation;
using MinezonePathfinder.Scenes;
using MinezonePathfinder.Settings;
using Xunit;

namespace MinezonePathfinder.Tests;

public class CampaignProgressTests
{
    private static MissionResult Win(int steps = 20, int scans = 1) => new(EndCause.RouteOpened, steps, 25, scans, 1, 0);

    private static readonly MissionResult Loss = new(EndCause.Explosion, 5, 25, 0, 1, 0);

    [Fact]
    public void Only_a_win_opens_the_next_mission()
    {
        var campaign = new CampaignProgress();
        Assert.True(campaign.IsUnlocked(MissionId.BootCamp));

        Assert.Null(campaign.Record(MissionId.BootCamp, Loss).Unlocked);
        Assert.False(campaign.IsUnlocked(MissionId.FirstSweep));

        Assert.Equal(MissionId.FirstSweep, campaign.Record(MissionId.BootCamp, Win()).Unlocked);
        Assert.True(campaign.IsUnlocked(MissionId.FirstSweep));
        Assert.Null(campaign.Record(MissionId.BootCamp, Win()).Unlocked);
    }

    [Fact]
    public void Records_keep_the_best_of_every_attempt()
    {
        var campaign = new CampaignProgress();

        Assert.False(campaign.Record(MissionId.BootCamp, Win(steps: 30, scans: 5)).NewBestSteps);
        var better = campaign.Record(MissionId.BootCamp, Win(steps: 22));
        campaign.Record(MissionId.BootCamp, Loss);

        var record = campaign.RecordOf(MissionId.BootCamp);
        Assert.True(better.NewBestSteps);
        Assert.Equal(2, better.NewStars);
        Assert.Equal((3, 22, 2, 3), (record.Stars, record.BestSteps, record.Wins, record.Attempts));
        Assert.Equal(3, campaign.TotalStars);
    }

    [Fact]
    public void Sanitize_repairs_hand_edited_values()
    {
        var campaign = new CampaignProgress();
        campaign.Records[MissionId.OldTown] = new MissionRecord { Stars = 9, BestSteps = -4, Wins = 3, Attempts = 1 };
        campaign.Records[(MissionId)99] = new MissionRecord { Stars = 3 };

        campaign.Sanitize();

        var record = campaign.RecordOf(MissionId.OldTown);
        Assert.Equal((3, 0, 3), (record.Stars, record.BestSteps, record.Attempts));
        Assert.False(campaign.Records.ContainsKey((MissionId)99));
    }
}

public class MissionCatalogTests
{
    // Building the maps is the slow part, so all the tests share them.
    private static readonly Lazy<Dictionary<MissionId, MissionMap>> Maps =
        new(() => MissionCatalog.All.ToDictionary(mission => mission.Id, mission => mission.CreateMap()));

    [Fact]
    public void The_catalog_follows_the_order_of_the_enum()
    {
        Assert.Equal(Enum.GetValues<MissionId>(), MissionCatalog.All.Select(mission => mission.Id));
        Assert.Equal(MissionId.FirstSweep, MissionCatalog.Next(MissionId.BootCamp));
        Assert.Null(MissionCatalog.Next(MissionId.SafeRoute));
    }

    [Fact]
    public void Every_map_has_exactly_what_its_rules_promise()
    {
        foreach (var (id, map) in Maps.Value)
        {
            Assert.True(map.Field.MineCount == map.Rules.Mines, $"{id} lost mines: choose another seed.");
            Assert.Equal(map.Rules.Checkpoints, map.Field.Checkpoints.Count);
        }
    }

    [Fact]
    public void Every_mission_has_its_own_scenery()
    {
        Assert.Equal(Enum.GetValues<Scenery>(), MissionCatalog.All.Select(mission => mission.Scenery).Order());
    }

    [Fact]
    public void Quick_missions_take_the_scenery_from_the_map_number()
    {
        var setups = Enumerable.Range(0, 24).Select(seed => new MissionSetup(null, new MissionRules(), seed, null!)).ToArray();

        Assert.Equal(setups[3].Scenery, setups[15].Scenery);
        Assert.Equal(Enum.GetValues<Scenery>().Length, setups.Select(setup => setup.Scenery).Distinct().Count());
    }

    [Fact]
    public void The_campaign_maps_never_change_by_accident()
    {
        // The step goals come from the solver, so they move if a map does. If this fails on
        // purpose, measure the balance again and update the documentation.
        var goals = MissionCatalog.All.Select(mission => Maps.Value[mission.Id].ParSteps);

        Assert.Equal(new[] { 27, 24, 37, 37, 59, 49, 100, 92, 62, 62, 53, 137 }, goals);
    }

    [Fact]
    public void Every_rule_appears_in_some_mission()
    {
        var rules = MissionCatalog.All.Select(mission => mission.Rules).ToArray();

        Assert.Contains(rules, r => r.Ruins > 0);
        Assert.Contains(rules, r => r.Unstable > 0);
        Assert.Contains(rules, r => r.Checkpoints > 0);
        Assert.Contains(rules, r => r.Supplies > 0);
        Assert.Contains(rules, r => r.VisionRadius > 0);
        Assert.Contains(rules, r => r.RationFactor > 0f);
    }

    [Fact]
    public void Stepping_on_a_mine_ends_any_campaign_mission()
    {
        foreach (var (id, map) in Maps.Value)
        {
            Assert.Equal(0, map.Rules.Armor);

            // Walk blindly to the closest mine through ground without mines.
            var field = map.Field;
            var mission = new Mission(map with { Rules = map.Rules with { RationFactor = 0f } }, new Core.Events.EventBus());
            var ways = RouteMap.From(field.Size, field.Start, cell =>
                field.HasMine(cell) ? 1000 : field.GroundAt(cell) == Core.Board.Ground.Soil ? 1 : null);
            var mine = field.Size.All().Where(field.HasMine).MinBy(ways.CostTo);
            foreach (var step in ways.PathTo(mine))
            {
                mission.Execute(MissionCommand.Move(step));
            }

            Assert.True(mission.Result?.Cause == EndCause.Explosion, $"{id} survived a mine.");
        }
    }

    [Fact]
    public void The_first_mission_is_easy_and_the_last_one_is_hard()
    {
        double WinRate(MissionId id, BotProfile bot) => BalanceSimulator.Measure(Maps.Value[id], bot, 60).WinRate;

        Assert.True(WinRate(MissionId.BootCamp, BotProfile.Weak) >= 0.8);
        Assert.InRange(WinRate(MissionId.SafeRoute, BotProfile.Strong), 0.5, 0.92);
        Assert.True(WinRate(MissionId.SafeRoute, BotProfile.Weak) < WinRate(MissionId.SafeRoute, BotProfile.Strong));
    }

    [Fact]
    public void The_solver_wins_every_mission_with_every_star()
    {
        foreach (var map in Maps.Value.Values)
        {
            var result = BalanceSimulator.PlayOnce(map, BotProfile.Solver, 1);

            Assert.Equal(3, result!.Stars);
        }
    }
}

public class QuickMissionTests
{
    [Fact]
    public void Choices_change_the_rules()
    {
        var few = new QuickMissionSettings { Mines = Amount.Low, Unstable = Amount.Low }.ToRules();
        var many = new QuickMissionSettings { Mines = Amount.High, Unstable = Amount.High }.ToRules();

        Assert.True(few.Mines < many.Mines);
        Assert.Equal(0, few.Unstable);
        Assert.True(many.Unstable > 0);
    }

    [Theory]
    [InlineData("", 99)]
    [InlineData("0", 0)]
    [InlineData("999999999", 999999999)]
    public void The_seed_is_the_typed_one_or_a_random_one(string typed, int expected)
    {
        Assert.Equal(expected, new QuickMissionSettings { Seed = typed }.SeedOr(99));
    }
}
