namespace Markwardt.ZombieSurvival;

/// <summary>The time of day of the city and everything derived from it: outdoor light color, window light and which sky to show.</summary>
public sealed class DayCycle
{
    /// <summary>Gets the real seconds one full day takes.</summary>
    public static readonly float DayLength = 720f;

    /// <summary>Gets the hour a new game starts at.</summary>
    public static readonly float StartHour = 8f;

    private static readonly Color interiorDay = new(0.38f, 0.36f, 0.38f);

    private static readonly Color interiorNight = new(0.05f, 0.05f, 0.075f);

    // Each night hour has its own mood: purple blue dusk glow until about 21, a deep blue black at midnight and a grey blue pre dawn from 4.
    private static readonly (float Hour, Color Color)[] ambient =
    [
        (0f, new Color(0.085f, 0.115f, 0.27f)),
        (1.5f, new Color(0.075f, 0.105f, 0.25f)),
        (3.2f, new Color(0.085f, 0.12f, 0.25f)),
        (4.6f, new Color(0.17f, 0.2f, 0.33f)),
        (5.5f, new Color(0.3f, 0.33f, 0.45f)),
        (6.3f, new Color(0.78f, 0.6f, 0.6f)),
        (8f, new Color(1f, 0.94f, 0.86f)),
        (12f, new Color(1.08f, 1.08f, 1.04f)),
        (16.5f, new Color(1.02f, 0.96f, 0.86f)),
        (18.7f, new Color(0.95f, 0.6f, 0.45f)),
        (20.3f, new Color(0.34f, 0.27f, 0.46f)),
        (21.3f, new Color(0.2f, 0.18f, 0.39f)),
        (22.6f, new Color(0.13f, 0.14f, 0.31f)),
        (24f, new Color(0.085f, 0.115f, 0.27f)),
    ];

    private static readonly (float Hour, SkyPhase Phase)[] skies =
    [
        (0f, SkyPhase.Night),
        (4.5f, SkyPhase.Night),
        (6.3f, SkyPhase.Dawn),
        (9f, SkyPhase.Day),
        (16f, SkyPhase.Day),
        (18.7f, SkyPhase.Dusk),
        (21.5f, SkyPhase.Night),
        (24f, SkyPhase.Night),
    ];

    /// <summary>Gets the hour of the day from 0 up to 24.</summary>
    public float Hour { get; private set; } = StartHour;

    /// <summary>Gets how bright the sun makes it, from 0 at night to 1 at midday.</summary>
    public float Daylight => DaylightAt(Hour);

    /// <summary>Gets or sets how bright the moon is tonight, from 0 for a new moon to 1 for a full one; a half moon changes nothing.</summary>
    public float Moonlight { get; set; } = 0.5f;

    /// <summary>Gets the tint of the outdoor light now.</summary>
    public Color Ambient => AmbientAt(Hour, Moonlight);

    /// <summary>Gets how much light the outside sends in through windows, never fully zero because of the moon.</summary>
    public float OutsideLevel => 0.12f + (0.88f * Daylight);

    /// <summary>Gets the color of the light that comes in through windows.</summary>
    public Color WindowLight
    {
        get
        {
            Color color = Ambient;
            float peak = Math.Max(color.R, Math.Max(color.G, color.B));
            return new Color(color.R / peak, color.G / peak, color.B / peak);
        }
    }

    /// <summary>Gets the two skies to blend and how far toward the second one.</summary>
    public (SkyPhase From, SkyPhase To, float Blend) Sky => SkyAt(Hour);

    /// <summary>Sets the hour of the day.</summary>
    public void Set(float hour)
        => Hour = Wrap(hour);

    /// <summary>Moves the clock on by real seconds.</summary>
    public void Advance(float seconds)
        => Hour = Wrap(Hour + (seconds * 24f / DayLength));

    /// <summary>Returns the sun brightness at an hour.</summary>
    public static float DaylightAt(float hour)
        => Smooth(5.5f, 7.5f, Wrap(hour)) * (1f - Smooth(18f, 20f, Wrap(hour)));

    /// <summary>The ambient color in tunnels under the city, which no daylight reaches: a cold, dim blue that fires, wall lamps, the ways up and flashlights lift.</summary>
    public static readonly Color UndergroundAmbient = new(0.42f, 0.46f, 0.58f);

