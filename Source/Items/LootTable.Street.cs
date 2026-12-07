namespace Markwardt.ZombieSurvival;

public static partial class LootTable
{
    /// <summary>Returns whether a kind of container is one of the searchable things on a street or in a tunnel, which hold less than the furniture of a building.</summary>
    public static bool IsStreetKind(ContainerKind kind)
        => kind >= ContainerKind.Vehicle;

    /// <summary>Rolls the contents of a hidden stash behind a secret room, two to three times as much as a normal container, with the district's own items on top in the later districts and sometimes one unique item.</summary>
    public static List<(string Id, int Count)> Stash(SeededRandom random, District district, ContainerKind kind)
    {
        List<(string Id, int Count)> found = [];
        int rolls = random.Int(2, 4);
        for (int i = 0; i < rolls; i++)
        {
            Merge(found, Roll(random, kind, BuildingType.Manor, district));
        }

        int extra = district is District.Suburbs or District.Midtown ? 0 : district >= District.Industrial ? 2 : 1;
        if (extra > 0)
        {
            Merge(found, Event(random, district, extra));
        }

        if (random.Chance(StashUniqueChance(district)))
        {
            IReadOnlyList<(string Id, float Weight)> pool = StashUniques(district);
            found.Add((pool[random.Weighted(pool.Select(p => p.Weight).ToList())].Id, 1));
        }

        return found;
    }

    /// <summary>Returns the chance that a stash holds a unique item: a key, a map fragment or a weapon of its district.</summary>
    public static float StashUniqueChance(District district)
        => district is District.Suburbs or District.Midtown ? 0.3f : 0.45f;

    /// <summary>Returns the unique items a stash of a district can hold with their weights.</summary>
    public static IReadOnlyList<(string Id, float Weight)> StashUniques(District district)
        => district switch
        {
            District.Downtown => [("key_a", 1), ("key_b", 1), ("mapfragment", 1.5f), ("fieldradio", 0.6f)],
            District.Medical => [("scalpel", 1), ("bonesaw", 0.6f), ("key_b", 1), ("mapfragment", 1)],
            District.Military => [("halligan", 1), ("combatknife", 1), ("flakvest", 0.8f), ("key_a", 1)],
            District.Industrial => [("impacthammer", 1), ("weldingtorch", 1), ("key_b", 1), ("mapfragment", 1)],
            District.Waterfront => [("harpoon", 1), ("boathook", 1), ("key_a", 1), ("mapfragment", 1)],
            District.OldTown => [("sabre", 1), ("ornatedagger", 1), ("oldkey", 1.5f), ("parchmentmap", 1.5f)],
            _ => [("key_a", 1), ("key_b", 1), ("mapfragment", 2), ("lockpick", 1)],
        };

    private static float DoubleRollChance(ContainerKind kind)
        => kind == ContainerKind.Reliquary ? 0.3f : IsStreetKind(kind) ? 0.2f : 0.45f;

    private static bool StreetFavours(District district, ContainerKind kind)
        => district switch
        {
            District.Downtown => kind is ContainerKind.Kiosk or ContainerKind.Luggage,
            District.Medical => kind is ContainerKind.CrashCart,
            District.Military => kind is ContainerKind.MilitaryCrate or ContainerKind.Vehicle,
            District.Industrial => kind is ContainerKind.Cargo or ContainerKind.Maintenance,
            District.Waterfront => kind is ContainerKind.Cargo or ContainerKind.Maintenance,
            District.OldTown => kind is ContainerKind.Reliquary,
            _ => false,
        };

