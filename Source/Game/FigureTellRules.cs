namespace Markwardt.ZombieSurvival;

/// <summary>How a figure stands and looks for its tells: the squash, lean, shake, animation rate and tint that a set of <see cref="FigureTell"/> flags add up to.</summary>
/// <param name="Squash">The height factor, 1 for standing tall.</param>
/// <param name="Lean">The lean toward the facing in radians; negative leans back.</param>
/// <param name="Shake">The size of the shake in pixels.</param>
/// <param name="Rate">The factor on the animation speed.</param>
/// <param name="Tint">The color that multiplies the figure.</param>
public readonly record struct FigurePosture(float Squash, float Lean, float Shake, float Rate, Color Tint)
{
    /// <summary>Gets the plain posture.</summary>
    public static FigurePosture Plain => new(1f, 0f, 0f, 1f, Colors.White);
}

/// <summary>The pure rules behind the figure tells: which posture a set of tells makes, how a crouch changes speed and noise, how worn gear looks at a wear level and how a flashlight behaves as its charge runs low.</summary>
public static class FigureTellRules
{
    /// <summary>The factor on walking speed while crouched.</summary>
    public static readonly float CrouchSpeed = 0.55f;

    /// <summary>The height factor of a crouched figure.</summary>
    public static readonly float CrouchSquash = 0.78f;

    /// <summary>The seconds of charge left at which a flashlight starts to dim and flicker.</summary>
    public static readonly float BatteryWarning = 20f;

    /// <summary>The share of full light a flashlight keeps on its last second.</summary>
    public static readonly float BatteryFloor = 0.3f;

    /// <summary>The most dips a flickering beam makes in a second, so it never flashes more than the comfort limit.</summary>
    public static readonly float MaxFlickerHz = 2f;

    /// <summary>The distance in pixels at which a quiet footstep is felt, which the noise rings are drawn from: the same width the dead use to notice (a noise of 70 is the unit).</summary>
    public static readonly float NoiseUnit = 140f;

    /// <summary>The share of the ring's height to its width, because the dead measure the depth of the street 5.5 times heavier than its width.</summary>
    public static readonly float RingFlatten = 0.43f;

    /// <summary>Returns the posture a set of tells adds up to.</summary>
    public static FigurePosture Posture(FigureTell tells)
    {
        float squash = 1f;
        float lean = 0f;
        float shake = 0f;
        float rate = 1f;
        Color tint = Colors.White;
        if (tells.HasFlag(FigureTell.Crouched))
        {
            squash = CrouchSquash;
            lean = 0.06f;
            rate = 0.6f;
        }

        if (tells.HasFlag(FigureTell.Drowsy))
        {
            lean = Math.Max(lean, 0.13f);
            squash = Math.Min(squash, 0.96f);
            rate = Math.Min(rate, 0.75f);
            tint = Mul(tint, new Color(0.86f, 0.88f, 1f));
        }

        if (tells.HasFlag(FigureTell.Sick))
        {
            lean = Math.Max(lean, 0.09f);
            tint = Mul(tint, new Color(0.8f, 1f, 0.7f));
        }

        if (tells.HasFlag(FigureTell.Poisoned))
        {
            tint = Mul(tint, new Color(0.85f, 1f, 0.8f));
        }

        if (tells.HasFlag(FigureTell.Numb))
        {
            tint = Mul(tint, new Color(0.72f, 0.77f, 0.82f));
        }

        if (tells.HasFlag(FigureTell.Wet))
        {
            tint = Mul(tint, new Color(0.74f, 0.82f, 0.95f));
        }

        if (tells.HasFlag(FigureTell.Warm))
        {
            tint = Mul(tint, new Color(1.08f, 1f, 0.9f));
        }

        if (tells.HasFlag(FigureTell.Jittery))
        {
            shake = Math.Max(shake, 0.9f);
        }

        if (tells.HasFlag(FigureTell.Shiver) && !tells.HasFlag(FigureTell.Warm))
        {
            shake = Math.Max(shake, 0.55f);
            squash = Math.Min(squash, 0.97f);
        }

        if (tells.HasFlag(FigureTell.Winded))
        {
            lean = Math.Max(lean, 0.1f);
            squash = Math.Min(squash, 0.95f);
        }

        if (tells.HasFlag(FigureTell.Sweat))
        {
            lean = Math.Max(lean, 0.04f);
        }

        if (tells.HasFlag(FigureTell.Slowed))
        {
            rate = Math.Min(rate, 0.5f);
        }

        if (tells.HasFlag(FigureTell.Doubt))
        {
            lean = Math.Max(lean, 0.11f);
            squash = Math.Min(squash, 0.97f);
        }

        if (tells.HasFlag(FigureTell.Crippled))
        {
            lean = Math.Max(lean, 0.15f);
            squash = Math.Min(squash, 0.92f);
            rate = Math.Min(rate, 0.8f);
        }

        if (tells.HasFlag(FigureTell.Rooted))
        {
            shake = Math.Max(shake, 0.8f);
        }

        if (tells.HasFlag(FigureTell.Pricked))
        {
            lean = Math.Max(lean, 0.2f);
            squash = Math.Min(squash, 0.94f);
            shake = Math.Max(shake, 0.45f);
            rate = Math.Min(rate, 0.6f);
        }

        if (tells.HasFlag(FigureTell.Shadowed))
        {
            tint = Mul(tint, new Color(0.6f, 0.64f, 0.78f));
        }

        if (tells.HasFlag(FigureTell.Howling))
        {
            lean = Math.Min(lean, -0.28f);
            squash = Math.Max(squash, 1.02f);
        }

        if (tells.HasFlag(FigureTell.Stunned))
        {
            shake = Math.Max(shake, 0.7f);
            lean = Math.Min(lean, -0.12f);
        }

        return new FigurePosture(squash, lean, shake, rate, tint);
    }

