namespace Markwardt.ZombieSurvival;

/// <summary>A small memorial of photographs and candles. Leaving a cloth, fruit, tea or a bottle lights it and lifts the mood of the survivors at the base.</summary>
public sealed class ShrineEncounter : EncounterBase
{
    private static readonly string[] offerings = ["cloth", "fruit", "tea", "bottle", "bar"];

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.Shrine;

    /// <inheritdoc />
    public override string Name => "Memorial shrine";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.OldTown => 3f,
            District.Suburbs or District.Midtown or District.Medical => 2f,
            District.Downtown => 1.2f,
            _ => 0.8f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new([Painted(plan, "shrine", EncounterPaint.Shrine(plan.Seed, state.Done), 26), Prop(plan, "pots", "flower_pots")], []);

    /// <inheritdoc />
    public override void Animate(CanvasItem canvas, EncounterPlan plan, EncounterState state, double clock)
    {
        if (state.Done)
        {
            EncounterPaint.Candles(canvas, plan.Point("shrine"), clock);
        }
    }

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("shrine", 0, 0);
        plan.Put("pots", 32, 5);
        plan.Spot("shrine", 9, 36, 18);
    }

    /// <inheritdoc />
    protected override EncounterAction? ActionAt(EncounterPlan plan, EncounterState state, EncounterWho who, string spot)
    {
        if (state.Done)
        {
            return null;
        }

        return who.FirstOf(offerings) is { } item
            ? new EncounterAction($"E  Leave a {NameOf(item)} at the shrine", "offer", 1.5f, item, 1)
            : new EncounterAction("Memorial shrine: leave a small offering", Hint: "Photographs and wilted flowers. Leave a cloth, some fruit, tea, a bottle or a bar.");
    }

    /// <inheritdoc />
    protected override bool Apply(IEncounterHost host, EncounterPlan plan, EncounterState state, int peer, string step)
    {
        if (step != "offer" || state.Done)
        {
            return false;
        }

        host.Flag(plan, "done");
        host.Morale();
        host.Banner("The survivors will hear of your kindness");
        host.Sound("calm", plan.Zone, plan.Anchor);
        return true;
    }
}
