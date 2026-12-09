namespace Markwardt.ZombieSurvival;

/// <summary>A field triage tent with two cots, a nurse who has run out of dressings and a supply crate at the back. Handing the nurse medicine earns her thanks, a better stash and a lift for the base; rifling the crate gives more but she shouts, the dead hear, and the cots are left bare.</summary>
public sealed class TriageTentEncounter : ChoiceEncounter
{
    private static readonly string[] medicine = ["bandage", "painkillers", "medkit"];

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.TriageTent;

    /// <inheritdoc />
    public override string Name => "Triage tent";

    /// <inheritdoc />
    protected override string Focus => "nurse";

    /// <inheritdoc />
    protected override string? Cry => "Anything for the cots? A dressing, a pill. Anything.";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Medical => 2.4f,
            District.Military => 1.6f,
            District.Downtown => 0.9f,
            _ => 0.4f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
    {
        int way = Way(state);
        AnimClip clip = way == 2 ? AnimClip.Hurt : AnimClip.Idle;
        return new([Painted(plan, "tent", EncounterPaint.TriageTent(plan.Seed, way), 80), Painted(plan, "crate", EncounterPaint.SupplyCrate(way == 2), 24)], [new EncounterFigure("nurse", LookOf(plan, 1), plan.Point("nurse"), clip, way != 1)]);
    }

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("tent", 0, 0);
        plan.Put("left", -46, 0);
        plan.Put("right", 46, 0);
        plan.Put("crate", 62, 8);
        plan.Put("nurse", -34, 12);
        plan.Spot("nurse", 8, 26, 16);
        plan.Spot("crate", 10, 20, 16);
    }

    /// <inheritdoc />
    protected override EncounterAction? Offer(EncounterPlan plan, EncounterWho who, string spot)
    {
        if (spot == "crate")
        {
            return new("E  Hold to go through the supply crate while she looks away", ActionIcon.Search, "b", 3f);
        }

        return who.FirstOf(medicine) is { } item
            ? new($"E  Hold to hand the nurse a {NameOf(item)} for the cots", ActionIcon.Trade, "a", 2.5f, item, 1)
            : new("The nurse is out of dressings. She asks for a bandage or any medicine", ActionIcon.Talk);
    }

    /// <inheritdoc />
    protected override void Complete(IEncounterHost host, EncounterPlan plan, int peer, string choice)
    {
        SeededRandom random = Reward(plan, 1);
        if (choice == "a")
        {
            host.Give(peer, EncounterLoot.Rich(plan.District, random, 1));
            host.Morale();
            host.Bark(plan.Zone, plan.Point("nurse"), "Bless you. Take what we can spare from the back.");
            host.Sound("pickup", plan.Zone, plan.Point("tent"));
            return;
        }

        host.Give(peer, EncounterLoot.Rich(plan.District, random, 2));
        host.Bark(plan.Zone, plan.Point("nurse"), "Stop! Those are for the sick!");
        host.Sound("crash", plan.Zone, plan.Point("crate"));
        host.SpawnZombies(plan.Zone, plan.Point("crate"), 2, 200f, 320f);
    }
}
