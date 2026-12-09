namespace Markwardt.ZombieSurvival;

/// <summary>A shop front shut behind a grille where the keeper still trades through a hatch in the window. Two swaps are on offer at the two ends of the window; each can be taken once, and the sign goes dark when both are done.</summary>
public sealed class WindowShopEncounter : EncounterBase
{
    private static readonly (string Pay, int PayCount, string Get, int GetCount)[] offers =
    [
        ("scrap", 3, "gingersnaps", 2),
        ("cloth", 3, "jamjar", 1),
        ("nails", 5, "tea", 2),
        ("bottle", 2, "cordial", 1),
        ("tape", 2, "picklejar", 1),
        ("rope", 2, "soda", 2),
    ];

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.WindowShop;

    /// <inheritdoc />
    public override string Name => "Shop behind the grille";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Midtown => 2f,
            District.Downtown or District.OldTown => 1.6f,
            District.Suburbs => 1f,
            District.Medical => 0.8f,
            _ => 0.4f,
        };

    /// <summary>Returns the swap offered at one end of the window, side 0 or 1; the two sides never offer the same one.</summary>
    public static (string Pay, int PayCount, string Get, int GetCount) OfferOf(EncounterPlan plan, int side)
        => offers[(Math.Abs(plan.Seed) + (side * 3)) % offers.Length];

    /// <summary>Returns how many swaps were made.</summary>
    public static int Trades(EncounterState state)
        => (state.Has("a") ? 1 : 0) + (state.Has("b") ? 1 : 0);

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new([Painted(plan, "front", EncounterPaint.ShopFront(plan.Seed, Trades(state)), 78)], [new EncounterFigure("keeper", LookOf(plan, 1), plan.Point("keeper"), AnimClip.Idle, plan.Seed % 2 == 0)]);

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("front", 0, 0);
        plan.Put("keeper", 0, -3);
        plan.Put("a", -26, 0);
        plan.Put("b", 26, 0);
        plan.Spot("a", 14, 14, 16);
        plan.Spot("b", 14, 14, 16);
    }

    /// <inheritdoc />
    protected override EncounterAction? ActionAt(EncounterPlan plan, EncounterState state, EncounterWho who, string spot)
    {
        if (state.Done || state.Has(spot))
        {
            return null;
        }

        (string pay, int payCount, string get, int getCount) = OfferOf(plan, spot == "a" ? 0 : 1);
        return who.Count(pay) >= payCount
            ? new EncounterAction($"E  Swap {payCount} {NameOf(pay)} for {getCount} {NameOf(get)} through the hatch", ActionIcon.Trade, spot, 1.5f, pay, payCount)
            : new EncounterAction($"Shopkeeper at the hatch: wants {payCount} {NameOf(pay)} for {getCount} {NameOf(get)}", ActionIcon.Trade);
    }

    /// <inheritdoc />
    protected override bool Apply(IEncounterHost host, EncounterPlan plan, EncounterState state, int peer, string step)
    {
        if (state.Done || step is not ("a" or "b") || state.Has(step))
        {
            return false;
        }

        host.Flag(plan, step);
        (string _, int _, string get, int getCount) = OfferOf(plan, step == "a" ? 0 : 1);
        host.Give(peer, [(get, getCount)]);
        host.Sound("pickup", plan.Zone, plan.Point(step));
        if (state.Has(step == "a" ? "b" : "a"))
        {
            host.Flag(plan, "done");
            host.Bark(plan.Zone, plan.Point("keeper"), "That is everything I had to swap. Mind the street.");
        }
        else
        {
            host.Bark(plan.Zone, plan.Point("keeper"), "Pleasure. There is one more hatch if you have the goods.");
        }

        return true;
    }

    /// <inheritdoc />
    protected override void Idle(IEncounterHost host, EncounterPlan plan, EncounterState state)
    {
        if (!state.Done)
        {
            ScheduleBark(host, plan, state, "keeper", 240f, 11f);
        }
    }

    /// <inheritdoc />
    protected override void OnTimer(IEncounterHost host, EncounterPlan plan, EncounterState state, string timer)
    {
        if (timer == "bark" && !state.Done)
        {
            host.Bark(plan.Zone, plan.Point("keeper"), "Swaps only, through the hatch. I do not open the door for anyone.");
            state.StartTimer("quiet", 30f);
        }
    }
}
