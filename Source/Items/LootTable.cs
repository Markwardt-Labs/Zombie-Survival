namespace Markwardt.ZombieSurvival;

/// <summary>Decides what is found when a container is searched.</summary>
public static partial class LootTable
{
    /// <summary>Rolls the contents of a container, deterministically for a random source. A searched container always gives at least one item; a container in a planned district also gives that district's own items.</summary>
    public static List<(string Id, int Count)> Roll(SeededRandom random, ContainerKind kind, BuildingType building, District district = District.Suburbs)
    {
        List<(string Id, int Count)> found = [];
        (string Id, float Weight)[] table = Table(kind);
        (string Id, float Weight)[] extras = DistrictExtras(district, kind, table);
        int rolls = random.Chance(DoubleRollChance(kind)) ? 2 : 1;
        if (kind is ContainerKind.Safe or ContainerKind.Trunk && random.Chance(0.5f))
        {
            rolls++;
        }

        List<(string Id, float Weight)> weighted = Weighted(table, extras, building);
        for (int i = 0; i < rolls; i++)
        {
            string id = weighted[random.Weighted(weighted.Select(w => w.Weight).ToList())].Id;
            ItemDef def = ItemCatalog.Get(id);
            int count = def.MaxStack > 1 ? random.Int(1, StackCap(def) + 1) : 1;
            if (def.Kind == ItemKind.Material && kind != ContainerKind.Crate)
            {
                count = Math.Max(1, count / 2);
            }

            found.Add((id, count));
        }

        if (random.Chance(NoteCatalog.Chance(kind, building)))
        {
            found.Add((NoteCatalog.IdOf(random.Int(0, NoteCatalog.Count)), 1));
        }

        return found;
    }

    private static List<(string Id, float Weight)> Weighted((string Id, float Weight)[] table, (string Id, float Weight)[] extras, BuildingType building)
        => table.Select(entry => (entry.Id, entry.Weight * BuildingBoost(building, entry.Id))).Concat(extras).ToList();

    private static int StackCap(ItemDef def)
        => Math.Min(def.MaxStack, def.Id is "nails" ? 9 : def.Id is "battery" ? 2 : 4);

    /// <summary>Lists the items a container kind can hold with their relative weights, before building boosts, including the items of the districts that favour the kind.</summary>
    public static IReadOnlyList<(string Id, float Weight)> Entries(ContainerKind kind)
    {
        (string Id, float Weight)[] table = Table(kind);
        IEnumerable<(string Id, float Weight)> districts = Enum.GetValues<District>().Where(d => Favours(d, kind)).SelectMany(DistrictPool).Where(p => table.All(t => t.Id != p.Id)).GroupBy(p => p.Id).Select(g => (g.Key, g.Max(p => p.Weight)));
        return [.. table, .. districts];
    }

