namespace Markwardt.ZombieSurvival;

/// <summary>A work lamp somebody left burning on its battery. By day it is only a pale bulb; after dark it throws a pool of light that draws moths and, now and then, the dead, until the battery is pulled.</summary>
public sealed class WorkLampEncounter : DailyEncounter
{
    private static readonly float duskHour = 19f;

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.WorkLamp;

    /// <inheritdoc />
    public override string Name => "Lamp left burning";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Downtown or District.Military or District.Industrial => 2f,
            District.Midtown or District.Medical or District.Waterfront => 1f,
            _ => 0f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new([Painted(plan, Focus, EncounterPaint.WorkLamp(plan.Seed, !state.Done))], [])
        {
            Light = state.Has("dusk") && !state.Done ? new EncounterLight(plan.Point(Focus) + new Vector2(-2f, -18f), 1.5f) : null,
        };

    /// <inheritdoc />
    public override void Animate(CanvasItem canvas, EncounterPlan plan, EncounterState state, double clock)
    {
        if (state.Done)
        {
            return;
        }

        EncounterPaint.LampLight(canvas, plan.Point(Focus), clock, plan.Seed, state.Has("dusk"));
    }

    /// <inheritdoc />
    protected override EncounterAction? ActionAt(EncounterPlan plan, EncounterState state, EncounterWho who, string spot)
        => state.Done ? null : new EncounterAction("E  Hold to pull the battery and put the lamp out", ActionIcon.Search, "take", who.FirstOf("wrench") != null ? 1.2f : 2.5f);

    /// <inheritdoc />
    protected override bool Apply(IEncounterHost host, EncounterPlan plan, EncounterState state, int peer, string step)
    {
        if (state.Done || step != "take")
        {
            return false;
        }

        host.Flag(plan, "done");
        SeededRandom random = Reward(plan, 1);
        host.Give(peer, [("battery", random.Int(2, 5)), ("wire", random.Int(1, 3))]);
        host.Sound("phoneclick", plan.Zone, plan.Point(Focus));
        return true;
    }

    /// <inheritdoc />
    protected override void Idle(IEncounterHost host, EncounterPlan plan, EncounterState state)
    {
        if (state.Done)
        {
            return;
        }

        if (!state.Has("dusk") && Late(host.Hour, duskHour))
        {
            host.Flag(plan, "dusk");
        }

        if (state.Has("dusk") && Every(host, plan, state, "draw", 340f, 12f))
        {
            host.Sound("lampbuzz", plan.Zone, plan.Point(Focus));
            host.Lure(plan.Zone, plan.Anchor, 300f);
        }
    }
}
