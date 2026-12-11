namespace Markwardt.ZombieSurvival;

/// <summary>Everything stored in a save file.</summary>
public sealed record SaveData
{
    public int Version { get; init; } = 1;

    public string Name { get; init; } = string.Empty;

    public int Seed { get; init; }

    public double PlayTime { get; init; }

    public long SavedAt { get; init; }

    public bool ManorReached { get; init; }

    public List<string> Upgrades { get; init; } = [];

    public Dictionary<string, int> Stash { get; init; } = [];

    public List<string> Searched { get; init; } = [];

    public List<int> Cleared { get; init; } = [];

    /// <summary>Gets the numbers of the rubble heaps a demolitions specialist has cleared.</summary>
    public List<int> ClearedRubble { get; init; } = [];

    public Dictionary<int, DoorSave> Doors { get; init; } = [];

    public float GateHealth { get; init; } = -1;

    public int DirectorCycle { get; init; }

    public int HordesSurvived { get; init; }

    public float Hour { get; init; } = DayCycle.StartHour;

    public CampaignData Campaign { get; init; } = new();

    public SurvivorData Survivors { get; init; } = new();

    public HostileData Hostiles { get; init; } = new();

    /// <summary>Gets the sources whose elite guardian is dead.</summary>
    public EliteData Elites { get; init; } = new();

    /// <summary>Gets the running world event and the wait for the next one.</summary>
    public WorldEventData Events { get; init; } = new();

    /// <summary>Gets the open requests of the survivors and how loyal each has become.</summary>
    public RequestData Requests { get; init; } = new();

    /// <summary>Gets the contract board of the day, the jobs taken and the reputation earned.</summary>
    public ContractData Contracts { get; init; } = new();

    /// <summary>Gets the difficulty the game was started with.</summary>
    public DifficultyLevel Difficulty { get; init; } = DifficultyLevel.Normal;

    /// <summary>Gets the counters of the whole game: kills by kind, distance, districts, nights and the like.</summary>
    public ProgressData Progress { get; init; } = new();

    /// <summary>Gets the state of the living world systems: the market memory, the named weapons found and the feat counters.</summary>
    public LivingData Living { get; init; } = new();

    /// <summary>Gets the ids of the achievements unlocked in this game.</summary>
    public List<string> Achievements { get; init; } = [];

    /// <summary>Gets the ids of the radio broadcasts that have gone out.</summary>
    public List<string> StoryDone { get; init; } = [];

    /// <summary>Gets whether the ending was shown after the final raid was won.</summary>
    public bool EndingSeen { get; init; }

    /// <summary>Gets how often each person was talked to, how much they trust the players and the flags set in talks.</summary>
    public DialogueData Dialogue { get; init; } = new();

    /// <summary>Gets the befriended dogs.</summary>
    public DogData Dogs { get; init; } = new();

    /// <summary>Gets the befriended pets, which are only company. Saves without it load with none.</summary>
    public PetData Pets { get; init; } = new();

    /// <summary>Gets the plants picked, wrecks stripped, rain barrels and snares of the foraging places.</summary>
    public ForageData Forage { get; init; } = new();

    /// <summary>Gets the drinks drawn from each water source, keyed by zone and prop index; null in a save from before they could be drunk from.</summary>
    public Dictionary<string, int>? WaterDrawn { get; init; }

    /// <summary>Gets the trash cans tipped out, keyed by zone and prop index; null while none were, and in older saves.</summary>
    public List<string>? TippedCans { get; init; }

    /// <summary>Gets the planter boxes and their crops.</summary>
    public GardenData Garden { get; init; } = new();

    /// <summary>Gets the handcarts and salvage piles. Saves without it set them out anew.</summary>
    public HaulData Haul { get; init; } = new();

    /// <summary>Gets what was built at the outposts. Saves without it load with their sites bare.</summary>
    public OutpostWorkData OutpostWorks { get; init; } = new();

    /// <summary>Gets the car alarms that have run flat, the spilled fuel that has burned and the cans drained.</summary>
    public StreetHazardData StreetHazards { get; init; } = new();

    /// <summary>Gets the rotten floors that gave way and the ceilings that came down. Saves without it load with all of them whole.</summary>
    public IndoorHazardData IndoorHazards { get; init; } = new();

    /// <summary>Gets the wild dogs that were killed and the dens that were emptied. Saves without it load with every pack whole.</summary>
    public FeralData Ferals { get; init; } = new();

    /// <summary>Gets when the supply plane flies again and a flare it has yet to answer.</summary>
    public SignalData Signal { get; init; } = new();

    /// <summary>Gets the traps, campfires, event sites and strays lying in the world.</summary>
    public LyingData Lying { get; init; } = new();

    /// <summary>Gets what the base has gathered up to show: rain in its barrels, the recent fill of the stash and today's occasion. Saves without it load with none.</summary>
    public DressingData Dressing { get; init; } = new();

    /// <summary>Gets the bodies still lying, the nearest and freshest of them. Saves without it load with none.</summary>
    public List<CorpseSave> Corpses { get; init; } = [];

    /// <summary>Gets the wet, snow, blood stains and footprints on the ground.</summary>
    public GroundData Ground { get; init; } = new();

    /// <summary>Gets the bundles lying on the ground. Saves without it load with none.</summary>
    public List<SpillBundle> Spills { get; init; } = [];

    public Dictionary<string, PlayerSave> Players { get; init; } = [];
}

/// <summary>Stored state of one door.</summary>
public sealed record DoorSave
{
    public float Health { get; init; }

    public int Barricade { get; init; }

    public bool Broken { get; init; }

    public bool Open { get; init; }

    public int BraceProp { get; init; } = -1;

    public int BraceSide { get; init; }

    public int WreckedProp { get; init; } = -1;
}
