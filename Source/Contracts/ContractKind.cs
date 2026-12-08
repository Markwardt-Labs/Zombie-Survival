namespace Markwardt.ZombieSurvival;

/// <summary>The kinds of job the contract board offers.</summary>
public enum ContractKind : byte
{
    /// <summary>Put down a number of zombies in one district.</summary>
    Clear = 0,

    /// <summary>Bring a number of one item to the board.</summary>
    Fetch = 1,

    /// <summary>Carry a parcel to a claimed outpost.</summary>
    Deliver = 2,

    /// <summary>Walk a survivor to a source building.</summary>
    Escort = 3,

    /// <summary>Kill a marked brute in a district.</summary>
    Hunt = 4,

    /// <summary>Visit three spots of a district.</summary>
    Survey = 5,

    /// <summary>See the next raid on the base through without a breach.</summary>
    Defend = 6,

    /// <summary>Strip a vehicle wreck for parts.</summary>
    Salvage = 7,

    /// <summary>Find a lost satchel on a street of a district.</summary>
    Recover = 8,

    /// <summary>Stay at a flagged spot of a street for a while.</summary>
    Hold = 9,

    /// <summary>Put down zombies inside the buildings of a district.</summary>
    Sweep = 10,

    /// <summary>Bring medicine or food to a board before a short deadline.</summary>
    Rush = 11,

    /// <summary>Walk a route and look at two far apart spots; plays like a survey.</summary>
    Scout = 12,

    /// <summary>Put down the dead of a nest inside the buildings of a district; plays like a sweep.</summary>
    Nest = 13,

    /// <summary>Strip a wrecked vehicle for parts; plays like a salvage.</summary>
    Strip = 14,

    /// <summary>Carry medicine to an outpost before the time runs out; plays like a delivery.</summary>
    Medevac = 15,

    /// <summary>Walk a stranger to the door of a safehouse; plays like an escort.</summary>
    Chaperone = 16,

    /// <summary>Walk the beat of a district: visit three spots along its streets; plays like a survey.</summary>
    Patrol = 17,

    /// <summary>Put down a marked lurker, rotter or mauler of a district; plays like a hunt.</summary>
    Bounty = 18,

    /// <summary>Bring a stack of food or medicine to a board; plays like a fetch.</summary>
    Resupply = 19,

    /// <summary>Stay a long while at a flagged spot, watching the street; plays like a hold.</summary>
    Stakeout = 20,

    /// <summary>Dig a cache out of the streets of a district; plays like a recovery.</summary>
    Cache = 21,

    /// <summary>Knock on the doors of a district: visit three spots, with an eye out for who is still alive; plays like a survey.</summary>
    Canvass = 22,

    /// <summary>Thin out the dead of a district, a bigger count than a clearing; plays like a clearing.</summary>
    Cull = 23,

    /// <summary>Haul a large stack of building materials to a board; plays like a fetch.</summary>
    Haul = 24,

    /// <summary>Keep a night watch at a flagged spot, a longer wait than a stakeout; plays like a hold.</summary>
    Vigil = 25,

    /// <summary>Carry a sealed parcel to an outpost on a day's notice; plays like a delivery.</summary>
    Courier = 26,

    /// <summary>Take back something a looter left behind at a flagged spot; plays like a recovery.</summary>
    Reclaim = 27,

    /// <summary>Bring in kitchen stores from the streets; plays like a fetch.</summary>
    RationRun = 28,

    /// <summary>Carry cooked dishes to an outpost; plays like a delivery.</summary>
    SupperRun = 29,

    /// <summary>Take back a hidden pantry; plays like a recovery.</summary>
    PantryReclaim = 30,

    /// <summary>A short watch at a flagged corner; plays like a hold.</summary>
    QuietWatch = 31,

    /// <summary>Knock on the doors of a district to see who still cooks; plays like a survey.</summary>
    KitchenCanvass = 32,

    /// <summary>The leader of a swarmer pack is wanted; plays like a hunt.</summary>
    SwarmBounty = 33,

    /// <summary>A gas bloated zombie is wanted; plays like a hunt.</summary>
    GasBounty = 34,

    /// <summary>A plated juggernaut is wanted; plays like a hunt.</summary>
    PlateBounty = 35,
}
