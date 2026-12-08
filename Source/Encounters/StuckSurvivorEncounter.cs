namespace Markwardt.ZombieSurvival;

/// <summary>A survivor stuck in a car with a jammed door. Pulling it open frees them and draws a few zombies; they pay with what they carry.</summary>
public sealed class StuckSurvivorEncounter : OneShotEncounter
{
    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.StuckSurvivor;

    /// <inheritdoc />
    public override string Name => "Stuck survivor";

    /// <inheritdoc />
    protected override bool OnRoad => true;

    /// <inheritdoc />
    protected override string Focus => "car";

    /// <inheritdoc />
    protected override string? Cry => "Help! The door is jammed! Please!";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Suburbs or District.Midtown => 2f,
            District.Medical or District.Downtown => 1.5f,
            _ => 1f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new(
            [Prop(plan, "car", plan.Seed % 2 == 0 ? "car_sedan" : "car_van", plan.Seed % 3 == 0, 70)],
            state.Done ? [] : [new EncounterFigure("stuck", LookOf(plan, 1), plan.Point("car") + new Vector2(0f, 6f), AnimClip.Hurt, plan.Seed % 3 != 0)]);

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("car", 0, 0);
        plan.Spot("car", 10, 54, 18);
    }

    /// <inheritdoc />
    protected override EncounterAction? Offer(EncounterPlan plan, EncounterWho who)
        => new("E  Hold to pull the jammed door open (noisy)", ActionIcon.Use, "take", 4f);

    /// <inheritdoc />
    protected override void Complete(IEncounterHost host, EncounterPlan plan, int peer, string step)
    {
        host.Give(peer, EncounterLoot.Rich(plan.District, Reward(plan, 1), 1));
        host.Bark(plan.Zone, plan.Anchor, "Thank you! They heard the noise. Take this and go!");
        host.Sound("bash", plan.Zone, plan.Anchor);
        host.SpawnZombies(plan.Zone, plan.Anchor, 2 + Math.Min(2, host.Group / 2), 160f, 280f);
    }
}
