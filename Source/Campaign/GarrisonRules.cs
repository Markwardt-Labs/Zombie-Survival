namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of the garrison, a base project for after the beacon: guards earn ranks from the raids the base has held, and each rank adds one to the defense.</summary>
public static class GarrisonRules
{
    /// <summary>The raids held for each rank.</summary>
    public static readonly int RaidsPerRank = 4;

    /// <summary>The highest rank.</summary>
    public static readonly int MaxRank = 6;

    private static readonly string[] titles = ["Militia", "Watchman", "Sentry", "Warden", "Sergeant", "Captain", "Marshal"];

    /// <summary>Returns the rank the guards hold, from zero up to <see cref="MaxRank"/>: none without the garrison.</summary>
    public static int Rank(bool garrison, int raidsHeld)
        => garrison ? Math.Clamp(Math.Max(0, raidsHeld) / RaidsPerRank, 0, MaxRank) : 0;

    /// <summary>Returns the defense the rank adds to the base: one for each.</summary>
    public static int Defense(bool garrison, int raidsHeld)
        => Rank(garrison, raidsHeld);

    /// <summary>Returns the title of a rank.</summary>
    public static string Title(int rank)
        => titles[Math.Clamp(rank, 0, titles.Length - 1)];

    /// <summary>Returns how many more raids it takes to reach the next rank, or zero at the top.</summary>
    public static int RaidsToNext(int raidsHeld)
        => Math.Max(0, raidsHeld) / RaidsPerRank >= MaxRank ? 0 : RaidsPerRank - Math.Max(0, raidsHeld) % RaidsPerRank;
}
