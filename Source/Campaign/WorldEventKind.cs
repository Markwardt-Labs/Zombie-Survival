namespace Markwardt.ZombieSurvival;

/// <summary>The kinds of world event that break up a quiet stretch of play.</summary>
public enum WorldEventKind : byte
{
    None = 0,
    SupplyDrop = 1,
    Distress = 2,
    Convoy = 3,
    Migration = 4,
    Storm = 5,
    Blackout = 6,
    ColdSnap = 7,

    /// <summary>A thick fog: dim grey light, and zombies notice less.</summary>
    Fog = 8,

    /// <summary>A hot spell: stamina comes back slowly in the sun.</summary>
    Heatwave = 9,

    /// <summary>A storm with lightning and a power cut: darker than a storm and it knocks out the generator.</summary>
    Thunderstorm = 10,

    /// <summary>A plane passes and drops a crate of one kind of supply.</summary>
    Airdrop = 11,

    /// <summary>A trail of belongings dropped by refugees running from the dead.</summary>
    Refugees = 12,

    /// <summary>A pack of hungry strays turns up in a street; food wins a dog over.</summary>
    DogPack = 13,

    /// <summary>The grid goes down for a while: the electric fence is dead unless the base has a generator.</summary>
    PowerOutage = 14,

    /// <summary>A trading caravan stops in a street for longer than a lone trader does.</summary>
    TradersCaravan = 15,

    /// <summary>A lightning bolt hits something in a street and leaves a fire burning.</summary>
    LightningStrike = 16,

    /// <summary>Looters pick over a wrecked vehicle and fight anyone who walks up.</summary>
    LooterBand = 17,

    /// <summary>A lone survivor or a scavenger party stands in a street for a while, ready to talk.</summary>
    Strangers = 18,

    /// <summary>A short, hard fall of hail: the dead notice less, fires and noise are muffled.</summary>
    Hail = 19,

    /// <summary>A bright, cold, clear night: the dead see and hear farther.</summary>
    BrightMoon = 20,

    /// <summary>A car alarm goes off in a street and keeps calling the dead for a while.</summary>
    CarAlarm = 21,

    /// <summary>Distant gunfire pulls the dead of a street toward it and leaves them milling there.</summary>
    GunfireAfar = 22,

    /// <summary>A hidden stash of a traveler lies by a wreck, with the dead who followed them close behind.</summary>
    RoadsideStash = 23,

    /// <summary>A howler turns up at the edge of a street and calls for the dead.</summary>
    HowlerCall = 24,

    /// <summary>Smoke from far off fires hangs over the streets: the light is browner and the dead notice less.</summary>
    SmokePall = 25,

    /// <summary>A hard wind: sound is carried away, fires gutter and the dead notice a little less.</summary>
    Windstorm = 26,

    /// <summary>A church bell tolls again and again far off and draws the dead of a street toward it.</summary>
    BellsToll = 27,

    /// <summary>A wall comes down a street away: one great crash, a few of the dead drawn to it and a few buried under the dust.</summary>
    WallCollapse = 28,

    /// <summary>Someone starts a generator far off and the dead follow the hum until it stops.</summary>
    GeneratorHum = 29,

    /// <summary>Crows wheel over a place where the dead have gathered around a dropped bag.</summary>
    CarrionCrows = 30,

    /// <summary>A red flare climbs far off and the dead of a street drift toward the light.</summary>
    FlareArc = 31,

    /// <summary>A train horn sounds from the rails and carries a long way.</summary>
    TrainHorn = 32,

    /// <summary>A shutter slams in the wind, close enough to draw a few of the dead.</summary>
    ShutterSlam = 33,

    /// <summary>A window comes down somewhere near: glass, and then whoever was inside.</summary>
    GlassCrash = 34,

    /// <summary>A dust storm rolls through: the light browns, sound is carried off and the dead notice less.</summary>
    DustStorm = 35,

    /// <summary>An old warning siren winds up and wails across the district.</summary>
    SirenWail = 36,

    /// <summary>Every dog in the district starts barking at once.</summary>
    DogChorus = 37,