    /// <summary>The ambient color of the open street under the large moon of a bright moon night: a silver blue well above an ordinary night.</summary>
    public static readonly Color BrightMoonAmbient = new(0.5f, 0.6f, 0.86f);

    /// <summary>Returns the ambient color inside buildings at an hour, before any window or lamp adds light: a shaded gray by day and almost black at night.</summary>
    public static Color InteriorAmbientAt(float hour)
        => interiorNight.Lerp(interiorDay, DaylightAt(hour));

    /// <summary>Returns the light on open ground that nothing overshadows, such as the manor lawn: the ambient with a share of moonlight added at night, more under a fuller moon and less under heavy cloud.</summary>
    public static Color OpenGroundAmbient(Color ambient, float hour, float moonlight, float gloom = 0f)
        => ambient.Lerp(BrightMoonAmbient, (0.14f + (0.16f * moonlight)) * MoonWeight(hour) * Math.Clamp(1f - (gloom * 2f), 0f, 1f));

    /// <summary>Returns how bright the moon is for a phase of <see cref="GroundSky.MoonPhaseOfDay"/> (0 full, 4 new), from 0 to 1.</summary>
    public static float MoonlightOfPhase(int phase)
        => phase switch { 0 => 1f, 1 or 7 => 0.75f, 2 or 6 => 0.5f, 3 or 5 => 0.25f, _ => 0f };

    /// <summary>Returns how much the moon matters to the light at an hour, from 0 by day and at dusk to 1 in the deep of the night.</summary>
    public static float MoonWeight(float hour)
    {
        float h = Wrap(hour);
        return h >= 12f ? Smooth(20.5f, 22.5f, h) : 1f - Smooth(4f, 5.2f, h);
    }

    /// <summary>Returns the glow that lies along the horizon at an hour as a color whose alpha is its strength: a purple one while the dusk dies, a grey blue one before dawn and none otherwise.</summary>
    public static Color HorizonGlowAt(float hour)
    {
        float h = Wrap(hour);
        float dusk = Smooth(19.2f, 20.3f, h) * (1f - Smooth(21.2f, 22.8f, h));
        float dawn = Smooth(3.8f, 4.8f, h) * (1f - Smooth(5.4f, 6.4f, h));
        return dusk >= dawn
            ? new Color(0.46f, 0.24f, 0.58f, dusk * 0.34f)
            : new Color(0.36f, 0.44f, 0.58f, dawn * 0.3f);
    }

    /// <summary>Returns the outdoor light tint at an hour; at night a bright moon makes it a little brighter and bluer and a new moon darker.</summary>
    public static Color AmbientAt(float hour, float moonlight = 0.5f)
    {
        Color baseColor = BaseAmbientAt(hour);
        float k = (moonlight - 0.5f) * 0.44f * MoonWeight(hour);
        return new Color(baseColor.R * (1f + (k * 0.5f)), baseColor.G * (1f + (k * 0.8f)), baseColor.B * (1f + k), baseColor.A);
    }

    private static Color BaseAmbientAt(float hour)
    {
        float h = Wrap(hour);
        for (int i = 1; i < ambient.Length; i++)
        {
            if (h <= ambient[i].Hour)
            {
                float t = (h - ambient[i - 1].Hour) / (ambient[i].Hour - ambient[i - 1].Hour);
                return ambient[i - 1].Color.Lerp(ambient[i].Color, t);
            }
        }

        return ambient[^1].Color;
    }

    /// <summary>Returns the two skies to blend at an hour.</summary>
    public static (SkyPhase From, SkyPhase To, float Blend) SkyAt(float hour)
    {
        float h = Wrap(hour);
        for (int i = 1; i < skies.Length; i++)
        {
            if (h <= skies[i].Hour)
            {
                float t = (h - skies[i - 1].Hour) / (skies[i].Hour - skies[i - 1].Hour);
                return (skies[i - 1].Phase, skies[i].Phase, t * t * (3f - (2f * t)));
            }
        }

        return (SkyPhase.Night, SkyPhase.Night, 0f);
    }

    private static float Wrap(float hour)
        => ((hour % 24f) + 24f) % 24f;

    private static float Smooth(float from, float to, float value)
    {
        float t = Math.Clamp((value - from) / (to - from), 0f, 1f);
        return t * t * (3f - (2f * t));
    }
}
