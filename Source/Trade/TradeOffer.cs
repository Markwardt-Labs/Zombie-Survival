namespace Markwardt.ZombieSurvival;

/// <summary>One deal a trader offers: the items asked from the bag for the items given, as many times as the stock allows.</summary>
public sealed record TradeOffer
{
    /// <summary>Gets what the buyer pays out of their bag.</summary>
    public required List<TradeStack> Ask { get; init; }

    /// <summary>Gets what the buyer receives.</summary>
    public required TradeStack Give { get; init; }

    /// <summary>Gets or sets how many times the deal can still be made.</summary>
    public int Stock { get; set; }

    /// <summary>Gets whether this is the rare offer of the visit.</summary>
    public bool Special { get; init; }
}
