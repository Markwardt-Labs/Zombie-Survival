namespace Markwardt.ZombieSurvival;

/// <summary>One choice as shown to the player: its words, whether it can be taken and why not.</summary>
/// <param name="Text">The words with the variables filled in.</param>
/// <param name="Enabled">Whether the choice can be taken.</param>
/// <param name="Reason">The short reason shown beside a dimmed choice, or null.</param>
/// <param name="Costs">What taking the choice takes from the bag, to show as items.</param>
public sealed record DialogueOption(string Text, bool Enabled, string? Reason, IReadOnlyList<ItemAmount>? Costs = null)
{
    /// <summary>Gets what the choice takes from the bag, empty when it takes nothing.</summary>
    public IReadOnlyList<ItemAmount> Price { get; } = Costs ?? [];

    /// <summary>Gets the words to show: the text without the cost in brackets when the cost is shown as items.</summary>
    public string Display
    {
        get
        {
            int open = Text.LastIndexOf(" (", StringComparison.Ordinal);
            return Price.Count > 0 && open > 0 && Text.EndsWith(')') ? Text[..open] : Text;
        }
    }
}

/// <summary>A running conversation: the tree, the node the talk is at, what is said there and which choices are shown. It has no engine state; the game feeds it a context and runs the effects it returns.</summary>
public sealed class DialogueSession
{
    private readonly List<DialogueChoice> visible = [];

    private DialogueContext context;

    private (DialogueNode Node, DialogueLine? Line)? said;

    /// <summary>Starts a conversation at the first node of a tree.</summary>
    public DialogueSession(DialogueTree tree, DialogueContext context)
    {
        Tree = tree;
        this.context = context;
        Variation = DialogueText.Mix(context.Seed, context.Speaker.Id, context.Visits);
        Node = tree.Start;
        Rebuild();
    }

    /// <summary>Gets the tree.</summary>
    public DialogueTree Tree { get; }

    /// <summary>Gets the node the talk is at.</summary>
    public DialogueNode Node { get; private set; }

    /// <summary>Gets the number that picks among alternative lines; it is fixed for the whole talk.</summary>
    public int Variation { get; }

    /// <summary>Gets how much the speaker trusts the players now, from 0 to <see cref="DialogueState.MaxTrust"/>.</summary>
    public int Trust => context.Trust;

    /// <summary>Gets how many times the players talked to the speaker before this talk.</summary>
    public int Visits => context.Visits;

    /// <summary>Returns how many of an item the player holds, for the costs shown beside choices.</summary>
    public int Count(string item)
        => context.Count(item);

    /// <summary>Gets what the speaker says at the node.</summary>
    public string Text { get; private set; } = string.Empty;

    /// <summary>Gets the places the words name, as <see cref="RumorCatalog.PlaceKey"/> names them, which count against what the speaker knows.</summary>
    public IReadOnlyList<string> Naming { get; private set; } = [];

    /// <summary>Gets all the choices shown at the node.</summary>
    public IReadOnlyList<DialogueOption> Options { get; private set; } = [];

    /// <summary>Gets whether the talk is over.</summary>
    public bool Ended { get; private set; }

    /// <summary>Gets the effects of reaching the first node, which the caller runs once.</summary>
    public IReadOnlyList<DialogueEffect> Begin()
        => Node.Enter;

    /// <summary>Replaces the context after effects changed the world, keeping the node, and works out the text and choices again.</summary>
    public void Refresh(DialogueContext fresh)
    {
        context = fresh;
        Rebuild();
    }

    /// <summary>Takes the choice at an index of <see cref="Options"/>. Returns the effects to run: those of the choice and then those of the node it leads to. A dimmed choice and a bad index return none.</summary>
    public IReadOnlyList<DialogueEffect> Choose(int index)
    {
        if (Ended || index < 0 || index >= Options.Count || !Options[index].Enabled)
        {
            return [];
        }

        DialogueChoice choice = visible[index];
        List<DialogueEffect> effects = [.. choice.Effects];
        if (choice.Next == null)
        {
            Ended = true;
            Options = [];
            return effects;
        }

        Node = Tree.Find(choice.Next) ?? Node;
        effects.AddRange(Node.Enter);
        Rebuild();
        return effects;
    }

    /// <summary>Ends the talk, as when the player leaves or is interrupted.</summary>
    public void End()
    {
        Ended = true;
        Options = [];
    }

    private void Rebuild()
    {
        DialogueLine? line = DialogueText.Pick(Node.Lines, context, DialogueText.Mix(Variation, DialogueText.Hash(Node.Id)));
        // Words once said stay: what the speaker told changes what a place variable stands for next.
        if (said != (Node, line))
        {
            said = (Node, line);
            Text = line == null ? string.Empty : DialogueText.Fill(line.Text, context);
            Naming = line == null ? [] : DialogueText.PlacesNamed(line.Text, context);
        }

        visible.Clear();
        foreach (DialogueChoice choice in Node.Choices)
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

            visible.Add(choice);
        }

        List<DialogueOption> options = [];
        foreach (DialogueChoice choice in visible)
        {
            bool open = choice.Needs == null || choice.Needs(context);
            options.Add(new DialogueOption(DialogueText.Fill(choice.Text, context), open, open || choice.Why == null ? null : DialogueText.Fill(choice.Why, context), ServiceBoard.CostsOf(choice.Effects.Where(e => e.Kind is DialogueEffectKind.Take or DialogueEffectKind.Swap))));
        }

        Options = options;
    }
}
