using System.Linq;
using MinezonePathfinder.Core.Board;
using MinezonePathfinder.Core.Events;
using MinezonePathfinder.Core.Rules;
using Xunit;

namespace MinezonePathfinder.Tests;

public class MissionTests
{
    private static readonly MissionRules Rules = new() { Scans = 3, ScanRange = 3, Armor = 0 };

    [Fact]
    public void Opening_a_zero_opens_its_neighbors_up_to_the_numbers()
    {
        var test = new TestMission(
            Rules,
            "S...*.G",
            "....*..",
            ".......");

        Assert.Equal(CellStatus.Open, test.At(2, 0).Status);
        Assert.Equal(0, test.At(2, 0).Number);
        Assert.Equal(2, test.At(3, 0).Number);
        Assert.Equal(CellStatus.Hidden, test.At(4, 0).Status);
        Assert.Equal(CellStatus.Hidden, test.At(5, 2).Status);
    }

    [Fact]
    public void Reaching_the_goal_opens_the_route()
    {
        var test = new TestMission(Rules, "S..G");
        var ended = test.Record<MissionEnded>();

        test.Walk("RRR");

        Assert.Equal(MissionPhase.Over, test.Mission.Phase);
        Assert.Equal(EndCause.RouteOpened, Assert.Single(ended).Result.Cause);
        Assert.Equal(3, test.Mission.Steps);
    }

    [Fact]
    public void Stepping_on_a_mine_without_armor_ends_the_mission()
    {
        var test = new TestMission(
            Rules,
            "S*..",
            "...G");

        test.Walk("R");

        Assert.Equal(EndCause.Explosion, test.Mission.Result!.Cause);
        Assert.Equal(0, test.Mission.Result.Stars);
    }

    [Fact]
    public void Armor_absorbs_one_blast_and_the_operator_stays_out_of_the_crater()
    {
        var test = new TestMission(
            Rules with { Armor = 1 },
            "S*..",
            "...G");

        test.Walk("R");

        Assert.Equal(MissionPhase.Active, test.Mission.Phase);
        Assert.Equal(new Cell(0, 0), test.Mission.Operator);
        Assert.Equal(0, test.Mission.ArmorLeft);
        Assert.Equal(CellStatus.Crater, test.At(1, 0).Status);
        Assert.Equal(0, test.At(0, 0).Number);
    }

    [Fact]
    public void The_way_ahead_is_refused_by_walls_flags_craters_and_known_mines()
    {
        var test = new TestMission(
            Rules,
            "S#...",
            "*....",
            "....G");
        var refused = test.Record<CommandRefused>();

        test.Walk("U");
        test.Walk("R");
        test.Flag(0, 1);
        test.Walk("D");
        test.Flag(0, 1);
        test.Scan(0, 1);
        test.Walk("D");

        Assert.Equal(
            new[] { RefusalReason.Blocked, RefusalReason.Blocked, RefusalReason.Flagged, RefusalReason.KnownMine },
            refused.Select(refusal => refusal.Reason));
        Assert.Equal(0, test.Mission.Steps);
    }

    [Fact]
    public void A_scan_marks_a_mine_or_opens_clear_ground_and_costs_one_charge()
    {
        var test = new TestMission(
            Rules,
            "S.*..",
            "..*..",
            "....G");

        Assert.True(test.Scan(2, 0));
        Assert.True(test.Scan(3, 1));

        Assert.Equal(CellStatus.Mine, test.At(2, 0).Status);
        Assert.Equal(CellStatus.Open, test.At(3, 1).Status);
        Assert.Equal(1, test.Mission.ScansLeft);
        Assert.Equal(2, test.Mission.ScansUsed);
    }

    [Fact]
    public void Useless_or_impossible_scans_are_refused_without_losing_a_charge()
    {
        var test = new TestMission(
            Rules with { Scans = 1 },
            "S.*...",
            "..*..G");
        var refused = test.Record<CommandRefused>();

        test.Scan(1, 0);
        test.Scan(5, 0);
        test.Scan(2, 0);
        test.Scan(2, 1);

        Assert.Equal(
            new[] { RefusalReason.NothingToDo, RefusalReason.OutOfRange, RefusalReason.NoScans },
            refused.Select(refusal => refusal.Reason));
    }

    [Fact]
    public void Unstable_ground_holds_one_crossing_and_explodes_on_the_second()
    {
        var test = new TestMission(
            Rules with { Armor = 1 },
            "S~..",
            "...G");

        test.Walk("RR");
        Assert.True(test.At(1, 0).Cracked);
        test.Walk("L");

        Assert.Equal(CellStatus.Crater, test.At(1, 0).Status);
        Assert.Equal(new Cell(2, 0), test.Mission.Operator);
        Assert.Equal(1, test.Mission.Hits);
    }

