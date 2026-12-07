namespace Markwardt.ZombieSurvival;

/// <summary>Decides what is found when a container is searched.</summary>
public static class LootTable
{
    /// <summary>Rolls the contents of a container, deterministically for a random source. A searched container always gives at least one item.</summary>
    public static List<(string Id, int Count)> Roll(SeededRandom random, ContainerKind kind, BuildingType building)
    {
        List<(string Id, int Count)> found = [];
        (string Id, float Weight)[] table = Table(kind);
        int rolls = random.Chance(0.45f) ? 2 : 1;
        if (kind is ContainerKind.Safe or ContainerKind.Trunk && random.Chance(0.5f))
        {
            rolls++;
        }

        for (int i = 0; i < rolls; i++)
        {
            List<(string Id, float Weight)> weighted = table.Select(entry => (entry.Id, entry.Weight * BuildingBoost(building, entry.Id))).ToList();
            string id = weighted[random.Weighted(weighted.Select(w => w.Weight).ToList())].Id;
            ItemDef def = ItemCatalog.Get(id);
            int count = def.MaxStack > 1 ? random.Int(1, Math.Min(def.MaxStack, id is "nails" ? 9 : id is "battery" ? 2 : 4) + 1) : 1;
            if (def.Kind == ItemKind.Material && kind != ContainerKind.Crate)
            {
                count = Math.Max(1, count / 2);
            }

            found.Add((id, count));
        }

        return found;
    }

    /// <summary>Lists the items a container kind can hold with their relative weights, before building boosts.</summary>
    public static IReadOnlyList<(string Id, float Weight)> Entries(ContainerKind kind)
        => Table(kind);

