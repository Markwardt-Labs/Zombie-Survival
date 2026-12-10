namespace Markwardt.ZombieSurvival;

/// <summary>What players set down and the world left lying that is kept with the save: traps, campfires, the sites of world events, the strays of a pack and the horde under way. Saves without it load with nothing lying about.</summary>
public sealed record LyingData
{
    /// <summary>Gets the traps still armed. Bedrolls are kept with their owner in <see cref="PlayerSave.Bedroll"/>.</summary>
    public List<TrapSave> Traps { get; init; } = [];

    /// <summary>Gets the campfires burning, with the seconds each has left.</summary>
    public List<Campfire> Campfires { get; init; } = [];

    /// <summary>Gets the crates, cargo, wrecks and flares of world events, opened or not.</summary>
    public List<EventSiteSync> Sites { get; init; } = [];

    /// <summary>Gets the id the next event site gets, so an emptied one is never filled again under the same number.</summary>
    public int NextSiteId { get; init; }

    /// <summary>Gets the containers a distress call marked that have not been searched.</summary>
    public List<string> Caches { get; init; } = [];

    /// <summary>Gets the flare of each distress call still burning, by the container it marks.</summary>
    public Dictionary<string, int> Signals { get; init; } = [];

    /// <summary>Gets the strays of a dog pack still out, or nothing.</summary>
    public string Pack { get; init; } = string.Empty;

    /// <summary>Gets the seconds the strays of the pack stay.</summary>
    public float PackLeft { get; init; }

    /// <summary>Gets what is left of the horde that was called or under way, or null. It is called again soon after loading.</summary>
    public HordeSpec? Horde { get; init; }
}

/// <summary>One trap as it is kept in a save, owned by the name of the player who set it.</summary>
public sealed record TrapSave
{
    /// <summary>Gets the number of the <see cref="TrapKind"/>.</summary>
    public int Kind { get; init; }

    /// <summary>Gets the zone it lies in.</summary>
    public int Zone { get; init; }

    /// <summary>Gets its x.</summary>
    public float X { get; init; }

    /// <summary>Gets its y.</summary>
    public float Y { get; init; }

    /// <summary>Gets the name of the player who set it.</summary>
    public string Owner { get; init; } = string.Empty;

    /// <summary>Gets the seconds an alarm still rings, or a struck tripwire still waits.</summary>
    public float Timer { get; init; }
}
