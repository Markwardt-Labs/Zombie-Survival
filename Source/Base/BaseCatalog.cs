namespace Markwardt.ZombieSurvival;

/// <summary>Where in the base a project's prop goes.</summary>
public enum BaseArea : byte
{
    /// <summary>The first room: the mess and kitchen.</summary>
    Mess,

    /// <summary>The second room: the workshop.</summary>
    Workshop,

    /// <summary>The third room: the sick bay.</summary>
    SickBay,

    /// <summary>The last room: the bunks.</summary>
    Barracks,

    /// <summary>A storeroom: the room after the workshop.</summary>
    Store,

    /// <summary>The yard of the manor or the roof of a building.</summary>
    Outdoor,

    /// <summary>The outdoors near the gate.</summary>
    Gate,

    /// <summary>The roofline: the ridge of the manor house, or the roof edge of a building.</summary>
    Roofline,

    /// <summary>Along the fence of the yard or the parapet of the roof.</summary>
    Fence,

    /// <summary>Where something too big to carry upstairs goes: the yard of the manor, otherwise the ground floor.</summary>
    Garage,
}

/// <summary>One prop a project puts into the base.</summary>
/// <param name="Prop">The prop.</param>
/// <param name="Area">Where it goes.</param>
/// <param name="Variant">Which look of the prop.</param>
/// <param name="Count">How many of it.</param>
public sealed record BaseSite(BaseProp Prop, BaseArea Area, int Variant = 0, int Count = 1);

