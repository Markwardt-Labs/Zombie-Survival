namespace Markwardt.ZombieSurvival;

/// <summary>The one line the load dialog shows under a saved game. It gives the day and the time played and nothing about what the game holds, so a save does not spoil what is still to be found.</summary>
public static class SaveSummary
{
    /// <summary>Returns the line of a save, such as "Day 3   01:20:05".</summary>
    public static string Line(SaveData data)
        => $"Day {data.Progress.Nights + 1}   {TimeSpan.FromSeconds(data.PlayTime):hh\\:mm\\:ss}";
}
