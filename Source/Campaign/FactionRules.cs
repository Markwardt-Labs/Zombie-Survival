namespace Markwardt.ZombieSurvival;

/// <summary>The three groups of the city that notice what the players do.</summary>
public enum Faction : byte
{
    /// <summary>Traders, caravans and the people who run stalls.</summary>
    Traders = 0,

    /// <summary>The remnants of the military, who care for order and for the base.</summary>
    Wardens = 1,

    /// <summary>The raiders of the camps, who respect only strength.</summary>
    Ashen = 2,
}

/// <summary>The pure rules of the three faction standings. Each is a rank from zero to four worked out from what the players have done, so nothing is saved and nothing is a quest: deals and jobs earn the traders, raids and the garrison earn the wardens, and kills and freed camps make the Ashen afraid.</summary>
public static class FactionRules
{
    /// <summary>Gets the points each rank starts at.</summary>
    public static readonly int[] Thresholds = [0, 3, 7, 12, 18];

    /// <summary>The share each trader rank adds to the weight of the events that bring visitors and caravans.</summary>
    public static readonly float VisitorPerRank = 0.1f;

    /// <summary>The share a warden rank takes off the size of a raid.</summary>
    public static readonly float RaidCutPerRank = 0.03f;

    /// <summary>The share an Ashen rank takes off the weight of looter bands.</summary>
    public static readonly float LooterCutPerRank = 0.2f;

    /// <summary>Returns the rank of an amount of points, from zero to four.</summary>
    public static int RankOf(int points)
    {
        int rank = 0;
        for (int i = 1; i < Thresholds.Length; i++)
        {
            if (points >= Thresholds[i])
            {
                rank = i;
            }
        }

        return rank;
    }

    /// <summary>Returns the points with the traders: a point for every six deals and one for every two levels of reputation past the first.</summary>
    public static int TraderPoints(int deals, int reputationLevel)
        => (Math.Max(0, deals) / 6) + (Math.Max(0, reputationLevel - 1) / 2);

    /// <summary>Returns the points with the wardens: a point for every two raids held, the rank of the garrison, a point for each outpost up to four and one for every passed inspection.</summary>
    public static int WardenPoints(int raids, int garrisonRank, int outposts, int inspections)
        => (Math.Max(0, raids) / 2) + Math.Max(0, garrisonRank) + Math.Min(Math.Max(0, outposts), 4) + Math.Max(0, inspections);

    /// <summary>Returns the dread of the Ashen: a point for every eight hostile survivors put down and four for each camp freed.</summary>
    public static int AshenPoints(int hostilesKilled, int campsFreed)
        => (Math.Max(0, hostilesKilled) / 8) + (4 * Math.Max(0, campsFreed));

    /// <summary>Returns the factor on the weight of events that bring visitors for a trader rank.</summary>
    public static float VisitorWeight(int traderRank)
        => 1f + (VisitorPerRank * Math.Clamp(traderRank, 0, 4));

    /// <summary>Returns the factor on the number of raiders for a warden rank.</summary>
    public static float RaidFactor(int wardenRank)
        => 1f - (RaidCutPerRank * Math.Clamp(wardenRank, 0, 4));

    /// <summary>Returns the factor on the weight of looter bands for an Ashen rank.</summary>
    public static float LooterWeight(int ashenRank)
        => Math.Max(0.2f, 1f - (LooterCutPerRank * Math.Clamp(ashenRank, 0, 4)));

    /// <summary>Returns the name of a rank of a faction.</summary>
    public static string RankName(Faction faction, int rank)
        => faction switch
        {
            Faction.Traders => new[] { "Unknown", "Familiar", "Regular", "Preferred", "Partner" }[Math.Clamp(rank, 0, 4)],
            Faction.Wardens => new[] { "Unknown", "Noted", "Trusted", "Allied", "Honored" }[Math.Clamp(rank, 0, 4)],
            _ => new[] { "Unknown", "Watched", "Wary", "Feared", "Dreaded" }[Math.Clamp(rank, 0, 4)],
        };
}
