namespace Markwardt.ZombieSurvival;

/// <summary>A live cable fallen across a toolbox. Touching it hurts; an axe cuts it, waders or two rolls of tape insulate the player, and the loot lies under it.</summary>
public sealed class PowerLineEncounter : EncounterBase
{
    /// <summary>Gets the damage the cable does each tick to a player standing at it.</summary>
    public static readonly float Damage = 6f;

    /// <summary>Gets the half width and half depth of the live area on the ground.</summary>
    public static readonly Vector2 Live = new(34f, 14f);

    private static readonly string[] axes = ["axe", "hatchet"];

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.PowerLine;

    /// <inheritdoc />
    public override string Name => "Fallen power line";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Industrial => 3f,
            District.Downtown or District.Midtown => 2f,
            District.Suburbs or District.Waterfront => 1.5f,
            _ => 0.6f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new(
            [
                Prop(plan, "pole", "lamp_post", plan.Seed % 2 == 0),
                Prop(plan, "box", state.Done ? "boxes_st" : "toolbox_st", false, 20),
                Painted(plan, "cable", EncounterPaint.Cable(state.Has("off"), plan.Seed), 0),
            ],
            []);

    /// <inheritdoc />
    public override void Animate(CanvasItem canvas, EncounterPlan plan, EncounterState state, double clock)
    {
        if (!state.Has("off"))
        {
            EncounterPaint.Sparks(canvas, plan.Anchor, clock, plan.Seed);
        }
    }

    /// <inheritdoc />
    public override float Hazard(EncounterPlan plan, EncounterState state, double clock, EncounterWho who)
    {
        if (state.Has("off") || who.Has("waders"))
        {
            return 0f;
        }

        float dx = (who.Position.X - plan.Anchor.X) / Live.X;
        float dy = (who.Position.Y - plan.Anchor.Y) / Live.Y;
        return (dx * dx) + (dy * dy) <= 1f ? Damage : 0f;
    }

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("pole", plan.Seed % 2 == 0 ? -62 : 62, -2);
        plan.Put("box", 0, 3);
        plan.Put("cable", 0, 5);
        plan.Spot("box", 8, 38, 20);
    }

    /// <inheritdoc />
    protected override EncounterAction? ActionAt(EncounterPlan plan, EncounterState state, EncounterWho who, string spot)
    {
        if (!state.Has("off"))
        {
            if (who.FirstOf(axes) != null)
            {
                return new EncounterAction("E  Hold to chop the live cable with your axe", "cut", 3f);
            }

            if (who.Count("tape") >= 2)
            {
                return new EncounterAction("E  Hold to wrap the cable in tape", "insulate", 3f, "tape", 2);
            }

            if (!state.Done && who.Has("waders"))
            {
                return new EncounterAction("E  Hold to search the toolbox in your waders", "loot", 3f);
            }

            return new EncounterAction("Live cable: an axe cuts it, tape or waders insulate", Hint: "The cable sparks over a toolbox. Cut it with an axe or insulate yourself with rubber waders or two rolls of tape.");
        }

        return state.Done ? null : new EncounterAction("E  Hold to search the toolbox", "loot", 2.5f);
    }

    /// <inheritdoc />
    protected override bool Apply(IEncounterHost host, EncounterPlan plan, EncounterState state, int peer, string step)
    {
        switch (step)
        {
            case "cut" or "insulate" when !state.Has("off"):
                host.Flag(plan, "off");
                host.Sound("crash", plan.Zone, plan.Anchor);
                host.Banner("The cable goes dead");
                return true;
            case "loot" when !state.Done:
                host.Flag(plan, "done");
                host.Give(peer, EncounterLoot.Rich(plan.District, Reward(plan, 7), 5));
                host.Sound("pickup", plan.Zone, plan.Point("box"));
                return true;
            default:
                return false;
        }
    }
}
