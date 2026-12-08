namespace Markwardt.ZombieSurvival;

/// <summary>A hunter's blind of canvas and crates with arrows and blades stashed behind it. Rummaging at night draws the dead that walk the streets then.</summary>
public sealed class ArcherBlindEncounter : OneShotEncounter
{
    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.ArcherBlind;

    /// <inheritdoc />
    public override string Name => "Archer's blind";

    /// <inheritdoc />
    protected override string Focus => "blind";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Suburbs => 2.2f,
            District.OldTown or District.Midtown => 1.4f,
            District.Industrial or District.Waterfront => 0.6f,
            _ => 0.8f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new([Prop(plan, "blind", "tent_dome", plan.Seed % 2 == 0, 40), Prop(plan, "crates", "crate_pile", false, 24)], []);

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("blind", 0, 0);
        plan.Put("crates", 54, 6);
        plan.Spot("blind", 30, 60, 22);
    }

    /// <inheritdoc />
    protected override EncounterAction? Offer(EncounterPlan plan, EncounterWho who)
        => new(who.Night ? "E  Hold to rummage the blind (it is dark, and the dead hear)" : "E  Hold to rummage the hunter's blind", ActionIcon.Search, "take", who.Night ? 3.5f : 2.5f);

    /// <inheritdoc />
    protected override void Complete(IEncounterHost host, EncounterPlan plan, int peer, string step)
    {
        SeededRandom random = Reward(plan, 1);
        List<(string Id, int Count)> loot = [("arrow", random.Int(4, 9)), EncounterLoot.Flavor(plan.District, random)];
        if (random.Chance(0.45f))
        {
            loot.Add(("throwingknife", 1));
        }

        host.Give(peer, loot);
        host.Sound("pickup", plan.Zone, plan.Anchor);
        if (host.Night)
        {
            host.SpawnZombies(plan.Zone, plan.Anchor, 1 + Math.Min(2, host.Group / 2), 200f, 320f);
        }
    }
}
