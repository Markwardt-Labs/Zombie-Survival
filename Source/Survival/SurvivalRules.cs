namespace Markwardt.ZombieSurvival;

/// <summary>The pure numbers of hunger, thirst, tiredness, cold, heat, fever and festering wounds. Needs run from 100 (met) down to 0.</summary>
public static class SurvivalRules
{
    /// <summary>The seconds of play that take a full stomach to nothing.</summary>
    public static readonly float FoodSeconds = 2100f;

    /// <summary>The seconds of play that take a watered body to nothing.</summary>
    public static readonly float WaterSeconds = 1500f;

    /// <summary>The seconds of play that take a rested body to nothing.</summary>
    public static readonly float RestSeconds = 2880f;

    /// <summary>Food at or below this is hunger.</summary>
    public static readonly float HungryAt = 35f;

    /// <summary>Water at or below this is thirst.</summary>
    public static readonly float ThirstyAt = 35f;

    /// <summary>Rest at or below this is tiredness.</summary>
    public static readonly float TiredAt = 25f;

    /// <summary>Food or water at or below this is starving or parched.</summary>
    public static readonly float EmptyAt = 5f;

    /// <summary>A temperature at or below this is cold.</summary>
    public static readonly float ColdAt = -40f;

    /// <summary>A temperature at or below this is freezing.</summary>
    public static readonly float FreezingAt = -70f;

    /// <summary>A temperature at or above this is hot.</summary>
    public static readonly float HotAt = 40f;

    /// <summary>A temperature at or above this is overheating.</summary>
    public static readonly float OverheatingAt = 70f;

    /// <summary>A temperature this far from comfortable costs health.</summary>
    public static readonly float HarmfulAt = 85f;

    /// <summary>Wetness at or above this shows and lets the cold in.</summary>
    public static readonly float WetAt = 30f;

    /// <summary>The seconds of freezing, or twice as many of being wet and cold, that bring on a fever.</summary>
    public static readonly float ChillSeconds = 45f;

    /// <summary>The seconds a fever lasts untreated.</summary>
    public static readonly float FeverSeconds = 240f;

    /// <summary>The seconds a festering wound lasts untreated.</summary>
    public static readonly float FesterSeconds = 300f;

    /// <summary>The share of wounds left to bleed out by themselves that fester.</summary>
    public static readonly float FesterChance = 0.35f;

    /// <summary>The factor on stamina recovery of a fed, watered, rested and comfortable survivor.</summary>
    public static readonly float ThrivingStamina = 1.1f;

    /// <summary>The least factor on stamina recovery all needs together leave.</summary>
    public static readonly float LeastStamina = 0.4f;

    /// <summary>The least factor on walking speed all needs together leave.</summary>
    public static readonly float LeastSpeed = 0.85f;

    /// <summary>The temperature a hot meal or drink gives back to a chilled body.</summary>
    public static readonly float HotMealWarmth = 20f;

    /// <summary>The temperature a drink takes off an overheated body.</summary>
    public static readonly float DrinkCooling = 10f;

    /// <summary>The rest a bedroll gives back; a bed gives back all of it.</summary>
    public static readonly float BedrollRest = 60f;

    /// <summary>The rest a second of sitting by a fire gives back.</summary>
    public static readonly float SittingRest = 0.5f;

    /// <summary>Returns the factor on how fast needs run down and sickness takes hold at a difficulty.</summary>
    public static float Harshness(DifficultyLevel level)
        => level switch
        {
            DifficultyLevel.Easy => 0.6f,
            DifficultyLevel.Hard => 1.3f,
            DifficultyLevel.Nightmare => 1.6f,
            _ => 1f,
        };

    /// <summary>Returns the share of full health below which hunger, thirst, weather and wounds stop hurting. Only on Nightmare can they kill.</summary>
    public static float HealthFloor(DifficultyLevel level)
        => level switch
        {
            DifficultyLevel.Easy => 0.35f,
            DifficultyLevel.Hard => 0.1f,
            DifficultyLevel.Nightmare => 0f,
            _ => 0.2f,
        };

    /// <summary>Returns the factor on stamina recovery of the signs. A weather that already docks breath, a cold snap or a heat wave, is not charged a second time for the temperature.</summary>
    public static float StaminaFactor(SurvivalSigns signs, bool weatherDocks = false)
    {
        float factor = 1f;
        factor *= signs.HasFlag(SurvivalSigns.Starving) ? 0.7f : signs.HasFlag(SurvivalSigns.Hungry) ? 0.9f : 1f;
        factor *= signs.HasFlag(SurvivalSigns.Parched) ? 0.65f : signs.HasFlag(SurvivalSigns.Thirsty) ? 0.85f : 1f;
        factor *= signs.HasFlag(SurvivalSigns.Exhausted) ? 0.7f : signs.HasFlag(SurvivalSigns.Tired) ? 0.85f : 1f;
        if (!weatherDocks)
        {
            factor *= signs.HasFlag(SurvivalSigns.Freezing) || signs.HasFlag(SurvivalSigns.Overheating) ? 0.75f : signs.HasFlag(SurvivalSigns.Cold) || signs.HasFlag(SurvivalSigns.Hot) ? 0.9f : 1f;
        }

        factor *= signs.HasFlag(SurvivalSigns.Fever) ? 0.75f : 1f;
        factor *= signs.HasFlag(SurvivalSigns.Festering) ? 0.85f : 1f;
        return Math.Max(LeastStamina, factor);
    }

    /// <summary>Returns the factor on walking speed of the signs.</summary>
    public static float SpeedFactor(SurvivalSigns signs)
    {
        float factor = 1f;
        factor *= signs.HasFlag(SurvivalSigns.Exhausted) ? 0.93f : 1f;
        factor *= signs.HasFlag(SurvivalSigns.Parched) ? 0.95f : 1f;
        factor *= signs.HasFlag(SurvivalSigns.Freezing) ? 0.93f : 1f;
        factor *= signs.HasFlag(SurvivalSigns.Fever) ? 0.95f : 1f;
        return Math.Max(LeastSpeed, factor);
    }

    /// <summary>Returns whether an item breaks a fever.</summary>
    public static bool BreaksFever(string item)
        => item is "feverbrew" or "antibiotics" or "medkit" or "willowtea" or "chickensoup" or "elderberrycordial" or "aspirin" or "ibuprofen" or "tonic";

    /// <summary>Returns whether an item cleans a festering wound.</summary>
    public static bool CleansWound(string item)
        => item is "antiseptic" or "antibiotics" or "medkit" or "iodine" or "herbalsalve" or "ointment" or "yarrowpoultice" or "aloegel" or "resinbalm" or "honey";
}
