namespace Markwardt.ZombieSurvival;

/// <summary>A city loudspeaker truck still repeating its evacuation message on a failing battery. While it plays, the message now and then calls a straggler up the street; cutting its wire gives parts from the amplifier and ends the message with one last squeal.</summary>
public sealed class LoudspeakerTruckEncounter : EncounterBase
{
    private static readonly string[] messages =
    [
        "Remain calm. Proceed to the nearest assembly point. Do not approach infected persons.",
        "This district is under quarantine. Return to your homes. Do not attempt to leave.",
        "Evacuation buses depart on the hour. Bring identification. Bring nothing else.",
    ];

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.LoudspeakerTruck;

    /// <inheritdoc />
    public override string Name => "Loudspeaker truck";

    /// <inheritdoc />
    protected override bool OnRoad => true;

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Military => 2f,
            District.Medical => 1.6f,
            District.Downtown => 1.4f,
            District.Midtown => 1.2f,
            _ => 0.5f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new([Painted(plan, "truck", EncounterPaint.LoudspeakerTruck(plan.Seed, !state.Done), 104)], []);

    /// <inheritdoc />
    public override void Animate(CanvasItem canvas, EncounterPlan plan, EncounterState state, double clock)
    {
        if (state.Done)
        {
            return;
        }

        float pulse = 0.5f + (0.5f * MathF.Sin((float)(clock * 3d)));
        Vector2 lamp = plan.Point("truck") + new Vector2(34f, -45f);
        canvas.DrawRect(new Rect2(lamp.X - 9f, lamp.Y - 7f, 18f, 14f), new Color(1f, 0.7f, 0.2f, 0.06f + (0.12f * pulse)));
        canvas.DrawRect(new Rect2(lamp.X - 5f, lamp.Y - 4f, 10f, 8f), new Color(1f, 0.75f, 0.25f, 0.1f + (0.2f * pulse)));
    }

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("truck", 0, 2);
        plan.Put("cab", 40, 6);
        plan.Spot("cab", 6, 32, 14);
    }

    /// <inheritdoc />
    protected override EncounterAction? ActionAt(EncounterPlan plan, EncounterState state, EncounterWho who, string spot)
        => state.Done ? null : new EncounterAction("E  Hold to cut the loudspeaker wire", ActionIcon.Use, "off", 3f);

    /// <inheritdoc />
    protected override bool Apply(IEncounterHost host, EncounterPlan plan, EncounterState state, int peer, string step)
    {
        if (step != "off" || state.Done)
        {
            return false;
        }

        host.Flag(plan, "done");
        SeededRandom random = Reward(plan, 1);
        host.Give(peer, [EncounterLoot.Flavor(District.Downtown, random), ("battery", random.Int(1, 3))]);
        host.Sound("static", plan.Zone, plan.Point("truck"));
        host.SpawnZombies(plan.Zone, plan.Point("truck"), 2, 180f, 300f);
        return true;
    }

    /// <inheritdoc />
    protected override void Idle(IEncounterHost host, EncounterPlan plan, EncounterState state)
    {
        if (!state.Done && !state.Has("call3"))
        {
            ScheduleBark(host, plan, state, "truck", 420f, 6f);
        }
    }

    /// <inheritdoc />
    protected override void OnTimer(IEncounterHost host, EncounterPlan plan, EncounterState state, string timer)
    {
        if (timer != "bark" || state.Done)
        {
            return;
        }

        int calls = (state.Has("call1") ? 1 : 0) + (state.Has("call2") ? 1 : 0);
        host.Bark(plan.Zone, plan.Point("truck") + new Vector2(0f, -30f), messages[(Math.Abs(plan.Seed) + calls) % messages.Length]);
        host.Sound("radioblip", plan.Zone, plan.Point("truck"));
        host.Flag(plan, $"call{calls + 1}");
        host.SpawnZombies(plan.Zone, plan.Point("truck"), 1, 240f, 380f);
        state.StartTimer("quiet", 20f);
    }
}
