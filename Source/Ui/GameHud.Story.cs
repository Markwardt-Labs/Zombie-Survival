namespace Markwardt.ZombieSurvival;

public partial class GameHud
{
    private readonly SubtitleBox subtitles = new();

    private string? radioPick;

    /// <summary>Shows the subtitles of a radio broadcast in the lower third of the screen.</summary>
    public void ShowBroadcast(StoryBeat beat)
        => subtitles.Play(beat);

    /// <summary>Gets the subtitle box, for automated runs.</summary>
    public SubtitleBox Subtitles => subtitles;

    /// <summary>Opens the journal on the radio tab, at a broadcast if one is given.</summary>
    public void OpenJournalRadio(string? id = null)
    {
        radioPick = id ?? radioPick;
        OpenJournalTab(5);
    }

    private void BuildStory()
        => bottomCenter.AddChild(subtitles);

    internal Control BuildRadio()
    {
        List<StoryBeat> played = StoryCatalog.All.Where(b => world.StoryDone.Contains(b.Id)).ToList();
        StoryBeat? picked = played.FirstOrDefault(b => b.Id == radioPick) ?? played.LastOrDefault();
        VBoxContainer page = new() { SizeFlagsVertical = Control.SizeFlags.ExpandFill };
        page.AddThemeConstantOverride("separation", 4);
        BoxContainer row = MenuMetrics.Compact ? new VBoxContainer() : new HBoxContainer();
        row.AddThemeConstantOverride("separation", 10);
        row.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
        VBoxContainer list = new() { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        list.AddThemeConstantOverride("separation", 2);
        if (played.Count == 0)
        {
            list.AddChild(WrappedLabel("Nothing on the air yet. Pick a base and a voice on the old emergency band will start to talk.", 11, UiKit.Muted, 176));
        }

        foreach (StoryBeat beat in played)
        {
            string id = beat.Id;
            Button button = UiKit.Button(beat.Title, () =>
            {
                radioPick = id;
                RefreshOpen();
            }, 0, 20);
            button.Alignment = HorizontalAlignment.Left;
            button.ClipText = true;
            MenuTheme.Selected(button, picked?.Id == id);
            list.AddChild(button);
        }

        ScrollContainer scroll = new() { HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled, SizeFlagsVertical = Control.SizeFlags.ExpandFill, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(MenuMetrics.Compact ? 0 : 150, MenuMetrics.Compact ? 70 : 0), SizeFlagsStretchRatio = 0.9f };
        scroll.AddChild(list);
        row.AddChild(scroll);
        ScrollContainer detail = new() { HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled, SizeFlagsVertical = Control.SizeFlags.ExpandFill, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(0, MenuMetrics.Compact ? 90 : 0), SizeFlagsStretchRatio = 1.4f };
        detail.AddChild(RadioDetails(picked));
        row.AddChild(detail);
        page.AddChild(row);
        HBoxContainer foot = new();
        foot.AddThemeConstantOverride("separation", 10);
        foot.AddChild(UiKit.Label($"{played.Count} of {StoryCatalog.All.Count} broadcasts heard", 10, UiKit.Muted));
        if (world.CanReplayEnding)
        {
            foot.AddChild(ReplayEndingButton());
        }

        page.AddChild(foot);
        return page;
    }

    private Control RadioDetails(StoryBeat? beat)
    {
        VBoxContainer details = new() { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        details.AddThemeConstantOverride("separation", 4);
        if (beat == null)
        {
            return details;
        }

        details.AddChild(UiKit.Label(beat.Title, 15, UiKit.Accent, true));
        details.AddChild(UiKit.Label(beat.Speaker, 10, UiKit.Muted));
        foreach (string line in beat.Lines)
        {
            details.AddChild(WrappedLabel(line, 12, UiKit.Text, 330));
        }

        string id = beat.Id;
        details.AddChild(UiKit.Button("Play again", () =>
        {
            ClosePanel();
            world.ReplayStory(id);
        }, 100, 22));
        return details;
    }

    private Button ReplayEndingButton()
        => UiKit.Button("Replay ending", () =>
        {
            ClosePanel();
            world.ReplayEnding();
        }, 110, 20);
}
