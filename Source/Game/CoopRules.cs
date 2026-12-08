namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of co-op scaling: every player past the first brings half as many zombies again, up to a ceiling so a large party does not drown the game.</summary>
public static class CoopRules
{
    /// <summary>The zombie factor a party never goes past, which is also the performance ceiling on every scaled count and cap.</summary>
    public static readonly float MaxZombieFactor = 2.5f;

    /// <summary>Returns the factor on zombie counts for a number of players: 1 for one (or fewer), 1.5 for two, 2 for three and 2.5 for four or more.</summary>
    public static float ZombieFactor(int players)
        => Math.Min(MaxZombieFactor, 1f + (0.5f * (Math.Max(1, players) - 1)));

    /// <summary>Scales a zombie count for the number of players, rounding to nearest (halves up) and never going below the count.</summary>
    public static int Scale(int count, int players)
        => count <= 0 || players <= 1 ? count : Math.Max(count, (int)MathF.Round(count * ZombieFactor(players), MidpointRounding.AwayFromZero));

    /// <summary>Scales a cap for the number of players the same way as <see cref="Scale(int, int)"/>, so a cap keeps its room for the extra zombies.</summary>
    public static int ScaleCap(int cap, int players)
        => Scale(cap, players);
}
