namespace Markwardt.ZombieSurvival;

/// <summary>An ambulance left on its side of the road with a medic sitting hurt against its wheel. A dressing gets them on their feet, and they hand over what they can spare from the cabinet.</summary>
public sealed class TippedAmbulanceEncounter : OneShotEncounter
{
    private static readonly string[] dressings = ["bandage", "gauze"];

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.TippedAmbulance;

    /// <inheritdoc />
    public override string Name => "Tipped ambulance";

    /// <inheritdoc />
    protected override bool OnRoad => true;

    /// <inheritdoc />
    protected override string Focus => "medic";

    /// <inheritdoc />
    protected override string? Cry => "Over here! My leg is caught open and I cannot dress it myself.";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Medical => WhenAllowed(district, 2.4f, "ambulance_boxy"),
            District.Downtown or District.Midtown => WhenAllowed(district, 1.2f, "ambulance_boxy"),
            District.Suburbs => WhenAllowed(district, 0.8f, "ambulance_boxy"),
            _ => WhenAllowed(district, 0.4f, "ambulance_boxy"),
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new(
            [Prop(plan, "ambulance", "ambulance_boxy", plan.Seed % 2 == 0, 80), Prop(plan, "kit", StreetPropContext.Allows("crash_cart_st", plan.District) ? "crash_cart_st" : "toolbox_st")],
            [new EncounterFigure("medic", LookOf(plan, 1), plan.Point("medic"), state.Done ? AnimClip.Idle : AnimClip.Hurt, plan.Seed % 2 != 0)]);

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("ambulance", 0, 0);
        plan.Put("kit", plan.Seed % 2 == 0 ? 68 : -68, 4);
        plan.Put("medic", plan.Seed % 2 == 0 ? -62 : 62, 6);
        plan.Spot("medic", 8, 36, 14);
    }

    /// <inheritdoc />
    protected override EncounterAction? Offer(EncounterPlan plan, EncounterWho who)
        => who.FirstOf(dressings) is { } dressing
            ? new($"E  Hold to dress the medic's leg with a {NameOf(dressing)}", ActionIcon.Use, "take", 3f, dressing, 1)
            : new("A medic sits hurt against the ambulance. A dressing would put them back on their feet", ActionIcon.Talk);

    /// <inheritdoc />
    protected override void Complete(IEncounterHost host, EncounterPlan plan, int peer, string step)
    {
        host.Give(peer, EncounterLoot.Rich(plan.District, Reward(plan, 1), 1));
        host.Bark(plan.Zone, plan.Point("medic"), "That is better. Take what is left in the cabinet. I am not going back in there.");
        host.Sound("bandage", plan.Zone, plan.Anchor);
    }
}
