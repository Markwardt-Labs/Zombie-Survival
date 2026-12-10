namespace Markwardt.ZombieSurvival;

/// <summary>A kite snagged on a leaning pole, flapping, with something tied along its string. Reeling it down gets a child's note and what was tied to it.</summary>
public sealed class SnaggedKiteEncounter : DailyEncounter
{
    private static readonly string[] notes =
    [
        "\"IF YOU FIND THIS we are on the roof with the blue tank.\"",
        "\"Dad says kites can be seen from far. Can you see ours?\"",
        "\"Day 12. We have chalk and one map. You can have the map.\"",
        "\"My name is on the other side. Please remember it.\"",
        "\"The red mark on the map had bread. It might still.\"",
        "\"Fly it again when you are done.\"",
    ];

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.SnaggedKite;

    /// <inheritdoc />
    public override string Name => "Snagged kite";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Suburbs => 2f,
            District.Waterfront => 1.5f,
            District.Midtown or District.OldTown => 1f,
            _ => 0f,
        };

    /// <summary>Returns the note tied to this kite.</summary>
    public static string NoteOf(EncounterPlan plan)
        => notes[plan.Seed % notes.Length];

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new([Painted(plan, Focus, EncounterPaint.KitePole(plan.Seed, state.Done))], []);

    /// <inheritdoc />
    public override void Animate(CanvasItem canvas, EncounterPlan plan, EncounterState state, double clock)
    {
        if (!state.Done)
        {
            EncounterPaint.Kite(canvas, plan.Point(Focus) + new Vector2(2f, -58f), clock, plan.Seed);
        }
    }

    /// <inheritdoc />
    protected override EncounterAction? ActionAt(EncounterPlan plan, EncounterState state, EncounterWho who, string spot)
        => state.Done ? null : new EncounterAction("E  Hold to reel the kite down", ActionIcon.Use, "take", 3f);

    /// <inheritdoc />
    protected override bool Apply(IEncounterHost host, EncounterPlan plan, EncounterState state, int peer, string step)
    {
        if (state.Done || step != "take")
        {
            return false;
        }

        host.Flag(plan, "done");
        SeededRandom random = Reward(plan, 1);
        host.Give(peer, [("chalk", random.Int(1, 3)), ("mapfragment", 1), ("rope", 1)]);
        host.Sound("kiteflap", plan.Zone, plan.Point(Focus));
        host.Bark(plan.Zone, plan.Point(Focus), NoteOf(plan));
        return true;
    }

    /// <inheritdoc />
    protected override void Idle(IEncounterHost host, EncounterPlan plan, EncounterState state)
    {
        if (!state.Done && Every(host, plan, state, "flap", 240f, 6f))
        {
            host.Sound("kiteflap", plan.Zone, plan.Point(Focus));
        }
    }
}