    private static float BuildingBoost(BuildingType building, string item)
    {
        bool medicine = item is "bandage" or "medkit" or "painkillers" or "antiseptic" or "splint" or "adrenaline" or "gauze" or "herbalsalve" or "sutures" or "vitamins" or "puritabs";
        bool food = item is "beans" or "water" or "bar" or "soda" or "energydrink" or "soup" or "jerky" or "fruit" or "meal" or "cleanwater" or "purified" or "tea" or "coffee" or "tuna" or "crackers" or "bread";
        bool material = item is "planks" or "scrap" or "nails" or "cloth" or "wire" or "tape" or "rope" or "glue" or "gears" or "springs" or "fittings" or "electronics" or "sheet" or "bricks" or "sandbags" or "copper" or "glass";
        bool weapon = ItemCatalog.Get(item).IsWeapon;
        bool power = item is "battery" or "flashlight";
        bool signal = item is "whistle" or "flare" or "firecracker";
        bool paper = item is "mapfragment";
        return BuildingTypes.InteriorOf(building) switch
        {
            BuildingType.Clinic or BuildingType.Pharmacy => medicine ? 4f : item is "tape" or "purified" ? 2f : 1f,
            BuildingType.Supermarket or BuildingType.CornerShop or BuildingType.Diner or BuildingType.Bakery => food ? 3f : 1f,
            BuildingType.Bar => food ? 3f : item is "alcohol" ? 5f : item is "bottle" ? 3f : 1f,
            BuildingType.Warehouse or BuildingType.Hardware => material ? 3f : weapon ? 1.6f : power ? 2.5f : item is "fuel" or "chemicals" ? 2.5f : 1f,
            BuildingType.Garage => material ? 3f : weapon ? 1.6f : power ? 2.5f : item is "fuel" ? 5f : item is "chemicals" ? 2f : 1f,
            BuildingType.PoliceStation => weapon ? 3.5f : medicine ? 1.5f : power ? 3f : signal ? 2.5f : item is "lockpick" ? 3f : 1f,
            BuildingType.Hotel or BuildingType.House or BuildingType.Cottage or BuildingType.Apartments or BuildingType.Tenement or BuildingType.Brownstone => item == "cloth" ? 2.5f : item is "tea" or "soup" ? 1.5f : 1f,
            BuildingType.School => item is "whistle" or "golfclub" ? 4f : paper ? 1.5f : 1f,
            BuildingType.Library or BuildingType.Office or BuildingType.Church => paper ? 3f : item == "tea" ? 2f : 1f,
            BuildingType.Laundromat => item is "cloth" or "chemicals" ? 3f : 1f,
            BuildingType.Theater => item is "firecracker" or "flare" ? 2.5f : 1f,
            BuildingType.Bank => item is "lockpick" or "adrenaline" ? 2f : 1f,
            _ => 1f,
        };
    }

    private static (string Id, float Weight)[] Table(ContainerKind kind)
        => Shifted(Shifted(InPlace(InPlace(InPlace(InPlace(InPlace(InPlace(InPlace(InPlace(InPlace(Swapped(Swapped([.. BaseTable(kind), .. ItemCatalogCombat.Loot(kind), .. ItemCatalogForage.Loot(kind), .. ItemCatalogGarden.Loot(kind), .. ItemCatalogSignal.Loot(kind)], ItemCatalogExpanded.Swaps(kind)), ItemCatalogField.Swaps(kind)), ItemCatalogFourth.Swaps(kind)), ItemCatalogFifth.Swaps(kind)), ItemCatalogSixth.Swaps(kind)), ItemCatalogSeventh.Swaps(kind)), ItemCatalogNinth.Swaps(kind)), ItemCatalogTenth.Swaps(kind)), ItemCatalogEleventh.Swaps(kind)), ItemCatalogTwelfth.Swaps(kind)), ItemCatalogThirteenth.Swaps(kind)), ItemCatalogSixth.Shifts(kind)), ItemCatalogSeventh.Shifts(kind));

    /// <summary>Adds the new items of a table, each taking its weight from an older entry, so the total weight does not change.</summary>
    private static (string Id, float Weight)[] Swapped((string Id, float Weight)[] table, IReadOnlyList<(string Id, float Weight, string Takes)> swaps)
    {
        if (swaps.Count == 0)
        {
            return table;
        }

        List<(string Id, float Weight)> list = [.. table];
        foreach ((string id, float weight, string takes) in swaps)
        {
            int at = list.FindIndex(e => e.Id == takes);
            if (at >= 0 && list[at].Weight >= weight)
            {
                list[at] = (takes, list[at].Weight - weight);
                list.Add((id, weight));
            }
        }

        return list.Where(e => e.Weight > 0.0001f).ToArray();
    }

    /// <summary>Moves weight to new items like <see cref="Swapped"/>, but sets each new item right after the entry it takes from, so every other entry keeps exactly the place it had on the roll line and the loot of the rest of the game does not shift.</summary>
    private static (string Id, float Weight)[] InPlace((string Id, float Weight)[] table, IReadOnlyList<(string Id, float Weight, string Takes)> swaps)
    {
        if (swaps.Count == 0)
        {
            return table;
        }

        List<(string Id, float Weight)> list = [.. table];
        foreach ((string id, float weight, string takes) in swaps)
        {
            int at = list.FindIndex(e => e.Id == takes);
            if (at >= 0 && list[at].Weight >= weight && list.All(e => e.Id != id))
            {
                list[at] = (takes, list[at].Weight - weight);
                list.Insert(at + 1, (id, weight));
            }
        }

        return list.Where(e => e.Weight > 0.0001f).ToArray();
    }

