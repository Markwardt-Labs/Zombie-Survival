namespace Markwardt.ZombieSurvival;

/// <summary>A tarp strung between two poles that funnels rain into three jugs, with a boy guarding it. Taking one jug is fair and he nods; taking all three leaves him with nothing, a dry tarp and his back turned.</summary>
public sealed class RainCatcherEncounter : ChoiceEncounter
{
    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.RainCatcher;

    /// <inheritdoc />
    public override string Name => "Rain catcher";

    /// <inheritdoc />
    protected override string Focus => "boy";

    /// <inheritdoc />
    protected override string? Cry => "It rained all night. That is for the whole building. One jug is fair.";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Suburbs => 2f,
            District.Midtown or District.OldTown or District.Medical => 1.2f,
            _ => 0.6f,
        };

    /// <summary>Returns how many jugs are left standing under the tarp.</summary>
    public static int Jugs(EncounterState state)
        => state.Has("a") ? 2 : state.Has("b") ? 0 : 3;

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new([Painted(plan, "tarp", EncounterPaint.RainCatcher(plan.Seed, Jugs(state)), 64)], [new EncounterFigure("boy", LookOf(plan, 1), plan.Point("boy"), AnimClip.Idle, Way(state) != 2)]);

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("tarp", 0, 0);
        plan.Put("left", -36, 0);
        plan.Put("right", 36, 0);
        plan.Put("boy", 50, 10);
        plan.Put("one", -16, 8);
        plan.Put("all", 16, 8);
        plan.Spot("one", 6, 14, 16);
        plan.Spot("all", 6, 14, 16);
    }

    /// <inheritdoc />
    protected override EncounterAction? Offer(EncounterPlan plan, EncounterWho who, string spot)
        => spot == "all"
            ? new("E  Hold to take every jug from under the tarp", ActionIcon.Search, "b", 3f)
            : new("E  Hold to take one jug of rainwater", ActionIcon.Search, "a", 1.5f);

    /// <inheritdoc />
    protected override void Complete(IEncounterHost host, EncounterPlan plan, int peer, string choice)
    {
        if (choice == "a")
        {
            host.Give(peer, [("cleanwater", 1)]);
            host.Bark(plan.Zone, plan.Point("boy"), "Thank you for only taking one.");
            host.Sound("pour", plan.Zone, plan.Point("tarp"));
            return;
        }

        host.Give(peer, [("cleanwater", 3)]);
        host.Bark(plan.Zone, plan.Point("boy"), "That was all of it. All of it.");
        host.Sound("pour", plan.Zone, plan.Point("tarp"));
    }
}
