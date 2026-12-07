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
        OpenJournalTab(6);
    }

    private void BuildStory()
        => root.AddChild(subtitles);

    private Control BuildRadio()
    {
        List<StoryBeat> played = StoryCatalog.All.Where(b => world.StoryDone.Contains(b.Id)).ToList();
        StoryBeat? picked = played.FirstOrDefault(b => b.Id == radioPick) ?? played.LastOrDefault();
        VBoxContainer page = new() { CustomMinimumSize = new Vector2(540, 0) };
        page.AddThemeConstantOverride("separation", 4);
        HBoxContainer row = new();
        row.AddThemeConstantOverride("separation", 10);
        ScrollContainer scroll = new() { CustomMinimumSize = new Vector2(190, 186), HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        VBoxContainer list = new() { CustomMinimumSize = new Vector2(176, 0) };
        list.AddThemeConstantOverride("separation", 2);
        scroll.AddChild(list);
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
                openPanel?.Refresh();
            }, 176, 20);
            button.Alignment = HorizontalAlignment.Left;
            button.ClipText = true;
            if (picked?.Id == id)
            {
                button.AddThemeColorOverride("font_color", UiKit.Accent);
                button.AddThemeStyleboxOverride("normal", UiKit.Box(new Color(0.3f, 0.2f, 0.14f), UiKit.Accent, 1, 6));
            }

            list.AddChild(button);
        }

        row.AddChild(scroll);
        row.AddChild(RadioDetails(picked));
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
        VBoxContainer details = new() { CustomMinimumSize = new Vector2(330, 0) };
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