    /// <summary>Moves weight between entries that already exist in a table, in place, so each keeps its position on the roll line and the total does not change. An entry that is missing or too light is skipped.</summary>
    private static (string Id, float Weight)[] Shifted((string Id, float Weight)[] table, IReadOnlyList<(string Id, float Weight, string Takes)> shifts)
    {
        if (shifts.Count == 0)
        {
            return table;
        }

        List<(string Id, float Weight)> list = [.. table];
        foreach ((string id, float weight, string takes) in shifts)
        {
            int to = list.FindIndex(e => e.Id == id);
            int from = list.FindIndex(e => e.Id == takes);
            if (to >= 0 && from >= 0 && list[from].Weight >= weight)
            {
                list[from] = (takes, list[from].Weight - weight);
                list[to] = (id, list[to].Weight + weight);
            }
        }

        return list.Where(e => e.Weight > 0.0001f).ToArray();
    }

    private static (string Id, float Weight)[] BaseTable(ContainerKind kind)
        => kind switch
        {
            ContainerKind.Fridge => [("beans", 3), ("water", 4), ("soda", 3), ("bar", 2), ("jerky", 1.5f), ("fruit", 1), ("cleanwater", 1.5f), ("energydrink", 1), ("meal", 0.8f), ("purified", 0.4f)],
            ContainerKind.Cabinet => [("battery", 0.5f), ("flashlight", 0.2f), ("beans", 3), ("bandage", 2), ("water", 1), ("pan", 1), ("knife", 1), ("cloth", 1), ("antiseptic", 0.8f), ("soup", 1), ("tape", 0.6f), ("glue", 0.5f), ("bottle", 0.5f), ("alcohol", 0.4f), ("tea", 0.6f), ("screwdriver", 0.4f), ("whistle", 0.2f)],
            ContainerKind.Drawers => [("battery", 1.2f), ("flashlight", 0.35f), ("cloth", 3), ("bandage", 2), ("nails", 3), ("knife", 1), ("painkillers", 1), ("bar", 1), ("tape", 1), ("wire", 1.5f), ("glue", 0.6f), ("electronics", 1.2f), ("antiseptic", 0.6f), ("screwdriver", 0.5f), ("mapfragment", 0.35f), ("firecracker", 0.3f), ("whistle", 0.3f), ("lockpick", 0.25f), ("radiopart", 0.2f)],
            ContainerKind.Shelf => [("battery", 0.8f), ("beans", 4), ("water", 3), ("soda", 3), ("bar", 3), ("bandage", 1), ("nails", 1), ("soup", 2), ("fruit", 2), ("jerky", 1.5f), ("energydrink", 1.2f), ("cleanwater", 1.5f), ("tea", 1), ("tape", 0.6f), ("glue", 0.5f), ("antiseptic", 0.5f), ("bottle", 0.5f)],
            ContainerKind.Desk => [("battery", 1f), ("flashlight", 0.3f), ("bar", 2), ("painkillers", 1), ("nails", 1), ("scrap", 1.5f), ("cleaver", 0.3f), ("tape", 1), ("wire", 1.2f), ("electronics", 1.8f), ("energydrink", 0.6f), ("tea", 0.5f), ("screwdriver", 0.5f), ("mapfragment", 0.4f), ("lockpick", 0.3f), ("radiopart", 0.3f), ("golfclub", 0.15f)],
            ContainerKind.Medical => [("bandage", 5), ("painkillers", 3), ("medkit", 1.6f), ("water", 1), ("antiseptic", 3), ("splint", 1.5f), ("tape", 0.5f), ("purified", 0.5f), ("adrenaline", 0.7f)],
            ContainerKind.Tools => [("battery", 1.5f), ("flashlight", 0.7f), ("scrap", 7), ("nails", 6), ("planks", 10), ("crowbar", 1.2f), ("pipe", 1.2f), ("axe", 0.5f), ("machete", 3), ("wire", 4), ("tape", 2), ("rope", 1.5f), ("glue", 1), ("gears", 12.5f), ("springs", 5), ("fittings", 5), ("electronics", 3), ("fuel", 3.5f), ("chemicals", 3.5f), ("sheet", 11), ("bricks", 8.5f), ("sandbags", 0.4f), ("screwdriver", 1.2f), ("wrench", 1), ("tireiron", 1), ("hammer", 1), ("shovel", 0.6f), ("hatchet", 0.5f), ("sledge", 0.3f), ("lockpick", 0.4f), ("radiopart", 0.3f)],
            ContainerKind.Crate => [("planks", 12), ("scrap", 5.5f), ("nails", 4.5f), ("cloth", 1), ("beans", 1), ("pipe", 0.6f), ("crowbar", 0.5f), ("rope", 1.5f), ("tape", 1), ("wire", 2), ("sheet", 8.5f), ("bricks", 10.5f), ("sandbags", 1), ("fittings", 3), ("gears", 6.5f), ("glue", 0.5f), ("bottle", 1), ("fuel", 0.4f), ("firecracker", 0.3f), ("flare", 0.3f), ("shovel", 0.3f), ("sledge", 0.15f)],
            ContainerKind.Locker => [("battery", 0.8f), ("flashlight", 0.5f), ("hockey", 1), ("bat", 1), ("bar", 2), ("water", 2), ("cloth", 1), ("pipe", 0.6f), ("axe", 0.5f), ("bandage", 1), ("golfclub", 0.7f), ("baton", 0.5f), ("policebaton", 0.4f), ("whistle", 0.7f), ("energydrink", 1), ("cleanwater", 1), ("jerky", 0.8f), ("tape", 0.5f), ("antiseptic", 0.6f), ("rope", 0.3f), ("adrenaline", 0.2f), ("flare", 0.2f), ("spikedbat", 0.15f), ("riotshield", 0.15f)],
            ContainerKind.Register => [("battery", 0.6f), ("bar", 2), ("scrap", 1), ("nails", 1), ("painkillers", 1), ("energydrink", 0.8f), ("jerky", 0.6f), ("firecracker", 0.4f), ("mapfragment", 0.3f), ("whistle", 0.2f), ("lockpick", 0.2f)],
            ContainerKind.Wardrobe => [("cloth", 5), ("bat", 0.6f), ("bandage", 1), ("nails", 0.5f), ("rope", 0.5f), ("tape", 0.3f), ("golfclub", 0.3f), ("mapfragment", 0.2f), ("katana", 0.05f)],
            ContainerKind.Safe => [("medkit", 3), ("machete", 2.4f), ("axe", 1.4f), ("painkillers", 2), ("scrap", 1), ("splint", 1.5f), ("antiseptic", 1), ("adrenaline", 1.2f), ("purified", 0.8f), ("lockpick", 0.8f), ("radiopart", 0.8f), ("electronics", 0.5f), ("policebaton", 0.6f), ("katana", 0.6f), ("sledge", 0.5f), ("riotshield", 0.4f), ("spikedbat", 0.4f)],
            ContainerKind.Bookcase => [("cloth", 1), ("bar", 1), ("scrap", 0.5f), ("bandage", 0.5f), ("mapfragment", 1), ("tea", 0.5f), ("glue", 0.3f)],
            ContainerKind.Counter => [("battery", 0.7f), ("beans", 2), ("bar", 2), ("water", 2), ("knife", 1), ("cleaver", 0.8f), ("pan", 1), ("soda", 2), ("soup", 1.5f), ("fruit", 1.5f), ("jerky", 1.5f), ("meal", 0.8f), ("tea", 1.2f), ("cleanwater", 1), ("energydrink", 1), ("purified", 0.4f), ("alcohol", 0.4f), ("firecracker", 0.2f), ("hatchet", 0.2f)],
            ContainerKind.Armory => [("scrap", 3), ("battery", 1.2f), ("flashlight", 0.6f), ("baton", 0.8f), ("policebaton", 0.6f), ("flare", 1), ("firecracker", 1), ("sandbags", 1.2f), ("tape", 1), ("bandage", 1), ("whistle", 0.4f), ("hatchet", 0.4f), ("riotshield", 0.2f), ("spikedbat", 0.2f), ("radiopart", 0.4f), ("rope", 0.6f)],
            ContainerKind.Lab => [("antiseptic", 2), ("bandage", 1.5f), ("painkillers", 1.5f), ("chemicals", 4.5f), ("bottle", 3), ("glue", 0.6f), ("electronics", 0.8f), ("adrenaline", 0.8f), ("medkit", 0.8f), ("purified", 1), ("alcohol", 1), ("tape", 0.5f), ("splint", 0.5f), ("wire", 0.5f)],
            ContainerKind.Trunk => [("battery", 1f), ("flashlight", 0.5f), ("planks", 6), ("scrap", 4), ("crowbar", 1.5f), ("bandage", 1), ("pipe", 1), ("water", 1), ("rope", 1), ("tape", 1), ("wire", 1.5f), ("fuel", 5.8f), ("tireiron", 1.5f), ("wrench", 0.8f), ("hammer", 0.5f), ("shovel", 0.6f), ("flare", 0.8f), ("splint", 0.5f), ("antiseptic", 0.5f), ("jerky", 0.6f), ("cleanwater", 0.6f), ("springs", 1.5f), ("fittings", 1.5f), ("bottle", 1), ("sandbags", 0.3f)],
            _ => StreetTable(kind),
        };

