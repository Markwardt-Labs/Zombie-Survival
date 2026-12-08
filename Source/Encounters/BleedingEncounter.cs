namespace Markwardt.ZombieSurvival;

/// <summary>A traveler who was clawed on the road and sits against a wall, holding their arm. A dressing or a tourniquet stops the bleeding. They pay with what they carry, and at night the smell of blood draws the dead.</summary>
public sealed class BleedingEncounter : OneShotEncounter
{
    private static readonly string[] dressings = ["tourniquet", "pressuredressing", "bandage", "gauze"];

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.Bleeding;

    /// <inheritdoc />
    public override string Name => "Bleeding traveler";

    /// <inheritdoc />
    protected override string Focus => "traveler";

    /// <inheritdoc />
    protected override string? Cry => "Please. It will not stop. Please.";

    /// <inheritdoc />
    protected override string[] Steps => ["dress"];

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Medical or District.Midtown => 1.6f,
            District.Suburbs or District.Downtown => 1.2f,
            _ => 0.7f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new([Prop(plan, "blood", "blood_pool")], state.Done ? [] : [new EncounterFigure("traveler", LookOf(plan, 1), plan.Point("traveler"), AnimClip.Hurt, plan.Seed % 2 == 0)]);

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("blood", -6, 8);
        plan.Put("traveler", 0, 0);
        plan.Spot("traveler", 6, 40, 20);
    }

    /// <inheritdoc />
    protected override EncounterAction? Offer(EncounterPlan plan, EncounterWho who)
    {
        string? dressing = who.FirstOf(dressings);
        return dressing != null
            ? new($"E  Hold to dress the wound with a {NameOf(dressing)}", ActionIcon.Use, "dress", 3f, dressing, 1)
            : new("A traveler bleeding from the arm. A dressing would stop it", ActionIcon.Use);
    }

    /// <inheritdoc />
    protected override void Complete(IEncounterHost host, EncounterPlan plan, int peer, string step)
    {
        host.Give(peer, EncounterLoot.Rich(plan.District, Reward(plan, 1), 1));
        host.Bark(plan.Zone, plan.Anchor, "You stopped it. Thank you. Take what I have, I will manage.");
        host.Sound("pickup", plan.Zone, plan.Anchor);
        host.Morale();
        if (host.Night)
        {
            host.SpawnZombies(plan.Zone, plan.Anchor, 1 + Math.Min(1, host.Group / 3), 220f, 340f);
        }
    }
}
