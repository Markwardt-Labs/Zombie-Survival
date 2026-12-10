namespace Markwardt.ZombieSurvival;

/// <summary>Two stray hens at a nest of eggs. Scattering something to eat keeps them quiet and leaves the whole clutch; snatching the eggs sets them flapping off and screaming, which brings the dead.</summary>
public sealed class LooseHensEncounter : DailyEncounter
{
    private static readonly string[] feed = ["crackers", "bread", "oatcake", "bar"];

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.LooseHens;

    /// <inheritdoc />
    public override string Name => "Loose hens";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Suburbs => 3f,
            District.OldTown => 1.5f,
            District.Midtown => 0.5f,
            _ => 0f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new([Painted(plan, Focus, EncounterPaint.Nest(plan.Seed, state.Has("fed") ? 1 : state.Has("snatched") ? 2 : 0))], []);

    /// <inheritdoc />
    public override void Animate(CanvasItem canvas, EncounterPlan plan, EncounterState state, double clock)
    {
        Vector2 nest = plan.Point(Focus);
        for (int hen = 0; hen < 2; hen++)
        {
            float side = hen == 0 ? -1f : 1f;
            Vector2 at = nest + new Vector2(side * 19f, 1f + hen);
            if (state.Has("snatched"))
            {
                if (!Just(state, "snatched", clock, 2.2, out float since))
                {
                    continue;
                }

                Vector2 away = new(side * since * 70f, -(MathF.Sin(Math.Min(1f, since / 2.2f) * MathF.PI) * 26f) - (since * 12f));
                EncounterPaint.Hen(canvas, at + away, plan.Seed + hen, 2 + ((int)(clock * 14d) % 2), side < 0f);
                continue;
            }

            double beat = (clock * 1.7d) + (hen * 0.9d) + (plan.Seed % 7);
            bool pecking = beat % 3d < 1.4d && (int)(beat * 4d) % 2 == 0;
            float stroll = state.Has("fed") ? side * -6f : MathF.Round(MathF.Sin((float)(clock * 0.5d) + (hen * 3f)) * 5f);
            EncounterPaint.Hen(canvas, at + new Vector2(stroll, 0f), plan.Seed + hen, pecking ? 1 : 0, side > 0f);
        }
    }

    /// <inheritdoc />
    protected override EncounterAction? ActionAt(EncounterPlan plan, EncounterState state, EncounterWho who, string spot)
    {
        if (state.Done)
        {
            return null;
        }

        return who.FirstOf(feed) is { } food
            ? new EncounterAction($"E  Hold to scatter {Some(food)} and gather the eggs", ActionIcon.Search, "feed", 2.5f, food, 1)
            : new EncounterAction("E  Hold to snatch the eggs. The hens will not like it", ActionIcon.Search, "snatch", 1.5f);
    }

    /// <inheritdoc />
    protected override bool Apply(IEncounterHost host, EncounterPlan plan, EncounterState state, int peer, string step)
    {
        if (state.Done || step is not ("feed" or "snatch"))
        {
            return false;
        }

        bool fed = step == "feed";
        host.Flag(plan, fed ? "fed" : "snatched");
        host.Flag(plan, "done");
        SeededRandom random = Reward(plan, 1);
        host.Give(peer, [("eggs", fed ? random.Int(3, 6) : random.Int(1, 3))]);
        host.Sound(fed ? "hencluck" : "hensquawk", plan.Zone, plan.Point(Focus));
        if (!fed)
        {
            host.SpawnZombies(plan.Zone, plan.Anchor, 2, 220f, 340f);
            host.Lure(plan.Zone, plan.Anchor, 520f);
        }

        return true;
    }

    /// <inheritdoc />
    protected override void Idle(IEncounterHost host, EncounterPlan plan, EncounterState state)
    {
        if (!state.Has("snatched") && Every(host, plan, state, "cluck", 260f, 6.5f))
        {
            host.Sound("hencluck", plan.Zone, plan.Point(Focus));
        }
    }
}
