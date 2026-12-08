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
}
