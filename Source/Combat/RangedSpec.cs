namespace Markwardt.ZombieSurvival;

/// <summary>The numbers of one firearm or bow: what it shoots, how hard, how far, how often and how loud.</summary>
public sealed record RangedSpec
{
    /// <summary>Gets the item id of the weapon.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the item id of the ammunition it uses.</summary>
    public required string Ammo { get; init; }

    /// <summary>Gets the damage of one bullet, bolt or pellet.</summary>
    public required float Damage { get; init; }

    /// <summary>Gets how far a shot carries along the lane, in pixels.</summary>
    public required float Range { get; init; }

    /// <summary>Gets the seconds between two shots.</summary>
    public required float Cooldown { get; init; }

    /// <summary>Gets how many rounds the weapon holds before it must be reloaded.</summary>
    public required int Magazine { get; init; }

    /// <summary>Gets the seconds a reload takes.</summary>
    public required float Reload { get; init; }

    /// <summary>Gets the noise radius of a shot, or zero for a silent weapon.</summary>
    public required float Noise { get; init; }

    /// <summary>Gets the name of the sound cue of a shot.</summary>
    public required string Sound { get; init; }

    /// <summary>Gets how many pellets one shot throws; a single bullet is one.</summary>
    public int Pellets { get; init; } = 1;

    /// <summary>Gets how fast the pellets spread out sideways, as sideways pixels per pixel of distance; zero for a single bullet.</summary>
    public float Cone { get; init; }

    /// <summary>Gets how many more targets a bullet goes through after the first.</summary>
    public int Pierce { get; init; }

    /// <summary>Gets how many different targets one shot can hit.</summary>
    public int MaxTargets { get; init; } = 1;

    /// <summary>Gets how long a hit nails its target to the spot, in seconds; zero for none.</summary>
    public float PinSeconds { get; init; }

    /// <summary>Gets whether the weapon fires with no bang.</summary>
    public bool Silent => Noise <= 0f;

    /// <summary>Gets whether the weapon spreads pellets.</summary>
    public bool Spread => Pellets > 1;
}
