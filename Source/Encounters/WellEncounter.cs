namespace Markwardt.ZombieSurvival;

/// <summary>An old stone well with a rope and a bucket. An empty bottle is filled with water that is fit to drink once it is boiled, or as it is for a hardy stomach.</summary>
public sealed class WellEncounter : OneShotEncounter
{
    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.Well;

    /// <inheritdoc />
    public override string Name => "Well";

    /// <inheritdoc />
    protected override string Focus => "well";

    /// <inheritdoc />
    protected override string[] Steps => ["fill"];

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.OldTown => 2.4f,
            District.Suburbs => 1.8f,
            District.Waterfront or District.Midtown => 0.8f,
            _ => 0.4f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new([Prop(plan, "well", "stone_well", false, 36), Prop(plan, "flowers", "flower_pots", false, 12)], []);

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("well", 0, 0);
        plan.Put("flowers", -46, 8);
        plan.Spot("well", 14, 44, 20);
    }

    /// <inheritdoc />
    protected override EncounterAction? Offer(EncounterPlan plan, EncounterWho who)
        => who.Count("bottle") > 0
            ? new("E  Hold to fill an empty bottle at the well", ActionIcon.Use, "fill", 2.5f, "bottle", 1)
            : new("An old well. An empty bottle would hold the water", ActionIcon.Use);

    /// <inheritdoc />
    protected override void Complete(IEncounterHost host, EncounterPlan plan, int peer, string step)
    {
        host.Give(peer, [("water", 2)]);
        host.Sound("pickup", plan.Zone, plan.Anchor);
    }
}
