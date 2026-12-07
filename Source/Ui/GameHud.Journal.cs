namespace Markwardt.ZombieSurvival;

public partial class GameHud
{
    private int journalTab;

    private int journalNote = -1;

    /// <summary>Opens or closes the journal with the open requests and the notes found.</summary>
    public void ToggleJournal()
    {
        if (openPanel is { Title: "Journal" })
        {
            ClosePanel();
        }
        else if (openPanel == null)
        {
            Open(new ModalPanel("Journal", BuildJournal, ClosePanel));
        }
    }

    /// <summary>Opens the journal on the notes tab at a note, as when it was just read.</summary>
    public void OpenJournalNote(int index)
    {
        journalTab = 1;
        journalNote = index;
        Open(new ModalPanel("Journal", BuildJournal, ClosePanel));
    }

    /// <summary>Opens the journal on the requests tab.</summary>
    public void OpenJournalRequests()
    {
        journalTab = 0;
        Open(new ModalPanel("Journal", BuildJournal, ClosePanel));
    }

    /// <summary>Redraws the journal if it is open.</summary>
    public void RefreshJournal()
    {
        if (openPanel is { Title: "Journal" })
        {
            openPanel.Refresh();
        }
    }

    private Control BuildJournal(ModalPanel panel)
    {
        VBoxContainer box = new() { CustomMinimumSize = new Vector2(540, 250) };
        box.AddThemeConstantOverride("separation", 6);
        HBoxContainer tabs = new();
        tabs.AddThemeConstantOverride("separation", 4);
        tabs.AddChild(JournalTab(0, $"Requests {world.Requests.Active.Count}", 78));
        tabs.AddChild(JournalTab(1, $"Notes {world.Journal.Read.Count}/{NoteCatalog.Count}", 78));
        AddProgressTabs(tabs);
        box.AddChild(tabs);
        box.AddChild(journalTab switch { 0 => BuildRequests(), 1 => BuildNotes(), _ => BuildProgressTab(journalTab) });
        return box;
    }

    private Button JournalTab(int tab, string text, int width)
    {
        Button button = UiKit.Button(text, () =>
        {
            journalTab = tab;
            openPanel?.Refresh();
        }, width, 22);
        button.AddThemeFontSizeOverride("font_size", 13);
        if (journalTab == tab)
        {
            button.AddThemeColorOverride("font_color", UiKit.Accent);
            button.AddThemeStyleboxOverride("normal", UiKit.Box(new Color(0.3f, 0.2f, 0.14f), UiKit.Accent, 2, 6));
        }

        return button;
    }

    private Control BuildRequests()
    {
        VBoxContainer list = new() { CustomMinimumSize = new Vector2(540, 0) };
        list.AddThemeConstantOverride("separation", 6);
        RequestFacts facts = world.RequestFactsNow();
        if (world.Requests.Active.Count == 0)
        {
            list.AddChild(WrappedLabel(world.Survivors.Count == 0 ? "Nobody asks for anything yet. Recruit survivors and they will come to you with requests." : "Nobody is asking for anything right now. Your survivors ask for help every 8 to 15 minutes.", 12, UiKit.Muted, 530));
        }

        foreach (SurvivorRequest request in world.Requests.Active)
        {
            list.AddChild(RequestRow(request, facts));
        }

        string? loyalty = world.LoyaltyText();
        if (loyalty != null)
        {
            list.AddChild(WrappedLabel(loyalty, 10, UiKit.Muted, 530));
        }

        return list;
    }

