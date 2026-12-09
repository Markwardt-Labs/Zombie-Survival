namespace Markwardt.ZombieSurvival;

/// <summary>A drinks machine still humming on the pavement. A piece of scrap in the coin slot makes it drop two sodas quietly; breaking the glass gets everything inside but the noise draws the dead and the machine is left gutted and dark.</summary>
public sealed class VendingMachineEncounter : ChoiceEncounter
{
    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.VendingMachine;

    /// <inheritdoc />
    public override string Name => "Vending machine";

    /// <inheritdoc />
    protected override string Focus => "machine";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Midtown or District.Downtown => 1.8f,
            District.Suburbs or District.Medical => 1.2f,
            District.Military or District.Waterfront => 0.7f,
            _ => 0.5f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new([Painted(plan, "machine", EncounterPaint.VendingMachine(plan.Seed, Way(state)), 30)], []);

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("machine", 0, 0);
        plan.Put("coin", -22, 6);
        plan.Put("glass", 22, 6);
        plan.Spot("coin", 8, 12, 16);
        plan.Spot("glass", 8, 12, 16);
    }

    /// <inheritdoc />
    protected override EncounterAction? Offer(EncounterPlan plan, EncounterWho who, string spot)
    {
        if (spot == "glass")
        {
            return new("E  Hold to smash the glass and empty the machine", ActionIcon.Search, "b", 2.5f);
        }

        return who.Has("scrap")
            ? new("E  Feed a scrap metal into the coin slot", ActionIcon.Trade, "a", 1f, "scrap", 1)
            : new("The machine hums, lit. It takes any bit of metal in the slot", ActionIcon.Use);
    }

    /// <inheritdoc />
    protected override void Complete(IEncounterHost host, EncounterPlan plan, int peer, string choice)
    {
        SeededRandom random = Reward(plan, 1);
        if (choice == "a")
        {
            host.Give(peer, [("soda", 2)]);
            host.Sound("pickup", plan.Zone, plan.Point("machine"));
            return;
        }

        host.Give(peer, [("soda", 3), ("bar", random.Int(2, 4)), EncounterLoot.Flavor(plan.District, random)]);
        host.Sound("glasscrash", plan.Zone, plan.Point("glass"));
        host.SpawnZombies(plan.Zone, plan.Point("machine"), 2, 180f, 300f);
    }
}
