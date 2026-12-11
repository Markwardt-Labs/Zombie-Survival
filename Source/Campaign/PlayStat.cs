namespace Markwardt.ZombieSurvival;

/// <summary>A counter of play that the achievements, the stats page and the story read.</summary>
public enum PlayStat
{
    Kills,
    Cleared,
    Searched,
    Outposts,
    Projects,
    Connected,
    Crafted,
    Survivors,
    Hordes,
    Specialists,
    Powers,

    /// <summary>Beacon parts built: tower, siren array and power link.</summary>
    BeaconParts,

    /// <summary>The highest level any player has in any skill.</summary>
    SkillMax,

    /// <summary>The sum of the five skill levels of the best player.</summary>
    SkillTotal,

    /// <summary>Survivor requests finished.</summary>
    Requests,

    /// <summary>Different notes read by the players.</summary>
    Notes,

    /// <summary>The largest party of survivors that has travelled with a player.</summary>
    PartySize,

    /// <summary>Different kinds of zombie put down.</summary>
    KindsKilled,

    /// <summary>Hostile survivors put down.</summary>
    HostilesKilled,

    /// <summary>Source guardians killed.</summary>
    ElitesKilled,

    /// <summary>Districts freed of the enemy camp that held them.</summary>
    CampsFreed,

    /// <summary>Stations and tunnel junctions held as outposts now.</summary>
    StationsHeld,

    /// <summary>Route blockages cleared.</summary>
    BlockagesCleared,

    /// <summary>Ambushes that struck a route.</summary>
    AmbushesMet,

    /// <summary>Different districts any player has entered.</summary>
    Districts,

    /// <summary>Tunnels crossed from one end to the other.</summary>
    Tunnels,

    /// <summary>Raids the base held against.</summary>
    RaidsRepelled,

    /// <summary>Nights lived through, counted at each dawn.</summary>
    Nights,

    /// <summary>Distance walked by all players, in hundreds of metres.</summary>
    Distance,

    /// <summary>Drinks of safe water taken.</summary>
    SafeWater,

    /// <summary>Hordes survived without any player taking damage.</summary>
    NoHitHordes,

    /// <summary>Times a player died.</summary>
    Deaths,

    /// <summary>Time played, in units of ten minutes.</summary>
    PlayTime,

    /// <summary>One once the final raid is won.</summary>
    FinalRaid,

    /// <summary>One once a base is chosen.</summary>
    BaseSet,

    /// <summary>Fish caught by all players.</summary>
    FishCaught,

    /// <summary>Times plants, wrecks, rain barrels and snares were gathered from.</summary>
    Gathered,

    /// <summary>Stray dogs befriended.</summary>
    DogsBefriended,

    /// <summary>Spitters put down.</summary>
    SpittersKilled,

    /// <summary>Sappers put down.</summary>
    SappersKilled,

    /// <summary>Contract jobs handed in.</summary>
    ContractsDone,

    /// <summary>Different special raid types the base has repelled.</summary>
    RaidTypes,

    /// <summary>Special raids repelled in all.</summary>
    SpecialRaids,

    /// <summary>Rests taken on a bedroll.</summary>
    Rests,

    /// <summary>Deals made with traders.</summary>
    Barters,

    /// <summary>Strangers on the road who were talked to.</summary>
    Strangers,

    /// <summary>Named weapons the players have held.</summary>
    Legendary,

    /// <summary>The standing tier of the players, from 0 to 4.</summary>
    Standing,

    /// <summary>Optional base projects built.</summary>
    OptionalProjects,

    /// <summary>Thrown weapons thrown.</summary>
    Throws,

    /// <summary>Zombies that bled to death.</summary>
    BleedKills,

    /// <summary>Howlers put down.</summary>
    HowlersKilled,

    /// <summary>Rippers put down.</summary>
    RippersKilled,

    /// <summary>Traps that went off on a zombie.</summary>
    TrapsSprung,

    /// <summary>Thrown weapons and arrows picked back up after a hit.</summary>
    Recovered,

    /// <summary>Prowlers put down.</summary>
    ProwlersKilled,

    /// <summary>Sludge walkers put down.</summary>
    SludgeKilled,

    /// <summary>Marksmanship level of the best player.</summary>
    MarksLevel,

    /// <summary>Mechanics level of the best player.</summary>
    MechLevel,

    /// <summary>Contract jobs of the fifth wave kinds handed in.</summary>
    NewJobs,

    /// <summary>Quiet world cues of the fifth wave seen.</summary>
    NewCues,

    /// <summary>Lurkers put down.</summary>
    LurkersKilled,

    /// <summary>Rotters put down.</summary>
    RottersKilled,

    /// <summary>Maulers put down.</summary>
    MaulersKilled,

    /// <summary>Noises of the sixth wave heard: flares, horns, shutters, glass, sirens, dogs and pipes.</summary>
    SixthCues,

