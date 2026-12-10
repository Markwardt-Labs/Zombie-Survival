namespace Markwardt.ZombieSurvival;

/// <summary>What a dead hostile survivor was carrying: food, medicine, materials and now and then a weapon.</summary>
public static class HostileDrops
{
    private static readonly (string Id, float Weight)[] common =
    [
        ("beans", 3), ("bar", 3), ("water", 2), ("jerky", 1.5f), ("bandage", 2.5f), ("painkillers", 1.2f), ("nails", 3), ("scrap", 3), ("cloth", 2.5f), ("planks", 2), ("wire", 1.5f), ("tape", 1.2f), ("battery", 1),
    ];

    private static readonly (string Id, float Weight)[] rich =
    [
        ("medkit", 2), ("antiseptic", 2), ("splint", 1.2f), ("adrenaline", 1), ("meal", 1.2f), ("cleanwater", 1.5f), ("fittings", 1.5f), ("gears", 1.2f), ("electronics", 1), ("rope", 1.5f), ("flare", 0.8f), ("katana", 0.4f), ("spikedbat", 0.5f),
    ];

    /// <summary>Rolls the drop of a hostile deterministically for a random source: one or two stacks for a scout or raider, more for a leader, who also carries better things. The carried weapon is dropped a quarter of the time, and a gang member has the thing of the gang half the time.</summary>
    public static List<(string Id, int Count)> Roll(SeededRandom random, HostileKind kind, string weapon, HostileGang gang = HostileGang.None)
    {
        List<(string Id, int Count)> found = [];
        int rolls = kind == HostileKind.Leader ? 3 : random.Chance(0.4f) ? 2 : 1;
        for (int i = 0; i < rolls; i++)
        {
            bool better = kind == HostileKind.Leader && i > 0;
            (string Id, float Weight)[] table = better ? rich : common;
            string id = table[random.Weighted(table.Select(t => t.Weight).ToList())].Id;
            ItemDef def = ItemCatalog.Get(id);
            int count = def.MaxStack > 1 ? random.Int(1, Math.Min(def.MaxStack, id == "nails" ? 6 : 3) + 1) : 1;
            Add(found, id, count);
        }

        if (random.Chance(kind == HostileKind.Leader ? 0.6f : 0.25f) && weapon.Length > 0 && ItemCatalog.Exists(weapon))
        {
            Add(found, weapon, 1);
        }

        // Rolled last, so the drop of an ordinary raider is what it was.
        if (HostileGangs.Keepsake(gang) is { } own && random.Chance(0.5f))
        {
            Add(found, own.Id, own.Count);
        }

        return found;
    }

    /// <summary>Lists every item a drop can contain.</summary>
    public static IEnumerable<string> Items()
        => common.Concat(rich).Select(t => t.Id).Concat(Enum.GetValues<HostileGang>().Select(HostileGangs.Keepsake).Where(k => k != null).Select(k => k!.Value.Id));

    private static void Add(List<(string Id, int Count)> found, string id, int count)
    {
        int index = found.FindIndex(f => f.Id == id);
        if (index >= 0)
        {
            found[index] = (id, found[index].Count + count);
        }
        else
        {
            found.Add((id, count));
        }
    }
}
