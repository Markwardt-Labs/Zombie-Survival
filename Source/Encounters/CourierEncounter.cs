namespace Markwardt.ZombieSurvival;

/// <summary>A courier who did not make it, with a satchel at their side. Searching it gives a map fragment and the goods of the district.</summary>
public sealed class CourierEncounter : OneShotEncounter
{
    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.Courier;

    /// <inheritdoc />
    public override string Name => "Dead courier";

    /// <inheritdoc />
    protected override string Focus => "satchel";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Downtown => 3f,
            District.Midtown or District.Waterfront => 2f,
            District.Suburbs => 1.5f,
            _ => 1f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new(state.Done ? [Prop(plan, "blood", "blood_pool")] : [Prop(plan, "blood", "blood_pool"), Prop(plan, "satchel", "duffel_st")], []);

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("blood", -8, 6);
        plan.Put("satchel", 20, 4);
        plan.Spot("satchel", 8, 38, 18);
    }

    /// <inheritdoc />
    protected override EncounterAction? Offer(EncounterPlan plan, EncounterWho who)
        => new("E  Hold to search the courier's satchel", ActionIcon.Use, "take", 3f);

    /// <inheritdoc />
    protected override void Complete(IEncounterHost host, EncounterPlan plan, int peer, string step)
    {
        host.Give(peer, [("mapfragment", 1), EncounterLoot.Flavor(plan.District, Reward(plan, 1))]);
        host.Sound("pickup", plan.Zone, plan.Anchor);
    }
}
