namespace Markwardt.ZombieSurvival;

/// <summary>How much food, water and rest each item is worth. Drinks and juicy or soupy dishes are listed; any other food is solid and worth more food the more health it restores.</summary>
public static class NutritionRules
{
    /// <summary>The least food a solid food gives.</summary>
    public static readonly float LeastFood = 8f;

    /// <summary>The most food a solid food gives.</summary>
    public static readonly float MostFood = 70f;

    private static readonly Dictionary<string, Nutrition> listed = new()
    {
        // Drinks.
        ["water"] = new(Water: 45f),
        ["springwater"] = new(Water: 45f),
        ["treatedwater"] = new(Water: 50f),
        ["cleanwater"] = new(Water: 55f),
        ["purified"] = new(Water: 70f),
        ["soda"] = new(Water: 30f, Rest: 3f),
        ["fizzcola"] = new(Water: 30f, Rest: 5f),
        ["gingerale"] = new(Water: 30f),
        ["energydrink"] = new(Water: 30f, Rest: 20f),
        ["tea"] = new(Water: 35f, Rest: 6f),
        ["coffee"] = new(Water: 25f, Rest: 25f),
        ["campcoffee"] = new(Water: 30f, Rest: 30f),
        ["hotcocoa"] = new(Food: 12f, Water: 30f, Rest: 5f),
        ["willowtea"] = new(Water: 30f),
        ["gingertea"] = new(Water: 35f),
        ["chamomile"] = new(Water: 35f),
        ["ginsengtea"] = new(Water: 30f, Rest: 20f),
        ["nettletea"] = new(Water: 35f),
        ["poppytea"] = new(Water: 25f),
        ["feverbrew"] = new(Water: 30f),
        ["elderberrycordial"] = new(Food: 5f, Water: 30f),
        ["cordial"] = new(Water: 20f),
        ["mulledcider"] = new(Food: 5f, Water: 30f),
        ["hardcider"] = new(Food: 4f, Water: 20f),
        ["moonshine"] = new(Water: 5f),
        ["rehydration"] = new(Water: 40f),
        ["ivbag"] = new(Water: 60f),
        ["salttabs"] = new(Water: 10f),
        ["glucose"] = new(Food: 10f, Rest: 8f),
        ["caffeinepills"] = new(Rest: 30f),
        ["smellingsalts"] = new(Rest: 10f),
        ["adrenaline"] = new(Rest: 25f),

        // Soups, stews and juicy food give both.
        ["soup"] = new(Food: 30f, Water: 20f),
        ["broth"] = new(Food: 18f, Water: 35f),
        ["bonebroth"] = new(Food: 25f, Water: 35f),
        ["chickensoup"] = new(Food: 35f, Water: 30f),
        ["farmersoup"] = new(Food: 35f, Water: 30f),
        ["potatosoup"] = new(Food: 40f, Water: 25f),
        ["nettlesoup"] = new(Food: 30f, Water: 30f),
        ["pumpkinsoup"] = new(Food: 40f, Water: 25f),
        ["tomatosoup"] = new(Food: 32f, Water: 28f),
        ["fishchowder"] = new(Food: 45f, Water: 20f),
        ["chowdertin"] = new(Food: 40f, Water: 18f),
        ["mushroomstew"] = new(Food: 50f, Water: 18f),
        ["stew"] = new(Food: 65f, Water: 15f),
        ["venisonstew"] = new(Food: 55f, Water: 20f),
        ["porridge"] = new(Food: 40f, Water: 15f),
        ["chili"] = new(Food: 45f, Water: 5f),
        ["fruit"] = new(Food: 22f, Water: 15f),
        ["orchardpeaches"] = new(Food: 22f, Water: 18f),
        ["berrycompote"] = new(Food: 25f, Water: 12f),
        ["dentedcan"] = new(Food: 30f, Water: 8f),
        ["apple"] = new(Food: 14f, Water: 12f),
        ["tomato"] = new(Food: 10f, Water: 15f),
        ["grapes"] = new(Food: 12f, Water: 14f),
        ["berries"] = new(Food: 10f, Water: 8f),
        ["onion"] = new(Food: 10f, Water: 6f),
        ["pumpkin"] = new(Food: 18f, Water: 12f),
        ["picklejar"] = new(Food: 18f, Water: 8f),
        ["beans"] = new(Food: 30f, Water: 6f),
        ["harborbeans"] = new(Food: 30f, Water: 6f),
    };

    /// <summary>Returns what an item gives to the needs: nothing for anything that is neither food, drink nor a stimulant or fluid.</summary>
    public static Nutrition Of(string id)
    {
        if (listed.TryGetValue(id, out Nutrition value))
        {
            return value;
        }

        if (!ItemCatalog.Exists(id) || ItemCatalog.Get(id) is not { Kind: ItemKind.Food } def)
        {
            return new Nutrition();
        }

        return new Nutrition(Food: Math.Clamp(10f + (def.Heal * 1.5f), LeastFood, MostFood));
    }

    /// <summary>Returns the words for what an item gives, such as "30 food, 6 water", or an empty text.</summary>
    public static string Describe(Nutrition value)
        => string.Join(", ", new[] { (value.Food, "food"), (value.Water, "water"), (value.Rest, "rest") }.Where(p => p.Item1 > 0f).Select(p => $"{p.Item1:0} {p.Item2}"));
}
