namespace Markwardt.ZombieSurvival;

/// <summary>Where a base raid stands, as every machine draws it: the quiet, the warning, the raid itself and the two ways it can end.</summary>
public enum RaidStage : byte
{
    /// <summary>No raid is on and none has just ended.</summary>
    Quiet,

    /// <summary>The warning: the raiders are on their way and show far down the street.</summary>
    Warning,

    /// <summary>The raiders are in the street.</summary>
    Raid,

    /// <summary>The raid was repelled a short while ago: a flag flies from the base.</summary>
    Held,

    /// <summary>The raid was overrun a short while ago: the base smokes and the stash is ransacked.</summary>
    Overrun,
}

/// <summary>The figure that marches down the street in the warning of a raid type.</summary>
public enum RaidFigure : byte
{
    /// <summary>An upright walker with a torch.</summary>
    Walker,

    /// <summary>A low shape that drags itself along.</summary>
    Crawler,

    /// <summary>A tall figure behind a shield, with a banner pole among them.</summary>
    Shield,

    /// <summary>A lean figure that leans into a run.</summary>
    Runner,

    /// <summary>A tall caller with a ragged banner.</summary>
    Caller,

    /// <summary>A hunched figure with a green lantern.</summary>
    Spitter,
}

/// <summary>The pure rules of how a raid shows in the world before, during and after it, and how far the days have worn the base front. Cosmetic only: nothing here touches the size, timing or outcome of a raid.</summary>
public static class RaidLook
{
    /// <summary>The seconds the flag or the smoke of an ended raid stays up.</summary>
    public static readonly float OutcomeSeconds = 300f;

    /// <summary>The most figures that march at once from one side.</summary>
    public static readonly int MostFigures = 9;

    /// <summary>Returns whether the raiders show on the horizon: from the warning and while the raid is on.</summary>
    public static bool Marching(RaidStage stage)
        => stage is RaidStage.Warning or RaidStage.Raid;

    /// <summary>Returns the figure that marches for a raid type.</summary>
    public static RaidFigure FigureOf(RaidType type)
        => type switch
        {
            RaidType.CrawlerTide => RaidFigure.Crawler,
            RaidType.ArmoredPush => RaidFigure.Shield,
            RaidType.RunnerSwarm => RaidFigure.Runner,
            RaidType.ScreamerHorde => RaidFigure.Caller,
            RaidType.SpitterVolley => RaidFigure.Spitter,
            _ => RaidFigure.Walker,
        };

    /// <summary>Returns the colour of the torches of a raid type: orange for most, red for the night raid, a sick green for the spitters, a cold white for the tunnel lamps.</summary>
    public static Color TorchOf(RaidType type)
        => type switch
        {
            RaidType.NightRaid => new Color(1f, 0.28f, 0.2f),
            RaidType.SpitterVolley => new Color(0.55f, 1f, 0.35f),
            RaidType.TunnelSiege => new Color(0.8f, 0.92f, 1f),
            RaidType.ArmoredPush => new Color(1f, 0.82f, 0.45f),
            _ => new Color(1f, 0.6f, 0.2f),
        };

    /// <summary>Returns how many figures march from each side for a raid type.</summary>
    public static int Figures(RaidType type)
        => type switch
        {
            RaidType.CrawlerTide => 8,
            RaidType.ArmoredPush => 5,
            RaidType.RunnerSwarm => 7,
            RaidType.TunnelSiege => 4,
            RaidType.NightRaid => 7,
            RaidType.ScreamerHorde => 6,
            RaidType.SpitterVolley => 5,
            _ => 6,
        };

    /// <summary>Returns the sides the raiders come from: both for the swarm and the siege, otherwise one that a day and a type pick the same way on every machine. Zero is left, one is right and two is both.</summary>
    public static int Side(RaidType type, int day, int seed)
        => type is RaidType.RunnerSwarm or RaidType.TunnelSiege ? 2 : unchecked(Math.Abs((seed * 31) + (day * 17) + ((int)type * 7)) % 2);

    /// <summary>Returns the seconds the march takes from the edge of the view to the base.</summary>
    public static float MarchSeconds(RaidType type)
        => type is RaidType.RunnerSwarm ? 12f : type is RaidType.CrawlerTide ? 30f : 22f;

    /// <summary>Returns the look of the banner on the base front for an escalation tier: none for the first ten days, then whole, frayed, torn, split and shredded.</summary>
    public static int BannerStage(int tier)
        => Math.Clamp(tier, 0, 5);

    /// <summary>Returns the number of soot smears on the base front for an escalation tier: none before the third tier.</summary>
    public static int SootSmears(int tier)
        => Math.Clamp(tier - 2, 0, 3);

    /// <summary>Returns the stage the host reports from the state of the raid and how long ago it ended.</summary>
    public static RaidStage StageOf(bool warned, bool raiding, RaidStage outcome, float outcomeAge)
    {
        if (warned)
        {
            return RaidStage.Warning;
        }

        if (raiding)
        {
            return RaidStage.Raid;
        }

        return outcome is RaidStage.Held or RaidStage.Overrun && outcomeAge < OutcomeSeconds ? outcome : RaidStage.Quiet;
    }

    /// <summary>Returns whether the stash of the base looks ransacked.</summary>
    public static bool Ransacked(RaidStage stage)
        => stage == RaidStage.Overrun;
}