    /// <summary>Rolls the contents of something a world event left behind: a supply crate or a survivor cache. The stacks are large and the district's own items are common.</summary>
    public static List<(string Id, int Count)> Event(SeededRandom random, District district, int rolls)
    {
        List<(string Id, float Weight)> pool = [.. DistrictPool(district), .. general];
        List<(string Id, int Count)> found = [];
        for (int i = 0; i < rolls; i++)
        {
            string id = pool[random.Weighted(pool.Select(p => p.Weight).ToList())].Id;
            ItemDef def = ItemCatalog.Get(id);
            int count = def.MaxStack > 1 ? random.Int(Math.Min(2, def.MaxStack), Math.Min(def.MaxStack, 6) + 1) : 1;
            int at = found.FindIndex(f => f.Id == id);
            if (at >= 0 && def.MaxStack > 1)
            {
                found[at] = (id, Math.Min(def.MaxStack, found[at].Count + count));
            }
            else
            {
                found.Add((id, count));
            }
        }

        return found;
    }

    private static readonly (string Id, float Weight)[] general = [("medkit", 1.2f), ("bandage", 2), ("beans", 2), ("water", 2), ("battery", 1.5f), ("scrap", 2), ("nails", 1.75f), ("planks", 2), ("adrenaline", 0.6f), ("cleanwater", 1), ("sandbags", 0.8f), ("rope", 0.8f)];

