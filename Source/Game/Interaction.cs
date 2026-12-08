namespace Markwardt.ZombieSurvival;

/// <summary>Something the local player can do where they stand. It is shown as an action marker over <see cref="Anchor"/>; the prompt text is its meaning for tests and for the action labels option.</summary>
public sealed record Interaction
{
    /// <summary>Gets the words of the action, starting with the default key such as "E  Open door" when a key does it.</summary>
    public required string Prompt { get; init; }

    public required Action Primary { get; init; }

    /// <summary>Gets the icon of the main action.</summary>
    public required ActionIcon Icon { get; init; }

    /// <summary>Gets where the marker hovers: the foot and height of the target.</summary>
    public required ActionAnchor Anchor { get; init; }

    /// <summary>Gets the words of the other actions, each starting with its key and separated by four spaces.</summary>
    public string? SecondaryPrompt { get; init; }

    public Action? Secondary { get; init; }

    /// <summary>Gets the icon of the second action key.</summary>
    public ActionIcon SecondaryIcon { get; init; }

    /// <summary>Gets the action of the open door key, which opens a shut door or closes an open one without going through it.</summary>
    public Action? Toggle { get; init; }

    /// <summary>Gets the action of the brace key, which starts pushing furniture against a door.</summary>
    public Action? Brace { get; init; }

    /// <summary>Gets the action of the remove key, which takes a barricade off a door.</summary>
    public Action? Remove { get; init; }

    /// <summary>Gets whether the interaction only says why <see cref="Icon"/> cannot be done, which the marker shows with a crossed circle and no key.</summary>
    public bool IsRefused { get; init; }

    /// <summary>Makes an interaction that does nothing: the marker only says why the action cannot be done.</summary>
    public static Interaction Refused(string reason, ActionIcon intended, ActionAnchor anchor)
        => new() { Prompt = reason, Primary = static () => { }, Icon = intended, Anchor = anchor, IsRefused = true };
}
