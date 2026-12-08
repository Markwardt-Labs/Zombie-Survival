namespace Markwardt.ZombieSurvival;

public static partial class LootTable
{
    private static readonly (string Id, float Weight)[][] airdrops =
    [
        [("gauze", 3), ("bandage", 3), ("medkit", 1.2f), ("antiseptic", 2), ("painkillers", 2), ("sutures", 0.6f), ("splint", 1.2f), ("vitamins", 1), ("puritabs", 1), ("adrenaline", 0.5f)],
        [("ammo_9mm", 3), ("ammo_shell", 1.5f), ("bolt", 2), ("ammo_rifle", 1), ("gunpowder", 1.5f), ("baton", 0.6f), ("sandbags", 1), ("smokebomb", 1), ("molotov", 0.8f), ("armyhelmet", 0.25f), ("flare", 1), ("pistol", 0.3f)],
        [("beans", 3), ("tuna", 2), ("soup", 2), ("jerky", 2), ("crackers", 2), ("cleanwater", 2), ("coffee", 1), ("fruit", 2), ("bread", 1), ("purified", 1), ("energydrink", 1)],
        [("scrap", 3), ("planks", 3), ("nails", 3), ("tape", 2), ("rope", 1.5f), ("battery", 2), ("fuel", 1), ("wire", 2), ("copper", 1.5f), ("workgloves", 0.5f), ("hardhat", 0.5f), ("flashlight", 0.8f), ("pickaxe", 0.25f)],
    ];

    private static readonly (string Id, float Weight)[] belongings = [("cloth", 3), ("leather", 1.5f), ("beans", 2), ("crackers", 2), ("water", 2), ("bandage", 1.5f), ("vitamins", 0.8f), ("boots", 0.4f), ("poncho", 0.3f), ("canteen", 0.3f), ("coffee", 1), ("battery", 1), ("mapfragment", 0.6f), ("tea", 1)];

    /// <summary>Rolls the contents of an airdrop: a large stack of one kind of supply (0 medicine, 1 arms, 2 food and water, 3 tools and parts), with a little of the district's own items in the later districts.</summary>
    public static List<(string Id, int Count)> Airdrop(SeededRandom random, District district, int variant)
    {
        List<(string Id, float Weight)> pool = [.. airdrops[Math.Clamp(variant, 0, airdrops.Length - 1)]];
        if (district >= District.Downtown)
        {
            float share = pool.Sum(p => p.Weight) * 0.25f;
            IReadOnlyList<(string Id, float Weight)> own = DistrictPool(district);
            float total = own.Sum(p => p.Weight);
            pool.AddRange(own.Select(p => (p.Id, p.Weight / total * share)));
        }

        return RollPool(random, pool, random.Int(6, 9));
    }

    /// <summary>Rolls what refugees dropped in a bag: a few everyday things, nothing rich.</summary>
    public static List<(string Id, int Count)> Belongings(SeededRandom random, District district)
        => RollPool(random, [.. belongings], random.Int(3, 5));

    private static List<(string Id, int Count)> RollPool(SeededRandom random, List<(string Id, float Weight)> pool, int rolls)
    {
        List<(string Id, int Count)> found = [];
        List<float> weights = pool.Select(p => p.Weight).ToList();
        for (int i = 0; i < rolls; i++)
        {
            string id = pool[random.Weighted(weights)].Id;
            ItemDef def = ItemCatalog.Get(id);
            int count = def.MaxStack > 1 ? random.Int(Math.Min(2, def.MaxStack), Math.Min(def.MaxStack, 5) + 1) : 1;
            Merge(found, [(id, count)]);
        }

        return found;
    }
}