    /// <summary>Returns the items a district adds to what its containers hold, with their weights relative to each other.</summary>
    public static IReadOnlyList<(string Id, float Weight)> DistrictPool(District district)
        => InPlace(InPlace(InPlace(InPlace(InPlace(InPlace(InPlace(InPlace(InPlace(Swapped(Swapped([.. (district == District.Military ? [.. BaseDistrictPool(district), .. ItemCatalogCombat.MilitaryLoot] : BaseDistrictPool(district))], ItemCatalogExpanded.DistrictSwaps(district)), ItemCatalogField.DistrictSwaps(district)), ItemCatalogFourth.DistrictSwaps(district)), ItemCatalogFifth.DistrictSwaps(district)), ItemCatalogSixth.DistrictSwaps(district)), ItemCatalogSeventh.DistrictSwaps(district)), ItemCatalogNinth.DistrictSwaps(district)), ItemCatalogTenth.DistrictSwaps(district)), ItemCatalogEleventh.DistrictSwaps(district)), ItemCatalogTwelfth.DistrictSwaps(district)), ItemCatalogThirteenth.DistrictSwaps(district)).ToArray();

    private static IReadOnlyList<(string Id, float Weight)> BaseDistrictPool(District district)
        => district switch
        {
            District.Downtown => [("battery", 2), ("electronics", 3), ("radiopart", 1.2f), ("wire", 2.5f), ("flashlight", 0.8f), ("adrenaline", 0.5f), ("energydrink", 1), ("mapfragment", 0.6f), ("painkillers", 1), ("medkit", 0.3f)],
            District.Medical => [("ivbag", 2.2f), ("antibiotics", 2), ("syringekit", 1.4f), ("labsample", 1.2f), ("bandage", 2), ("medkit", 0.8f), ("antiseptic", 1.2f), ("scalpel", 0.4f), ("bonesaw", 0.2f), ("purified", 0.5f), ("adrenaline", 0.4f), ("chemicals", 2)],
            District.Military => [("rationpack", 2.5f), ("combatknife", 0.9f), ("entrenching", 0.5f), ("halligan", 0.25f), ("fieldradio", 0.7f), ("flakvest", 0.4f), ("flashbang", 1), ("tacflashlight", 0.7f), ("battery", 1.5f), ("flare", 0.8f), ("sandbags", 1), ("bandage", 1), ("jerky", 1.5f), ("medkit", 0.5f)],
            District.Industrial => [("steelpipe", 1), ("impacthammer", 0.2f), ("weldingtorch", 0.6f), ("ballbearings", 2.5f), ("hydraulicfluid", 1.6f), ("circuitboard", 1.6f), ("scrap", 3), ("gears", 9), ("springs", 3.5f), ("fuel", 1), ("sheet", 7), ("pipe", 0.5f), ("bricks", 5.5f)],
            District.Waterfront => [("waders", 0.8f), ("waterfilter", 1.2f), ("dockrope", 2), ("boathook", 0.9f), ("harpoon", 0.4f), ("rope", 1.5f), ("fuel", 0.8f), ("cleanwater", 1.5f), ("fittings", 2.5f), ("flare", 0.5f), ("purified", 0.5f)],
            District.OldTown => [("relic", 2.5f), ("oldkey", 1.2f), ("parchmentmap", 1.6f), ("oillantern", 1), ("ornatedagger", 0.7f), ("sabre", 0.3f), ("mapfragment", 1), ("tea", 1.2f), ("alcohol", 0.8f), ("cloth", 1)],
            _ => [],
        };

