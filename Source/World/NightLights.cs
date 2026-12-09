namespace Markwardt.ZombieSurvival;

/// <summary>
/// The pure, seeded rules of the night lights of a street: how many of its lamp posts still work in each district (most are dead, a few always burn), what kind of light a district's working lamps give (floodlights in Industrial yards, red emergency lamps in Medical and Military, dock lamps on the Waterfront, gas lanterns in Old Town) and which of the lights near the camera get a node, so a view never holds more than <see cref="MaxLights"/>.
/// </summary>
public static class NightLights
{
    /// <summary>The most lights (lamp halos with their ground pools and neon signs with their spill) alive in one view at a time.</summary>
    public static readonly int MaxLights = 24;

    /// <summary>The share of <see cref="MaxLights"/> that lamp posts may use; the rest is for neon signs.</summary>
    public static readonly int LampShare = 16;

    /// <summary>The fewest working electric lamps a street keeps when it has any, so every street has a few pools of light.</summary>
    public static readonly int MinWorking = 2;

    /// <summary>The pulses a second of an emergency lamp; slower than one turn a second.</summary>
    public static readonly float EmergencyRate = 0.8f;

    /// <summary>Returns the share of the electric lamp posts of a district that still work. Gas lamps are not counted: they burn without power.</summary>
    public static float WorkingShare(District district)
        => district switch
        {
            District.Downtown => 0.26f,
            District.Midtown => 0.24f,
            District.Suburbs => 0.14f,
            District.Medical => 0.4f,
            District.Military => 0.5f,
            District.Industrial => 0.3f,
            District.Waterfront => 0.3f,
            _ => 0.2f,
        };

    /// <summary>Returns which lamps of a street work, as a flag for each position of <paramref name="seeds"/>. A lamp works when its roll falls under the share of the district; if fewer than <see cref="MinWorking"/> do, the lamps with the lowest rolls are switched on.</summary>
    public static bool[] Working(IReadOnlyList<int> seeds, District district)
    {
        bool[] on = new bool[seeds.Count];
        float share = WorkingShare(district);
        int count = 0;
        for (int i = 0; i < seeds.Count; i++)
        {
            on[i] = Roll(seeds[i]) < share;
            count += on[i] ? 1 : 0;
        }

        int wanted = Math.Min(MinWorking, seeds.Count);
        while (count < wanted)
        {
            int best = -1;
            for (int i = 0; i < seeds.Count; i++)
            {
                if (!on[i] && (best < 0 || Roll(seeds[i]) < Roll(seeds[best])))
                {
                    best = i;
                }
            }

            on[best] = true;
            count++;
        }

        return on;
    }

    /// <summary>The pixels above the base of a facade where the lamp over a front door hangs.</summary>
    public static readonly float EntranceHeight = 46f;

    /// <summary>The pixels below the base of a facade where the pool of an entrance lamp lies on the pavement.</summary>
    public static readonly float EntrancePoolDrop = 18f;

    /// <summary>Returns the share of front doors in a district that still have a working lamp over them (on a battery, a generator or gas): the doors of buildings somebody still holds, in a city that is mostly dark.</summary>
    public static float EntranceShare(District district)
        => district switch
        {
            District.Medical => 0.45f,
            District.Military => 0.5f,
            District.OldTown => 0.45f,
            District.Industrial => 0.4f,
            District.Waterfront => 0.35f,
            District.Downtown => 0.3f,
            District.Midtown => 0.3f,
            _ => 0.18f,
        };

    /// <summary>Returns whether the lamp over a door works, from the seed of the door.</summary>
    public static bool EntranceWorks(int seed, District district)
        => Roll(seed) < EntranceShare(district);

