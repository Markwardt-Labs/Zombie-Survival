namespace Markwardt.ZombieSurvival;

/// <summary>Decides what is found when a container is searched.</summary>
public static class LootTable
{
    /// <summary>Rolls the contents of a container, deterministically for a random source.</summary>
    public static List<(string Id, int Count)> Roll(SeededRandom random, ContainerKind kind, BuildingType building)
    {
        List<(string Id, int Count)> found = [];
        (string Id, float Weight)[] table = Table(kind);
        if (random.Chance(EmptyChance(kind)))
        {
            return found;
        }

        int rolls = random.Chance(0.35f) ? 2 : 1;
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

    private static float EmptyChance(ContainerKind kind)
        => kind switch
        {
            ContainerKind.Safe => 0.05f,
            ContainerKind.Medical => 0.2f,
            ContainerKind.Crate => 0.25f,
            ContainerKind.Desk or ContainerKind.Drawers => 0.4f,
            ContainerKind.Bookcase => 0.5f,
            _ => 0.3f,
        };

    private static float BuildingBoost(BuildingType building, string item)
    {
        bool medicine = item is "bandage" or "medkit" or "painkillers";
        bool food = item is "beans" or "water" or "bar" or "soda";
        bool material = item is "planks" or "scrap" or "nails" or "cloth";
        bool weapon = ItemCatalog.Get(item).IsWeapon;
        bool power = item is "battery" or "flashlight";
        return building switch
        {
            BuildingType.Clinic or BuildingType.Pharmacy => medicine ? 4f : 1f,
            BuildingType.Supermarket or BuildingType.CornerShop or BuildingType.Diner or BuildingType.Bakery or BuildingType.Bar => food ? 3f : 1f,
            BuildingType.Warehouse or BuildingType.Garage or BuildingType.Hardware => material ? 3f : weapon ? 1.6f : power ? 2.5f : 1f,
            BuildingType.PoliceStation => weapon ? 3.5f : medicine ? 1.5f : power ? 3f : 1f,
            BuildingType.Hotel or BuildingType.House or BuildingType.Cottage or BuildingType.Apartments or BuildingType.Tenement or BuildingType.Brownstone => item == "cloth" ? 2.5f : 1f,
            _ => 1f,
        };
    }

    private static (string Id, float Weight)[] Table(ContainerKind kind)
        => kind switch
        {
            ContainerKind.Fridge => [("beans", 3), ("water", 4), ("soda", 3), ("bar", 2)],
            ContainerKind.Cabinet => [("battery", 0.5f), ("flashlight", 0.2f), ("beans", 3), ("bandage", 2), ("water", 1), ("pan", 1), ("knife", 1), ("cloth", 1)],
            ContainerKind.Drawers => [("battery", 1.2f), ("flashlight", 0.35f), ("cloth", 3), ("bandage", 2), ("nails", 2), ("knife", 1), ("painkillers", 1), ("bar", 1)],
            ContainerKind.Shelf => [("battery", 0.8f), ("beans", 4), ("water", 3), ("soda", 3), ("bar", 3), ("bandage", 1), ("nails", 1)],
            ContainerKind.Desk => [("battery", 1f), ("flashlight", 0.3f), ("bar", 2), ("painkillers", 1), ("nails", 1), ("scrap", 1), ("cleaver", 0.3f)],
            ContainerKind.Medical => [("bandage", 5), ("painkillers", 3), ("medkit", 1.6f), ("water", 1)],
            ContainerKind.Tools => [("battery", 1.5f), ("flashlight", 0.7f), ("scrap", 4), ("nails", 4), ("planks", 2), ("crowbar", 1.2f), ("pipe", 1.2f), ("axe", 0.5f), ("machete", 0.4f)],
            ContainerKind.Crate => [("planks", 4), ("scrap", 3), ("nails", 3), ("cloth", 2), ("beans", 1), ("pipe", 0.6f), ("crowbar", 0.5f)],
            ContainerKind.Locker => [("battery", 0.8f), ("flashlight", 0.5f), ("hockey", 1), ("bat", 1), ("bar", 2), ("water", 2), ("cloth", 1), ("pipe", 0.6f), ("axe", 0.5f), ("bandage", 1)],
            ContainerKind.Register => [("battery", 0.6f), ("bar", 2), ("scrap", 1), ("nails", 1), ("painkillers", 1)],
            ContainerKind.Wardrobe => [("cloth", 5), ("bat", 0.6f), ("bandage", 1), ("nails", 0.5f)],
            ContainerKind.Safe => [("medkit", 3), ("machete", 1.6f), ("axe", 1.4f), ("painkillers", 2), ("scrap", 1)],
            ContainerKind.Bookcase => [("cloth", 1), ("bar", 1), ("scrap", 0.5f), ("bandage", 0.5f)],
            ContainerKind.Counter => [("battery", 0.7f), ("beans", 2), ("bar", 2), ("water", 2), ("knife", 1), ("cleaver", 0.8f), ("pan", 1), ("soda", 2)],
            ContainerKind.Trunk => [("battery", 1f), ("flashlight", 0.5f), ("planks", 2), ("scrap", 3), ("crowbar", 1.5f), ("bandage", 1), ("pipe", 1), ("water", 1)],
            _ => [("cloth", 1)],
        };
}
