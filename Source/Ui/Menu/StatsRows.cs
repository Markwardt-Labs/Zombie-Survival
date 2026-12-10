namespace Markwardt.ZombieSurvival;

/// <summary>Pure builder of the rows of the stats page. A row appears once its counter is above zero and no row shows a total of what exists: the player sees what they did, not what is left.</summary>
public static class StatsRows
{
    /// <summary>Returns the label and value of each row to show. Play time and the difficulty always show.</summary>
    public static IReadOnlyList<(string Label, string Value)> Build(IReadOnlyDictionary<PlayStat, int> stats, ProgressStats progress, double playSeconds, string difficulty)
    {
        int Get(PlayStat stat)
            => stats.GetValueOrDefault(stat);

        List<(string, string)> rows = [("Play time", ProgressRules.FormatTime(playSeconds))];
        Add(rows, "Distance walked", progress.Distance > 0f, ProgressRules.FormatDistance(progress.Distance));
        Add(rows, "Days survived", Get(PlayStat.Nights) > 0, Get(PlayStat.Nights));
        Add(rows, "Deaths", progress.Deaths > 0, progress.Deaths);
        Add(rows, "Zombies put down", Get(PlayStat.Kills) > 0, Get(PlayStat.Kills));
        Add(rows, "Hostile survivors put down", progress.HostileKills > 0, progress.HostileKills);
        Add(rows, "Guardians killed", Get(PlayStat.ElitesKilled) > 0, Get(PlayStat.ElitesKilled));
        Add(rows, "Buildings cleared", Get(PlayStat.Cleared) > 0, Get(PlayStat.Cleared));
        Add(rows, "Containers searched", Get(PlayStat.Searched) > 0, Get(PlayStat.Searched));
        Add(rows, "Items crafted", Get(PlayStat.Crafted) > 0, Get(PlayStat.Crafted));
        Add(rows, "Loads brought home", Get(PlayStat.Hauls) > 0, Get(PlayStat.Hauls));
        int recruited = Get(PlayStat.Survivors) + Get(PlayStat.Specialists);
        Add(rows, "Survivors recruited", recruited > 0, recruited);
        Add(rows, "Requests finished", Get(PlayStat.Requests) > 0, Get(PlayStat.Requests));
        Add(rows, "Notes read", Get(PlayStat.Notes) > 0, Get(PlayStat.Notes));
        Add(rows, "Districts visited", Get(PlayStat.Districts) > 0, Get(PlayStat.Districts));
        Add(rows, "Tunnels crossed", progress.Tunnels > 0, progress.Tunnels);
        Add(rows, "Hordes survived", Get(PlayStat.Hordes) > 0, Get(PlayStat.Hordes));
        Add(rows, "Raids repelled", progress.Raids > 0, progress.Raids);
        rows.Add(("Difficulty", difficulty));
        return rows;
    }

    /// <summary>Returns the rows of the record on the character page: the few counters that are above zero, with the play time after them, or nothing at the start of a game.</summary>
    public static IReadOnlyList<(string Label, string Value)> Record(IReadOnlyDictionary<PlayStat, int> stats, ProgressStats progress, double playSeconds)
    {
        string[] shown = ["Zombies put down", "Days survived", "Deaths", "Distance walked"];
        List<(string Label, string Value)> rows = Build(stats, progress, playSeconds, string.Empty).Where(r => shown.Contains(r.Label)).ToList();
        if (rows.Count > 0)
        {
            rows.Add(("Play time", ProgressRules.FormatTime(playSeconds)));
        }

        return rows;
    }

    private static void Add(List<(string, string)> rows, string label, bool shown, int value)
        => Add(rows, label, shown, value.ToString(System.Globalization.CultureInfo.InvariantCulture));

    private static void Add(List<(string, string)> rows, string label, bool shown, string value)
    {
        if (shown)
        {
            rows.Add((label, value));
        }
    }
}
