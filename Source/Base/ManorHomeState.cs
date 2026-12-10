namespace Markwardt.ZombieSurvival;

/// <summary>A survivor whose things are about the manor.</summary>
/// <param name="Id">The survivor.</param>
/// <param name="Trade">What they did before, which picks the tool or garment hung up.</param>
/// <param name="Thing">The belonging they carried out.</param>
/// <param name="Away">Whether they are out with a player, so their peg is empty.</param>
public readonly record struct ManorResident(int Id, SurvivorTrade Trade, Belonging Thing, bool Away);

/// <summary>What the manor remembers, read from the state all players share: the days lived, the people at home and what was done. Pure data.</summary>
public sealed record ManorHomeState
{
    /// <summary>The most survivors whose things are shown.</summary>
    public static readonly int MostResidents = 8;

    /// <summary>Gets the day number, from one.</summary>
    public int Day { get; init; } = 1;

    /// <summary>Gets the survivors who live at the manor.</summary>
    public IReadOnlyList<ManorResident> Residents { get; init; } = [];

    /// <summary>Gets the raids held against.</summary>
    public int Raids { get; init; }

    /// <summary>Gets the outposts held.</summary>
    public int Outposts { get; init; }

    /// <summary>Gets the districts entered.</summary>
    public int Districts { get; init; }

    /// <summary>Gets the jobs handed in.</summary>
    public int Jobs { get; init; }

    /// <summary>Gets the districts freed of the camp that held them.</summary>
    public int CampsFreed { get; init; }

    /// <summary>Gets the source guardians put down.</summary>
    public int Elites { get; init; }

    /// <summary>Gets the crew and players who died.</summary>
    public int Fallen { get; init; }

    /// <summary>Gets the fish caught.</summary>
    public int Fish { get; init; }

    /// <summary>Gets the dogs and other strays befriended.</summary>
    public int Pets { get; init; }

    /// <summary>Gets the zombie powers researched.</summary>
    public int Powers { get; init; }

    /// <summary>Gets whether the final raid was won.</summary>
    public bool Won { get; init; }

    /// <summary>Gets a text that changes exactly when something the manor shows changes.</summary>
    public string Key
        => string.Join('|', ManorHomePlan.DayStep(Day), Day % 28, Math.Min(Raids, 6), Math.Min(Outposts, 12), Math.Min(Districts, 8), Math.Min(Jobs, 12), Math.Min(CampsFreed, 4), Math.Min(Elites, 1), Math.Min(Fallen, 4), Math.Min(Fish, 10), Math.Min(Pets, 2), Math.Min(Powers, 1), Won, string.Join(';', Residents.Select(r => $"{r.Id},{r.Trade},{r.Thing},{r.Away}")));
}
