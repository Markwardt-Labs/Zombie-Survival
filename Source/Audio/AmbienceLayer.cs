namespace Markwardt.ZombieSurvival;

/// <summary>The loops of the ambience that fade in and out with where the local player is.</summary>
public enum AmbienceLayer
{
    /// <summary>Wind over streets, yards and, muffled, rooms.</summary>
    Wind,

    /// <summary>The low electric hum of a built-up district.</summary>
    Hum,

    /// <summary>Rain during a storm.</summary>
    Rain,

    /// <summary>Slow drips and far metal groans in the subway.</summary>
    Subway,

    /// <summary>Trickling water and gurgles in the sewers.</summary>
    Sewer,

    /// <summary>Low wind and whispers in the catacombs.</summary>
    Catacomb,

    /// <summary>The rumble of a vehicle.</summary>
    Engine,

    /// <summary>The rattle of a handcar on its rails.</summary>
    Handcar,

    /// <summary>The chug of a sewer boat.</summary>
    Boat,

    /// <summary>Rain on the roof, heard from inside a building during a storm.</summary>
    RoofRain,

    /// <summary>Lapping water, the knock of hulls and the creak of ropes along the waterfront.</summary>
    Harbor,

    /// <summary>The low groaning of a crowd of the dead heard from a way off outdoors; it swells with how many are within a few hundred pixels.</summary>
    Murmur,

    /// <summary>The still air of a big room: a church, a theater, a library, a school or a bank.</summary>
    HallAir,

    /// <summary>The draught and the ticking sheets of a warehouse or a garage.</summary>
    Works,

    /// <summary>The thin draught in the ducts of a clinic, a pharmacy or a police station.</summary>
    Ward,

    /// <summary>The roar of falling water in the great sewers.</summary>
    Cistern,

    /// <summary>A home settling: a draught in the flue and boards taking weight.</summary>
    Hearth,

    /// <summary>Flies, a drip and stale air in a diner, a bar, a bakery or a food shop.</summary>
    Larder,

    /// <summary>Crickets heard through the windows of a room at night.</summary>
    NightPane,

    /// <summary>The first birds heard through the windows of a room in the morning.</summary>
    DawnPane,
}
