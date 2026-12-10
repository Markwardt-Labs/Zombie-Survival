namespace Markwardt.ZombieSurvival;

/// <summary>A delivery drone that came down with its parcel still clipped under it. It chirps for help as long as its battery holds out, and the dead come to the chirping until somebody takes the parcel and pulls the battery.</summary>
public sealed class CrashedDroneEncounter : DailyEncounter
{
    private static readonly float beepSeconds = 3.2f;

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.CrashedDrone;

    /// <inheritdoc />
    public override bool MovesPastItsDay => false;

    /// <inheritdoc />
    public override string Name => "Crashed drone";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Downtown => 3f,
            District.Midtown => 2f,
            District.Medical or District.Military or District.Industrial => 1f,
            _ => 0f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new([Painted(plan, Focus, EncounterPaint.Drone(plan.Seed, state.Done))], []);

    /// <inheritdoc />
    public override void Animate(CanvasItem canvas, EncounterPlan plan, EncounterState state, double clock)
    {
        if (!state.Done)
        {
            EncounterPaint.DroneSigns(canvas, plan.Point(Focus), clock, beepSeconds);
        }
    }

    /// <inheritdoc />
    protected override EncounterAction? ActionAt(EncounterPlan plan, EncounterState state, EncounterWho who, string spot)
        => state.Done ? null : new EncounterAction("E  Hold to unclip the parcel and pull the battery", ActionIcon.Search, "take", 3f);

    /// <inheritdoc />
    protected override bool Apply(IEncounterHost host, EncounterPlan plan, EncounterState state, int peer, string step)
    {
        if (state.Done || step != "take")
        {
            return false;
        }

        host.Flag(plan, "done");
        SeededRandom random = Reward(plan, 1);
        host.Give(peer, [EncounterLoot.Flavor(plan.District, Reward(plan, 2)), ("electronics", random.Int(1, 3)), ("battery", 1)]);
        host.Sound("boxrip", plan.Zone, plan.Point(Focus));
        return true;
    }

    /// <inheritdoc />
    protected override void Idle(IEncounterHost host, EncounterPlan plan, EncounterState state)
    {
        if (!state.Done && OnBeat(host, plan, state, "beep", 380f, beepSeconds))
        {
            host.Sound("dronebeep", plan.Zone, plan.Point(Focus));
            host.Lure(plan.Zone, plan.Anchor, 300f);
        }
    }
}
