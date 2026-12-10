namespace Markwardt.ZombieSurvival;

/// <summary>What the radio story can read about the game when it decides which broadcast comes next.</summary>
public sealed record StorySnapshot
{
    /// <summary>Gets whether the players have picked a base.</summary>
    public bool BaseSet { get; init; }

    /// <summary>Gets how many source groups are revealed, from 1.</summary>
    public int Groups { get; init; } = 1;

    /// <summary>Gets how many sources are connected to the base.</summary>
    public int Connected { get; init; }

    /// <summary>Gets which sources are connected.</summary>
    public HashSet<SourceKind> Sources { get; init; } = [];

    /// <summary>Gets the nights lived through.</summary>
    public int Nights { get; init; }

    /// <summary>Gets the hordes survived.</summary>
    public int Hordes { get; init; }

    /// <summary>Gets the claimed outposts.</summary>
    public int Outposts { get; init; }

    /// <summary>Gets the regular survivors recruited.</summary>
    public int Survivors { get; init; }

    /// <summary>Gets the specialists recruited.</summary>
    public int Specialists { get; init; }

    /// <summary>Gets the districts a player has entered.</summary>
    public HashSet<District> Districts { get; init; } = [];

    /// <summary>Gets whether a hostile survivor has been in the same place as a player.</summary>
    public bool HostilesSeen { get; init; }

    /// <summary>Gets the districts freed of the enemy camp that held them.</summary>
    public int CampsFreed { get; init; }

    /// <summary>Gets how many of the three beacon parts are built.</summary>
    public int BeaconParts { get; init; }

    /// <summary>Gets the raids repelled.</summary>
    public int Raids { get; init; }

    /// <summary>Gets whether the final raid has started, and has not been lost again.</summary>
    public bool FinalStarted { get; init; }

    /// <summary>Gets whether the final raid is won.</summary>
    public bool FinalWon { get; init; }

    /// <summary>Gets how many days have passed since the day of the win, or minus one before it.</summary>
    public int DaysSinceWin { get; init; } = -1;
}
