namespace Markwardt.ZombieSurvival;

/// <summary>What a hint looks at: how long the player has played, whether it is night, whether they carry a weapon and the counters of the game.</summary>
public sealed record HintContext(double PlayMinutes, bool Night, bool HasWeapon, IReadOnlyDictionary<PlayStat, int> Stats)
{
    /// <summary>Gets the type of the raid the players last heard coming, or the ordinary raid.</summary>
    public RaidType Raid { get; init; }

    /// <summary>Gets what the body of the player is complaining of now.</summary>
    public SurvivalSigns Needs { get; init; }

    /// <summary>Gets the weather event that is on now, or none.</summary>
    public WorldEventKind Weather { get; init; }

    /// <summary>Gets whether the player has been up to a handcart or a salvage pile.</summary>
    public bool SawHaul { get; init; }

    /// <summary>Gets whether the player has seen a parked car with a live alarm.</summary>
    public bool SawLiveCar { get; init; }

    /// <summary>Gets whether the player has seen leaked fuel.</summary>
    public bool SawFuelSpill { get; init; }

    /// <summary>Gets whether the player has seen broken glass in a street.</summary>
    public bool SawGlass { get; init; }

    /// <summary>Gets whether the player has come across a happening of a day.</summary>
    public bool SawDaily { get; init; }

    /// <summary>Gets whether the player has come upon a scene left in a room.</summary>
    public bool SawScene { get; init; }

    /// <summary>Gets whether a survivor's errand out in the streets is open.</summary>
    public bool ErrandOpen { get; init; }

    /// <summary>Gets whether the player has seen rotten floorboards.</summary>
    public bool SawRottenFloor { get; init; }

    /// <summary>Gets whether the player has seen a sagging ceiling.</summary>
    public bool SawSaggingCeiling { get; init; }

    /// <summary>Gets whether the player has seen a pack of wild dogs.</summary>
    public bool SawFerals { get; init; }

    /// <summary>Gets whether the player has ever held an item. Without it nothing counts as met.</summary>
    public Func<string, bool> HasMet { get; init; } = _ => false;

    /// <summary>Returns whether the player has met an item: it was ever in their bag.</summary>
    public bool Seen(string item)
        => HasMet(item);

    /// <summary>Returns a counter of the game, zero when it is not known.</summary>
    public int Get(PlayStat stat)
        => Stats.GetValueOrDefault(stat);
}
