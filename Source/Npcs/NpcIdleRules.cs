namespace Markwardt.ZombieSurvival;

/// <summary>Where a calm person is and what they do, which decides the idle poses they may take.</summary>
/// <param name="Indoors">Whether they are inside a home or room.</param>
/// <param name="Guard">Whether they keep watch with a weapon and never sit or sleep.</param>
/// <param name="Craft">Whether they have a bench to hammer at.</param>
/// <param name="Cook">Whether they have a pot to stir.</param>
/// <param name="Clerk">Whether they have papers to write.</param>
/// <param name="Bed">Whether a cot or bed stands beside their post to sleep on.</param>
/// <param name="Wall">Whether a wall stands close enough to lean on.</param>
/// <param name="Seat">Whether a chair, stool, bench or sofa stands close behind the post to sit on, so a seated figure never sits on thin air.</param>
/// <param name="Pace">Whether they may walk a short beat; waiting survivors and the crew of a base only take poses and stay on their post.</param>
/// <param name="Habit">A pose their trade brings them back to far more often than the others, or <see cref="NpcIdlePose.None"/> for no habit.</param>
/// <param name="Fire">Whether something that warms burns close to their post, which they hold their hands out to.</param>
public readonly record struct NpcIdleContext(bool Indoors, bool Guard, bool Craft, bool Cook, bool Clerk, bool Bed = true, bool Wall = true, bool Pace = true, bool Seat = true, NpcIdlePose Habit = NpcIdlePose.None, bool Fire = false);

/// <summary>Picks the idle pose of a calm person from their key and the time, and says when they must drop it. Pure and the same for everyone who asks.</summary>
public static class NpcIdleRules
{
    /// <summary>How many times over a habit stands in the choice of poses.</summary>
    public static readonly int HabitWeight = 6;

    /// <summary>The farthest a pacing figure strays from its post, in pixels.</summary>
    public static readonly float PaceRange = 20f;

    /// <summary>The distance at which a player coming up makes a person drop the pose and stand.</summary>
    public static readonly float StirDistance = 90f;

    /// <summary>The distance a stirred person waits to see the player go beyond before they settle again.</summary>
    public static readonly float SettleDistance = 140f;

    /// <summary>The distance at which a zombie makes a person drop the pose.</summary>
    public static readonly float ZombieDistance = 240f;

    /// <summary>Returns the seconds the idle slots run on, taken from the hour of the day clock that every peer shares instead of the clock of the machine, so two peers see one person take one pose.</summary>
    public static double ClockSeconds(float hour)
        => hour / 24.0 * DayCycle.DayLength;

    /// <summary>The farthest a bed may stand from the post of a sleeper sideways, in pixels: a corner cot of a long room still serves, and only the figure lies there, the body stays at the post.</summary>
    public static readonly float BedReach = 520f;

    /// <summary>The farthest a bed may stand behind the post of a sleeper, in pixels, so a bed against the back wall still serves.</summary>
    public static readonly float BedDepth = 130f;

    /// <summary>The farthest a wall may stand from a person who leans on it, in pixels.</summary>
    public static readonly float WallReach = 36f;

    /// <summary>The ids of the props a person can sleep on.</summary>
    public static readonly string[] BedIds = ["cot", "folding_cot", "bedroll", "bed", "bunk_bed", "hospital_bed", "gurney"];

    /// <summary>The ids of the props a person can sit on.</summary>
    public static readonly string[] SeatIds = ["chair", "armchair", "manor_armchair", "office_chair", "stool", "bar_stools", "bench", "bench_wood", "bench_pair", "bus_bench", "long_bench", "sofa", "sofa_large", "waiting_chairs", "lawn_chairs", "roof_chair"];

    /// <summary>The farthest a seat may stand from a post sideways, in pixels.</summary>
    public static readonly float SeatReach = 150f;

    /// <summary>The farthest a seat may stand behind a post, in pixels.</summary>
    public static readonly float SeatDepth = 60f;

