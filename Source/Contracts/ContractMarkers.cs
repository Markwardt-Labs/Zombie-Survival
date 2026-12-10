namespace Markwardt.ZombieSurvival;

/// <summary>What marks the spot of a contract job in the world. Every kind that sends the player somewhere has its own thing standing there (<see cref="ContractSiteLook"/>); a dropped bag and a sandbag nest are street props, the rest are painted by <see cref="ContractSiteArt"/>.</summary>
public static class ContractMarkers
{
    /// <summary>Returns what stands at the site of a job of a kind. Kinds with no site of their own take the flag.</summary>
    public static ContractSiteLook LookOf(ContractKind kind)
        => kind switch
        {
            ContractKind.Salvage or ContractKind.Strip => ContractSiteLook.Wreck,
            ContractKind.Recover => ContractSiteLook.Satchel,
            ContractKind.Hold => ContractSiteLook.Sandbags,
            ContractKind.Scout => ContractSiteLook.Spyglass,
            ContractKind.Patrol => ContractSiteLook.BeatPost,
            ContractKind.Canvass => ContractSiteLook.CanvassBoard,
            ContractKind.KitchenCanvass => ContractSiteLook.CookPot,
            ContractKind.Stakeout => ContractSiteLook.Stool,
            ContractKind.Vigil => ContractSiteLook.Candles,
            ContractKind.QuietWatch => ContractSiteLook.CrateSeat,
            ContractKind.Cache => ContractSiteLook.DigSite,
            ContractKind.Reclaim => ContractSiteLook.TarpBundle,
            ContractKind.PantryReclaim => ContractSiteLook.Pantry,
            _ => ContractSiteLook.Flag,
        };

    /// <summary>Returns the id of the street prop that marks a job of the kind, or null when its thing is painted for the job itself.</summary>
    public static string? PropFor(ContractKind kind)
        => LookOf(kind) switch
        {
            ContractSiteLook.Satchel => "duffel_st",
            ContractSiteLook.Sandbags => "sandbag_nest",
            _ => null,
        };

    /// <summary>Returns what taking up the thing at a site of a recovering job says and shows.</summary>
    public static string RecoverPrompt(ContractKind kind)
        => LookOf(kind) switch
        {
            ContractSiteLook.DigSite => "E  Hold to dig up the cache",
            ContractSiteLook.TarpBundle => "E  Hold to take back the stash",
            ContractSiteLook.Pantry => "E  Hold to take the pantry stores",
            _ => "E  Hold to pick up the satchel",
        };

    // Tried in order: where the job put the spot first, then a step to either side, all within the reach of every job.
    private static readonly float[] shifts = [0f, 34f, -34f, 46f, -46f];

    /// <summary>Returns how far sideways of its spot the picture of a site stands, so that a tree or another tall thing in front of the spot does not hide it. The spot itself and the reach of the job are unchanged.</summary>
    /// <param name="spot">The foot of the site.</param>
    /// <param name="props">The props of the street, as the width, height and foot of each.</param>
    public static float ClearShift(Vector2 spot, IReadOnlyList<(float Width, float Height, Vector2 Foot)> props)
    {
        float best = 0f;
        float least = float.MaxValue;
        foreach (float shift in shifts)
        {
            float x = spot.X + shift;
            float covered = props
                .Where(p => p.Height >= 20f && p.Foot.Y >= spot.Y - 2f && p.Foot.Y < spot.Y + 60f)
                .Sum(p => Math.Max(0f, Math.Min(x + 14f, p.Foot.X + (p.Width / 2f)) - Math.Max(x - 14f, p.Foot.X - (p.Width / 2f))));
            if (covered < least)
            {
                least = covered;
                best = shift;
            }

            if (covered <= 0f)
            {
                break;
            }
        }

        return best;
    }

    /// <summary>The share of its time a job may have left before its marker shows it is running late.</summary>
    public static readonly float LateShare = 0.2f;

    /// <summary>Returns the state a marker shows: open while there is time, late in the last fifth of it and done once the work is finished and only the hand in is left.</summary>
    public static ContractMarkState StateOf(bool ready, float left, float total)
        => ready ? ContractMarkState.Done : total > 0f && left / total < LateShare ? ContractMarkState.Late : ContractMarkState.Open;
}

/// <summary>How the marker of a contract job at its site reads.</summary>
public enum ContractMarkState : byte
{
    /// <summary>Work to do and time to do it.</summary>
    Open,

    /// <summary>Work to do but the time is almost gone: the marker is reddened.</summary>
    Late,

    /// <summary>The work is done: a green pennant stands at the site until the job is handed in.</summary>
    Done,
}