    private static float BuildingBoost(BuildingType building, string item)
    {
        bool medicine = item is "bandage" or "medkit" or "painkillers" or "antiseptic" or "splint" or "adrenaline";
        bool food = item is "beans" or "water" or "bar" or "soda" or "energydrink" or "soup" or "jerky" or "fruit" or "meal" or "cleanwater" or "purified" or "tea";
        bool material = item is "planks" or "scrap" or "nails" or "cloth" or "wire" or "tape" or "rope" or "glue" or "gears" or "springs" or "fittings" or "electronics" or "sheet" or "bricks" or "sandbags";
        bool weapon = ItemCatalog.Get(item).IsWeapon;
        bool power = item is "battery" or "flashlight";
        bool signal = item is "whistle" or "flare" or "firecracker";
        bool paper = item is "mapfragment";
        return building switch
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
        => kind switch
        {
            ContainerKind.Fridge => [("beans", 3), ("water", 4), ("soda", 3), ("bar", 2), ("jerky", 1.5f), ("fruit", 1), ("cleanwater", 1.5f), ("energydrink", 1), ("meal", 0.6f), ("purified", 0.4f)],
            ContainerKind.Cabinet => [("battery", 0.5f), ("flashlight", 0.2f), ("beans", 3), ("bandage", 2), ("water", 1), ("pan", 1), ("knife", 1), ("cloth", 1), ("antiseptic", 0.8f), ("soup", 1), ("tape", 0.6f), ("glue", 0.5f), ("bottle", 0.5f), ("alcohol", 0.4f), ("tea", 0.6f), ("screwdriver", 0.4f), ("whistle", 0.2f)],
            ContainerKind.Drawers => [("battery", 1.2f), ("flashlight", 0.35f), ("cloth", 3), ("bandage", 2), ("nails", 2), ("knife", 1), ("painkillers", 1), ("bar", 1), ("tape", 1), ("wire", 1), ("glue", 0.6f), ("electronics", 0.4f), ("antiseptic", 0.6f), ("screwdriver", 0.5f), ("mapfragment", 0.35f), ("firecracker", 0.3f), ("whistle", 0.3f), ("lockpick", 0.25f), ("radiopart", 0.2f)],
            ContainerKind.Shelf => [("battery", 0.8f), ("beans", 4), ("water", 3), ("soda", 3), ("bar", 3), ("bandage", 1), ("nails", 1), ("soup", 2), ("fruit", 2), ("jerky", 1.5f), ("energydrink", 1.2f), ("cleanwater", 1.5f), ("tea", 1), ("tape", 0.6f), ("glue", 0.5f), ("antiseptic", 0.5f), ("bottle", 0.5f)],
            ContainerKind.Desk => [("battery", 1f), ("flashlight", 0.3f), ("bar", 2), ("painkillers", 1), ("nails", 1), ("scrap", 1), ("cleaver", 0.3f), ("tape", 1), ("wire", 0.8f), ("electronics", 0.8f), ("energydrink", 0.6f), ("tea", 0.5f), ("screwdriver", 0.5f), ("mapfragment", 0.4f), ("lockpick", 0.3f), ("radiopart", 0.3f), ("golfclub", 0.15f)],
            ContainerKind.Medical => [("bandage", 5), ("painkillers", 3), ("medkit", 1.6f), ("water", 1), ("antiseptic", 3), ("splint", 1.5f), ("tape", 0.5f), ("purified", 0.5f), ("adrenaline", 0.7f)],
            ContainerKind.Tools => [("battery", 1.5f), ("flashlight", 0.7f), ("scrap", 4), ("nails", 4), ("planks", 2), ("crowbar", 1.2f), ("pipe", 1.2f), ("axe", 0.5f), ("machete", 0.4f), ("wire", 2.5f), ("tape", 2), ("rope", 1.5f), ("glue", 1), ("gears", 2), ("springs", 2), ("fittings", 2.5f), ("electronics", 1), ("fuel", 0.8f), ("chemicals", 0.6f), ("sheet", 1.5f), ("bricks", 0.8f), ("sandbags", 0.4f), ("screwdriver", 1.2f), ("wrench", 1), ("tireiron", 1), ("hammer", 1), ("shovel", 0.6f), ("hatchet", 0.5f), ("sledge", 0.3f), ("lockpick", 0.4f), ("radiopart", 0.3f)],
            ContainerKind.Crate => [("planks", 4), ("scrap", 3), ("nails", 3), ("cloth", 2), ("beans", 1), ("pipe", 0.6f), ("crowbar", 0.5f), ("rope", 1.5f), ("tape", 1), ("wire", 1), ("sheet", 1.5f), ("bricks", 1.5f), ("sandbags", 1.5f), ("fittings", 1), ("gears", 0.6f), ("glue", 0.5f), ("bottle", 0.5f), ("fuel", 0.4f), ("firecracker", 0.3f), ("flare", 0.3f), ("shovel", 0.3f), ("sledge", 0.15f)],
            ContainerKind.Locker => [("battery", 0.8f), ("flashlight", 0.5f), ("hockey", 1), ("bat", 1), ("bar", 2), ("water", 2), ("cloth", 1), ("pipe", 0.6f), ("axe", 0.5f), ("bandage", 1), ("golfclub", 0.7f), ("baton", 0.5f), ("policebaton", 0.4f), ("whistle", 0.7f), ("energydrink", 1), ("cleanwater", 1), ("jerky", 0.8f), ("tape", 0.5f), ("antiseptic", 0.6f), ("rope", 0.3f), ("adrenaline", 0.2f), ("flare", 0.2f), ("spikedbat", 0.15f), ("riotshield", 0.15f)],
            ContainerKind.Register => [("battery", 0.6f), ("bar", 2), ("scrap", 1), ("nails", 1), ("painkillers", 1), ("energydrink", 0.8f), ("jerky", 0.6f), ("firecracker", 0.4f), ("mapfragment", 0.3f), ("whistle", 0.2f), ("lockpick", 0.2f)],
            ContainerKind.Wardrobe => [("cloth", 5), ("bat", 0.6f), ("bandage", 1), ("nails", 0.5f), ("rope", 0.5f), ("tape", 0.3f), ("golfclub", 0.3f), ("mapfragment", 0.2f), ("katana", 0.05f)],
            ContainerKind.Safe => [("medkit", 3), ("machete", 1.6f), ("axe", 1.4f), ("painkillers", 2), ("scrap", 1), ("splint", 1.5f), ("antiseptic", 1), ("adrenaline", 1.2f), ("purified", 0.8f), ("lockpick", 0.8f), ("radiopart", 0.8f), ("electronics", 0.5f), ("policebaton", 0.6f), ("katana", 0.6f), ("sledge", 0.5f), ("riotshield", 0.4f), ("spikedbat", 0.4f)],
            ContainerKind.Bookcase => [("cloth", 1), ("bar", 1), ("scrap", 0.5f), ("bandage", 0.5f), ("mapfragment", 1), ("tea", 0.5f), ("glue", 0.3f)],
            ContainerKind.Counter => [("battery", 0.7f), ("beans", 2), ("bar", 2), ("water", 2), ("knife", 1), ("cleaver", 0.8f), ("pan", 1), ("soda", 2), ("soup", 1.5f), ("fruit", 1.5f), ("jerky", 1.5f), ("meal", 0.8f), ("tea", 1.2f), ("cleanwater", 1), ("energydrink", 1), ("purified", 0.4f), ("alcohol", 0.4f), ("firecracker", 0.2f), ("hatchet", 0.2f)],
            ContainerKind.Trunk => [("battery", 1f), ("flashlight", 0.5f), ("planks", 2), ("scrap", 3), ("crowbar", 1.5f), ("bandage", 1), ("pipe", 1), ("water", 1), ("rope", 1), ("tape", 1), ("wire", 1), ("fuel", 1.2f), ("tireiron", 1.5f), ("wrench", 0.8f), ("hammer", 0.5f), ("shovel", 0.6f), ("flare", 0.8f), ("splint", 0.5f), ("antiseptic", 0.5f), ("jerky", 0.6f), ("cleanwater", 0.6f), ("springs", 0.5f), ("fittings", 0.4f), ("bottle", 0.5f), ("sandbags", 0.3f)],
            _ => [("cloth", 1)],
        };
}
