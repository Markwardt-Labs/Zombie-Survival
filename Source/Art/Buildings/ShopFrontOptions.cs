namespace Markwardt.ZombieSurvival;

/// <summary>Options for a ground floor storefront.</summary>
internal sealed class ShopFrontOptions
{
    public ShopDisplay Display { get; init; }

    public string? Decal { get; init; }

    public required Ramp Frame { get; init; }

    public required Ramp DoorRamp { get; init; }

    public (Color A, Color B)? Awning { get; init; }

    public ShopSign Sign { get; init; } = ShopSign.Board;

    public Ramp SignRamp { get; init; }

    public Color SignText { get; init; }

    public DoorStyle Door { get; init; } = DoorStyle.Glass;

    public int Layout { get; init; }

    public int DoorWidth { get; init; } = 28;

    public int Dividers { get; init; }

    public WallMaterial Bulkhead { get; init; } = WallMaterial.Tile;

    public Ramp BulkheadRamp { get; init; }

    public bool Striped { get; init; } = true;
}
