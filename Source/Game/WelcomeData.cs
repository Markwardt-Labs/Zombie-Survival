namespace Markwardt.ZombieSurvival;

/// <summary>Everything the host tells a joining client once, in the welcome message: the seed and all host owned state the client cannot work out by itself. Searched keys also carry the opened locks, the found hidden stashes and the emptied safehouse caches.</summary>
public sealed class WelcomeData
{
    public int Seed { get; init; }

    /// <summary>Gets the name the joiner plays under, which differs from the one they asked for when someone playing has that one.</summary>
    public string Name { get; init; } = string.Empty;

    public string Manor { get; init; } = string.Empty;

    public List<string> Searched { get; init; } = [];

    /// <summary>Gets the drinks drawn from each water source.</summary>
    public Dictionary<string, int> WaterDrawn { get; init; } = [];

    /// <summary>Gets the trash cans tipped out.</summary>
    public List<string> TippedCans { get; init; } = [];

    public Dictionary<int, DoorSave> Doors { get; init; } = [];

    public List<string[]> Roster { get; init; } = [];

    public PlayerSave? Player { get; init; }

    public int Phase { get; init; }

    public float Hour { get; init; }

    /// <summary>Gets whether a horde has been warned of and is not over yet, so a joining player gets its note too.</summary>
    public bool HordeComing { get; init; }

    public List<int> Cleared { get; init; } = [];

    public List<int> ClearedRubble { get; init; } = [];

    public CampaignData Campaign { get; init; } = new();

    public SurvivorData Survivors { get; init; } = new();

    public HostileData Hostiles { get; init; } = new();

    public EliteData Elites { get; init; } = new();

    public WorldEventData Events { get; init; } = new();

    /// <summary>Gets the sites the world events left in the streets, with how old they are.</summary>
    public List<EventSiteSync> Sites { get; init; } = [];

    /// <summary>Gets the prop reactions still running in the streets, with how old they are.</summary>
    public List<SceneSync> Scenes { get; init; } = [];

    public RequestData Requests { get; init; } = new();

    public ContractData Contracts { get; init; } = new();

    public DialogueData Dialogue { get; init; } = new();

    public int Difficulty { get; init; } = 1;

    public ProgressSync? Progress { get; init; }

    /// <summary>Gets the gathered looks of the base.</summary>
    public DressingData Dressing { get; init; } = new();

    /// <summary>Gets the wet, snow, blood stains and footprints the host sees on the ground. The bodies come with the zombie snapshots.</summary>
    public GroundData Ground { get; init; } = new();

    /// <summary>Writes the welcome as the JSON text sent over the network.</summary>
    public string ToJson()
        => JsonSerializer.Serialize(this);

    /// <summary>Reads a welcome written by <see cref="ToJson"/>, or null when the text is not one.</summary>
    public static WelcomeData? FromJson(string json)
        => JsonSerializer.Deserialize<WelcomeData>(json);
}

/// <summary>The progress statistics and achievements a joining client receives.</summary>
public sealed class ProgressSync
{
    public ProgressData Stats { get; init; } = new();

    public List<string> Achievements { get; init; } = [];
}

/// <summary>One world event site as a joining client receives it and as the save keeps it (<see cref="LyingData.Sites"/>).</summary>
public sealed class EventSiteSync
{
    public int Id { get; init; }

    public int Kind { get; init; }

    public int Zone { get; init; }

    public float X { get; init; }

    public float Y { get; init; }

    public string Prop { get; init; } = string.Empty;

    public int Seed { get; init; }

    public float Age { get; init; }

    public bool Opened { get; init; }
}

/// <summary>One prop reaction of a street as a joining client receives it.</summary>
public sealed class SceneSync
{
    public int Zone { get; init; }

    public int Kind { get; init; }

    public float X { get; init; }

    public float Y { get; init; }

    public float TargetX { get; init; }

    public float TargetY { get; init; }

    public float Age { get; init; }
}
