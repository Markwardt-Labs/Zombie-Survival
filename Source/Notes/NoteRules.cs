namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of reading notes.</summary>
public static class NoteRules
{
    /// <summary>Picks the building a map note points at from the buildings that hold a survivor, the same one on every machine for a seed and a note. Returns minus one when there is none.</summary>
    public static int MapTarget(int seed, int note, IReadOnlyList<int> candidates)
        => candidates.Count == 0 ? -1 : candidates.Order().ToList()[SeededRandom.From(seed, 7700, note).Int(0, candidates.Count)];

    /// <summary>Returns the line shown when a map note is read.</summary>
    public static string MapBanner(string building, string street)
        => $"The note mentions a survivor hiding in {building} on {street}";
}
