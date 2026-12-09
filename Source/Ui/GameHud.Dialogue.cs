namespace Markwardt.ZombieSurvival;

public partial class GameHud
{
    private static readonly Vector2 shopSize = new(560f, 300f);

    private static readonly Vector2 craftSize = new(520f, 290f);

    private static readonly Vector2 servicesSize = new(500f, 290f);

    private static readonly Vector2 leastSize = new(300f, 150f);

    private DialoguePanel? dialogue;

    private NpcPanel? npcPanel;

    private string panelNote = string.Empty;

    /// <summary>Gets whether a conversation box is showing.</summary>
    public bool DialogueOpen => dialogue != null;

    /// <summary>Gets the conversation box while it is open, for automated runs.</summary>
    public DialoguePanel? DialogueBox => dialogue;

    /// <summary>Gets the shop, craft or services panel while one is open, for automated runs.</summary>
    public NpcPanel? NpcBox => npcPanel;

    /// <summary>Shows the conversation box for a running talk, closing the game menu or any panel that was open. It is only here while the talk lasts.</summary>
    public void ShowDialogue(DialogueSession session, DialogueSpeaker speaker, Action<int> choose, Action leave)
    {
        CloseDialogue();
        ClosePanel();
        dialogue = new DialoguePanel(session, speaker, choose, leave);
        root.AddChild(dialogue);
    }

    /// <summary>Redraws the conversation box after the node or the choices changed.</summary>
    public void RefreshDialogue()
        => dialogue?.Refresh();

    /// <summary>Removes the conversation box and any panel of the speaker that is open over it.</summary>
    public void CloseDialogue()
    {
        CloseNpcPanel(false);
        if (dialogue != null)
        {
            root.RemoveChild(dialogue);
            dialogue.QueueFree();
            dialogue = null;
        }
    }

    /// <summary>Opens the craft or services panel (or a shop of a place) over the talk, listing the rows of the board the world holds.</summary>
    public void ShowServicePanel(DialogueSpeaker speaker, PanelKind kind)
    {
        panelNote = string.Empty;
        Vector2 size = kind switch { PanelKind.Shop => shopSize, PanelKind.Craft => craftSize, _ => servicesSize };
        ShowNpcPanel(new NpcPanel(speaker, kind, Cue(speaker), size, leastSize, args => BuildBoard(kind, args), () => world.CloseNpcPanel()));
    }

    /// <summary>Redraws the shop, craft or services panel from the state of the world.</summary>
    public void RefreshNpcPanel()
        => npcPanel?.Refresh();

    /// <summary>Removes the shop, craft or services panel with a fade, and shows the conversation box again when the talk goes on.</summary>
    public void CloseNpcPanel(bool sound = true)
    {
        if (npcPanel == null)
        {
            return;
        }

        UiKit.FadeOut(npcPanel);
        npcPanel = null;
        panelNote = string.Empty;
        dialogue?.Cover(false);
        if (sound)
        {
            PlayMenuSound("menu_close");
        }
    }

    private void ShowNpcPanel(NpcPanel panel)
    {
        if (npcPanel != null)
        {
            UiKit.FadeOut(npcPanel);
            npcPanel = null;
        }

        CloseModal(false);
        CloseMenu(false);
        dialogue?.Cover(true);
        npcPanel = panel;
        root.AddChild(panel);
        PlayMenuSound("menu_open");
    }

    private string Cue(DialogueSpeaker speaker)
        => world.Conversation is { } session ? PanelText.Cue(session.Visits, session.Trust) : PanelText.Cue(Math.Max(0, world.Dialogue.Talked(speaker.Id)), world.Dialogue.Trust(speaker.Id));

    private int Have(string item)
        => world.Local.Bag.CountOf(item);

    private Dictionary<string, int> BagCounts()
    {
        Dictionary<string, int> bag = [];
        foreach (ItemStack? stack in world.Local.Bag.Slots.Where(s => s != null))
        {
            bag[stack!.Id] = bag.GetValueOrDefault(stack.Id) + stack.Count;
        }

        return bag;
    }

    private PanelContent BuildBoard(PanelKind kind, PanelArgs args)
    {
        ServiceBoard? board = world.ServiceBoard;
        if (board == null)
        {
            return new PanelContent { Main = new VBoxContainer() };
        }

        string quote = world.ServiceReply.Length > 0 ? world.ServiceReply : board.Quote;
        string summary = panelNote.Length > 0 ? panelNote : kind == PanelKind.Shop ? (board.Context.Trust >= PlaceRules.FriendTrust ? "Friend prices." : "Standard prices. Friends are charged less.") : "Daily limits come back with the next day.";
        Color color = panelNote.Length > 0 ? MenuTheme.Good : MenuTheme.Muted;
        Action<ServiceEntry> take = entry =>
        {
            panelNote = $"{entry.Title}.";
            world.TakeService(entry.Index);
        };
        if (kind == PanelKind.Shop)
        {
            IReadOnlyList<ShopSection> sections = ShopModel.Counter(board);
            IReadOnlyList<BagRow> bag = ShopModel.Bag(BagCounts(), sections.SelectMany(s => s.Rows));
            return ShopView.Build(args, sections, bag, quote, summary, color, Have, row => take(board.Entries[row.Index]));
        }

        return ServicesView.Build(args, board, kind == PanelKind.Craft ? BenchModel.Of(board.Context) : null, quote, summary, color, Have, take);
    }
}
