namespace Markwardt.ZombieSurvival;

/// <summary>A group of hostile survivors acting together with one purpose; its members help each other and share what it is after.</summary>
public sealed class HostileBand(int id, HostileBandKind kind)
{
    public int Id { get; } = id;

    public HostileBandKind Kind { get; } = kind;

    /// <summary>Gets the ids of the members, living or not.</summary>
    public List<int> Members { get; } = [];

    /// <summary>Gets or sets the outpost building scouts are after, or minus one.</summary>
    public int Outpost { get; set; } = -1;

    /// <summary>Gets or sets the seconds since the band reached its goal.</summary>
    public float AtGoal { get; set; }

    /// <summary>Gets or sets whether a member stood at the goal during the last tick; the world counts the seconds.</summary>
    public bool Arrived { get; set; }

    /// <summary>Gets or sets the seconds since the band came to be.</summary>
    public float Age { get; set; }

    /// <summary>Gets or sets whether the band has done what it came for and now leaves.</summary>
    public bool Leaving { get; set; }

    /// <summary>Gets or sets whether the fight was already decided by a roll.</summary>
    public bool Settled { get; set; }
}
