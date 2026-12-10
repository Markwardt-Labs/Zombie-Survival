namespace Markwardt.ZombieSurvival;

/// <summary>One active request of a survivor. It is shared by every player and saved.</summary>
public sealed class SurvivorRequest
{
    public int Id { get; set; }

    /// <summary>Gets or sets the id of the survivor on the roster who asks.</summary>
    public int Member { get; set; }

    public string Name { get; set; } = string.Empty;

    public RequestKind Kind { get; set; }

    /// <summary>Gets or sets the item asked for, for fetch and medicine requests.</summary>
    public string Item { get; set; } = string.Empty;

    public int Count { get; set; }

    /// <summary>Gets or sets the building the request is about, or minus one.</summary>
    public int Building { get; set; } = -1;

    /// <summary>Gets or sets the zone of the container that holds the keepsake, or minus one.</summary>
    public int Zone { get; set; } = -1;

    /// <summary>Gets or sets the container that holds the keepsake, or minus one.</summary>
    public int Container { get; set; } = -1;

    /// <summary>Gets or sets the seconds left before the survivor gives up.</summary>
    public float Left { get; set; }

    /// <summary>Gets or sets the seconds the request was given in all.</summary>
    public float Total { get; set; }

    /// <summary>Gets or sets whether the goal was reached, for scouting and defending, which cannot be read off the world later.</summary>
    public bool Met { get; set; }

    /// <summary>Gets or sets the items paid into the base storage when the request is done.</summary>
    public Dictionary<string, int> Reward { get; set; } = [];

    /// <summary>Gets or sets the places in the streets an errand is done at.</summary>
    public List<ContractSpot> Spots { get; set; } = [];

    /// <summary>Gets or sets the name of the person an errand is about.</summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>Returns a copy.</summary>
    public SurvivorRequest Copy()
        => new() { Id = Id, Member = Member, Name = Name, Kind = Kind, Item = Item, Count = Count, Building = Building, Zone = Zone, Container = Container, Left = Left, Total = Total, Met = Met, Reward = new Dictionary<string, int>(Reward), Subject = Subject, Spots = Spots.Select(s => s.Copy()).ToList() };
}
