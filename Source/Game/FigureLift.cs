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

    private static Color scene = Colors.White;

    // The flashlights shining now, by owner: where, how far they reach and how bright.
    private static readonly Dictionary<ulong, (Vector2 At, float Radius, float Energy)> beams = [];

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
        scene = ambient;
        lift = For(ambient, indoors);
        Current = lift * wetShade;
    }

    /// <summary>Returns the lift left to a figure that a lamp of its own already lights. The lift multiplies what the figure receives, so with light added to the ambient it is brought down by the share the ambient has in the whole, and the figure is not burned white.</summary>
    public static Color Under(Color lift, Color ambient, float light)
    {
        if (light <= 0f)
        {
            return lift;
        }

        return new Color(Share(lift.R, ambient.R, light), Share(lift.G, ambient.G, light), Share(lift.B, ambient.B, light));
    }

    /// <summary>Returns the lift of a figure standing at a point, which the flashlights shining there take most of away.</summary>
    public static Color At(Vector2 point)
    {
        float light = 0f;
        foreach ((Vector2 at, float radius, float energy) in beams.Values)
        {
            light += energy * LightTextures.AuraLevel(at.DistanceTo(point) / radius);
        }

        return light > 0f ? Under(lift, scene, light) * wetShade : Current;
    }

    /// <summary>Tells the lift where a flashlight is shining.</summary>
    public static void SetBeam(ulong owner, Vector2 at, float radius, float energy)
        => beams[owner] = (at, radius, energy);

    /// <summary>Forgets a flashlight that went dark.</summary>
    public static void RemoveBeam(ulong owner)
        => beams.Remove(owner);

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
        scene = Colors.White;
        beams.Clear();
    }

    private static float Share(float lift, float ambient, float light)
        => 1f + ((lift - 1f) * Math.Max(0.04f, ambient) / (Math.Max(0.04f, ambient) + light));

    private static float Channel(float ambient, float add, float night)
        => Math.Clamp((ambient + (add * night)) / Math.Max(0.04f, ambient), 1f, MostLift);
}
