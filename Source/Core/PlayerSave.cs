namespace Markwardt.ZombieSurvival;

/// <summary>What is stored for one player between sessions.</summary>
public sealed record PlayerSave
{
    public InventoryData Inventory { get; init; } = new();

    /// <summary>Gets the source the compass pointed at in a save from before locations. It is only read, to migrate it into <see cref="Locations"/>.</summary>
    public string Tracking { get; init; } = string.Empty;

    /// <summary>Gets the locations the player knows, the pity of their searches and the tracked location, or null in a save from before locations had to be found, which then derives them from what the player had.</summary>
    public LocationData? Locations { get; init; }

    /// <summary>Gets the errand request the compass points at, or zero.</summary>
    public int Errand { get; init; }

    public float Health { get; init; } = 100;

    /// <summary>Gets the seconds of water sickness left.</summary>
    public float Sick { get; init; }

    /// <summary>Gets the needs and ailments, or null in a save from before they existed.</summary>
    public SurvivalData? Survival { get; init; }

    /// <summary>Gets the seconds of driving left in the tank of the player's car; none in older saves.</summary>
    public float Fuel { get; init; }

    /// <summary>Gets the experience of each skill by name.</summary>
    public Dictionary<string, int> Skills { get; init; } = [];

    /// <summary>Gets the notes the player has read.</summary>
    public List<NoteRead> Notes { get; init; } = [];

    /// <summary>Gets the rumours the player heard in talks.</summary>
    public List<HeardRumor> Heard { get; init; } = [];

    /// <summary>Gets what the player has found out, or null in a save from before discoveries existed, which then derives it from the state of the game.</summary>
    public DiscoveryData? Discovery { get; init; }

    /// <summary>Gets the building of the safehouse where the player wakes after dying, or minus one for the start or the manor.</summary>
    public int Respawn { get; init; } = -1;

    /// <summary>Gets where the player's rolled out bedroll lies, or null when they have none out.</summary>
    public BedrollSave? Bedroll { get; init; }

    /// <summary>Gets the seconds before resting on the bedroll helps again.</summary>
    public float BedrollWait { get; init; }

    /// <summary>Gets the deals the player made, for the journal, or null in a save from before they were kept.</summary>
    public BarterData? Barter { get; init; }

    public int Zone { get; init; } = -1;

    public float X { get; init; }

    public float Y { get; init; }

    /// <summary>Gets the player's character in this game, in the form <see cref="SurvivorLook.Encode"/> writes, without worn armor; null in a save from before characters belonged to their game.</summary>
    public string? Look { get; init; }

    /// <summary>Returns the profile the host keeps for a client who left: the latest bag it knows (or the one they joined with), their skills, notes, health, spot and respawn, the illness, deals and discoveries their machine last reported, and the tracking they joined with. The tank is what their car's gauge last showed.</summary>
    public static PlayerSave Departed(PlayerSave? before, InventoryData? bag, Dictionary<string, int> skills, List<NoteRead> notes, float health, int zone, Vector2 spot, int respawn, List<HeardRumor>? heard = null, BedrollSave? bedroll = null, LocationData? locations = null, string? look = null, float fuel = 0f, float bedrollWait = 0f)
        => new() { BedrollWait = bedrollWait, Fuel = fuel, Inventory = bag ?? before?.Inventory ?? new InventoryData(), Tracking = before?.Tracking ?? string.Empty, Sick = before?.Sick ?? 0f, Survival = before?.Survival, Skills = skills, Notes = notes, Health = Math.Max(40f, health), Zone = zone, X = spot.X, Y = spot.Y, Respawn = respawn, Heard = heard ?? before?.Heard ?? [], Bedroll = bedroll, Barter = before?.Barter, Discovery = before?.Discovery, Locations = locations ?? before?.Locations, Look = look ?? before?.Look, Errand = before?.Errand ?? 0 };
}
