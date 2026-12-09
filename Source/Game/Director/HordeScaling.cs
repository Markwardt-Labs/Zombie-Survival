namespace Markwardt.ZombieSurvival;

/// <summary>How hordes behave in a district tier and at a campaign group, all pure numbers: how often they come, how big they are and how hard they may be.</summary>
/// <param name="Tier">The tier the numbers are for, 0 for the first district (the Suburbs) up to 7 (Old Town), already limited by the group.</param>
/// <param name="Group">The campaign group, which sets the health of the zombies and which kinds exist.</param>
/// <param name="FirstHordeSeconds">The director time before which no horde comes.</param>
/// <param name="ChancePerCycle">The chance that a quiet spell ends in a horde instead of a small group.</param>
/// <param name="ForceAfterSeconds">The seconds after a horde at which the next quiet spell always ends in one.</param>
/// <param name="MinCycle">The first director cycle in which a horde may come.</param>
/// <param name="MinCount">The fewest zombies of a horde for one player, before the night, co-op and difficulty factors.</param>
/// <param name="MaxCount">The most zombies of a horde for one player, before those factors.</param>
/// <param name="DurationMin">The shortest the horde phase lasts, in seconds.</param>
/// <param name="DurationMax">The longest the horde phase lasts, in seconds.</param>
/// <param name="AggressionWeights">The odds of each <see cref="HordeAggression"/> level.</param>
/// <param name="KindWeights">The odds of each <see cref="HordeKind"/>.</param>
/// <param name="LureChance">The chance a horde is drawn by a noise before it hunts.</param>
/// <param name="LeaderChance">The chance a horde has a leader.</param>
/// <param name="MinLoad">The lowest average load a tier is meant to give a player of the expected power (see <see cref="HordePower"/>); the target is 0.12 above it.</param>
/// <param name="MaxLoad">The load no horde of the tier goes past: its heaviest zombies are swapped for walkers above it. The average is far below it.</param>
public sealed record HordeProfile(
    int Tier,
    int Group,
    float FirstHordeSeconds,
    float ChancePerCycle,
    float ForceAfterSeconds,
    int MinCycle,
    int MinCount,
    int MaxCount,
    float DurationMin,
    float DurationMax,
    IReadOnlyList<float> AggressionWeights,
    IReadOnlyList<float> KindWeights,
    float LureChance,
    float LeaderChance,
    float MinLoad,
    float MaxLoad)
{
    /// <summary>Returns the same profile with hordes more or less frequent: above one they come sooner and more often (the difficulty setting).</summary>
    public HordeProfile Frequent(float factor)
        => factor <= 0f || Math.Abs(factor - 1f) < 0.0001f
            ? this
            : this with { FirstHordeSeconds = FirstHordeSeconds / factor, ChancePerCycle = Math.Min(0.95f, ChancePerCycle * factor), ForceAfterSeconds = ForceAfterSeconds / factor };

    /// <summary>Returns the average seconds between hordes in street time: a director cycle (a quiet spell and a skirmish) takes about <see cref="HordeScaling.CycleSeconds"/>, a horde chance is made once a cycle, and the horde itself lasts about <see cref="HordeScaling.HordeSeconds"/>.</summary>
    public float MeanInterval
        => (HordeScaling.CycleSeconds / ChancePerCycle) + HordeScaling.HordeSeconds;
}

/// <summary>Turns the district a player has come to and the campaign group into the numbers of a horde. The first district has few, small hordes, none in the first fifteen minutes, that a starting survivor with a melee weapon and a doorway can hold; every district after it has more of them, bigger, with stronger kinds, a wider reach and more waves, in step with what the player has by then (<see cref="HordePower.PlayerAt(int)"/>).</summary>
public static class HordeScaling
{
    /// <summary>The most horde zombies alive at once for one player; a party multiplies it by the co-op factor (<see cref="CoopRules.ScaleCap(int, int)"/>), which keeps frames steady.</summary>
    public static readonly int MaxAlive = 70;

    /// <summary>About how long a director cycle takes, a quiet spell and a skirmish (35 to 70 s each).</summary>
    public static readonly float CycleSeconds = 105f;

    /// <summary>About how long a horde phase takes.</summary>
    public static readonly float HordeSeconds = 90f;

