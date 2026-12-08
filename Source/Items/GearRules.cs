namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of bag gear: pieces carried in the bag that change one thing about how the player copes. They are never worn and never stack with themselves.</summary>
public static class GearRules
{
    /// <summary>The share of search time the work gloves save.</summary>
    public static readonly float GlovesSearch = 0.1f;

    /// <summary>The share of step noise the boots take away.</summary>
    public static readonly float BootsNoise = 0.08f;

    /// <summary>Returns the multiplier on the time a search takes with the gear carried.</summary>
    public static float SearchTime(Func<string, int> have)
        => have("workgloves") > 0 ? 1f - GlovesSearch : 1f;

    /// <summary>Returns the multiplier on the noise of walking and running with the gear carried.</summary>
    public static float Noise(Func<string, int> have)
        => have("boots") > 0 ? 1f - BootsNoise : 1f;

    /// <summary>Returns the factor on the stamina penalty of a weather that gear softens, on top of the weather's own multiplier: the rain poncho takes the wet out of a thunderstorm, the winter coat gives back half of a cold snap and the canteen half of a heatwave. It is one for any other weather.</summary>
    public static float WeatherRelief(WorldEventKind kind, Func<string, int> have)
        => kind switch
        {
            WorldEventKind.Thunderstorm when have("poncho") > 0 => 1f / WorldEventPlan.StaminaMultiplier(kind),
            WorldEventKind.ColdSnap when have("wintercoat") > 0 => 1.5f,
            WorldEventKind.Heatwave when have("canteen") > 0 => 0.85f / WorldEventPlan.StaminaMultiplier(kind),
            _ => 1f,
        };

    /// <summary>Returns the share of gas, fire and poison damage a worn mask or suit stops: half with either, from the worn pieces.</summary>
    public static float GasProtection(IEnumerable<string?> worn)
        => worn.Any(id => id is "gasmask" or "hazmat") ? 0.5f : 0f;

    /// <summary>Returns whether an item is bag gear.</summary>
    public static bool IsGear(string id)
        => Array.IndexOf(ItemCatalogExpanded.GearIds, id) >= 0;
}
