namespace Markwardt.ZombieSurvival;

/// <summary>The saved and synced form of <see cref="HaulState"/>.</summary>
public sealed record HaulData
{
    /// <summary>Gets whether the carts and piles have been set out; a save from before them has neither.</summary>
    public bool Planned { get; init; }

    public List<CartSave> Carts { get; init; } = [];

    public List<PileSave> Piles { get; init; } = [];
}

/// <summary>The stored form of one handcart.</summary>
public sealed record CartSave
{
    public int Id { get; init; }

    public int Zone { get; init; }

    public float X { get; init; }

    public float Y { get; init; }

    public bool Right { get; init; }

    public List<int> Loads { get; init; } = [];

    public int Pusher { get; init; }
}

/// <summary>The stored form of one pile of salvage.</summary>
public sealed record PileSave
{
    public int Id { get; init; }

    public int Zone { get; init; }

    public float X { get; init; }

    public float Y { get; init; }

    public int Kind { get; init; }

    public double ReturnsAt { get; init; }

    public int Taken { get; init; }
}