    private static Color Mul(Color a, Color b)
        => new(a.R * b.R, a.G * b.G, a.B * b.B, a.A * b.A);

    /// <summary>Returns the speed factor of a walking or sprinting player for a crouch: a crouched player never sprints.</summary>
    public static float SpeedFactor(bool crouched)
        => crouched ? CrouchSpeed : 1f;

    /// <summary>Returns the noise a crouched player makes for a given standing noise, through <see cref="StealthRules.StepNoise"/>.</summary>
    public static float CrouchedNoise(float standing)
        => standing * StealthRules.StepNoise(true, false);

    /// <summary>Returns how high the doubt of a chase is as a stage from zero to three: none, uneasy, wavering and about to quit.</summary>
    public static int DoubtStage(float doubt, float limit)
    {
        float share = limit <= 0f ? 0f : doubt / limit;
        return share >= 0.8f ? 3 : share >= 0.55f ? 2 : share >= 0.3f ? 1 : 0;
    }

    /// <summary>Returns the stage of wear, from zero to three, for the share of durability left: sound above half, chipped above a third, cracked above a tenth and nearly broken below.</summary>
    public static int WearStage(float fraction)
        => fraction > 0.5f ? 0 : fraction > 0.3f ? 1 : fraction > 0.1f ? 2 : 3;

    /// <summary>Returns the factor that darkens worn gear at a stage of wear.</summary>
    public static float WearShade(int stage)
        => stage switch { 1 => 0.93f, 2 => 0.84f, 3 => 0.74f, _ => 1f };

    /// <summary>Returns the share of full light a flashlight gives with some seconds of charge left: full until the warning, then a slide down to the floor. With reduced flashing it only dims.</summary>
    public static float BeamLevel(float secondsLeft, float clock, bool reduceFlashing)
    {
        if (secondsLeft >= BatteryWarning)
        {
            return 1f;
        }

        float level = Math.Clamp(BatteryFloor + ((1f - BatteryFloor) * (secondsLeft / BatteryWarning)), BatteryFloor, 1f);
        if (reduceFlashing || secondsLeft <= 0f)
        {
            return level;
        }

        // A dip is a half cycle at the flicker rate, so the beam never changes faster than the limit; it dips more often as it dies.
        float rate = Math.Clamp(0.6f + ((1f - (secondsLeft / BatteryWarning)) * (MaxFlickerHz - 0.6f)), 0.6f, MaxFlickerHz);
        float phase = (clock * rate) % 1f;
        return phase < 0.25f ? level * 0.45f : level;
    }

    /// <summary>Returns the radius in pixels of the ring that shows how far a noise carries to the dead.</summary>
    public static float RingRadius(float noise)
        => NoiseUnit * Math.Clamp(noise / 70f, 0.55f, 2.8f);

    /// <summary>Returns the tell that shows a short condition on the figure.</summary>
    public static FigureTell ForVital(VitalKind kind)
        => kind switch
        {
            VitalKind.Bleeding => FigureTell.Bleeding,
            VitalKind.Mending => FigureTell.Mending,
            VitalKind.Rested => FigureTell.Rested,
            VitalKind.Warm => FigureTell.Warm,
            VitalKind.Steady => FigureTell.Steady,
            VitalKind.Clotted => FigureTell.Clotted,
            VitalKind.Numb => FigureTell.Numb,
            VitalKind.Jittery => FigureTell.Jittery,
            VitalKind.Drowsy => FigureTell.Drowsy,
            _ => FigureTell.None,
        };

