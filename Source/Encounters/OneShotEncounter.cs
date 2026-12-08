namespace Markwardt.ZombieSurvival;

/// <summary>Shared shape of the simple street finds: one spot, one held action (or a refusal that says what is missing), one reward and a flag that ends it.</summary>
public abstract class OneShotEncounter : EncounterBase
{
    /// <summary>Gets the named point the spot and the barks belong to.</summary>
    protected abstract string Focus { get; }

    /// <summary>Gets the line barked while a player is near and the find is open, or null for silence.</summary>
    protected virtual string? Cry => null;

    /// <summary>Returns what a player can do, or null when nothing is offered. The step is "take" unless the encounter picks another.</summary>
    protected abstract EncounterAction? Offer(EncounterPlan plan, EncounterWho who);

    /// <summary>Hands out the reward and anything else a finished find causes, on the host.</summary>
    protected abstract void Complete(IEncounterHost host, EncounterPlan plan, int peer, string step);

    /// <inheritdoc />
    protected override EncounterAction? ActionAt(EncounterPlan plan, EncounterState state, EncounterWho who, string spot)
        => state.Done ? null : Offer(plan, who);

    /// <inheritdoc />
    protected override bool Apply(IEncounterHost host, EncounterPlan plan, EncounterState state, int peer, string step)
    {
        if (state.Done || !Steps.Contains(step))
        {
            return false;
        }

        host.Flag(plan, "done");
        Complete(host, plan, peer, step);
        return true;
    }

    /// <summary>Gets the steps the host accepts.</summary>
    protected virtual string[] Steps => ["take"];

    /// <inheritdoc />
    protected override void Idle(IEncounterHost host, EncounterPlan plan, EncounterState state)
    {
        if (!state.Done && Cry != null)
        {
            ScheduleBark(host, plan, state, Focus, 240f, 9f);
        }
    }

    /// <inheritdoc />
    protected override void OnTimer(IEncounterHost host, EncounterPlan plan, EncounterState state, string timer)
    {
        if (timer == "bark" && !state.Done && Cry != null)
        {
            host.Bark(plan.Zone, plan.Point(Focus), Cry);
            state.StartTimer("quiet", 25f);
        }
    }
}
