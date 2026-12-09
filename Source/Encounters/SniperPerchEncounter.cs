namespace Markwardt.ZombieSurvival;

/// <summary>A sniper's nest of sandbags left in the street with the rifle gone: brass on the ground, a pair of binoculars sometimes, and a folded note listing the places the shooter kept watch on.</summary>
public sealed class SniperPerchEncounter : OneShotEncounter
{
    private static readonly string[] notes =
    [
        "Day 9. Watched the lit building across the way. Nobody went in, nobody came out. Out of shells.",
        "Moved at dawn. Left the last brass for whoever finds this. The red door is the one to watch.",
        "They do not run when you hit them. Keep to the high ground and keep moving.",
    ];

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.SniperPerch;

    /// <inheritdoc />
    public override string Name => "Sniper's perch";

    /// <inheritdoc />
    protected override string Focus => "perch";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Military => 2f,
            District.Downtown => 1.8f,
            District.Midtown => 1.2f,
            District.Medical or District.Waterfront or District.Industrial => 1f,
            District.OldTown => 0.8f,
            _ => 0.6f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new([Painted(plan, "perch", EncounterPaint.SniperPerch(plan.Seed, state.Done), 50)], []);

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("perch", 0, 0);
        plan.Spot("perch", 10, 36, 18);
    }

    /// <inheritdoc />
    protected override EncounterAction? Offer(EncounterPlan plan, EncounterWho who)
        => new("E  Hold to go through the sniper's nest", ActionIcon.Search, "take", 3f);

    /// <inheritdoc />
    protected override void Complete(IEncounterHost host, EncounterPlan plan, int peer, string step)
    {
        SeededRandom random = Reward(plan, 1);
        List<(string Id, int Count)> found = [(host.Group >= 3 ? "ammo_rifle" : "ammo_9mm", random.Int(5, 9))];
        if (random.Chance(0.3f))
        {
            found.Add(("binoculars", 1));
        }

        host.Give(peer, found);
        host.Bark(plan.Zone, plan.Point("perch"), notes[Math.Abs(plan.Seed) % notes.Length]);
        host.Reveal(peer, plan.Zone, plan.Anchor);
        host.Sound("pickup", plan.Zone, plan.Anchor);
    }
}
