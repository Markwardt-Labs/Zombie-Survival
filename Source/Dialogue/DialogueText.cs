namespace Markwardt.ZombieSurvival;

/// <summary>Fills the variables of dialogue text and picks among lines, the same way for the same inputs.</summary>
public static partial class DialogueText
{
    /// <summary>The variables lines may use. Those written <c>place.x</c>, <c>district.x</c> and <c>label.x</c> belong to a rumour of the same key.</summary>
    public static readonly IReadOnlySet<string> Known = new HashSet<string>
    {
        "interact", "name", "trade", "title", "player", "time", "day", "district", "place", "item", "cost", "base", "request", "sells", "buys", "street", "role",
        "place.survivor", "place.loot", "place.safehouse", "district.hostile", "street.trader", "place.source", "place.stash", "street.dark", "place.manor", "label.source", "label.special", "district.special", "weapon",
        "story.past", "story.work", "story.memory", "story.ask", "story.thanks", "story.after", "story.want", "story.thing",
    };

    [GeneratedRegex(@"\{([a-z.]+)\}")]
    private static partial Regex Variable();

    [GeneratedRegex(@"\{(?:place|street|district|label)\.([a-z]+)\}")]
    private static partial Regex PlaceVariable();

    /// <summary>Returns the names of the variables a text uses.</summary>
    public static IEnumerable<string> Used(string text)
        => Variable().Matches(text).Select(m => m.Groups[1].Value);

    /// <summary>Replaces every variable of a text. The speaker and the time of day are known to every context; the rest come from <see cref="DialogueContext.Vars"/>. A variable with no value becomes empty. A name that starts with "The" drops it after "the" or "this".</summary>
    public static string Fill(string text, DialogueContext context)
        => text.Contains('{', StringComparison.Ordinal) ? Variable().Replace(text, m => After(text, m.Index, Value(m.Groups[1].Value, context))) : text;

    // "this The Big Pony" reads wrong: the article already there stands for the one in the name.
    private static string After(string text, int index, string value)
    {
        ReadOnlySpan<char> before = text.AsSpan(0, index);
        bool article = before.EndsWith("the ", StringComparison.OrdinalIgnoreCase) || before.EndsWith("this ", StringComparison.OrdinalIgnoreCase);
        return article && value.StartsWith("The ", StringComparison.Ordinal) ? value[4..] : value;
    }

    /// <summary>Returns the places a text names to a speaker's listener, from its variables such as {place.loot}, as <see cref="RumorCatalog.PlaceKey"/> names them.</summary>
    public static IReadOnlyList<string> PlacesNamed(string text, DialogueContext context)
        => [.. PlaceVariable().Matches(text).Select(m => m.Groups[1].Value).Where(context.Places.ContainsKey).Select(r => RumorCatalog.PlaceKey(r, context.Places[r])).Distinct()];

    /// <summary>Returns the name of the part of the day: morning, afternoon, evening or night.</summary>
    public static string TimeOfDay(float hour)
        => hour switch
        {
            >= 5f and < 12f => "morning",
            >= 12f and < 17.5f => "afternoon",
            >= 17.5f and < 21f => "evening",
            _ => "night",
        };

    /// <summary>Picks one of the lines that may be said now: the highest priority among the conditional lines that hold, or else one of the unconditional lines. The same seed gives the same line. Returns null when there is none.</summary>
    public static DialogueLine? Pick(IReadOnlyList<DialogueLine> lines, DialogueContext context, int seed)
    {
        List<DialogueLine> matching = lines.Where(l => l.When != null && l.When(context)).ToList();
        if (matching.Count > 0)
        {
            int top = matching.Max(l => l.Priority);
            matching = matching.Where(l => l.Priority == top).ToList();
        }
        else
        {
            matching = lines.Where(l => l.When == null).ToList();
        }

        return matching.Count == 0 ? null : matching[(int)((uint)Mix(seed) % (uint)matching.Count)];
    }

    /// <summary>Mixes numbers into one well spread number.</summary>
    public static int Mix(params int[] values)
    {
        uint x = 2166136261;
        foreach (int value in values)
        {
            x ^= (uint)value;
            x *= 16777619;
            x ^= x >> 15;
            x *= 0x2c1b3c6d;
            x ^= x >> 12;
        }

        return (int)x;
    }

    /// <summary>Returns the hash of text, the same every run.</summary>
    public static int Hash(string text)
    {
        uint x = 2166136261;
        foreach (char c in text)
        {
            x = (x ^ c) * 16777619;
        }

        return (int)x;
    }

    private static string Value(string name, DialogueContext context)
        => name switch
        {
            "story.past" => context.Story?.Past ?? string.Empty,
            "story.work" => context.Story?.Work ?? string.Empty,
            "story.memory" => context.Story?.Memory ?? string.Empty,
            "story.ask" => context.Story?.Ask ?? string.Empty,
            "story.thanks" => context.Story?.Thanks ?? string.Empty,
            "story.after" => context.Story?.After ?? string.Empty,
            "story.thing" => context.Story?.Name ?? string.Empty,
            "story.want" => context.Story is { } story ? SurvivorCost.Describe([new SurvivorCost(story.Want, story.WantCount)]) : string.Empty,
            "interact" => KeyBindings.Label(GameInput.Interact),
            "name" => context.Speaker.Name,
            "trade" => context.Speaker.Noun,
            "title" => context.Speaker.Title,
            "time" => TimeOfDay(context.Hour),
            "day" => context.Day.ToString(System.Globalization.CultureInfo.InvariantCulture),
            "cost" when !context.Vars.ContainsKey("cost") => SurvivorCost.Describe(context.Speaker.Cost),
            "item" when !context.Vars.ContainsKey("item") => context.Speaker.Cost.FirstOrDefault()?.Item ?? string.Empty,
            _ => context.Vars.GetValueOrDefault(name) ?? string.Empty,
        };
}
