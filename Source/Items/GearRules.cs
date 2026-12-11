namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of bag gear: pieces carried in the bag that change one thing about how the player copes. They are never worn and never stack with themselves.</summary>
public static class GearRules
{
    /// <summary>The share of search time the work gloves save.</summary>
    public static readonly float GlovesSearch = 0.1f;

    /// <summary>The share of step noise the boots take away.</summary>
    public static readonly float BootsNoise = 0.08f;

    /// <summary>The factor on the stamina of a cold snap that a thermos gives back: a quarter of the lost recovery.</summary>
    public static readonly float ThermosCold = 1.25f;

    /// <summary>The extra share of health hot food gives with a cooking pot in the bag.</summary>
    public static readonly float PotHeal = 0.2f;

    /// <summary>The share of weapon wear the whetstone saves.</summary>
    public static readonly float WhetstoneWear = 0.15f;

    /// <summary>Returns the multiplier on the time a search takes with the gear carried.</summary>
    public static float SearchTime(Func<string, int> have)
        => have("workgloves") > 0 ? 1f - GlovesSearch : 1f;

    /// <summary>Returns the multiplier on the noise of walking and running with the gear carried.</summary>
    public static float Noise(Func<string, int> have)
        => (have("boots") > 0 ? 1f - BootsNoise : 1f) * (have("feltsocks") > 0 ? 1f - ItemCatalogNinth.SocksNoise : 1f);

    /// <summary>Returns the factor on the stamina penalty of a weather that gear softens, on top of the weather's own multiplier: the rain poncho takes the wet out of a thunderstorm, the winter coat gives back half of a cold snap and the canteen half of a heatwave. It is one for any other weather.</summary>
    public static float WeatherRelief(WorldEventKind kind, Func<string, int> have)
        => kind switch
        {
            WorldEventKind.Thunderstorm when have("poncho") > 0 || have("umbrella") > 0 => 1f / WorldEventPlan.StaminaMultiplier(kind),
            WorldEventKind.ColdSnap when have("wintercoat") > 0 => 1.5f * (have("thermos") > 0 ? ThermosCold : 1f) * Warmers(have),
            WorldEventKind.ColdSnap when have("thermos") > 0 => ThermosCold * Warmers(have),
            WorldEventKind.ColdSnap when have("handwarmers") > 0 => Warmers(have),
            WorldEventKind.Heatwave when have("canteen") > 0 => 0.85f / WorldEventPlan.StaminaMultiplier(kind),
            _ => 1f,
        };

    private static float Warmers(Func<string, int> have)
        => have("handwarmers") > 0 ? ItemCatalogNinth.WarmersCold : 1f;

    /// <summary>The share of gas and poison a cloth over the face keeps out.</summary>
    public static readonly float ClothGas = 0.2f;

    /// <summary>The share of fire a fire coat keeps out.</summary>
    public static readonly float CoatFire = 0.5f;

    /// <summary>Returns the share of gas, fire and poison damage the worn pieces stop: half with a mask or suit, against fire alone half with a fire coat, and against gas alone a fifth with a bandana or balaclava.</summary>
    public static float GasProtection(IEnumerable<string?> worn, bool gas = false, bool fire = false)
    {
        List<string?> pieces = worn.ToList();
        return pieces.Any(id => id is "gasmask" or "hazmat") ? 0.5f : fire && pieces.Contains("firecoat") ? CoatFire : gas && pieces.Any(id => id is "bandana" or "balaclava") ? ClothGas : 0f;
    }

    private static readonly string[] herbBrews = ["willowtea", "chamomile", "ginsengtea", "feverbrew", "poppytea", "nettletea", "elderberrycordial"];

    /// <summary>Returns whether an item counts as a remedy: a medicine, or a tea or cordial brewed from herbs.</summary>
    public static bool IsRemedy(string item)
        => ItemCatalog.Exists(item) && (ItemCatalog.Get(item).Kind == ItemKind.Medicine || Array.IndexOf(herbBrews, item) >= 0);

    /// <summary>Returns the multiplier on the health a food gives: hot food heals a fifth more with a cooking pot carried.</summary>
    public static float FoodHeal(string food, Func<string, int> have, bool shelf = false)
        => ProjectGoods.MedicineHeal(shelf && ItemCatalog.Get(food).Kind == ItemKind.Medicine) * (IsHot(food) ? (have("cookpot") > 0 ? 1f + PotHeal : 1f) * (have("campstove") > 0 ? 1f + ItemCatalogNinth.StoveHeal : 1f) : 1f) * (have("medbag") > 0 && ItemCatalog.Get(food).Kind == ItemKind.Medicine ? ItemCatalogSixth.MedbagHeal : 1f);

    /// <summary>Returns whether a food or drink is served hot, which the cooking pot and the cold weather care about.</summary>
    public static bool IsHot(string food)
        => Array.IndexOf(ItemCatalogField.HotFood, food) >= 0 || Array.IndexOf(ItemCatalogFourth.HotFood, food) >= 0 || Array.IndexOf(ItemCatalogSixth.HotFood, food) >= 0 || Array.IndexOf(ItemCatalogSeventh.HotFood, food) >= 0 || Array.IndexOf(ItemCatalogNinth.HotFood, food) >= 0 || Array.IndexOf(ItemCatalogHarvest.HotFood, food) >= 0 || Array.IndexOf(ItemCatalogCooking.HotFood, food) >= 0;

    /// <summary>The extra chance that crafting keeps its materials while a tool roll is carried.</summary>
    public static readonly float ToolRollSave = 0.05f;

    /// <summary>Returns the extra chance that a craft keeps its materials from the gear carried.</summary>
    public static float CraftSave(Func<string, int> have)
        => (have("toolroll") > 0 ? ToolRollSave : 0f) + (have("recipecards") > 0 ? ItemCatalogNinth.CardsSave : 0f);

    /// <summary>Returns the chance that a blow does not wear the weapon: the whetstone saves a share of the wear.</summary>
    public static float WearSaved(Func<string, int> have)
        => (have("whetstone") > 0 ? WhetstoneWear : 0f) + (have("gripwrap") > 0 ? ItemCatalogNinth.WrapWear : 0f);

    /// <summary>Returns whether an item is bag gear.</summary>
    public static bool IsGear(string id)
        => Array.IndexOf(ItemCatalogExpanded.GearIds, id) >= 0 || Array.IndexOf(ItemCatalogField.GearIds, id) >= 0 || Array.IndexOf(ItemCatalogSixth.GearIds, id) >= 0 || Array.IndexOf(ItemCatalogNinth.GearIds, id) >= 0;

    /// <summary>The item id of the plain flashlight.</summary>
    public static readonly string Flashlight = "flashlight";

    /// <summary>The item id of the lamp with the strong lens.</summary>
    public static readonly string TacticalLamp = "tacflashlight";

    /// <summary>Returns the slot of the lamp the flashlight key works, or minus one with none: one with charge left comes before a flat one, and a tactical lamp before a plain one.</summary>
    public static int LampSlot(IReadOnlyList<ItemStack?> slots)
    {
        int best = -1;
        int bestRank = -1;
        for (int i = 0; i < slots.Count; i++)
        {
            ItemStack? stack = slots[i];
            if (stack == null || (stack.Id != Flashlight && stack.Id != TacticalLamp))
            {
                continue;
            }

            int rank = (stack.Durability > 0 ? 2 : 0) + (stack.Id == TacticalLamp ? 1 : 0);
            if (rank > bestRank)
            {
                best = i;
                bestRank = rank;
            }
        }

        return best;
    }

}
