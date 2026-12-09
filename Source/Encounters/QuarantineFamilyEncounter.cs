namespace Markwardt.ZombieSurvival;

/// <summary>A family stranded outside a quarantine fence with their bags and no water. Passing a bottle through the wire gets a thank you, a look at what they carried and the way they came, and they are gone afterwards, leaving a blanket and the bags.</summary>
public sealed class QuarantineFamilyEncounter : OneShotEncounter
{
    private static readonly string[] drinks = ["water", "cleanwater", "soda", "tea"];

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.QuarantineFamily;

    /// <inheritdoc />
    public override string Name => "Family at the fence";

    /// <inheritdoc />
    protected override string Focus => "parent";

    /// <inheritdoc />
    protected override string? Cry => "Please. The little one has not had a drop since the checkpoint closed.";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Medical => WhenAllowed(district, 2.4f, "quarantine_fence", "luggage_heap"),
            District.Military => WhenAllowed(district, 1.8f, "quarantine_fence", "luggage_heap"),
            District.Downtown or District.Midtown => WhenAllowed(district, 0.8f, "police_barrier", "luggage_heap"),
            _ => WhenAllowed(district, 0.4f, "police_barrier", "luggage_heap"),
        };

    /// <summary>Returns the prop that stands for the fence in a district: the quarantine fence where there is one, a police barrier elsewhere.</summary>
    public static string FenceOf(District district)
        => StreetPropContext.Allows("quarantine_fence", district) ? "quarantine_fence" : "police_barrier";

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
    {
        List<EncounterSprite> sprites = [Prop(plan, "fence", FenceOf(plan.District)), Prop(plan, "bags", "luggage_heap")];
        if (state.Done)
        {
            return new EncounterPicture(sprites, []);
        }

        return new EncounterPicture(sprites, [new EncounterFigure("parent", LookOf(plan, 1), plan.Point("parent"), AnimClip.Hurt, true), new EncounterFigure("child", LookOf(plan, 2), plan.Point("child"), AnimClip.Idle, true)]);
    }

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("fence", 0, 0);
        plan.Put("bags", -48, 6);
        plan.Put("parent", -22, 12);
        plan.Put("child", -6, 14);
        plan.Spot("fence", 20, 52, 20);
    }

    /// <inheritdoc />
    protected override EncounterAction? Offer(EncounterPlan plan, EncounterWho who)
        => who.FirstOf(drinks) is { } drink
            ? new($"E  Hold to pass a {NameOf(drink)} through the wire", ActionIcon.Trade, "take", 2.5f, drink, 1)
            : new("A family waits at the fence with their bags. They need something to drink", ActionIcon.Talk);

    /// <inheritdoc />
    protected override void Complete(IEncounterHost host, EncounterPlan plan, int peer, string step)
    {
        SeededRandom random = Reward(plan, 1);
        host.Give(peer, LootTable.Belongings(random, plan.District));
        host.Bark(plan.Zone, plan.Point("parent"), "Thank you. We came in along the old route. I can show you what is lit that way.");
        host.Reveal(peer, plan.Zone, plan.Anchor);
        host.Sound("pour", plan.Zone, plan.Anchor);
    }
}
