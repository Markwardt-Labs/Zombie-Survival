namespace Markwardt.ZombieSurvival;

/// <summary>A straw hive knocked down onto the walk with its bees about it. A smouldering rag keeps them quiet while the comb comes out; grabbing it bare handed brings the swarm and a yell that carries. From dusk the bees are asleep and the comb is for the taking.</summary>
public sealed class FallenHiveEncounter : DailyEncounter
{
    private static readonly float sleepHour = 19.5f;

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.FallenHive;

    /// <inheritdoc />
    public override string Name => "Fallen hive";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Suburbs or District.OldTown => 2f,
            District.Medical or District.Waterfront => 1.2f,
            District.Industrial => 0.8f,
            _ => 0f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new([Painted(plan, Focus, EncounterPaint.Hive(plan.Seed, state.Done))], []);

    /// <inheritdoc />
    public override void Animate(CanvasItem canvas, EncounterPlan plan, EncounterState state, double clock)
    {
        Vector2 hive = plan.Point(Focus) + new Vector2(0f, -12f);
        if (state.Has("smoked"))
        {
            EncounterPaint.Smoke(canvas, plan.Point(Focus) + new Vector2(15f, -3f), clock);
        }

        if (state.Has("grabbed"))
        {
            // The swarm boils up after the thief and thins out as it goes.
            if (Just(state, "grabbed", clock, 4d, out float since))
            {
                EncounterPaint.Bees(canvas, hive + new Vector2(0f, -since * 7f), clock, plan.Seed, 16, 10f + (since * 12f), 1f - (since / 4f));
            }

            return;
        }

        if (state.Has("asleep"))
        {
            return;
        }

        if (state.Has("smoked"))
        {
            EncounterPaint.Bees(canvas, hive, clock * 0.35d, plan.Seed, 3, 7f, 0.8f);
            return;
        }

        EncounterPaint.Bees(canvas, hive, clock, plan.Seed, 9, 13f, 1f);
    }

    /// <inheritdoc />
    protected override EncounterAction? ActionAt(EncounterPlan plan, EncounterState state, EncounterWho who, string spot)
    {
        if (state.Done)
        {
            return null;
        }

        if (state.Has("asleep") || who.Night)
        {
            return new EncounterAction("E  Hold to ease the comb out while the bees sleep", ActionIcon.Search, "quiet", 3f);
        }

        return who.FirstOf("cloth") != null
            ? new EncounterAction("E  Hold to smoke the bees with a rag and take the comb", ActionIcon.Search, "smoked", 3f, "cloth", 1)
            : new EncounterAction("E  Hold to grab the comb. The bees will object", ActionIcon.Search, "grabbed", 1.5f);
    }

    /// <inheritdoc />
    protected override bool Apply(IEncounterHost host, EncounterPlan plan, EncounterState state, int peer, string step)
    {
        if (state.Done || step is not ("quiet" or "smoked" or "grabbed"))
        {
            return false;
        }

        host.Flag(plan, step == "quiet" ? "asleep" : step);
        host.Flag(plan, "done");
        SeededRandom random = Reward(plan, 1);
        host.Give(peer, step == "grabbed" ? [("honeycomb", 1)] : [("honeycomb", random.Int(2, 4)), ("beeswax", random.Int(1, 3))]);
        host.Sound(step == "grabbed" ? "flybuzz" : "paperflutter", plan.Zone, plan.Point(Focus));
        if (step == "grabbed")
        {
            host.Lure(plan.Zone, plan.Anchor, 420f);
        }

        return true;
    }

    /// <inheritdoc />
    protected override void Idle(IEncounterHost host, EncounterPlan plan, EncounterState state)
    {
        if (state.Done)
        {
            return;
        }

        if (!state.Has("asleep") && Late(host.Hour, sleepHour))
        {
            host.Flag(plan, "asleep");
        }

        if (!state.Has("asleep") && Every(host, plan, state, "hum", 220f, 4f))
        {
            host.Sound("flybuzz", plan.Zone, plan.Point(Focus));
        }
    }
}
