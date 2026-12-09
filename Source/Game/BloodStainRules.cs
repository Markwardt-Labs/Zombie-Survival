namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of blood that spurts from a hit: droplets fall to the ground under the wound, land as small flat stains that darken as they dry and fade away, and only so many stains stay in the world at once.</summary>
public static class BloodStainRules
{
    /// <summary>The most blood bursts that keep their stains at once; the oldest give way.</summary>
    public static readonly int MaxStains = 36;

    /// <summary>The seconds a stain lies before it begins to fade.</summary>
    public static readonly float StainSeconds = 40f;

    /// <summary>The seconds a stain takes to fade away.</summary>
    public static readonly float FadeSeconds = 8f;

    /// <summary>The pixels below a wound, a hit at chest height, where the ground lies.</summary>
    public static readonly float GroundDepth = 22f;

    /// <summary>Returns whether a falling droplet has reached the ground: its height under the wound is past the ground depth.</summary>
    public static bool Landed(float dropY, float ground)
        => dropY >= ground;

    /// <summary>Returns how opaque a stain is a number of seconds after it landed: solid, then fading to nothing.</summary>
    public static float Alpha(float age)
        => age <= StainSeconds ? 1f : Math.Clamp(1f - ((age - StainSeconds) / FadeSeconds), 0f, 1f);

    /// <summary>Returns how dry a stain is from 0 (wet) to 1 (dry brown) by its age, which darkens and browns the red.</summary>
    public static float Dryness(float age)
        => Math.Clamp(age / StainSeconds, 0f, 1f);

    /// <summary>Returns the width in pixels of a flat stain from the size of the droplet that made it: a splash is wider than it is tall.</summary>
    public static int StainWidth(int dropSize)
        => dropSize + 1;
}
