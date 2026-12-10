namespace Markwardt.ZombieSurvival;

/// <summary>A happening that comes and goes with the days: it stands in a street for one day and is gone at dawn. The seeded planner never places these; <see cref="DailyPlanner"/> does, one at most to a street each day. Their pieces are small and block nothing, since they appear while people are about.</summary>
public abstract class DailyEncounter : EncounterBase
{
    /// <summary>Gets the named point the spot, the pieces and the sounds belong to.</summary>
    protected static string Focus => "it";

    /// <summary>Returns whether the day is past an hour: from that hour on, and through the night until the next dawn ends it.</summary>
    public static bool Late(float hour, float from)
        => hour >= from || hour < ProgressRules.DawnHour;

    /// <summary>Returns whether a flag was set on this machine less than a few seconds ago, with the seconds since, so a one time motion plays once and is not replayed for someone who arrives later.</summary>
    protected static bool Just(EncounterState state, string flag, double clock, double seconds, out float since)
    {
        double at = state.FlaggedAt(flag);
        since = (float)(clock - at);
        return at >= 0d && since >= 0f && since < seconds;
    }

    /// <summary>Starts a host timer that plays a sound and calls back when it ends, while a player is near.</summary>
    protected static bool Every(IEncounterHost host, EncounterPlan plan, EncounterState state, string timer, float radius, float seconds)
    {
        if (state.Timer(timer) >= 0f || !host.PlayerNear(plan.Zone, plan.Point(Focus), radius))
        {
            return false;
        }

        state.StartTimer(timer, seconds);
        return true;
    }

    /// <summary>Lays the happening out on a place that is already known to be clear, and returns the plan.</summary>
    public EncounterPlan At(EncounterPlan plan, Vector2 anchor, SeededRandom random)
    {
        EncounterPlan placed = new() { Key = plan.Key, Kind = Kind, Zone = plan.Zone, Index = plan.Index, District = plan.District, Anchor = anchor, Seed = plan.Seed };
        Layout(placed, random);
        return placed;
    }

    /// <summary>Puts the one piece of a happening and its spot in front of it.</summary>
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put(Focus, 0, 0);
        plan.Spot(Focus, 8, 30, 18);
    }
}
