namespace Markwardt.ZombieSurvival;

/// <summary>The pure numbers of water sickness. Survivors are immune to the zombie plague: a hit never infects them and nobody turns into a zombie.</summary>
public static class IllnessRules
{
    /// <summary>The seconds that dirty water makes the player sick.</summary>
    public static readonly float SickSeconds = 60f;

    /// <summary>The share of drinks of dirty water that make the player sick.</summary>
    public static readonly float DirtyWaterChance = 0.35f;

    /// <summary>The share of dented cans that make the player sick.</summary>
    public static readonly float DentedCanChance = 0.3f;

    /// <summary>The share of moonshine that makes the player sick.</summary>
    public static readonly float MoonshineChance = 0.12f;

    /// <summary>The share of survivors that miss a meal when the base has no safe water.</summary>
    public static readonly float MealSickChance = 0.2f;

    /// <summary>Returns whether an item cures sickness: antiseptic, medkits and antibiotics.</summary>
    public static bool Cures(string item)
        => item is "antiseptic" or "medkit" or "antibiotics" or "herbalsalve" or "tonic" or "gingertea" or "iodine" or "chickensoup" or "elderberrycordial" or "charcoaltabs" or "farmersoup" or "feverbrew" or "nettletea";

    /// <summary>Returns the odds that drinking an item makes the player sick: dirty water and soda unless the base has safe water, and never the clean kinds.</summary>
    public static float SicknessChance(string item, bool safeWater)
        => (item is "water" or "soda") && !safeWater ? DirtyWaterChance : item == "dentedcan" ? DentedCanChance : item == "moonshine" ? MoonshineChance : FoodRules.RawSickChance(item);

    /// <summary>Returns whether the base has safe water: the Water source is connected and the purifier is built.</summary>
    public static bool SafeWater(bool waterConnected, bool purifier)
        => waterConnected && purifier;

    /// <summary>Returns the odds that a survivor of the base misses a meal for lack of safe water.</summary>
    public static float MealChance(bool safeWater)
        => safeWater ? 0f : MealSickChance;

    /// <summary>Returns the factor on stamina recovery: sickness slows it by 20 percent.</summary>
    public static float StaminaFactor(bool sick)
        => sick ? 0.8f : 1f;

    /// <summary>Returns the factor on walking speed: sickness slows by 15 percent.</summary>
    public static float SpeedFactor(bool sick)
        => sick ? 0.85f : 1f;

    /// <summary>Returns the factor on what food and medicine heal: half while sick.</summary>
    public static float HealFactor(bool sick)
        => sick ? 0.5f : 1f;
}
