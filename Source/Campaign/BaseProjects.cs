namespace Markwardt.ZombieSurvival;

/// <summary>The catalog of base projects and the rules that combine them.</summary>
public static class BaseProjects
{
    public static readonly string Kitchen = "kitchen";

    public static readonly string Garden = "garden";

    public static readonly string FuelStore = "fuelstore";

    public static readonly string Palisade = "palisade";

    public static readonly string Windows = "windows";

    public static readonly string WatchPost = "watchpost";

    public static readonly string Armory = "armory";

    public static readonly string Purifier = "purifier";

    public static readonly string Workbench = "workbench";

    /// <summary>Gets the id of the generator that lights the base interior.</summary>
    public static readonly string Generator = "generator";

    public static readonly string ElectricFence = "electricfence";

    public static readonly string Turret = "turret";

    /// <summary>Gets the id of the infirmary: doubles medics and respawns players who die in the base inside it.</summary>
    public static readonly string Infirmary = "infirmary";

    /// <summary>Gets the id of the radio room. It has no effect beyond its defense: specialists need only the Communications source.</summary>
    public static readonly string RadioRoom = "radioroom";

    /// <summary>Gets the id of the laboratory, where zombie powers are researched.</summary>
    public static readonly string Laboratory = "laboratory";

    public static readonly string HeavyArmory = "heavyarmory";

    /// <summary>Gets the id of the foundry: large structure recipes and the prerequisite of the boatyard.</summary>
    public static readonly string Foundry = "foundry";

    /// <summary>Handcars on cleared subway lines; built with an engineer specialist.</summary>
    public static readonly string Handcar = "handcar";

    /// <summary>Sewer boats for the large sewers; built with an engineer specialist.</summary>
    public static readonly string Boatyard = "boatyard";

    /// <summary>Gets the id of the vehicle bay: a vehicle for street travel, burning fuel.</summary>
    public static readonly string VehicleBay = "vehiclebay";

    /// <summary>Gets the id of the vehicle upgrade: a faster vehicle.</summary>
    public static readonly string VehicleUpgrade = "vehicleupgrade";

    public static readonly string BeaconTower = "beacontower";

    public static readonly string SirenArray = "sirenarray";

    public static readonly string BeaconLink = "beaconlink";

