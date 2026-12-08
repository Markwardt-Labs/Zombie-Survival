namespace Markwardt.ZombieSurvival;

/// <summary>The jobs of the non fighting characters that have outfits of their own.</summary>
public enum NpcRole
{
    /// <summary>A travelling trader.</summary>
    Trader,

    /// <summary>A doctor, nurse or scientist.</summary>
    Medic,

    /// <summary>A mechanic or engineer.</summary>
    Mechanic,

    /// <summary>A cook or baker.</summary>
    Cook,

    /// <summary>A guard or soldier.</summary>
    Guard,

    /// <summary>A scavenger or scout.</summary>
    Scavenger,

    /// <summary>A farmer or fisher.</summary>
    Farmer,

    /// <summary>A street musician.</summary>
    Musician,
}

/// <summary>Gives each <see cref="NpcRole"/> thirty outfits of its own: a vest or coat, a hat or extra, a pack and the colors of a shirt and trousers, all picked from pools that fit the job. The vest pool has six entries and the shirt pool five, so the thirty outfits of a role are all different (Chinese remainder). Pure and deterministic, so every peer dresses a character alike; faces, hair and beards stay with the look.</summary>
public static class NpcOutfits
{
    /// <summary>The number of outfits of every role.</summary>
    public static readonly int Count = 30;

    private sealed record Pools(int[] Vests, int[] Accessories, int[] Packs, int[] Shirts, int[] Pants);

    private static readonly Dictionary<NpcRole, Pools> pools = new()
    {
        [NpcRole.Trader] = new([37, 35, 38, 21, 10, 36], [5, 7, 16, 17, 8], [3, 4, 5, 1, 3], [10, 3, 7, 11, 2], [1, 4, 2, 5]),
        [NpcRole.Medic] = new([12, 15, 9, 36, 13, 26], [0, 6, 10, 0, 1], [1, 0, 5], [1, 0, 5, 2, 6], [0, 3, 4]),
        [NpcRole.Mechanic] = new([8, 1, 10, 13, 14, 2], [2, 1, 4, 0, 8], [0, 1, 5], [4, 8, 6, 3, 9], [2, 5, 1, 4]),
        [NpcRole.Cook] = new([13, 14, 15, 16, 17, 35], [0, 8, 18, 4, 19], [0, 1], [0, 1, 7, 2, 5], [0, 3, 2]),
        [NpcRole.Guard] = new([2, 4, 5, 6, 11, 8], [3, 8, 10, 1, 0], [0, 1, 2], [8, 4, 9, 5, 6], [5, 2, 4, 1]),
        [NpcRole.Scavenger] = new([1, 10, 2, 21, 37, 38], [9, 4, 1, 7, 16], [1, 2, 5, 3, 4], [3, 10, 4, 11, 8], [1, 4, 2, 5]),
        [NpcRole.Farmer] = new([10, 1, 35, 36, 37, 21], [7, 16, 17, 0, 18], [0, 5, 3], [2, 3, 7, 10, 1], [1, 4, 0]),
        [NpcRole.Musician] = new([11, 1, 9, 38, 21, 20], [8, 4, 0, 18, 20], [4, 0, 2], [5, 6, 9, 11, 0], [2, 0, 3, 5]),
    };

    /// <summary>Returns a look wearing one of the thirty outfits of a role; with colors kept, the shirt and trousers stay as they were (for characters known by their colors).</summary>
    public static SurvivorLook Dress(SurvivorLook look, NpcRole role, int outfit, bool keepColors = false)
    {
        Pools p = pools[role];
        int n = ((outfit % Count) + Count) % Count;
        int accessory = Math.Min(p.Accessories[(n / p.Vests.Length + n) % p.Accessories.Length], SurvivorLook.MaxAccessory);
        return look with
        {
            Vest = Math.Min(p.Vests[n % p.Vests.Length], SurvivorLook.MaxVest),
            Accessory = accessory,
            Pack = Math.Min(p.Packs[(n * 7 / 3) % p.Packs.Length], SurvivorLook.MaxPack),
            Shirt = keepColors ? look.Shirt : p.Shirts[n % p.Shirts.Length],
            Pant = keepColors ? look.Pant : p.Pants[(n / 2 + (n / p.Vests.Length)) % p.Pants.Length],
            Headwear = 0,
        };
    }

    /// <summary>Returns the number of different looks the thirty outfits of a role make once dressed on one face, which tests check is thirty (colors free) or at least the vest and pack combinations (colors kept).</summary>
    public static int Distinct(NpcRole role, bool keepColors)
        => Enumerable.Range(0, Count).Select(i => Dress(new SurvivorLook(), role, i, keepColors)).Select(l => l.Encode()).Distinct().Count();
}
