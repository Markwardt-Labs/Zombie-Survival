namespace Markwardt.ZombieSurvival;

/// <summary>Chooses which letters of a painted sign are lost to ruin. A ruined sign still has to say what the building is, since the name is how a player finds a place: the first two and last two letters of every word and every apostrophe or sign stay, no two lost letters touch, only a small share of the letters goes, and vowels go first (a name keeps its consonant skeleton, so "ST T ON H LTH" still reads).</summary>
internal static class SignDamage
{
    /// <summary>Returns the indices of the letters of a name that are missing at a ruin level: none below 2, about one in eight at 2 and one in five at 3 or more.</summary>
    public static IReadOnlySet<int> Dropped(string text, int level, int seed)
    {
        HashSet<int> dropped = [];
        int budget = level >= 3 ? text.Length / 5 : level == 2 ? text.Length / 8 : 0;
        if (budget == 0)
        {
            return dropped;
        }

        List<int> candidates = [];
        for (int i = 2; i <= text.Length - 3; i++)
        {
            if (char.IsLetterOrDigit(text[i]) && text[i - 1] != ' ' && text[i + 1] != ' ' && text[i - 2] != ' ' && text[i + 2] != ' ')
            {
                candidates.Add(i);
            }
        }

        foreach (int i in candidates.OrderBy(i => (FacadeCanvas.Hash(i, 11, seed) % 1000) / (IsVowel(text[i]) ? 3 : 1)))
        {
            if (dropped.Count < budget && !dropped.Contains(i - 1) && !dropped.Contains(i + 1))
            {
                dropped.Add(i);
            }
        }

        return dropped;
    }

    private static bool IsVowel(char letter)
        => "aeiouAEIOU".Contains(letter, StringComparison.Ordinal);

    /// <summary>Returns the skip rule <see cref="PixelFont.DrawFit"/> takes for a name, or null when no letter is lost.</summary>
    public static Func<int, bool>? Skip(string text, int level, int seed)
    {
        IReadOnlySet<int> dropped = Dropped(text, level, seed);
        return dropped.Count == 0 ? null : dropped.Contains;
    }
}
