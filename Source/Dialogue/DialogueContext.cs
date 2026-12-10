namespace Markwardt.ZombieSurvival;

/// <summary>Why a waiting survivor cannot join now. It is part of the context so a refusal is said in the dialogue instead of in a prompt.</summary>
public enum DialogueBlock
{
    /// <summary>Nothing stops them.</summary>
    None,

    /// <summary>Zombies hold their building.</summary>
    Held,

    /// <summary>The base cannot feed more people.</summary>
    Full,

    /// <summary>Their kind of specialist is not on the way yet because the Communications source is not connected.</summary>
    Locked,

    /// <summary>They already joined, died or left.</summary>
    Gone,
}

/// <summary>A snapshot of everything a dialogue can ask about: the speaker, the player, the world and what has been found out. It has no engine state, so conditions are plain functions of it.</summary>
public sealed record DialogueContext
{
    private static readonly IReadOnlyDictionary<string, int> noItems = new Dictionary<string, int>();

    private static readonly IReadOnlyDictionary<SkillKind, int> noSkills = new Dictionary<SkillKind, int>();

    private static readonly IReadOnlySet<string> noStrings = new HashSet<string>();

    private static readonly IReadOnlySet<DiscoveryFlag> noFlags = new HashSet<DiscoveryFlag>();

    private static readonly IReadOnlySet<SurvivorRole> noRoles = new HashSet<SurvivorRole>();

    private static readonly IReadOnlyDictionary<string, string> noVars = new Dictionary<string, string>();

    /// <summary>Gets who is talking.</summary>
    public required DialogueSpeaker Speaker { get; init; }

    /// <summary>Gets the personal story of the speaker, or null for people who have none.</summary>
    public SurvivorStory? Story { get; init; }

    /// <summary>Gets the world seed, which with the speaker and the visit decides which of several lines is said.</summary>
    public int Seed { get; init; }

    /// <summary>Gets the district the talk happens in.</summary>
    public District District { get; init; }

    /// <summary>Gets the number of the day, from one.</summary>
    public int Day { get; init; } = 1;

    /// <summary>Gets the hour of the day, from 0 to 24.</summary>
    public float Hour { get; init; } = 12f;

    /// <summary>Gets how many times the player talked to this speaker before this talk.</summary>
    public int Visits { get; init; }

    /// <summary>Gets how much the speaker trusts the players, from 0 to <see cref="DialogueState.MaxTrust"/>.</summary>
    public int Trust { get; init; }

    /// <summary>Gets the items of the local bag by id.</summary>
    public IReadOnlyDictionary<string, int> Bag { get; init; } = noItems;

    /// <summary>Gets the skill levels of the local player.</summary>
    public IReadOnlyDictionary<SkillKind, int> Skills { get; init; } = noSkills;

    /// <summary>Gets the contract reputation level, from 1.</summary>
    public int Reputation { get; init; } = 1;

    /// <summary>Gets the contract jobs taken.</summary>
    public int ActiveJobs { get; init; }

    /// <summary>Gets whether a base was chosen.</summary>
    public bool BaseSet { get; init; }

    /// <summary>Gets where the alarm beacon stands.</summary>
    public BeaconPhase Beacon { get; init; }

    /// <summary>Gets how many groups of sources are revealed, from one.</summary>
    public int Groups { get; init; } = 1;

    /// <summary>Gets the outposts held.</summary>
    public int Outposts { get; init; }

    /// <summary>Gets the base projects built.</summary>
    public int Projects { get; init; }

    /// <summary>Gets whether the Communications source is connected.</summary>
    public bool SpecialistsKnown { get; init; }

    /// <summary>Gets everyone on the roster.</summary>
    public int Roster { get; init; }

    /// <summary>Gets how many regular survivors the base can have.</summary>
    public int Capacity { get; init; } = 2;

    /// <summary>Gets how many regular survivors are on the roster.</summary>
    public int RegularCount { get; init; }

    /// <summary>Gets how many survivors travel with the local player.</summary>
    public int PartySize { get; init; }

    /// <summary>Gets the guards that defend the base.</summary>
    public int GuardStrength { get; init; }

    /// <summary>Gets the base storage count of the foods survivors eat.</summary>
    public int StashFood { get; init; }

    /// <summary>Gets the roles that can be given to the speaker now.</summary>
    public IReadOnlySet<SurvivorRole> OpenRoles { get; init; } = noRoles;

    /// <summary>Gets why a waiting survivor cannot join now.</summary>
    public DialogueBlock Block { get; init; }

    /// <summary>Gets the role of the speaker when they are on the roster.</summary>
    public SurvivorRole Role { get; init; }

    /// <summary>Gets how many meals in a row the speaker went without.</summary>
    public int Missed { get; init; }

    /// <summary>Gets whether the survivor spoken to lost their last meal to foul water.</summary>
    public bool MemberSick { get; init; }

