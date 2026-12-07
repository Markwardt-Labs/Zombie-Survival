namespace Markwardt.ZombieSurvival;

/// <summary>The pure numbers of infection and water sickness.</summary>
public static class IllnessRules
{
    /// <summary>The share of zombie hits that infect the player.</summary>
    public static readonly float InfectChance = 0.12f;

    /// <summary>The share of hits that infect when the zombie is a bloater or a drowned one.</summary>
    public static readonly float FoulInfectChance = 0.3f;

    /// <summary>The share of ticks in a cloud of gas or poison that infect the player.</summary>
    public static readonly float GasInfectChance = 0.06f;

    /// <summary>The seconds between two points of health an infection takes.</summary>
    public static readonly float DrainInterval = 4f;

    /// <summary>The health below which an infection never takes the player.</summary>
    public static readonly float HealthFloor = 10f;

    /// <summary>The seconds that dirty water makes the player sick.</summary>
    public static readonly float SickSeconds = 60f;

    /// <summary>The share of drinks of dirty water that make the player sick.</summary>
    public static readonly float DirtyWaterChance = 0.35f;

    /// <summary>The share of survivors that miss a meal when the base has no safe water.</summary>
    public static readonly float MealSickChance = 0.2f;

    /// <summary>Returns the odds that a hit by a zombie of a kind infects.</summary>
    public static float InfectionChance(ZombieKind kind)
        => kind is ZombieKind.Bloater or ZombieKind.Drowned ? FoulInfectChance : InfectChance;

    /// <summary>Returns whether an item cures an infection: antiseptic, medkits and antibiotics.</summary>
    public static bool Cures(string item)
        => item is "antiseptic" or "medkit" or "antibiotics";

    /// <summary>Returns the odds that drinking an item makes the player sick: dirty water and soda unless the base has safe water, and never the clean kinds.</summary>
    public static float SicknessChance(string item, bool safeWater)
        => (item is "water" or "soda") && !safeWater ? DirtyWaterChance : 0f;

    /// <summary>Returns whether the base has safe water: the Water source is connected and the purifier is built.</summary>
    public static bool SafeWater(bool waterConnected, bool purifier)
        => waterConnected && purifier;

    /// <summary>Returns the odds that a survivor of the base misses a meal for lack of safe water.</summary>
    public static float MealChance(bool safeWater)
        => safeWater ? 0f : MealSickChance;

    /// <summary>Returns the factor on stamina recovery: an infection slows it by 40 percent and sickness by 20.</summary>
    public static float StaminaFactor(bool infected, bool sick)
        => (infected ? 0.6f : 1f) * (sick ? 0.8f : 1f);

    /// <summary>Returns the factor on walking speed: sickness slows by 15 percent.</summary>
    public static float SpeedFactor(bool sick)
        => sick ? 0.85f : 1f;

    /// <summary>Returns the factor on what food and medicine heal: half while sick.</summary>
    public static float HealFactor(bool sick)
        => sick ? 0.5f : 1f;
}