    private static (string Id, float Weight)[] StreetTable(ContainerKind kind)
        => kind switch
        {
            ContainerKind.Vehicle => [("battery", 1.2f), ("flashlight", 0.3f), ("scrap", 2), ("crowbar", 0.6f), ("tireiron", 1), ("wrench", 0.6f), ("fuel", 1), ("bandage", 0.8f), ("water", 1), ("flare", 0.7f), ("rope", 0.5f), ("jerky", 0.6f), ("tape", 0.8f), ("bottle", 0.5f), ("cloth", 1), ("screwdriver", 0.4f), ("mapfragment", 0.3f)],
            ContainerKind.Mailbox => [("mapfragment", 0.6f), ("tape", 0.5f), ("bar", 1), ("battery", 0.6f), ("bandage", 0.4f), ("firecracker", 0.3f), ("whistle", 0.2f), ("scrap", 0.5f), ("soda", 0.8f), ("cloth", 0.6f)],
            ContainerKind.Dumpster => [("scrap", 3.5f), ("cloth", 3), ("bottle", 2), ("nails", 1), ("bar", 0.7f), ("beans", 0.8f), ("tape", 1), ("wire", 1), ("planks", 1.5f), ("glue", 0.4f), ("battery", 0.4f), ("alcohol", 0.2f)],
            ContainerKind.Vending => [("soda", 4), ("bar", 4), ("energydrink", 2), ("water", 2), ("jerky", 1), ("battery", 0.3f), ("tea", 0.4f)],
            ContainerKind.Cargo => [("planks", 2), ("nails", 2), ("scrap", 2), ("rope", 1.5f), ("sheet", 2), ("bricks", 1), ("sandbags", 0.8f), ("fittings", 1), ("fuel", 0.6f), ("tape", 1), ("crowbar", 0.3f), ("wire", 1), ("cloth", 0.8f)],
            ContainerKind.Luggage => [("cloth", 4), ("bar", 1), ("water", 1), ("bandage", 1), ("painkillers", 1), ("jerky", 0.6f), ("tea", 0.5f), ("battery", 0.5f), ("flashlight", 0.2f), ("mapfragment", 0.4f)],
            ContainerKind.Kiosk => [("battery", 1), ("electronics", 1), ("wire", 1), ("scrap", 1), ("mapfragment", 1), ("bar", 1), ("soda", 1), ("radiopart", 0.4f), ("whistle", 0.2f), ("lockpick", 0.15f)],
            ContainerKind.StreetLocker => [("bat", 0.5f), ("hockey", 0.5f), ("pipe", 0.4f), ("flashlight", 0.5f), ("battery", 1), ("water", 1), ("bar", 1), ("bandage", 0.8f), ("whistle", 0.5f), ("rope", 0.5f), ("cloth", 1), ("golfclub", 0.3f), ("flare", 0.3f), ("energydrink", 0.5f)],
            ContainerKind.MilitaryCrate => [("sandbags", 2), ("scrap", 1.5f), ("flare", 1.2f), ("bandage", 1.2f), ("battery", 1), ("ammo_9mm", 0.6f), ("ammo_rifle", 0.3f), ("tape", 0.8f), ("rope", 0.6f), ("flashlight", 0.5f), ("water", 1), ("bar", 1), ("rationpack", 1)],
            ContainerKind.CrashCart => [("bandage", 4), ("painkillers", 2), ("medkit", 0.8f), ("antiseptic", 2), ("splint", 1), ("adrenaline", 0.6f), ("purified", 0.4f), ("tape", 0.3f)],
            ContainerKind.Maintenance => [("scrap", 3), ("nails", 2), ("wire", 2), ("tape", 1.5f), ("fittings", 2), ("gears", 1.5f), ("springs", 1), ("battery", 1.2f), ("flashlight", 0.5f), ("wrench", 1), ("screwdriver", 1), ("hammer", 0.5f), ("fuel", 0.5f), ("pipe", 0.5f), ("electronics", 0.6f), ("radiopart", 0.2f)],
            ContainerKind.Reliquary => [("relic", 1), ("oillantern", 0.6f), ("oldkey", 0.4f), ("parchmentmap", 0.4f), ("mapfragment", 0.5f), ("cloth", 1), ("tea", 0.6f), ("alcohol", 0.4f), ("bandage", 0.5f), ("ornatedagger", 0.1f)],
            _ => [("cloth", 1)],
        };

    private static void Merge(List<(string Id, int Count)> into, IEnumerable<(string Id, int Count)> more)
    {
        foreach ((string id, int count) in more)
        {
            int at = into.FindIndex(i => i.Id == id);
            int max = ItemCatalog.Exists(id) ? ItemCatalog.Get(id).MaxStack : 1;
            if (at >= 0 && max > 1)
            {
                into[at] = (id, Math.Min(max, into[at].Count + count));
            }
            else
            {
                into.Add((id, count));
            }
        }
    }
}
