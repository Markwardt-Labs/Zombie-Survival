namespace Markwardt.ZombieSurvival;

/// <summary>A pigeon keeper's coop on a handcart with a few birds on the perch. Scattering grain opens the door, one bird flies off with a note and the way to a lit building comes back with it; taking the eggs instead leaves an empty coop and feathers on the stones.</summary>
public sealed class PigeonLoftEncounter : ChoiceEncounter
{
    private static readonly string[] grain = ["oats", "rice", "beans"];

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.PigeonLoft;

    /// <inheritdoc />
    public override string Name => "Pigeon loft";

    /// <inheritdoc />
    protected override string Focus => "coop";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.OldTown => 2f,
            District.Suburbs or District.Waterfront => 1.4f,
            District.Medical or District.Midtown => 0.8f,
            _ => 0.4f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new([Painted(plan, "coop", EncounterPaint.PigeonLoft(plan.Seed, Way(state)), 52)], []);

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("coop", 0, 0);
        plan.Put("left", -28, 0);
        plan.Put("right", 28, 0);
        plan.Put("grain", -26, 8);
        plan.Put("eggs", 26, 8);
        plan.Spot("grain", 6, 12, 16);
        plan.Spot("eggs", 6, 12, 16);
    }

    /// <inheritdoc />
    protected override EncounterAction? Offer(EncounterPlan plan, EncounterWho who, string spot)
    {
        if (spot == "eggs")
        {
            return new("E  Hold to reach in for the eggs", ActionIcon.Search, "b", 2.5f);
        }

        return who.FirstOf(grain) is { } item
            ? new($"E  Hold to scatter {NameOf(item)} for the pigeons", ActionIcon.Trade, "a", 2f, item, 1)
            : new("A pigeon coop on a handcart. The birds look hungry. Grain or beans would do", ActionIcon.Use);
    }

    /// <inheritdoc />
    protected override void Complete(IEncounterHost host, EncounterPlan plan, int peer, string choice)
    {
        SeededRandom random = Reward(plan, 1);
        if (choice == "a")
        {
            host.Give(peer, [("tea", 1), EncounterLoot.Flavor(plan.District, random)]);
            host.Reveal(peer, plan.Zone, plan.Anchor);
            host.Sound("wingclap", plan.Zone, plan.Point("coop"));
            return;
        }

        host.Give(peer, [("eggs", random.Int(2, 4))]);
        host.Sound("wingclap", plan.Zone, plan.Point("coop"));
        host.SpawnZombies(plan.Zone, plan.Point("coop"), 1, 180f, 300f);
    }
}
