namespace Markwardt.ZombieSurvival;

/// <summary>A dip in the road that filled with water, with a boat hull washed up in it. The engine part is still bolted on: wading in with a rope round the waist is quick, without one it takes long and draws the dead.</summary>
public sealed class FloodedUnderpassEncounter : OneShotEncounter
{
    /// <summary>Gets the seconds the job takes with a rope and without.</summary>
    public static readonly (float Rope, float Bare) Seconds = (4f, 8f);

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.FloodedUnderpass;

    /// <inheritdoc />
    public override string Name => "Flooded underpass";

    /// <inheritdoc />
    protected override bool OnRoad => true;

    /// <inheritdoc />
    protected override string Focus => "hull";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Waterfront => 3f,
            District.Industrial => 2f,
            District.Midtown or District.OldTown => 1f,
            _ => 0.3f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new([Prop(plan, "water", "puddle"), Prop(plan, "water2", "puddle"), Prop(plan, "hull", "boat_hull", plan.Seed % 2 == 0)], []);

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("water", -52, 20);
        plan.Put("water2", 48, 22);
        plan.Put("hull", 0, 0);
        plan.Spot("hull", 14, 70, 20);
    }

    /// <inheritdoc />
    protected override EncounterAction? Offer(EncounterPlan plan, EncounterWho who)
        => who.Has("rope")
            ? new("E  Hold to wade in on a rope and unbolt the engine part", ActionIcon.Smash, "take", Seconds.Rope)
            : new("E  Hold to wade in and unbolt the engine part (slow and loud)", ActionIcon.Smash, "take", Seconds.Bare);

    /// <inheritdoc />
    protected override void Complete(IEncounterHost host, EncounterPlan plan, int peer, string step)
    {
        SeededRandom random = Reward(plan, 1);
        host.Give(peer, [("fittings", random.Int(2, 4)), ("fuel", 1), ("scrap", random.Int(3, 6)), EncounterLoot.Flavor(plan.District, random)]);
        host.Sound("bash", plan.Zone, plan.Anchor);
        host.SpawnZombies(plan.Zone, plan.Anchor, 1 + Math.Min(2, host.Group / 2), 160f, 300f);
    }
}
