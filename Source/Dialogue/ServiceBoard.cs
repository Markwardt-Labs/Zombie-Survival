namespace Markwardt.ZombieSurvival;

/// <summary>Which panel a menu-like part of a conversation opens.</summary>
public enum PanelKind
{
    /// <summary>Goods for payment: a counter of deals.</summary>
    Shop,

    /// <summary>Work on what the player carries: mods, repairs and mending.</summary>
    Craft,

    /// <summary>Care, rest, lessons, intel and the other things a person does for a price or a day's turn.</summary>
    Services,
}

/// <summary>Some items of one kind, as a cost or a gain of a row.</summary>
/// <param name="Item">The item id.</param>
/// <param name="Count">How many.</param>
public sealed record ItemAmount(string Item, int Count)
{
    /// <summary>Returns the amount as text such as "2 Water Bottles".</summary>
    public string Describe()
        => new TradeStack(Item, Count).Describe();
}

/// <summary>One row of a panel: a choice of a node with what it costs, what it gives and whether it can be taken now.</summary>
public sealed record ServiceEntry
{
    /// <summary>Gets the position among every entry of the board.</summary>
    public required int Index { get; init; }

    /// <summary>Gets the position of the section the entry belongs to.</summary>
    public required int Section { get; init; }

    /// <summary>Gets the words of the choice, without the cost in brackets.</summary>
    public required string Title { get; init; }

    /// <summary>Gets what the entry does apart from the items: a line such as "Mends every worn piece of armor".</summary>
    public string Detail { get; init; } = string.Empty;

    /// <summary>Gets the items taken from the bag.</summary>
    public IReadOnlyList<ItemAmount> Costs { get; init; } = [];

    /// <summary>Gets the items handed over.</summary>
    public IReadOnlyList<ItemAmount> Gains { get; init; } = [];

    /// <summary>Gets the first effect that is not about items, which picks the icon of the row.</summary>
    public DialogueEffectKind? Effect { get; init; }

    /// <summary>Gets the service the daily uses are counted under, or empty.</summary>
    public string UseKey { get; init; } = string.Empty;

    /// <summary>Gets how many times a day it can be used, or zero when it is not limited.</summary>
    public int PerDay { get; init; }

    /// <summary>Gets how many times it was used today.</summary>
    public int Used { get; init; }

    /// <summary>Gets whether the entry can be taken now.</summary>
    public bool Enabled { get; init; }

    /// <summary>Gets why it cannot, or null.</summary>
    public string? Reason { get; init; }

    /// <summary>Gets the node whose line the speaker answers with after the entry was taken, or null.</summary>
    public string? Next { get; init; }

    /// <summary>Gets how many uses are left today, or minus one when the entry is not limited.</summary>
    public int Left => PerDay <= 0 ? -1 : Math.Max(0, PerDay - Used);
}

/// <summary>A group of rows under one title with the line the speaker says about it.</summary>
/// <param name="Node">The id of the node of the tree.</param>
/// <param name="Title">A short title such as Mods or Repairs.</param>
/// <param name="Quote">What the speaker says about it now.</param>
/// <param name="Entries">The rows that are listed.</param>
public sealed record ServiceSection(string Node, string Title, string Quote, IReadOnlyList<ServiceEntry> Entries);

/// <summary>The rows of a shop, craft or services panel: the action choices of some nodes of a dialogue tree, read as data. Taking a row runs the very effects of the choice, so the panel never has a rule or a path of its own.</summary>
public sealed class ServiceBoard
{
    private static readonly HashSet<DialogueEffectKind> actions =
    [
        DialogueEffectKind.Give, DialogueEffectKind.Take, DialogueEffectKind.Swap, DialogueEffectKind.Xp, DialogueEffectKind.Heal, DialogueEffectKind.Reputation, DialogueEffectKind.Reveal, DialogueEffectKind.Hint,
        DialogueEffectKind.Use, DialogueEffectKind.Cure, DialogueEffectKind.Repair, DialogueEffectKind.Mend, DialogueEffectKind.Mod, DialogueEffectKind.Rest, DialogueEffectKind.Buff, DialogueEffectKind.Wager, DialogueEffectKind.Care,
    ];

