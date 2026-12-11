namespace Markwardt.ZombieSurvival;

/// <summary>How a street lamp behaves at night.</summary>
public enum LampKind : byte
{
    /// <summary>Burns steadily.</summary>
    Steady,

    /// <summary>Wavers gently, as gas flames do.</summary>
    Flicker,

    /// <summary>A failing bulb that dips and recovers every few seconds.</summary>
    Failing,

    /// <summary>A strong lamp with a wide halo.</summary>
    Bright,

    /// <summary>Burns steadily in a colored light (sodium, mercury or a rose tube).</summary>
    Tinted,

    /// <summary>Dark: no halo at all.</summary>
    Dead,

    /// <summary>A red emergency lamp on its own battery that swells slowly, less than once a second (steady when flashing is reduced).</summary>
    Emergency,
}

/// <summary>The color of a lamp's light.</summary>
public enum LampTone : byte
{
    /// <summary>Gas flame or warm bulb.</summary>
    Warm,

    /// <summary>Cool white.</summary>
    Cool,

    /// <summary>Orange sodium vapor.</summary>
    Sodium,

    /// <summary>Greenish mercury vapor.</summary>
    Green,

    /// <summary>A rose colored tube.</summary>
    Rose,

    /// <summary>A red emergency lamp.</summary>
    Red,
}

/// <summary>The pure, seeded behaviour of the street lamps: which of them still burn, in what way and color, how strongly at a time and how big their halo is. The halo texture is chosen from the same kind, so a lamp always looks like what it does.</summary>
public static class LampPlan
{
    /// <summary>The pixels from the foot of a lamp post to its lamp.</summary>
    public static readonly float HeadHeight = 74f;

    /// <summary>The pixels from the centre to the edge of the standard halo.</summary>
    public static readonly int HaloRadius = 24;

    /// <summary>Half the width in pixels of the ground pool of a standard lamp.</summary>
    public static readonly int PoolWidth = 44;

    /// <summary>Half the height in pixels of the ground pool of a standard lamp; the ground is seen at a slant, so pools are flat.</summary>
    public static readonly int PoolHeight = 12;

    /// <summary>Half the width in pixels of the ground pool of a bright lamp or floodlight.</summary>
    public static readonly int WidePoolWidth = 76;

    /// <summary>Half the height in pixels of the ground pool of a bright lamp or floodlight.</summary>
    public static readonly int WidePoolHeight = 18;

    /// <summary>The pixels from the centre to the edge of the wide halo of a bright lamp.</summary>
    public static readonly int WideHaloRadius = 40;

    /// <summary>Returns the kind of a lamp from the id and seed of its prop: gas lamps flicker (a few fail), and one electric lamp post in three still has its emergency battery, which burns steadily, flickers, fails, shines bright or glows in a color; the rest are dead.</summary>
    public static LampKind KindOf(string propId, int seed)
    {
        int roll = InteriorSurfaces.Mix(seed, 61) % 100;
        if (propId == "gas_lamp")
        {
            return roll < 18 ? LampKind.Failing : LampKind.Flicker;
        }

        if (seed % 3 != 0)
        {
            return LampKind.Dead;
        }

        return roll switch
        {
            < 34 => LampKind.Steady,
            < 54 => LampKind.Flicker,
            < 68 => LampKind.Failing,
            < 84 => LampKind.Bright,
            _ => LampKind.Tinted,
        };
    }

    /// <summary>Returns the color of the light of a lamp: gas is warm, a bright lamp white, a tinted one sodium, mercury or rose, and the rest warm or cool or sodium by a roll of the seed.</summary>
    public static LampTone ToneOf(LampKind kind, bool gas, int seed)
    {
        int roll = InteriorSurfaces.Mix(seed, 67) % 100;
        if (gas)
        {
            return LampTone.Warm;
        }

        return kind switch
        {
            LampKind.Bright => LampTone.Cool,
            LampKind.Tinted => roll < 40 ? LampTone.Sodium : roll < 70 ? LampTone.Green : LampTone.Rose,
            LampKind.Flicker => roll < 55 ? LampTone.Warm : LampTone.Sodium,
            LampKind.Failing => roll < 50 ? LampTone.Cool : LampTone.Sodium,
            _ => roll < 25 ? LampTone.Sodium : LampTone.Cool,
        };
    }

    /// <summary>Returns whether a lamp goes dark in a blackout or a power cut: gas flames and emergency batteries burn on.</summary>
    public static bool NeedsPower(LampGlow lamp)
        => !(lamp.Warm || lamp.Kind == LampKind.Emergency);

    /// <summary>Returns whether a loop is the moths at a lamp that goes dark with the power, so they leave with its light.</summary>
    public static bool MothsNeedPower(AmbientLoop loop, ZoneInfo street)
        => loop.Kind == AmbientLoopKind.StreetMoths && Burning(street).Any(lamp => NeedsPower(lamp) && MothSpot(lamp.Position) == loop.Position);

