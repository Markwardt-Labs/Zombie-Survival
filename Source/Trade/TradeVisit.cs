namespace Markwardt.ZombieSurvival;

/// <summary>One stay of the wandering trader in a street: where the stall stands, who the trader is and what is left to buy. The host owns it and sends it to everyone as JSON.</summary>
public sealed class TradeVisit
{
    /// <summary>Gets or sets the number of the visit, counted from one. It also seeds the offers.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the street zone of the stall.</summary>
    public int Zone { get; set; }

    /// <summary>Gets or sets the x of the trader in the street.</summary>
    public float X { get; set; }

    /// <summary>Gets or sets the y of the trader in the street.</summary>
    public float Y { get; set; }

    /// <summary>Gets or sets the district of the street.</summary>
    public District District { get; set; }

    /// <summary>Gets or sets the first name of the trader.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the look of the trader as <see cref="SurvivorLook.Encode"/> writes it, without the trader hat.</summary>
    public string LookCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the seconds the trader stays; only the host counts it down.</summary>
    public float Left { get; set; }

    /// <summary>Gets or sets whether the trader is packing up to leave: the host sets it near the end of the stay and every stall shows it.</summary>
    public bool Closing { get; set; }

    /// <summary>Gets or sets the deals.</summary>
    public List<TradeOffer> Offers { get; set; } = [];

    /// <summary>Gets or sets the index of the offer taken last at this visit, or minus one; the stall lays what was paid on its counter.</summary>
    public int LastOffer { get; set; } = -1;

    /// <summary>Gets or sets how many deals were made at this visit.</summary>
    public int Deals { get; set; }

    /// <summary>Gets or sets what the stock shows on the stall, minus one scarce or plus one glut; the host works it out, since only it remembers the deals.</summary>
    public int Pressure { get; set; }

    /// <summary>Gets where the trader stands.</summary>
    [JsonIgnore]
    public Vector2 Position => new(X, Y);

    /// <summary>Gets the look of the trader figure, with the trader hat.</summary>
    [JsonIgnore]
    public SurvivorLook Look => SurvivorLook.Decode(LookCode) with { Accessory = TradeRules.HatAccessory };

    /// <summary>Writes the visit as JSON.</summary>
    public string ToJson()
        => JsonSerializer.Serialize(this);

    /// <summary>Reads a visit from JSON, or returns null for an empty or bad text.</summary>
    public static TradeVisit? FromJson(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<TradeVisit>(json);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
