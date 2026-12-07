namespace Markwardt.ZombieSurvival;

/// <summary>One radio broadcast of the story: who speaks, what they say and what has to be true for it to go out.</summary>
public sealed record StoryBeat
{
    /// <summary>Gets the id that is saved and sent over the network.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the short title shown in the Radio tab of the journal.</summary>
    public required string Title { get; init; }

    /// <summary>Gets who is speaking, as shown at the top of the subtitles.</summary>
    public required string Speaker { get; init; }

    /// <summary>Gets the lines, two to five, each shown a little after the one before.</summary>
    public required IReadOnlyList<string> Lines { get; init; }

    /// <summary>Gets the condition that makes the broadcast due.</summary>
    public required Func<StorySnapshot, bool> When { get; init; }

    /// <summary>Gets whether the broadcast goes out at once instead of waiting for the gap since the last one.</summary>
    public bool Urgent { get; init; }
}
