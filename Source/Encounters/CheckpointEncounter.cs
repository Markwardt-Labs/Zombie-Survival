namespace Markwardt.ZombieSurvival;

/// <summary>An abandoned checkpoint with a locked army crate behind the sandbags. A lockpick opens it quietly, a prying tool in hand opens it noisily.</summary>
public sealed class CheckpointEncounter : OneShotEncounter
{
    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.Checkpoint;

    /// <inheritdoc />
    public override string Name => "Abandoned checkpoint";

    /// <inheritdoc />
    protected override bool OnRoad => true;

    /// <inheritdoc />
    protected override string Focus => "crate";

    /// <inheritdoc />
    protected override string[] Steps => ["pick", "force"];

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Military => 3f,
            District.Industrial => 1.5f,
            District.Downtown or District.Waterfront => 1f,
            _ => 0.5f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new([Prop(plan, "wall", "sandbag_wall", plan.Seed % 2 == 0), Prop(plan, "crate", "army_crate")], []);

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("wall", 0, 0);
        plan.Put("crate", 54, 4);
        plan.Spot("crate", 8, 40, 18);
    }

    /// <inheritdoc />
    protected override EncounterAction? Offer(EncounterPlan plan, EncounterWho who)
    {
        if (who.Has("lockpick"))
        {
            return new("E  Hold to pick the lock of the army crate", ActionIcon.Use, "pick", 5f);
        }

        return LockRules.CanForceWith(who.Held)
            ? new("E  Hold to pry the army crate open (loud)", ActionIcon.Use, "force", 3.5f)
            : new("Locked army crate: needs a lockpick or a prying tool in hand", ActionIcon.Use);
    }

    /// <inheritdoc />
    protected override void Complete(IEncounterHost host, EncounterPlan plan, int peer, string step)
    {
        SeededRandom random = Reward(plan, 1);
        List<(string Id, int Count)> loot = EncounterLoot.Rich(plan.District, random, 1);
        loot.Add(EncounterLoot.Ammo(host.Group, random));
        host.Give(peer, loot);
        host.Sound(step == "force" ? "bash" : "click", plan.Zone, plan.Anchor);
        if (step == "force")
        {
            host.SpawnZombies(plan.Zone, plan.Anchor, 2, 150f, 260f);
        }
    }
}
