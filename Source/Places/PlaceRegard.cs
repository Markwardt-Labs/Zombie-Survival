namespace Markwardt.ZombieSurvival;

/// <summary>What a place shows of how things stand between its keeper and the players: a wrapped parcel while the welcome gift waits, a mug for a trusted visitor and two for a friend, the goods that trust brought out from under the counter, the named thing a keeper would hand to a friend, and a cloth over the work while the service is not open yet. Read from the shared talk state, so every machine shows the same.</summary>
/// <param name="Closed">Whether the service is not open yet.</param>
/// <param name="Parcel">Whether the welcome gift still waits.</param>
/// <param name="Mugs">The mugs set out: none, one from trust <see cref="CupTrust"/> and two for a friend.</param>
/// <param name="Brought">The goods only trust opens that it has opened.</param>
/// <param name="Named">The named thing laid out for a friend, or null.</param>
public sealed record PlaceRegard(bool Closed, bool Parcel, int Mugs, IReadOnlyList<string> Brought, string? Named)
{
    /// <summary>The trust from which a mug waits for the visitor, as the keeper's greeting turns trusting.</summary>
    public static readonly int CupTrust = 2;

    /// <summary>Gets whether anything is set out beside the keeper.</summary>
    public bool SetsOut => Parcel || Mugs > 0 || Brought.Count > 0 || Named != null;

    /// <summary>Gets a text that changes exactly when what is shown changes.</summary>
    public string Key => $"{Closed}|{Parcel}|{Mugs}|{string.Join(',', Brought)}|{Named}";

    /// <summary>Returns what a place shows for a day, a reputation level, the keeper's trust and the gifts already taken.</summary>
    public static PlaceRegard Of(SpecialLocation location, int day, int reputation, int trust, bool welcomed, bool namedTaken)
    {
        SpecialRule rule = location.Rule;
        IReadOnlyList<string> brought = [.. PlaceOffers.Stock(location.Service)
            .Where(o => o.MinTrust > 0 && trust >= o.MinTrust)
            .Select(o => o.Give)
            .Distinct()
            .Take(3)];
        return new PlaceRegard(
            day < rule.FromDay || reputation < rule.Reputation || trust < rule.Trust,
            !welcomed,
            trust >= PlaceRules.FriendTrust ? 2 : trust >= CupTrust ? 1 : 0,
            brought,
            !namedTaken && trust >= LegendaryRules.GiftTrust ? LegendaryRules.PlaceGift(location.Key) : null);
    }
}
