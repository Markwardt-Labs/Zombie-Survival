namespace Markwardt.ZombieSurvival;

/// <summary>What a survivor at the base is doing at a moment of the day.</summary>
public enum RoutineActivity : byte
{
    /// <summary>In a bunk and out of sight.</summary>
    Sleeping = 0,

    /// <summary>At a post, watching.</summary>
    Guarding = 1,

    /// <summary>Working the garden and the stores.</summary>
    Farming = 2,

    /// <summary>At a bench.</summary>
    Crafting = 3,

    /// <summary>Cooking for the others.</summary>
    Cooking = 4,

    /// <summary>Tending the hurt and the sick.</summary>
    Tending = 5,

    /// <summary>Standing about and talking.</summary>
    Chatting = 6,

    /// <summary>At the meal.</summary>
    Eating = 7,

    /// <summary>Sitting down, a book, a cup.</summary>
    Resting = 8,
}

/// <summary>The pure daily routine of the survivors of a base: from the hour, the role and the trade, what each does, in which room and with what sound. Everyone sleeps at night except half of the guards, who keep watch.</summary>
public static class RoutinePlan
{
    /// <summary>The hour the base wakes.</summary>
    public static readonly float WakeHour = 5.5f;

    /// <summary>The hour the base goes to sleep.</summary>
    public static readonly float SleepHour = 21f;

    /// <summary>Returns whether the base sleeps at an hour.</summary>
    public static bool IsSleepHour(float hour)
        => hour >= SleepHour || hour < WakeHour;

    /// <summary>Returns what a survivor does at an hour.</summary>
    public static RoutineActivity Activity(int id, SurvivorRole role, SurvivorTrade trade, float hour, Temperament temperament = Temperament.Even)
    {
        bool watch = role == SurvivorRole.Guard;
        if (IsSleepHour(hour))
        {
            return watch && id % 2 == 0 ? RoutineActivity.Guarding : RoutineActivity.Sleeping;
        }

        if (watch)
        {
            return hour is >= 12f and < 13f && id % 2 == 1 ? RoutineActivity.Eating : RoutineActivity.Guarding;
        }

        bool meal = hour is >= 12f and < 13f;
        if (meal)
        {
            return trade == SurvivorTrade.Cook ? RoutineActivity.Cooking : RoutineActivity.Eating;
        }

        if (hour < 7f && !(TemperamentRules.WorksEarly(temperament, hour) && role is SurvivorRole.Farmer or SurvivorRole.Crafter or SurvivorRole.Engineer or SurvivorRole.Medic))
        {
            return trade == SurvivorTrade.Cook ? RoutineActivity.Cooking : RoutineActivity.Chatting;
        }

        if (hour >= 18f)
        {
            return trade == SurvivorTrade.Cook && hour < 19.5f ? RoutineActivity.Cooking : TemperamentRules.Idle(temperament, id, hour);
        }

        return role switch
        {
            SurvivorRole.Farmer => RoutineActivity.Farming,
            SurvivorRole.Crafter or SurvivorRole.Engineer => RoutineActivity.Crafting,
            SurvivorRole.Medic => RoutineActivity.Tending,
            _ => trade == SurvivorTrade.Cook ? RoutineActivity.Cooking : TemperamentRules.Idle(temperament, id, hour),
        };
    }

    /// <summary>Returns whether the survivor can be seen: everyone but the sleepers.</summary>
    public static bool Visible(RoutineActivity activity)
        => activity != RoutineActivity.Sleeping;

    /// <summary>Returns whether the activity is work that makes a sound and plays the crouching work animation.</summary>
    public static bool IsWork(RoutineActivity activity)
        => activity is RoutineActivity.Farming or RoutineActivity.Crafting or RoutineActivity.Cooking or RoutineActivity.Tending;

    /// <summary>Returns the number of the room an activity happens in, from the rooms of the base in order: the mess, the workshop, the sick bay and the yard side, wrapped to the rooms there are.</summary>
    public static int RoomSlot(RoutineActivity activity, int rooms)
        => rooms <= 0 ? 0 : activity switch
        {
            RoutineActivity.Crafting => 1,
            RoutineActivity.Tending => 2,
            RoutineActivity.Farming => 3,
            RoutineActivity.Resting => 2,
            _ => 0,
        } % rooms;

    /// <summary>Returns the sound a survivor makes while they work, or null: hammering for crafters, stitching for medics, a pot on the fire for cooks, a pail for farmers, and now and then chopping.</summary>
    public static string? WorkSound(RoutineActivity activity, SurvivorRole role, SurvivorTrade trade, int beat)
        => activity switch
        {
            RoutineActivity.Crafting => trade == SurvivorTrade.Carpenter && beat % 3 == 2 ? "chopping" : trade == SurvivorTrade.Nurse ? "sewing" : "hammering",
            RoutineActivity.Tending => "sewing",
            RoutineActivity.Cooking => "cooking",
            RoutineActivity.Farming => beat % 4 == 3 ? "chopping" : "pour",
            _ => null,
        };

    /// <summary>Returns the bark situation of an activity: what a survivor might say about the hour, or null for the ordinary chatter.</summary>
    public static BarkSituation? Bark(RoutineActivity activity, float hour)
        => activity switch
        {
            RoutineActivity.Guarding when IsSleepHour(hour) => BarkSituation.NightWatch,
            RoutineActivity.Eating or RoutineActivity.Cooking => BarkSituation.Meal,
            _ when hour is >= 5.5f and < 8f => BarkSituation.Morning,
            RoutineActivity.Resting or RoutineActivity.Chatting when hour >= 18f => BarkSituation.Evening,
            _ => null,
        };
}
