namespace Markwardt.ZombieSurvival;

/// <summary>A net of the morning's catch washed up on the walk, with gulls at it. Cutting it free sends them up screaming, which carries; left past midday the gulls have had the best of it and flies have the rest.</summary>
public sealed class GullCatchEncounter : DailyEncounter
{
    private static readonly float turnHour = 13f;

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.GullCatch;

    /// <inheritdoc />
    public override string Name => "Washed up catch";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Waterfront => 3f,
            District.Industrial => 0.5f,
            _ => 0f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new([Painted(plan, Focus, EncounterPaint.NetCatch(plan.Seed, state.Done ? 2 : state.Has("warm") ? 1 : 0))], []);

    /// <inheritdoc />
    public override void Animate(CanvasItem canvas, EncounterPlan plan, EncounterState state, double clock)
    {
        Vector2 net = plan.Point(Focus);
        if (state.Has("warm") && !state.Done)
        {
            EncounterPaint.Flies(canvas, net + new Vector2(0f, -10f), clock, plan.Seed);
        }

        for (int gull = 0; gull < 3; gull++)
        {
            Vector2 at = net + new Vector2((gull - 1) * 21f, gull == 1 ? -9f : 2f);
            if (state.Done)
            {
                if (Just(state, "done", clock, 2.4, out float since))
                {
                    float side = gull == 0 ? -1f : 1f;
                    Vector2 away = new(side * since * (40f + (gull * 18f)), -since * (52f + (gull * 9f)));
                    EncounterPaint.Gull(canvas, at + away, 2 + ((int)((clock * 9d) + gull) % 2), side < 0f);
                }

                continue;
            }

            double beat = (clock * 1.3d) + (gull * 1.1d) + (plan.Seed % 5);
            int frame = beat % 4d < 1.5d && (int)(beat * 5d) % 2 == 0 ? 1 : 0;
            float hop = beat % 5d < 0.4d ? -3f : 0f;
            EncounterPaint.Gull(canvas, at + new Vector2(0f, hop), frame, gull == 2);
        }
    }

    /// <inheritdoc />
    protected override EncounterAction? ActionAt(EncounterPlan plan, EncounterState state, EncounterWho who, string spot)
    {
        if (state.Done)
        {
            return null;
        }

        string what = state.Has("warm") ? "pick over what the gulls left" : "cut the catch free";
        return new EncounterAction($"E  Hold to {what}", ActionIcon.Search, "take", who.FirstOf("knife", "combatknife", "machete") != null ? 1.5f : 3.5f);
    }

    /// <inheritdoc />
    protected override bool Apply(IEncounterHost host, EncounterPlan plan, EncounterState state, int peer, string step)
    {
        if (state.Done || step != "take")
        {
            return false;
        }

        bool spoiled = state.Has("warm");
        host.Flag(plan, "done");
        SeededRandom random = Reward(plan, 1);
        host.Give(peer, [("fish", spoiled ? 1 : random.Int(2, 4)), ("rope", random.Int(1, 3))]);
        host.Sound("gullscream", plan.Zone, plan.Point(Focus));
        host.Lure(plan.Zone, plan.Anchor, 420f);
        return true;
    }

    /// <inheritdoc />
    protected override void Idle(IEncounterHost host, EncounterPlan plan, EncounterState state)
    {
        if (state.Done)
        {
            return;
        }

        if (!state.Has("warm") && Late(host.Hour, turnHour))
        {
            host.Flag(plan, "warm");
        }

        if (Every(host, plan, state, "gulls", 280f, 7.5f))
        {
            host.Sound("gullscream", plan.Zone, plan.Point(Focus));
        }
    }
}
