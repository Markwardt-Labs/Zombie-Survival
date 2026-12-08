namespace Markwardt.ZombieSurvival;

/// <summary>A wrecked bicycle with a saddlebag still strapped on: tape, a spare chain and a pump, for whoever looks.</summary>
public sealed class CyclistEncounter : OneShotEncounter
{
    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.Cyclist;

    /// <inheritdoc />
    public override string Name => "Cyclist's saddlebag";

    /// <inheritdoc />
    protected override string Focus => "bike";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Suburbs or District.Midtown => 2f,
            District.Downtown or District.Waterfront => 1.2f,
            _ => 0.7f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new(state.Done ? [Prop(plan, "bike", "bike_wreck", plan.Seed % 2 == 0, 24)] : [Prop(plan, "bike", "bike_wreck", plan.Seed % 2 == 0, 24), Prop(plan, "bag", "toolbox_st", false, 12)], []);

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("bike", 0, 0);
        plan.Put("bag", 34, 6);
        plan.Spot("bike", 8, 52, 20);
    }

    /// <inheritdoc />
    protected override EncounterAction? Offer(EncounterPlan plan, EncounterWho who)
        => new("E  Hold to open the saddlebag", ActionIcon.Search, "take", 2f);

    /// <inheritdoc />
    protected override void Complete(IEncounterHost host, EncounterPlan plan, int peer, string step)
    {
        SeededRandom random = Reward(plan, 1);
        List<(string Id, int Count)> loot = [("tape", random.Int(1, 3)), ("quickpatch", 1)];
        if (random.Chance(0.4f))
        {
            loot.Add(("bicyclechain", 1));
        }
        else
        {
            loot.Add(("rope", random.Int(1, 3)));
        }

        host.Give(peer, loot);
        host.Sound("pickup", plan.Zone, plan.Anchor);
    }
}
