namespace Markwardt.ZombieSurvival;

/// <summary>A broken down car and a traveler who asks for two medicine or a can of food and pays with a map fragment or the place of a stash.</summary>
public sealed class TravelerEncounter : EncounterBase
{
    private static readonly string[] medicine = ["bandage", "painkillers", "antiseptic", "splint"];

    private static readonly string[] cans = ["beans", "soup"];

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.Traveler;

    /// <inheritdoc />
    public override string Name => "Stranded traveler";

    /// <inheritdoc />
    protected override bool OnRoad => true;

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Suburbs or District.Midtown => 3f,
            District.Downtown or District.OldTown => 2f,
            District.Military => 0.8f,
            _ => 1.5f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new(
            [Prop(plan, "car", plan.Seed % 2 == 0 ? "car_sedan" : "car_van", plan.Seed % 3 == 0, 70), Prop(plan, "bag", "suitcase_st")],
            [new EncounterFigure("traveler", LookOf(plan, 1), plan.Point("traveler"), AnimClip.Idle, state.Done ? plan.Seed % 2 == 0 : plan.Point("car").X > plan.Point("traveler").X)]);

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("car", -52, 0);
        plan.Put("traveler", 22, 4);
        plan.Put("bag", 50, 6);
        plan.Spot("traveler", 8, 40, 18);
    }

    /// <inheritdoc />
    protected override EncounterAction? ActionAt(EncounterPlan plan, EncounterState state, EncounterWho who, string spot)
    {
        if (state.Done)
        {
            return null;
        }

        if (who.FirstWith(2, medicine) is { } med)
        {
            return new EncounterAction($"E  Give 2 {NameOf(med)} to the traveler", ActionIcon.Trade, "help", 2f, med, 2);
        }

        if (who.FirstOf(cans) is { } can)
        {
            return new EncounterAction($"E  Give a can of {NameOf(can)} to the traveler", ActionIcon.Trade, "help", 1.5f, can, 1);
        }

        return new EncounterAction("Stranded traveler: needs 2 medicine or a can of food", ActionIcon.Trade);
    }

    /// <inheritdoc />
    protected override bool Apply(IEncounterHost host, EncounterPlan plan, EncounterState state, int peer, string step)
    {
        if (step != "help" || state.Done)
        {
            return false;
        }

        host.Flag(plan, "done");
        Vector2 at = plan.Point("traveler");
        if (Reward(plan, 1).Chance(0.5f))
        {
            host.Give(peer, [("mapfragment", 1)]);
            host.Bark(plan.Zone, at, "Thank you! Take this map, it is all I have left.");
        }
        else
        {
            host.PlaceStash(plan.Zone, plan.Anchor, plan.Seed);
            host.Bark(plan.Zone, at, "I hid a stash down the street. Please, it is yours now.");
        }

        host.Sound("pickup", plan.Zone, at);
        return true;
    }

    /// <inheritdoc />
    protected override void Idle(IEncounterHost host, EncounterPlan plan, EncounterState state)
    {
        if (!state.Done)
        {
            ScheduleBark(host, plan, state, "traveler", 260f, 8f);
        }
    }

    /// <inheritdoc />
    protected override void OnTimer(IEncounterHost host, EncounterPlan plan, EncounterState state, string timer)
    {
        if (timer == "bark" && !state.Done)
        {
            host.Bark(plan.Zone, plan.Point("traveler"), "Over here! Please, can anyone spare something?");
            state.StartTimer("quiet", 20f);
        }
    }
}
