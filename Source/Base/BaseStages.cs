namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of which look a base prop shows for a state: how grown the crops are, how full the stash and the rain barrels, how broken the walls, and where the people of the base stand. Cosmetic only.</summary>
public static class BaseStages
{
    /// <summary>The number of looks of a crop bed: bare soil, sprouts, leaves and ripe.</summary>
    public static readonly int CropStages = 4;

    /// <summary>The number of looks of the stash: empty, a few crates, a pile and a full stack, then the last three again with gaps where stock was taken.</summary>
    public static readonly int StashStages = 7;

    /// <summary>The number of looks of the fuel store: no cans, a few and a full rack.</summary>
    public static readonly int FuelStages = 3;

    /// <summary>The number of looks of the lab bench: a specimen jar for each of up to eight finished zombie powers.</summary>
    public static readonly int JarStages = 9;

    /// <summary>The share of its recent peak the stash must fall to for the shelves to show gaps.</summary>
    public static readonly float GapShare = 0.7f;

    /// <summary>The smallest peak the stash shows gaps from, so a nearly empty stash never looks ransacked.</summary>
    public static readonly int GapPeakMin = 30;

    /// <summary>The seconds in which the memory of a fuller stash fades.</summary>
    public static readonly float GapMemory = 400f;

    /// <summary>The stash look after a raid overran the base: crates tipped, sacks split and boards scattered.</summary>
    public static readonly int RansackedStash = StashStages;

    /// <summary>The number of looks of a rain barrel: dry, a third, two thirds and brimming.</summary>
    public static readonly int BarrelStages = 4;

    /// <summary>Returns how grown the crops are at an hour: bare after the morning harvest, ripe by the evening and through the night.</summary>
    public static int CropStage(float hour)
        => hour switch
        {
            >= 6f and < 9f => 0,
            >= 9f and < 13f => 1,
            >= 13f and < 17f => 2,
            _ => 3,
        };

    /// <summary>Returns how full the stash looks from the number of things in it.</summary>
    public static int StashStage(int total)
        => total switch
        {
            <= 0 => 0,
            < 30 => 1,
            < 120 => 2,
            _ => 3,
        };

    /// <summary>Returns the look of the stash: its fullness, and with gaps in the shelves (a toppled crate, bare boards) when the stock fell to under seven tenths of its recent peak, as after a raid or a theft.</summary>
    public static int StashLook(int total, float peak)
    {
        int stage = StashStage(total);
        return stage >= 1 && peak >= GapPeakMin && total <= peak * GapShare ? stage + 3 : stage;
    }

    /// <summary>Returns the recent peak of the stash after a step: it jumps up with the stock and fades down toward it slowly.</summary>
    public static float StashPeak(float peak, int total, float dt)
        => total >= peak ? total : MathF.Max(total, peak - ((peak - total) * dt / GapMemory));

    /// <summary>Returns the stored good a project prop makes with every harvest, or null for a prop that makes none.</summary>
    public static string? YieldItem(BaseProp prop)
        => prop switch
        {
            BaseProp.Apiary => "honey",
            BaseProp.CiderPress => "hardcider",
            BaseProp.SaltBox => "saltpork",
            BaseProp.HerbLoft => "chamomile",
            BaseProp.Greenhouse => "herbs",
            BaseProp.HenHouse => "eggs",
            BaseProp.PotatoBed => "potatoes",
            BaseProp.BakeOven => "flour",
            BaseProp.RainBarrel => "cleanwater",
            _ => null,
        };

    /// <summary>Returns how many pieces of a good are set out beside its maker for the stock of it: none, one, two from three and three from eight.</summary>
    public static int YieldPieces(int stock)
        => stock <= 0 ? 0 : stock < 3 ? 1 : stock < 8 ? 2 : 3;

    /// <summary>Returns the look of the fuel store from the cans of fuel in the stash: none, a few or a full rack.</summary>
    public static int FuelStage(int fuel)
        => fuel <= 0 ? 0 : fuel < 4 ? 1 : 2;

    /// <summary>Returns whether any stock of a kind is low: the stash shows a lone crate when the food is nearly gone.</summary>
    public static bool FoodLow(int food, int survivors)
        => survivors > 0 && food < survivors * 2;

    /// <summary>Returns how many specimen jars stand over the lab bench for the zombie powers researched.</summary>
    public static int JarStage(int powers)
        => Math.Clamp(powers, 0, JarStages - 1);

    /// <summary>Returns how full a rain barrel is from the seconds of rain it has had since it was last empty, so the barrel fills in the wet and stays full until the base draws it down at dawn.</summary>
    public static int BarrelStage(float rainSeconds)
        => rainSeconds switch
        {
            <= 0.5f => 0,
            < 20f => 1,
            < 50f => 2,
            _ => 3,
        };

    /// <summary>Returns the seconds of rain a barrel gains in a second: only while it rains, and a network of barrels gathers faster.</summary>
    public static float BarrelFill(bool raining, bool network)
        => raining ? (network ? 1.6f : 1f) : 0f;

    /// <summary>Returns how damaged a wall or gate looks from its health: 0 sound, 1 scarred, 2 splintered, 3 breached.</summary>
    public static int DamageStage(float health, float max)
    {
        if (max <= 0f || health <= 0f)
        {
            return 3;
        }

        float ratio = health / max;
        return ratio > 0.75f ? 0 : ratio > 0.45f ? 1 : 2;
    }

