namespace Markwardt.ZombieSurvival;

/// <summary>The sorts of raid a base can face; numbers are stable.</summary>
public enum RaidType : byte
{
    /// <summary>The ordinary raid: whatever the district throws, from the front.</summary>
    Standard = 0,

    /// <summary>Many low, slow crawlers.</summary>
    CrawlerTide = 1,

    /// <summary>Few and slow, but in riot gear and army kit.</summary>
    ArmoredPush = 2,

    /// <summary>Fast and fragile, arriving at once from both ends of the street.</summary>
    RunnerSwarm = 3,

    /// <summary>They come up out of the sewer and subway gates of the street.</summary>
    TunnelSiege = 4,

    /// <summary>Only after dark, led by stalkers and runners.</summary>
    NightRaid = 5,

    /// <summary>A screamer calls the dead in waves; putting it down ends the calling.</summary>
    ScreamerHorde = 6,

    /// <summary>Spitters hang back and spit over a screen of walkers.</summary>
    SpitterVolley = 7,
}

/// <summary>Where the raiders of a type come from.</summary>
public enum RaidApproach : byte
{
    /// <summary>One side of the base, 420 to 800 px away.</summary>
    Front = 0,

    /// <summary>Half from each end of the street.</summary>
    BothEnds = 1,

    /// <summary>The gates of the street that lead down to a tunnel.</summary>
    Gates = 2,
}

/// <summary>A share of a raid that arrives together after a delay.</summary>
/// <param name="Delay">The seconds after the raid starts.</param>
/// <param name="Share">The share of the raiders, all shares of a type add up to one.</param>
public sealed record RaidWave(float Delay, float Share);
