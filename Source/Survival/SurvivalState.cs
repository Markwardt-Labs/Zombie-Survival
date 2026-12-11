namespace Markwardt.ZombieSurvival;

/// <summary>What a survivor is doing and where, for one step of their needs.</summary>
public readonly record struct SurvivalStep
{
    /// <summary>Gets the temperature the body drifts toward, see <see cref="ClimateRules.Target"/>.</summary>
    public float Air { get; init; }

    /// <summary>Gets how fast the rain soaks the clothes, in points a second; zero out of the rain or with rain gear.</summary>
    public float Soak { get; init; }

    /// <summary>Gets how fast the clothes dry, in points a second.</summary>
    public float Dry { get; init; }

    /// <summary>Gets whether the survivor stands in water.</summary>
    public bool Wading { get; init; }

    /// <summary>Gets whether a fire burns close by.</summary>
    public bool ByFire { get; init; }

    public bool Moving { get; init; }

    public bool Sprinting { get; init; }

    /// <summary>Gets whether the survivor sits resting.</summary>
    public bool Sitting { get; init; }

    public bool Night { get; init; }

    /// <summary>Gets whether a medic looks after the survivor.</summary>
    public bool Tended { get; init; }
}

/// <summary>The needs of the local player: food, water, rest, body temperature, wet clothes, fever and festering wounds. It belongs to the machine of the player.</summary>
public sealed class SurvivalState
{
    private float chill;

    /// <summary>Gets how fed the survivor is, from 0 to 100.</summary>
    public float Food { get; private set; } = 100f;

    /// <summary>Gets how watered the survivor is, from 0 to 100.</summary>
    public float Water { get; private set; } = 100f;

    /// <summary>Gets how rested the survivor is, from 0 to 100.</summary>
    public float Rest { get; private set; } = 100f;

    /// <summary>Gets the body temperature from -100 over 0, comfortable, to 100.</summary>
    public float Temperature { get; private set; }

    /// <summary>Gets how soaked the clothes are, from 0 to 100.</summary>
    public float Wetness { get; private set; }

    /// <summary>Gets the seconds of fever left.</summary>
    public float FeverLeft { get; private set; }

    /// <summary>Gets the seconds a festering wound has left.</summary>
    public float FesterLeft { get; private set; }

    /// <summary>Gets what the body is telling the survivor now.</summary>
    public SurvivalSigns Signs
    {
        get
        {
            SurvivalSigns signs = SurvivalSigns.None;
            signs |= Food <= SurvivalRules.HungryAt ? SurvivalSigns.Hungry : SurvivalSigns.None;
            signs |= Food <= SurvivalRules.EmptyAt ? SurvivalSigns.Starving : SurvivalSigns.None;
            signs |= Water <= SurvivalRules.ThirstyAt ? SurvivalSigns.Thirsty : SurvivalSigns.None;
            signs |= Water <= SurvivalRules.EmptyAt ? SurvivalSigns.Parched : SurvivalSigns.None;
            signs |= Rest <= SurvivalRules.TiredAt ? SurvivalSigns.Tired : SurvivalSigns.None;
            signs |= Rest <= SurvivalRules.EmptyAt ? SurvivalSigns.Exhausted : SurvivalSigns.None;
            signs |= Temperature <= SurvivalRules.ColdAt ? SurvivalSigns.Cold : SurvivalSigns.None;
            signs |= Temperature <= SurvivalRules.FreezingAt ? SurvivalSigns.Freezing : SurvivalSigns.None;
            signs |= Temperature >= SurvivalRules.HotAt ? SurvivalSigns.Hot : SurvivalSigns.None;
            signs |= Temperature >= SurvivalRules.OverheatingAt ? SurvivalSigns.Overheating : SurvivalSigns.None;
            signs |= Wetness >= SurvivalRules.WetAt ? SurvivalSigns.Wet : SurvivalSigns.None;
            signs |= FeverLeft > 0f ? SurvivalSigns.Fever : SurvivalSigns.None;
            signs |= FesterLeft > 0f ? SurvivalSigns.Festering : SurvivalSigns.None;
            return signs;
        }
    }

    /// <summary>Gets whether every need is well met.</summary>
    public bool Thriving => Food > 70f && Water > 70f && Rest > 50f && (Signs & ~SurvivalSigns.Wet) == SurvivalSigns.None;

    /// <summary>Returns the health lost a second to starving, thirst, the weather and a bad wound.</summary>
    public float HealthDrain
        => (Food <= 0f ? 0.35f : 0f) + (Water <= 0f ? 0.6f : 0f) + (MathF.Abs(Temperature) >= SurvivalRules.HarmfulAt ? 0.5f : 0f) + (FesterLeft > 0f ? 0.15f : 0f);

