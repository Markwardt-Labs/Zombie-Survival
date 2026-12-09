namespace Markwardt.ZombieSurvival;

/// <summary>Shared shape of the vignettes that offer two ways out: one spot for each, and the first one taken sets its own flag ("a" or "b") and ends the encounter, so the picture can show which way it went.</summary>
public abstract class ChoiceEncounter : EncounterBase
{
    /// <summary>Gets the named point the barks belong to.</summary>
    protected abstract string Focus { get; }

    /// <summary>Gets the line barked while a player is near and nothing is decided, or null for silence.</summary>
    protected virtual string? Cry => null;

    /// <summary>Returns what a player at a spot can do, or null.</summary>
    protected abstract EncounterAction? Offer(EncounterPlan plan, EncounterWho who, string spot);

    /// <summary>Hands out the reward and the consequences of a choice ("a" or "b"), on the host.</summary>
    protected abstract void Complete(IEncounterHost host, EncounterPlan plan, int peer, string choice);

    /// <inheritdoc />
    protected override EncounterAction? ActionAt(EncounterPlan plan, EncounterState state, EncounterWho who, string spot)
        => state.Done ? null : Offer(plan, who, spot);

    /// <inheritdoc />
    protected override bool Apply(IEncounterHost host, EncounterPlan plan, EncounterState state, int peer, string step)
    {
        if (state.Done || step is not ("a" or "b"))
        {
            return false;
        }

        host.Flag(plan, step);
        host.Flag(plan, "done");
        Complete(host, plan, peer, step);
        return true;
    }

    /// <inheritdoc />
    protected override void Idle(IEncounterHost host, EncounterPlan plan, EncounterState state)
    {
        if (!state.Done && Cry != null)
        {
            ScheduleBark(host, plan, state, Focus, 240f, 10f);
        }
    }

    /// <inheritdoc />
    protected override void OnTimer(IEncounterHost host, EncounterPlan plan, EncounterState state, string timer)
    {
        if (timer == "bark" && !state.Done && Cry != null)
        {
            host.Bark(plan.Zone, plan.Point(Focus), Cry);
            state.StartTimer("quiet", 28f);
        }
    }

    /// <summary>Returns which way an encounter went: 0 while open, 1 for the first choice, 2 for the second.</summary>
    public static int Way(EncounterState state)
        => state.Has("a") ? 1 : state.Has("b") ? 2 : 0;
}
