namespace Markwardt.ZombieSurvival;

/// <summary>A bait crate left in the open with raiders hiding behind the wrecks around it. Taking the crate springs the ambush.</summary>
public sealed class LootersEncounter : EncounterBase
{
    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.Looters;

    /// <inheritdoc />
    public override string Name => "Looter ambush";

    /// <inheritdoc />
    protected override bool OnRoad => true;

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Suburbs => 1f,
            District.Midtown or District.Industrial or District.Waterfront => 2f,
            District.Downtown or District.OldTown => 1.5f,
            _ => 1f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new(
            [
                Prop(plan, "coverA", "car_wreck", false, 70),
                Prop(plan, "coverB", plan.Seed % 2 == 0 ? "dumpster" : "crate_pile", false, 50),
                Prop(plan, "bait", "supply_crate", false, 30),
            ],
            []);

    /// <summary>Returns the places the raiders wait, behind the cover on both sides.</summary>
    public static IReadOnlyList<Vector2> Hiding(EncounterPlan plan)
        => [plan.Point("coverA") + new Vector2(-30f, -4f), plan.Point("coverA") + new Vector2(32f, 8f), plan.Point("coverB") + new Vector2(30f, 6f), plan.Point("coverB") + new Vector2(-28f, -3f)];

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("coverA", -150, 0);
        plan.Put("coverB", 150, 2);
        plan.Put("bait", 0, 2);
        plan.Spot("bait", 10, 32, 20);
    }

    /// <inheritdoc />
    protected override EncounterAction? ActionAt(EncounterPlan plan, EncounterState state, EncounterWho who, string spot)
        => state.Done ? null : new EncounterAction("E  Hold to open the supply crate", ActionIcon.Search, "take", 2.5f);

    /// <inheritdoc />
    protected override bool Apply(IEncounterHost host, EncounterPlan plan, EncounterState state, int peer, string step)
    {
        if (step != "take" || state.Done)
        {
            return false;
        }

        host.Flag(plan, "done");
        SeededRandom random = Reward(plan, 4);
        string extra = random.Pick(["scrap", "nails", "cloth", "bar"]);
        host.Give(peer, [EncounterLoot.Flavor(plan.District, random), ("bandage", 1), (extra, random.Int(2, 5))]);
        state.StartTimer("spring", 1.1f);
        host.Sound("break", plan.Zone, plan.Point("bait"));
        return true;
    }

    /// <inheritdoc />
    protected override void OnTimer(IEncounterHost host, EncounterPlan plan, EncounterState state, string timer)
    {
        if (timer != "spring")
        {
            return;
        }

        int count = Math.Clamp(2 + (host.Group / 2), 2, 4);
        host.SpawnRaiders(plan.Zone, Hiding(plan).Take(count).ToList());
        host.Sound("bash", plan.Zone, plan.Anchor);
    }
}
