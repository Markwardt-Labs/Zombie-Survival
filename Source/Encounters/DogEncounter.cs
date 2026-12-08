namespace Markwardt.ZombieSurvival;

/// <summary>A dog barking in a fenced yard. Holding E at the latch opens the gate; the grateful owner's food stash is the reward.</summary>
public sealed class DogEncounter : EncounterBase
{
    private static readonly string[] food = ["jerky", "beans", "bar", "soup", "meal"];

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.Dog;

    /// <inheritdoc />
    public override string Name => "Trapped dog";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Suburbs => 3f,
            District.Midtown or District.OldTown => 2f,
            District.Industrial or District.Waterfront => 1f,
            District.Downtown => 0.8f,
            _ => 0.2f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
    {
        List<EncounterSprite> sprites =
        [
            Prop(plan, "fenceA", "fence_chain"),
            Prop(plan, "fenceB", "fence_chain"),
            Painted(plan, "gate", EncounterPaint.PenGate(state.Done), 0),
            Prop(plan, "bowl", "flower_pots"),
        ];
        if (!state.Done)
        {
            sprites.Add(Painted(plan, "dog", EncounterPaint.Dog(plan.Seed, false), 18));
        }

        return new EncounterPicture(sprites, []);
    }

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("fenceA", -48, 0);
        plan.Put("fenceB", 0, 0);
        plan.Put("gate", 33, 0);
        plan.Put("bowl", -20, 5);
        plan.Put("dog", -8, 4);
        plan.Spot("gate", 10, 22, 18);
    }

    /// <inheritdoc />
    protected override EncounterAction? ActionAt(EncounterPlan plan, EncounterState state, EncounterWho who, string spot)
        => state.Done ? null : new EncounterAction("E  Hold to open the latch and free the dog", ActionIcon.Unlock, "free", 4f);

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
        host.Sound("click", plan.Zone, plan.Point("gate"));
        return true;
    }

    /// <inheritdoc />
    protected override void Idle(IEncounterHost host, EncounterPlan plan, EncounterState state)
    {
        if (!state.Done)
        {
            ScheduleBark(host, plan, state, "dog", 340f, 5f);
        }
    }

    /// <inheritdoc />
    protected override void OnTimer(IEncounterHost host, EncounterPlan plan, EncounterState state, string timer)
    {
        if (timer == "bark" && !state.Done)
        {
            host.Bark(plan.Zone, plan.Point("dog"), "Woof! Woof!");
            state.StartTimer("quiet", 14f);
        }
    }
}
