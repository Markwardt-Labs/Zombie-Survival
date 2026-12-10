namespace Markwardt.ZombieSurvival;

/// <summary>The kinds of small scripted vignette that can stand in a street.</summary>
public enum EncounterKind : byte
{
    Traveler = 0,
    Roadblock = 1,
    Dog = 2,
    Looters = 3,
    Radio = 4,
    Shrine = 5,
    Soldier = 6,
    GasLeak = 7,
    PowerLine = 8,
    Shutter = 9,

    /// <summary>A dead courier with a satchel.</summary>
    Courier = 10,

    /// <summary>A hunter's abandoned camp.</summary>
    HunterCamp = 11,

    /// <summary>An abandoned checkpoint with a locked army crate.</summary>
    Checkpoint = 12,

    /// <summary>A survivor stuck in a car.</summary>
    StuckSurvivor = 13,

    /// <summary>Travelers around a fire who trade news for food.</summary>
    Campfire = 14,

    /// <summary>A wall of survivor graffiti that points at a source.</summary>
    Graffiti = 15,

    /// <summary>A barricaded shopkeeper who swaps goods.</summary>
    Shopkeeper = 16,

    /// <summary>A flooded underpass with a boat engine part in the water.</summary>
    FloodedUnderpass = 17,

    /// <summary>A school bus left on the road with children's drawings and a few supplies.</summary>
    SchoolBus = 18,

    /// <summary>A lone musician who plays for food.</summary>
    Musician = 19,

    /// <summary>A mechanic pinned under a car.</summary>
    Mechanic = 20,

    /// <summary>A bake sale table kept up by someone who has not stopped.</summary>
    BakeSale = 21,

    /// <summary>A hunter's blind with a few arrows and blades stashed behind it; the night draws the dead to anyone who rummages.</summary>
    ArcherBlind = 22,

    /// <summary>An old stone well where an empty bottle can be filled.</summary>
    Well = 23,

    /// <summary>A cart that sells hot food for goods by day and is shuttered at night.</summary>
    SoupCart = 24,

    /// <summary>A cyclist's saddlebag beside a wrecked bike, with parts for patching.</summary>
    Cyclist = 25,

    /// <summary>A watcher by a barrel fire who trades what they have seen for something hot, awake only at night.</summary>
    NightWatcher = 26,

    /// <summary>A wounded traveler bleeding by the road who needs a dressing.</summary>
    Bleeding = 27,

    /// <summary>A smith's cart with scrap, nails and sometimes a billhook.</summary>
    ForgeCart = 28,

    /// <summary>A seamstress's trunk of cloth, leather and thread.</summary>
    SeamstressTrunk = 29,

    /// <summary>A children's fort of stones, snacks and a sling.</summary>
    KidsFort = 30,

    /// <summary>A locked box left for someone by someone else; a map fragment and the goods of the district.</summary>
    DeadDrop = 31,

    /// <summary>A fisherman's bucket and nets by a hull on the waterfront.</summary>
    FishermansBucket = 32,

    /// <summary>A herbalist's cart with herbs, tea and salve.</summary>
    HerbalistCart = 33,

    /// <summary>A scrapper's handcart of salvage, bolt cutters now and then.</summary>
    ScrapperCart = 34,

    /// <summary>A torn medic's bag by the curb, with dressings and now and then the bag itself.</summary>
    MedicBag = 35,

    /// <summary>A hunter's drying rack with sausage and rope.</summary>
    DryingRack = 36,

    /// <summary>A row of bee boxes with honey and wax.</summary>
    BeeBoxes = 37,

    /// <summary>A garden shed with tools and a scythe leaning in the corner.</summary>
    GardenShed = 38,

    /// <summary>A coal bin with charcoal and leather.</summary>
    CoalBin = 39,

    /// <summary>A radio crate with batteries, parts and a map.</summary>
    RadioCrate = 40,

    /// <summary>A picnic blanket left under a tree with oat cakes and sweets.</summary>
    PicnicBlanket = 41,

    /// <summary>A bale of raw wool and bolts of cloth under a tarp.</summary>
    WoolBale = 42,

    /// <summary>A crate of stoppered cider bottles in straw.</summary>
    CiderCrate = 43,

    /// <summary>A bundle of long poles lashed together by a wall.</summary>
    PikeBundle = 44,

    /// <summary>A barrel of salt pork and a net hung to dry.</summary>
    SaltBarrel = 45,

    /// <summary>A crate of labelled bottles left behind in a hurry.</summary>
    ApothecaryCrate = 46,

    /// <summary>A tin of pemmican and trail food under a sandbag.</summary>
    PemmicanTin = 47,

