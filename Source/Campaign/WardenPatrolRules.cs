namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of the warden patrol: how many wardens walk the street in front of the base at a rank and a kind of day, what they wear and where they stand. They are scenery that shows the standing, never a threat and never a blocker.</summary>
public static class WardenPatrolRules
{
    /// <summary>The rank from which one warden walks the street.</summary>
    public static readonly int PatrolRank = 3;

    /// <summary>The rank from which two wardens walk it.</summary>
    public static readonly int DoubleRank = 4;

    /// <summary>The pixels a second a patrolling warden walks.</summary>
    public static readonly float Pace = 22f;

    /// <summary>The accessory of the police cap a warden wears.</summary>
    public static readonly int CapAccessory = 11;

    /// <summary>The vest of the police shirt a warden wears.</summary>
    public static readonly int ShirtVest = 27;

    /// <summary>Returns how many wardens are about: two stand at the gate on an inspection day, else one from the third rank and two from the fourth.</summary>
    public static int Count(int rank, BaseDayKind day)
        => day == BaseDayKind.Inspection ? 2 : rank >= DoubleRank ? 2 : rank >= PatrolRank ? 1 : 0;

    /// <summary>Returns the look of a warden of the base: a police cap and shirt over the ordinary look drawn from the seed.</summary>
    public static SurvivorLook Look(int seed, int index)
        => SurvivorLook.Random(SeededRandom.From(seed, 7320, index)) with { Accessory = CapAccessory, Vest = ShirtVest, Headwear = 0, Pack = 0 };

    /// <summary>Returns where a warden is on the street at a time: walking between the ends of the stretch before the base, offset from the other, or standing beside the door on an inspection day.</summary>
    public static float X(int index, float time, float left, float right, float doorX, bool standing)
    {
        if (standing)
        {
            return doorX + ((index % 2 == 0 ? -1f : 1f) * 34f);
        }

        float span = Math.Max(40f, right - left);
        float cycle = (2f * span) / Pace;
        float phase = ((time + (index * cycle * 0.5f)) % cycle) / cycle;
        float along = phase < 0.5f ? phase * 2f : 2f - (phase * 2f);
        return left + (along * span);
    }

    /// <summary>Returns whether a warden at a moment walks right, so the figure can face its way.</summary>
    public static bool WalksRight(int index, float time, float left, float right)
    {
        float span = Math.Max(40f, right - left);
        float cycle = (2f * span) / Pace;
        return ((time + (index * cycle * 0.5f)) % cycle) / cycle < 0.5f;
    }
}
