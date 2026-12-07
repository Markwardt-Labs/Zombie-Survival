namespace Markwardt.ZombieSurvival;

/// <summary>A broken pipe venting poison gas in cycles over a crate of supplies. A mask or a cloth keeps the gas out, a wrench shuts the valve, or the player can time the thin spells.</summary>
public sealed class GasLeakEncounter : EncounterBase
{
    /// <summary>Gets the seconds one cycle of the leak takes.</summary>
    public static readonly double Cycle = 36d;

    /// <summary>Gets the seconds of the cycle the gas is thick.</summary>
    public static readonly double Thick = 24d;

    /// <summary>Gets the half width and half depth of the cloud on the ground.</summary>
    public static readonly Vector2 Cloud = new(78f, 22f);

    /// <summary>Gets the damage the thick gas does each tick.</summary>
    public static readonly float Damage = 3f;

    private static readonly string[] masks = ["riothelmet", "hockeymask", "riotgear", "gasmask"];

    private static readonly string[] wrenches = ["wrench", "tireiron"];

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.GasLeak;

    /// <inheritdoc />
    public override string Name => "Gas leak";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Industrial => 4f,
            District.Waterfront or District.Medical => 2f,
            District.Downtown or District.Midtown => 0.8f,
            _ => 0.3f,
        };

    /// <summary>Returns whether the gas is thick at a time of the world clock.</summary>
    public static bool IsThick(double clock, int seed)
        => (clock + (seed % 20)) % Cycle < Thick;

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new(
            [
                Prop(plan, "pipe", "pipe_run"),
                Painted(plan, "valve", EncounterPaint.Valve(state.Has("sealed")), 12),
                Prop(plan, "barrel", "hazard_barrel", false, 14),
                Prop(plan, "crate", state.Done ? "boxes_st" : "cargo_crate", false, 34),
            ],
            []);

    /// <inheritdoc />
    public override void Animate(CanvasItem canvas, EncounterPlan plan, EncounterState state, double clock)
    {
        if (!state.Has("sealed"))
        {
            EncounterPaint.GasCloud(canvas, plan.Anchor, clock, IsThick(clock, plan.Seed), plan.Seed);
        }
    }

    /// <inheritdoc />
    public override float Hazard(EncounterPlan plan, EncounterState state, double clock, EncounterWho who)
    {
        if (state.Has("sealed") || !IsThick(clock, plan.Seed) || who.FirstOf(masks) != null || (who.Has("cloth") && who.Held == "cloth"))
        {
            return 0f;
        }

        float dx = (who.Position.X - plan.Anchor.X) / Cloud.X;
        float dy = (who.Position.Y - plan.Anchor.Y) / Cloud.Y;
        return (dx * dx) + (dy * dy) <= 1f ? Damage : 0f;
    }

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("pipe", -34, -2);
        plan.Put("valve", -96, 5);
        plan.Put("barrel", 70, 4);
        plan.Put("crate", 10, 4);
        plan.Spot("valve", 8, 24, 18);
        plan.Spot("crate", 10, 34, 20);
    }

    /// <inheritdoc />
    protected override EncounterAction? ActionAt(EncounterPlan plan, EncounterState state, EncounterWho who, string spot)
    {
        if (spot == "valve" && !state.Has("sealed"))
        {
            return who.FirstOf(wrenches) != null
                ? new EncounterAction("E  Hold to shut the valve with your wrench", "seal", 4f)
                : new EncounterAction("The valve is rusted open", Hint: "A wrench or a tire iron would turn it. Or wait for the gas to thin, or cover your face.");
        }

        return spot == "crate" && !state.Done ? new EncounterAction("E  Hold to search the crate in the gas", "loot", 3f) : null;
    }

    /// <inheritdoc />
    protected override bool Apply(IEncounterHost host, EncounterPlan plan, EncounterState state, int peer, string step)
    {
        switch (step)
        {
            case "seal" when !state.Has("sealed"):
                host.Flag(plan, "sealed");
                host.Sound("click", plan.Zone, plan.Point("valve"));
                host.Banner("The gas thins out");
                return true;
            case "loot" when !state.Done:
                host.Flag(plan, "done");
                host.Give(peer, EncounterLoot.Rich(plan.District, Reward(plan, 6), 6));
                host.Sound("pickup", plan.Zone, plan.Point("crate"));
                return true;
            default:
                return false;
        }
    }
}