    /// <summary>Returns how high the sitting surface of a seat is above its foot, in pixels: the seated figure is lifted by it, as the sit pose rests on the ground.</summary>
    public static float SeatLift(string id)
        => id switch
        {
            "sofa" or "sofa_large" or "armchair" or "manor_armchair" => 8f,
            "bar_stools" or "stool" => 12f,
            _ => 10f,
        };

    /// <summary>Returns where a person at a post sits: the nearest seat that is not in front of the post (so the figure is drawn over the seat), with the id of the seat, or null when there is none.</summary>
    public static (Vector2 Foot, string Id)? FindSeat(IEnumerable<(string Id, float X, float FootY)> props, Vector2 post)
    {
        (Vector2, string)? best = null;
        float bestDistance = float.MaxValue;
        foreach ((string id, float x, float footY) in props)
        {
            float across = Math.Abs(x - post.X);
            float score = across + ((post.Y - footY) * 0.5f);
            if (Array.IndexOf(SeatIds, id) < 0 || across > SeatReach || footY > post.Y + 4f || footY < post.Y - SeatDepth || score >= bestDistance)
            {
                continue;
            }

            best = (new Vector2(x, footY), id);
            bestDistance = score;
        }

        return best;
    }

    /// <summary>Returns where the sleeper of a post lies down: the nearest bed in the room that is not in front of the post (so the figure is drawn over the bed), or null when there is none, with the id of the bed.</summary>
    public static (Vector2 Foot, string Id)? FindBed(IEnumerable<(string Id, float X, float FootY)> props, Vector2 post)
    {
        (Vector2, string)? best = null;
        float bestDistance = float.MaxValue;
        foreach ((string id, float x, float footY) in props)
        {
            float across = Math.Abs(x - post.X);
            float score = across + ((post.Y - footY) * 0.5f);
            if (Array.IndexOf(BedIds, id) < 0 || across > BedReach || footY > post.Y + 4f || footY < post.Y - BedDepth || score >= bestDistance)
            {
                continue;
            }

            best = (new Vector2(x, footY), id);
            bestDistance = score;
        }

        return best;
    }

    /// <summary>Returns how high the sleeping surface of a bed is above its foot, in pixels: a bedroll lies on the floor, a cot, a gurney and a bed a hand higher.</summary>
    public static float BedLift(string id)
        => id switch
        {
            "bedroll" => 3f,
            "cot" or "folding_cot" => 11f,
            "gurney" or "hospital_bed" => 14f,
            _ => 15f,
        };

    /// <summary>Returns which side wall a person at x can lean on, minus one for the left and one for the right, or zero when neither is within <see cref="WallReach"/>.</summary>
    public static int WallSide(float x, float floorLeft, float floorRight)
        => x - floorLeft <= WallReach ? -1 : floorRight - x <= WallReach ? 1 : 0;

    /// <summary>Returns whether the hour is night, when people at home sleep.</summary>
    public static bool IsSleepHour(float hour)
        => hour >= 22f || hour < 5.5f;

    /// <summary>Returns whether the hour is a meal time, when people eat from a bowl or a tin: the noon table and the evening one.</summary>
    public static bool IsMealHour(float hour)
        => hour is (>= 11.5f and < 14f) or (>= 17.5f and < 20.5f);

    /// <summary>Returns whether the hour is the cold dark of the night, when people rub their hands and read by a candle.</summary>
    public static bool IsNightHour(float hour)
        => hour >= 19.5f || hour < 6.5f;

    /// <summary>Returns whether a pose is done by the light of a candle or a lamp after dark: reading, mending, writing and the map.</summary>
    public static bool NeedsLight(NpcIdlePose pose, float hour)
        => IsNightHour(hour) && pose is NpcIdlePose.Read or NpcIdlePose.Mend or NpcIdlePose.Write or NpcIdlePose.ReadMap;