    private Control RequestRow(SurvivorRequest request, RequestFacts facts)
    {
        bool met = RequestRules.IsMet(request, facts);
        PanelContainer frame = new();
        frame.AddThemeStyleboxOverride("panel", UiKit.Box(new Color(0.11f, 0.095f, 0.11f), met ? perkColor : new Color(0.38f, 0.27f, 0.18f), 1, 6, 2));
        VBoxContainer rows = new() { CustomMinimumSize = new Vector2(516, 0) };
        rows.AddThemeConstantOverride("separation", 2);
        HBoxContainer head = new();
        Label name = UiKit.Label($"{request.Name}", 14, UiKit.Accent, true);
        name.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        head.AddChild(name);
        head.AddChild(UiKit.Label($"Time left {RequestRules.FormatTime(request.Left)}", 11, request.Left < 120f ? UiKit.Danger : UiKit.Muted));
        rows.AddChild(head);
        rows.AddChild(WrappedLabel(RequestRules.Text(request, world.PlaceName(request.Building)), 12, UiKit.Text, 516));
        HBoxContainer foot = new();
        foot.AddThemeConstantOverride("separation", 12);
        Label progress = UiKit.Label(RequestRules.Progress(request, facts), 11, met ? perkColor : UiKit.Text);
        progress.CustomMinimumSize = new Vector2(150, 0);
        foot.AddChild(progress);
        foot.AddChild(UiKit.Label($"Reward: {RequestRules.RewardText(request)}", 11, UiKit.Muted));
        rows.AddChild(foot);
        StatBar time = new(request.Left < 120f ? UiKit.Danger : new Color(0.55f, 0.5f, 0.35f), new Vector2(516, 4));
        time.SetFraction(RequestRules.TimeFraction(request));
        rows.AddChild(time);
        frame.AddChild(rows);
        return frame;
    }

    private Control BuildNotes()
    {
        HBoxContainer row = new();
        row.AddThemeConstantOverride("separation", 10);
        ScrollContainer scroll = new() { CustomMinimumSize = new Vector2(190, 214), HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        VBoxContainer list = new() { CustomMinimumSize = new Vector2(176, 0) };
        list.AddThemeConstantOverride("separation", 2);
        scroll.AddChild(list);
        if (world.Journal.Read.Count == 0)
        {
            list.AddChild(WrappedLabel("No notes yet. Search desks, bookcases, safes and drawers, then read what you find from the bag.", 11, UiKit.Muted, 176));
        }

        foreach (NoteRead read in world.Journal.Read)
        {
            NoteDef note = NoteCatalog.Get(read.Note);
            int index = read.Note;
            Button button = UiKit.Button(note.Kind == NoteKind.Map ? $"{note.Title} (map)" : note.Title, () =>
            {
                journalNote = index;
                openPanel?.Refresh();
            }, 176, 20);
            button.Alignment = HorizontalAlignment.Left;
            button.ClipText = true;
            if (journalNote == index)
            {
                button.AddThemeColorOverride("font_color", UiKit.Accent);
                button.AddThemeStyleboxOverride("normal", UiKit.Box(new Color(0.3f, 0.2f, 0.14f), UiKit.Accent, 1, 6));
            }

            list.AddChild(button);
        }

        row.AddChild(scroll);
        row.AddChild(NoteDetails());
        return row;
    }

    private Control NoteDetails()
    {
        VBoxContainer details = new() { CustomMinimumSize = new Vector2(330, 0) };
        details.AddThemeConstantOverride("separation", 5);
        NoteRead? read = journalNote >= 0 ? world.Journal.Find(journalNote) : null;
        if (read == null)
        {
            details.AddChild(WrappedLabel(world.Journal.Read.Count == 0 ? string.Empty : "Pick a note to read it again.", 12, UiKit.Muted, 330));
            return details;
        }

        NoteDef note = NoteCatalog.Get(read.Note);
        details.AddChild(UiKit.Label(note.Title, 15, UiKit.Accent, true));
        details.AddChild(UiKit.Label(note.Kind switch { NoteKind.Lore => "Story", NoteKind.Hint => "Advice", _ => "Map" }, 10, UiKit.Muted));
        details.AddChild(WrappedLabel(note.Text, 13, UiKit.Text, 330));
        if (note.Kind == NoteKind.Map)
        {
            if (read.Building < 0)
            {
                details.AddChild(WrappedLabel("The map is too faded to make out.", 12, UiKit.Muted, 330));
            }
            else
            {
                SurvivorEncounter? hidden = world.Encounters.FirstOrDefault(e => e.Home == read.Building);
                bool with = hidden != null && world.Survivors.HasRecruited(hidden.Id);
                details.AddChild(WrappedLabel($"A survivor is hiding in {world.PlaceName(read.Building)}.{(with ? " They are with you now." : string.Empty)}", 12, with ? perkColor : UiKit.Accent, 330));
            }
        }

        return details;
    }

    private static Label WrappedLabel(string text, int size, Color color, int width)
    {
        Label label = UiKit.Label(text, size, color);
        label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        label.CustomMinimumSize = new Vector2(width, 0);
        return label;
    }
}