    /// <summary>Returns the color of the glint a weapon with these mods shows at its front: white for a sharpened edge, grey for spikes, yellow for reinforcing rivets, pale blue for a scope or an extended barrel, a dim green for a suppressor or null for none.</summary>
    public static Color? ModGlint(string? mods)
    {
        if (string.IsNullOrEmpty(mods))
        {
            return null;
        }

        if (ModRules.Has(mods, ModRules.Scope) || ModRules.Has(mods, ModRules.Extended))
        {
            return new Color(0.6f, 0.9f, 1f);
        }

        if (ModRules.Has(mods, ModRules.Suppressor))
        {
            return new Color(0.55f, 0.8f, 0.6f);
        }

        if (ModRules.Has(mods, ModRules.Sharpened))
        {
            return new Color(1f, 1f, 1f);
        }

        if (ModRules.Has(mods, ModRules.Spiked))
        {
            return new Color(0.78f, 0.78f, 0.82f);
        }

        return ModRules.Has(mods, ModRules.Reinforced) || ModRules.Has(mods, ModRules.Weighted) ? new Color(1f, 0.85f, 0.4f) : null;
    }

    /// <summary>Returns whether a crouched player is hidden in the shade: the factor on how far the dead notice them is below the plain crouch, which only dark ground with no light on gives.</summary>
    public static bool InShade(bool crouched, float noticeFactor)
        => crouched && noticeFactor < StealthRules.Crouched - 0.001f;

    /// <summary>Returns the ring that fits how far a noise carries: near under 170 pixels, mid under 340 and far beyond.</summary>
    public static FxKind RingFor(float radius)
        => radius < 170f ? FxKind.RingNear : radius < 340f ? FxKind.RingMid : FxKind.RingFar;

    /// <summary>Returns whether a noise is loud enough to draw a ring for: a walk, a sprint or a swing, never a crouched step or standing still.</summary>
    public static bool RingWorthy(float noise)
        => noise >= 60f;

    /// <summary>Returns the seconds between the rings of a loud step: a sprint or a swing rings twice as often as a walk.</summary>
    public static float RingInterval(float noise)
        => noise >= 100f ? 0.55f : 1.1f;

    /// <summary>Returns how strong the ring of a step is, from faint for a walk to clear for a swing.</summary>
    public static float RingAlpha(float noise)
        => Math.Clamp(noise / 150f, 0.5f, 1f) * 0.5f;

    /// <summary>Returns the ring that a sound of this name makes for everyone in the zone, or null for a sound that is not a noise to the dead: a whistle, a firecracker, an alarm, a howl, a scream, a shot, an explosion or a crash.</summary>
    public static FxKind? SoundRing(string sound)
        => sound switch
        {
            "whistle" or "bang" or "alarm" or "howl" or "scream" or "shot_rifle" => FxKind.RingFar,
            "shot_pistol" or "boom" or "crash" or "wallcrash" or "glassbreak" => FxKind.RingMid,
            _ => null,
        };

    /// <summary>The seconds a lured zombie stands with its head turned to the noise before it starts to walk.</summary>
    public static readonly float LureTurnSeconds = 0.45f;

    /// <summary>Returns the screen edge tint, its strength and the extra darkness for the conditions of the local player at a time on a clock: a red pulse once a second for a bleed, a pale green wash for sickness, grey for numbness and a slow dark blink for drowsiness. With reduced flashing the pulses are held steady.</summary>
    public static (Color Tint, float Strength, float Darkness) ScreenTint(FigureTell tells, float clock, bool reduceFlashing)
    {
        Color tint = new(0.7f, 0.05f, 0.05f);
        float strength = 0f;
        float dark = 0f;
        if (tells.HasFlag(FigureTell.Numb))
        {
            tint = new Color(0.55f, 0.58f, 0.62f);
            strength = 1f;
        }

        if (tells.HasFlag(FigureTell.Sick))
        {
            tint = new Color(0.45f, 0.62f, 0.12f);
            strength = Math.Max(strength, reduceFlashing ? 0.9f : 0.9f + (0.4f * MathF.Sin(clock * 1.7f)));
        }

        if (tells.HasFlag(FigureTell.Bleeding))
        {
            float beat = reduceFlashing ? 0.5f : MathF.Pow(1f - (clock % 1f), 2f);
            tint = new Color(0.7f, 0.04f, 0.04f);
            strength = Math.Max(strength, 0.4f + (1.2f * beat));
            dark = 0.06f * beat;
        }

        if (tells.HasFlag(FigureTell.Drowsy))
        {
            dark = Math.Max(dark, reduceFlashing ? 0.15f : 0.12f + (0.18f * (0.5f + (0.5f * MathF.Sin(clock * 1.2f)))));
        }

        return (tint, strength, dark);
    }
}