    /// <summary>Returns whether a lamp of the base is lit: in the dark, and not during a power outage unless there is a generator.</summary>
    public static bool LampLit(float daylight, bool outage, bool generator)
        => daylight < 0.62f && (!outage || generator);

    /// <summary>Returns whether a prop is in use at an hour: stoves at the meals, benches and forges in the workday, the lab while research runs, the hearth in the evening. Everything else is always as it is.</summary>
    public static bool Working(BaseProp prop, float hour, bool researching)
        => prop switch
        {
            BaseProp.Stove => hour is (>= 5.5f and < 8.5f) or (>= 11.5f and < 13.5f) or (>= 17f and < 19.5f),
            BaseProp.BakeOven => hour is >= 5f and < 9f,
            BaseProp.Hearth => hour is >= 16f or < 1f,
            BaseProp.Forge or BaseProp.Foundry or BaseProp.Whetstone or BaseProp.Workbench or BaseProp.Smokehouse => hour is >= 7f and < 18f,
            BaseProp.LabBench => researching,
            _ => true,
        };

    /// <summary>Returns the props a survivor with an activity stands at, in the order of preference, so the crew gather at their stations.</summary>
    public static IReadOnlyList<BaseProp> StationsFor(RoutineActivity activity, SurvivorRole role, SurvivorTrade trade, Specialist? specialist = null)
        => BaseCrewRules.SpecialistStations(specialist, activity) is { Count: > 0 } post ? post : activity switch
        {
            RoutineActivity.Cooking => [BaseProp.Stove, BaseProp.BakeOven, BaseProp.Hearth],
            RoutineActivity.Crafting when role == SurvivorRole.Engineer => [BaseProp.Generator, BaseProp.Workbench, BaseProp.Forge],
            RoutineActivity.Crafting => trade == SurvivorTrade.Nurse ? [BaseProp.Loom, BaseProp.Workbench] : [BaseProp.Workbench, BaseProp.Forge, BaseProp.Loom, BaseProp.RepairRack, BaseProp.Whetstone],
            RoutineActivity.Tending => [BaseProp.DressingTable, BaseProp.Cot, BaseProp.ApothecaryShelf, BaseProp.LabBench],
            RoutineActivity.Eating => [BaseProp.FeastTable, BaseProp.Hearth, BaseProp.Stove],
            RoutineActivity.Resting => [BaseProp.Hearth, BaseProp.Cot],
            RoutineActivity.Farming => [BaseProp.Planters, BaseProp.FarmField, BaseProp.PotatoBed],
            RoutineActivity.Guarding => [BaseProp.WatchPost, BaseProp.Lookout, BaseProp.Gatehouse],
            _ => [],
        };

    /// <summary>Returns how many bunks are drawn with a sleeper: the survivors asleep at the hour, up to the beds there are.</summary>
    public static int Sleepers(int asleep, int beds)
        => Math.Clamp(asleep, 0, Math.Max(0, beds));

    /// <summary>Returns the number of beds the bunks and cots of the base hold.</summary>
    public static int BedCount(IEnumerable<BaseSpot> spots)
        => spots.Sum(s => s.Prop switch
        {
            BaseProp.Bunk => 2,
            BaseProp.Cot => 1,
            _ => 0,
        });

    /// <summary>The perishable things in the stash from which food is drawn as turned: a pile of them, not a few.</summary>
    public static readonly int SpoiledPile = 8;

    /// <summary>Returns how spoiled the food of the base looks: 0 none to spoil, 1 perishables that are kept, 2 perishables left out (flies), 3 a pile of them left out (flies and a green tint).</summary>
    public static int SpoilLevel(int perishable, bool kept)
        => perishable <= 0 ? 0 : kept ? 1 : perishable >= SpoiledPile ? 3 : 2;

    /// <summary>Returns whether the cold box of the base shows frost: always, unless the power is out and no generator runs it.</summary>
    public static bool LarderFrost(bool outage, bool generator)
        => !outage || generator;

    /// <summary>Returns whether a harvest is drawn as flying produce: the beds were ripe and are bare again.</summary>
    public static bool HarvestPop(int previousStage, int stage)
        => BaseCrewRules.Harvested(previousStage, stage);

    /// <summary>Returns the flag look of an outpost: lost, cut off from the base, blocked on the route, manned or empty.</summary>
    public static OutpostFlag FlagOf(bool lost, bool manned, bool linked, bool blocked)
        => lost ? OutpostFlag.Lost : blocked ? OutpostFlag.Blocked : !manned ? OutpostFlag.Empty : linked ? OutpostFlag.Linked : OutpostFlag.Cut;
}

/// <summary>How the flag of an outpost reads.</summary>
public enum OutpostFlag : byte
{
    /// <summary>Nobody there: grey.</summary>
    Empty,

    /// <summary>Manned and joined to the base by a clear chain: green.</summary>
    Linked,

    /// <summary>Manned but cut off from the base: amber.</summary>
    Cut,

    /// <summary>On a blocked route: red.</summary>
    Blocked,

    /// <summary>Taken by the enemy.</summary>
    Lost,
}
