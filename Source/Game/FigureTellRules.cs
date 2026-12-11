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

    /// <summary>Returns the posture a set of tells adds up to.</summary>
    public static FigurePosture Posture(FigureTell tells)
    {
        // Every figure asks each frame and most wear no tell; the flag tests below box their values in a Debug build.
        if (tells == FigureTell.None)
        {
            return FigurePosture.Plain;
        }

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

        if (tells.HasFlag(FigureTell.Steady))
        {
            // Braced: a touch lower and square on the feet.
            squash = Math.Min(squash, 0.98f);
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
            lean = Math.Max(lean, 0.2f);
            squash = Math.Min(squash, 0.93f);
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

        if (tells.HasFlag(FigureTell.Nailed))
        {
            lean = Math.Max(lean, 0.14f);
            shake = Math.Max(shake, 0.55f);
            rate = Math.Min(rate, 0.5f);
        }

        if (tells.HasFlag(FigureTell.Pricked))
        {
            lean = Math.Max(lean, 0.2f);
            squash = Math.Min(squash, 0.94f);
            shake = Math.Max(shake, 0.45f);
            rate = Math.Min(rate, 0.6f);
        }

        if (tells.HasFlag(FigureTell.Sunk))
        {
            lean = Math.Max(lean, 0.22f);
            squash = Math.Min(squash, 0.84f);
            shake = Math.Max(shake, 0.6f);
        }

        if (tells.HasFlag(FigureTell.Hungry))
        {
            lean = Math.Max(lean, 0.06f);
            squash = Math.Min(squash, 0.98f);
        }

        if (tells.HasFlag(FigureTell.Thirsty))
        {
            lean = Math.Max(lean, 0.07f);
        }

        if (tells.HasFlag(FigureTell.Tired))
        {
            lean = Math.Max(lean, 0.11f);
            squash = Math.Min(squash, 0.96f);
            rate = Math.Min(rate, 0.85f);
        }

        if (tells.HasFlag(FigureTell.Fever))
        {
            tint = Mul(tint, new Color(1.14f, 0.82f, 0.8f));
        }

        if (tells.HasFlag(FigureTell.BadWound))
        {
            lean = Math.Max(lean, 0.05f);
        }

        if (tells.HasFlag(FigureTell.Freezing))
        {
            tint = Mul(tint, new Color(0.76f, 0.9f, 1.18f));
            shake = Math.Max(shake, 0.75f);
            squash = Math.Min(squash, 0.95f);
        }

        if (tells.HasFlag(FigureTell.Overheated))
        {
            tint = Mul(tint, new Color(1.15f, 0.86f, 0.76f));
            rate = Math.Min(rate, 0.85f);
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

        if (tells.HasFlag(FigureTell.Scenting))
        {
            // Nose up, whatever else slumps it.
            lean = Math.Min(lean, -0.18f);
            squash = Math.Max(squash, 1.02f);
        }

        if (tells.HasFlag(FigureTell.Enraged))
        {
            lean = Math.Max(lean, 0.17f);
            squash = Math.Max(squash, 1.03f);
            shake = Math.Max(shake, 0.35f);
            rate = Math.Max(rate, 1.35f);
            tint = Mul(tint, new Color(1.12f, 0.84f, 0.8f));
        }

        if (tells.HasFlag(FigureTell.Stunned))
        {
            shake = Math.Max(shake, 0.7f);
            lean = Math.Min(lean, -0.12f);
        }

        if (tells.HasFlag(FigureTell.Blinded))
        {
            squash = Math.Min(squash, 0.96f);
            lean = Math.Min(lean, -0.08f);
            rate = Math.Min(rate, 0.7f);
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

    /// <summary>Returns the tell that shows a short condition on the figure, or none for a condition that has no look of its own. A wound that is kept clotted and one that is slowly mending wear the same dressing.</summary>
    public static FigureTell ForVital(VitalKind kind)
        => kind switch
        {
            VitalKind.Bleeding => FigureTell.Bleeding,
            VitalKind.Warm => FigureTell.Warm,
            VitalKind.Rested => FigureTell.Rested,
            VitalKind.Steady => FigureTell.Steady,
            VitalKind.Clotted or VitalKind.Mending => FigureTell.Clotted,
            VitalKind.Numb => FigureTell.Numb,
            VitalKind.Jittery => FigureTell.Jittery,
            VitalKind.Drowsy => FigureTell.Drowsy,
            _ => FigureTell.None,
        };

    /// <summary>Returns whether a crouched player is hidden in the shade: the factor on how far the dead notice them is below the plain crouch, which only dark ground with no light on gives.</summary>
    public static bool InShade(bool crouched, float noticeFactor)
        => crouched && noticeFactor < StealthRules.Crouched - 0.001f;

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

        if (tells.HasFlag(FigureTell.Freezing))
        {
            tint = new Color(0.6f, 0.76f, 1f);
            strength = Math.Max(strength, 1.1f);
        }

        if (tells.HasFlag(FigureTell.Overheated))
        {
            tint = new Color(0.9f, 0.45f, 0.1f);
            strength = Math.Max(strength, reduceFlashing ? 0.9f : 0.9f + (0.25f * MathF.Sin(clock * 2.3f)));
        }

        if (tells.HasFlag(FigureTell.Fever))
        {
            tint = new Color(0.7f, 0.12f, 0.3f);
            strength = Math.Max(strength, reduceFlashing ? 0.7f : 0.7f + (0.35f * MathF.Sin(clock * 1.4f)));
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

    /// <summary>Returns the tell of the strength a place gave: a hot meal or drill shows like being rested, a blessing like steady nerves.</summary>
    public static FigureTell ForBuff(PlaceBuffKind kind)
        => kind switch
        {
            PlaceBuffKind.Hearty => FigureTell.Rested,
            PlaceBuffKind.Steady => FigureTell.Steady,
            _ => FigureTell.None,
        };

    /// <summary>Returns the tells that show what the needs of a survivor are doing to them. Hot drinks keep the shiver off.</summary>
    public static FigureTell ForSigns(SurvivalSigns signs)
    {
        if (signs == SurvivalSigns.None)
        {
            return FigureTell.None;
        }

        FigureTell tells = FigureTell.None;
        tells |= signs.HasFlag(SurvivalSigns.Hungry) ? FigureTell.Hungry : FigureTell.None;
        tells |= signs.HasFlag(SurvivalSigns.Thirsty) ? FigureTell.Thirsty : FigureTell.None;
        tells |= signs.HasFlag(SurvivalSigns.Tired) ? FigureTell.Tired : FigureTell.None;
        tells |= signs.HasFlag(SurvivalSigns.Cold) ? FigureTell.ColdBreath | FigureTell.Shiver : FigureTell.None;
        tells |= signs.HasFlag(SurvivalSigns.Freezing) ? FigureTell.Freezing : FigureTell.None;
        tells |= signs.HasFlag(SurvivalSigns.Hot) ? FigureTell.Sweat : FigureTell.None;
        tells |= signs.HasFlag(SurvivalSigns.Overheating) ? FigureTell.Overheated : FigureTell.None;
        tells |= signs.HasFlag(SurvivalSigns.Wet) ? FigureTell.Wet : FigureTell.None;
        tells |= signs.HasFlag(SurvivalSigns.Fever) ? FigureTell.Fever | FigureTell.Sweat : FigureTell.None;
        tells |= signs.HasFlag(SurvivalSigns.Festering) ? FigureTell.BadWound : FigureTell.None;
        return tells;
    }

    // The tells of the needs travel in a byte of their own, one bit each in this order.
    private static readonly FigureTell[] needTells = [FigureTell.Hungry, FigureTell.Thirsty, FigureTell.Tired, FigureTell.Fever, FigureTell.BadWound, FigureTell.Freezing, FigureTell.Overheated];

    /// <summary>Packs the tells of the needs into the needs byte of the snapshot.</summary>
    public static byte NeedsToWire(FigureTell tells)
    {
        int wire = 0;
        for (int i = 0; i < needTells.Length; i++)
        {
            wire |= (tells & needTells[i]) != 0 ? 1 << i : 0;
        }

        return (byte)wire;
    }

    /// <summary>Returns the tells of a needs byte.</summary>
    public static FigureTell NeedsFromWire(byte wire)
    {
        FigureTell tells = FigureTell.None;
        for (int i = 0; i < needTells.Length; i++)
        {
            tells |= (wire & (1 << i)) != 0 ? needTells[i] : FigureTell.None;
        }

        return tells;
    }

    /// <summary>Returns the tells of the weather gear carried in the bag while a weather is over the player: a poncho or an umbrella in the rain, the winter coat and a thermos in a cold snap and a canteen in a heat wave.</summary>
    public static FigureTell WeatherGear(WorldEventKind weather, Func<string, int> have)
    {
        if (WorldEventPlan.Rains(weather))
        {
            return have("poncho") > 0 ? FigureTell.Poncho : have("umbrella") > 0 ? FigureTell.Umbrella : FigureTell.None;
        }

        return weather switch
        {
            WorldEventKind.ColdSnap => (have("wintercoat") > 0 ? FigureTell.Greatcoat : FigureTell.None) | (have("thermos") > 0 ? FigureTell.Flask : FigureTell.None),
            WorldEventKind.Heatwave => have("canteen") > 0 ? FigureTell.Canteen : FigureTell.None,
            _ => FigureTell.None,
        };
    }

    /// <summary>The tells that change the clothes the figure is painted in.</summary>
    public static readonly FigureTell GarmentMask = FigureTell.Poncho | FigureTell.Greatcoat;

    /// <summary>Returns the look as dressed for the weather: the poncho or the winter coat from the bag goes over whatever is worn on the body, with a hood when the head is bare.</summary>
    public static SurvivorLook Dressed(SurvivorLook look, FigureTell tells)
    {
        int garment = tells.HasFlag(FigureTell.Poncho) ? PonchoGarment : tells.HasFlag(FigureTell.Greatcoat) ? CoatGarment : 0;
        if (garment == 0)
        {
            return look;
        }

        bool bare = look.Helmet == 0 && look.Headwear == 0 && look.Accessory == 0;
        return look with { Vest = garment, Accessory = bare ? HoodAccessory : look.Accessory };
    }

    /// <summary>The garment id of the rain poncho.</summary>
    public static readonly int PonchoGarment = 35;

    /// <summary>The garment id of the winter coat.</summary>
    public static readonly int CoatGarment = 50;

    private static readonly int HoodAccessory = 9;

    /// <summary>The tells a player's machine tells the other peers: conditions, weather and gear, but not the crouch (its own flag) or zombie only states.</summary>
    public static readonly FigureTell WireMask = FigureTell.Bleeding | FigureTell.Warm | FigureTell.Clotted | FigureTell.Numb | FigureTell.Jittery | FigureTell.Drowsy | FigureTell.Sick | FigureTell.Slowed | FigureTell.Poisoned | FigureTell.ColdBreath | FigureTell.Sweat | FigureTell.Wet | FigureTell.Winded | FigureTell.Shiver | FigureTell.Filtered | FigureTell.WeaponWear1 | FigureTell.WeaponWear2 | FigureTell.WeaponBloody | FigureTell.Rested | FigureTell.Steady | FigureTell.Poncho | FigureTell.Umbrella | FigureTell.Greatcoat | FigureTell.Canteen | FigureTell.Flask;

    // The tells above the 32 bits of the wire word ride in bits whose own tells are never sent, in this order from bit 16.
    private static readonly FigureTell[] packed = [FigureTell.Rested, FigureTell.Steady, FigureTell.Poncho, FigureTell.Umbrella, FigureTell.Greatcoat, FigureTell.Canteen, FigureTell.Flask];

    private static readonly int PackedShift = 16;

    /// <summary>The bit of the tell wire that says the flashlight of the player is on its last seconds of charge.</summary>
    public static readonly uint LowBatteryBit = 1u << 31;

    /// <summary>The seconds of charge a remote flashlight shows when its owner's wire says the battery is nearly out.</summary>
    public static readonly float RemoteLowSeconds = 8f;

    /// <summary>Packs the tells that peers see and the low battery flag into the wire word.</summary>
    public static uint ToWire(FigureTell tells, bool lowBattery)
    {
        uint wire = unchecked((uint)(ulong)(tells & WireMask)) | (lowBattery ? LowBatteryBit : 0u);
        for (int i = 0; i < packed.Length; i++)
        {
            wire |= (tells & packed[i]) != 0 ? 1u << (PackedShift + i) : 0u;
        }

        return wire;
    }

    /// <summary>Returns the tells of a wire word; bits outside the mask are dropped so an odd packet cannot show a zombie state on a player.</summary>
    public static FigureTell FromWire(uint wire)
    {
        FigureTell tells = (FigureTell)(wire & ~LowBatteryBit) & WireMask;
        for (int i = 0; i < packed.Length; i++)
        {
            tells |= (wire & (1u << (PackedShift + i))) != 0 ? packed[i] : FigureTell.None;
        }

        return tells;
    }

    /// <summary>Returns the tells that carry the condition of the weapon of a look code to the other peers: the wear stage in two bits and the blood.</summary>
    public static FigureTell WeaponTells(int look)
        => (FigureTell)((uint)(ModLook.WearOf(look) & 1) << 1 | (uint)((ModLook.WearOf(look) >> 1) & 1) << 2) | (ModLook.BloodyOf(look) ? FigureTell.WeaponBloody : FigureTell.None);

    /// <summary>Returns the wear stage, from 0 to 3, that weapon tells carry.</summary>
    public static int WeaponWearOf(FigureTell tells)
        => ((tells & FigureTell.WeaponWear1) != 0 ? 1 : 0) | ((tells & FigureTell.WeaponWear2) != 0 ? 2 : 0);

    /// <summary>Returns whether a wire word carries the low battery flag.</summary>
    public static bool LowBatteryOf(uint wire)
        => (wire & LowBatteryBit) != 0;
}
