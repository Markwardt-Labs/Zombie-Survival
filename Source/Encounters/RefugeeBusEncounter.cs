namespace Markwardt.ZombieSurvival;

/// <summary>A refugee bus stopped dead across the road with its folding door jammed. The driver sits on the curb and warns that they are still inside; forcing the door gives out the luggage and the dead.</summary>
public sealed class RefugeeBusEncounter : OneShotEncounter
{
    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.RefugeeBus;

    /// <inheritdoc />
    public override string Name => "Refugee bus";

    /// <inheritdoc />
    protected override bool OnRoad => true;

    /// <inheritdoc />
    protected override string Focus => "driver";

    /// <inheritdoc />
    protected override string? Cry => "Do not open that door. They are all still in there. Every one of them.";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Midtown => 2f,
            District.Downtown => 1.6f,
            District.Suburbs => 1.2f,
            District.Medical => 1f,
            _ => 0.5f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new(
            [Painted(plan, "bus", EncounterPaint.RefugeeBus(plan.Seed, state.Done), 112), Prop(plan, "bags", "suitcase_st")],
            state.Done ? [] : [new EncounterFigure("driver", LookOf(plan, 1), plan.Point("driver"), AnimClip.Idle, false)]);

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("bus", 0, 2);
        plan.Put("bags", 72, 5);
        plan.Put("driver", -74, 8);
        plan.Put("door", -50, 6);
        plan.Spot("door", 6, 26, 14);
    }

    /// <inheritdoc />
    protected override EncounterAction? Offer(EncounterPlan plan, EncounterWho who)
        => LockRules.CanForceWith(who.Held)
            ? new("E  Hold to force the bus door (noisy)", ActionIcon.Use, "take", 3.5f)
            : new("E  Hold to wrench the jammed bus door by hand (noisy)", ActionIcon.Use, "take", 6f);

    /// <inheritdoc />
    protected override void Complete(IEncounterHost host, EncounterPlan plan, int peer, string step)
    {
        host.Give(peer, LootTable.Belongings(Reward(plan, 1), plan.District));
        host.Sound("bash", plan.Zone, plan.Point("door"));
        host.SpawnZombies(plan.Zone, plan.Point("door"), 3 + Math.Min(2, host.Group / 2), 40f, 120f);
    }
}
