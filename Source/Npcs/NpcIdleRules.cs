namespace Markwardt.ZombieSurvival;

/// <summary>Where a calm person is and what they do, which decides the idle poses they may take.</summary>
/// <param name="Indoors">Whether they are inside a home or room.</param>
/// <param name="Guard">Whether they keep watch with a weapon and never sit or sleep.</param>
/// <param name="Craft">Whether they have a bench to hammer at.</param>
/// <param name="Cook">Whether they have a pot to stir.</param>
/// <param name="Clerk">Whether they have papers to write.</param>
public readonly record struct NpcIdleContext(bool Indoors, bool Guard, bool Craft, bool Cook, bool Clerk);

/// <summary>Picks the idle pose of a calm person from their key and the time, and says when they must drop it. Pure and the same for everyone who asks.</summary>
public static class NpcIdleRules
{
    /// <summary>The farthest a pacing figure strays from its post, in pixels.</summary>
    public static readonly float PaceRange = 20f;

    /// <summary>The distance at which a player coming up makes a person drop the pose and stand.</summary>
    public static readonly float StirDistance = 90f;

    /// <summary>The distance a stirred person waits to see the player go beyond before they settle again.</summary>
    public static readonly float SettleDistance = 140f;

    /// <summary>The distance at which a zombie makes a person drop the pose.</summary>
    public static readonly float ZombieDistance = 240f;

    /// <summary>Returns whether the hour is night, when people at home sleep.</summary>
    public static bool IsSleepHour(float hour)
        => hour >= 22f || hour < 5.5f;

    /// <summary>Returns the poses a person may take.</summary>
    public static IReadOnlyList<NpcIdlePose> Allowed(NpcIdleContext context)
    {
        List<NpcIdlePose> list = [NpcIdlePose.Lean, NpcIdlePose.Stretch, NpcIdlePose.LookOut];
        if (!context.Guard)
        {
            list.Add(NpcIdlePose.Sit);
            list.Add(NpcIdlePose.Pace);
            list.Add(NpcIdlePose.Read);
        }
        else
        {
            list.Add(NpcIdlePose.Pace);
        }

        if (context.Craft)
        {
            list.Add(NpcIdlePose.Hammer);
            list.Add(NpcIdlePose.Hammer);
        }

        if (context.Cook)
        {
            list.Add(NpcIdlePose.Stir);
            list.Add(NpcIdlePose.Stir);
        }

        if (context.Clerk)
        {
            list.Add(NpcIdlePose.Write);
            list.Add(NpcIdlePose.Write);
        }

        return list;
    }

    /// <summary>Returns the pose of a person at a time in seconds and an hour of the day: a slot of fifteen to thirty five seconds is picked from the key, about two in five slots stay plain, and people at home sleep through the night.</summary>
    public static NpcIdlePose Pick(int key, double seconds, float hour, NpcIdleContext context)
    {
        if (context.Indoors && !context.Guard && IsSleepHour(hour))
        {
            return NpcIdlePose.Sleep;
        }

        float length = 15f + (FigureMath.Hash(key, 1) * 20f);
        double shifted = seconds + (FigureMath.Hash(key, 2) * 60f);
        int slot = (int)Math.Floor(shifted / length);
        if (FigureMath.Hash(key, slot, 3) < 0.4f)
        {
            return NpcIdlePose.None;
        }

        IReadOnlyList<NpcIdlePose> allowed = Allowed(context);
        return allowed[(int)(FigureMath.Hash(key, slot, 4) * allowed.Count) % allowed.Count];
    }

    /// <summary>Returns whether a person must drop the pose and act normally: someone talks to them, a zombie is near, or a player came up (a player already close stays stirred until they are farther than <see cref="SettleDistance"/>).</summary>
    public static bool Interrupted(bool talking, bool acting, float playerDistance, float zombieDistance, bool wasStirred)
        => talking || acting || zombieDistance < ZombieDistance || playerDistance < (wasStirred ? SettleDistance : StirDistance);

    /// <summary>Returns how far along its beat a pacing figure is, in pixels from the post, and whether it walks right.</summary>
    public static (float Offset, bool Right) Pace(int key, double seconds)
    {
        float period = 9f + (FigureMath.Hash(key, 5) * 4f);
        float phase = (float)((seconds / period) + FigureMath.Hash(key, 6)) % 1f;
        float triangle = phase < 0.5f ? (phase * 4f) - 1f : 3f - (phase * 4f);
        return (triangle * PaceRange, phase < 0.5f);
    }

    /// <summary>Returns how fast a pose animates in frames per second.</summary>
    public static float Rate(NpcIdlePose pose)
        => pose switch
        {
            NpcIdlePose.Hammer => 4.5f,
            NpcIdlePose.Stir => 4f,
            NpcIdlePose.Write => 3.5f,
            NpcIdlePose.Stretch => 1.4f,
            NpcIdlePose.Sleep => 0.8f,
            NpcIdlePose.Read => 0.5f,
            _ => 1.6f,
        };
}
