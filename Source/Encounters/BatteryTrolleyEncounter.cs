namespace Markwardt.ZombieSurvival;

/// <summary>A hand trolley of batteries still on charge from a post, its cable frayed and arcing. Pull the plug at the post first; reaching for the batteries while it is live stings.</summary>
public sealed class BatteryTrolleyEncounter : DailyEncounter
{
    private static readonly double arcPeriod = 4d;

    private static readonly double arcSeconds = 1.3d;

    private static readonly float arcReach = 22f;

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.BatteryTrolley;

    /// <inheritdoc />
    public override bool MovesPastItsDay => false;

    /// <inheritdoc />
    public override string Name => "Battery trolley";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Industrial => 3f,
            District.Military => 1.5f,
            District.Downtown => 1f,
            _ => 0f,
        };

    /// <summary>Returns whether the frayed cable is arcing at a moment.</summary>
    public static bool Arcing(double clock)
        => clock % arcPeriod < arcSeconds;

    /// <summary>Gets the offset of the frayed part of the cable from the trolley.</summary>
    public static Vector2 ArcAt => new(-22f, -2f);

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new([Painted(plan, Focus, EncounterPaint.Trolley(plan.Seed, !state.Has("unplugged"), state.Done))], []);

    /// <inheritdoc />
    public override void Animate(CanvasItem canvas, EncounterPlan plan, EncounterState state, double clock)
    {
        if (!state.Has("unplugged") && Arcing(clock))
        {
            EncounterPaint.Sparks(canvas, plan.Point(Focus) + ArcAt, clock, plan.Seed);
        }
    }

    /// <inheritdoc />
    public override float Hazard(EncounterPlan plan, EncounterState state, double clock, EncounterWho who)
        => !state.Has("unplugged") && Arcing(clock) && who.Position.DistanceTo(plan.Point(Focus) + ArcAt) < arcReach ? 3f : 0f;

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put(Focus, 0, 0);
        plan.Put("plug", 20, 0);
        plan.Spot("plug", 8, 18, 18);
        plan.Spot(Focus, 8, 12, 18);
    }

    /// <inheritdoc />
    protected override EncounterAction? ActionAt(EncounterPlan plan, EncounterState state, EncounterWho who, string spot)
    {
        if (state.Done)
        {
            return null;
        }

        if (!state.Has("unplugged"))
        {
            return spot == "plug"
                ? new EncounterAction("E  Hold to pull the plug at the post", ActionIcon.Use, "unplug", 2f)
                : new EncounterAction("The cable is live. Pull the plug at the post first", ActionIcon.Use);
        }

        return new EncounterAction("E  Hold to lift out the batteries", ActionIcon.Search, "take", 2.5f);
    }

    /// <inheritdoc />
    protected override bool Apply(IEncounterHost host, EncounterPlan plan, EncounterState state, int peer, string step)
    {
        if (state.Done)
        {
            return false;
        }

        if (step == "unplug" && !state.Has("unplugged"))
        {
            host.Flag(plan, "unplugged");
            host.Sound("latchclack", plan.Zone, plan.Point(Focus));
            return true;
        }

        if (step == "take" && state.Has("unplugged"))
        {
            host.Flag(plan, "done");
            SeededRandom random = Reward(plan, 1);
            host.Give(peer, [("battery", random.Int(2, 5)), ("wire", random.Int(1, 3))]);
            host.Sound("pickup_junk", plan.Zone, plan.Point(Focus));
            return true;
        }

        return false;
    }

    /// <inheritdoc />
    protected override void Idle(IEncounterHost host, EncounterPlan plan, EncounterState state)
    {
        if (!state.Has("unplugged") && OnBeat(host, plan, state, "arc", 240f, arcPeriod))
        {
            host.Sound("arcsnap", plan.Zone, plan.Point(Focus));
        }
    }
}
