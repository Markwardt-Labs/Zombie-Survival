namespace Markwardt.ZombieSurvival;

/// <summary>A car whose radio still plays a signal. Tuning it points the player at the nearest source building they have not connected.</summary>
public sealed class RadioEncounter : EncounterBase
{
    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.Radio;

    /// <inheritdoc />
    public override string Name => "Radio signal";

    /// <inheritdoc />
    protected override bool OnRoad => true;

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Military or District.Downtown => 2.5f,
            District.Suburbs or District.Midtown => 2f,
            District.Industrial or District.Medical => 1.5f,
            _ => 1f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new(
            [Prop(plan, "car", plan.District == District.Military ? "army_jeep" : plan.Seed % 2 == 0 ? "car_sedan" : "car_van", plan.Seed % 3 == 0, 70), Painted(plan, "aerial", EncounterPaint.Aerial(), 0)],
            []);

    /// <inheritdoc />
    public override void Animate(CanvasItem canvas, EncounterPlan plan, EncounterState state, double clock)
    {
        if (!state.Done)
        {
            EncounterPaint.SignalWaves(canvas, plan.Point("aerial") + new Vector2(0f, -14f), clock);
        }
    }

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("car", 0, 0);
        plan.Put("aerial", plan.Seed % 3 == 0 ? -26 : 26, -2);
        plan.Spot("car", 10, 54, 18);
    }

    /// <inheritdoc />
    protected override EncounterAction? ActionAt(EncounterPlan plan, EncounterState state, EncounterWho who, string spot)
        => state.Done ? null : new EncounterAction("E  Hold to tune the car radio", ActionIcon.Radio, "tune", 4f);

    /// <inheritdoc />
    protected override bool Apply(IEncounterHost host, EncounterPlan plan, EncounterState state, int peer, string step)
    {
        if (step != "tune" || state.Done)
        {
            return false;
        }

        host.Flag(plan, "done");
        host.Reveal(peer, plan.Zone, plan.Anchor);
        host.Sound("click", plan.Zone, plan.Anchor);
        return true;
    }

    /// <inheritdoc />
    protected override void Idle(IEncounterHost host, EncounterPlan plan, EncounterState state)
    {
        if (!state.Done)
        {
            ScheduleBark(host, plan, state, "car", 260f, 7f);
        }
    }

    /// <inheritdoc />
    protected override void OnTimer(IEncounterHost host, EncounterPlan plan, EncounterState state, string timer)
    {
        if (timer == "bark" && !state.Done)
        {
            host.Sound("click", plan.Zone, plan.Anchor);
            state.StartTimer("quiet", 6f);
        }
    }
}