/// <summary>The sizes of the base props and which props each base project puts into the world. Pure data.</summary>
public static class BaseCatalog
{
    private static readonly Dictionary<BaseProp, BasePropInfo> infos = new()
    {
        [BaseProp.Stash] = new(36, 32, 10, BaseStand.Floor),
        [BaseProp.Stove] = new(40, 46, 10, BaseStand.Floor, BaseFx.Steam, 8, 40),
        [BaseProp.Workbench] = new(56, 38, 10, BaseStand.Floor, BaseFx.Lamp, 20, 34),
        [BaseProp.RepairRack] = new(42, 40, 8, BaseStand.Floor),
        [BaseProp.Whetstone] = new(28, 32, 8, BaseStand.Floor, BaseFx.Sparks, 6, 20),
        [BaseProp.Forge] = new(50, 48, 10, BaseStand.Floor, BaseFx.Smoke, -8, 14),
        [BaseProp.Foundry] = new(60, 64, 12, BaseStand.Floor, BaseFx.Smoke, 14, 62),
        [BaseProp.Loom] = new(46, 48, 10, BaseStand.Floor),
        [BaseProp.Armory] = new(54, 42, 8, BaseStand.Floor),
        [BaseProp.HeavyArmory] = new(58, 46, 10, BaseStand.Floor),
        [BaseProp.HeavyCrate] = new(28, 24, 8, BaseStand.Floor),
        [BaseProp.ArmorStand] = new(24, 44, 6, BaseStand.Floor),
        [BaseProp.PikeRack] = new(38, 50, 6, BaseStand.Floor),
        [BaseProp.LabBench] = new(58, 56, 10, BaseStand.Floor, BaseFx.Bubbles, -12, 30),
        [BaseProp.Purifier] = new(32, 46, 8, BaseStand.Floor, BaseFx.Drip, 6, 14),
        [BaseProp.FuelStore] = new(42, 32, 8, BaseStand.Floor),
        [BaseProp.DryingRack] = new(44, 40, 6, BaseStand.Floor),
        [BaseProp.DressingTable] = new(46, 34, 10, BaseStand.Floor),
        [BaseProp.Cot] = new(48, 26, 12, BaseStand.Floor),
        [BaseProp.Bunk] = new(56, 52, 12, BaseStand.Floor),
        [BaseProp.Hearth] = new(54, 52, 8, BaseStand.Floor, BaseFx.Flame, 0, 8),
        [BaseProp.FeastTable] = new(86, 36, 12, BaseStand.Floor),
        [BaseProp.BakeOven] = new(42, 40, 8, BaseStand.Floor, BaseFx.Smoke, 0, 12),
        [BaseProp.ColdLarder] = new(36, 42, 8, BaseStand.Floor),
        [BaseProp.SaltBox] = new(28, 20, 6, BaseStand.Floor),
        [BaseProp.CiderPress] = new(40, 44, 10, BaseStand.Floor),
        [BaseProp.Memorial] = new(28, 36, 6, BaseStand.Floor, BaseFx.Candle, 0, 26),
        [BaseProp.TrapBench] = new(50, 36, 8, BaseStand.Floor),
        [BaseProp.RadioSet] = new(42, 36, 8, BaseStand.Floor, BaseFx.Blink, 12, 34),
        [BaseProp.Generator] = new(34, 28, 8, BaseStand.Floor, BaseFx.Lamp, 10, 24),
        [BaseProp.ToolWall] = new(48, 34, 0, BaseStand.Wall, Hang: 26),
        [BaseProp.HerbLoft] = new(44, 28, 0, BaseStand.Wall, Hang: 52),
        [BaseProp.ApothecaryShelf] = new(40, 38, 0, BaseStand.Wall, Hang: 26),
        [BaseProp.LanternRack] = new(36, 28, 0, BaseStand.Wall, BaseFx.Lamp, 0, 48, 34),
        [BaseProp.TradeBoard] = new(40, 34, 0, BaseStand.Wall, Hang: 30),
        [BaseProp.CourierLoft] = new(42, 32, 0, BaseStand.Wall, Hang: 30),
        [BaseProp.BunkCurtains] = new(56, 36, 0, BaseStand.Wall, Hang: 26),
        [BaseProp.QuietRug] = new(68, 28, 0, BaseStand.Flat, BaseFx.Candle, 20, 6),
        [BaseProp.CellarHatch] = new(38, 24, 0, BaseStand.Flat),
        [BaseProp.Planters] = new(72, 28, 10, BaseStand.Floor),
        [BaseProp.PotatoBed] = new(54, 20, 8, BaseStand.Floor),
        [BaseProp.Greenhouse] = new(64, 54, 12, BaseStand.Floor),
        [BaseProp.FarmField] = new(80, 50, 12, BaseStand.Floor),
        [BaseProp.Apiary] = new(44, 32, 8, BaseStand.Floor),
        [BaseProp.HenHouse] = new(44, 34, 8, BaseStand.Floor),
        [BaseProp.Kennel] = new(44, 36, 8, BaseStand.Floor),
        [BaseProp.DogRun] = new(76, 30, 6, BaseStand.Floor),
        [BaseProp.Smokehouse] = new(48, 60, 10, BaseStand.Floor, BaseFx.Smoke, 12, 58),
        [BaseProp.RainBarrel] = new(26, 34, 6, BaseStand.Floor),
        [BaseProp.RainNetwork] = new(84, 36, 8, BaseStand.Floor),
        [BaseProp.SalvageYard] = new(68, 38, 10, BaseStand.Floor),
        [BaseProp.TrainingPost] = new(48, 48, 8, BaseStand.Floor),
        [BaseProp.TrainingDummy] = new(24, 42, 6, BaseStand.Floor),
        [BaseProp.Watchtower] = new(34, 90, 8, BaseStand.Floor, BaseFx.Lamp, 0, 80),
        [BaseProp.Lookout] = new(44, 66, 8, BaseStand.Floor, BaseFx.Lamp, 12, 58),
        [BaseProp.WatchPost] = new(40, 44, 8, BaseStand.Floor, BaseFx.Lamp, 12, 38),
        [BaseProp.SentryBell] = new(20, 54, 6, BaseStand.Floor),
        [BaseProp.Turret] = new(32, 30, 8, BaseStand.Floor),
        [BaseProp.Mast] = new(20, 70, 6, BaseStand.Floor, BaseFx.Blink, 0, 68),
        [BaseProp.NetworkMast] = new(44, 76, 6, BaseStand.Floor, BaseFx.Blink, 12, 74),
        [BaseProp.BeaconMast] = new(22, 90, 6, BaseStand.Floor, BaseFx.Lamp, 0, 88),
        [BaseProp.SirenPole] = new(30, 66, 6, BaseStand.Floor),
        [BaseProp.BeaconCable] = new(80, 8, 0, BaseStand.Flat, BaseFx.Crackle, 0, 0),
        [BaseProp.Palisade] = new(56, 38, 6, BaseStand.Floor),
        [BaseProp.ElectricFence] = new(56, 38, 6, BaseStand.Floor, BaseFx.Crackle, 0, 30),
        [BaseProp.FloodPole] = new(20, 78, 6, BaseStand.Floor, BaseFx.Lamp, 6, 74),
        [BaseProp.Gatehouse] = new(48, 54, 10, BaseStand.Floor, BaseFx.Lamp, 14, 38),
        [BaseProp.MarketStall] = new(56, 50, 10, BaseStand.Floor),
        [BaseProp.GarrisonBanner] = new(26, 62, 6, BaseStand.Floor),
        [BaseProp.Bunting] = new(96, 26, 0, BaseStand.Wall, Hang: 60),
        [BaseProp.Bedroll] = new(26, 12, 6, BaseStand.Flat),
        [BaseProp.QuietLanterns] = new(64, 30, 0, BaseStand.Wall, BaseFx.Lamp, 0, 72, 58),
        [BaseProp.Laundry] = new(56, 38, 4, BaseStand.Floor),
        [BaseProp.Vehicle] = new(76, 26, 12, BaseStand.Floor),
        [BaseProp.BoatStand] = new(66, 28, 10, BaseStand.Floor),
        [BaseProp.HandcarCradle] = new(60, 22, 8, BaseStand.Floor),
        [BaseProp.PotRail] = new(40, 22, 0, BaseStand.Wall, Hang: 34),
        [BaseProp.CoalBin] = new(30, 22, 6, BaseStand.Floor),
        [BaseProp.WoodStack] = new(34, 28, 6, BaseStand.Floor),
        [BaseProp.PinMap] = new(38, 30, 0, BaseStand.Wall, Hang: 30),
        [BaseProp.MedCabinet] = new(26, 30, 0, BaseStand.Wall, Hang: 30),
        [BaseProp.Scarecrow] = new(22, 46, 4, BaseStand.Floor),
        [BaseProp.DogBowl] = new(16, 8, 0, BaseStand.Flat),
        [BaseProp.RosterBoard] = new(34, 28, 0, BaseStand.Wall, Hang: 30),
        [BaseProp.TallyWall] = new(60, 40, 0, BaseStand.Wall, Hang: 26),
        [BaseProp.PinBoard] = new(44, 32, 0, BaseStand.Wall, Hang: 28),
        [BaseProp.MedalCase] = new(46, 40, 0, BaseStand.Wall, Hang: 26),
        [BaseProp.DoseRack] = new(34, 40, 8, BaseStand.Floor),
        [BaseProp.ColdRig] = new(32, 36, 8, BaseStand.Floor),
        [BaseProp.ChargeShelf] = new(40, 36, 8, BaseStand.Floor),
        [BaseProp.ScoutMap] = new(42, 44, 6, BaseStand.Floor),
        [BaseProp.Wheelbarrow] = new(36, 22, 6, BaseStand.Floor),
        [BaseProp.SlagBucket] = new(22, 24, 6, BaseStand.Floor),
        [BaseProp.ChopBlock] = new(24, 26, 6, BaseStand.Floor),
        [BaseProp.StrawTarget] = new(28, 40, 6, BaseStand.Floor),
        [BaseProp.WashTub] = new(32, 28, 8, BaseStand.Floor),
        [BaseProp.GateBrazier] = new(22, 34, 6, BaseStand.Floor, BaseFx.Lamp, 11, 16),
        [BaseProp.WaterJugs] = new(26, 24, 6, BaseStand.Floor),
        [BaseProp.MopBucket] = new(20, 28, 4, BaseStand.Floor),
        [BaseProp.AmmoTins] = new(28, 14, 6, BaseStand.Floor),
        [BaseProp.BootRow] = new(30, 12, 6, BaseStand.Flat),
    };

