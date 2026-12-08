namespace Markwardt.ZombieSurvival;

/// <summary>A small camp that was left in a hurry: a tent, a cold fire and a rack of cured meat and rope.</summary>
public sealed class HunterCampEncounter : OneShotEncounter
{
    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.HunterCamp;

    /// <inheritdoc />
    public override string Name => "Hunter's camp";

    /// <inheritdoc />
    protected override string Focus => "tent";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Suburbs => 2.5f,
            District.OldTown => 2f,
            District.Waterfront => 1.5f,
            District.Military or District.Industrial => 0.4f,
            _ => 1f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new([Prop(plan, "tent", plan.Seed % 2 == 0 ? "tent" : "tent_dome", plan.Seed % 3 == 0, 40), Prop(plan, "fire", "fire_barrel")], []);

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("tent", 0, 0);
        plan.Put("fire", 44, 6);
        plan.Spot("tent", 10, 52, 18);
    }

    /// <inheritdoc />
    protected override EncounterAction? Offer(EncounterPlan plan, EncounterWho who)
        => new("E  Hold to search the hunter's camp", ActionIcon.Use, "take", 3f);

    /// <inheritdoc />
    protected override void Complete(IEncounterHost host, EncounterPlan plan, int peer, string step)
    {
        SeededRandom random = Reward(plan, 1);
        List<(string Id, int Count)> loot = [("jerky", random.Int(2, 4)), ("rope", 1), (random.Pick(["bandage", "gauze", "matches", "herbalsalve"]), random.Int(1, 2))];
        if (random.Chance(0.25f))
        {
            loot.Add(("spear", 1));
        }

        host.Give(peer, loot);
        host.Sound("pickup", plan.Zone, plan.Anchor);
    }
}
