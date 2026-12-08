namespace Markwardt.ZombieSurvival;

/// <summary>A wall of scrawled arrows and warnings left by other survivors. Reading it points at the nearest source building not yet connected.</summary>
public sealed class GraffitiEncounter : OneShotEncounter
{
    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.Graffiti;

    /// <inheritdoc />
    public override string Name => "Survivor graffiti";

    /// <inheritdoc />
    protected override string Focus => "wall";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Downtown => 3f,
            District.Midtown or District.Industrial => 2f,
            District.Suburbs => 1.2f,
            _ => 1f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new([Painted(plan, "wall", EncounterPaint.Graffiti(plan.Seed, state.Done))], []);

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("wall", 0, 0);
        plan.Spot("wall", 10, 40, 22);
    }

    /// <inheritdoc />
    protected override EncounterAction? Offer(EncounterPlan plan, EncounterWho who)
        => new("E  Hold to read the writing on the wall", ActionIcon.Use, "take", 1.5f);

    /// <inheritdoc />
    protected override void Complete(IEncounterHost host, EncounterPlan plan, int peer, string step)
    {
        host.Reveal(peer, plan.Zone, plan.Anchor);
        host.Sound("click", plan.Zone, plan.Anchor);
    }
}
