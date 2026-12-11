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

    /// <summary>Holding a flask up to the light at the lab bench.</summary>
    Study = 8,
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

    /// <summary>A flask of green liquid.</summary>
    Flask = 8,

    /// <summary>A bowl with nothing in it, for a survivor who missed the meal.</summary>
    EmptyBowl = 9,

    /// <summary>A bowl of a cooked dish, browned and steaming.</summary>
    Plate = 10,

    /// <summary>A bowl of something raw: pale and cold, such as eggs or bacon.</summary>
    RawPlate = 11,

    /// <summary>A pair of binoculars lifted to the eyes.</summary>
    Binoculars = 12,

    /// <summary>A folded map or note held up to read.</summary>
    Paper = 13,

    /// <summary>A small brass compass held in the palm.</summary>
    Compass = 14,

    /// <summary>A bottle tipped to the mouth.</summary>
    Bottle = 15,

    /// <summary>A tin or jar opened and eaten from.</summary>
    Tin = 16,

    /// <summary>A wrapped snack or a handful of dry food lifted to the mouth.</summary>
    Snack = 17,

    /// <summary>A few pills in the palm.</summary>
    Pills = 18,

    /// <summary>A syringe held up.</summary>
    Syringe = 19,

    /// <summary>A whistle at the lips.</summary>
    Whistle = 20,

    /// <summary>A lit flare or a fuse held up before the throw.</summary>
    Flare = 21,

    /// <summary>A fishing rod held out over the water.</summary>
    Rod = 22,

    /// <summary>A coil of cord or wire, for setting a snare or a trap at the feet.</summary>
    Coil = 23,

    /// <summary>A small wicker basket held low under a plant to catch what is picked.</summary>
    Basket = 24,

    /// <summary>A tin bucket dipped into a barrel.</summary>
    Bucket = 25,

    /// <summary>A crowbar worked into a gap: a wreck, a crate, a lid, a blockage.</summary>
    Crowbar = 26,

    /// <summary>A pair of thin picks worked into a lock.</summary>
    Lockpick = 27,

    /// <summary>An open hand held out low: to a dog, a stray or a pet.</summary>
    Hand = 28,

    /// <summary>A short shovel for clearing rubble.</summary>
    Shovel = 29,

    /// <summary>A box magazine pushed up into a pistol or a rifle.</summary>
    Magazine = 30,

    /// <summary>Brass cartridges thumbed into a cylinder or a bolt action, one at a time.</summary>
    Cartridge = 31,

    /// <summary>Red shells fed into a shotgun.</summary>
    Shell = 32,

    /// <summary>A short bolt laid on a crossbow.</summary>
    Quarrel = 33,

    /// <summary>A long arrow drawn up to the string.</summary>
    Arrow = 34,

    /// <summary>A round stone set in the pouch of a slingshot.</summary>
    Stone = 35,

    /// <summary>A tin watering can tipped over a planter box.</summary>
    WateringCan = 36,

    /// <summary>A pinch of seed over an open paper packet.</summary>
    SeedPacket = 37,

    /// <summary>A signal pistol held up over the head.</summary>
    SignalPistol = 38,

    /// <summary>Two cupped hands brimming with water, lifted to the mouth.</summary>
    Handful = 39,

    /// <summary>An empty bottle held low under a tap or in a basin.</summary>
    FillBottle = 40,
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

    /// <summary>Returns whether a pose works on something that has to stand beside the worker. A meal is held in the hands and a watch needs nothing.</summary>
    public static bool NeedsStation(CrewPose pose)
        => pose is CrewPose.Hoe or CrewPose.Hammer or CrewPose.Dress or CrewPose.Stir or CrewPose.Study;

    /// <summary>Returns whether a worker at a spot can reach the station of a width with its foot at a point.</summary>
    public static bool Reaches(Vector2 spot, Vector2 station, float width)
        => Math.Abs(spot.X - station.X) <= (width / 2f) + StationReach && Math.Abs(spot.Y - station.Y) <= StationDepth;

    /// <summary>How far past the end of a station a tool still lands on it.</summary>
    public static readonly float StationReach = 22f;

    /// <summary>How far in front of or behind the foot of a station a worker may stand at it.</summary>
    public static readonly float StationDepth = 40f;

    /// <summary>Returns the pose of an activity at an hour: guards stand the watch at night and walk a beat by day.</summary>
    public static CrewPose PoseOf(RoutineActivity activity, float hour, Specialist? specialist = null)
        => activity switch
        {
            RoutineActivity.Tending when specialist == Specialist.Scientist => CrewPose.Study,
            RoutineActivity.Guarding when specialist == Specialist.Scout => CrewPose.Watch,
            RoutineActivity.Farming => CrewPose.Hoe,
            RoutineActivity.Crafting => CrewPose.Hammer,
            RoutineActivity.Tending => CrewPose.Dress,
            RoutineActivity.Cooking => CrewPose.Stir,
            RoutineActivity.Eating => CrewPose.Eat,
            RoutineActivity.Guarding => RoutinePlan.IsSleepHour(hour) ? CrewPose.Watch : CrewPose.Patrol,
            _ => CrewPose.Stand,
        };

    /// <summary>Returns what a survivor holds in a pose: an engineer swings a wrench where a crafter swings a hammer.</summary>
    public static CrewTool ToolOf(CrewPose pose, SurvivorRole role, Specialist? specialist = null)
        => pose switch
        {
            CrewPose.Hoe => CrewTool.Hoe,
            CrewPose.Hammer => role == SurvivorRole.Engineer || specialist == Specialist.Engineer ? CrewTool.Wrench : CrewTool.Hammer,
            CrewPose.Study => CrewTool.Flask,
            CrewPose.Dress => CrewTool.Bandage,
            CrewPose.Stir => CrewTool.Ladle,
            CrewPose.Eat => CrewTool.Bowl,
            _ => CrewTool.None,
        };

    /// <summary>Returns whether a pose bends the body over the work, which is the search clip.</summary>
    public static bool Bends(CrewPose pose)
        => pose is CrewPose.Hoe or CrewPose.Dress;

    /// <summary>Returns the work a specialist does in the working hours instead of the routine of the others: the scientist tends the lab, the engineer works the bench and the scout keeps the watch. Sleep and the meals stay as they are, and the demolitions expert has no post.</summary>
    public static RoutineActivity SpecialistActivity(Specialist? specialist, RoutineActivity routine, float hour)
    {
        if (specialist == null || routine is RoutineActivity.Sleeping or RoutineActivity.Eating or RoutineActivity.Cooking || hour is < 7f or >= 18f)
        {
            return routine;
        }

        return specialist switch
        {
            Specialist.Scientist => RoutineActivity.Tending,
            Specialist.Engineer => RoutineActivity.Crafting,
            Specialist.Scout => RoutineActivity.Guarding,
            _ => routine,
        };
    }

    /// <summary>Returns the props a specialist works at, in the order of preference, or nothing when they have no post: the lab bench, the workshop and the lookout or watch post.</summary>
    public static IReadOnlyList<BaseProp> SpecialistStations(Specialist? specialist, RoutineActivity activity)
        => (specialist, activity) switch
        {
            (Specialist.Scientist, RoutineActivity.Tending) => [BaseProp.LabBench, BaseProp.ApothecaryShelf, BaseProp.DressingTable],
            (Specialist.Engineer, RoutineActivity.Crafting) => [BaseProp.Generator, BaseProp.Workbench, BaseProp.Forge],
            (Specialist.Scout, RoutineActivity.Guarding) => [BaseProp.Lookout, BaseProp.WatchPost, BaseProp.Gatehouse],
            _ => [],
        };

    /// <summary>Returns what the eater holds for a food: a steaming dish for something cooked, a pale cold bowl for something raw, or nothing for the rest.</summary>
    public static CrewTool PlateFor(string item)
        => ItemCatalogNinth.RawIds.Contains(item) && item != "flour" ? CrewTool.RawPlate : ItemCatalogNinth.DishIds.Contains(item) || ItemCatalogNinth.HotFood.Contains(item) ? CrewTool.Plate : CrewTool.None;

    /// <summary>Returns the lean forward, in radians, of a survivor who missed meals: none when fed, a stoop after one missed meal and a slump after two.</summary>
    public static float HungerLean(int missed)
        => Math.Clamp(missed, 0, 2) * 0.09f;

    /// <summary>Returns the height factor of a survivor who missed meals: they sag a little more with each one.</summary>
    public static float HungerSquash(int missed)
        => 1f - (Math.Clamp(missed, 0, 2) * 0.03f);

    /// <summary>Returns the tool a survivor holds at a meal: an empty bowl when they went without.</summary>
    public static CrewTool BowlFor(int missed)
        => missed > 0 ? CrewTool.EmptyBowl : CrewTool.Bowl;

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
            CrewPose.Study => 0.3f,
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
            CrewPose.Study => 0.22f,
            CrewPose.Eat => 0.3f,
            _ => 0f,
        };

    /// <summary>Returns whether a tool swing is at the blow now, where a hammer throws sparks: the lowest point of the swing.</summary>
    public static bool Strikes(CrewPose pose, float time)
        => pose == CrewPose.Hammer && MathF.Sin(time * SwingRate(pose) * MathF.Tau) > 0.85f;

    /// <summary>Returns the swing of the tool at a time, in radians: positive is raised.</summary>
    public static float Swing(CrewPose pose, float time)
        => MathF.Sin(time * SwingRate(pose) * MathF.Tau) * SwingAmount(pose);

    /// <summary>How many frames the painted work of a pose has.</summary>
    public static readonly int WorkFrames = 6;

    /// <summary>The frame of the work on which the blow lands.</summary>
    public static readonly int StrikeFrame = 3;

    /// <summary>Returns whether a pose has painted work frames, with the arms going through it.</summary>
    public static bool Labours(CrewPose pose)
        => pose is CrewPose.Hoe or CrewPose.Hammer or CrewPose.Dress or CrewPose.Stir or CrewPose.Eat or CrewPose.Study;

    /// <summary>Returns how fast the work frames of a pose run, in frames a second: a whole turn for each swing of its tool.</summary>
    public static float WorkRate(CrewPose pose)
        => SwingRate(pose) * WorkFrames;

    /// <summary>Returns which way the tool of a pose points on a work frame, in degrees on the screen for one facing right: 0 forward, -90 up, 90 down.</summary>
    public static float ToolAim(CrewPose pose, int frame)
    {
        int at = Math.Abs(frame) % WorkFrames;
        return pose switch
        {
            CrewPose.Hoe => hoeAim[at],
            CrewPose.Hammer => hammerAim[at],
            CrewPose.Stir => 90f + (14f * MathF.Sin(at / (float)WorkFrames * MathF.Tau)),
            CrewPose.Study => studyAim[at],
            _ => 0f,
        };
    }

    /// <summary>Returns which way a tool points in its own picture, in the degrees of <see cref="ToolAim"/>; things held level, such as bowls, have none.</summary>
    public static float PictureAim(CrewTool tool)
        => tool switch
        {
            CrewTool.Hoe => -55f,
            CrewTool.Hammer or CrewTool.Wrench or CrewTool.Ladle or CrewTool.Flask => -90f,
            _ => 0f,
        };

    private static readonly float[] hoeAim = [-45f, -75f, -10f, 48f, 55f, 5f];

    private static readonly float[] hammerAim = [-105f, -140f, -50f, 25f, 22f, -45f];

    private static readonly float[] studyAim = [-90f, -80f, -68f, -72f, -84f, -94f];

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

    /// <summary>How far apart side by side two people of the crew stand.</summary>
    public static readonly float RoomX = 17f;

    /// <summary>How far apart in depth lets two people of the crew stand in line.</summary>
    public static readonly float RoomY = 13f;

    /// <summary>Returns how much room side by side the work of a pose needs: a guard walks a whole beat and a tool is swung to the side.</summary>
    public static float RoomOf(CrewPose pose)
        => pose switch
        {
            CrewPose.Patrol => (PatrolRange * 2f) + RoomX,
            CrewPose.Stand or CrewPose.Eat => RoomX,
            _ => RoomX * 1.6f,
        };

    /// <summary>Returns where a survivor stands who would like a spot: the spot itself when nobody is on it, else the nearest free place around it that can be stood on, so a large crew does not stand inside one another. A wider room side by side keeps whole beats of guards apart.</summary>
    public static Vector2 Apart(Vector2 wanted, IReadOnlyList<Vector2> taken, Func<Vector2, bool> standable, float? roomX = null)
    {
        float room = roomX ?? RoomX;
        bool Free(Vector2 at)
            => taken.All(t => Math.Abs(t.X - at.X) >= room || Math.Abs(t.Y - at.Y) >= RoomY);

        if (Free(wanted))
        {
            return wanted;
        }

        for (int ring = 1; ring <= 8; ring++)
        {
            float x = ring * room;
            float between = (ring - 0.5f) * room;
            foreach (Vector2 offset in new Vector2[] { new(x, 0f), new(-x, 0f), new(between, RoomY), new(-between, RoomY), new(between, -RoomY), new(-between, -RoomY) })
            {
                Vector2 at = wanted + offset;
                if (Free(at) && standable(at))
                {
                    return at;
                }
            }
        }

        return wanted;
    }
}
