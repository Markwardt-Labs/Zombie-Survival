namespace Markwardt.ZombieSurvival;

/// <summary>What encounters give, shaped by the district they stand in.</summary>
public static class EncounterLoot
{
    /// <summary>Returns a stack of the goods a district is known for: ammunition in the Military district, medicine in the Medical one, materials in the industrial ones and food on ordinary streets.</summary>
    public static (string Id, int Count) Flavor(District district, SeededRandom random)
        => district switch
        {
            District.Military => (random.Pick(["ammo_9mm", "ammo_rifle", "ammo_shell"]), random.Int(8, 15)),
            District.Medical => (random.Pick(["bandage", "antiseptic", "painkillers", "splint"]), random.Int(2, 5)),
            District.Industrial => (random.Pick(["scrap", "gears", "wire", "sheet"]), random.Int(3, 7)),
            District.Waterfront => (random.Pick(["rope", "fuel", "scrap", "fittings"]), random.Int(2, 6)),
            District.Downtown => (random.Pick(["battery", "electronics", "radiopart", "wire"]), random.Int(2, 5)),
            District.OldTown => (random.Pick(["oillantern", "tea", "bandage", "bar"]), random.Int(1, 3)),
            _ => (random.Pick(["beans", "water", "bar", "jerky", "bandage"]), random.Int(2, 5)),
        };

    /// <summary>Returns a rich stack of loot for a finished encounter: event style rolls plus the goods of the district.</summary>
    public static List<(string Id, int Count)> Rich(District district, SeededRandom random, int rolls)
    {
        List<(string Id, int Count)> loot = LootTable.Event(random, district, rolls);
        loot.Add(Flavor(district, random));
        return loot;
    }

    /// <summary>Returns the ammunition a soldier gives: rifle rounds once the campaign is past the first groups, 9mm before.</summary>
    public static (string Id, int Count) Ammo(int group, SeededRandom random)
        => group >= 3 ? ("ammo_rifle", random.Int(10, 17)) : ("ammo_9mm", random.Int(10, 17));

    /// <summary>Returns the armor a soldier gives, better the further the campaign has come.</summary>
    public static string Armor(int group, SeededRandom random)
        => group switch
        {
            <= 1 => random.Pick(["bikehelmet", "leatherjacket"]),
            2 => random.Pick(["riothelmet", "motojacket"]),
            3 => random.Pick(["riothelmet", "motojacket", "flakvest"]),
            _ => random.Pick(["flakvest", "platecarrier"]),
        };
}
