namespace Markwardt.ZombieSurvival;

/// <summary>The time of day of the city and everything derived from it: outdoor light color, window light and which sky to show.</summary>
public sealed class DayCycle
{
    /// <summary>Gets the real seconds one full day takes.</summary>
    public static readonly float DayLength = 720f;

    /// <summary>Gets the hour a new game starts at.</summary>
    public static readonly float StartHour = 8f;

    private static readonly Color interiorDay = new(0.17f, 0.16f, 0.21f);

    private static readonly Color interiorNight = new(0.05f, 0.05f, 0.075f);

    private static readonly (float Hour, Color Color)[] ambient =
    [
        (0f, new Color(0.11f, 0.14f, 0.3f)),
        (5f, new Color(0.12f, 0.15f, 0.32f)),
        (6.3f, new Color(0.78f, 0.6f, 0.6f)),
        (8f, new Color(1f, 0.94f, 0.86f)),
        (12f, new Color(1.08f, 1.08f, 1.04f)),
        (16.5f, new Color(1.02f, 0.96f, 0.86f)),
        (18.7f, new Color(0.95f, 0.6f, 0.45f)),
        (20.3f, new Color(0.3f, 0.28f, 0.44f)),
        (22f, new Color(0.11f, 0.14f, 0.3f)),
        (24f, new Color(0.11f, 0.14f, 0.3f)),
    ];

    private static readonly (float Hour, SkyPhase Phase)[] skies =
    [
        (0f, SkyPhase.Night),
        (4.5f, SkyPhase.Night),
        (6.3f, SkyPhase.Dawn),
        (9f, SkyPhase.Day),
        (16f, SkyPhase.Day),
        (18.7f, SkyPhase.Dusk),
        (21f, SkyPhase.Night),
        (24f, SkyPhase.Night),
    ];

    /// <summary>Gets the hour of the day from 0 up to 24.</summary>
    public float Hour { get; private set; } = StartHour;

    /// <summary>Gets how bright the sun makes it, from 0 at night to 1 at midday.</summary>
    public float Daylight => DaylightAt(Hour);

    /// <summary>Gets the tint of the outdoor light now.</summary>
    public Color Ambient => AmbientAt(Hour);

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

    /// <summary>The ambient color in tunnels under the city, which no daylight reaches: a cold, dim blue that only fires and flashlights lift.</summary>
    public static readonly Color UndergroundAmbient = new(0.3f, 0.33f, 0.43f);

    /// <summary>Returns the ambient color inside buildings at an hour, before any window or lamp adds light: dim by day and almost black at night.</summary>
    public static Color InteriorAmbientAt(float hour)
        => interiorNight.Lerp(interiorDay, DaylightAt(hour));

    /// <summary>Returns the outdoor light tint at an hour.</summary>
    public static Color AmbientAt(float hour)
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
