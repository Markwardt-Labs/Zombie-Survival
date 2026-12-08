namespace Markwardt.ZombieSurvival;

/// <summary>A shopkeeper holed up behind sandbags who swaps one thing for another and will not take anything else.</summary>
public sealed class ShopkeeperEncounter : OneShotEncounter
{
    private static readonly (string Pay, int PayCount, string Get, int GetCount)[] offers =
    [
        ("scrap", 4, "gauze", 3),
        ("nails", 6, "coffee", 2),
        ("cloth", 3, "gunpowder", 2),
        ("planks", 3, "leather", 3),
        ("wire", 2, "puritabs", 3),
        ("bottle", 3, "vitamins", 2),
    ];

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.Shopkeeper;

    /// <inheritdoc />
    public override string Name => "Barricaded shopkeeper";

    /// <inheritdoc />
    protected override bool OnRoad => true;

    /// <inheritdoc />
    protected override string Focus => "keeper";

    /// <inheritdoc />
    protected override string? Cry => "Open for business. I swap, I do not give.";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Midtown or District.Downtown => 2f,
            District.Suburbs or District.OldTown or District.Medical => 1.5f,
            _ => 0.8f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new([Prop(plan, "wall", "sandbag_wall"), Prop(plan, "goods", "supply_crate")], [new EncounterFigure("keeper", LookOf(plan, 1), plan.Point("keeper"), AnimClip.Idle, plan.Seed % 2 == 0)]);

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("wall", 0, 0);
        plan.Put("keeper", -4, -6);
        plan.Put("goods", 46, 4);
        plan.Spot("keeper", 16, 52, 22);
    }

    /// <summary>Returns the one swap this shopkeeper offers.</summary>
    public static (string Pay, int PayCount, string Get, int GetCount) OfferOf(EncounterPlan plan)
        => offers[Math.Abs(plan.Seed) % offers.Length];

    /// <inheritdoc />
    protected override EncounterAction? Offer(EncounterPlan plan, EncounterWho who)
    {
        (string pay, int payCount, string get, int getCount) = OfferOf(plan);
        return who.Count(pay) >= payCount
            ? new($"E  Swap {payCount} {NameOf(pay)} for {getCount} {NameOf(get)}", ActionIcon.Trade, "take", 1.5f, pay, payCount)
            : new($"Shopkeeper: wants {payCount} {NameOf(pay)} for {getCount} {NameOf(get)}", ActionIcon.Trade);
    }

    /// <inheritdoc />
    protected override void Complete(IEncounterHost host, EncounterPlan plan, int peer, string step)
    {
        (string _, int _, string get, int getCount) = OfferOf(plan);
        host.Give(peer, [(get, getCount)]);
        host.Bark(plan.Zone, plan.Point("keeper"), "Pleasure doing business.");
        host.Sound("pickup", plan.Zone, plan.Anchor);
    }
}