    /// <summary>Returns how the lamp over a door burns: red emergency lamps on Medical and Military doors, floodlights over Industrial gates, lanterns that waver in Old Town and on the Waterfront, steady bulbs elsewhere.</summary>
    public static LampKind EntranceKind(int seed, District district)
    {
        int roll = InteriorSurfaces.Mix(seed, 89) % 100;
        return district switch
        {
            District.Medical => roll < 55 ? LampKind.Emergency : LampKind.Steady,
            District.Military => roll < 40 ? LampKind.Emergency : LampKind.Steady,
            District.Industrial => roll < 60 ? LampKind.Bright : LampKind.Steady,
            District.OldTown or District.Waterfront => roll < 70 ? LampKind.Flicker : LampKind.Failing,
            _ => roll < 70 ? LampKind.Steady : roll < 85 ? LampKind.Failing : LampKind.Flicker,
        };
    }

    /// <summary>Returns the kind of light a working electric lamp gives in a district, from its seed.</summary>
    public static LampKind KindOf(int seed, District district)
    {
        int roll = InteriorSurfaces.Mix(seed, 61) % 100;
        return district switch
        {
            District.Industrial => roll < 55 ? LampKind.Bright : roll < 75 ? LampKind.Tinted : roll < 90 ? LampKind.Steady : LampKind.Failing,
            District.Medical => roll < 45 ? LampKind.Emergency : roll < 80 ? LampKind.Steady : LampKind.Failing,
            District.Military => roll < 30 ? LampKind.Emergency : roll < 80 ? LampKind.Bright : LampKind.Steady,
            District.Waterfront => roll < 50 ? LampKind.Flicker : roll < 80 ? LampKind.Steady : LampKind.Failing,
            _ => roll switch
            {
                < 34 => LampKind.Steady,
                < 54 => LampKind.Flicker,
                < 68 => LampKind.Failing,
                < 84 => LampKind.Bright,
                _ => LampKind.Tinted,
            },
        };
    }

    /// <summary>Returns the tone of the light a district gives a lamp kind: red for emergency lamps, sodium for Industrial yards, warm for dock lamps, and the general roll otherwise.</summary>
    public static LampTone ToneOf(LampKind kind, District district, int seed)
    {
        if (kind == LampKind.Emergency)
        {
            return LampTone.Red;
        }

        return district switch
        {
            District.Industrial when kind == LampKind.Tinted => LampTone.Sodium,
            District.Industrial or District.Military => LampTone.Cool,
            District.Waterfront => kind is LampKind.Flicker or LampKind.Steady ? LampTone.Warm : LampTone.Cool,
            _ => LampPlan.ToneOf(kind, false, seed),
        };
    }

    /// <summary>Returns the indexes of the lights nearest the camera, at most <paramref name="cap"/> of them, among those within <paramref name="reach"/> pixels. Ties keep the lower index, so the pick is stable between frames.</summary>
    public static HashSet<int> Nearest(IReadOnlyList<float> xs, float cameraX, float reach, int cap)
    {
        List<(int Index, float Distance)> near = [];
        for (int i = 0; i < xs.Count; i++)
        {
            float distance = Math.Abs(xs[i] - cameraX);
            if (distance <= reach)
            {
                near.Add((i, distance));
            }
        }

        return [.. near.OrderBy(n => n.Distance).ThenBy(n => n.Index).Take(Math.Max(0, cap)).Select(n => n.Index)];
    }

    /// <summary>Returns how strongly an emergency lamp shines at a time, from zero to one: a slow swell of about <see cref="EmergencyRate"/> turns a second, or steady and dim when flashing is reduced.</summary>
    public static float EmergencyLevel(float time, int seed, bool reduceFlashing)
        => reduceFlashing ? 0.7f : 0.55f + (0.45f * MathF.Sin(((time * EmergencyRate) + ((seed % 7) * 0.13f)) * MathF.Tau));

    /// <summary>Returns the share of the ground pool of a light that is shown at a night level, so the pool is only there while the lamp burns.</summary>
    public static float PoolStrength(float night, float level)
        => Math.Clamp(night * level, 0f, 1f);

    private static float Roll(int seed)
        => (InteriorSurfaces.Mix(seed, 59) & 0xffff) / 65536f;
}