    /// <summary>Returns the corner of the moth loop round the head of a lamp.</summary>
    public static Vector2 MothSpot(Vector2 lamp)
        => new(MathF.Round(lamp.X - 10f), MathF.Round(lamp.Y - 9f));

    /// <summary>Returns whether a lamp has the wide halo.</summary>
    public static bool Wide(LampKind kind)
        => kind == LampKind.Bright;

    /// <summary>Returns the radius of the halo of a lamp kind in pixels.</summary>
    public static int Radius(LampKind kind)
        => Wide(kind) ? WideHaloRadius : HaloRadius;

    /// <summary>Returns how strongly a lamp burns at a time, from zero to one. Dead lamps give nothing, steady, bright and tinted ones burn evenly (a tinted one breathes a little), a flicker wavers gently and a failing one dips twice every 4.8 seconds with every change eased over a tenth of a second and at least 0.45 seconds apart, so nothing flashes more than about twice a second.</summary>
    public static float Level(LampKind kind, float time, int seed)
        => Level(kind, time, seed, false);

    /// <summary>Returns how strongly a lamp burns at a time like <see cref="Level(LampKind, float, int)"/>; with reduced flashing an emergency lamp burns steadily.</summary>
    public static float Level(LampKind kind, float time, int seed, bool reduceFlashing)
    {
        switch (kind)
        {
            case LampKind.Emergency:
                return NightLights.EmergencyLevel(time, seed, reduceFlashing);
            case LampKind.Dead:
                return 0f;
            case LampKind.Flicker:
                return 0.82f + (0.1f * MathF.Sin((time * 5.3f) + seed)) + (0.06f * MathF.Sin((time * 11.1f) + (seed * 0.7f)));
            case LampKind.Tinted:
                return 0.94f + (0.05f * MathF.Sin((time * 0.8f) + seed));
            case LampKind.Failing:
                float t = (time + ((seed % 48) * 0.1f)) % 4.8f;
                return 1f - (0.85f * Dip(t, 2.0f, 2.4f)) - (0.45f * Dip(t, 3.0f, 3.25f));
            default:
                return 1f;
        }
    }

    /// <summary>Returns the lamps of a street that still burn, each with its kind and tone; dead ones are left out.</summary>
    public static IReadOnlyList<LampGlow> Burning(ZoneInfo street)
        => [.. All(street).Where(l => l.Kind != LampKind.Dead)];

    /// <summary>Returns every lamp of a street, the dead ones too.</summary>
    public static IReadOnlyList<LampGlow> All(ZoneInfo street)
    {
        List<LampGlow> glows = [];
        List<StreetProp> lamps = [.. street.StreetProps.Where(p => p.Id is "gas_lamp" or "lamp_post")];
        District district = street.District;
        bool[] working = NightLights.Working([.. lamps.Where(p => p.Id == "lamp_post").Select(p => p.Seed)], district);
        int electric = 0;
        foreach (StreetProp prop in lamps)
        {
            bool gas = prop.Id == "gas_lamp";
            LampKind kind = gas ? KindOf(prop.Id, prop.Seed) : working[electric++] ? NightLights.KindOf(prop.Seed, district) : LampKind.Dead;
            LampTone tone = gas ? LampTone.Warm : NightLights.ToneOf(kind, district, prop.Seed);
            glows.Add(new LampGlow(new Vector2(prop.Position.X, prop.Position.Y - HeadHeight), gas, kind is LampKind.Flicker or LampKind.Failing, prop.Seed) { Kind = kind, Tone = tone });
        }

        foreach (GateInfo gate in street.Gates.Where(g => g.Kind == GateKind.FrontDoor && g.Side == GateSide.North))
        {
            int seed = InteriorSurfaces.Mix(gate.Id + 1, 83 + street.Id);
            if (!NightLights.EntranceWorks(seed, district))
            {
                continue;
            }

            LampKind kind = NightLights.EntranceKind(seed, district);
            LampTone tone = NightLights.ToneOf(kind, district, seed);
            glows.Add(new LampGlow(new Vector2(gate.Position, CityMap.BaseY - NightLights.EntranceHeight), district == District.OldTown, kind is LampKind.Flicker or LampKind.Failing, seed) { Kind = kind, Tone = tone, FootDrop = NightLights.EntranceHeight + NightLights.EntrancePoolDrop, Entrance = true });
        }

        return glows;
    }

    // A dip of the light between two times: eased in and out over a tenth of a second.
    private static float Dip(float t, float from, float to)
    {
        float edge = 0.1f;
        float down = Math.Clamp((t - from) / edge, 0f, 1f);
        float up = Math.Clamp((to - t) / edge, 0f, 1f);
        float s = Math.Min(down, up);
        return s * s * (3f - (2f * s));
    }
}
