namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of the safehouses: how common they are, how the safe bed and the supply cache work.</summary>
public static class SafehouseRules
{
    /// <summary>The seconds from the moment a supply cache is emptied to its refill.</summary>
    public static readonly float CacheRefillSeconds = 1200f;

    /// <summary>The id of the bed prop.</summary>
    public static readonly string BedProp = "safe_bed";

    /// <summary>The id of the cache prop.</summary>
    public static readonly string CacheProp = "supply_cache";

    /// <summary>How near in x and y a player must stand to use the bed.</summary>
    public static readonly Vector2 BedReach = new(40f, 20f);

    /// <summary>Returns how many buildings of a district make one safehouse: one in twelve in the suburbs and midtown, one in eight later.</summary>
    public static int OneIn(District district)
        => district <= District.Midtown ? 12 : 8;

    /// <summary>Returns how many safehouses a district with some buildings has.</summary>
    public static int CountFor(District district, int buildings)
        => (int)MathF.Round(buildings / (float)OneIn(district));

    /// <summary>Returns whether a player at a place can use a bed.</summary>
    public static bool NearBed(Vector2 player, Vector2 bed)
        => Math.Abs(player.X - bed.X) <= BedReach.X && Math.Abs(player.Y - bed.Y) <= BedReach.Y;

    /// <summary>Returns the key of a supply cache in the set of searched containers, as <c>GameWorld</c> writes it.</summary>
    public static string CacheKey(int zone, int container)
        => $"{zone}:{container}";

    /// <summary>Returns what a supply cache holds each time it fills: bandages, a bite to eat and often a little more.</summary>
    public static List<(string Id, int Count)> CacheLoot(SeededRandom random)
    {
        List<(string Id, int Count)> loot = [("bandage", random.Int(1, 3))];
        loot.Add((random.Pick(["beans", "water", "bar", "soup", "jerky", "fruit"]), random.Int(1, 3)));
        if (random.Chance(0.55f))
        {
            loot.Add((random.Pick(["planks", "cloth", "tape", "nails", "scrap"]), random.Int(1, 4)));
        }

        if (random.Chance(0.25f))
        {
            loot.Add((random.Pick(["painkillers", "antiseptic", "battery"]), 1));
        }

        return loot;
    }
}
