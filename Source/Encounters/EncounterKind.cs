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
}