    private static readonly Dictionary<string, BaseSite[]> decor = new()
    {
        [BaseProjects.Kitchen] = [new(BaseProp.PotRail, BaseArea.Mess)],
        [BaseProjects.Forge] = [new(BaseProp.CoalBin, BaseArea.Workshop)],
        [BaseProjects.HearthRoom] = [new(BaseProp.WoodStack, BaseArea.Mess)],
        [BaseProjects.RadioRoom] = [new(BaseProp.PinMap, BaseArea.Workshop)],
        [BaseProjects.Infirmary] = [new(BaseProp.MedCabinet, BaseArea.SickBay)],
        [BaseProjects.Garden] = [new(BaseProp.Scarecrow, BaseArea.Outdoor)],
        [BaseProjects.Kennel] = [new(BaseProp.DogBowl, BaseArea.Gate)],
        [BaseProjects.BunkRoom] = [new(BaseProp.RosterBoard, BaseArea.Barracks)],
    };

    // Round thirteen: six yard props and four room details, each beside a project's own prop and only once the project is built, dressing only.
    private static readonly Dictionary<string, BaseSite[]> dressing = new()
    {
        [BaseProjects.Garden] = [new(BaseProp.Wheelbarrow, BaseArea.Outdoor)],
        [BaseProjects.Foundry] = [new(BaseProp.SlagBucket, BaseArea.Outdoor)],
        [BaseProjects.Smokehouse] = [new(BaseProp.ChopBlock, BaseArea.Outdoor)],
        [BaseProjects.TrainingYard] = [new(BaseProp.StrawTarget, BaseArea.Outdoor)],
        [BaseProjects.RainCollector] = [new(BaseProp.WashTub, BaseArea.Outdoor)],
        [BaseProjects.Gatehouse] = [new(BaseProp.GateBrazier, BaseArea.Gate)],
        [BaseProjects.Purifier] = [new(BaseProp.WaterJugs, BaseArea.Mess)],
        [BaseProjects.Infirmary] = [new(BaseProp.MopBucket, BaseArea.SickBay)],
        [BaseProjects.Armory] = [new(BaseProp.AmmoTins, BaseArea.Store)],
        [BaseProjects.BunkRoom] = [new(BaseProp.BootRow, BaseArea.Barracks)],
    };