    public static IReadOnlyList<BaseProject> All { get; } =
    [
        new() { Id = Kitchen, Name = "Kitchen", Requires = SourceKind.Food, Description = "Cook meals and soups from raw food.", Cost = new() { ["planks"] = 4, ["scrap"] = 2, ["nails"] = 4 } },
        new() { Id = Garden, Name = "Garden Beds", Requires = SourceKind.Food, Description = "Grows a can of beans for the storage every few minutes.", Cost = new() { ["planks"] = 4, ["cloth"] = 4 } },
        new() { Id = FuelStore, Name = "Fuel Store", Requires = SourceKind.Fuel, Description = "Safe storage for fuel, so fuel based gear can be made.", Cost = new() { ["scrap"] = 5, ["planks"] = 3 } },
        new() { Id = Windows, Name = "Barricaded Windows", Requires = SourceKind.Materials, Description = "Raiders have a harder time getting in.", Cost = new() { ["planks"] = 5, ["nails"] = 5 }, Defense = 2 },
        new() { Id = Palisade, Name = "Palisade", Requires = SourceKind.Materials, Description = "A wall of sharpened timber around the base.", Cost = new() { ["planks"] = 6, ["nails"] = 6, ["scrap"] = 3 }, Defense = 3, Threat = 2 },
        new() { Id = WatchPost, Name = "Watch Post", Requires = SourceKind.Materials, Description = "Guards see raids coming and hit harder.", Cost = new() { ["planks"] = 4, ["scrap"] = 4, ["nails"] = 4 }, Defense = 2 },
        new() { Id = Armory, Name = "Armory", Requires = SourceKind.LightWeapons, Description = "Racks for guard gear and sturdier weapons.", Cost = new() { ["scrap"] = 5, ["planks"] = 4, ["nails"] = 4 }, Defense = 3, Threat = 2 },
        new() { Id = Purifier, Name = "Water Purifier", Requires = SourceKind.Water, Description = "Makes dirty water safe to drink.", Cost = new() { ["scrap"] = 4, ["cloth"] = 4, ["planks"] = 3 } },
        new() { Id = Workbench, Name = "Advanced Workbench", Requires = SourceKind.Parts, Description = "Advanced recipes, and weapons can be repaired at the base.", Cost = new() { ["scrap"] = 7, ["nails"] = 5, ["planks"] = 5 }, Threat = 2 },
        new() { Id = Generator, Name = "Generator", Requires = SourceKind.Power, Description = "Lights the inside of the base building.", Cost = new() { ["generatorpart"] = 1, ["scrap"] = 5, ["wire"] = 3, ["fuel"] = 2, ["fittings"] = 2 } },
        new() { Id = ElectricFence, Name = "Electric Fence", Requires = SourceKind.Power, Description = "A live fence around the base. Defense +4.", Cost = new() { ["wire"] = 6, ["battery"] = 3, ["scrap"] = 6, ["planks"] = 5 }, Defense = 4 },
        new() { Id = Turret, Name = "Powered Turret", Requires = SourceKind.Power, Description = "A turret that sweeps the approach. Defense +5.", Cost = new() { ["turretkit"] = 1, ["gears"] = 2, ["electronics"] = 2, ["sheet"] = 2 }, Defense = 5, Threat = 2 },
        new() { Id = Infirmary, Name = "Infirmary", Requires = SourceKind.Medicine, Description = "Medics heal twice as fast and players who die in the base come back there.", Cost = new() { ["sheet"] = 2, ["planks"] = 5, ["cloth"] = 8, ["antiseptic"] = 4, ["medkit"] = 1 } },
        new() { Id = RadioRoom, Name = "Radio Room", Requires = SourceKind.Communications, Description = "A manned radio set. Guards get a warning of raids (defense +1).", Cost = new() { ["radiopart"] = 2, ["electronics"] = 4, ["wire"] = 5, ["planks"] = 3 }, Defense = 1 },
        new() { Id = Laboratory, Name = "Laboratory", Requires = SourceKind.Labs, NeedsSpecialist = Specialist.Scientist, Description = "Zombie power research, run by the scientist.", Cost = new() { ["electronics"] = 4, ["chemicals"] = 3, ["bottle"] = 5, ["sheet"] = 2, ["wire"] = 4 }, Threat = 2 },
        new() { Id = HeavyArmory, Name = "Heavy Armory", Requires = SourceKind.HeavyWeapons, Description = "Heavy guard gear and heavy recipes. Defense +6.", Cost = new() { ["sheet"] = 3, ["bricks"] = 4, ["scrap"] = 8, ["gears"] = 3 }, Defense = 6, Threat = 3 },
        new() { Id = Foundry, Name = "Foundry", Requires = SourceKind.HeavyIndustry, Description = "Casts large structures. The boatyard is built on it.", Cost = new() { ["bricks"] = 5, ["scrap"] = 9, ["sheet"] = 3, ["fuel"] = 2 }, Threat = 2 },
        new() { Id = Handcar, Name = "Handcar Line", Requires = SourceKind.Parts, NeedsSpecialist = Specialist.Engineer, Description = "Handcars on the cleared subway lines: players move faster along the tunnels.", Cost = new() { ["gears"] = 3, ["scrap"] = 8, ["planks"] = 5, ["springs"] = 2, ["railoil"] = 2 } },
        new() { Id = Boatyard, Name = "Boatyard", Requires = SourceKind.HeavyIndustry, NeedsSpecialist = Specialist.Engineer, NeedsProject = Foundry, Description = "Sewer boats for the large sewers.", Cost = new() { ["planks"] = 10, ["sheet"] = 2, ["rope"] = 5, ["fittings"] = 5, ["fuel"] = 2 }, Threat = 2 },
        new() { Id = VehicleBay, Name = "Vehicle Bay", Requires = SourceKind.Fuel, Description = "A vehicle for the streets of the suburbs and midtown: players and the party move 1.5 times as fast there. It burns a fuel can every 400 seconds of driving.", Cost = new() { ["scrap"] = 5, ["planks"] = 4, ["nails"] = 4, ["fuel"] = 4 } },
        new() { Id = VehicleUpgrade, Name = "Vehicle Upgrade", Requires = SourceKind.Parts, NeedsProject = VehicleBay, AlsoNeedsProject = Workbench, Description = "Tuned engine and tires: street travel is 1.8 times as fast.", Cost = new() { ["gears"] = 2, ["springs"] = 2, ["scrap"] = 6, ["fittings"] = 2 } },
        new() { Id = BeaconTower, Name = "Beacon Tower", Requires = SourceKind.HeavyConstruction, Description = "The tower of the beacon. A huge project that draws raiders.", Cost = new() { ["bricks"] = 12, ["sheet"] = 7, ["scrap"] = 14, ["gears"] = 6 }, Threat = 4 },
        new() { Id = SirenArray, Name = "Siren Array", Requires = SourceKind.AlarmHardware, Description = "The siren and signal of the beacon. A huge project that draws raiders.", Cost = new() { ["electronics"] = 8, ["wire"] = 8, ["gears"] = 5, ["sheet"] = 3 }, Threat = 4 },
        new() { Id = BeaconLink, Name = "Beacon Power Link", Requires = SourceKind.BeaconPower, Description = "Feeds the beacon its power. A huge project that draws raiders.", Cost = new() { ["electronics"] = 8, ["wire"] = 8, ["battery"] = 8, ["fittings"] = 5 }, Threat = 4 },
    ];

    /// <summary>Returns the number of built beacon parts: tower, siren array and power link.</summary>
    public static int BeaconCount(IEnumerable<string> built)
        => built.Count(id => id == BeaconTower || id == SirenArray || id == BeaconLink);

    /// <summary>Returns a project by id, or null.</summary>
    public static BaseProject? Find(string id)
        => All.FirstOrDefault(p => p.Id == id);

    /// <summary>Returns the total defense of a set of built projects.</summary>
    public static int Defense(IEnumerable<string> built)
        => built.Select(Find).Sum(p => p?.Defense ?? 0);

    /// <summary>Returns the total threat of a set of built projects; a bare base has none.</summary>
    public static int Threat(IEnumerable<string> built)
        => built.Select(Find).Sum(p => p?.Threat ?? 0);
}
