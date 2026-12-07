namespace Markwardt.ZombieSurvival;

/// <summary>What is stored for one player between sessions.</summary>
public sealed record PlayerSave
{
    public InventoryData Inventory { get; init; } = new();

    public string Tracking { get; init; } = string.Empty;

    public float Health { get; init; } = 100;

    public int Zone { get; init; } = -1;

    public float X { get; init; }

    public float Y { get; init; }
}
