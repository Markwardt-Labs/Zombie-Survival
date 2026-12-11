namespace Markwardt.ZombieSurvival;

/// <summary>The fire a street, tunnel or roof prop burns with.</summary>
/// <param name="Height">How far above the foot of the prop the light, or the base of the flame, sits.</param>
/// <param name="Radius">The reach of the light in pixels.</param>
/// <param name="Scale">The size of the animated flame.</param>
/// <param name="Energy">The strength of the light.</param>
/// <param name="Flame">Whether an animated flame is drawn; a candle or a lantern is already painted and only needs its light.</param>
public readonly record struct PropFire(float Height, float Radius, float Scale, float Energy, bool Flame)
{
    /// <summary>Gets whether a body close by is warmed by it: a fire is, a candle or a lantern only gives light.</summary>
    public bool Warms { get; init; } = true;
}

/// <summary>The pure rules of which painted flames give light: every prop painted burning, and every ambient loop that is a flame or a lit lamp.</summary>
public static class PropFires
{
    /// <summary>Returns the fire of a prop that is painted burning, or null. Burning barrels and bins have their own rules.</summary>
    public static PropFire? Of(string propId)
        => propId switch
        {
            "roof_brazier" => new PropFire(16f, 120f, 0.75f, 1f, true),
            "lantern_stand" => new PropFire(52f, 80f, 1f, 0.8f, false) { Warms = false },
            "candle_shrine" => new PropFire(22f, 75f, 1f, 0.75f, false) { Warms = false },
            "boil_pot" => new PropFire(7f, 45f, 1f, 0.55f, false),
            _ => null,
        };

    /// <summary>Returns whether an ambient loop is a fire or a heater that warms a body: the flames of a barrel camp, a campfire by a tent and a patio heater. Torches and lanterns only light.</summary>
    public static bool Warms(AmbientLoopKind kind)
        => kind is AmbientLoopKind.Campfire or AmbientLoopKind.Flame or AmbientLoopKind.PatioGlow;

    /// <summary>Returns the reach and strength of the light of an ambient loop that burns or glows, or null for one that gives none.</summary>
    public static (float Radius, float Energy)? OfLoop(AmbientLoopKind kind)
        => kind switch
        {
            AmbientLoopKind.Campfire => (100f, 0.9f),
            AmbientLoopKind.Flame => (85f, 0.7f),
            AmbientLoopKind.GasFlare => (90f, 0.8f),
            AmbientLoopKind.TorchFlame => (65f, 0.7f),
            AmbientLoopKind.PatioGlow => (60f, 0.6f),
            AmbientLoopKind.HangingLantern => (60f, 0.6f),
            _ => null,
        };
}
