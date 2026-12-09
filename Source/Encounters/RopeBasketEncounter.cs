namespace Markwardt.ZombieSurvival;

/// <summary>A basket on a rope under a high window, with a card that says food up, help down. Put something in it and it is hauled up out of sight; a few seconds later it comes back down with what the people inside can spare and a word about the way to a lit building.</summary>
public sealed class RopeBasketEncounter : EncounterBase
{
    private static readonly string[] goods = ["beans", "water", "cleanwater", "bar", "jerky", "soda", "tea", "bandage"];

    /// <summary>Gets the seconds the basket takes to go up and come back.</summary>
    public static readonly float HaulSeconds = 5f;

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.RopeBasket;

    /// <inheritdoc />
    public override string Name => "Basket on a rope";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Downtown => 2f,
            District.Midtown or District.OldTown => 1.6f,
            District.Medical => 1f,
            _ => 0.5f,
        };

    /// <summary>Returns the stage of the basket: 0 waiting at the foot of the wall, 1 hauled up, 2 back with a parcel, 3 empty again.</summary>
    public static int Stage(EncounterState state)
        => state.Done ? 3 : state.Has("back") ? 2 : state.Has("sent") ? 1 : 0;

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new([Painted(plan, "wall", EncounterPaint.RopeBasket(plan.Seed, Stage(state)), 44)], []);

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("wall", 0, 0);
        plan.Put("left", -20, 0);
        plan.Put("right", 20, 0);
        plan.Put("basket", 0, 0);
        plan.Spot("basket", 14, 30, 16);
    }

    /// <inheritdoc />
    protected override EncounterAction? ActionAt(EncounterPlan plan, EncounterState state, EncounterWho who, string spot)
    {
        switch (Stage(state))
        {
            case 0:
                return who.FirstOf(goods) is { } item
                    ? new EncounterAction($"E  Hold to put a {NameOf(item)} in the basket", ActionIcon.Trade, "send", 2f, item, 1)
                    : new EncounterAction("A basket hangs on a rope under a high window. The card says: food up, help down", ActionIcon.Use);
            case 1:
                return new EncounterAction("The basket creaks up the wall", ActionIcon.Use);
            case 2:
                return new EncounterAction("E  Hold to take what came down", ActionIcon.Search, "take", 1.5f);
            default:
                return null;
        }
    }

    /// <inheritdoc />
    protected override bool Apply(IEncounterHost host, EncounterPlan plan, EncounterState state, int peer, string step)
    {
        if (step == "send" && Stage(state) == 0)
        {
            host.Flag(plan, "sent");
            host.Sound("ropehaul", plan.Zone, plan.Anchor);
            state.StartTimer("haul", HaulSeconds);
            return true;
        }

        if (step == "take" && Stage(state) == 2)
        {
            host.Flag(plan, "done");
            host.Give(peer, EncounterLoot.Rich(plan.District, Reward(plan, 1), 1));
            host.Reveal(peer, plan.Zone, plan.Anchor);
            host.Sound("pickup", plan.Zone, plan.Anchor);
            return true;
        }

        return false;
    }

    /// <inheritdoc />
    protected override void Idle(IEncounterHost host, EncounterPlan plan, EncounterState state)
    {
        // A host that reloaded with the basket up has lost the timer, so the hauling starts again.
        if (Stage(state) == 1 && state.Timer("haul") < 0f)
        {
            state.StartTimer("haul", HaulSeconds);
        }
    }

    /// <inheritdoc />
    protected override void OnTimer(IEncounterHost host, EncounterPlan plan, EncounterState state, string timer)
    {
        if (timer == "haul" && Stage(state) == 1)
        {
            host.Flag(plan, "back");
            host.Bark(plan.Zone, plan.Anchor, "Thank you. There is a lit building the way we came. Take this down to the next one.");
            host.Sound("ropehaul", plan.Zone, plan.Anchor);
        }
    }
}
