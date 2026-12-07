namespace Markwardt.ZombieSurvival;

/// <summary>What is stored for one player between sessions.</summary>
public sealed record PlayerSave
{
    public InventoryData Inventory { get; init; } = new();

    public string Tracking { get; init; } = string.Empty;

    public float Health { get; init; } = 100;

    /// <summary>Gets whether the player is infected.</summary>
    public bool Infected { get; init; }

    /// <summary>Gets the seconds of water sickness left.</summary>
    public float Sick { get; init; }

    /// <summary>Gets the experience of each skill by name.</summary>
    public Dictionary<string, int> Skills { get; init; } = [];

    /// <summary>Gets the notes the player has read.</summary>
    public List<NoteRead> Notes { get; init; } = [];

    /// <summary>Gets the building of the safehouse where the player wakes after dying, or minus one for the start or the manor.</summary>
    public int Respawn { get; init; } = -1;

    public int Zone { get; init; } = -1;

    public float X { get; init; }

    public float Y { get; init; }
}
