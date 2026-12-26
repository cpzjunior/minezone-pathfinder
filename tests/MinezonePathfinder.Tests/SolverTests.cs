using System;
using System.Linq;
using MinezonePathfinder.Core.Board;
using MinezonePathfinder.Core.Controllers;
using MinezonePathfinder.Core.Generation;
using MinezonePathfinder.Core.Rules;
using MinezonePathfinder.Settings;
using Xunit;

namespace MinezonePathfinder.Tests;

public class DeductionTests
{
    [Fact]
    public void A_number_with_as_many_unknown_squares_as_mines_proves_them_all()
    {
        // Everything but the corner opens at the start, so its neighbors can only mean one thing.
        var test = new TestMission(
            new MissionRules(),
            "S..*",
            "....",
            "...G");

        var known = Deduction.From(test.Mission, useSubsets: false);

        Assert.True(known.IsMine(new Cell(3, 0)));
        Assert.True(known.IsSafe(new Cell(3, 1)));
    }

    [Fact]
    public void Comparing_two_numbers_proves_what_single_numbers_cannot()
    {
        // The classic "1-1" next to a wall. The 1 at (0, 1) sees two hidden squares; the 1 at
        // (1, 1) sees the same two and a third one, which therefore has no mine.
        var test = new TestMission(
            new MissionRules(),
            "*...",
            "..#.",
            "S.#.",
            "..#G");
        var third = new Cell(2, 0);

        var single = Deduction.From(test.Mission, useSubsets: false);
        var pairs = Deduction.From(test.Mission);

        Assert.Equal((1, 1), (test.At(0, 1).Number, test.At(1, 1).Number));
        Assert.True(single.IsUnknown(third));
        Assert.True(pairs.IsSafe(third));
    }

    [Fact]
    public void Proofs_are_never_wrong_on_random_fields()
    {
        for (var seed = 1; seed <= 25; seed++)
        {
            var map = MapGenerator.Generate(new QuickMissionSettings { Mines = Amount.High }.ToRules(), seed);
            var mission = new Mission(map, new Core.Events.EventBus());
            var bot = new OperatorBot(BotProfile.Medium, new Random(seed));
            for (var i = 0; i < 60 && mission.Phase == MissionPhase.Active; i++)
            {
                var known = Deduction.From(mission);
                foreach (var cell in mission.Size.All().Where(cell => mission.At(cell).Status == CellStatus.Hidden))
                {
                    Assert.False(known.IsSafe(cell) && map.Field.HasMine(cell), $"Seed {seed}: {cell} was called safe.");
                    Assert.False(known.IsMine(cell) && !map.Field.HasMine(cell), $"Seed {seed}: {cell} was called a mine.");
                }

                mission.Execute(bot.NextCommand(mission, 0f));
            }
        }
    }
}

public class MapGeneratorTests
{
    [Fact]
    public void The_same_seed_gives_the_same_field()
    {
        var rules = new QuickMissionSettings().ToRules();

        var first = MapGenerator.Generate(rules, 42);
        var second = MapGenerator.Search(rules, 42).Last()!;
        var other = MapGenerator.Generate(rules, 43);

        Assert.Equal(Mines(first), Mines(second));
        Assert.NotEqual(Mines(first), Mines(other));
    }

    [Fact]
    public void Every_kind_of_quick_mission_can_be_solved_without_guessing()
    {
        foreach (var size in Enum.GetValues<FieldSize>())
        {
            foreach (var mines in Enum.GetValues<Amount>())
            {
                foreach (var scans in Enum.GetValues<Amount>())
                {
                    foreach (var unstable in Enum.GetValues<Amount>())
                    {
                        var quick = new QuickMissionSettings { Size = size, Mines = mines, Scans = scans, Unstable = unstable, Armor = 0 };
                        var map = MapGenerator.Generate(quick.ToRules(), 7);

                        // Solving again must repeat the proof stored in the map.
                        var again = MapGenerator.Solve(map.Field, map.Rules);
                        Assert.Equal((map.SolverSteps, map.SolverScans), (again!.SolverSteps, again.SolverScans));
                        Assert.InRange(map.SolverScans, 0, map.Rules.Scans);
                    }
                }
            }
        }
    }

    [Fact]
    public void Impossible_crowding_gives_up_mines_instead_of_hanging()
    {
        var rules = new MissionRules { Width = 10, Height = 8, Mines = 60, Scans = 1 };

        var map = MapGenerator.Generate(rules, 1);

        Assert.InRange(map.Field.MineCount, 1, 59);
    }

    [Fact]
    public void A_field_that_needs_a_guess_is_rejected()
    {
        // One of the two squares after the start has a mine and nothing tells which.
        var field = Minefield.Parse(
            "S.*.",
            "...G");

        Assert.Null(MapGenerator.Solve(Minefield.Parse("S*G", "..."), new MissionRules { Scans = 0 }));
        Assert.NotNull(MapGenerator.Solve(field, new MissionRules { Scans = 1 }));
    }

    private static bool[] Mines(MissionMap map) => map.Field.Size.All().Select(map.Field.HasMine).ToArray();
}

public class WalkwayTests
{
    [Fact]
    public void A_click_walks_over_solid_open_ground_only()
    {
        var test = new TestMission(
            new MissionRules(),
            "S.~..",
            ".....",
            "....G");

        var path = Walkway.To(test.Mission, new Cell(4, 0));

        Assert.Equal(new Cell(4, 0), path[^1]);
        Assert.DoesNotContain(new Cell(2, 0), path);
    }

    [Fact]
    public void A_risky_square_can_only_be_the_last_one()
    {
        var test = new TestMission(
            new MissionRules(),
            "S.*..",
            "..*..",
            "..*.G");

        Assert.Equal(new[] { new Cell(1, 0), new Cell(2, 0) }, Walkway.To(test.Mission, new Cell(2, 0)));
        Assert.Empty(Walkway.To(test.Mission, new Cell(3, 0)));
        Assert.Empty(Walkway.To(test.Mission, new Cell(9, 9)));
    }
}
