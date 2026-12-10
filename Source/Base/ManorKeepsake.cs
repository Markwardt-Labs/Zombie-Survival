namespace Markwardt.ZombieSurvival;

/// <summary>The things about the manor that show who lives there and what has happened.</summary>
public enum ManorKeepsakeKind : byte
{
    PotRack,
    JarShelf,
    Calendar,
    HerbBundles,
    CoatRack,
    Crest,
    PlateRail,
    Antlers,
    Sconce,
    Certificates,
    Mirror,
    Sampler,
    Pegboard,
    RopeCoil,
    ChildDrawings,
    PatchedBoards,
    Washing,
    OutpostMap,
    RaiderTrophy,
    CampFlags,
    JobBoard,
    Remembrance,
    EliteTrophy,
    MountedFish,
    AnatomyChart,
    Laurel,
    KeepsakeShelf,
    KeepsakeLedge,
    DoorMat,
    MudPrints,
    RagRug,
    FlourSpill,
    PeelBasket,
    Cards,
    Papers,
    Slippers,
    Toys,
    Shavings,
    OilStain,
    PetBed,
    FlowerBox,
    CampBanner,
    WindowBoards,
    GateHelmet,
    Woodpile,
    Handcart,
    Signpost,
    BootBench,
    Hopscotch,
    RaidDebris,
}

/// <summary>How a keepsake sits in the world.</summary>
public enum ManorMount : byte
{
    /// <summary>Hung on the back wall of a room.</summary>
    Wall,

    /// <summary>Lies flat on a floor or the ground and is walked over.</summary>
    Floor,

    /// <summary>Stands on ground of the yard that nobody can walk on.</summary>
    Stand,

    /// <summary>Fixed to the front of the house.</summary>
    House,

    /// <summary>Set on a post of the yard gate.</summary>
    Post,
}

/// <summary>One keepsake and where it is.</summary>
/// <param name="Zone">The zone.</param>
/// <param name="Kind">What it is.</param>
/// <param name="Mount">How it sits.</param>
/// <param name="Area">The rectangle it is painted in, in the pixels of the zone.</param>
/// <param name="Amount">How much of it there is, or for a shelf which belonging.</param>
/// <param name="Look">Which look, or for a shelf the trade of its owner.</param>
public sealed record ManorKeepsake(int Zone, ManorKeepsakeKind Kind, ManorMount Mount, Rect2 Area, int Amount, int Look);
