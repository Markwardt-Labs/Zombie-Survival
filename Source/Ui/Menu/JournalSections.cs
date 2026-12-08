namespace Markwardt.ZombieSurvival;

/// <summary>The names of the journal pages as the side list shows them. They carry no counts: a page is listed once it has something, and its content says how much.</summary>
public static class JournalSections
{
    /// <summary>Returns the name of a journal page: 0 requests, 1 notes, 2 stats, 3 awards, 4 hints, 5 radio, 6 jobs, 7 pets.</summary>
    public static string Name(int section)
        => section switch
        {
            0 => "Requests",
            1 => "Notes",
            2 => "Stats",
            3 => "Awards",
            4 => "Hints",
            5 => "Radio",
            6 => "Jobs",
            _ => "Pets",
        };
}
