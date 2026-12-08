namespace Markwardt.ZombieSurvival;

/// <summary>One thing a speaker can say at a node. A node picks among the lines whose condition holds.</summary>
/// <param name="Text">The words, which may use variables such as {name}.</param>
/// <param name="When">The condition under which the line may be said, or null for a line that is said when no conditional line holds.</param>
/// <param name="Priority">Among the conditional lines that hold, only those with the highest priority are considered.</param>
public sealed record DialogueLine(string Text, DialogueCondition? When = null, int Priority = 1);

/// <summary>What the player can say at a node.</summary>
public sealed record DialogueChoice
{
    /// <summary>Gets the words of the choice, which may use variables.</summary>
    public required string Text { get; init; }

    /// <summary>Gets the id of the node it leads to, or null when it ends the talk.</summary>
    public string? Next { get; init; }

    /// <summary>Gets the condition under which the choice is listed at all, or null to always list it.</summary>
    public DialogueCondition? When { get; init; }

    /// <summary>Gets the condition under which it can be taken. A listed choice that fails it shows dimmed with <see cref="Why"/>.</summary>
    public DialogueCondition? Needs { get; init; }

    /// <summary>Gets the short reason shown beside a dimmed choice, such as "You need 2 beans".</summary>
    public string? Why { get; init; }

    /// <summary>Gets the condition under which a choice that fails <see cref="Needs"/> may be shown dimmed. Without it the choice is hidden: the player does not hear about a mechanic they have not met.</summary>
    public DialogueCondition? Known { get; init; }

    /// <summary>Gets what taking the choice does.</summary>
    public IReadOnlyList<DialogueEffect> Effects { get; init; } = [];
}

/// <summary>One step of a conversation: what the speaker says and what the player can answer.</summary>
public sealed record DialogueNode
{
    /// <summary>Gets the id, unique in its tree.</summary>
    public required string Id { get; init; }

    /// <summary>Gets what the speaker can say here.</summary>
    public IReadOnlyList<DialogueLine> Lines { get; init; } = [];

    /// <summary>Gets what the player can answer.</summary>
    public IReadOnlyList<DialogueChoice> Choices { get; init; } = [];

    /// <summary>Gets what happens when the node is reached.</summary>
    public IReadOnlyList<DialogueEffect> Enter { get; init; } = [];
}

/// <summary>A whole conversation of one kind of speaker: nodes by id and where it starts.</summary>
public sealed class DialogueTree
{
    /// <summary>The id of the node every tree starts at.</summary>
    public static readonly string StartId = "start";

    private readonly Dictionary<string, DialogueNode> nodes;

    /// <summary>Creates a tree from its nodes.</summary>
    public DialogueTree(string id, IEnumerable<DialogueNode> nodes)
    {
        Id = id;
        this.nodes = nodes.ToDictionary(n => n.Id);
    }

    /// <summary>Gets the key the tree is found by.</summary>
    public string Id { get; }

    /// <summary>Gets every node.</summary>
    public IReadOnlyCollection<DialogueNode> Nodes => nodes.Values;

    /// <summary>Gets the node the talk starts at.</summary>
    public DialogueNode Start => nodes[StartId];

    /// <summary>Returns the node with an id, or null.</summary>
    public DialogueNode? Find(string id)
        => nodes.GetValueOrDefault(id);

    /// <summary>Returns the ids of the nodes that can be reached from the start.</summary>
    public HashSet<string> Reachable()
    {
        HashSet<string> seen = [];
        if (!nodes.ContainsKey(StartId))
        {
            return seen;
        }

        Queue<string> open = new();
        open.Enqueue(StartId);
        seen.Add(StartId);
        while (open.Count > 0)
        {
            foreach (DialogueChoice choice in nodes[open.Dequeue()].Choices)
            {
                if (choice.Next != null && nodes.ContainsKey(choice.Next) && seen.Add(choice.Next))
                {
                    open.Enqueue(choice.Next);
                }
            }
        }

        return seen;
    }

    /// <summary>Returns what is wrong with the tree, or an empty list when it is sound: a missing start, a choice that leads nowhere, a node nobody can reach, a node with no line that is always sayable, a node with no choice that is always listed (a dead end), or no way to end the talk.</summary>
    public List<string> Validate()
    {
        List<string> problems = [];
        if (!nodes.ContainsKey(StartId))
        {
            problems.Add($"{Id}: no start node");
            return problems;
        }

        foreach (DialogueNode node in nodes.Values)
        {
            if (node.Lines.All(l => l.When != null))
            {
                problems.Add($"{Id}/{node.Id}: no line that is always sayable");
            }

            if (!node.Choices.Any(c => c.When == null && c.Needs == null))
            {
                problems.Add($"{Id}/{node.Id}: dead end, no choice that is always open");
            }

            foreach (DialogueChoice choice in node.Choices)
            {
                if (choice.Next != null && !nodes.ContainsKey(choice.Next))
                {
                    problems.Add($"{Id}/{node.Id}: choice '{choice.Text}' leads to missing node {choice.Next}");
                }
            }
        }

        HashSet<string> reached = Reachable();
        foreach (string id in nodes.Keys.Where(id => !reached.Contains(id)))
        {
            problems.Add($"{Id}/{id}: unreachable");
        }

        HashSet<string> canEnd = nodes.Values.Where(n => n.Choices.Any(c => c.Next == null)).Select(n => n.Id).ToHashSet();
        bool grew = true;
        while (grew)
        {
            grew = false;
            foreach (DialogueNode node in nodes.Values.Where(n => !canEnd.Contains(n.Id) && n.Choices.Any(c => c.Next != null && canEnd.Contains(c.Next))))
            {
                grew |= canEnd.Add(node.Id);
            }
        }

        foreach (string id in nodes.Keys.Where(id => !canEnd.Contains(id)))
        {
            problems.Add($"{Id}/{id}: the talk cannot end from here");
        }

        return problems;
    }
}
