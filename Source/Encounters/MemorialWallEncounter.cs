namespace Markwardt.ZombieSurvival;

/// <summary>A makeshift memorial wall of photographs and names with a mourner standing before it. Adding a name and a flower is a small kindness that lifts the base; the candles at the foot are lit afterwards and the mourner points the way to the nearest place with its lights on.</summary>
public sealed class MemorialWallEncounter : OneShotEncounter
{
    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.MemorialWall;

    /// <inheritdoc />
    public override string Name => "Memorial wall";

    /// <inheritdoc />
    protected override string Focus => "mourner";

    /// <inheritdoc />
    protected override string? Cry => "Have you lost someone too? There is room on the wall.";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.OldTown => 2.4f,
            District.Suburbs or District.Medical => 1.6f,
            District.Midtown => 1.2f,
            District.Downtown => 1f,
            _ => 0.8f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new([Painted(plan, "wall", EncounterPaint.MemorialWall(plan.Seed, state.Done), 70)], [new EncounterFigure("mourner", LookOf(plan, 1), plan.Point("mourner"), AnimClip.Idle, plan.Seed % 2 == 0)]);

    /// <inheritdoc />
    public override void Animate(CanvasItem canvas, EncounterPlan plan, EncounterState state, double clock)
    {
        if (state.Done)
        {
            EncounterPaint.Candles(canvas, plan.Point("wall") + new Vector2(0f, 6f), clock);
        }
    }

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("wall", 0, 0);
        plan.Put("mourner", plan.Seed % 2 == 0 ? 52 : -52, 12);
        plan.Spot("wall", 14, 40, 18);
    }

    /// <inheritdoc />
    protected override EncounterAction? Offer(EncounterPlan plan, EncounterWho who)
        => new("E  Hold to add a name and a flower to the wall", ActionIcon.Talk, "take", 3f);

    /// <inheritdoc />
    protected override void Complete(IEncounterHost host, EncounterPlan plan, int peer, string step)
    {
        host.Morale();
        host.Bark(plan.Zone, plan.Point("mourner"), "Thank you. If you are looking for a lit window, I saw one that way last night.");
        host.Reveal(peer, plan.Zone, plan.Anchor);
        host.Sound("funeralbell", plan.Zone, plan.Anchor);
    }
}
