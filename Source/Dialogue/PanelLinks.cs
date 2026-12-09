namespace Markwardt.ZombieSurvival;

/// <summary>Turns the menu-like part of a tree into panels: the choices of the services node that lead to a node of deals, work or services are replaced by one choice per panel kind, which opens the panel over the talk. The nodes stay in the tree, listed by the panel, and plain talk choices are left as they are.</summary>
public static class PanelLinks
{
    /// <summary>The id of the node whose choices are looked at.</summary>
    public static readonly string ServicesNode = "svc";

    /// <summary>Returns the tree with its services node linked to panels, or the same tree when it has none to link.</summary>
    public static DialogueTree Apply(DialogueTree tree)
    {
        if (tree.Find(ServicesNode) is not { } svc)
        {
            return tree;
        }

        Dictionary<PanelKind, List<DialogueChoice>> groups = [];
        Dictionary<DialogueChoice, PanelKind> kinds = new(ReferenceEqualityComparer.Instance);
        foreach (DialogueChoice choice in svc.Choices)
        {
            if (choice.Next != null && tree.Find(choice.Next) is { } target && ServiceBoard.KindOf(target) is { } kind)
            {
                if (!groups.TryGetValue(kind, out List<DialogueChoice>? list))
                {
                    list = [];
                    groups[kind] = list;
                }

                list.Add(choice);
                kinds[choice] = kind;
            }
        }

        if (groups.Count == 0)
        {
            return tree;
        }

        List<DialogueChoice> choices = [];
        HashSet<PanelKind> placed = [];
        foreach (DialogueChoice choice in svc.Choices)
        {
            if (!kinds.TryGetValue(choice, out PanelKind kind))
            {
                choices.Add(choice);
            }
            else if (placed.Add(kind))
            {
                choices.Add(Opener(kind, groups[kind]));
            }
        }

        return new DialogueTree(tree.Id, tree.Nodes.Select(n => n.Id == ServicesNode ? n with { Choices = choices } : n));
    }

    private static DialogueChoice Opener(PanelKind kind, List<DialogueChoice> sections)
    {
        DialogueChoice first = sections[0];
        DialogueCondition?[] whens = [.. sections.Select(c => c.When)];
        return new DialogueChoice
        {
            Text = sections.Count == 1 ? first.Text : kind switch
            {
                PanelKind.Shop => "Show me what you have",
                PanelKind.Craft => "I need some work done",
                _ => "I could use your help",
            },
            Next = ServicesNode,
            When = whens.Any(w => w == null) ? null : c => whens.Any(w => w!(c)),
            Effects = [Fx.OpenPanel(kind, [.. sections.Select(s => s.Next!)])],
        };
    }
}
