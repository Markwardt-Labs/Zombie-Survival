namespace Markwardt.ZombieSurvival;

/// <summary>A family car stopped on the road with its hood up and a parent bent over the engine. Siphoning the tank is quick and gives fuel but strands them; helping push it clear is slow and noisy, and the family drives off leaving a basket and the way to a lit building.</summary>
public sealed class StalledCarEncounter : ChoiceEncounter
{
    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.StalledCar;

    /// <inheritdoc />
    public override string Name => "Stalled family car";

    /// <inheritdoc />
    protected override bool OnRoad => true;

    /// <inheritdoc />
    protected override string Focus => "parent";

    /// <inheritdoc />
    protected override string? Cry => "The engine just died. Could you give us a push?";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Suburbs => 2f,
            District.Midtown or District.Waterfront => 1.2f,
            District.Industrial or District.Medical => 1f,
            _ => 0.5f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
    {
        int way = Way(state);
        if (way == 2)
        {
            return new([Painted(plan, "tracks", EncounterPaint.TyreTracks(plan.Seed)), Painted(plan, "basket", EncounterPaint.GiftBasket(), 12)], []);
        }

        List<EncounterSprite> sprites = [Painted(plan, "car", EncounterPaint.StalledCar(plan.Seed, way), 70)];
        List<EncounterFigure> figures = [new("parent", LookOf(plan, 1), plan.Point("parent"), way == 1 ? AnimClip.Hurt : AnimClip.Idle, false)];
        if (way == 0)
        {
            figures.Add(new("child", LookOf(plan, 2), plan.Point("child"), AnimClip.Idle, true));
        }

        return new(sprites, figures);
    }

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("car", 0, 0);
        plan.Put("left", -44, 0);
        plan.Put("right", 44, 0);
        plan.Put("tracks", 30, 4);
        plan.Put("basket", 44, 6);
        plan.Put("parent", 58, 4);
        plan.Put("child", -62, 6);
        plan.Spot("parent", 8, 22, 16);
        plan.Spot("car", 12, 28, 16);
    }

    /// <inheritdoc />
    protected override EncounterAction? Offer(EncounterPlan plan, EncounterWho who, string spot)
        => spot == "car"
            ? new("E  Hold to siphon the tank into a bottle", ActionIcon.Search, "a", 3f)
            : new("E  Hold to help push the car clear of the road", ActionIcon.Use, "b", 5f);

    /// <inheritdoc />
    protected override void Complete(IEncounterHost host, EncounterPlan plan, int peer, string choice)
    {
        SeededRandom random = Reward(plan, 1);
        if (choice == "a")
        {
            host.Give(peer, [("fuel", random.Int(2, 3))]);
            host.Bark(plan.Zone, plan.Point("parent"), "No. That was the last of it. How will we get anywhere now?");
            host.Sound("pour", plan.Zone, plan.Point("car"));
            return;
        }

        host.Give(peer, LootTable.Belongings(random, plan.District));
        host.Reveal(peer, plan.Zone, plan.Anchor);
        host.Bark(plan.Zone, plan.Point("parent"), "It caught! Thank you. There is a lit window the way we came.");
        host.Sound("carstart", plan.Zone, plan.Point("car"));
        host.SpawnZombies(plan.Zone, plan.Point("car"), 1, 220f, 340f);
    }
}
