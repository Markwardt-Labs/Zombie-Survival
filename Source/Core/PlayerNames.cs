namespace Markwardt.ZombieSurvival;

/// <summary>Pure rules of player names. A game keeps each player's profile under their name, so no two players in it may share one.</summary>
public static class PlayerNames
{
    /// <summary>Returns the name when nobody playing has it, else the name with the first free number after it.</summary>
    public static string Unique(string name, IEnumerable<string> taken)
    {
        HashSet<string> used = [.. taken];
        string unique = name;
        for (int number = 2; used.Contains(unique); number++)
        {
            unique = $"{name} {number}";
        }

        return unique;
    }
}