    private static readonly Dictionary<string, string> titles = new()
    {
        ["svc.stock"] = "For sale",
        ["svc.sell"] = "Buying",
        ["svc.odd"] = "Swaps",
        ["svc.mod"] = "Mods",
        ["svc.repair"] = "Repairs",
        ["svc.mend"] = "Mending",
        ["svc.heal"] = "Treatment",
        ["svc.cure"] = "Cure",
        ["svc.rest"] = "Rest",
        ["svc.bless"] = "Blessing",
        ["svc.dice"] = "Dice",
        ["svc.train"] = "Training",
        ["svc.study"] = "Lessons",
        ["svc.books"] = "Books",
        ["svc.intel"] = "Intel",
        ["svc.charts"] = "Charts",
        ["svc.care"] = "Care",
        ["svc.cook"] = "Kitchen",
        ["svc.report"] = "Report",
        ["svc.ration"] = "Rations",
        ["svc.cup"] = "A cup",
        ["svc.sit"] = "By the lamp",
        ["svc.honey"] = "Honey",
        ["svc.sole"] = "Resoling",
        ["svc.bowl"] = "Porridge",
        ["svc.small"] = "Today",
    };

    private readonly DialogueTree tree;

    private readonly IReadOnlyList<string> nodes;

    private readonly Dictionary<int, DialogueChoice> visible = [];

    private DialogueContext context;

    private List<ServiceSection> sections = [];

    private string idle = string.Empty;

    /// <summary>Creates the board of a panel from the nodes it lists and the state of the world.</summary>
    public ServiceBoard(DialogueTree tree, PanelKind kind, IReadOnlyList<string> nodes, DialogueContext context)
    {
        this.tree = tree;
        this.nodes = nodes;
        this.context = context;
        Kind = kind;
        Rebuild();
    }

    /// <summary>Gets what the panel is for.</summary>
    public PanelKind Kind { get; }

    /// <summary>Gets the sections that have rows now.</summary>
    public IReadOnlyList<ServiceSection> Sections => sections;

    /// <summary>Gets every row of every section in order.</summary>
    public IReadOnlyList<ServiceEntry> Entries { get; private set; } = [];

    /// <summary>Gets the state the board was last built from.</summary>
    public DialogueContext Context => context;

    /// <summary>Gets what the speaker says first: the line of the first section.</summary>
    public string Quote => sections.Count > 0 ? sections[0].Quote : idle;

    /// <summary>Works the rows out again after the world changed.</summary>
    public void Refresh(DialogueContext fresh)
    {
        context = fresh;
        Rebuild();
    }

    /// <summary>Returns the effects to run for a row: those of the choice and then those of the node the speaker answers from. A bad index and a row that cannot be taken return none.</summary>
    public IReadOnlyList<DialogueEffect> Take(int index)
    {
        if (index < 0 || index >= Entries.Count || !Entries[index].Enabled || ChoiceOf(Entries[index]) is not { } choice)
        {
            return [];
        }

        List<DialogueEffect> effects = [.. choice.Effects];
        if (Entries[index].Next is { } next && tree.Find(next) is { } node)
        {
            effects.AddRange(node.Enter);
        }

        return effects;
    }

    /// <summary>Returns what the speaker says at a node of the tree now, such as the answer after a row was taken, or empty.</summary>
    public string Say(string nodeId)
        => tree.Find(nodeId) is { } node ? Say(node) : string.Empty;