    private static readonly Dictionary<string, BaseSite[]> sites = new()
    {
        [BaseProjects.Kitchen] = [new(BaseProp.Stove, BaseArea.Mess)],
        [BaseProjects.Garden] = [new(BaseProp.Planters, BaseArea.Outdoor)],
        [BaseProjects.FuelStore] = [new(BaseProp.FuelStore, BaseArea.Store)],
        [BaseProjects.Palisade] = [new(BaseProp.Palisade, BaseArea.Fence, 0, 3)],
        [BaseProjects.WatchPost] = [new(BaseProp.WatchPost, BaseArea.Roofline)],
        [BaseProjects.Armory] = [new(BaseProp.Armory, BaseArea.Store)],
        [BaseProjects.Purifier] = [new(BaseProp.Purifier, BaseArea.Mess)],
        [BaseProjects.Workbench] = [new(BaseProp.Workbench, BaseArea.Workshop)],
        [BaseProjects.Generator] = [new(BaseProp.Generator, BaseArea.Workshop)],
        [BaseProjects.ElectricFence] = [new(BaseProp.ElectricFence, BaseArea.Fence, 0, 3)],
        [BaseProjects.Turret] = [new(BaseProp.Turret, BaseArea.Roofline)],
        [BaseProjects.Infirmary] = [new(BaseProp.Cot, BaseArea.SickBay, 0)],
        [BaseProjects.RadioRoom] = [new(BaseProp.RadioSet, BaseArea.Workshop), new(BaseProp.Mast, BaseArea.Roofline)],
        [BaseProjects.Laboratory] = [new(BaseProp.LabBench, BaseArea.SickBay)],
        [BaseProjects.HeavyArmory] = [new(BaseProp.HeavyArmory, BaseArea.Store), new(BaseProp.HeavyCrate, BaseArea.Store)],
        [BaseProjects.Foundry] = [new(BaseProp.Foundry, BaseArea.Outdoor)],
        [BaseProjects.Smokehouse] = [new(BaseProp.Smokehouse, BaseArea.Outdoor)],
        [BaseProjects.Greenhouse] = [new(BaseProp.Greenhouse, BaseArea.Outdoor)],
        [BaseProjects.Lookout] = [new(BaseProp.Lookout, BaseArea.Roofline)],
        [BaseProjects.TrainingYard] = [new(BaseProp.TrainingPost, BaseArea.Outdoor)],
        [BaseProjects.RainCollector] = [new(BaseProp.RainBarrel, BaseArea.Outdoor)],
        [BaseProjects.ToolWall] = [new(BaseProp.ToolWall, BaseArea.Workshop)],
        [BaseProjects.RecoveryWard] = [new(BaseProp.Cot, BaseArea.SickBay, 1, 2)],
        [BaseProjects.RepairRack] = [new(BaseProp.RepairRack, BaseArea.Workshop)],
        [BaseProjects.Kennel] = [new(BaseProp.Kennel, BaseArea.Gate)],
        [BaseProjects.BunkRoom] = [new(BaseProp.Bunk, BaseArea.Barracks, 0, 2)],
        [BaseProjects.Watchtower] = [new(BaseProp.Watchtower, BaseArea.Outdoor)],
        [BaseProjects.RainNetwork] = [new(BaseProp.RainNetwork, BaseArea.Outdoor)],
        [BaseProjects.SalvageYard] = [new(BaseProp.SalvageYard, BaseArea.Outdoor)],
        [BaseProjects.SentryBell] = [new(BaseProp.SentryBell, BaseArea.Roofline)],
        [BaseProjects.TrapShed] = [new(BaseProp.TrapBench, BaseArea.Workshop)],
        [BaseProjects.HearthRoom] = [new(BaseProp.Hearth, BaseArea.Mess)],
        [BaseProjects.DressingStation] = [new(BaseProp.DressingTable, BaseArea.SickBay)],
        [BaseProjects.Forge] = [new(BaseProp.Forge, BaseArea.Workshop)],
        [BaseProjects.Loom] = [new(BaseProp.Loom, BaseArea.Workshop)],
        [BaseProjects.CourierPost] = [new(BaseProp.CourierLoft, BaseArea.Workshop)],
        [BaseProjects.Apiary] = [new(BaseProp.Apiary, BaseArea.Outdoor)],
        [BaseProjects.RootCellar] = [new(BaseProp.CellarHatch, BaseArea.Mess)],
        [BaseProjects.WhetstoneBench] = [new(BaseProp.Whetstone, BaseArea.Workshop)],
        [BaseProjects.ArmorRack] = [new(BaseProp.ArmorStand, BaseArea.Store)],
        [BaseProjects.ApothecaryShelf] = [new(BaseProp.ApothecaryShelf, BaseArea.SickBay)],
        [BaseProjects.TrainingDummy] = [new(BaseProp.TrainingDummy, BaseArea.Outdoor)],
        [BaseProjects.LanternRack] = [new(BaseProp.LanternRack, BaseArea.Mess)],
        [BaseProjects.Floodlights] = [new(BaseProp.FloodPole, BaseArea.Fence, 0, 2)],
        [BaseProjects.MarketStall] = [new(BaseProp.MarketStall, BaseArea.Gate)],
        [BaseProjects.RestCots] = [new(BaseProp.Cot, BaseArea.Barracks, 2, 2)],
        [BaseProjects.FarmExpansion] = [new(BaseProp.FarmField, BaseArea.Outdoor)],
        [BaseProjects.RadioNetwork] = [new(BaseProp.NetworkMast, BaseArea.Roofline)],
        [BaseProjects.Garrison] = [new(BaseProp.GarrisonBanner, BaseArea.Gate)],
        [BaseProjects.DryingRack] = [new(BaseProp.DryingRack, BaseArea.Mess)],
        [BaseProjects.CiderPress] = [new(BaseProp.CiderPress, BaseArea.Mess)],
        [BaseProjects.SaltBox] = [new(BaseProp.SaltBox, BaseArea.Mess)],
        [BaseProjects.HenHouse] = [new(BaseProp.HenHouse, BaseArea.Outdoor)],
        [BaseProjects.PotatoBed] = [new(BaseProp.PotatoBed, BaseArea.Outdoor)],
        [BaseProjects.BakeOven] = [new(BaseProp.BakeOven, BaseArea.Mess)],
        [BaseProjects.ColdLarder] = [new(BaseProp.ColdLarder, BaseArea.Mess)],
        [BaseProjects.FeastTable] = [new(BaseProp.FeastTable, BaseArea.Mess)],
        [BaseProjects.Memorial] = [new(BaseProp.Memorial, BaseArea.Barracks)],
        [BaseProjects.BunkCurtains] = [new(BaseProp.BunkCurtains, BaseArea.Barracks)],
        [BaseProjects.TradeBoard] = [new(BaseProp.TradeBoard, BaseArea.Mess)],
        [BaseProjects.DogRun] = [new(BaseProp.DogRun, BaseArea.Gate)],
        [BaseProjects.Gatehouse] = [new(BaseProp.Gatehouse, BaseArea.Gate)],
        [BaseProjects.QuietRoom] = [new(BaseProp.QuietRug, BaseArea.Barracks)],
        [BaseProjects.PikeRack] = [new(BaseProp.PikeRack, BaseArea.Store)],
        [BaseProjects.HerbLoft] = [new(BaseProp.HerbLoft, BaseArea.SickBay)],
        [BaseProjects.BeaconTower] = [new(BaseProp.BeaconMast, BaseArea.Roofline)],
        [BaseProjects.SirenArray] = [new(BaseProp.SirenPole, BaseArea.Roofline)],
        [BaseProjects.BeaconLink] = [new(BaseProp.BeaconCable, BaseArea.Outdoor)],
        [BaseProjects.VehicleBay] = [new(BaseProp.Vehicle, BaseArea.Garage)],
        [BaseProjects.Boatyard] = [new(BaseProp.BoatStand, BaseArea.Garage)],
        [BaseProjects.Handcar] = [new(BaseProp.HandcarCradle, BaseArea.Garage)],
    };

