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

    public int Zone { get; init; } = -1;

    public float X { get; init; }

    public float Y { get; init; }
}
