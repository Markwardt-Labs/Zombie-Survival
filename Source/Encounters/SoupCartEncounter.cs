namespace Markwardt.ZombieSurvival;

/// <summary>A food cart under a faded awning. By day the cook swaps hot food for plain goods; at night the shutters are down and nobody answers.</summary>
public sealed class SoupCartEncounter : OneShotEncounter
{
    private static readonly (string Pay, int PayCount, string Get, int GetCount)[] offers =
    [
        ("beans", 2, "chickensoup", 1),
        ("scrap", 3, "hotcocoa", 2),
        ("herbs", 2, "gingertea", 1),
        ("cloth", 2, "willowtea", 2),
        ("nails", 4, "chickensoup", 1),
    ];

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.SoupCart;

    /// <inheritdoc />
    public override string Name => "Soup cart";

    /// <inheritdoc />
    protected override string Focus => "cart";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Midtown or District.Downtown => 1.8f,
            District.Suburbs or District.OldTown => 1.2f,
            District.Waterfront => 0.5f,
            _ => 0f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new([Prop(plan, "cart", plan.Seed % 2 == 0 ? "food_cart" : "hotdog_cart", plan.Seed % 3 == 0, 40)], [new EncounterFigure("cook", LookOf(plan, 1), plan.Point("cook"), AnimClip.Idle, plan.Seed % 2 == 0)]);

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("cart", 0, 0);
        plan.Put("cook", 8, -16);
        plan.Spot("cart", 12, 52, 22);
    }

    /// <summary>Returns the one swap this cart offers.</summary>
    public static (string Pay, int PayCount, string Get, int GetCount) OfferOf(EncounterPlan plan)
        => offers[Math.Abs(plan.Seed) % offers.Length];

    /// <inheritdoc />
    protected override EncounterAction? Offer(EncounterPlan plan, EncounterWho who)
    {
        if (who.Night)
        {
            return new("The cart is shuttered. Whoever runs it sleeps behind the lid until morning", ActionIcon.Trade);
        }

        (string pay, int payCount, string get, int getCount) = OfferOf(plan);
        return who.Count(pay) >= payCount
            ? new($"E  Swap {payCount} {NameOf(pay)} for {getCount} {NameOf(get)}", ActionIcon.Trade, "take", 1.5f, pay, payCount)
            : new($"Soup cart: wants {payCount} {NameOf(pay)} for {getCount} {NameOf(get)}", ActionIcon.Trade);
    }

    /// <inheritdoc />
    protected override void Complete(IEncounterHost host, EncounterPlan plan, int peer, string step)
    {
        (string _, int _, string get, int getCount) = OfferOf(plan);
        host.Give(peer, [(get, getCount)]);
        host.Bark(plan.Zone, plan.Point("cook"), "Hot while it lasts. Mind the lid.");
        host.Sound("pickup", plan.Zone, plan.Anchor);
    }

    /// <inheritdoc />
    protected override string? Cry => "Hot soup! Anyone? Hot soup!";
}
