namespace Markwardt.ZombieSurvival;

/// <summary>What a rumour points at, which tells how its place is named.</summary>
public enum RumorPlace
{
    /// <summary>A building, named with its street.</summary>
    Building,

    /// <summary>A district.</summary>
    District,

    /// <summary>A street.</summary>
    Street,
}

/// <summary>A piece of real information a person can tell: where something is in this world.</summary>
/// <param name="Key">The id, also the key of the place in <see cref="DialogueContext.Places"/>.</param>
/// <param name="Kind">What the place is.</param>
/// <param name="Entry">The journal text, with {place} and {label} for the place and an extra name.</param>
public sealed record Rumor(string Key, RumorPlace Kind, string Entry);

/// <summary>The rumours people can tell. Each has at most one place in a world at a time, a player hears each only once and one person knows only <see cref="PlacesPerPerson"/> places.</summary>
public static class RumorCatalog
{
    /// <summary>The most different places one person can tell of, over the whole game.</summary>
    public static readonly int PlacesPerPerson = 3;

    /// <summary>Gets every rumour.</summary>
    public static IReadOnlyList<Rumor> All { get; } =
    [
        new("survivor", RumorPlace.Building, "Someone is hiding in {place}."),
        new("loot", RumorPlace.Building, "{place} looks untouched. Nobody has searched it yet."),
        new("safehouse", RumorPlace.Building, "There is a safe bed in {place}, and a cache of supplies beside it."),
        new("hostile", RumorPlace.District, "The Ashen hold the {place}. Their camps are there."),
        new("trader", RumorPlace.Street, "A trader set up a stall on {place}."),
        new("source", RumorPlace.Building, "The {label} source is in {place}."),
        new("stash", RumorPlace.Building, "Somebody hid a stash behind the furniture of the ground floor of {place}."),
        new("dark", RumorPlace.Street, "Things wait in the dark of {place}. Take a light."),
        new("manor", RumorPlace.Building, "The big house at {place} was shut up when the street emptied. Whatever the family left is still inside."),
    ];

    /// <summary>The start of the key of a rumour about a special location.</summary>
    public static readonly string PlacePrefix = "place.";

    /// <summary>The label of a heard place that was only told about.</summary>
    public static readonly string Told = "told";

    /// <summary>The label of a heard place that was found: its person was seen.</summary>
    public static readonly string Seen = "seen";

    /// <summary>The label of a heard place whose person was talked to.</summary>
    public static readonly string Met = "met";

    /// <summary>Returns how far a place is known: told about is zero, found one and met two.</summary>
    public static int Rank(string label)
        => label == Met ? 2 : label == Seen ? 1 : 0;

    /// <summary>Returns the rumour with a key, or null. Every special location has one, which is not listed in <see cref="All"/>.</summary>
    public static Rumor? Find(string key)
        => All.FirstOrDefault(r => r.Key == key) ?? (IsPlace(key) ? new Rumor(key, RumorPlace.Building, "{place}") : null);

    /// <summary>Returns whether a key is the rumour of a special location.</summary>
    public static bool IsPlace(string key)
        => key.StartsWith(PlacePrefix, StringComparison.Ordinal) && SpecialCatalog.Find(key[PlacePrefix.Length..]) != null;

    /// <summary>Returns the name of the place a rumour points at, the same for two rumours about one place, as counted against what a person knows.</summary>
    public static string PlaceKey(string rumor, int place)
        => $"{Find(rumor)?.Kind ?? RumorPlace.Building}:{place}";

    /// <summary>Returns the journal text of a heard rumour given the name of its place.</summary>
    public static string Entry(HeardRumor heard, string place)
    {
        if (IsPlace(heard.Key))
        {
            SpecialLocation location = SpecialCatalog.Find(heard.Key[PlacePrefix.Length..])!;
            string noun = SocialVisualRules.AskedFor(location.Noun);
            return heard.Label == Met ? $"Met {location.Character.Name} at {location.Name}, in {place}." : heard.Label == Seen ? $"Found {location.Name}, {noun}, in {place}." : $"Word is that {location.Name}, {noun}, is in {place}.";
        }

        return Find(heard.Key) is { } rumor ? rumor.Entry.Replace("{place}", place, StringComparison.Ordinal).Replace("{label}", heard.Label, StringComparison.Ordinal) : string.Empty;
    }
}

/// <summary>A rumour a player heard: which one, the place it named and an extra name such as the source.</summary>
public sealed record HeardRumor
{
    /// <summary>Gets the key of the rumour.</summary>
    public string Key { get; init; } = string.Empty;

    /// <summary>Gets the building, district number or street zone the rumour named.</summary>
    public int Place { get; init; } = -1;

    /// <summary>Gets an extra name, such as the name of a source.</summary>
    public string Label { get; init; } = string.Empty;
}

/// <summary>The rumours a player has heard, in the order they were heard, each once.</summary>
public sealed class RumorBook
{
    private readonly List<HeardRumor> heard = [];

    /// <summary>Gets what was heard.</summary>
    public IReadOnlyList<HeardRumor> Heard => heard;

    /// <summary>Gets the keys of what was heard.</summary>
    public IReadOnlySet<string> Keys => heard.Select(h => h.Key).ToHashSet();

    /// <summary>Returns whether a rumour was heard.</summary>
    public bool Has(string key)
        => heard.Any(h => h.Key == key);

    /// <summary>Changes the label of a heard rumour, such as a place that was told about and is now met. Returns false when it was not heard or already has the label.</summary>
    public bool Relabel(string key, string label)
    {
        int index = heard.FindIndex(h => h.Key == key);
        if (index < 0 || heard[index].Label == label)
        {
            return false;
        }

        heard[index] = heard[index] with { Label = label };
        return true;
    }

    /// <summary>Remembers a rumour. Returns false when it is not a rumour or was heard before.</summary>
    public bool Add(string key, int place, string label = "")
    {
        if (RumorCatalog.Find(key) == null || Has(key))
        {
            return false;
        }

        heard.Add(new HeardRumor { Key = key, Place = place, Label = label });
        return true;
    }

    /// <summary>Returns the saved form.</summary>
    public List<HeardRumor> ToData()
        => heard.ToList();

    /// <summary>Replaces what was heard with a saved list; unknown and repeated entries are dropped.</summary>
    public void Load(IEnumerable<HeardRumor>? data)
    {
        heard.Clear();
        foreach (HeardRumor entry in data ?? [])
        {
            Add(entry.Key, entry.Place, entry.Label);
        }
    }
}
