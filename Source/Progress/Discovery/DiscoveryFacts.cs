namespace Markwardt.ZombieSurvival;

/// <summary>What the state of the game already says about what a player has found out. It is read on a loaded game to unlock what the save implies and again while playing, so the shared campaign state a client receives unlocks the same things.</summary>
public sealed record DiscoveryFacts
{
    /// <summary>Gets whether a base was chosen.</summary>
    public bool BaseSet { get; init; }

    /// <summary>Gets whether the player is inside a building.</summary>
    public bool InBuilding { get; init; }

    /// <summary>Gets whether the player tracks a location with the compass.</summary>
    public bool Tracking { get; init; }

    /// <summary>Gets whether the player knows any location that had to be found.</summary>
    public bool Located { get; init; }

    /// <summary>Gets whether any outpost is held.</summary>
    public bool Outposts { get; init; }

    /// <summary>Gets the notes the player read.</summary>
    public int NotesRead { get; init; }

    /// <summary>Gets how many survivors and specialists are on the roster.</summary>
    public int Roster { get; init; }

    /// <summary>Gets whether a survivor has the Party role.</summary>
    public bool Party { get; init; }

    /// <summary>Gets the total experience of the local player's skills.</summary>
    public int SkillXp { get; init; }

    /// <summary>Gets the requests open or finished.</summary>
    public int Requests { get; init; }

    /// <summary>Gets the radio broadcasts heard.</summary>
    public int Broadcasts { get; init; }

    /// <summary>Gets the achievements earned.</summary>
    public int Awards { get; init; }

    /// <summary>Gets the hints shown.</summary>
    public int Hints { get; init; }

    /// <summary>Gets whether a contract job was taken or finished, or reputation earned.</summary>
    public bool Contracts { get; init; }

    /// <summary>Gets the zombies put down.</summary>
    public int Kills { get; init; }

    /// <summary>Gets the containers searched.</summary>
    public int Searched { get; init; }

    /// <summary>Gets the things made at the base.</summary>
    public int Crafted { get; init; }

    /// <summary>Gets the base projects built.</summary>
    public int Projects { get; init; }

    /// <summary>Gets whether any recipe is known with the items seen so far.</summary>
    public bool RecipeKnown { get; init; }

    /// <summary>Gets the seconds played.</summary>
    public double PlaySeconds { get; init; }

    /// <summary>Gets how many pets the local player has befriended and still keeps, with them or at the base.</summary>
    public int Pets { get; init; }

    /// <summary>Gets the ids of the items the player holds or the base stores now.</summary>
    public IReadOnlyCollection<string> Items { get; init; } = [];
}
