namespace Markwardt.ZombieSurvival;

/// <summary>Every dialogue tree of the game and the selector that picks the tree of a speaker. The trees are written in code with <see cref="DialogueBuilder"/> and built once.</summary>
public static class DialogueCatalog
{
    private static readonly Lazy<IReadOnlyDictionary<string, DialogueTree>> trees = new(Build);

    /// <summary>Gets every tree by key: a waiting survivor of each trade, a waiting specialist of each kind, the person of each special location, the trader, the recruited survivor at the base, the one in the party and a fallback of each tone.</summary>
    public static IReadOnlyDictionary<string, DialogueTree> All => trees.Value;

    /// <summary>Returns the tree a speaker talks from: the tree of their kind, or when there is none the fallback tree of their tone. A speaker always has one.</summary>
    public static DialogueTree For(DialogueSpeaker speaker)
        => All.GetValueOrDefault(speaker.TreeKey) ?? Fallback(speaker.Tone);

    /// <summary>Returns the fallback tree of a tone.</summary>
    public static DialogueTree Fallback(DialogueTone tone)
        => All[$"fallback.{tone.ToString().ToLowerInvariant()}"];

    private static Dictionary<string, DialogueTree> Build()
    {
        List<DialogueTree> built = [];
        foreach (SurvivorTrade trade in Enum.GetValues<SurvivorTrade>())
        {
            built.Add(DialogueModules.Survivor(trade));
        }

        foreach (Specialist kind in Enum.GetValues<Specialist>())
        {
            built.Add(DialogueModules.SpecialistTree(kind));
        }

        foreach (SpecialLocation location in SpecialCatalog.All)
        {
            built.Add(DialogueModules.Place(location));
        }

        foreach (PlaceHand hand in PlaceHands.All)
        {
            built.Add(DialogueModules.Hand(hand));
        }

        built.Add(DialogueModules.Trader());
        built.Add(DialogueModules.Stranger());
        built.Add(DialogueModules.Member());
        built.Add(DialogueModules.Party());
        foreach (DialogueTone tone in Enum.GetValues<DialogueTone>())
        {
            built.Add(DialogueModules.Fallback(tone));
        }

        return built.ToDictionary(t => t.Id);
    }
}
