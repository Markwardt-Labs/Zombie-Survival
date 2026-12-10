namespace Markwardt.ZombieSurvival;

/// <summary>One job, on the board or taken. It is host owned, saved, and sent to every player.</summary>
public sealed class Contract
{
    public int Id { get; set; }

    public ContractKind Kind { get; set; }

    public District District { get; set; }

    /// <summary>Gets or sets the item of a fetch or delivery.</summary>
    public string Item { get; set; } = string.Empty;

    /// <summary>Gets or sets how many: items to fetch or deliver, or zombies to put down.</summary>
    public int Count { get; set; }

    /// <summary>Gets or sets how far the job is: zombies down, spots done, or one for a job that is a single step.</summary>
    public int Progress { get; set; }

    /// <summary>Gets or sets the building the job is about (the outpost of a delivery, the destination of an escort), or minus one.</summary>
    public int Building { get; set; } = -1;

    /// <summary>Gets or sets the name of the survivor an escort walks.</summary>
    public string Person { get; set; } = string.Empty;

    /// <summary>Gets or sets the name of the player who took the job, who was given its parcels.</summary>
    public string Holder { get; set; } = string.Empty;

    /// <summary>Gets or sets the encoded look of the survivor an escort walks.</summary>
    public string Look { get; set; } = string.Empty;

    /// <summary>Gets or sets the places of a survey, the wreck of a salvage, the satchel of a recovery or the spot of a hold.</summary>
    public List<ContractSpot> Spots { get; set; } = [];

    /// <summary>Gets or sets the seconds left to finish a taken job.</summary>
    public float Left { get; set; }

    /// <summary>Gets or sets the seconds the job was given in all.</summary>
    public float Total { get; set; }

    /// <summary>Gets or sets the items paid when the job is handed in.</summary>
    public Dictionary<string, int> Reward { get; set; } = [];

    /// <summary>Gets or sets the reputation points paid when the job is handed in.</summary>
    public int Reputation { get; set; }

    public int Seed { get; set; }

    /// <summary>Gets the older kind of job whose rules this job plays by in the world: a scout walks like a survey, a nest is swept, a vehicle is salvaged, a medevac is delivered and a chaperoned stranger is escorted.</summary>
    [JsonIgnore]
    public ContractKind Mechanic => ContractRules.Mechanic(Kind);

    /// <summary>Gets how much has to be done: zombies, items, spots, or one.</summary>
    [JsonIgnore]
    public int Goal => Mechanic switch
    {
        ContractKind.Clear or ContractKind.Fetch or ContractKind.Rush or ContractKind.Hold or ContractKind.Sweep => Math.Max(1, Count),
        ContractKind.Survey => Math.Max(1, Spots.Count),
        _ => 1,
    };

    /// <summary>Gets whether the job is done as far as the world can tell. A fetch is never ready by itself: the bag of whoever hands it in is counted.</summary>
    [JsonIgnore]
    public bool Ready => !ContractRules.CarriesItems(Kind) && Progress >= Goal;

    /// <summary>Returns a copy.</summary>
    public Contract Copy()
        => new()
        {
            Id = Id,
            Kind = Kind,
            District = District,
            Item = Item,
            Count = Count,
            Progress = Progress,
            Building = Building,
            Person = Person,
            Holder = Holder,
            Look = Look,
            Spots = Spots.Select(s => s.Copy()).ToList(),
            Left = Left,
            Total = Total,
            Reward = new Dictionary<string, int>(Reward),
            Reputation = Reputation,
            Seed = Seed,
        };
}
