namespace Markwardt.ZombieSurvival;

/// <summary>A car still burning at the side of the road, too hot to stand beside. Two bottles of water put it out, and what is left of the engine bay gives a little scrap.</summary>
public sealed class BurningCarEncounter : EncounterBase
{
    private static readonly string[] waters = ["water", "cleanwater"];

    /// <summary>Gets the half width and half depth of the heat around the car that hurts a player.</summary>
    public static readonly Vector2 Heat = new(54f, 26f);

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.BurningCar;

    /// <inheritdoc />
    public override string Name => "Burning car";

    /// <inheritdoc />
    protected override bool OnRoad => true;

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Industrial => 1.8f,
            District.Downtown or District.Midtown => 1.5f,
            _ => 1f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new([Prop(plan, "car", "burned_car", plan.Seed % 2 == 0, 80)], []);

    /// <inheritdoc />
    public override void Animate(CanvasItem canvas, EncounterPlan plan, EncounterState state, double clock)
    {
        Vector2 foot = plan.Point("car") + new Vector2(0f, -14f);
        if (state.Done)
        {
            EncounterPaint.Flames(canvas, foot, clock, 20f, 3f, 0.25f);
            return;
        }

        EncounterPaint.Flames(canvas, foot, clock, 62f, 30f, 1f);
    }

    /// <inheritdoc />
    public override float Hazard(EncounterPlan plan, EncounterState state, double clock, EncounterWho who)
    {
        Vector2 at = plan.Point("car");
        return !state.Done && Math.Abs(who.Position.X - at.X) < Heat.X && Math.Abs(who.Position.Y - at.Y) < Heat.Y ? 1.5f : 0f;
    }

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("car", 0, 0);
        plan.Spot("car", 14, 82, 24);
    }

    /// <inheritdoc />
    protected override EncounterAction? ActionAt(EncounterPlan plan, EncounterState state, EncounterWho who, string spot)
    {
        if (state.Done)
        {
            return null;
        }

        return who.FirstWith(2, waters) is { } water
            ? new EncounterAction($"E  Hold to put the fire out with two {SocialVisualRules.Counted(NameOf(water), 2)}", ActionIcon.Use, "douse", 4f, water, 2)
            : new EncounterAction("The car is still burning. Two bottles of water would put it out", ActionIcon.Use);
    }

    /// <inheritdoc />
    protected override bool Apply(IEncounterHost host, EncounterPlan plan, EncounterState state, int peer, string step)
    {
        if (step != "douse" || state.Done)
        {
            return false;
        }

        host.Flag(plan, "done");
        SeededRandom random = Reward(plan, 1);
        List<(string Id, int Count)> found = [("scrap", random.Int(2, 5))];
        if (random.Chance(0.4f))
        {
            found.Add(("gears", 1));
        }

        host.Give(peer, found);
        host.Sound("hiss", plan.Zone, plan.Point("car"));
        return true;
    }
}
