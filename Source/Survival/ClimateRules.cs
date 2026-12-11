namespace Markwardt.ZombieSurvival;

/// <summary>Everything around a survivor that decides which way their body temperature goes.</summary>
public readonly record struct ClimateInput
{
    /// <summary>Gets the brightness of the sun, from 0 at night to 1 at midday.</summary>
    public float Daylight { get; init; }

    /// <summary>Gets the weather over the city.</summary>
    public WorldEventKind Weather { get; init; }

    /// <summary>Gets the kind of place the survivor stands in.</summary>
    public ZoneKind Zone { get; init; }

    /// <summary>Gets the warmth of the worn clothes and of what the bag adds against the cold, as a share of the cold they keep out.</summary>
    public float Warmth { get; init; }

    /// <summary>Gets how hot the worn pieces are, as a share.</summary>
    public float Heavy { get; init; }

    /// <summary>Gets how much the worn and carried things cool, as a share.</summary>
    public float Cooling { get; init; }

    /// <summary>Gets how soaked the clothes are, from 0 to 100.</summary>
    public float Wetness { get; init; }

    /// <summary>Gets whether a fire burns close by.</summary>
    public bool ByFire { get; init; }

    /// <summary>Gets whether the survivor is running.</summary>
    public bool Sprinting { get; init; }
}

/// <summary>The pure rules of the cold and the heat. Temperature runs from -100 over 0, which is comfortable, to 100.</summary>
public static class ClimateRules
{
    /// <summary>The temperature the open street tends to in the dead of night.</summary>
    public static readonly float NightAir = -32f;

    /// <summary>The temperature the open street tends to at midday.</summary>
    public static readonly float DayAir = 8f;

    /// <summary>The share of the outdoor cold and heat that gets into a building.</summary>
    public static readonly float Indoors = 0.35f;

    /// <summary>The temperature under the city, whatever the weather does above.</summary>
    public static readonly float Underground = -18f;

    /// <summary>The most a fire warms.</summary>
    public static readonly float FireHeat = 60f;

    /// <summary>The temperature a fire brings a chilled body up to at most.</summary>
    public static readonly float FireComfort = 15f;

    /// <summary>The most of the cold that clothes, drinks and gear keep out together.</summary>
    public static readonly float MostWarmth = 0.75f;

    /// <summary>Returns what the weather adds to the air.</summary>
    public static float WeatherAir(WorldEventKind weather, float daylight)
        => weather switch
        {
            WorldEventKind.ColdSnap => -50f,
            WorldEventKind.Heatwave => 30f + (30f * daylight),
            WorldEventKind.Storm or WorldEventKind.Thunderstorm => -14f,
            WorldEventKind.Hail => -22f,
            WorldEventKind.Windstorm => -10f,
            WorldEventKind.BrightMoon => -8f,
            WorldEventKind.Fog => -6f,
            WorldEventKind.DustStorm => 8f,
            _ => 0f,
        };

    /// <summary>Returns the temperature a survivor's body drifts toward.</summary>
    public static float Target(ClimateInput input)
    {
        float outdoor = float.Lerp(NightAir, DayAir, input.Daylight) + WeatherAir(input.Weather, input.Daylight);
        float air = input.Zone switch
        {
            ZoneKind.Room => outdoor * Indoors,
            ZoneKind.Tunnel => Underground,
            ZoneKind.Roof => outdoor - 6f,
            _ => outdoor,
        };

        air -= Math.Clamp(input.Wetness, 0f, 100f) * 0.3f;
        if (air < 0f)
        {
            air *= 1f - Math.Clamp(input.Warmth, 0f, MostWarmth);
        }
        else
        {
            air += input.Heavy * 50f;
        }

        air -= input.Cooling * 50f * (air > 0f ? 1f : 0f);
        if (input.ByFire && air < FireComfort)
        {
            air = Math.Min(FireComfort, air + FireHeat);
        }

        if (input.Sprinting)
        {
            air += 8f;
        }

        return Math.Clamp(air, -100f, 100f);
    }
}
