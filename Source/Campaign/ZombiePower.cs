namespace Markwardt.ZombieSurvival;

/// <summary>A permanent upgrade for every player, researched at the laboratory. None of them has a cost or a downside.</summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ZombiePower
{
    /// <summary>More maximum health.</summary>
    ThickSkin,

    /// <summary>Stamina comes back faster.</summary>
    SecondWind,

    /// <summary>Movement is quieter.</summary>
    LightFeet,

    /// <summary>Melee blows hit harder.</summary>
    StrongArms,

    /// <summary>Zombies have to be closer to notice the player.</summary>
    KeenEyes,

    /// <summary>Searching takes less time.</summary>
    QuickHands,

    /// <summary>Food and medicine heal more.</summary>
    IronStomach,

    /// <summary>Melee weapons reach further.</summary>
    PredatorInstinct,
}