    /// <summary>Foods and remedies of the sixth wave held at some time.</summary>
    Remedies,

    /// <summary>Projects built that are only offered after the beacon.</summary>
    PostProjects,

    /// <summary>The rank of the garrison.</summary>
    GarrisonRank,

    /// <summary>New weapons of the seventh wave held at some time.</summary>
    SeventhArms,

    /// <summary>New armor and clothing of the seventh wave held at some time.</summary>
    SeventhWear,

    /// <summary>New foods, remedies and drinks of the seventh wave held at some time.</summary>
    SeventhRemedies,

    /// <summary>Hours of rough weather met in fitting clothing, counted per event.</summary>
    Dressed,

    /// <summary>Times a companion dog showed what it knows.</summary>
    DogTricks,

    /// <summary>Noises of the seventh wave heard out in the city.</summary>
    SeventhCues,

    /// <summary>Callers received at the gate of the base.</summary>
    Visitors,

    /// <summary>Days at the base when nothing happened.</summary>
    QuietDays,

    /// <summary>Inspections of the base by a faction.</summary>
    Inspections,

    /// <summary>Raids repelled after the beacon was won.</summary>
    AftermathRaids,

    /// <summary>Rumors heard from people met.</summary>
    RumorsHeard,

    /// <summary>The ten day tier of the threat.</summary>
    Escalation,

    /// <summary>The standing with the traders.</summary>
    TraderRank,

    /// <summary>The standing with the wardens.</summary>
    WardenRank,

    /// <summary>The dread the Ashen have of the players.</summary>
    AshenRank,

    /// <summary>Jobs of the seventh wave kinds handed in.</summary>
    SeventhJobs,

    /// <summary>Places of the seventh wave visited.</summary>
    SeventhPlaces,

    /// <summary>Projects of the seventh wave built.</summary>
    SeventhProjects,

    /// <summary>New weapons of the ninth wave held.</summary>
    NinthArms,

    /// <summary>New armor of the ninth wave held.</summary>
    NinthWear,

    /// <summary>New gear of the ninth wave held.</summary>
    NinthGear,

    /// <summary>Dishes of the ninth wave held.</summary>
    NinthDishes,

    /// <summary>Remedies of the ninth wave held.</summary>
    NinthRemedies,

    /// <summary>Dishes cooked at a kitchen.</summary>
    Cooked,

    /// <summary>Feasts held at the base.</summary>
    Feasts,

    /// <summary>Funerals held at the base.</summary>
    Funerals,

    /// <summary>Weddings held at the base.</summary>
    Weddings,

    /// <summary>Swarmers killed.</summary>
    SwarmersKilled,

    /// <summary>Miasmas killed.</summary>
    MiasmasKilled,

    /// <summary>Juggernauts killed.</summary>
    JuggernautsKilled,

    /// <summary>Finds of the ninth wave searched.</summary>
    NinthFinds,

    /// <summary>Cues of the ninth wave witnessed.</summary>
    NinthCues,

    /// <summary>Jobs of the ninth wave handed in.</summary>
    NinthJobs,

    /// <summary>Places of the ninth wave visited.</summary>
    NinthPlaces,

    /// <summary>Projects of the ninth wave built.</summary>
    NinthProjects,

    /// <summary>Stray pets befriended.</summary>
    PetsBefriended,

    /// <summary>Foods of the tenth wave held.</summary>
    TenthFoods,

    /// <summary>Keepsakes of the tenth wave held: the chalk and the mirror.</summary>
    TenthTools,

    /// <summary>Goods of the tenth wave held.</summary>
    TenthItems,

    /// <summary>Goods of the tenth wave eaten, drunk or used.</summary>
    TenthUsed,

    /// <summary>Finds of the tenth wave searched.</summary>
    TenthFinds,

    /// <summary>Cues of the tenth wave witnessed.</summary>
    TenthCues,

    /// <summary>Planter boxes harvested.</summary>
    GardenHarvests,

    /// <summary>Supply planes called with the signal pistol.</summary>
    SupplyCalls,

    /// <summary>Loads of salvage wheeled into the stores.</summary>
    Hauls,

    /// <summary>Wild dog packs broken.</summary>
    PacksRouted,

    /// <summary>Times food was thrown to wild dogs.</summary>
    FeralsFed,

    /// <summary>Wild dog dens searched.</summary>
    DensSearched,

    /// <summary>Zombies put down by pipe bombs.</summary>
    BombKills,

    /// <summary>Zombies dazed by flashbangs.</summary>
    Dazed,

    /// <summary>Zombies nailed to the ground by the nail gun.</summary>
    Pinned,

    /// <summary>Oil lanterns set down.</summary>
    LanternsSet,

    /// <summary>Keepsakes taken from the scenes left in rooms.</summary>
    Keepsakes,

    /// <summary>Errands finished out in the streets.</summary>
    Errands,

    /// <summary>Meals taken off a campfire done and not burnt.</summary>
    CampfireMeals,
}
