namespace Markwardt.ZombieSurvival;

/// <summary>A bicycle on a stand chained to a dynamo and a battery crate with four lamps. Two long spells of pedalling light them one pair at a time, the whir carries to the dead, and the full charge pays batteries; the crate is dark again once emptied.</summary>
public sealed class PedalChargerEncounter : EncounterBase
{
    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.PedalCharger;

    /// <inheritdoc />
    public override string Name => "Pedal charger";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Industrial => 2f,
            District.Downtown or District.Military => 1.4f,
            District.Midtown or District.Waterfront => 0.9f,
            _ => 0.4f,
        };

    /// <summary>Returns the charge shown on the lamps: 0 flat, 1 half, 2 full, 3 emptied.</summary>
    public static int Charge(EncounterState state)
        => state.Done ? 3 : state.Has("full") ? 2 : state.Has("half") ? 1 : 0;

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new([Painted(plan, "rig", EncounterPaint.PedalCharger(plan.Seed, Charge(state)), 66)], []);

    /// <inheritdoc />
    public override void Animate(CanvasItem canvas, EncounterPlan plan, EncounterState state, double clock)
    {
        int charge = Charge(state);
        if (charge is 1 or 2)
        {
            Vector2 lamp = plan.Point("rig") + new Vector2(14f, -32f);
            float glow = charge == 2 ? 1f : 0.55f;
            canvas.DrawCircle(lamp, 30f, new Color(1f, 0.9f, 0.55f, 0.05f * glow));
            canvas.DrawCircle(lamp, 16f, new Color(1f, 0.92f, 0.6f, 0.08f * glow));
        }
    }

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("rig", 0, 0);
        plan.Put("left", -32, 0);
        plan.Put("right", 32, 0);
        plan.Put("saddle", -18, 8);
        plan.Spot("saddle", 6, 24, 16);
    }

    /// <inheritdoc />
    protected override EncounterAction? ActionAt(EncounterPlan plan, EncounterState state, EncounterWho who, string spot)
    {
        if (state.Done)
        {
            return null;
        }

        if (state.Has("full"))
        {
            return new EncounterAction("E  Hold to unclip the charged batteries", ActionIcon.Search, "take", 1.5f);
        }

        return state.Has("half")
            ? new EncounterAction("E  Hold to pedal the second spell. The lamps are half lit", ActionIcon.Use, "pedal", 4f)
            : new EncounterAction("E  Hold to pedal the dynamo. The lamps are dark", ActionIcon.Use, "pedal", 4f);
    }

    /// <inheritdoc />
    protected override bool Apply(IEncounterHost host, EncounterPlan plan, EncounterState state, int peer, string step)
    {
        if (state.Done)
        {
            return false;
        }

        if (step == "pedal" && !state.Has("full"))
        {
            host.Flag(plan, state.Has("half") ? "full" : "half");
            host.Sound("pedalwhir", plan.Zone, plan.Point("rig"));
            host.SpawnZombies(plan.Zone, plan.Point("rig"), 1, 220f, 340f);
            return true;
        }

        if (step == "take" && state.Has("full"))
        {
            host.Flag(plan, "done");
            host.Give(peer, [("battery", Reward(plan, 1).Int(2, 4)), EncounterLoot.Flavor(plan.District, Reward(plan, 2))]);
            host.Sound("pickup", plan.Zone, plan.Point("rig"));
            return true;
        }

        return false;
    }
}
