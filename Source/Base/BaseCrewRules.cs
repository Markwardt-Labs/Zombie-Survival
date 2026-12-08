namespace Markwardt.ZombieSurvival;

/// <summary>How a survivor of the base holds and uses their hands at their station.</summary>
public enum CrewPose : byte
{
    /// <summary>No station work: stands as ever.</summary>
    Stand = 0,

    /// <summary>Bent over the bed with a hoe.</summary>
    Hoe = 1,

    /// <summary>Hammering at the bench.</summary>
    Hammer = 2,

    /// <summary>Bent over a patient or the dressing table with a bandage.</summary>
    Dress = 3,

    /// <summary>Stirring a pot.</summary>
    Stir = 4,

    /// <summary>At the table with a bowl.</summary>
    Eat = 5,

    /// <summary>Standing the watch with a rifle.</summary>
    Watch = 6,

    /// <summary>Walking a short beat with a rifle.</summary>
    Patrol = 7,
}

/// <summary>What a survivor holds at work.</summary>
public enum CrewTool : byte
{
    /// <summary>Nothing.</summary>
    None = 0,

    /// <summary>A hoe.</summary>
    Hoe = 1,

    /// <summary>A hammer.</summary>
    Hammer = 2,

    /// <summary>A wrench.</summary>
    Wrench = 3,

    /// <summary>A ladle.</summary>
    Ladle = 4,

    /// <summary>A roll of bandage.</summary>
    Bandage = 5,

    /// <summary>A bowl.</summary>
    Bowl = 6,

    /// <summary>A clipboard.</summary>
    Clipboard = 7,
}

/// <summary>The pure rules of what the crew of the base do with their hands: the pose and tool of each activity, the beat of a swing, the short patrol of a guard by day and the meal hours. Cosmetic only; derived from the routine and the clock, which every peer holds.</summary>
public static class BaseCrewRules
{
    /// <summary>The farthest a guard walks from the post, in pixels.</summary>
    public static readonly float PatrolRange = 26f;

    /// <summary>The walking speed of a patrolling guard, in pixels a second.</summary>
    public static readonly float PatrolSpeed = 16f;

    /// <summary>The seconds a patrolling guard stands at each end of the beat.</summary>
    public static readonly float PatrolPause = 3.5f;

    /// <summary>Returns the pose of an activity at an hour: guards stand the watch at night and walk a beat by day.</summary>
    public static CrewPose PoseOf(RoutineActivity activity, float hour)
        => activity switch
        {
            RoutineActivity.Farming => CrewPose.Hoe,
            RoutineActivity.Crafting => CrewPose.Hammer,
            RoutineActivity.Tending => CrewPose.Dress,
            RoutineActivity.Cooking => CrewPose.Stir,
            RoutineActivity.Eating => CrewPose.Eat,
            RoutineActivity.Guarding => RoutinePlan.IsSleepHour(hour) ? CrewPose.Watch : CrewPose.Patrol,
            _ => CrewPose.Stand,
        };

    /// <summary>Returns what a survivor holds in a pose: an engineer swings a wrench where a crafter swings a hammer.</summary>
    public static CrewTool ToolOf(CrewPose pose, SurvivorRole role)
        => pose switch
        {
            CrewPose.Hoe => CrewTool.Hoe,
            CrewPose.Hammer => role == SurvivorRole.Engineer ? CrewTool.Wrench : CrewTool.Hammer,
            CrewPose.Dress => CrewTool.Bandage,
            CrewPose.Stir => CrewTool.Ladle,
            CrewPose.Eat => CrewTool.Bowl,
            _ => CrewTool.None,
        };

    /// <summary>Returns whether a pose bends the body over the work, which is the search clip.</summary>
    public static bool Bends(CrewPose pose)
        => pose is CrewPose.Hoe or CrewPose.Dress;

    /// <summary>Returns whether a pose carries a rifle: the guards.</summary>
    public static bool Armed(CrewPose pose)
        => pose is CrewPose.Watch or CrewPose.Patrol;

