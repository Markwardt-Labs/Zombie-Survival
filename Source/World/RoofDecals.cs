namespace Markwardt.ZombieSurvival;

/// <summary>
/// Plans what lies flat on the surface of a roof: tar patches and new felt, drains and standing water, conduit runs, moss, droppings, litter, hatches, a cardboard bed, gravel drifts, an old fire and now and then a plea painted for whoever flies over.
/// None of it blocks or is searched. It is planned from the seed of the zone alone, so every peer sees the same roof.
/// </summary>
public static class RoofDecals
{
    /// <summary>The chance that a roof carries a painted message.</summary>
    public static readonly float MessageChance = 0.22f;

    /// <summary>The number of looks of every kind of decal.</summary>
    public static readonly int Variants = 4;

    private static readonly (string Id, int Width, int Height, float Weight)[] kinds =
    [
        ("decal_tar", 58, 24, 2.4f), ("decal_felt", 104, 16, 1.6f), ("decal_drain", 34, 20, 1.2f), ("decal_puddle", 56, 18, 1.1f),
        ("decal_conduit", 116, 12, 1.5f), ("decal_moss", 44, 22, 1f), ("decal_droppings", 32, 16, 0.8f), ("decal_litter", 40, 20, 1.2f),
        ("decal_hatch", 34, 24, 0.7f), ("decal_cardboard", 46, 22, 0.6f), ("decal_gravel", 56, 18, 1.2f), ("decal_scorch", 38, 20, 0.6f),
        ("decal_arrow", 66, 22, 0.2f), ("decal_message", 92, 26, 0f),
    ];

    /// <summary>Gets the ids of every kind of decal.</summary>
    public static IReadOnlyList<string> Ids { get; } = [.. kinds.Select(k => k.Id)];

    /// <summary>Returns the size in pixels of a kind of decal.</summary>
    public static Vector2I SizeOf(string id)
    {
        foreach ((string kind, int width, int height, _) in kinds)
        {
            if (kind == id)
            {
                return new Vector2I(width, height);
            }
        }

        throw new ArgumentException($"No roof decal {id}", nameof(id));
    }

    /// <summary>Returns the decals of a roof, one to a cell so none lies over another; empty for any other zone.</summary>
    public static List<RoofDecal> Plan(ZoneInfo roof)
    {
        List<RoofDecal> decals = [];
        if (!roof.IsRoof)
        {
            return decals;
        }

        SeededRandom random = SeededRandom.From(roof.Seed, 9810);
        Rect2 floor = roof.Floor;
        int columns = Math.Max(1, (int)(floor.Size.X / 124f));
        int rows = Math.Max(1, (int)(floor.Size.Y / 56f));
        Vector2 cell = new(floor.Size.X / columns, floor.Size.Y / rows);
        List<float> weights = [.. kinds.Select(k => k.Weight)];
        int message = random.Chance(MessageChance) ? random.Int(0, (columns * rows) - 1) : -1;
        string last = string.Empty;
        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                bool painted = (row * columns) + column == message;
                if (!painted && !random.Chance(0.66f))
                {
                    continue;
                }

                string id = painted ? "decal_message" : kinds[random.Weighted(weights)].Id;
                if (id == last)
                {
                    id = kinds[random.Weighted(weights)].Id;
                }

                last = id;
                Vector2I size = SizeOf(id);
                float x = floor.Position.X + (column * cell.X) + (size.X / 2f) + random.Range(0f, Math.Max(0f, cell.X - size.X));
                float y = floor.Position.Y + (row * cell.Y) + (size.Y / 2f) + random.Range(0f, Math.Max(0f, cell.Y - size.Y));
                int seed = random.Int(1, 1000000);
                RoofDecal decal = new(id, new Vector2(MathF.Round(x), MathF.Round(y)), seed);
                if (floor.Encloses(decal.Rect) && !roof.Gates.Any(g => g.IsStairs && decal.Rect.Intersects(new Rect2(g.Position - 56f, floor.Position.Y, 112f, 40f))))
                {
                    decals.Add(decal);
                }
            }
        }

        return decals;
    }
}
