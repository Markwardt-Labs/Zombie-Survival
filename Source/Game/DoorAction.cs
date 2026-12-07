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
}
