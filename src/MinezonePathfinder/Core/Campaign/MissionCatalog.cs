using System;
using System.Collections.Generic;
using System.Linq;
using MinezonePathfinder.Core.Generation;
using MinezonePathfinder.Core.Rules;

namespace MinezonePathfinder.Core.Campaign;

/// <summary>Missions of the campaign, in order.</summary>
public enum MissionId
{
    /// <summary>A small, almost empty field.</summary>
    BootCamp,

    /// <summary>More mines: the scanner starts to matter.</summary>
    FirstSweep,

    /// <summary>Ruined walls close the straight ways.</summary>
    OldTown,

    /// <summary>
    /// Comparing two numbers. On screen it is called "Side by Side"; the name here is older and
    /// stays because the save files use it.
    /// </summary>
    BareHands,

    /// <summary>Unstable ground.</summary>
    LooseGround,

    /// <summary>So much unstable ground that explosions spread.</summary>
    ChainReaction,

    /// <summary>Two checkpoints before the destination.</summary>
    Checkpoints,

    /// <summary>Few charges, with crates on the field.</summary>
    SupplyDrop,

    /// <summary>The scanner only reaches the next square.</summary>
    WeakSignal,

    /// <summary>Far numbers go dark.</summary>
    NightWatch,

    /// <summary>A step limit.</summary>
    LastRations,

    /// <summary>Everything together.</summary>
    SafeRoute,
}

/// <summary>
/// The place around a mission. It only changes how things look, never the rules or the map.
/// </summary>
public enum Scenery
{
    /// <summary>Tents, sandbags and practice targets.</summary>
    TrainingCamp,

    /// <summary>Houses, fences and a well.</summary>
    Village,

    /// <summary>Bombed buildings around a clinic.</summary>
    RuinedTown,

    /// <summary>Trees and old trenches.</summary>
    OpenField,

    /// <summary>Burnt trees and shell holes.</summary>
    ShelledWoods,

    /// <summary>Sheds, crates and barrels.</summary>
    Depot,

    /// <summary>Antennas and the trucks of the convoy.</summary>
    RadioPost,

    /// <summary>Parachutes, crates and a plane.</summary>
    DropZone,

    /// <summary>Rocks and fallen poles.</summary>
    RockyGround,

    /// <summary>A village, made for the night: its windows light up.</summary>
    NightVillage,

    /// <summary>Dry earth and a small camp.</summary>
    DryLand,

    /// <summary>Mountains, houses and the border post.</summary>
    BorderValley,
}

/// <summary>A mission of the campaign.</summary>
/// <param name="Id">Which one.</param>
/// <param name="Seed">Seed of its field: everyone plays the same map.</param>
/// <param name="Scenery">Where it happens.</param>
/// <param name="Rules">Its rules.</param>
public sealed record MissionDefinition(MissionId Id, int Seed, Scenery Scenery, MissionRules Rules)
{
    /// <summary>Builds the field.</summary>
    public MissionMap CreateMap() => MapGenerator.Generate(Rules, Seed);
}

/// <summary>
/// The campaign as data. Each mission changes one thing, so the player always learns one idea at
/// a time. No mission gives armor: setting off a mine ends the attempt. A new mission is a new
/// entry here, not new code.
/// </summary>
public static class MissionCatalog
{
    /// <summary>Stars a mission can give.</summary>
    public const int StarsPerMission = 3;

    /// <summary>Every mission, in order.</summary>
    public static readonly IReadOnlyList<MissionDefinition> All = new[]
    {
        new MissionDefinition(MissionId.BootCamp, 9, Scenery.TrainingCamp, new MissionRules { Width = 9, Height = 7, Mines = 6, Scans = 5 }),
        new MissionDefinition(MissionId.FirstSweep, 10, Scenery.Village, new MissionRules { Width = 11, Height = 8, Mines = 15, Scans = 6 }),
        new MissionDefinition(MissionId.OldTown, 13, Scenery.RuinedTown, new MissionRules { Width = 13, Height = 9, Mines = 17, Ruins = 18, Scans = 6 }),
        new MissionDefinition(MissionId.BareHands, 8, Scenery.OpenField, new MissionRules { Width = 13, Height = 9, Mines = 21, Ruins = 8, Scans = 6 }),
        new MissionDefinition(MissionId.LooseGround, 19, Scenery.ShelledWoods, new MissionRules { Width = 14, Height = 9, Mines = 23, Ruins = 6, Unstable = 14, Scans = 6 }),
        new MissionDefinition(MissionId.ChainReaction, 19, Scenery.Depot, new MissionRules { Width = 15, Height = 10, Mines = 28, Unstable = 32, Scans = 6 }),
        new MissionDefinition(MissionId.Checkpoints, 38, Scenery.RadioPost, new MissionRules { Width = 16, Height = 10, Mines = 32, Ruins = 8, Unstable = 8, Checkpoints = 2, Scans = 7 }),
        new MissionDefinition(MissionId.SupplyDrop, 8, Scenery.DropZone, new MissionRules { Width = 17, Height = 10, Mines = 35, Ruins = 8, Unstable = 8, Supplies = 5, Scans = 2 }),
        new MissionDefinition(MissionId.WeakSignal, 1, Scenery.RockyGround, new MissionRules { Width = 17, Height = 10, Mines = 36, Ruins = 10, Unstable = 10, Scans = 7, ScanRange = 1 }),
        new MissionDefinition(MissionId.NightWatch, 1, Scenery.NightVillage, new MissionRules { Width = 17, Height = 10, Mines = 36, Ruins = 10, Unstable = 8, Scans = 7, VisionRadius = 3 }),
        new MissionDefinition(MissionId.LastRations, 32, Scenery.DryLand, new MissionRules { Width = 19, Height = 11, Mines = 46, Ruins = 12, Unstable = 12, Scans = 8, RationFactor = 1.5f }),
        new MissionDefinition(MissionId.SafeRoute, 10, Scenery.BorderValley, new MissionRules { Width = 22, Height = 12, Mines = 58, Ruins = 16, Unstable = 20, Checkpoints = 2, Supplies = 3, Scans = 6, ScanRange = 2, VisionRadius = 5, RationFactor = 1.8f }),
    };

    /// <summary>Stars of the whole campaign.</summary>
    public static int MaxStars => All.Count * StarsPerMission;

    /// <summary>Finds a mission.</summary>
    /// <param name="id">Which one.</param>
    public static MissionDefinition Get(MissionId id) => All.First(mission => mission.Id == id);

    /// <summary>Position in the campaign, starting at 1.</summary>
    /// <param name="id">Which mission.</param>
    public static int NumberOf(MissionId id) => All.ToList().FindIndex(mission => mission.Id == id) + 1;

    /// <summary>The mission after another one, or null after the last.</summary>
    /// <param name="id">Which mission.</param>
    public static MissionId? Next(MissionId id)
    {
        var number = NumberOf(id);
        return number < All.Count ? All[number].Id : null;
    }
}
