namespace Markwardt.ZombieSurvival;

/// <summary>A lone musician on a bench who plays for a can or a bar. A song lifts the mood of the base, and the musician tells which way the nearest source lies, having walked past it.</summary>
public sealed class MusicianEncounter : OneShotEncounter
{
    private static readonly string[] pay = ["bar", "beans", "soup", "jerky", "fruit", "soda", "tea", "porridge", "trailmix"];

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.Musician;

    /// <inheritdoc />
    public override string Name => "Lone musician";

    /// <inheritdoc />
    protected override string Focus => "player";

    /// <inheritdoc />
    protected override string? Cry => "Anyone still listening? One song for a bite.";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Suburbs or District.Midtown or District.OldTown => 2f,
            District.Downtown => 1.5f,
            District.Waterfront => 1f,
            _ => 0.4f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new([Prop(plan, "bench", "bench_wood", plan.Seed % 2 == 0)], [new EncounterFigure("player", LookOf(plan, 1), plan.Point("player"), AnimClip.Idle, plan.Seed % 2 != 0)]);

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("bench", 0, 0);
        plan.Put("player", 0, -2);
        plan.Spot("bench", 14, 48, 20);
    }

    /// <inheritdoc />
    protected override EncounterAction? Offer(EncounterPlan plan, EncounterWho who)
        => who.FirstOf(pay) is { } food
            ? new($"E  Hold to give a {NameOf(food)} and ask for a song", ActionIcon.Talk, "take", 4f, food, 1)
            : new("The musician plays softly. A can or a bar of food would buy a song", ActionIcon.Talk);

    /// <inheritdoc />
    protected override void Complete(IEncounterHost host, EncounterPlan plan, int peer, string step)
    {
        host.Bark(plan.Zone, plan.Point("player"), "That is the only one I know. Walking here I passed a place with its lights still on. I will point it out.");
        host.Give(peer, [EncounterLoot.Flavor(plan.District, Reward(plan, 1))]);
        host.Morale();
        host.Reveal(peer, plan.Zone, plan.Anchor);
        host.Sound("pickup", plan.Zone, plan.Anchor);
    }
}
