namespace Markwardt.ZombieSurvival;

/// <summary>Something the local player has found out about. Each flag unlocks a tab, a page of the journal or the key hint of a mechanic.</summary>
public enum DiscoveryFlag
{
    /// <summary>A recipe became known: its ingredients were all held and its station or source is revealed.</summary>
    Crafting,

    /// <summary>The first skill experience was earned.</summary>
    Skills,

    /// <summary>A building was entered, a base or outpost was set, a location was found or tracked or a station was reached, which shows the Locations tab. It was called Map in older saves.</summary>
    Locations,

    /// <summary>A survivor or specialist was met or recruited.</summary>
    People,

    /// <summary>The base building was chosen.</summary>
    Base,

    /// <summary>A note was picked up or read.</summary>
    Notes,

    /// <summary>A survivor made a request.</summary>
    Requests,

    /// <summary>The first kill or search.</summary>
    Stats,

    /// <summary>The first achievement was earned.</summary>
    Awards,

    /// <summary>The first hint was shown.</summary>
    Hints,

    /// <summary>The first radio broadcast was heard.</summary>
    Radio,

    /// <summary>A contract board was seen or a job taken.</summary>
    Jobs,

    /// <summary>The player sprinted.</summary>
    Sprint,

    /// <summary>A flashlight was held.</summary>
    Flashlight,

    /// <summary>Planks were held, so doors can be barricaded.</summary>
    Barricade,

    /// <summary>The player pushed furniture against a door.</summary>
    Brace,

    /// <summary>Food or medicine was held.</summary>
    Heal,

    /// <summary>A gun or bow was held.</summary>
    Reload,

    /// <summary>A survivor joined the party.</summary>
    Party,

    /// <summary>Anything was held, so the number keys matter.</summary>
    Items,

    /// <summary>A special place was found or told about, which shows the Locations page.</summary>
    SpecialPlace,

    /// <summary>A stray pet was befriended, which shows the Pets page of the journal.</summary>
    Pets,

    /// <summary>Debug: everything is unlocked and every item counts as seen.</summary>
    Everything,

    /// <summary>A handcart or a salvage pile was walked up to.</summary>
    Haul,

    /// <summary>A parked car with a live alarm was seen.</summary>
    LiveCar,

    /// <summary>A puddle of leaked fuel was seen.</summary>
    FuelSpill,

    /// <summary>A sweep of broken glass was seen.</summary>
    BrokenGlass,

    /// <summary>A pack of wild dogs was seen.</summary>
    FeralDogs,

    /// <summary>Rotten floorboards were seen indoors.</summary>
    RottenFloor,

    /// <summary>A sagging ceiling was seen indoors.</summary>
    SaggingCeiling,

    /// <summary>A happening of a day was seen in a street.</summary>
    Daily,

    /// <summary>A scene left in a room was come upon.</summary>
    RoomScene,
}
