namespace Markwardt.ZombieSurvival;

/// <summary>Writes a <see cref="DialogueTree"/> in code: nodes are made by id, lines and choices are added in order.</summary>
public sealed class DialogueBuilder(string id)
{
    private readonly Dictionary<string, NodeBuilder> nodes = [];

    /// <summary>Gets the node with an id, creating it the first time. Shared modules add to the same node of different trees through this.</summary>
    public NodeBuilder Node(string nodeId)
    {
        if (!nodes.TryGetValue(nodeId, out NodeBuilder? node))
        {
            node = new NodeBuilder(nodeId);
            nodes[nodeId] = node;
        }

        return node;
    }

    /// <summary>Returns whether a node was made.</summary>
    public bool Has(string nodeId)
        => nodes.ContainsKey(nodeId);

    /// <summary>Makes the tree.</summary>
    public DialogueTree Build()
        => new(id, nodes.Values.Select(n => n.Build()));
}

/// <summary>The lines and choices of one node while a tree is written.</summary>
public sealed class NodeBuilder(string id)
{
    private readonly List<DialogueLine> lines = [];

    private readonly List<DialogueChoice> choices = [];

    private readonly List<DialogueEffect> enter = [];

    /// <summary>Adds a line that is said when no conditional line holds.</summary>
    public NodeBuilder Say(string text)
    {
        lines.Add(new DialogueLine(text));
        return this;
    }

    /// <summary>Adds a line for speakers of a tone.</summary>
    public NodeBuilder Say(DialogueTone tone, string text)
    {
        lines.Add(new DialogueLine(text, Req.Tone(tone)));
        return this;
    }

    /// <summary>Adds a line said when a condition holds. Lines with a higher priority win over those with a lower one.</summary>
    public NodeBuilder Say(DialogueCondition when, string text, int priority = 1)
    {
        lines.Add(new DialogueLine(text, when, priority));
        return this;
    }

    /// <summary>Adds the same line for several tones.</summary>
    public NodeBuilder Say(string text, params DialogueTone[] tones)
    {
        lines.Add(new DialogueLine(text, c => tones.Contains(c.Speaker.Tone)));
        return this;
    }

    /// <summary>Adds effects that run when the node is reached.</summary>
    public NodeBuilder OnEnter(params DialogueEffect[] effects)
    {
        enter.AddRange(effects);
        return this;
    }

    /// <summary>Adds a choice. A null next ends the talk.</summary>
    public NodeBuilder Choice(string text, string? next, DialogueCondition? when = null, DialogueCondition? needs = null, string? why = null, DialogueCondition? known = null, IEnumerable<DialogueEffect>? effects = null)
    {
        choices.Add(new DialogueChoice { Text = text, Next = next, When = when, Needs = needs, Why = why, Known = known, Effects = effects?.ToList() ?? [] });
        return this;
    }

    internal DialogueNode Build()
        => new() { Id = id, Lines = lines, Choices = choices, Enter = enter };
}