    /// <summary>Gets how many requests the speaker saw finished.</summary>
    public int Loyalty { get; init; }

    /// <summary>Gets whether the speaker has a request open.</summary>
    public bool HasRequest { get; init; }

    /// <summary>Gets whether the speaker could be asked for something to do now.</summary>
    public bool CanAskRequest { get; init; }

    /// <summary>Gets whether the local party holds its ground.</summary>
    public bool PartyHolding { get; init; }

    /// <summary>Gets the health of the local player as a fraction.</summary>
    public float HealthFraction { get; init; } = 1f;

    /// <summary>Gets the health of the speaker as a fraction, for a party member.</summary>
    public float MemberHealth { get; init; } = 1f;

    /// <summary>Gets how many living zombies are in the zone.</summary>
    public int ZombiesNear { get; init; }

    /// <summary>Gets whether a trader stands in a street now.</summary>
    public bool TraderHere { get; init; }

    /// <summary>Gets how the people of the city see the players.</summary>
    public Standing Standing { get; init; } = Standing.None;

    /// <summary>Gets the flags the players set in earlier talks, and the flags of their standing and deeds.</summary>
    public IReadOnlySet<string> Flags { get; init; } = noStrings;

    /// <summary>Gets what the local player has found out.</summary>
    public IReadOnlySet<DiscoveryFlag> Discovered { get; init; } = noFlags;

    /// <summary>Gets the ids of the hints already in the journal.</summary>
    public IReadOnlySet<string> HintsShown { get; init; } = noStrings;

    /// <summary>Gets the keys of the rumours the local player has heard.</summary>
    public IReadOnlySet<string> Heard { get; init; } = noStrings;

    /// <summary>Gets the places the speaker already told of, as <see cref="RumorCatalog.PlaceKey"/> names them.</summary>
    public IReadOnlySet<string> Told { get; init; } = noStrings;

    /// <summary>Gets the places rumours can be about right now, by rumour key. A rumour with no place cannot be told.</summary>
    public IReadOnlyDictionary<string, int> Places { get; init; } = noItems;

    /// <summary>Gets the values of the variables lines can use, such as the district and the place names.</summary>
    public IReadOnlyDictionary<string, string> Vars { get; init; } = noVars;

    /// <summary>Gets the weapon the local player holds, or null.</summary>
    public ItemStack? Held { get; init; }

    /// <summary>Gets how many pieces of armor the local player wears.</summary>
    public int ArmorWorn { get; init; }

    /// <summary>Gets how worn the worn armor is on average, from zero to one.</summary>
    public float ArmorWear { get; init; }

    /// <summary>Gets whether the local player is sick.</summary>
    public bool Sick { get; init; }

    /// <summary>Gets whether a dog walks with the local player.</summary>
    public bool HasDog { get; init; }

    /// <summary>Gets whether that dog is hurt or hungry.</summary>
    public bool DogNeedsCare { get; init; }

    /// <summary>Gets whether the local player carries a buff from a place.</summary>
    public bool Buffed { get; init; }

    /// <summary>Gets how often each limited service of the speaker was used today, by service.</summary>
    public IReadOnlyDictionary<string, int> Uses { get; init; } = noItems;

    /// <summary>Gets whether it is dark: between 19:30 and 6:00.</summary>
    public bool IsNight
        => Hour >= 19.5f || Hour < 6f;

    /// <summary>Gets whether the speaker was met before.</summary>
    public bool Met
        => Visits > 0;

    /// <summary>Returns how many of an item the local bag holds.</summary>
    public int Count(string item)
        => Bag.GetValueOrDefault(item);

    /// <summary>Returns whether the local bag holds everything a survivor asks for.</summary>
    public bool CanAfford
        => Speaker.Cost.All(c => Count(c.Item) >= c.Count);

    /// <summary>Returns how often a limited service of the speaker was used today.</summary>
    public int UsedToday(string service)
        => Uses.GetValueOrDefault(service);

    /// <summary>Returns the level of a skill of the local player.</summary>
    public int Level(SkillKind kind)
        => Skills.GetValueOrDefault(kind);

    /// <summary>Gets whether the speaker has told of as many places as one person knows.</summary>
    public bool ToldOut
        => Told.Count >= RumorCatalog.PlacesPerPerson;

    /// <summary>Returns whether the speaker can name the place of a rumour: it has one, and it is among those they told or they know of one more.</summary>
    public bool CanName(string rumor)
        => Places.TryGetValue(rumor, out int place) && (!ToldOut || Told.Contains(RumorCatalog.PlaceKey(rumor, place)));

    /// <summary>Returns whether a rumour can be told now: the speaker can name its place and the local player has not heard it.</summary>
    public bool CanTell(string rumor)
        => CanName(rumor) && !Heard.Contains(rumor);
}
