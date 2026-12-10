namespace Markwardt.ZombieSurvival;

/// <summary>A pot left on a brazier by people who ran. It simmers through the day; by evening it has boiled dry and burns, and the smoke and smell bring the dead.</summary>
public sealed class StewPotEncounter : DailyEncounter
{
    private static readonly float burnHour = 16.5f;

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.StewPot;

    /// <inheritdoc />
    public override string Name => "Pot on a brazier";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.OldTown => 3f,
            District.Suburbs or District.Waterfront => 1f,
            _ => 0f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new([Painted(plan, Focus, EncounterPaint.BrazierPot(plan.Seed, state.Has("burnt"), state.Done))], []);

    /// <inheritdoc />
    public override void Animate(CanvasItem canvas, EncounterPlan plan, EncounterState state, double clock)
        => EncounterPaint.PotFire(canvas, plan.Point(Focus), clock, plan.Seed, state.Done ? 0 : state.Has("burnt") ? 2 : 1);

    /// <inheritdoc />
    protected override EncounterAction? ActionAt(EncounterPlan plan, EncounterState state, EncounterWho who, string spot)
    {
        if (state.Done)
        {
            return null;
        }

        string what = state.Has("burnt") ? "knock the burnt pot off the coals" : "ladle the stew into tins";
        return new EncounterAction($"E  Hold to {what}", ActionIcon.Use, "take", 2.5f);
    }

    /// <inheritdoc />
    protected override bool Apply(IEncounterHost host, EncounterPlan plan, EncounterState state, int peer, string step)
    {
        if (state.Done || step != "take")
        {
            return false;
        }

        bool burnt = state.Has("burnt");
        host.Flag(plan, "done");
        SeededRandom random = Reward(plan, 1);
        host.Give(peer, burnt ? [("charcoal", random.Int(2, 4))] : [("soup", random.Int(2, 4)), ("herbs", 1)]);
        host.Sound("potclank", plan.Zone, plan.Point(Focus));
        return true;
    }

    /// <inheritdoc />
    protected override void Idle(IEncounterHost host, EncounterPlan plan, EncounterState state)
    {
        if (state.Done)
        {
            return;
        }

        if (!state.Has("burnt") && Late(host.Hour, burnHour))
        {
            host.Flag(plan, "burnt");
        }

        if (Every(host, plan, state, "bubble", 220f, 5f))
        {
            host.Sound("potsimmer", plan.Zone, plan.Point(Focus));
            if (state.Has("burnt"))
            {
                host.Lure(plan.Zone, plan.Anchor, 340f);
            }
        }
    }
}