    /// <summary>The number of tiers, one for each district.</summary>
    public static readonly int Tiers = 8;

    private static readonly float[] firstHorde = [900f, 600f, 420f, 330f, 270f, 240f, 210f, 180f];

    private static readonly float[] chance = [0.13f, 0.22f, 0.32f, 0.42f, 0.5f, 0.58f, 0.66f, 0.74f];

    private static readonly float[] force = [1500f, 1000f, 780f, 600f, 520f, 460f, 400f, 360f];

    private static readonly int[] minCycle = [3, 2, 2, 2, 2, 2, 2, 2];

    private static readonly int[] minCount = [5, 9, 17, 23, 24, 28, 33, 41];

    private static readonly int[] maxCount = [9, 18, 36, 44, 46, 52, 60, 70];

    private static readonly float[][] aggression =
    [
        [0.6f, 0.35f, 0.05f, 0f],
        [0.35f, 0.4f, 0.2f, 0.05f],
        [0.2f, 0.35f, 0.3f, 0.15f],
        [0.1f, 0.3f, 0.35f, 0.25f],
        [0.05f, 0.25f, 0.4f, 0.3f],
        [0.03f, 0.2f, 0.4f, 0.37f],
        [0.02f, 0.15f, 0.4f, 0.43f],
        [0f, 0.1f, 0.4f, 0.5f],
    ];

    private static readonly float[][] kinds =
    [
        [0.5f, 0.35f, 0.15f, 0f, 0f],
        [0.45f, 0.3f, 0.2f, 0.05f, 0f],
        [0.4f, 0.22f, 0.2f, 0.1f, 0.08f],
        [0.35f, 0.18f, 0.2f, 0.15f, 0.12f],
        [0.3f, 0.15f, 0.2f, 0.18f, 0.17f],
        [0.3f, 0.12f, 0.2f, 0.2f, 0.18f],
        [0.3f, 0.1f, 0.2f, 0.22f, 0.18f],
        [0.3f, 0.1f, 0.2f, 0.22f, 0.18f],
    ];

    private static readonly float[] targetLoad = [0.37f, 0.4f, 0.43f, 0.46f, 0.49f, 0.52f, 0.55f, 0.58f];

    /// <summary>Returns the tier of a district: the Suburbs are 0 and Old Town 7.</summary>
    public static int TierOf(District district)
        => Math.Clamp((int)district, 0, Tiers - 1);

    /// <summary>Returns the highest tier a group of players is expected to be in: a player who goes deep before the campaign has come that far does not meet the hordes of a district they are not ready for, but the ones their group can handle.</summary>
    public static int GroupCeiling(int group)
        => ZombieRoster.Clamp(group) switch
        {
            1 => 2,
            2 => 3,
            3 => 5,
            4 => 6,
            _ => 7,
        };

    /// <summary>Returns the profile for a tier and a group, the tier limited by <see cref="GroupCeiling(int)"/>.</summary>
    public static HordeProfile For(int tier, int group)
    {
        int t = Math.Clamp(Math.Min(tier, GroupCeiling(group)), 0, Tiers - 1);
        float late = t / (float)(Tiers - 1);
        return new HordeProfile(
            t,
            ZombieRoster.Clamp(group),
            firstHorde[t],
            chance[t],
            force[t],
            minCycle[t],
            minCount[t],
            maxCount[t],
            70f + (40f * late),
            120f + (80f * late),
            aggression[t],
            kinds[t],
            0.12f + (0.12f * late),
            0.12f + (0.2f * late),
            targetLoad[t] - 0.12f,
            targetLoad[t] + 0.25f);
    }

    /// <summary>Returns the profile for a district and a group.</summary>
    public static HordeProfile For(District district, int group)
        => For(TierOf(district), group);

    /// <summary>Returns the chances of one, two, three and four waves for a tier: the first district sends nearly all at once and the last one mostly in waves.</summary>
    public static IReadOnlyList<float> WaveWeights(int tier)
    {
        float late = Math.Clamp(tier, 0, Tiers - 1) / (float)(Tiers - 1);
        return [0.7f - (0.5f * late), 0.25f + (0.05f * late), 0.05f + (0.25f * late), 0.2f * late];
    }
}
