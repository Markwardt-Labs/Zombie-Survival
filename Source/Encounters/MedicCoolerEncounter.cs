namespace Markwardt.ZombieSurvival;

/// <summary>A medic's cooler packed with ice, left on the walk. The ice is going: before midday the cold things inside are still good, after it only the dressings are.</summary>
public sealed class MedicCoolerEncounter : DailyEncounter
{
    private static readonly float meltHour = 13f;

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.MedicCooler;

    /// <inheritdoc />
    public override string Name => "Medic's cooler";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Medical => 3f,
            District.Military => 1f,
            _ => 0f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new([Painted(plan, Focus, EncounterPaint.Cooler(plan.Seed, state.Has("warm"), state.Done))], []);

    /// <inheritdoc />
    public override void Animate(CanvasItem canvas, EncounterPlan plan, EncounterState state, double clock)
    {
        Vector2 foot = plan.Point(Focus);
        if (state.Has("warm"))
        {
            if (!state.Done)
            {
                EncounterPaint.Flies(canvas, foot + new Vector2(0f, -18f), clock, plan.Seed);
            }
        }
        else if (!state.Done)
        {
            EncounterPaint.Drip(canvas, foot + new Vector2(11f, -11f), clock);
        }
    }

    /// <inheritdoc />
    protected override EncounterAction? ActionAt(EncounterPlan plan, EncounterState state, EncounterWho who, string spot)
    {
        if (state.Done)
        {
            return null;
        }

        string what = state.Has("warm") ? "open the cooler. The ice is water by now" : "open the cooler while the ice holds";
        return new EncounterAction($"E  Hold to {what}", ActionIcon.Search, "take", 2f);
    }

    /// <inheritdoc />
    protected override bool Apply(IEncounterHost host, EncounterPlan plan, EncounterState state, int peer, string step)
    {
        if (state.Done || step != "take")
        {
            return false;
        }

        bool warm = state.Has("warm");
        host.Flag(plan, "done");
        SeededRandom random = Reward(plan, 1);
        List<(string Id, int Count)> loot = [("bandage", random.Int(2, 4))];
        if (!warm)
        {
            loot.Add(random.Chance(0.4f) ? ("medkit", 1) : ("antiseptic", random.Int(1, 3)));
            loot.Add(("cleanwater", 1));
        }

        host.Give(peer, loot);
        host.Sound("latchclack", plan.Zone, plan.Point(Focus));
        return true;
    }

    /// <inheritdoc />
    protected override void Idle(IEncounterHost host, EncounterPlan plan, EncounterState state)
    {
        if (!state.Done && !state.Has("warm") && Late(host.Hour, meltHour))
        {
            host.Flag(plan, "warm");
        }
    }
}