    [Fact]
    public void Scanning_unstable_ground_sets_off_the_chain_from_a_safe_distance()
    {
        var test = new TestMission(
            Rules,
            "S...~*~..",
            ".........",
            "........G");
        test.Walk("R");
        var chains = test.Record<ChainExploded>();

        test.Scan(4, 0);

        Assert.Equal(MissionPhase.Active, test.Mission.Phase);
        Assert.Equal(
            new[] { new Blast(new Cell(4, 0), 0), new Blast(new Cell(5, 0), 1), new Blast(new Cell(6, 0), 2) },
            Assert.Single(chains).Blasts);
        Assert.Equal(0, test.Mission.LiveMines);
        Assert.Equal(CellStatus.Open, test.At(8, 2).Status);
    }

    [Fact]
    public void A_chain_that_reaches_the_operator_hurts_once()
    {
        var test = new TestMission(
            Rules with { Armor = 2 },
            "S.~~..",
            "..~~..",
            ".....G");
        test.Walk("R");

        test.Scan(3, 0);

        Assert.Equal(1, test.Mission.ArmorLeft);
        Assert.Equal(1, test.Mission.Hits);
    }

    [Fact]
    public void Closing_the_last_way_ends_the_mission()
    {
        var test = new TestMission(
            Rules,
            "S..#..",
            "...~.G",
            "...#..");

        test.Scan(3, 1);

        Assert.Equal(EndCause.NoRoute, test.Mission.Result!.Cause);
    }

    [Fact]
    public void The_goal_waits_for_the_checkpoints()
    {
        var test = new TestMission(Rules, "S.G.C");

        Assert.Equal(new[] { new Cell(4, 0) }, test.Mission.Targets);
        test.Walk("RR");
        Assert.Equal(MissionPhase.Active, test.Mission.Phase);

        test.Walk("RR");
        Assert.Equal(new[] { new Cell(2, 0) }, test.Mission.Targets);

        test.Walk("LL");
        Assert.True(test.Mission.Result!.Won);
    }

    [Fact]
    public void A_crate_gives_one_charge_once()
    {
        var test = new TestMission(Rules, "S+..G");

        test.Walk("RLR");

        Assert.Equal(4, test.Mission.ScansLeft);
        Assert.Equal(Landmark.None, test.At(1, 0).Landmark);
    }

    [Fact]
    public void Rations_end_the_mission_unless_the_last_step_reaches_the_goal()
    {
        var rules = Rules with { RationFactor = 1.5f };
        var late = new TestMission(rules, 2, "S...G");
        var inTime = new TestMission(rules, 2, "S..G.");

        late.Walk("RRR");
        inTime.Walk("RRR");

        Assert.Equal(3, late.Mission.Map.StepLimit);
        Assert.Equal(EndCause.OutOfRations, late.Mission.Result!.Cause);
        Assert.True(inTime.Mission.Result!.Won);
    }

    [Fact]
    public void The_view_never_tells_where_a_mine_is_until_the_end()
    {
        var test = new TestMission(
            Rules,
            "S.*..",
            "..*..",
            "..*.G");

        Assert.Equal(test.At(3, 0), test.At(2, 0));
        Assert.False(test.Mission.RevealMine(new Cell(2, 0)));

        test.Mission.ForceEnd(won: false);

        Assert.True(test.Mission.RevealMine(new Cell(2, 0)));
    }

    [Theory]
    [InlineData(EndCause.RouteOpened, 25, 2, 3)]
    [InlineData(EndCause.RouteOpened, 26, 2, 2)]
    [InlineData(EndCause.RouteOpened, 26, 3, 1)]
    [InlineData(EndCause.Explosion, 5, 0, 0)]
    public void Stars_reward_arriving_a_short_route_and_few_scans(EndCause cause, int steps, int scans, int stars)
    {
        Assert.Equal(stars, new MissionResult(cause, steps, 25, scans, 2, 0).Stars);
    }

    [Fact]
    public void Fields_reject_mines_under_landmarks_and_missing_goals()
    {
        Assert.Throws<System.ArgumentException>(() => Minefield.Parse("S.."));
        Assert.Throws<System.FormatException>(() => Minefield.Parse("S.G", "."));
        Assert.Throws<System.FormatException>(() => Minefield.Parse("S?G"));
    }
}