    /// <summary>Returns whether a node of a tree lists rows for a panel, and which: a node whose choices are all deals (take and give) is a shop, one that works on the held weapon or the worn armor is a craft bench, and any other node with choices that change something is a services list. Nodes of plain talk return null.</summary>
    public static PanelKind? KindOf(DialogueNode node)
    {
        List<DialogueChoice> work = [.. node.Choices.Where(IsAction)];
        if (work.Count == 0)
        {
            return null;
        }

        if (work.Any(c => c.Effects.Any(e => e.Kind is DialogueEffectKind.Mod or DialogueEffectKind.Repair or DialogueEffectKind.Mend)))
        {
            return PanelKind.Craft;
        }

        bool deals = work.All(c => c.Effects.Any(e => e.Kind is DialogueEffectKind.Take or DialogueEffectKind.Swap) && c.Effects.Any(e => e.Kind is DialogueEffectKind.Give or DialogueEffectKind.Swap) && c.Effects.All(e => e.Kind is DialogueEffectKind.Use or DialogueEffectKind.Take or DialogueEffectKind.Give or DialogueEffectKind.Swap));
        return deals ? PanelKind.Shop : PanelKind.Services;
    }

    /// <summary>Returns the short title of a section by the id of its node.</summary>
    public static string TitleOf(string node)
        => titles.TryGetValue(node, out string? title) ? title : node.Contains('.', StringComparison.Ordinal) ? Capital(node[(node.LastIndexOf('.') + 1)..]) : Capital(node);

    /// <summary>Returns what a choice takes from the bag: the items of its take effects, the stake of a wager and the parts of a mod.</summary>
    public static List<ItemAmount> CostsOf(IEnumerable<DialogueEffect> effects)
    {
        List<ItemAmount> costs = [];
        foreach (DialogueEffect effect in effects)
        {
            switch (effect.Kind)
            {
                case DialogueEffectKind.Take or DialogueEffectKind.Swap or DialogueEffectKind.Wager:
                    Add(costs, effect.Arg, effect.Amount);
                    break;
                case DialogueEffectKind.Mod when ModRules.Find(effect.Arg) is { } mod:
                    foreach (KeyValuePair<string, int> part in mod.Cost)
                    {
                        Add(costs, part.Key, part.Value);
                    }

                    break;
            }
        }

        return costs;
    }

    /// <summary>Returns what a choice hands over: the items of its give effects and the give side of a swap.</summary>
    public static List<ItemAmount> GainsOf(IEnumerable<DialogueEffect> effects)
    {
        List<ItemAmount> gains = [];
        foreach (DialogueEffect effect in effects)
        {
            if (effect.Kind == DialogueEffectKind.Give)
            {
                Add(gains, effect.Arg, effect.Amount);
            }
            else if (effect.Kind == DialogueEffectKind.Swap)
            {
                Add(gains, effect.Arg2, effect.Amount2);
            }
        }

        return gains;
    }

    /// <summary>Returns a line about what an effect does apart from moving items, or null for the effects that only move items.</summary>
    public static string? Describe(DialogueEffect effect)
        => effect.Kind switch
        {
            DialogueEffectKind.Heal => effect.Amount >= 100 ? "Heals you fully" : $"Heals {effect.Amount}",
            DialogueEffectKind.Cure => "Cures the sickness",
            DialogueEffectKind.Repair => $"Repairs {effect.Amount} percent of the held weapon",
            DialogueEffectKind.Mend => $"Mends {effect.Amount} percent of the worn armor",
            DialogueEffectKind.Mod => ModRules.Find(effect.Arg)?.Description,
            DialogueEffectKind.Rest => "Restores health and stamina",
            DialogueEffectKind.Buff => Enum.TryParse(effect.Arg, out PlaceBuffKind kind) && kind == PlaceBuffKind.Hearty ? "Stamina comes back faster for a few minutes" : "A steadier body for a few minutes",
            DialogueEffectKind.Wager => "Win and the stake comes back doubled",
            DialogueEffectKind.Care => "Heals and feeds your dog",
            DialogueEffectKind.Xp when Enum.TryParse(effect.Arg, out SkillKind skill) => $"{effect.Amount} experience in {SkillRules.Name(skill).ToLowerInvariant()}",
            DialogueEffectKind.Reveal => "Adds a note to the journal",
            DialogueEffectKind.Hint => "Adds a hint to the journal",
            DialogueEffectKind.Reputation => "Raises your name with the district",
            _ => null,
        };

