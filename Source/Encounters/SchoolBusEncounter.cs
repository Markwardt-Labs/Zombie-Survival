namespace Markwardt.ZombieSurvival;

/// <summary>A yellow school bus left slewed across the road. The children's drawings are still taped to the windows, and the lunch boxes under the seats hold a little food.</summary>
public sealed class SchoolBusEncounter : OneShotEncounter
{
    /// <summary>Gets how many drawing notes the bus can give; they are the first notes of the second content wave.</summary>
    public static readonly int DrawingNotes = 3;

    /// <summary>Gets the index of the first drawing note.</summary>
    public static readonly int FirstDrawingNote = 106;

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.SchoolBus;

    /// <inheritdoc />
    public override string Name => "School bus";

    /// <inheritdoc />
    protected override bool OnRoad => true;

    /// <inheritdoc />
    protected override string Focus => "bus";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Suburbs => 3f,
            District.Midtown or District.OldTown => 1.5f,
            District.Medical => 1f,
            _ => 0.4f,
        };

    /// <summary>Returns the item id of the drawing note this bus gives.</summary>
    public static string NoteOf(EncounterPlan plan)
        => NoteCatalog.IdOf(FirstDrawingNote + (Math.Abs(plan.Seed) % DrawingNotes));

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new([Painted(plan, "bus", EncounterPaint.SchoolBus(plan.Seed), 104)], []);

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("bus", 0, 2);
        plan.Spot("bus", 12, 64, 20);
    }

    /// <inheritdoc />
    protected override EncounterAction? Offer(EncounterPlan plan, EncounterWho who)
        => new("E  Hold to search the school bus", ActionIcon.Search, "take", 3.5f);

    /// <inheritdoc />
    protected override void Complete(IEncounterHost host, EncounterPlan plan, int peer, string step)
    {
        SeededRandom random = Reward(plan, 1);
        host.Give(peer, [(NoteOf(plan), 1), (random.Pick(["bar", "fruit", "soda", "jerky"]), random.Int(2, 4)), ("bandage", random.Int(1, 3)), ("cloth", random.Int(1, 3))]);
        host.Sound("pickup", plan.Zone, plan.Anchor);
    }
}
