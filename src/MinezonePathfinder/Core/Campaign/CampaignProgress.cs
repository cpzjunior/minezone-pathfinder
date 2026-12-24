using System;
using System.Collections.Generic;
using System.Linq;
using MinezonePathfinder.Core.Rules;

namespace MinezonePathfinder.Core.Campaign;

/// <summary>The best a player has done on one mission.</summary>
public sealed class MissionRecord
{
    /// <summary>Most stars earned in a single attempt (0 to 3).</summary>
    public int Stars { get; set; }

    /// <summary>Fewest steps of a won attempt; 0 if never won.</summary>
    public int BestSteps { get; set; }

    /// <summary>How many times the route was opened.</summary>
    public int Wins { get; set; }

    /// <summary>How many times the player tried.</summary>
    public int Attempts { get; set; }
}

/// <summary>What a finished mission changed in the campaign.</summary>
/// <param name="NewStars">Stars added to the total.</param>
/// <param name="NewBestSteps">True if the route is the shortest so far (not on the first win).</param>
/// <param name="Unlocked">Mission opened by this win, if any.</param>
public sealed record CampaignUpdate(int NewStars, bool NewBestSteps, MissionId? Unlocked);

/// <summary>
/// Campaign progress, saved as JSON. Winning a mission opens the next one; stars are for whoever
/// wants to come back and do better.
/// </summary>
public sealed class CampaignProgress
{
    /// <summary>Records per mission; a missing entry means never played.</summary>
    public Dictionary<MissionId, MissionRecord> Records { get; set; } = new();

    /// <summary>Sum of the best stars of every mission.</summary>
    public int TotalStars => Records.Values.Sum(record => record.Stars);

    /// <summary>Record of a mission (an empty one if never played).</summary>
    /// <param name="mission">Which mission.</param>
    public MissionRecord RecordOf(MissionId mission) => Records.TryGetValue(mission, out var record) ? record : new MissionRecord();

    /// <summary>True if the mission can be played: it is the first, or the previous one was won.</summary>
    /// <param name="mission">Which mission.</param>
    public bool IsUnlocked(MissionId mission)
    {
        var number = MissionCatalog.NumberOf(mission);
        return number == 1 || RecordOf(MissionCatalog.All[number - 2].Id).Wins > 0;
    }

    /// <summary>Stores the result of an attempt and reports what changed.</summary>
    /// <param name="mission">Mission played.</param>
    /// <param name="result">How it went.</param>
    public CampaignUpdate Record(MissionId mission, MissionResult result)
    {
        if (!Records.TryGetValue(mission, out var record))
        {
            record = new MissionRecord();
            Records[mission] = record;
        }

        record.Attempts++;
        var newStars = Math.Max(0, result.Stars - record.Stars);
        record.Stars = Math.Max(record.Stars, result.Stars);
        if (!result.Won)
        {
            return new CampaignUpdate(newStars, false, null);
        }

        var firstWin = record.Wins == 0;
        var newBest = !firstWin && result.Steps < record.BestSteps;
        record.Wins++;
        record.BestSteps = firstWin ? result.Steps : Math.Min(record.BestSteps, result.Steps);
        return new CampaignUpdate(newStars, newBest, firstWin ? MissionCatalog.Next(mission) : null);
    }

    /// <summary>Fixes values that may have been hand-edited or saved by an older version.</summary>
    public void Sanitize()
    {
        Records = (Records ?? new Dictionary<MissionId, MissionRecord>())
            .Where(pair => Enum.IsDefined(pair.Key) && pair.Value is not null)
            .ToDictionary(pair => pair.Key, pair => pair.Value);

        foreach (var record in Records.Values)
        {
            record.Stars = Math.Clamp(record.Stars, 0, MissionCatalog.StarsPerMission);
            record.BestSteps = Math.Max(0, record.BestSteps);
            record.Wins = Math.Max(0, record.Wins);
            record.Attempts = Math.Max(record.Wins, record.Attempts);
        }
    }
}
