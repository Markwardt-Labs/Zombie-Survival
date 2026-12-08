namespace Markwardt.ZombieSurvival;

/// <summary>A mechanic pinned under a car that slipped off its jack. A bar to lever the car frees them in a few seconds, bare hands take twice as long, and the mechanic pays with a repair kit and whatever parts are in their pockets.</summary>
public sealed class MechanicEncounter : OneShotEncounter
{
    private static readonly string[] levers = ["crowbar", "halligan", "tireiron", "sledge", "pickaxe"];

    /// <summary>Gets the seconds freeing the mechanic takes with a lever and without.</summary>
    public static readonly (float Tool, float Bare) Seconds = (3.5f, 8f);

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.Mechanic;

    /// <inheritdoc />
    public override string Name => "Mechanic under a car";

    /// <inheritdoc />
    protected override bool OnRoad => true;

    /// <inheritdoc />
    protected override string Focus => "car";

    /// <inheritdoc />
    protected override string? Cry => "Under here! The jack gave! Somebody!";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Industrial => 3f,
            District.Suburbs or District.Midtown => 2f,
            District.Military or District.Waterfront => 1f,
            _ => 0.6f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new(
            [Prop(plan, "car", plan.Seed % 2 == 0 ? "car_sedan" : "car_van", plan.Seed % 3 == 0, 70)],
            state.Done ? [] : [new EncounterFigure("mechanic", LookOf(plan, 2), plan.Point("car") + new Vector2(plan.Seed % 3 == 0 ? 52f : -52f, 12f), AnimClip.Hurt, plan.Seed % 3 == 0)]);

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("car", 0, 0);
        plan.Spot("car", 12, 62, 20);
    }

    /// <inheritdoc />
    protected override EncounterAction? Offer(EncounterPlan plan, EncounterWho who)
        => who.FirstOf(levers) is { } tool
            ? new($"E  Hold to lever the car up with a {NameOf(tool)}", ActionIcon.Use, "take", Seconds.Tool)
            : new("E  Hold to heave the car up by hand (slow)", ActionIcon.Use, "take", Seconds.Bare);

    /// <inheritdoc />
    protected override void Complete(IEncounterHost host, EncounterPlan plan, int peer, string step)
    {
        SeededRandom random = Reward(plan, 1);
        host.Give(peer, [("repairkit", 1), (random.Pick(["gears", "springs", "fittings", "wire"]), random.Int(2, 5)), ("scrap", random.Int(2, 5))]);
        host.Bark(plan.Zone, plan.Anchor, "My legs work. Thank you. Take the kit, it is the last one I made.");
        host.Sound("bash", plan.Zone, plan.Anchor);
        host.SpawnZombies(plan.Zone, plan.Anchor, 1 + Math.Min(2, host.Group / 3), 160f, 280f);
    }
}
