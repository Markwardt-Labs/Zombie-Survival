namespace Markwardt.ZombieSurvival;

/// <summary>A postman's handcart of undelivered mail with the postman sitting by it. Taking the tied bundle of letters to deliver gives an address and a way to a lit building; rummaging the parcels gets goods but spills the cart and the postman will not look up.</summary>
public sealed class PostalCartEncounter : ChoiceEncounter
{
    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.PostalCart;

    /// <inheritdoc />
    public override string Name => "Postman's cart";

    /// <inheritdoc />
    protected override string Focus => "postman";

    /// <inheritdoc />
    protected override string? Cry => "Fourteen letters left. Somebody on this street still wants them.";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Midtown or District.OldTown => 1.8f,
            District.Suburbs or District.Downtown => 1.4f,
            District.Medical => 0.8f,
            _ => 0.4f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
    {
        int way = Way(state);
        return new([Painted(plan, "cart", EncounterPaint.PostalCart(plan.Seed, way), 56)], [new EncounterFigure("postman", LookOf(plan, 1), plan.Point("postman"), way == 2 ? AnimClip.Hurt : AnimClip.Idle, way != 2)]);
    }

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("cart", 0, 0);
        plan.Put("left", -32, 0);
        plan.Put("right", 32, 0);
        plan.Put("postman", -44, 12);
        plan.Put("letters", -14, 8);
        plan.Put("parcels", 18, 8);
        plan.Spot("letters", 6, 14, 16);
        plan.Spot("parcels", 6, 14, 16);
    }

    /// <inheritdoc />
    protected override EncounterAction? Offer(EncounterPlan plan, EncounterWho who, string spot)
        => spot == "parcels"
            ? new("E  Hold to tear open the parcels for anything useful", ActionIcon.Search, "b", 3f)
            : new("E  Hold to take the bundle of letters to deliver", ActionIcon.Search, "a", 2f);

    /// <inheritdoc />
    protected override void Complete(IEncounterHost host, EncounterPlan plan, int peer, string choice)
    {
        SeededRandom random = Reward(plan, 1);
        if (choice == "a")
        {
            host.Give(peer, [EncounterLoot.Flavor(plan.District, random)]);
            host.Reveal(peer, plan.Zone, plan.Anchor);
            host.Morale();
            host.Bark(plan.Zone, plan.Point("postman"), "The top one is for a window that still has a light in it. Thank you.");
            host.Sound("pickup", plan.Zone, plan.Point("cart"));
            return;
        }

        host.Give(peer, LootTable.Belongings(random, plan.District));
        host.Sound("search", plan.Zone, plan.Point("cart"));
        host.Bark(plan.Zone, plan.Point("postman"), "That was someone's birthday.");
    }
}