    /// <summary>Returns how fast the tool of a pose swings, in swings a second (never above 2, so nothing flashes).</summary>
    public static float SwingRate(CrewPose pose)
        => pose switch
        {
            CrewPose.Hoe => 0.7f,
            CrewPose.Hammer => 1.8f,
            CrewPose.Dress => 0.9f,
            CrewPose.Stir => 1.1f,
            CrewPose.Eat => 0.45f,
            _ => 0f,
        };

    /// <summary>Returns how far the tool of a pose swings, in radians.</summary>
    public static float SwingAmount(CrewPose pose)
        => pose switch
        {
            CrewPose.Hoe => 0.9f,
            CrewPose.Hammer => 0.8f,
            CrewPose.Dress => 0.25f,
            CrewPose.Stir => 0.35f,
            CrewPose.Eat => 0.3f,
            _ => 0f,
        };

    /// <summary>Returns whether a tool swing is at the blow now, where a hammer throws sparks: the lowest point of the swing.</summary>
    public static bool Strikes(CrewPose pose, float time)
        => pose == CrewPose.Hammer && MathF.Sin(time * SwingRate(pose) * MathF.Tau) > 0.85f;

    /// <summary>Returns the swing of the tool at a time, in radians: positive is raised.</summary>
    public static float Swing(CrewPose pose, float time)
        => MathF.Sin(time * SwingRate(pose) * MathF.Tau) * SwingAmount(pose);

    /// <summary>Returns whether it is time for a meal: the noon table and the evening table.</summary>
    public static bool MealTime(float hour)
        => hour is (>= 12f and < 13f) or (>= 18f and < 19.5f);

    /// <summary>Returns where a patrolling guard is along the beat, as an offset from the post and whether they are walking, at a time: a pause at one end, the walk to the other, a pause and the walk back. The guards of a base start apart.</summary>
    public static (float Offset, bool Walking, bool Right) Patrol(int id, float time)
    {
        float leg = 2f * PatrolRange / PatrolSpeed;
        float cycle = 2f * (leg + PatrolPause);
        float t = (time + (Math.Abs(id) * 3.7f)) % cycle;
        if (t < PatrolPause)
        {
            return (-PatrolRange, false, true);
        }

        t -= PatrolPause;
        if (t < leg)
        {
            return (-PatrolRange + (PatrolSpeed * t), true, true);
        }

        t -= leg;
        if (t < PatrolPause)
        {
            return (PatrolRange, false, false);
        }

        t -= PatrolPause;
        return (PatrolRange - (PatrolSpeed * t), true, false);
    }

    /// <summary>Returns whether an activity is done in the open of the base (the yard of the manor or the roof of a building) when it has a station there: the garden and the watch.</summary>
    public static bool WorksOutdoors(RoutineActivity activity)
        => activity is RoutineActivity.Farming or RoutineActivity.Guarding;

    /// <summary>Returns whether the crops were just harvested: the bed was ripe and is bare again.</summary>
    public static bool Harvested(int previousStage, int stage)
        => previousStage == BaseStages.CropStages - 1 && stage == 0;

    /// <summary>Returns how full the produce crate of the garden looks at an hour, 0 to 3: full after the morning harvest and emptied as the stash takes it.</summary>
    public static int YieldFill(float hour)
        => hour switch
        {
            >= 6f and < 9f => 3,
            >= 9f and < 13f => 2,
            >= 13f and < 17f => 1,
            _ => 0,
        };

    /// <summary>The most bedrolls the barracks show.</summary>
    public static readonly int MostBedrolls = 6;

    /// <summary>Returns how many bedrolls lie in the barracks: the people the base can hold that have no bunk or cot.</summary>
    public static int ExtraBeds(int capacity, int beds)
        => Math.Clamp(capacity - beds, 0, MostBedrolls);

    /// <summary>The number of looks of the produce crate.</summary>
    public static readonly int YieldLooks = 4;
}
