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

    /// <summary>A clump of wild onions run to seed in an old bed.</summary>
    Onions,

    /// <summary>A young apple tree gone wild.</summary>
    Apples,

    /// <summary>A stand of nettles, which stings bare hands.</summary>
    Nettles,

    /// <summary>A pumpkin patch still sprawling over an old plot.</summary>
    Pumpkins,

    /// <summary>Tomato plants tied to canes.</summary>
    Tomatoes,

    /// <summary>A stand of sweetcorn taller than a child.</summary>
    Sweetcorn,

    /// <summary>A grape vine gone wild over a trellis.</summary>
    Grapes,
}