    // A choice that changes the trust of the speaker is a gift or a favour in the talk, not a service.
    private static bool IsAction(DialogueChoice choice)
        => choice.Effects.Any(e => actions.Contains(e.Kind)) && choice.Effects.All(e => e.Kind != DialogueEffectKind.Trust);

    private static void Add(List<ItemAmount> list, string item, int count)
    {
        if (item.Length == 0 || count <= 0)
        {
            return;
        }

        int at = list.FindIndex(a => a.Item == item);
        if (at >= 0)
        {
            list[at] = list[at] with { Count = list[at].Count + count };
        }
        else
        {
            list.Add(new ItemAmount(item, count));
        }
    }

    private static string Capital(string text)
        => text.Length == 0 ? text : char.ToUpperInvariant(text[0]) + text[1..];

    private static string TrimCost(string text)
    {
        int open = text.LastIndexOf(" (", StringComparison.Ordinal);
        return open > 0 && text.EndsWith(')') ? text[..open] : text;
    }

    private string Say(DialogueNode node)
    {
        int variation = DialogueText.Mix(context.Seed, context.Speaker.Id, context.Visits);
        DialogueLine? line = DialogueText.Pick(node.Lines, context, DialogueText.Mix(variation, DialogueText.Hash(node.Id)));
        return line == null ? string.Empty : DialogueText.Fill(line.Text, context);
    }

    private DialogueChoice? ChoiceOf(ServiceEntry entry)
        => visible.TryGetValue(entry.Index, out DialogueChoice? choice) ? choice : null;

    private void Rebuild()
    {
        sections = [];
        visible.Clear();
        List<ServiceEntry> all = [];
        foreach (string id in nodes)
        {
            if (tree.Find(id) is not { } node)
            {
                continue;
            }

            List<ServiceEntry> entries = [];
            foreach (DialogueChoice choice in node.Choices.Where(IsAction))
            {
                if (choice.When != null && !choice.When(context))
                {
                    continue;
                }

                bool open = choice.Needs == null || choice.Needs(context);
                if (!open && choice.Known != null && !choice.Known(context))
                {
                    continue;
                }

                ServiceEntry entry = Entry(choice, all.Count, sections.Count, open);
                entries.Add(entry);
                all.Add(entry);
                visible[entry.Index] = choice;
            }

            if (entries.Count > 0)
            {
                sections.Add(new ServiceSection(id, TitleOf(id), Say(node), entries));
            }
        }

        Entries = all;
        // With nothing to list, the speaker still says why, such as asking for the weapon to be held.
        idle = all.Count == 0 && nodes.Count > 0 && tree.Find(nodes[0]) is { } first ? Say(first) : string.Empty;
    }

    private ServiceEntry Entry(DialogueChoice choice, int index, int section, bool open)
    {
        List<ItemAmount> costs = CostsOf(choice.Effects);
        List<ItemAmount> gains = GainsOf(choice.Effects);
        string? use = choice.Effects.FirstOrDefault(e => e.Kind == DialogueEffectKind.Use)?.Arg;
        Limit? limit = Req.LimitOf(choice.Needs);
        string key = use ?? limit?.Service ?? string.Empty;
        string detail = string.Join(". ", choice.Effects.Select(Describe).Where(d => d != null));
        DialogueEffectKind? effect = choice.Effects.Select(e => e.Kind).Where(k => k is not (DialogueEffectKind.Use or DialogueEffectKind.Take or DialogueEffectKind.Give or DialogueEffectKind.Swap)).Select(k => (DialogueEffectKind?)k).FirstOrDefault();
        string text = DialogueText.Fill(choice.Text, context);
        return new ServiceEntry
        {
            Index = index,
            Section = section,
            Title = costs.Count > 0 ? TrimCost(text) : text,
            Detail = detail,
            Costs = costs,
            Gains = gains,
            Effect = effect,
            UseKey = key,
            PerDay = limit?.PerDay ?? 0,
            Used = key.Length > 0 ? context.UsedToday(key) : 0,
            Enabled = open,
            Reason = open ? null : choice.Why == null ? "Not now" : DialogueText.Fill(choice.Why, context),
            Next = choice.Next,
        };
    }
}
