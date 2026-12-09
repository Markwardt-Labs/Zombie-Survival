namespace Markwardt.ZombieSurvival;

/// <summary>Which sort of person is talking, which picks the dialogue tree.</summary>
public enum DialogueKind
{
    /// <summary>A survivor waiting in a building to be recruited.</summary>
    Survivor,

    /// <summary>A specialist waiting in a building to be recruited.</summary>
    Specialist,

    /// <summary>The wandering trader.</summary>
    Trader,

    /// <summary>A recruited survivor at the base.</summary>
    Member,

    /// <summary>A recruited survivor travelling with a player.</summary>
    Party,

    /// <summary>The person of a special location.</summary>
    Place,

    /// <summary>A lone survivor or a scavenger party passing through a street.</summary>
    Stranger,
}

/// <summary>Who the player is talking to: everything the dialogue needs to know about the person that does not change during a talk.</summary>
public sealed record DialogueSpeaker
{
    /// <summary>The state key of the trader, who has no id of their own: every trader counts as the same acquaintance.</summary>
    public static readonly int TraderKey = -1;

    /// <summary>Gets the id talk counts and trust are kept under: the encounter or roster id, or <see cref="TraderKey"/>.</summary>
    public required int Id { get; init; }

    /// <summary>Gets the name the places this person told of are kept under. Trust is shared by every trader, but each named trader knows places of their own.</summary>
    public string Teller
        => Kind == DialogueKind.Trader ? $"trader.{Name}" : Id.ToString(System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>Gets which sort of person this is.</summary>
    public required DialogueKind Kind { get; init; }

    /// <summary>Gets the first name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets what they did before the outbreak.</summary>
    public SurvivorTrade Trade { get; init; }

    /// <summary>Gets the kind of specialist, or null.</summary>
    public Specialist? Specialist { get; init; }

    /// <summary>Gets the personality line, as shown in the People tab.</summary>
    public string Personality { get; init; } = string.Empty;

    /// <summary>Gets how they sound.</summary>
    public DialogueTone Tone { get; init; }

    /// <summary>Gets how they look, for the portrait.</summary>
    public SurvivorLook Look { get; init; } = new();

    /// <summary>Gets the special location of a place speaker, or null.</summary>
    public SpecialLocation? Place { get; init; }

    /// <summary>Gets the extra resident of a special location this speaker is, or null for the keeper and everyone else.</summary>
    public PlaceHand? Hand { get; init; }

    /// <summary>Gets the building they were found in, or minus one.</summary>
    public int Home { get; init; } = -1;

    /// <summary>Gets what they ask for before joining.</summary>
    public IReadOnlyList<SurvivorCost> Cost { get; init; } = [];

    /// <summary>Gets the short title shown under the name, such as Carpenter or Scientist.</summary>
    public string Title
        => Hand != null ? Hand.Title : Kind == DialogueKind.Place && Place != null ? Place.Character.Title : Kind == DialogueKind.Trader ? "Wandering trader" : Kind == DialogueKind.Stranger ? "Passing through" : Specialist is { } kind ? Capitalize(SpecialistCatalog.Noun(kind)) : Trade.ToString();

    /// <summary>Gets the lower case noun of their trade or specialty, such as carpenter.</summary>
    public string Noun
        => Hand != null ? Hand.Title.ToLowerInvariant() : Kind == DialogueKind.Place && Place != null ? Place.Noun : Kind == DialogueKind.Trader ? "trader" : Kind == DialogueKind.Stranger ? "traveler" : Specialist is { } kind ? SpecialistCatalog.Noun(kind) : Trade.ToString().ToLowerInvariant();

    /// <summary>Returns the name of the tree this speaker talks from, which is the key the catalog looks it up by.</summary>
    public string TreeKey
        => Kind switch
        {
            DialogueKind.Trader => "trader",
            DialogueKind.Stranger => "stranger",
            DialogueKind.Member => "member",
            DialogueKind.Party => "party",
            DialogueKind.Place => Hand?.TreeKey ?? Place?.TreeKey ?? "place",
            DialogueKind.Specialist => Specialist is { } kind ? $"specialist.{kind.ToString().ToLowerInvariant()}" : "specialist",
            _ => $"survivor.{Trade.ToString().ToLowerInvariant()}",
        };

    private static string Capitalize(string text)
        => text.Length == 0 ? text : char.ToUpperInvariant(text[0]) + text[1..];
}
