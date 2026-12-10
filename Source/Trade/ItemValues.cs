namespace Markwardt.ZombieSurvival;

/// <summary>What an item is worth in barter, from 1 to 40. Nothing in the city is money, so traders only compare these numbers.</summary>
public static class ItemValues
{
    /// <summary>The lowest value.</summary>
    public static readonly int Min = 1;

    /// <summary>The highest value.</summary>
    public static readonly int Max = 40;

    private static readonly Dictionary<string, int> overrides = new()
    {
        ["beans"] = 3,
        ["water"] = 2,
        ["soda"] = 2,
        ["bar"] = 3,
        ["soup"] = 4,
        ["jerky"] = 3,
        ["fruit"] = 3,
        ["meal"] = 8,
        ["cleanwater"] = 3,
        ["purified"] = 5,
        ["tea"] = 3,
        ["bandage"] = 5,
        ["painkillers"] = 6,
        ["antiseptic"] = 5,
        ["splint"] = 8,
        ["adrenaline"] = 9,
        ["medkit"] = 22,
        ["harborbeans"] = 3,
        ["orchardpeaches"] = 3,
        ["springwater"] = 2,
        ["fizzcola"] = 2,
        ["gingerale"] = 2,
        ["granolabar"] = 3,
        ["chowdertin"] = 4,
        ["beefstick"] = 3,
        ["pocketaid"] = 5,
        ["aspirin"] = 6,
        ["planks"] = 2,
        ["scrap"] = 2,
        ["nails"] = 1,
        ["cloth"] = 2,
        ["battery"] = 6,
        ["flashlight"] = 14,
        ["fuel"] = 7,
        ["campfire_kit"] = 8,
        ["chainsaw"] = 32,
        ["steelplate"] = 26,
        ["turretkit"] = 28,
        ["generatorpart"] = 20,
        ["relic"] = 9,
        ["labsample"] = 14,
        ["circuitboard"] = 8,
        ["fishingrod"] = 10,
        ["planterbox"] = 8,
        ["signalpistol"] = 18,
        ["seed_tomato"] = 2,
        ["seed_corn"] = 2,
        ["seed_pumpkin"] = 3,
        ["seed_onion"] = 2,
        ["seed_herbs"] = 2,
        ["snare"] = 6,
        ["berries"] = 2,
        ["herbs"] = 3,
        ["mushroom"] = 2,
        ["fish"] = 3,
        ["cookedfish"] = 7,
        ["rabbit"] = 4,
        ["cookedrabbit"] = 9,
        ["mushroomstew"] = 8,
        ["onion"] = 2,
        ["apple"] = 3,
        ["pumpkin"] = 5,
        ["tomato"] = 2,
        ["sweetcorn"] = 3,
        ["grapes"] = 3,
        ["pumpkinsoup"] = 7,
        ["pumpkinseeds"] = 3,
        ["tomatosoup"] = 7,
        ["roastcorn"] = 5,
        ["raisins"] = 4,
        ["nettles"] = 1,
        ["eel"] = 4,
        ["crayfish"] = 2,
        ["pigeon"] = 4,
        ["feathers"] = 1,
        ["fishinglure"] = 7,
        ["smokedeel"] = 10,
        ["boiledcrayfish"] = 8,
        ["roastpigeon"] = 9,
        ["bakedapple"] = 7,
        ["nettlesoup"] = 6,
        ["repairkit"] = 9,
        ["patchkit"] = 7,
        ["binoculars"] = 14,
        ["compass"] = 12,
        ["bedroll"] = 9,
        ["cookpot"] = 9,
        ["thermos"] = 8,
        ["whetstone"] = 6,
        ["tarp"] = 3,
        ["charcoal"] = 2,
        ["rubber"] = 2,
        ["peanutbutter"] = 5,
        ["trailmix"] = 4,
        ["porridge"] = 6,
        ["broth"] = 7,
        ["honey"] = 6,
        ["poultice"] = 8,
        ["tonic"] = 9,
        ["dogbiscuit"] = 2,
        ["signalmirror"] = 12,
        ["pocketwatch"] = 10,
        ["silverspoon"] = 8,
        ["pipebomb"] = 14,
        ["nailgun"] = 22,
    };

    /// <summary>Returns the value of an item: a few set by hand, the rest from its kind and how rare it is (small stacks are rare).</summary>
    public static int Of(string id)
    {
        if (overrides.TryGetValue(id, out int set))
        {
            return set;
        }

        ItemDef def = ItemCatalog.Get(id);
        float rarity = 24f / Math.Max(1, def.MaxStack);
        float value = def.Kind switch
        {
            ItemKind.Weapon => 4f + (def.Damage * 0.35f) + (def.Durability * 0.04f),
            ItemKind.Medicine => 3f + (def.Heal / 6f) + (def.Stamina / 40f),
            ItemKind.Food => 1.5f + (def.Heal / 6f) + (def.Stamina / 40f),
            ItemKind.Tool => 14f,
            ItemKind.Gadget => 3f + (def.DamageReduction * 60f) + (rarity * 0.5f),
            _ => 1f + rarity,
        };
        return Math.Clamp((int)MathF.Round(value), Min, Max);
    }

    /// <summary>Returns the total value of some stacks.</summary>
    public static int Of(IEnumerable<TradeStack> stacks)
        => stacks.Sum(s => Of(s.Item) * s.Count);
}