    /// <summary>Passes time. The harshness of the difficulty speeds up the needs and the chill.</summary>
    public void Tick(float seconds, SurvivalStep step, float harshness = 1f)
    {
        float effort = step.Sprinting ? 1.5f : step.Sitting ? 0.7f : step.Moving ? 1.2f : 1f;
        float food = effort * (Temperature <= SurvivalRules.FreezingAt ? 1.6f : Temperature <= SurvivalRules.ColdAt ? 1.3f : 1f);
        float water = (step.Sprinting ? 1.8f : effort) * (Temperature >= SurvivalRules.OverheatingAt ? 2f : Temperature >= SurvivalRules.HotAt ? 1.5f : 1f) * (FeverLeft > 0f ? 1.5f : 1f);
        float rest = effort * (step.Night ? 1.3f : 1f);
        Food = Clamp(Food - (100f / SurvivalRules.FoodSeconds * food * harshness * seconds));
        Water = Clamp(Water - (100f / SurvivalRules.WaterSeconds * water * harshness * seconds));
        Rest = Clamp(step.Sitting && step.ByFire ? Rest + (SurvivalRules.SittingRest * seconds) : Rest - (100f / SurvivalRules.RestSeconds * rest * harshness * seconds));

        Wetness = Clamp(step.Soak > 0f ? Wetness + (step.Soak * seconds) : Wetness - (step.Dry * seconds));
        if (step.Wading)
        {
            Wetness = Math.Max(Wetness, 70f);
        }

        // Warming up and cooling off toward comfort is quicker than drifting away from it, and a fire is quickest.
        float pace = MathF.Abs(step.Air) < MathF.Abs(Temperature) ? step.ByFire ? 10f : 20f : 60f;
        Temperature += (step.Air - Temperature) * (1f - MathF.Exp(-seconds / pace));

        if (Temperature <= SurvivalRules.FreezingAt)
        {
            chill += seconds * harshness;
        }
        else if (Temperature <= SurvivalRules.ColdAt && Wetness >= SurvivalRules.WetAt)
        {
            chill += seconds * harshness * 0.5f;
        }
        else
        {
            chill = Math.Max(0f, chill - seconds);
        }

        if (chill >= SurvivalRules.ChillSeconds && FeverLeft <= 0f)
        {
            FeverLeft = SurvivalRules.FeverSeconds;
            chill = 0f;
        }

        // Warmth and quiet sweat a fever out sooner, and a medic cleans a bad wound.
        FeverLeft = Math.Max(0f, FeverLeft - (seconds * (step.Sitting && step.ByFire ? 3f : 1f)));
        FesterLeft = Math.Max(0f, FesterLeft - (seconds * (step.Tended ? 5f : 1f)));
    }

    /// <summary>Eats, drinks or takes something. Something hot warms a chilled body and a drink cools an overheated one.</summary>
    public void Consume(Nutrition value, bool hot = false)
    {
        if (hot && Temperature < 0f)
        {
            Temperature = Math.Min(0f, Temperature + SurvivalRules.HotMealWarmth);
        }
        else if (!hot && value.Water > 0f && Temperature > 0f)
        {
            Temperature = Math.Max(0f, Temperature - SurvivalRules.DrinkCooling);
        }

        Food = Clamp(Food + value.Food);
        Water = Clamp(Water + value.Water);
        Rest = Clamp(Rest + value.Rest);
    }

    /// <summary>Returns whether any need an item serves has room for it, so eating it is not a waste.</summary>
    public bool Wants(Nutrition value)
        => (value.Food > 0f && Food < 90f) || (value.Water > 0f && Water < 90f) || (value.Rest > 0f && Rest < 90f);

    /// <summary>Breaks a fever and cleans a festering wound when the item does so. Returns whether it helped.</summary>
    public bool Treat(string item)
    {
        bool helped = Treats(item);
        FeverLeft = SurvivalRules.BreaksFever(item) ? 0f : FeverLeft;
        FesterLeft = SurvivalRules.CleansWound(item) ? 0f : FesterLeft;
        return helped;
    }

    /// <summary>Returns whether an item would help against an ailment the survivor has now.</summary>
    public bool Treats(string item)
        => (FeverLeft > 0f && SurvivalRules.BreaksFever(item)) || (FesterLeft > 0f && SurvivalRules.CleansWound(item));

    /// <summary>Turns a wound bad.</summary>
    public void Fester()
        => FesterLeft = SurvivalRules.FesterSeconds;

    /// <summary>Sits at a good stove: dry, and warm again if chilled.</summary>
    public void WarmThrough()
    {
        Wetness = 0f;
        Temperature = Math.Max(Temperature, 0f);
        chill = 0f;
    }

    /// <summary>Sleeps in a safe bed: fully rested, dry and warm, and any fever is half over.</summary>
    public void Sleep()
    {
        Rest = 100f;
        Wetness = 0f;
        Temperature = 0f;
        FeverLeft /= 2f;
        chill = 0f;
    }

    /// <summary>Naps on a bedroll: some rest, dry, and not quite as cold.</summary>
    public void Nap()
    {
        Rest = Clamp(Rest + SurvivalRules.BedrollRest);
        Wetness = 0f;
        Temperature = Math.Clamp(Temperature, SurvivalRules.ColdAt / 2f, SurvivalRules.HotAt / 2f);
        chill = 0f;
    }

    /// <summary>Resets the body after death: nothing that was killing the survivor comes back with them.</summary>
    public void Revive()
    {
        Food = Math.Max(Food, 60f);
        Water = Math.Max(Water, 60f);
        Rest = Math.Max(Rest, 80f);
        Temperature = 0f;
        Wetness = 0f;
        FeverLeft = 0f;
        FesterLeft = 0f;
        chill = 0f;
    }

    /// <summary>Returns the state as it is stored.</summary>
    public SurvivalData ToData()
        => new() { Food = Food, Water = Water, Rest = Rest, Temperature = Temperature, Wetness = Wetness, Fever = FeverLeft, Fester = FesterLeft };

    /// <summary>Sets the state from a save; none loads a fed and rested survivor.</summary>
    public void Load(SurvivalData? data)
    {
        data ??= new SurvivalData();
        Food = Clamp(data.Food);
        Water = Clamp(data.Water);
        Rest = Clamp(data.Rest);
        Temperature = Math.Clamp(data.Temperature, -100f, 100f);
        Wetness = Clamp(data.Wetness);
        FeverLeft = Math.Max(0f, data.Fever);
        FesterLeft = Math.Max(0f, data.Fester);
        chill = 0f;
    }

    private static float Clamp(float value)
        => Math.Clamp(value, 0f, 100f);
}
