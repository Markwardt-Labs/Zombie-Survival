namespace Markwardt.ZombieSurvival;

/// <summary>A wounded soldier by a wrecked jeep who needs a bandage and pays with ammunition and a piece of armor.</summary>
public sealed class SoldierEncounter : EncounterBase
{
    private static readonly string[] bandages = ["bandage", "medkit"];

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.Soldier;

    /// <inheritdoc />
    public override string Name => "Wounded soldier";

    /// <inheritdoc />
    protected override bool OnRoad => true;

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Military => 4f,
            District.Downtown or District.Waterfront or District.Industrial => 1.5f,
            District.Suburbs or District.Midtown => 0.8f,
            _ => 0.6f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
    {
        SurvivorLook look = LookOf(plan, 2) with { Shirt = 8, Pant = 5, Headwear = 1, Helmet = 0 };
        return new EncounterPicture(
            [Prop(plan, "jeep", "army_jeep", plan.Seed % 2 == 0, 70), Prop(plan, "blood", "blood_pool"), Prop(plan, "crate", "army_crate", false, 30)],
            [new EncounterFigure("soldier", look, plan.Point("soldier"), state.Done ? AnimClip.Idle : AnimClip.Hurt, plan.Seed % 2 == 0)]);
    }

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("jeep", -58, 0);
        plan.Put("blood", 14, 6);
        plan.Put("soldier", 16, 4);
        plan.Put("crate", 56, 4);
        plan.Spot("soldier", 8, 38, 18);
    }

    /// <inheritdoc />
    protected override EncounterAction? ActionAt(EncounterPlan plan, EncounterState state, EncounterWho who, string spot)
    {
        if (state.Done)
        {
            return null;
        }

        return who.FirstOf(bandages) is { } item
            ? new EncounterAction($"E  Dress the soldier's wound ({NameOf(item)})", ActionIcon.Heal, "dress", 3f, item, 1)
            : new EncounterAction("Wounded soldier: needs a bandage", ActionIcon.Heal);
    }

    /// <inheritdoc />
    protected override bool Apply(IEncounterHost host, EncounterPlan plan, EncounterState state, int peer, string step)
    {
        if (step != "dress" || state.Done)
        {
            return false;
        }

        host.Flag(plan, "done");
        SeededRandom random = Reward(plan, 5);
        host.Give(peer, [EncounterLoot.Ammo(host.Group, random), (EncounterLoot.Armor(host.Group, random), 1)]);
        host.Bark(plan.Zone, plan.Point("soldier"), "You saved me. Take my spare kit and keep moving.");
        host.Sound("pickup", plan.Zone, plan.Point("soldier"));
        return true;
    }
}
