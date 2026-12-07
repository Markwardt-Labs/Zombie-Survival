namespace Markwardt.ZombieSurvival;

/// <summary>Something a player can do to a door.</summary>
public enum DoorAction
{
    Open,
    Close,
    Barricade,
    Repair,

    /// <summary>Takes one barricade off an unbroken door.</summary>
    Unbarricade,

    /// <summary>Pushes the nearest heavy piece of furniture against a shut door.</summary>
    Brace,

    /// <summary>Pulls braced furniture away from a door.</summary>
    Unbrace,
}
