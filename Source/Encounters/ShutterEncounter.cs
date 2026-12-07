namespace Markwardt.ZombieSurvival;

/// <summary>A shop front with a jammed shutter. A crowbar opens it in a few seconds and bare hands take far longer; either way the noise draws zombies, and the shelves behind hold a big haul.</summary>
public sealed class ShutterEncounter : EncounterBase
{
    private static readonly string[] levers = ["crowbar", "halligan", "tireiron"];

    /// <summary>Gets the seconds forcing the shutter takes with a crowbar and with bare hands.</summary>
    public static readonly (float Tool, float Bare) Seconds = (4f, 9f);

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.Shutter;

    /// <inheritdoc />
    public override string Name => "Jammed shutter";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Midtown or District.Downtown => 3f,
            District.Suburbs or District.Industrial => 1.5f,
            District.Medical or District.Waterfront => 1f,
            _ => 0.5f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new([Painted(plan, "shop", EncounterPaint.Storefront(plan.District, plan.Seed, state.Has("open"), state.Done), 60)], []);

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("shop", 0, 4);
        plan.Spot("shop", 9, 32, 18);
    }

    /// <inheritdoc />
    protected override EncounterAction? ActionAt(EncounterPlan plan, EncounterState state, EncounterWho who, string spot)
    {
        if (state.Done)
        {
            return null;
        }

        if (state.Has("open"))
        {
            return new EncounterAction("E  Hold to ransack the shelves", "loot", 3.5f);
        }

        return who.FirstOf(levers) is { } tool
            ? new EncounterAction($"E  Hold to pry the shutter up with a {NameOf(tool)}", "force", Seconds.Tool)
            : new EncounterAction("E  Hold to heave the jammed shutter up (slow and loud)", "force", Seconds.Bare);
    }

    /// <inheritdoc />
    protected override bool Apply(IEncounterHost host, EncounterPlan plan, EncounterState state, int peer, string step)
    {
        switch (step)
        {
            case "force" when !state.Has("open"):
                host.Flag(plan, "open");
                host.Sound("crash", plan.Zone, plan.Anchor);
                host.Sound("bash", plan.Zone, plan.Anchor);
                host.SpawnZombies(plan.Zone, plan.Anchor, Math.Clamp(2 + host.Group, 3, 6), 160f, 340f);
                host.Banner("The shutter bangs open. Everything nearby heard it");
                return true;
            case "loot" when state.Has("open") && !state.Done:
                host.Flag(plan, "done");
                host.Give(peer, EncounterLoot.Rich(plan.District, Reward(plan, 8), 12));
                host.Sound("pickup", plan.Zone, plan.Anchor);
                return true;
            default:
                return false;
        }
    }
}
