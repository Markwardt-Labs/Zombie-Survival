namespace Markwardt.ZombieSurvival;

/// <summary>What the epilogue is written from: how the game went.</summary>
public sealed record EpilogueInput
{
    /// <summary>Gets the names of the players.</summary>
    public IReadOnlyList<string> Players { get; init; } = [];

    /// <summary>Gets the names of the regular survivors at the base.</summary>
    public IReadOnlyList<string> Survivors { get; init; } = [];

    /// <summary>Gets the names of the specialists at the base.</summary>
    public IReadOnlyList<string> Specialists { get; init; } = [];

    /// <summary>Gets the nights lived through.</summary>
    public int Days { get; init; }

    /// <summary>Gets how many times a player died.</summary>
    public int Deaths { get; init; }

    /// <summary>Gets the camps of the enemy survivors that were broken.</summary>
    public int CampsFreed { get; init; }

    /// <summary>Gets how many camps the enemy survivors had.</summary>
    public int CampsTotal { get; init; } = 2;

    /// <summary>Gets the districts a player entered.</summary>
    public int DistrictsVisited { get; init; }

    /// <summary>Gets how many districts the city has.</summary>
    public int DistrictsTotal { get; init; } = 8;

    /// <summary>Gets the zombies put down.</summary>
    public int Kills { get; init; }

    /// <summary>Gets the claimed outposts.</summary>
    public int Outposts { get; init; }

    /// <summary>Gets the hordes survived.</summary>
    public int Hordes { get; init; }

    /// <summary>Gets the raids repelled.</summary>
    public int Raids { get; init; }

    /// <summary>Gets the achievements unlocked.</summary>
    public int Achievements { get; init; }

    /// <summary>Gets how many achievements there are.</summary>
    public int AchievementsTotal { get; init; } = 30;

    /// <summary>Gets the name of the difficulty.</summary>
    public string Difficulty { get; init; } = "Normal";

    /// <summary>Gets the seconds played.</summary>
    public double PlaySeconds { get; init; }

    /// <summary>Gets the seed that picks between wordings, so the same game always reads the same.</summary>
    public int Seed { get; init; }
}
