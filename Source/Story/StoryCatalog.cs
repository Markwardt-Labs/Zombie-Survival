namespace Markwardt.ZombieSurvival;

/// <summary>The radio story told by the voice of Harbor Watch, in the order the broadcasts are considered.</summary>
public static partial class StoryCatalog
{
    /// <summary>The name of the station and its tired operator.</summary>
    public static readonly string Station = "Harbor Watch";

    /// <summary>The name of the enemy survivor group.</summary>
    public static readonly string Enemy = "the Ashen";

    /// <summary>The name of the leader of the enemy survivors.</summary>
    public static readonly string EnemyLeader = "Warden Voss";

    private static readonly string pharmacist = "Dell, Downtown pharmacist";

    private static readonly string soldier = "Sgt. Reyes, Military Reserve";

    private static readonly string foreman = "Foreman Haskell, Industrial Zone";

    private static readonly string boatman = "Teague, Waterfront boatman";

    private static readonly string archivist = "Miss Finch, Old Town archivist";

    private static readonly string intercepted = "Warden Voss, intercepted";

    private static IReadOnlyList<StoryBeat>? all;

    /// <summary>Gets every broadcast, in the order they are considered when several are due at once.</summary>
    public static IReadOnlyList<StoryBeat> All => all ??= Build();

    /// <summary>Returns the broadcast with an id, or null.</summary>
    public static StoryBeat? Find(string id)
        => All.FirstOrDefault(b => b.Id == id);

    private static StoryBeat Beat(string id, string title, string speaker, Func<StorySnapshot, bool> when, params string[] lines)
        => new() { Id = id, Title = title, Speaker = speaker, When = when, Lines = lines };

    private static StoryBeat Urgent(string id, string title, string speaker, Func<StorySnapshot, bool> when, params string[] lines)
        => Beat(id, title, speaker, when, lines) with { Urgent = true };

    private static Func<StorySnapshot, bool> Source(SourceKind kind)
        => s => s.Sources.Contains(kind);

    private static Func<StorySnapshot, bool> Entered(District district)
        => s => s.Districts.Contains(district);
}
