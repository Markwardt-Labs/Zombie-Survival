namespace Markwardt.ZombieSurvival;

/// <summary>A field telephone somebody strung up by the walk, ringing. It rings the dead in for as long as nobody answers. Picking it up gets a voice that names a place worth going to; left ringing long enough, whoever is calling gives up.</summary>
public sealed class RingingPhoneEncounter : DailyEncounter
{
    private static readonly float ringSeconds = 3.5f;

    private static readonly float patienceSeconds = 49f;

    private static readonly string[] calls =
    [
        "Anyone? Good. Write this down, I will not say it twice.",
        "Line three still works! Listen, there is a place you should see.",
        "You picked up. Nobody picks up. Here, take this down.",
        "This is the old exchange. We saw lights. Go and look.",
        "Do not tell me your name. Just go where I say.",
        "I count windows from up here. One of them is worth your while.",
    ];

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.RingingPhone;

    /// <inheritdoc />
    public override bool MovesPastItsDay => false;

    /// <inheritdoc />
    public override string Name => "Ringing field phone";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Midtown or District.Downtown => 2f,
            District.Medical or District.OldTown => 1f,
            District.Waterfront => 0.5f,
            _ => 0f,
        };

    /// <summary>Returns the line the caller says at this phone.</summary>
    public static string CallOf(EncounterPlan plan)
        => calls[plan.Seed % calls.Length];

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new([Painted(plan, Focus, EncounterPaint.FieldPhone(plan.Seed, state.Has("answered")))], []);

    /// <inheritdoc />
    public override void Animate(CanvasItem canvas, EncounterPlan plan, EncounterState state, double clock)
    {
        if (!state.Done && state.Has("ringing"))
        {
            EncounterPaint.PhoneRing(canvas, plan.Point(Focus), clock, ringSeconds);
        }
    }

    /// <inheritdoc />
    protected override EncounterAction? ActionAt(EncounterPlan plan, EncounterState state, EncounterWho who, string spot)
        => state.Done ? null : new EncounterAction("E  Pick up the handset", ActionIcon.Talk, "answer", 0.6f);

    /// <inheritdoc />
    protected override bool Apply(IEncounterHost host, EncounterPlan plan, EncounterState state, int peer, string step)
    {
        if (state.Done || step != "answer")
        {
            return false;
        }

        host.Flag(plan, "answered");
        host.Flag(plan, "done");
        host.Sound("phoneclick", plan.Zone, plan.Point(Focus));
        host.Bark(plan.Zone, plan.Point(Focus), CallOf(plan));
        host.Reveal(peer, plan.Zone, plan.Anchor);
        host.Morale();
        return true;
    }

    /// <inheritdoc />
    protected override void Idle(IEncounterHost host, EncounterPlan plan, EncounterState state)
    {
        if (state.Done || !OnBeat(host, plan, state, "ring", 420f, ringSeconds))
        {
            return;
        }

        if (state.Timer("patience") < 0f)
        {
            state.StartTimer("patience", patienceSeconds);
        }

        host.Flag(plan, "ringing");
        host.Sound("phonering", plan.Zone, plan.Point(Focus));
        host.Lure(plan.Zone, plan.Anchor, 360f);
    }

    /// <inheritdoc />
    protected override void OnTimer(IEncounterHost host, EncounterPlan plan, EncounterState state, string timer)
    {
        if (timer == "patience" && !state.Done)
        {
            host.Flag(plan, "done");
            host.Sound("phoneclick", plan.Zone, plan.Point(Focus));
        }
    }
}
