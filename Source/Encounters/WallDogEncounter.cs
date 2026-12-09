namespace Markwardt.ZombieSurvival;

/// <summary>A dog caught under the heap of a fallen wall, whining in a gap too small to climb out of. Clearing the bricks is slow and loud; the dog stays by the scattered rubble afterwards and its owner's food is the thanks.</summary>
public sealed class WallDogEncounter : EncounterBase
{
    private static readonly string[] food = ["jerky", "beans", "bar", "soup", "meal"];

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.WallDog;

    /// <inheritdoc />
    public override string Name => "Dog under the wall";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Suburbs => 2f,
            District.Midtown or District.OldTown => 1.5f,
            District.Industrial => 1.2f,
            _ => 0.6f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => state.Done
            ? new([Prop(plan, "rubble", "rubble_scatter"), Painted(plan, "dog", EncounterPaint.Dog(plan.Seed, true), 18)], [])
            : new([Painted(plan, "heap", EncounterPaint.RubbleDog(plan.Seed), 74)], []);

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("heap", 0, 0);
        plan.Put("rubble", 0, 2);
        plan.Put("dog", -30, 10);
        plan.Spot("heap", 12, 34, 18);
    }

    /// <inheritdoc />
    protected override EncounterAction? ActionAt(EncounterPlan plan, EncounterState state, EncounterWho who, string spot)
        => state.Done ? null : new EncounterAction("E  Hold to pull the bricks off the trapped dog (noisy)", ActionIcon.Take, "free", 5f);

    /// <inheritdoc />
    protected override bool Apply(IEncounterHost host, EncounterPlan plan, EncounterState state, int peer, string step)
    {
        if (step != "free" || state.Done)
        {
            return false;
        }

        host.Flag(plan, "done");
        SeededRandom random = Reward(plan, 3);
        host.Give(peer, [(random.Pick(food), random.Int(2, 4)), EncounterLoot.Flavor(plan.District, random)]);
        host.Bark(plan.Zone, plan.Point("dog"), "Woof! Woof!");
        host.Sound("rubble", plan.Zone, plan.Anchor);
        host.SpawnZombies(plan.Zone, plan.Anchor, host.Night ? 2 : 1, 180f, 300f);
        return true;
    }

    /// <inheritdoc />
    protected override void Idle(IEncounterHost host, EncounterPlan plan, EncounterState state)
    {
        if (!state.Done)
        {
            ScheduleBark(host, plan, state, "heap", 320f, 6f);
        }
    }

    /// <inheritdoc />
    protected override void OnTimer(IEncounterHost host, EncounterPlan plan, EncounterState state, string timer)
    {
        if (timer == "bark" && !state.Done)
        {
            host.Sound("dogyip", plan.Zone, plan.Point("heap"));
            state.StartTimer("quiet", 12f);
        }
    }
}
