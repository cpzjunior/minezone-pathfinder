using System;
using MinezonePathfinder.Core.Rules;

namespace MinezonePathfinder.Settings;

/// <summary>Board size of a quick mission.</summary>
public enum FieldSize
{
    /// <summary>10 x 8 squares.</summary>
    Small,

    /// <summary>16 x 10 squares.</summary>
    Medium,

    /// <summary>22 x 12 squares.</summary>
    Large,
}

/// <summary>A three-step amount, used by several quick mission options.</summary>
public enum Amount
{
    /// <summary>Little.</summary>
    Low,

    /// <summary>The usual.</summary>
    Normal,

    /// <summary>A lot.</summary>
    High,
}

/// <summary>
/// Choices of the quick mission screen. They become <see cref="MissionRules"/>, so a quick
/// mission runs on exactly the same code as the campaign.
/// </summary>
public sealed class QuickMissionSettings
{
    /// <summary>Most armor that can be chosen.</summary>
    public const int MaxArmor = 3;

    /// <summary>Longest seed the player can type; nine digits always fit an <c>int</c>.</summary>
    public const int MaxSeedDigits = 9;

    /// <summary>Board size.</summary>
    public FieldSize Size { get; set; } = FieldSize.Medium;

    /// <summary>How crowded the field is.</summary>
    public Amount Mines { get; set; } = Amount.Normal;

    /// <summary>Scanner charges.</summary>
    public Amount Scans { get; set; } = Amount.Normal;

    /// <summary>Unstable ground; <see cref="Amount.Low"/> means none.</summary>
    public Amount Unstable { get; set; } = Amount.Normal;

    /// <summary>Explosions the operator survives.</summary>
    public int Armor { get; set; } = 1;

    /// <summary>Digits typed by the player; empty for a random map.</summary>
    public string Seed { get; set; } = string.Empty;

    /// <summary>The seed to use: the typed one, or a random one.</summary>
    /// <param name="random">Seed used when nothing was typed.</param>
    public int SeedOr(int random) => int.TryParse(Seed, out var seed) ? seed : random;

    /// <summary>Turns the choices into rules. Amounts are shares of the board, so every size feels alike.</summary>
    public MissionRules ToRules()
    {
        var (width, height) = Size switch
        {
            FieldSize.Small => (10, 8),
            FieldSize.Large => (22, 12),
            _ => (16, 10),
        };
        var squares = width * height;

        return new MissionRules
        {
            Width = width,
            Height = height,
            Mines = (int)(squares * Pick(Mines, 0.13, 0.17, 0.21)),
            Ruins = squares / 25,
            Unstable = (int)(squares * Pick(Unstable, 0, 0.06, 0.16)),
            Scans = (int)Math.Round((width / 4.0 + 1) * Pick(Scans, 0.6, 1, 1.6)),
            Armor = Armor,
        };
    }

    /// <summary>Brings every value back into its valid range.</summary>
    public void Sanitize()
    {
        Size = Enum.IsDefined(Size) ? Size : FieldSize.Medium;
        Mines = Enum.IsDefined(Mines) ? Mines : Amount.Normal;
        Scans = Enum.IsDefined(Scans) ? Scans : Amount.Normal;
        Unstable = Enum.IsDefined(Unstable) ? Unstable : Amount.Normal;
        Armor = Math.Clamp(Armor, 0, MaxArmor);
        Seed = Seed is { Length: <= MaxSeedDigits } && int.TryParse(Seed, out var seed) && seed >= 0 ? Seed : string.Empty;
    }

    private static double Pick(Amount amount, double low, double normal, double high) => amount switch
    {
        Amount.Low => low,
        Amount.High => high,
        _ => normal,
    };
}
