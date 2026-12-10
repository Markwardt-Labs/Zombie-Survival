namespace Markwardt.ZombieSurvival;

/// <summary>How well the people of the city know the players, from five tiers.</summary>
public enum StandingTier : byte
{
    /// <summary>Nobody knows them.</summary>
    Stranger = 0,

    /// <summary>A few have heard of them.</summary>
    Known = 1,

    /// <summary>They have done enough to be respected.</summary>
    Respected = 2,

    /// <summary>They are trusted with more than small deals.</summary>
    Trusted = 3,

    /// <summary>Their deeds are told in the streets.</summary>
    Renowned = 4,
}

/// <summary>A summary of what the players have made of themselves: the contract reputation, the size of the base and three kinds of deed. Traders and places read it to greet, traders shave the price of a deal by up to a tenth, and dialogue reads the deed flags.</summary>
/// <param name="Reputation">The contract reputation level, from one.</param>
/// <param name="Survivors">The survivors in the base.</param>
/// <param name="Elites">The source guardians killed.</param>
/// <param name="Raids">The raids repelled.</param>
/// <param name="Outposts">The outposts held.</param>
public sealed record Standing(int Reputation, int Survivors, int Elites, int Raids, int Outposts)
{
    /// <summary>The most the price of a deal is cut for standing, as a share.</summary>
    public static readonly float MaxCut = 0.10f;

    /// <summary>The standing of nobody.</summary>
    public static Standing None { get; } = new(1, 0, 0, 0, 0);

    /// <summary>Gets the points the summary adds up to: the reputation past the first level, a point for every two survivors and the deeds, each counted up to a limit.</summary>
    public int Score
        => Math.Max(0, Reputation - 1) + (Survivors / 2) + Math.Min(Elites, 5) + Math.Min(Raids / 2, 4) + Math.Min(Outposts, 4);

    /// <summary>Gets the tier of the points.</summary>
    public StandingTier Tier
        => Score switch
        {
            < 3 => StandingTier.Stranger,
            < 7 => StandingTier.Known,
            < 12 => StandingTier.Respected,
            < 18 => StandingTier.Trusted,
            _ => StandingTier.Renowned,
        };

    /// <summary>Gets the share a trader or a place takes off a price: nothing for a stranger and a tenth for the renowned.</summary>
    public float PriceCut
        => (int)Tier * (MaxCut / 4f);

    /// <summary>Gets the flags dialogue can ask about: the tier and the deeds the people have heard of.</summary>
    public IReadOnlySet<string> Flags
    {
        get
        {
            HashSet<string> flags = [$"standing.{Tier.ToString().ToLowerInvariant()}"];
            if (Tier >= StandingTier.Known)
            {
                flags.Add("standing.known+");
            }

            if (Tier >= StandingTier.Trusted)
            {
                flags.Add("standing.trusted+");
            }

            if (Elites > 0)
            {
                flags.Add("deed.elite");
            }

            if (Raids > 0)
            {
                flags.Add("deed.raid");
            }

            if (Outposts > 0)
            {
                flags.Add("deed.outpost");
            }

            if (Survivors >= 6)
            {
                flags.Add("deed.base");
            }

            return flags;
        }
    }

    /// <summary>Returns the lowest value a deal may ask for goods of a value, after the cut of the standing and never under the value of the goods themselves: the trader may take less profit but never a loss.</summary>
    public int Ask(int goodsValue, float margin)
        => Math.Max(goodsValue, (int)MathF.Ceiling(goodsValue * (1f + margin) * (1f - PriceCut)));
}
