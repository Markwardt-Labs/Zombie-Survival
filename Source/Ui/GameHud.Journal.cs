namespace Markwardt.ZombieSurvival;

public partial class GameHud
{
    private int journalTab;

    private int journalNote = -1;

    internal Control BuildRequests()
    {
        VBoxContainer list = new() { CustomMinimumSize = new Vector2(MenuMetrics.Fit(540), 0) };
        list.AddThemeConstantOverride("separation", 6);
        RequestFacts facts = world.RequestFactsNow();
        if (world.Requests.Active.Count == 0)
        {
            list.AddChild(MenuTheme.EmptyState("journal", "Nobody is asking for anything right now.", 400));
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
        VBoxContainer rows = new() { CustomMinimumSize = new Vector2(MenuMetrics.Fit(516), 0) };
        rows.AddThemeConstantOverride("separation", 2);
        HBoxContainer head = new();
        Label name = UiKit.Label($"{request.Name}", 14, UiKit.Accent, true);
        name.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        head.AddChild(name);
        if (ErrandRules.IsErrand(request.Kind))
        {
            bool tracking = world.TrackedErrand == request.Id;
            if (tracking)
            {
                head.AddChild(MenuTheme.TrackMark(true));
            }

            int id = request.Id;
            head.AddChild(UiKit.Button(tracking ? "Untrack" : "Track", () => world.TrackErrand(tracking ? 0 : id), 64, 18));
        }

        head.AddChild(UiKit.Label($"Time left {RequestRules.FormatTime(request.Left)}", 11, request.Left < 120f ? UiKit.Danger : UiKit.Muted));
        rows.AddChild(head);
        rows.AddChild(WrappedLabel($"\"{RequestRules.Reason(request)}\"", 11, UiKit.Muted, 516));
        rows.AddChild(WrappedLabel(RequestRules.Text(request, world.RequestPlace(request)), 12, UiKit.Text, 516));
        HBoxContainer foot = new();
        foot.AddThemeConstantOverride("separation", 12);
        Label progress = UiKit.Label(RequestRules.Progress(request, facts), 11, met ? perkColor : UiKit.Text);
        progress.CustomMinimumSize = new Vector2(150, 0);
        foot.AddChild(progress);
        foot.AddChild(UiKit.Label($"Reward: {RequestRules.RewardText(request)}", 11, UiKit.Muted));
        rows.AddChild(foot);
        StatBar time = new(request.Left < 120f ? UiKit.Danger : new Color(0.55f, 0.5f, 0.35f), new Vector2(MenuMetrics.Fit(516), 4));
        time.SetFraction(RequestRules.TimeFraction(request));
        rows.AddChild(time);
        frame.AddChild(rows);
        return frame;
    }

    internal Control BuildNotes()
    {
        BoxContainer row = MenuMetrics.Compact ? new VBoxContainer() : new HBoxContainer();
        row.AddThemeConstantOverride("separation", 10);
        row.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
        VBoxContainer list = new() { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        list.AddThemeConstantOverride("separation", 2);
        if (world.Journal.Read.Count == 0 && world.Rumors.Heard.Count == 0 && world.Barter.Entries.Count == 0)
        {
            list.AddChild(WrappedLabel("No note read yet. Use a note from the bag to read it.", 11, UiKit.Muted, 176));
        }

        foreach (NoteRead read in world.Journal.Read)
        {
            NoteDef note = NoteCatalog.Get(read.Note);
            int index = read.Note;
            Button button = UiKit.Button(note.Kind == NoteKind.Map ? $"{note.Title} (map)" : note.Title, () =>
            {
                journalNote = index;
                RefreshOpen();
            }, 0, MenuMetrics.Compact ? 17 : 20);
            button.Alignment = HorizontalAlignment.Left;
            button.ClipText = true;
            button.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
            MenuTheme.Selected(button, journalNote == index);
            list.AddChild(button);
        }

        foreach (HeardRumor heard in world.Rumors.Heard)
        {
            list.AddChild(WrappedLabel(RumorCatalog.IsPlace(heard.Key) ? world.RumorText(heard) : $"Heard: {world.RumorText(heard)}", 11, UiKit.Accent, 176));
        }

        foreach (string deal in world.Barter.Lines().Take(8))
        {
            list.AddChild(WrappedLabel(deal, 11, UiKit.Muted, 176));
        }

        ScrollContainer scroll = new() { HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled, SizeFlagsVertical = Control.SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(MenuMetrics.Compact ? 0 : 150, MenuMetrics.Compact ? 36 : 0), SizeFlagsStretchRatio = journalNote >= 0 ? 0.9f : 2.6f };
        scroll.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        scroll.AddChild(list);
        row.AddChild(scroll);
        ScrollContainer detail = new() { HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled, SizeFlagsVertical = Control.SizeFlags.ExpandFill, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(0, MenuMetrics.Compact ? (journalNote >= 0 ? 44 : 22) : 0), SizeFlagsStretchRatio = journalNote >= 0 ? 1.4f : 0.6f };
        detail.AddChild(NoteDetails());
        row.AddChild(detail);
        return row;
    }

    private Control NoteDetails()
    {
        VBoxContainer details = new() { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        details.AddThemeConstantOverride("separation", 5);
        NoteRead? read = journalNote >= 0 ? world.Journal.Find(journalNote) : null;
        if (read == null)
        {
            details.AddChild(WrappedLabel(world.Journal.Read.Count == 0 ? string.Empty : "Pick a note to read it again.", 12, UiKit.Muted, 330));
            return details;
        }

        NoteDef note = NoteCatalog.Get(read.Note);
        // The paper itself stands beside the title, so the heading is no taller than two lines of text were.
        HBoxContainer heading = new() { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        heading.AddThemeConstantOverride("separation", 6);
        heading.AddChild(MenuTheme.IconRect(ArtLibrary.ItemIcon(note.Id), 24));
        VBoxContainer words = new() { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        words.AddThemeConstantOverride("separation", 0);
        Label title = UiKit.Label(note.Title, 15, UiKit.Accent, true);
        title.ClipText = true;
        title.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
        words.AddChild(title);
        words.AddChild(UiKit.Label(note.Kind switch { NoteKind.Lore => "Story", NoteKind.Hint => "Advice", _ => "Map" }, 10, UiKit.Muted));
        heading.AddChild(words);
        details.AddChild(heading);
        details.AddChild(WrappedLabel(KeyBindings.Fill(note.Text), 13, UiKit.Text, 330));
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
                bool gone = hidden != null && world.Survivors.IsLost(hidden.Id);
                details.AddChild(WrappedLabel($"A survivor {(gone ? "was" : "is")} hiding in {world.PlaceName(read.Building)}.{(with ? " They are with you now." : gone ? " They did not make it." : string.Empty)}", 12, with ? perkColor : UiKit.Accent, 330));
            }
        }

        return details;
    }

    private static Label WrappedLabel(string text, int size, Color color, int width)
    {
        Label label = UiKit.Label(text, size, color);
        label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        label.CustomMinimumSize = new Vector2(MenuMetrics.PageWidth > 0f ? 40f : width, 0);
        label.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        return label;
    }
}
