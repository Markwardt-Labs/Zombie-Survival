namespace Markwardt.ZombieSurvival;

/// <summary>Two travelers around a fire. A share of food buys news: the nearest source building not yet connected, and a better mood at the base.</summary>
public sealed class CampfireEncounter : OneShotEncounter
{
    private static readonly string[] food = ["stew", "chili", "jerky", "beans", "soup", "bread", "fruit", "bar", "crackers", "tuna"];

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.Campfire;

    /// <inheritdoc />
    public override string Name => "Travelers' campfire";

    /// <inheritdoc />
    protected override string Focus => "fire";

    /// <inheritdoc />
    protected override string? Cry => "There is room by the fire, if you have something to share.";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Midtown or District.Suburbs or District.OldTown => 2f,
            District.Industrial or District.Waterfront => 1.2f,
            _ => 0.8f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new(
            [Prop(plan, "fire", "fire_barrel"), Prop(plan, "bench", "bench_wood", false, 40)],
            [new EncounterFigure("talker", LookOf(plan, 1), plan.Point("talker"), AnimClip.Idle, true), new EncounterFigure("listener", LookOf(plan, 2), plan.Point("listener"), AnimClip.Idle, false)]);

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("fire", 0, 0);
        plan.Put("talker", -28, 8);
        plan.Put("listener", 36, 5);
        plan.Put("bench", 40, 6);
        plan.Spot("fire", 12, 50, 20);
    }

    /// <inheritdoc />
    protected override EncounterAction? Offer(EncounterPlan plan, EncounterWho who)
        => who.FirstOf(food) is { } item
            ? new($"E  Share {NameOf(item)} by the fire and hear the news", ActionIcon.Trade, "take", 2f, item, 1)
            : new("Travelers' campfire: share some food for news", ActionIcon.Trade);

    /// <inheritdoc />
    protected override void Complete(IEncounterHost host, EncounterPlan plan, int peer, string step)
    {
        host.Reveal(peer, plan.Zone, plan.Anchor);
        host.Morale();
        host.Bark(plan.Zone, plan.Point("talker"), "Thanks. Now, there is something worth seeing out that way.");
        host.Sound("calm", plan.Zone, plan.Anchor);
    }
}
