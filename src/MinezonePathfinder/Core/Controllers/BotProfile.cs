namespace MinezonePathfinder.Core.Controllers;

/// <summary>How well a computer operator plays.</summary>
/// <param name="Name">Name shown in reports.</param>
/// <param name="ComparesNumbers">True to compare pairs of numbers, not only one at a time.</param>
/// <param name="MistakeChance">Chance, each time it plans, of trusting a square it has not proved.</param>
/// <param name="ScanCost">How many steps it would rather walk than use one charge.</param>
/// <param name="Guesses">True to take a chance when nothing else is left; false to give up.</param>
public sealed record BotProfile(string Name, bool ComparesNumbers, double MistakeChance, int ScanCost, bool Guesses)
{
    /// <summary>A beginner: reads one number at a time and slips now and then.</summary>
    public static readonly BotProfile Weak = new("weak", false, 0.08, 4, true);

    /// <summary>Knows the game and rarely slips.</summary>
    public static readonly BotProfile Medium = new("medium", true, 0.035, 8, true);

    /// <summary>An expert who almost never slips.</summary>
    public static readonly BotProfile Strong = new("strong", true, 0.015, 12, true);

    /// <summary>Never slips and never guesses. A map it finishes can be finished by logic alone.</summary>
    public static readonly BotProfile Solver = new("solver", true, 0, 12, false);
}
