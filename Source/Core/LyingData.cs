namespace Markwardt.ZombieSurvival;

/// <summary>What players set down and the world left lying that is kept with the save: traps, campfires, the sites of world events with those guarding their loot, the strays of a pack, the horde under way, how the party members stand and the crew who lie knocked down. Saves without it load with nothing lying about.</summary>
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

    /// <summary>Gets the living guards of loot that world events left and nobody has taken yet.</summary>
    public List<GuardSave> Guards { get; init; } = [];

    /// <summary>Gets the health, downed state and place of each party member.</summary>
    public List<PartySave> Party { get; init; } = [];

    /// <summary>Gets the names of the players whose party was told to hold.</summary>
    public List<string> Holding { get; init; } = [];

    /// <summary>Gets the recruits at work who lie knocked down.</summary>
    public List<CrewDownSave> CrewDown { get; init; } = [];

    /// <summary>Gets the specialists not yet recruited who lie knocked down, keyed by their encounter number.</summary>
    public List<CrewDownSave> WaitingDown { get; init; } = [];
}

/// <summary>One zombie or hostile survivor guarding loot of a world event, as it is kept in a save.</summary>
public sealed record GuardSave
{
    /// <summary>Gets whether it is a hostile survivor rather than a zombie.</summary>
    public bool Hostile { get; init; }

    /// <summary>Gets the number of the <see cref="ZombieKind"/> or <see cref="HostileKind"/>.</summary>
    public int Kind { get; init; }

    /// <summary>Gets the picture variant, so it looks as it did.</summary>
    public int Variant { get; init; }

    /// <summary>Gets the zone it stands in.</summary>
    public int Zone { get; init; }

    /// <summary>Gets its x.</summary>
    public float X { get; init; }

    /// <summary>Gets its y.</summary>
    public float Y { get; init; }

    /// <summary>Gets the share of its health it has left.</summary>
    public float Health { get; init; } = 1f;

    /// <summary>Gets the ids of the event sites it guards.</summary>
    public List<int> Sites { get; init; } = [];

    /// <summary>Gets the marked container it guards, or nothing.</summary>
    public string Cache { get; init; } = string.Empty;

    /// <summary>Gets the building a zombie belongs to, or minus one.</summary>
    public int Building { get; init; } = -1;

    /// <summary>Gets the band of a hostile survivor, or minus one.</summary>
    public int Band { get; init; } = -1;

    /// <summary>Gets the seconds the band of a hostile survivor has been about.</summary>
    public float BandAge { get; init; }
}

/// <summary>How one party member stands, as it is kept in a save.</summary>
public sealed record PartySave
{
    /// <summary>Gets the roster id of the member.</summary>
    public int Member { get; init; }

    /// <summary>Gets the health.</summary>
    public float Health { get; init; }

    /// <summary>Gets whether the member lies downed.</summary>
    public bool Down { get; init; }

    /// <summary>Gets the seconds a downed member has lain.</summary>
    public float DownFor { get; init; }

    /// <summary>Gets the zone of the member, used for one who lies downed or holds.</summary>
    public int Zone { get; init; }

    /// <summary>Gets the x of the member.</summary>
    public float X { get; init; }

    /// <summary>Gets the y of the member.</summary>
    public float Y { get; init; }
}

/// <summary>One knocked down recruit, or specialist waiting to be recruited, as it is kept in a save.</summary>
public sealed record CrewDownSave
{
    /// <summary>Gets the key of the person (<see cref="NpcKeys"/>), or the encounter number of a waiting specialist.</summary>
    public int Key { get; init; }

    /// <summary>Gets the zone they lie in.</summary>
    public int Zone { get; init; }

    /// <summary>Gets their x.</summary>
    public float X { get; init; }

    /// <summary>Gets their y.</summary>
    public float Y { get; init; }

    /// <summary>Gets the seconds they have lain.</summary>
    public float DownFor { get; init; }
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
