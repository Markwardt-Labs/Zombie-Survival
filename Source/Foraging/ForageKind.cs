namespace Markwardt.ZombieSurvival;

/// <summary>The kinds of place in the streets where something can be gathered.</summary>
public enum ForageKind
{
    /// <summary>Still water to fish in.</summary>
    Pond,

    /// <summary>A bush, herb patch or mushroom log that grows back after a day.</summary>
    Plant,

    /// <summary>A wrecked car that can be stripped once.</summary>
    Wreck,

    /// <summary>A rain barrel that fills in storms.</summary>
    Barrel,
}

/// <summary>What grows on a plant site.</summary>
public enum PlantKind
{
    Berries,
    Herbs,
    Mushrooms,
}
