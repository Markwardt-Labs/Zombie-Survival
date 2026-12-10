namespace Markwardt.ZombieSurvival;

/// <summary>A thing a built base project puts into the world: a station, shelf, pen, mast or bed. One prop can serve several projects through a variant.</summary>
public enum BaseProp : byte
{
    Stash,
    Stove,
    Workbench,
    RepairRack,
    Whetstone,
    Forge,
    Foundry,
    Loom,
    Armory,
    HeavyArmory,
    HeavyCrate,
    ArmorStand,
    PikeRack,
    LabBench,
    Purifier,
    FuelStore,
    DryingRack,
    DressingTable,
    Cot,
    Bunk,
    Hearth,
    FeastTable,
    BakeOven,
    ColdLarder,
    SaltBox,
    CiderPress,
    Memorial,
    TrapBench,
    RadioSet,
    Generator,
    ToolWall,
    HerbLoft,
    ApothecaryShelf,
    LanternRack,
    TradeBoard,
    CourierLoft,
    BunkCurtains,
    QuietRug,
    CellarHatch,
    Planters,
    PotatoBed,
    Greenhouse,
    FarmField,
    Apiary,
    HenHouse,
    Kennel,
    DogRun,
    Smokehouse,
    RainBarrel,
    RainNetwork,
    SalvageYard,
    TrainingPost,
    TrainingDummy,
    Watchtower,
    Lookout,
    WatchPost,
    SentryBell,
    Turret,
    Mast,
    NetworkMast,
    BeaconMast,
    SirenPole,
    BeaconCable,
    Palisade,
    ElectricFence,
    FloodPole,
    Gatehouse,
    MarketStall,
    GarrisonBanner,
    Bunting,
    Bedroll,
    QuietLanterns,
    Laundry,
    Vehicle,
    BoatStand,
    HandcarCradle,
    PotRail,
    CoalBin,
    WoodStack,
    PinMap,
    MedCabinet,
    Scarecrow,
    DogBowl,
    RosterBoard,
    Wheelbarrow,
    SlagBucket,
    ChopBlock,
    StrawTarget,
    WashTub,
    GateBrazier,
    WaterJugs,
    MopBucket,
    AmmoTins,
    BootRow,
    TallyWall,
    PinBoard,

    /// <summary>The scientist's rack of labelled doses.</summary>
    DoseRack,

    /// <summary>The cold box the engineer rigged out of a crate, a coil and a fan.</summary>
    ColdRig,

    /// <summary>The demolitions expert's charges, fuse reel and plunger box.</summary>
    ChargeShelf,

    /// <summary>The scout's wall map with chalk routes and red thread.</summary>
    ScoutMap,

    /// <summary>The glass case on the wall where the medals of the feats hang.</summary>
    MedalCase,
}

/// <summary>How a base prop stands in its place.</summary>
public enum BaseStand : byte
{
    /// <summary>On the floor or the ground, solid, sorted by its foot.</summary>
    Floor,

    /// <summary>Hung on the back wall of a room, never solid.</summary>
    Wall,

    /// <summary>Lying flat on the floor, never solid.</summary>
    Flat,
}

/// <summary>What moves or glows on a base prop.</summary>
public enum BaseFx : byte
{
    None,

    /// <summary>A fire with a warm light.</summary>
    Flame,

    /// <summary>A fire with a warm light and smoke rising from a chimney.</summary>
    Smoke,

    /// <summary>Steam rising from a pot.</summary>
    Steam,

    /// <summary>Orange sparks.</summary>
    Sparks,

    /// <summary>Bubbles rising in flasks.</summary>
    Bubbles,

    /// <summary>A slow red blink.</summary>
    Blink,

    /// <summary>A lamp that is lit at night.</summary>
    Lamp,

    /// <summary>A drop that falls now and then.</summary>
    Drip,

    /// <summary>A slow candle flicker.</summary>
    Candle,

    /// <summary>A little electric crackle.</summary>
    Crackle,

    /// <summary>A few flies over food that has turned.</summary>
    Flies,
}

/// <summary>The size and behaviour of a base prop.</summary>
/// <param name="Width">The width of the sprite and of the blocker.</param>
/// <param name="Height">The height of the sprite.</param>
/// <param name="Depth">The depth of the blocker.</param>
/// <param name="Stand">How it stands.</param>
/// <param name="Fx">What moves or glows.</param>
/// <param name="FxX">The x of the effect from the foot middle.</param>
/// <param name="FxY">The y of the effect up from the foot (positive is up).</param>
/// <param name="Hang">For a wall prop, how high its bottom hangs above the floor line.</param>
public sealed record BasePropInfo(int Width, int Height, int Depth, BaseStand Stand, BaseFx Fx = BaseFx.None, int FxX = 0, int FxY = 0, int Hang = 0)
{
    /// <summary>Gets whether the prop blocks walking.</summary>
    public bool Solid => Stand == BaseStand.Floor;
}