    /// <summary>A water main bursts with a crack and a roar.</summary>
    PipeBurst = 38,

    /// <summary>A hymn drifts from a church far off and the dead of the street shuffle toward it.</summary>
    HymnDrift = 39,

    /// <summary>A shift whistle blows over a dead factory and calls the dead to their old posts.</summary>
    ShiftWhistle = 40,

    /// <summary>Somebody sets off a string of firecrackers and the dead follow the rattle.</summary>
    Crackers = 41,

    /// <summary>A scaffold gives way a street over: a crash and a few of the dead shaken loose.</summary>
    ScaffoldFall = 42,

    /// <summary>An old song plays on a radio left on in an empty room.</summary>
    RadioSong = 43,

    /// <summary>A pack hits the road with a thud, dropped by someone running, and the dead come for the sound.</summary>
    PackThud = 44,

    /// <summary>A roof gives way with a long roar and a cloud of dust, and a few of the dead are caught under it.</summary>
    RoofCollapse = 45,

    /// <summary>A cart rolls down a slope on its own and rattles into a wall.</summary>
    CartRattle = 46,

    /// <summary>A bell buoy tolls out on the water.</summary>
    BuoyBell = 47,

    /// <summary>An iron gate clangs shut somewhere.</summary>
    GateClang = 48,

    /// <summary>Someone plays a fiddle.</summary>
    FiddleTune = 49,

    /// <summary>A water tower groans on its legs.</summary>
    TowerCreak = 50,

    /// <summary>A chimney comes down and brings the dead out.</summary>
    ChimneyFall = 51,

    /// <summary>Startled pigeons clap into the air.</summary>
    WingClap = 52,

    /// <summary>An old school bell rings.</summary>
    SchoolBell = 53,

    /// <summary>A car horn is stuck and sounds on.</summary>
    HornStuck = 54,

    /// <summary>A can rolls down the street in the wind.</summary>
    CanRattle = 55,

    /// <summary>An owl calls out in the night.</summary>
    OwlHoot = 56,

    /// <summary>A kettle whistles on a stove in a lit window.</summary>
    KettleWhistle = 57,

    /// <summary>Bottles roll down the gutter and clink.</summary>
    BottleRoll = 58,

    /// <summary>A stopped town clock strikes the hour once more.</summary>
    ClockChime = 59,

    /// <summary>A manhole lid rattles and steam pours out.</summary>
    ManholeLid = 60,

    /// <summary>A weathervane grinds round on a roof.</summary>
    VaneCreak = 61,

    /// <summary>A loose tarp cracks in the wind.</summary>
    TarpFlap = 62,

    /// <summary>A barrel fire flares up and throws sparks.</summary>
    BarrelFlare = 63,

    /// <summary>A street lamp buzzes and flickers with moths.</summary>
    LampBuzz = 64,
    /// <summary>A searchlight sweeps the street from a roof and the dead drift toward the lit ground.</summary>
    SearchlightSweep = 65,

    /// <summary>A quarantine loudspeaker on a pole crackles through an old announcement.</summary>
    TannoyCrackle = 66,

    /// <summary>A burn pit far off sends up a column of smoke and the dead walk toward the glow.</summary>
    PyreSmoke = 67,

    /// <summary>A small drone buzzes over the roofs with a blinking light and the dead look up and follow it.</summary>
    DroneBuzz = 68,

    /// <summary>A transformer on a pole shorts out in sparks and a bang.</summary>
    TransformerSpark = 69,

    /// <summary>Something pounds on a boarded door from the inside.</summary>
    DoorPounding = 70,

    /// <summary>An army column rolls along the road and the dead of the street follow the engines.</summary>
    ConvoyPass = 71,

    /// <summary>A flare is launched from a roof and hangs over the street in red light.</summary>
    SignalFlare = 72,

    /// <summary>A surge runs down a block of street lamps and bursts them one after another.</summary>
    BlockSurge = 73,

    /// <summary>Looters tear the shutter off a shop and run with what they can carry.</summary>
    ShopRaid = 74,
}
