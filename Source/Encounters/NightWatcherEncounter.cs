namespace Markwardt.ZombieSurvival;

/// <summary>Someone keeps watch by a barrel fire after dark. A hot cup buys what they have seen from the street: the nearest place nobody has found yet. By day only the barrel is left.</summary>
public sealed class NightWatcherEncounter : OneShotEncounter
{
    private static readonly string[] cups = ["hotcocoa", "chickensoup", "gingertea", "willowtea", "tea", "coffee", "soup"];

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.NightWatcher;

    /// <inheritdoc />
    public override string Name => "Night watcher";

    /// <inheritdoc />
    protected override string Focus => "watcher";

    /// <inheritdoc />
    protected override string[] Steps => ["tell"];

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Downtown or District.Military => 1.6f,
            District.Midtown or District.OldTown => 1.2f,
            _ => 0.6f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new([Prop(plan, "fire", "fire_barrel", false, 24), Prop(plan, "bench", "bench_wood", plan.Seed % 2 == 0, 20)], [new EncounterFigure("watcher", LookOf(plan, 1), plan.Point("watcher"), AnimClip.Idle, plan.Seed % 2 == 0)]);

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("fire", 0, 0);
        plan.Put("bench", -56, 2);
        plan.Put("watcher", 36, -6);
        plan.Spot("watcher", 10, 70, 24);
    }

    /// <inheritdoc />
    protected override EncounterAction? Offer(EncounterPlan plan, EncounterWho who)
    {
        if (!who.Night)
        {
            return new("A barrel with a banked fire. Whoever watched here has gone to sleep", ActionIcon.Talk);
        }

        string? cup = who.FirstOf(cups);
        return cup != null
            ? new($"E  Offer a hot {NameOf(cup)} for what the watcher saw", ActionIcon.Talk, "tell", 1.5f, cup, 1)
            : new("The watcher is awake and cold. A hot cup would buy a word", ActionIcon.Talk);
    }

    /// <inheritdoc />
    protected override void Complete(IEncounterHost host, EncounterPlan plan, int peer, string step)
    {
        host.Reveal(peer, plan.Zone, plan.Anchor);
        host.Bark(plan.Zone, plan.Point("watcher"), "Thanks. Quiet night, mostly. Watch the alley with the broken lamp.");
        host.Sound("pickup", plan.Zone, plan.Anchor);
    }
}