    /// <summary>Returns the piece a specialist keeps at the base, which stands for what they add to its numbers.</summary>
    public static BaseSite RigOf(Specialist specialist)
        => specialist switch
        {
            Specialist.Scientist => new(BaseProp.DoseRack, BaseArea.SickBay),
            Specialist.Engineer => new(BaseProp.ColdRig, BaseArea.Mess),
            Specialist.Demolitions => new(BaseProp.ChargeShelf, BaseArea.Store),
            _ => new(BaseProp.ScoutMap, BaseArea.Workshop),
        };

    /// <summary>How far above the floor the two posts of a stand hold a piece that is usually hung on a wall.</summary>
    public static readonly int StandLegs = 8;

    /// <summary>Returns the size and behaviour of a prop that stands on the floor because its base has no wall or roof for it: a hung piece goes on two posts, anything else stays as it is.</summary>
    public static BasePropInfo Standing(BaseProp prop)
    {
        BasePropInfo info = infos[prop];
        return info.Stand != BaseStand.Wall
            ? info
            : info with { Stand = BaseStand.Floor, Depth = 6, Height = info.Height + StandLegs, Hang = 0, FxY = info.FxY - info.Hang + StandLegs };
    }

    /// <summary>Returns whether a project prop that found no wall or roof may stand on the floor of a room instead. Walls, wire and masts show on the street front.</summary>
    public static bool MayStand(BaseProp prop)
        => infos[prop].Stand == BaseStand.Wall || prop is BaseProp.FloodPole or BaseProp.SentryBell;

    /// <summary>Returns the size and behaviour of a prop.</summary>
    public static BasePropInfo Info(BaseProp prop)
        => infos[prop];

    /// <summary>Returns the props a project puts into the base, or none for a project that shows elsewhere (windows, transport).</summary>
    public static IReadOnlyList<BaseSite> SitesOf(string project)
        => sites.GetValueOrDefault(project) ?? [];

    /// <summary>Returns the small decoration a built project adds beside its main prop: pots on a rail, a coal bin, a stack of wood. It is only dressing: it takes a free place if there is one and is dropped quietly if not.</summary>
    public static IReadOnlyList<BaseSite> DecorOf(string project)
        => decor.GetValueOrDefault(project) ?? [];

    /// <summary>Returns the round thirteen dressing a built project adds: a wheelbarrow in the garden, a slag bucket at the foundry, jugs by the purifier. Only dressing, dropped quietly when the room is full.</summary>
    public static IReadOnlyList<BaseSite> DressingOf(string project)
        => dressing.GetValueOrDefault(project) ?? [];
}
