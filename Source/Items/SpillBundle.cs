namespace Markwardt.ZombieSurvival;

/// <summary>Items lying on the ground in one bundle: what did not fit a bag, or what a player put down. Saved with the game and sent to every machine.</summary>
public sealed record SpillBundle
{
    public int Id { get; init; }

    public int Zone { get; init; }

    public float X { get; init; }

    public float Y { get; init; }

    public List<ItemStack> Items { get; init; } = [];

    /// <summary>Gets where the bundle lies.</summary>
    [JsonIgnore]
    public Vector2 Position => new(X, Y);
}
