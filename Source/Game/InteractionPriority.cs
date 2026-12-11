namespace Markwardt.ZombieSurvival;

/// <summary>The kinds of open ground and room targets that compete for the one action marker, most important first.</summary>
public enum InteractionImportance
{
    Stranger,
    Event,

    /// <summary>A wailing car to silence or a can of leaked fuel to drain.</summary>
    Hazard,
    Encounter,
    Contract,
    Nature,
    StreetSearch,
    Shelter,
    Rubble,
    Route,
    TradeSystem,
    Trap,

    /// <summary>A handcart or a salvage pile.</summary>
    Haul,

    /// <summary>A bundle lying on the ground.</summary>
    Spill,

    /// <summary>A stray pet that can be befriended: the least important of all, because it is only company.</summary>
    Pet,
}

/// <summary>One target that could own the action marker: how far its marker foot is from the player, what kind of action it is and whether it only says why nothing can be done.</summary>
public readonly record struct InteractionCandidate(float Distance, InteractionImportance Importance, bool HintOnly = false);

/// <summary>The rule that picks which of several reachable targets owns the single action marker: something that can be done beats a mere hint, then the nearest target wins, and targets about as near as each other go to the more important action.</summary>
public static class InteractionPriority
{
    /// <summary>Distances closer than this count as equal, so a target the player stands on does not beat every neighbor.</summary>
    public static readonly float Floor = 10f;

    /// <summary>Two targets whose distances differ by no more than this are a tie, which keeps the marker from flickering between them.</summary>
    public static readonly float TieBand = 6f;

    /// <summary>Returns whether a befriended dog gets the marker: it trails the player and so is always in reach, which means it only gets it when no other target is in reach.</summary>
    public static bool CompanionWins(bool otherTargetInReach)
        => !otherTargetInReach;

    /// <summary>Returns whether a pet of the player gets the marker: pets are cosmetic company that trails the player, so they only get it when neither another target nor a dog is in reach.</summary>
    public static bool PetWins(bool otherTargetInReach, bool companionInReach)
        => !otherTargetInReach && !companionInReach;

    /// <summary>Returns the index of the winning candidate, or -1 when there are none.</summary>
    public static int Pick(IReadOnlyList<InteractionCandidate> candidates)
    {
        int best = -1;
        for (int i = 0; i < candidates.Count; i++)
        {
            if (best < 0 || Beats(candidates[i], candidates[best]))
            {
                best = i;
            }
        }

        return best;
    }

    /// <summary>Returns whether a target takes the marker over another one.</summary>
    public static bool Beats(InteractionCandidate challenger, InteractionCandidate holder)
    {
        if (challenger.HintOnly != holder.HintOnly)
        {
            return holder.HintOnly;
        }

        float a = Math.Max(Floor, challenger.Distance);
        float b = Math.Max(Floor, holder.Distance);
        if (Math.Abs(a - b) > TieBand)
        {
            return a < b;
        }

        return challenger.Importance < holder.Importance;
    }
}
