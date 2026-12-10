namespace Markwardt.ZombieSurvival;

/// <summary>A bundle of army leaflets that burst on the walk, with a ration tin that came down in the same chute. One leaflet is worth reading: it names a place.</summary>
public sealed class LeafletBundleEncounter : DailyEncounter
{
    private static readonly string[] lines =
    [
        "\"STAY INDOORS. HELP IS ORGANIZED.\" Someone has crossed out ORGANIZED.",
        "\"BOIL ALL WATER.\" On the back, a hand drawn map.",
        "\"REPORT THE BITTEN.\" Underneath in pencil: we did not.",
        "\"CURFEW AT DUSK.\" A grid reference is circled in red.",
        "\"RATION POINTS REMAIN OPEN.\" One is ticked.",
        "\"DO NOT APPROACH THE PERIMETER.\" It has a sketch of the way round.",
    ];

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.LeafletBundle;

    /// <inheritdoc />
    public override string Name => "Burst leaflet bundle";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Military => 3f,
            District.Industrial => 1f,
            District.Medical => 0.6f,
            _ => 0f,
        };

    /// <summary>Returns what the readable leaflet of this bundle says.</summary>
    public static string LineOf(EncounterPlan plan)
        => lines[plan.Seed % lines.Length];

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new([Painted(plan, Focus, EncounterPaint.Leaflets(plan.Seed, state.Done))], []);

    /// <inheritdoc />
    public override void Animate(CanvasItem canvas, EncounterPlan plan, EncounterState state, double clock)
    {
        if (!state.Done)
        {
            EncounterPaint.BlowingSheets(canvas, plan.Point(Focus), clock, plan.Seed);
        }
    }

    /// <inheritdoc />
    protected override EncounterAction? ActionAt(EncounterPlan plan, EncounterState state, EncounterWho who, string spot)
        => state.Done ? null : new EncounterAction("E  Hold to go through the leaflets", ActionIcon.Search, "read", 2f);

    /// <inheritdoc />
    protected override bool Apply(IEncounterHost host, EncounterPlan plan, EncounterState state, int peer, string step)
    {
        if (state.Done || step != "read")
        {
            return false;
        }

        host.Flag(plan, "done");
        SeededRandom random = Reward(plan, 1);
        host.Give(peer, [(random.Chance(0.5f) ? "beans" : "jerky", random.Int(1, 3))]);
        host.Sound("paperflutter", plan.Zone, plan.Point(Focus));
        host.Bark(plan.Zone, plan.Point(Focus), LineOf(plan));
        host.Reveal(peer, plan.Zone, plan.Anchor);
        return true;
    }

    /// <inheritdoc />
    protected override void Idle(IEncounterHost host, EncounterPlan plan, EncounterState state)
    {
        if (!state.Done && Every(host, plan, state, "flutter", 220f, 8f))
        {
            host.Sound("paperflutter", plan.Zone, plan.Point(Focus));
        }
    }
}
