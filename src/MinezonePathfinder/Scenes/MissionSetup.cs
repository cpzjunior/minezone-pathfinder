using System;
using MinezonePathfinder.Core.Campaign;
using MinezonePathfinder.Core.Rules;

namespace MinezonePathfinder.Scenes;

/// <summary>What to play and where to go afterwards.</summary>
/// <param name="Mission">Campaign mission, or null for a quick mission.</param>
/// <param name="Rules">Rules.</param>
/// <param name="Seed">Seed of the map.</param>
/// <param name="ReturnTo">Scene to go back to.</param>
public sealed record MissionSetup(MissionId? Mission, MissionRules Rules, int Seed, IScene ReturnTo)
{
    /// <summary>Prepares a mission of the campaign.</summary>
    /// <param name="id">Which one.</param>
    /// <param name="returnTo">Scene to go back to.</param>
    public static MissionSetup ForCampaign(MissionId id, IScene returnTo)
    {
        var definition = MissionCatalog.Get(id);
        return new MissionSetup(id, definition.Rules, definition.Seed, returnTo);
    }

    /// <summary>
    /// Where the mission happens. A quick mission takes it from the map number, so two players
    /// with the same map also see the same place.
    /// </summary>
    public Scenery Scenery => Mission is { } id
        ? MissionCatalog.Get(id).Scenery
        : (Scenery)(Seed % Enum.GetValues<Scenery>().Length);

    /// <summary>Translation key of the title.</summary>
    public string TitleKey => Mission is { } id ? $"mission.{id}" : "quick.title";
}