    /// <summary>A rack of oiled cloaks and capes by a stall.</summary>
    CloakRack = 48,

    /// <summary>A farmhand's wagon with tools and a basket.</summary>
    FarmhandWagon = 49,

    /// <summary>A small cache of a patrol that never came back.</summary>
    WardenCache = 50,

    /// <summary>A cartwright's bench with half finished tools.</summary>
    CartwrightBench = 51,

    EggBasket = 52,

    PotatoSack = 53,

    ButcherCrate = 54,

    MillerBarrel = 55,

    AbandonedTent = 56,

    HunterCache = 57,

    BoatLocker = 58,

    SaddleBags = 59,

    CookCart = 60,

    HealerBasket = 61,

    MovingBoxes = 62,

    YardSale = 63,

    GnomeShed = 64,

    PicnicBasket = 65,

    WellStash = 66,

    TractorBox = 67,

    BikeBasket = 68,

    PatioCooler = 69,

    SchoolBench = 70,

    HarborLocker = 71,
    /// <summary>A stranded family waiting outside a quarantine fence with their bags.</summary>
    QuarantineFamily = 72,

    /// <summary>An ambulance on its side with a hurt medic against its wheel.</summary>
    TippedAmbulance = 73,

    /// <summary>A refugee bus with a jammed door and a driver warning that they are still inside.</summary>
    RefugeeBus = 74,

    /// <summary>A locked drop crate with a code of three colored buttons.</summary>
    KeypadDrop = 75,

    /// <summary>A shop behind a grille that trades two swaps through its window.</summary>
    WindowShop = 76,

    /// <summary>A dog trapped under a fallen wall.</summary>
    WallDog = 77,

    /// <summary>A loudspeaker truck repeating an evacuation message.</summary>
    LoudspeakerTruck = 78,

    /// <summary>A burning car that water puts out.</summary>
    BurningCar = 79,

    /// <summary>A sniper's abandoned nest with brass and a note.</summary>
    SniperPerch = 80,

    /// <summary>A memorial wall of photographs with a mourner.</summary>
    MemorialWall = 81,

    /// <summary>A field triage tent whose nurse needs medicine, with a supply crate at the back.</summary>
    TriageTent = 82,

    /// <summary>A basket on a rope under a high window that is hauled up with a gift and comes back with a return.</summary>
    RopeBasket = 83,

    /// <summary>A drinks machine that takes scrap in the slot or the butt of a weapon on the glass.</summary>
    VendingMachine = 84,

    /// <summary>A family car with its hood up on the road: siphon it or push it clear.</summary>
    StalledCar = 85,

    /// <summary>A pigeon coop on a handcart: feed the birds or take the eggs.</summary>
    PigeonLoft = 86,

    /// <summary>A tarp that funnels rain into three jugs with a boy guarding them.</summary>
    RainCatcher = 87,

    /// <summary>A bicycle on a stand that charges a battery crate in two long spells.</summary>
    PedalCharger = 88,

    /// <summary>A ferryman at a flooded landing who casts off with his skiff for a can of fuel.</summary>
    FerryDock = 89,

    /// <summary>A decontamination arch whose nozzles spray once the worker has been paid with water.</summary>
    DisinfectionArch = 90,

    /// <summary>A postman's handcart of undelivered mail: take the letters to deliver or tear open the parcels.</summary>
    PostalCart = 91,

    /// <summary>A day's happening: stray hens at a nest.</summary>
    LooseHens = 92,

    /// <summary>A day's happening: a washed up catch with gulls at it.</summary>
    GullCatch = 93,

    /// <summary>A day's happening: a delivery drone that came down, chirping.</summary>
    CrashedDrone = 94,

    /// <summary>A day's happening: a field telephone ringing.</summary>
    RingingPhone = 95,

    /// <summary>A day's happening: a medic's cooler of melting ice.</summary>
    MedicCooler = 96,

    /// <summary>A day's happening: a burst bundle of army leaflets.</summary>
    LeafletBundle = 97,

    /// <summary>A day's happening: batteries on charge from a frayed cable.</summary>
    BatteryTrolley = 98,

    /// <summary>A day's happening: a pot left simmering on a brazier.</summary>
    StewPot = 99,

    /// <summary>A day's happening: a kite snagged on a pole.</summary>
    SnaggedKite = 100,

    /// <summary>A day's happening: a cat stuck on a snapped post.</summary>
    TreedCat = 101,

    /// <summary>A day's happening: a fallen straw hive with its bees.</summary>
    FallenHive = 102,

    /// <summary>A day's happening: a work lamp left burning.</summary>
    WorkLamp = 103,
}