    /// <summary>Returns whether a district's own items are the main thing a kind of container holds there.</summary>
    public static bool Favours(District district, ContainerKind kind)
        => StreetFavours(district, kind) || district switch
        {
            District.Downtown => kind is ContainerKind.Desk or ContainerKind.Drawers or ContainerKind.Tools or ContainerKind.Medical,
            District.Medical => kind is ContainerKind.Medical or ContainerKind.Lab or ContainerKind.Cabinet or ContainerKind.Drawers,
            District.Military => kind is ContainerKind.Armory or ContainerKind.Locker or ContainerKind.Crate or ContainerKind.Trunk or ContainerKind.Safe,
            District.Industrial => kind is ContainerKind.Tools or ContainerKind.Crate or ContainerKind.Shelf or ContainerKind.Locker,
            District.Waterfront => kind is ContainerKind.Tools or ContainerKind.Crate or ContainerKind.Trunk or ContainerKind.Cabinet,
            District.OldTown => kind is ContainerKind.Bookcase or ContainerKind.Safe or ContainerKind.Trunk or ContainerKind.Desk or ContainerKind.Cabinet,
            _ => false,
        };

    private static (string Id, float Weight)[] DistrictExtras(District district, ContainerKind kind, (string Id, float Weight)[] table)
    {
        IReadOnlyList<(string Id, float Weight)> pool = DistrictPool(district);
        if (pool.Count == 0)
        {
            return [];
        }

        bool poor = kind is ContainerKind.Fridge or ContainerKind.Register or ContainerKind.Counter or ContainerKind.Wardrobe;
        float share = Favours(district, kind) ? 0.6f : poor ? 0.2f : 0.4f;
        float scale = table.Sum(e => e.Weight) * share / (1f - share) / pool.Sum(p => p.Weight);
        return pool.Select(p => (p.Id, p.Weight * scale)).ToArray();
    }
}
