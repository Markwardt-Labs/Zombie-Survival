namespace Markwardt.ZombieSurvival;

/// <summary>The faint night lift of figures: people, zombies and dogs are tinted a little brighter than the scene at night, so the player and what is near stay readable while streets and rooms keep their darkness. It is a color that multiplies the figure on top of the scene ambient.</summary>
public static class FigureLift
{
    /// <summary>The share of the lift kept indoors, where darkness is part of the danger and the flashlight does the work.</summary>
    public static readonly float IndoorShare = 0.5f;

    /// <summary>The most a channel is multiplied.</summary>
    public static readonly float MostLift = 3.2f;

    private static readonly Color rim = new(0.19f, 0.2f, 0.25f);

    /// <summary>Gets the lift now applied to figures (white when nothing is lifted).</summary>
    public static Color Current { get; private set; } = Colors.White;

    private static Color lift = Colors.White;

    private static Color wetShade = Colors.White;

    /// <summary>Returns the multiplier of a figure under a scene ambient: white in daylight, and at night enough to bring the figure up by a faint cool rim of light.</summary>
    public static Color For(Color ambient, bool indoors)
    {
        float brightness = ((ambient.R * 0.3f) + (ambient.G * 0.55f) + (ambient.B * 0.15f));
        float night = Math.Clamp(1f - (brightness / 0.5f), 0f, 1f) * (indoors ? IndoorShare : 1f);
        if (night <= 0f)
        {
            return Colors.White;
        }

        return new Color(Channel(ambient.R, rim.R, night), Channel(ambient.G, rim.G, night), Channel(ambient.B, rim.B, night));
    }

    /// <summary>Sets the lift figures use, from the scene ambient.</summary>
    public static void Update(Color ambient, bool indoors)
    {
        lift = For(ambient, indoors);
        Current = lift * wetShade;
    }

    /// <summary>Sets how wet the street is, so figures in the rain darken a little and dry out with the ground.</summary>
    public static void SetWet(float wetness, float daylight)
    {
        wetShade = WeatherRules.WetShade(wetness, daylight);
        Current = lift * wetShade;
    }

    /// <summary>Puts the lift back to white, such as when the world is left.</summary>
    public static void Reset()
    {
        lift = Colors.White;
        wetShade = Colors.White;
        Current = Colors.White;
    }

    private static float Channel(float ambient, float add, float night)
        => Math.Clamp((ambient + (add * night)) / Math.Max(0.04f, ambient), 1f, MostLift);
}
