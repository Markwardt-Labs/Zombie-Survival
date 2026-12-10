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

    /// <summary>Gets the id of the smokehouse: smoked fish and a little more food from every harvest.</summary>
    public static readonly string Smokehouse = "smokehouse";

    /// <summary>Gets the id of the lookout post: a higher watch on the base.</summary>
    public static readonly string Lookout = "lookout";

    /// <summary>Gets the id of the greenhouse: more beans and some herbs from every harvest.</summary>
    public static readonly string Greenhouse = "greenhouse";

    /// <summary>Gets the id of the rain collector: clean water for the storage.</summary>
    public static readonly string RainCollector = "raincollector";

    /// <summary>Gets the id of the training yard: guards drill and the base defends better.</summary>
    public static readonly string TrainingYard = "trainingyard";

    /// <summary>Gets the id of the tool wall: everything has its place, so crafting wastes less.</summary>
    public static readonly string ToolWall = "toolwall";

    /// <summary>Gets the id of the recovery ward: beds for the medics, who heal half as fast again.</summary>
    public static readonly string RecoveryWard = "recoveryward";

    /// <summary>Gets the id of the repair rack: repairs at the bench cost one scrap and repair kits restore a quarter more.</summary>
    public static readonly string RepairRack = "repairrack";

    /// <summary>Gets the id of the kennel: every guard dog counts for twice the raid defense.</summary>
    public static readonly string Kennel = "kennel";

    /// <summary>Gets the id of the bunk room: two more survivors fit in the base.</summary>
    public static readonly string BunkRoom = "bunkroom";

    /// <summary>Gets the id of the watchtower: the journal map tells how thick the dead are in the districts the players have walked.</summary>
    public static readonly string Watchtower = "watchtower";

    /// <summary>Gets the id of the rain barrel network: more clean water with every harvest, much more in the rain.</summary>
    public static readonly string RainNetwork = "rainnetwork";

    /// <summary>Gets the id of the salvage yard: scrap and a few parts from the wrecks people tow in.</summary>
    public static readonly string SalvageYard = "salvageyard";

    /// <summary>Gets the id of the sentry bell: the base hears a raid coming ten seconds earlier.</summary>
    public static readonly string SentryBell = "sentrybell";

    /// <summary>Gets the id of the trap shed: two more traps can be kept out by every player.</summary>
    public static readonly string TrapShed = "trapshed";

    /// <summary>Gets the id of the hearth room: hot cups and meals last half again as long.</summary>
    public static readonly string HearthRoom = "hearthroom";

    /// <summary>Gets the id of the dressing station: a cut bleeds for a third less time.</summary>
    public static readonly string DressingStation = "dressingstation";

    /// <summary>Gets the id of the forge: hot metal for blades, axes and plate.</summary>
    public static readonly string Forge = "forge";

    /// <summary>Gets the id of the loom: cloth work for coats, nets and padding.</summary>
    public static readonly string Loom = "loom";

    /// <summary>Gets the id of the courier post: jobs from the board last a day longer and one more can be kept.</summary>
    public static readonly string CourierPost = "courierpost";

    /// <summary>Gets the id of the apiary: a little honey with every harvest.</summary>
    public static readonly string Apiary = "apiary";

    /// <summary>Gets the id of the root cellar: a few more beans with every harvest.</summary>
    public static readonly string RootCellar = "rootcellar";

    /// <summary>Gets the id of the whetstone bench: melee weapons wear slower.</summary>
    public static readonly string WhetstoneBench = "whetstonebench";

    /// <summary>Gets the id of the armor rack: worn armor wears slower.</summary>
    public static readonly string ArmorRack = "armorrack";

    /// <summary>Gets the id of the apothecary shelf: medicine heals a tenth more.</summary>
    public static readonly string ApothecaryShelf = "apothecaryshelf";

    /// <summary>Gets the id of the training dummy: skills grow a tenth faster.</summary>
    public static readonly string TrainingDummy = "trainingdummy";

    /// <summary>Gets the id of the lantern rack: flashlights burn a quarter longer.</summary>
    public static readonly string LanternRack = "lanternrack";

    /// <summary>Gets the id of the floodlights: a lit yard that adds to the defense and quiets the night.</summary>
    public static readonly string Floodlights = "floodlights";

    /// <summary>Gets the id of the market stall: strangers and traders stay longer.</summary>
    public static readonly string MarketStall = "marketstall";

    /// <summary>Gets the id of the rest cots: a bedroll rest heals a quarter more.</summary>
    public static readonly string RestCots = "restcots";

    /// <summary>Gets the id of the farm expansion, a project for after the beacon: much more food and herbs with every harvest.</summary>
    public static readonly string FarmExpansion = "farmexpansion";

    /// <summary>Gets the id of the radio network, a project for after the beacon: traders and strangers come more often.</summary>
    public static readonly string RadioNetwork = "radionetwork";

    /// <summary>Gets the id of the garrison, a project for after the beacon: guards earn ranks from the raids they hold.</summary>
    public static readonly string Garrison = "garrison";

    /// <summary>Gets the id of the drying rack: wet coats and cold hands dry by the door, so rain and cold cost a tenth less breath.</summary>
    public static readonly string DryingRack = "dryingrack";

    /// <summary>Gets the id of the cider press: a little hard cider with every harvest.</summary>
    public static readonly string CiderPress = "ciderpress";

    /// <summary>Gets the id of the salt box: a little salt pork with every harvest.</summary>
    public static readonly string SaltBox = "saltbox";

    /// <summary>Gets the id of the hen house: a few eggs with every harvest.</summary>
    public static readonly string HenHouse = "henhouse";

    /// <summary>Gets the id of the potato bed: a few potatoes with every harvest.</summary>
    public static readonly string PotatoBed = "potatobed";

    /// <summary>Gets the id of the bake oven: a little flour with every harvest.</summary>
    public static readonly string BakeOven = "bakeoven";

    /// <summary>Gets the id of the cold larder: keeps food cool without a generator.</summary>
    public static readonly string ColdLarder = "coldlarder";

    /// <summary>Gets the id of the feast table: feasts come twice as often and lift the base more.</summary>
    public static readonly string FeastTable = "feasttable";

    /// <summary>Gets the id of the memorial: a funeral lifts the base a little.</summary>
    public static readonly string Memorial = "memorial";

    /// <summary>Gets the id of the bunk curtains: rivals have fewer fights.</summary>
    public static readonly string BunkCurtains = "bunkcurtains";

    /// <summary>Gets the id of the trade board: traders more often bring a special from their region.</summary>
    public static readonly string TradeBoard = "tradeboard";

    /// <summary>Gets the id of the dog run: a companion dog sniffs out hidden stashes from a quarter further.</summary>
    public static readonly string DogRun = "dogrun";

    /// <summary>Gets the id of the gatehouse: callers come a little more often and an inspection needs less defense to pass.</summary>
    public static readonly string Gatehouse = "gatehouse";

    /// <summary>Gets the id of the quiet room: quiet days come more often.</summary>
    public static readonly string QuietRoom = "quietroom";

    /// <summary>Gets the id of the pike rack: guards hold the gate with reach (defense +2).</summary>
    public static readonly string PikeRack = "pikerack";

    /// <summary>Gets the id of the herb loft: a little chamomile with every harvest.</summary>
    public static readonly string HerbLoft = "herbloft";

    public static readonly string BeaconTower = "beacontower";

    public static readonly string SirenArray = "sirenarray";

    public static readonly string BeaconLink = "beaconlink";

    public static IReadOnlyList<BaseProject> All { get; } =
    [
        new() { Id = Kitchen, Name = "Kitchen", Requires = SourceKind.Food, Description = "Cook meals and soups from raw food.", Cost = new() { ["planks"] = 4, ["scrap"] = 2, ["nails"] = 4 } },
        new() { Id = Garden, Name = "Garden Beds", Requires = SourceKind.Food, Description = "Grows a can of beans for the storage every few minutes.", Cost = new() { ["planks"] = 4, ["cloth"] = 4 } },
        new() { Id = FuelStore, Name = "Fuel Store", Requires = SourceKind.Fuel, Description = "Safe storage for fuel, so fuel based gear can be made.", Cost = new() { ["scrap"] = 5, ["planks"] = 3 } },
        new() { Id = Windows, Name = "Barricaded Windows", Requires = SourceKind.Materials, Description = "Raiders have a harder time getting in.", Cost = new() { ["planks"] = 4, ["nails"] = 5 }, Defense = 2 },
        new() { Id = Palisade, Name = "Palisade", Requires = SourceKind.Materials, Description = "A wall of sharpened timber around the base.", Cost = new() { ["planks"] = 5, ["nails"] = 6, ["scrap"] = 3 }, Defense = 3, Threat = 2 },
        new() { Id = WatchPost, Name = "Watch Post", Requires = SourceKind.Materials, Description = "A raised post for the guards, who hold the base better from it (defense +2).", Cost = new() { ["planks"] = 3, ["scrap"] = 4, ["nails"] = 4 }, Defense = 2 },
        new() { Id = Armory, Name = "Armory", Requires = SourceKind.LightWeapons, Description = "Racks for guard gear and sturdier weapons.", Cost = new() { ["scrap"] = 5, ["planks"] = 4, ["nails"] = 4 }, Defense = 3, Threat = 2 },
        new() { Id = Purifier, Name = "Water Purifier", Requires = SourceKind.Water, Description = "Makes dirty water safe to drink.", Cost = new() { ["scrap"] = 4, ["cloth"] = 4, ["planks"] = 3 } },
        new() { Id = Workbench, Name = "Advanced Workbench", Requires = SourceKind.Parts, Description = "Advanced recipes, and weapons can be repaired at the base.", Cost = new() { ["scrap"] = 7, ["nails"] = 5, ["planks"] = 5 }, Threat = 2 },
        new() { Id = Generator, Name = "Generator", Requires = SourceKind.Power, Description = "Lights the inside of the base building.", Cost = new() { ["generatorpart"] = 1, ["scrap"] = 5, ["wire"] = 3, ["fuel"] = 2, ["fittings"] = 2 } },
        new() { Id = ElectricFence, Name = "Electric Fence", Requires = SourceKind.Power, Description = "A live fence around the base. Defense +4.", Cost = new() { ["wire"] = 6, ["battery"] = 3, ["scrap"] = 6, ["planks"] = 5 }, Defense = 4 },
        new() { Id = Turret, Name = "Powered Turret", Requires = SourceKind.Power, Description = "A turret that sweeps the approach. Defense +5.", Cost = new() { ["turretkit"] = 1, ["gears"] = 2, ["electronics"] = 2, ["sheet"] = 2 }, Defense = 5, Threat = 2 },
        new() { Id = Infirmary, Name = "Infirmary", Requires = SourceKind.Medicine, Description = "Medics heal twice as fast and players who die in the base come back there.", Cost = new() { ["sheet"] = 2, ["planks"] = 5, ["cloth"] = 8, ["antiseptic"] = 4, ["medkit"] = 1 } },
        new() { Id = RadioRoom, Name = "Radio Room", Requires = SourceKind.Communications, Description = "A manned radio set that keeps the guards in the know (defense +1).", Cost = new() { ["radiopart"] = 2, ["electronics"] = 4, ["wire"] = 5, ["planks"] = 3 }, Defense = 1 },
        new() { Id = Laboratory, Name = "Laboratory", Requires = SourceKind.Labs, NeedsSpecialist = Specialist.Scientist, Description = "Zombie power research, run by the scientist.", Cost = new() { ["electronics"] = 4, ["chemicals"] = 3, ["bottle"] = 5, ["sheet"] = 2, ["wire"] = 4 }, Threat = 2 },
        new() { Id = HeavyArmory, Name = "Heavy Armory", Requires = SourceKind.HeavyWeapons, Description = "Heavy guard gear and heavy recipes. Defense +6.", Cost = new() { ["sheet"] = 3, ["bricks"] = 4, ["scrap"] = 8, ["gears"] = 3 }, Defense = 6, Threat = 3 },
        new() { Id = Foundry, Name = "Foundry", Requires = SourceKind.HeavyIndustry, Description = "Casts large structures. The boatyard is built on it.", Cost = new() { ["bricks"] = 5, ["scrap"] = 9, ["sheet"] = 3, ["fuel"] = 2 }, Threat = 2 },
        new() { Id = Handcar, Name = "Handcar Line", Requires = SourceKind.Parts, NeedsSpecialist = Specialist.Engineer, Description = "Handcars on the cleared subway lines: players move faster along the tunnels.", Cost = new() { ["gears"] = 3, ["scrap"] = 8, ["planks"] = 5, ["springs"] = 2, ["railoil"] = 2 } },
        new() { Id = Boatyard, Name = "Boatyard", Requires = SourceKind.HeavyIndustry, NeedsSpecialist = Specialist.Engineer, NeedsProject = Foundry, Description = "Sewer boats for the large sewers.", Cost = new() { ["planks"] = 10, ["sheet"] = 2, ["rope"] = 5, ["fittings"] = 5, ["fuel"] = 2 }, Threat = 2 },
        new() { Id = VehicleBay, Name = "Vehicle Bay", Requires = SourceKind.Fuel, Description = "A vehicle for the streets of the suburbs and midtown: players and the party move 1.5 times as fast there. It burns a fuel can every 400 seconds of driving.", Cost = new() { ["scrap"] = 5, ["planks"] = 3, ["nails"] = 4, ["fuel"] = 4 } },
        new() { Id = VehicleUpgrade, Name = "Vehicle Upgrade", Requires = SourceKind.Parts, NeedsProject = VehicleBay, AlsoNeedsProject = Workbench, Description = "Tuned engine and tires: street travel is 1.8 times as fast.", Cost = new() { ["gears"] = 2, ["springs"] = 2, ["scrap"] = 6, ["fittings"] = 2 } },
        new() { Id = Smokehouse, Name = "Smokehouse", Requires = SourceKind.Food, NeedsProject = Kitchen, Optional = true, Description = "Smokes fish into food that keeps, and adds a quarter bean to every harvest.", Cost = new() { ["planks"] = 5, ["bricks"] = 4, ["scrap"] = 2, ["nails"] = 3 } },
        new() { Id = Greenhouse, Name = "Greenhouse", Requires = SourceKind.Food, NeedsProject = Garden, Optional = true, Description = "Plastic and glass over the beds: half a bean more to every harvest and herbs now and then.", Cost = new() { ["planks"] = 5, ["cloth"] = 6, ["nails"] = 4, ["scrap"] = 2 } },
        new() { Id = Lookout, Name = "Lookout Post", Requires = SourceKind.Materials, NeedsProject = WatchPost, Optional = true, Description = "A taller platform on the watch post. Guards see raiders earlier and warn of a raid five seconds sooner (defense +2).", Cost = new() { ["planks"] = 5, ["scrap"] = 3, ["nails"] = 5, ["cloth"] = 2 }, Defense = 2 },
        new() { Id = TrainingYard, Name = "Training Yard", Requires = SourceKind.LightWeapons, NeedsProject = Armory, Optional = true, Description = "Guards drill with sandbags and dummies (defense +2).", Cost = new() { ["planks"] = 4, ["scrap"] = 4, ["cloth"] = 4, ["rope"] = 2 }, Defense = 2 },
        new() { Id = RainCollector, Name = "Rain Collector", Requires = SourceKind.Water, Optional = true, Description = "Gutters and barrels. Fills the storage with clean water, twice as fast in the rain.", Cost = new() { ["planks"] = 3, ["scrap"] = 4, ["cloth"] = 3, ["fittings"] = 2 } },
        new() { Id = ToolWall, Name = "Tool Wall", Requires = SourceKind.Parts, NeedsProject = Workbench, Optional = true, Description = "Pegboards and labelled bins. Crafting keeps the materials 8 percent more often.", Cost = new() { ["planks"] = 4, ["scrap"] = 6, ["nails"] = 4, ["gears"] = 2 } },
        new() { Id = RecoveryWard, Name = "Recovery Ward", Requires = SourceKind.Medicine, NeedsProject = Infirmary, Optional = true, Description = "Real beds for the hurt: medics heal half as fast again.", Cost = new() { ["planks"] = 6, ["cloth"] = 8, ["sheet"] = 2, ["bandage"] = 6, ["antiseptic"] = 3 } },
        new() { Id = RepairRack, Name = "Repair Rack", Requires = SourceKind.Parts, NeedsProject = Workbench, Optional = true, Description = "Vises, files and a rack of spare grips. Repairs at the bench cost one scrap, and repair kits restore a quarter more.", Cost = new() { ["planks"] = 4, ["scrap"] = 5, ["nails"] = 4, ["tape"] = 2 } },
        new() { Id = Kennel, Name = "Kennel", Requires = SourceKind.Food, NeedsProject = Kitchen, Optional = true, Description = "Straw, a roof and a water bowl by the gate. Every fed guard dog counts for twice the raid defense.", Cost = new() { ["planks"] = 5, ["nails"] = 4, ["scrap"] = 2, ["rope"] = 2 } },
        new() { Id = BunkRoom, Name = "Bunk Room", Requires = SourceKind.Materials, NeedsProject = Windows, Optional = true, Description = "Stacked bunks in a back room. Two more survivors fit in the base.", Cost = new() { ["planks"] = 6, ["cloth"] = 8, ["nails"] = 4, ["rope"] = 2 } },
        new() { Id = Watchtower, Name = "Watchtower", Requires = SourceKind.Materials, NeedsProject = Lookout, Optional = true, Description = "A tall frame over the roofline with a spyglass. The journal map tells how thick the dead are in every district you have walked (defense +1).", Cost = new() { ["planks"] = 8, ["nails"] = 6, ["rope"] = 3, ["scrap"] = 3, ["glass"] = 2 }, Defense = 1 },
        new() { Id = RainNetwork, Name = "Rain Barrel Network", Requires = SourceKind.Water, NeedsProject = RainCollector, Optional = true, Description = "Barrels at every downspout joined by hose. Clean water comes in with every harvest, three times as fast in the rain.", Cost = new() { ["planks"] = 4, ["fittings"] = 4, ["scrap"] = 4, ["tape"] = 3 } },
        new() { Id = SalvageYard, Name = "Salvage Yard", Requires = SourceKind.Parts, NeedsProject = Workbench, Optional = true, Description = "A fenced corner where wrecks are stripped. A little scrap with every harvest, and now and then a gear or a fitting.", Cost = new() { ["planks"] = 5, ["scrap"] = 6, ["nails"] = 4, ["rope"] = 2, ["sheet"] = 1 } },
        new() { Id = SentryBell, Name = "Sentry Bell", Requires = SourceKind.Materials, NeedsProject = WatchPost, Optional = true, Description = "A ship's bell on the roof, rung by whoever sees them first. Everyone hears a raid coming ten seconds sooner.", Cost = new() { ["planks"] = 3, ["scrap"] = 4, ["rope"] = 2, ["nails"] = 3 } },
        new() { Id = TrapShed, Name = "Trap Shed", Requires = SourceKind.Parts, NeedsProject = Workbench, Optional = true, Description = "A bench for wire, glass and springs. Every player can keep eight traps out instead of six.", Cost = new() { ["planks"] = 4, ["scrap"] = 5, ["wire"] = 3, ["nails"] = 4 } },
        new() { Id = HearthRoom, Name = "Hearth Room", Requires = SourceKind.Food, NeedsProject = Kitchen, Optional = true, Description = "A stove and a few chairs. Hot cups and meals keep their warmth and their effect half again as long.", Cost = new() { ["planks"] = 4, ["bricks"] = 3, ["cloth"] = 4, ["scrap"] = 3 } },
        new() { Id = DressingStation, Name = "Dressing Station", Requires = SourceKind.Medicine, NeedsProject = Infirmary, Optional = true, Description = "A clean table, a lamp and a basin by the door. A cut from the dead bleeds for a third less time.", Cost = new() { ["planks"] = 3, ["cloth"] = 6, ["antiseptic"] = 3, ["bandage"] = 4 } },
        new() { Id = Forge, Name = "Forge", Requires = SourceKind.Parts, NeedsProject = Workbench, AlsoNeedsProject = FuelStore, Optional = true, Description = "A brick hearth, bellows and an anvil. Blades, axes and plate can be made here.", Cost = new() { ["bricks"] = 5, ["scrap"] = 7, ["gears"] = 2, ["fuel"] = 2 } },
        new() { Id = Loom, Name = "Loom", Requires = SourceKind.Materials, NeedsProject = Workbench, Optional = true, Description = "A frame loom and a sewing table. Coats, nets and padding can be made here.", Cost = new() { ["planks"] = 5, ["rope"] = 3, ["cloth"] = 6, ["nails"] = 3, ["gears"] = 1 } },
        new() { Id = CourierPost, Name = "Courier Post", Requires = SourceKind.Communications, NeedsProject = RadioRoom, Optional = true, Description = "Pigeonholes and a map table by the radio. Jobs from the contract board last a day longer, and one more can be kept at a time.", Cost = new() { ["planks"] = 3, ["wire"] = 3, ["electronics"] = 1, ["tape"] = 2 } },
        new() { Id = Apiary, Name = "Apiary", Requires = SourceKind.Food, NeedsProject = Garden, Optional = true, Description = "Hives along the fence. A little honey with every harvest.", Cost = new() { ["planks"] = 4, ["cloth"] = 3, ["nails"] = 3, ["tape"] = 1 } },
        new() { Id = RootCellar, Name = "Root Cellar", Requires = SourceKind.Food, NeedsProject = Kitchen, Optional = true, Description = "A cool pit under the kitchen. Beans keep and a few more come in with every harvest.", Cost = new() { ["planks"] = 5, ["bricks"] = 3, ["nails"] = 3, ["rope"] = 1 } },
        new() { Id = WhetstoneBench, Name = "Whetstone Bench", Requires = SourceKind.Parts, NeedsProject = Workbench, Optional = true, Description = "A wet stone and a leather strop by the door. Melee weapons wear a seventh slower.", Cost = new() { ["planks"] = 3, ["scrap"] = 4, ["cloth"] = 2, ["nails"] = 2 } },
        new() { Id = ArmorRack, Name = "Armor Rack", Requires = SourceKind.LightWeapons, NeedsProject = Armory, Optional = true, Description = "Padded stands that keep plates dry and straps oiled. Worn armor wears a fifth slower.", Cost = new() { ["planks"] = 4, ["scrap"] = 3, ["cloth"] = 3, ["rope"] = 1 } },
        new() { Id = ApothecaryShelf, Name = "Apothecary Shelf", Requires = SourceKind.Medicine, NeedsProject = Infirmary, Optional = true, Description = "Labelled jars and a ledger. Medicine heals a tenth more.", Cost = new() { ["planks"] = 3, ["glass"] = 3, ["cloth"] = 3, ["tape"] = 2 } },
        new() { Id = TrainingDummy, Name = "Training Dummy", Requires = SourceKind.LightWeapons, NeedsProject = TrainingYard, Optional = true, Description = "A stuffed post with a painted target. Every skill grows a tenth faster.", Cost = new() { ["planks"] = 4, ["cloth"] = 5, ["rope"] = 2, ["nails"] = 2 } },
        new() { Id = LanternRack, Name = "Lantern Rack", Requires = SourceKind.Fuel, NeedsProject = FuelStore, Optional = true, Description = "Trimmed wicks and a tin of oil by the door. Flashlights burn a quarter longer.", Cost = new() { ["planks"] = 3, ["scrap"] = 3, ["tape"] = 2, ["cloth"] = 2 } },
        new() { Id = Floodlights, Name = "Floodlights", Requires = SourceKind.Power, NeedsProject = Generator, Optional = true, Description = "Lamps on poles around the yard. The base defends a little better (defense +2) and the night around it is quieter.", Cost = new() { ["planks"] = 3, ["wire"] = 3, ["scrap"] = 3, ["glass"] = 2 }, Defense = 2 },
        new() { Id = MarketStall, Name = "Market Stall", Requires = SourceKind.Communications, NeedsProject = RadioRoom, Optional = true, Description = "A trestle table and a painted sign by the gate. Strangers and traders stay half again as long.", Cost = new() { ["planks"] = 3, ["cloth"] = 4, ["rope"] = 1, ["nails"] = 2 } },
        new() { Id = RestCots, Name = "Rest Cots", Requires = SourceKind.Materials, NeedsProject = BunkRoom, Optional = true, Description = "Real cots and clean sheets. A rest on a bedroll heals a quarter more.", Cost = new() { ["planks"] = 4, ["cloth"] = 6, ["sheet"] = 1, ["rope"] = 1 } },
        new() { Id = FarmExpansion, Name = "Farm Expansion", Requires = SourceKind.Food, NeedsProject = Greenhouse, Optional = true, PostVictory = true, Description = "The neighbouring lots turned over and fenced. After the beacon: a good deal more beans and herbs with every harvest.", Cost = new() { ["planks"] = 6, ["nails"] = 4, ["rope"] = 3, ["fittings"] = 2, ["scrap"] = 3 } },
        new() { Id = RadioNetwork, Name = "Radio Network", Requires = SourceKind.Communications, NeedsProject = CourierPost, Optional = true, PostVictory = true, Description = "Repeaters on the roofs and a nightly broadcast. After the beacon: traders and strangers come more often.", Cost = new() { ["wire"] = 4, ["electronics"] = 2, ["planks"] = 3, ["tape"] = 2 } },
        new() { Id = Garrison, Name = "Garrison", Requires = SourceKind.LightWeapons, NeedsProject = TrainingYard, Optional = true, PostVictory = true, Description = "A roll, a board of ranks and a bell for the changing of the guard. After the beacon: every few raids held earn the guards a rank, and each rank adds one to the defense.", Cost = new() { ["planks"] = 4, ["cloth"] = 4, ["scrap"] = 3, ["rope"] = 2 } },
        new() { Id = DryingRack, Name = "Drying Rack", Requires = SourceKind.Materials, NeedsProject = Loom, Optional = true, Threat = 0, Description = "Pegs and a line by the stove. Wet coats dry by the door, so rain and cold cost a tenth less breath.", Cost = new() { ["planks"] = 3, ["rope"] = 2, ["cloth"] = 2, ["nails"] = 2 } },
        new() { Id = CiderPress, Name = "Cider Press", Requires = SourceKind.Food, NeedsProject = RootCellar, Optional = true, Threat = 0, Description = "A screw press and a barrel in the cellar. A little hard cider with every harvest.", Cost = new() { ["planks"] = 5, ["scrap"] = 3, ["bricks"] = 2, ["nails"] = 3 } },
        new() { Id = SaltBox, Name = "Salt Box", Requires = SourceKind.Food, NeedsProject = Smokehouse, Optional = true, Threat = 0, Description = "A lidded bin of coarse salt beside the smoke. A little salt pork with every harvest.", Cost = new() { ["planks"] = 4, ["bricks"] = 3, ["scrap"] = 2 } },
        new() { Id = DogRun, Name = "Dog Run", Requires = SourceKind.Food, NeedsProject = Kennel, Optional = true, Threat = 0, Description = "A fenced strip along the yard with posts to sniff. A companion dog finds hidden stashes from a quarter further.", Cost = new() { ["planks"] = 4, ["rope"] = 2, ["nails"] = 3, ["scrap"] = 2 } },
        new() { Id = Gatehouse, Name = "Gatehouse", Requires = SourceKind.Materials, NeedsProject = Lookout, Optional = true, Threat = 0, Description = "A little hut by the gate with a bell and a ledger. Callers come a little more often, and an inspection needs less defense to pass.", Cost = new() { ["planks"] = 5, ["nails"] = 4, ["scrap"] = 3, ["rope"] = 2 } },
        new() { Id = QuietRoom, Name = "Quiet Room", Requires = SourceKind.Materials, NeedsProject = RestCots, Optional = true, Threat = 0, Description = "A back room with rugs on the floor and felt on the door. Quiet days come more often.", Cost = new() { ["planks"] = 4, ["cloth"] = 6, ["nails"] = 2 } },
        new() { Id = PikeRack, Name = "Pike Rack", Requires = SourceKind.LightWeapons, NeedsProject = TrainingYard, Optional = true, Threat = 0, Description = "Long poles in a rack by the gate. Guards hold the gate with reach (defense +2).", Cost = new() { ["planks"] = 4, ["scrap"] = 4, ["rope"] = 2, ["nails"] = 3 }, Defense = 2 },
        new() { Id = HerbLoft, Name = "Herb Loft", Requires = SourceKind.Medicine, NeedsProject = ApothecaryShelf, Optional = true, Threat = 0, Description = "Bunches hung to dry under the roof. A little chamomile with every harvest.", Cost = new() { ["planks"] = 3, ["cloth"] = 3, ["glass"] = 2, ["rope"] = 1 } },
        new() { Id = HenHouse, Name = "Hen House", Requires = SourceKind.Food, NeedsProject = Garden, Optional = true, Threat = 0, Description = "A coop of scrap wood and wire mesh. A few eggs with every harvest.", Cost = new() { ["planks"] = 4, ["nails"] = 3, ["rope"] = 1, ["cloth"] = 1 } },
        new() { Id = PotatoBed, Name = "Potato Bed", Requires = SourceKind.Food, NeedsProject = Garden, Optional = true, Threat = 0, Description = "Heaped rows of dark earth along the wall. A few potatoes with every harvest.", Cost = new() { ["planks"] = 4, ["scrap"] = 3, ["cloth"] = 2 } },
        new() { Id = BakeOven, Name = "Bake Oven", Requires = SourceKind.Food, NeedsProject = Kitchen, Optional = true, Threat = 0, Description = "A brick oven and a wooden trough. A little flour with every harvest.", Cost = new() { ["planks"] = 3, ["bricks"] = 4, ["scrap"] = 3 } },
        new() { Id = ColdLarder, Name = "Cold Larder", Requires = SourceKind.Food, NeedsProject = RootCellar, Optional = true, Threat = 0, Description = "Stone shelves, wet sacking and a vent to the north. Eggs, bacon and dishes keep cool without a generator.", Cost = new() { ["planks"] = 4, ["bricks"] = 3, ["cloth"] = 2 } },
        new() { Id = FeastTable, Name = "Feast Table", Requires = SourceKind.Food, NeedsProject = HearthRoom, Optional = true, Threat = 0, Description = "A long table with benches by the hearth. Feasts come twice as often and lift the base a little more.", Cost = new() { ["planks"] = 5, ["nails"] = 3, ["cloth"] = 3 } },
        new() { Id = Memorial, Name = "Memorial", Requires = SourceKind.Materials, NeedsProject = QuietRoom, Optional = true, Threat = 0, Description = "A shelf of candles and names. A funeral at the base lifts the others a little.", Cost = new() { ["planks"] = 3, ["rope"] = 2, ["scrap"] = 2 } },
        new() { Id = BunkCurtains, Name = "Bunk Curtains", Requires = SourceKind.Materials, NeedsProject = BunkRoom, Optional = true, Threat = 0, Description = "Sheets on a wire along the bunks. Rivals have fewer fights.", Cost = new() { ["cloth"] = 6, ["rope"] = 2, ["nails"] = 2 } },
        new() { Id = TradeBoard, Name = "Trade Board", Requires = SourceKind.Communications, NeedsProject = MarketStall, Optional = true, Threat = 0, Description = "A board of chalk prices by the stall. Traders more often bring a special from their region.", Cost = new() { ["planks"] = 4, ["nails"] = 3, ["scrap"] = 3 } },
        new() { Id = BeaconTower, Name = "Beacon Tower", Requires = SourceKind.HeavyConstruction, Description = "The tower of the beacon. A huge project that draws raiders.", Cost = new() { ["bricks"] = 12, ["sheet"] = 7, ["scrap"] = 14, ["gears"] = 6 }, Threat = 4 },
        new() { Id = SirenArray, Name = "Siren Array", Requires = SourceKind.AlarmHardware, Description = "The siren and signal of the beacon. A huge project that draws raiders.", Cost = new() { ["electronics"] = 8, ["wire"] = 8, ["gears"] = 5, ["sheet"] = 3 }, Threat = 4 },
        new() { Id = BeaconLink, Name = "Beacon Power Link", Requires = SourceKind.BeaconPower, Description = "Feeds the beacon its power. A huge project that draws raiders.", Cost = new() { ["electronics"] = 8, ["wire"] = 8, ["battery"] = 8, ["fittings"] = 5 }, Threat = 4 },
    ];

    /// <summary>Gets the ids of the optional projects of the seventh wave.</summary>
    public static IReadOnlyList<string> SeventhIds { get; } = [DryingRack, CiderPress, SaltBox, DogRun, Gatehouse, QuietRoom, PikeRack, HerbLoft];

    /// <summary>Gets the ids of the optional projects of the ninth wave.</summary>
    public static IReadOnlyList<string> NinthIds { get; } = [HenHouse, PotatoBed, BakeOven, ColdLarder, FeastTable, Memorial, BunkCurtains, TradeBoard];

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