    /// <summary>Returns the poses a person may take at an hour: the calm chores of the quarantine, with eating at the meal hours, mending in the day and evening, rubbing the hands against the cold at night, and a guard cleaning a rifle at any hour.</summary>
    public static IReadOnlyList<NpcIdlePose> Allowed(NpcIdleContext context, float hour = 12f)
    {
        List<NpcIdlePose> list = [NpcIdlePose.Stretch, NpcIdlePose.LookOut, NpcIdlePose.ReadMap, NpcIdlePose.Clean];
        if (context.Guard)
        {
            list.Add(NpcIdlePose.Clean);
            list.Add(NpcIdlePose.Clean);
        }

        if (IsMealHour(hour))
        {
            list.Add(NpcIdlePose.Eat);
            list.Add(NpcIdlePose.Eat);
        }

        if (IsNightHour(hour))
        {
            list.Add(NpcIdlePose.Warm);
            list.Add(NpcIdlePose.Warm);
            list.Remove(NpcIdlePose.Stretch);
        }
        else if (!context.Guard && hour >= 7f)
        {
            list.Add(NpcIdlePose.Mend);
        }

        if (context.Fire)
        {
            list.AddRange(Enumerable.Repeat(NpcIdlePose.Warm, HabitWeight));
        }

        if (context.Wall)
        {
            list.Add(NpcIdlePose.Lean);
        }

        if (!context.Guard)
        {
            if (context.Seat)
            {
                list.Add(NpcIdlePose.Sit);
            }

            list.Add(NpcIdlePose.Read);
        }

        if (context.Pace)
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

        if (context.Habit != NpcIdlePose.None)
        {
            for (int i = 0; i < HabitWeight; i++)
            {
                list.Add(context.Habit);
            }
        }

        return list;
    }

    /// <summary>Returns the pose of a person at a time in seconds and an hour of the day: a slot of fifteen to thirty five seconds is picked from the key, about two in five slots stay plain, and people at home sleep through the night when there is a bed beside them.</summary>
    public static NpcIdlePose Pick(int key, double seconds, float hour, NpcIdleContext context)
    {
        if (context.Indoors && !context.Guard && context.Bed && IsSleepHour(hour))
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

        IReadOnlyList<NpcIdlePose> allowed = Allowed(context, hour);
        return allowed[(int)(FigureMath.Hash(key, slot, 4) * allowed.Count) % allowed.Count];
    }

    /// <summary>Returns whether a person must drop the pose and act normally: someone talks to them, a zombie is near, or a player came up (a player already close stays stirred until they are farther than <see cref="SettleDistance"/>).</summary>
    public static bool Interrupted(bool talking, bool acting, float playerDistance, float zombieDistance, bool wasStirred)
        => talking || acting || zombieDistance < ZombieDistance || playerDistance < (wasStirred ? SettleDistance : StirDistance);

    /// <summary>How fast a pacing figure strolls, in pixels a second.</summary>
    public static readonly float PaceSpeed = 22f;

    /// <summary>Returns where along its beat a pacing figure is, in pixels from the post, whether it is strolling and which way it faces: it walks to one end, stands there a while and walks back.</summary>
    public static (float Offset, bool Walking, bool Right) Pace(int key, double seconds)
    {
        float period = 9f + (FigureMath.Hash(key, 5) * 4f);
        float phase = (float)((seconds / period) + FigureMath.Hash(key, 6)) % 1f;
        bool right = phase < 0.5f;
        float into = (right ? phase : phase - 0.5f) * period;
        float along = Math.Min(1f, into * PaceSpeed / (PaceRange * 2f));
        float offset = -PaceRange + (along * PaceRange * 2f);
        return (right ? offset : -offset, along < 1f, right);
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
            NpcIdlePose.Read or NpcIdlePose.ReadMap => 0.5f,
            NpcIdlePose.Eat => 1.2f,
            NpcIdlePose.Mend => 2.4f,
            NpcIdlePose.Clean => 2f,
            NpcIdlePose.Warm => 3f,
            _ => 1.6f,
        };
}
