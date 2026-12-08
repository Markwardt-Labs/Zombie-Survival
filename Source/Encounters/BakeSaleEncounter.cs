namespace Markwardt.ZombieSurvival;

/// <summary>A folding table with a hand lettered sign and someone behind it who never stopped baking. They want materials and give back food that keeps.</summary>
public sealed class BakeSaleEncounter : OneShotEncounter
{
    private static readonly (string Pay, int PayCount, string Get, int GetCount)[] offers =
    [
        ("nails", 3, "porridge", 2),
        ("cloth", 2, "honey", 1),
        ("bottle", 2, "trailmix", 2),
        ("scrap", 3, "peanutbutter", 1),
        ("water", 2, "porridge", 3),
        ("tape", 2, "broth", 2),
    ];

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.BakeSale;

    /// <inheritdoc />
    public override string Name => "Bake sale";

    /// <inheritdoc />
    protected override string Focus => "table";

    /// <inheritdoc />
    protected override string? Cry => "Fresh today! Well, fresh enough.";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Suburbs => 3f,
            District.Midtown or District.OldTown => 2f,
            District.Downtown or District.Medical => 1f,
            _ => 0.3f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new([Prop(plan, "table", "awning_table", false, 40)], [new EncounterFigure("baker", LookOf(plan, 1), plan.Point("baker"), AnimClip.Idle, plan.Seed % 2 == 0)]);

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("table", 0, 0);
        plan.Put("baker", 4, -8);
        plan.Spot("table", 14, 46, 20);
    }

    /// <summary>Returns the one swap this table offers.</summary>
    public static (string Pay, int PayCount, string Get, int GetCount) OfferOf(EncounterPlan plan)
        => offers[Math.Abs(plan.Seed) % offers.Length];

    /// <inheritdoc />
    protected override EncounterAction? Offer(EncounterPlan plan, EncounterWho who)
    {
        (string pay, int payCount, string get, int getCount) = OfferOf(plan);
        return who.Count(pay) >= payCount
            ? new($"E  Swap {payCount} {NameOf(pay)} for {getCount} {NameOf(get)}", ActionIcon.Trade, "take", 1.5f, pay, payCount)
            : new($"Bake sale: wants {payCount} {NameOf(pay)} for {getCount} {NameOf(get)}", ActionIcon.Trade);
    }

    /// <inheritdoc />
    protected override void Complete(IEncounterHost host, EncounterPlan plan, int peer, string step)
    {
        (string _, int _, string get, int getCount) = OfferOf(plan);
        host.Give(peer, [(get, getCount)]);
        host.Bark(plan.Zone, plan.Point("baker"), "Mind the crumbs. Come again, if there is an again.");
        host.Sound("pickup", plan.Zone, plan.Anchor);
    }
}
