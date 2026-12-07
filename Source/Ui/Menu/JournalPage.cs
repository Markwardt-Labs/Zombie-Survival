namespace Markwardt.ZombieSurvival;

/// <summary>The journal page: a list of its seven sections on the left (notes, requests, stats, awards, hints, radio, jobs) and the chosen one on the right, built by the same code as before.</summary>
public sealed class JournalPage(MenuContext context) : MenuPage(context)
{
    private static readonly int[] order = [1, 0, 2, 3, 4, 5, 6];

    /// <inheritdoc/>
    public override MenuTab Tab => MenuTab.Journal;

    /// <inheritdoc/>
    public override bool OwnScroll => true;

    /// <summary>Returns the name of a journal section with its count.</summary>
    public string Label(int section)
        => section switch
        {
            0 => $"Requests {World.Requests.Active.Count}",
            1 => $"Notes {World.Journal.Read.Count}/{NoteCatalog.Count}",
            2 => "Stats",
            3 => $"Awards {World.Achievements.Count}/{AchievementCatalog.All.Count}",
            4 => $"Hints {World.Progress.HintsShown.Count}",
            5 => $"Radio {World.StoryDone.Count}",
            _ => $"Jobs {World.Contracts.Active.Count}",
        };

    /// <inheritdoc/>
    public override Control Build()
    {
        HBoxContainer page = Row(10);
        VBoxContainer side = Stack(2);
        side.CustomMinimumSize = new Vector2(Compact ? 84 : 118, 0);
        int current = Hud.JournalPage;
        foreach (int section in order)
        {
            int target = section;
            Button button = UiKit.Button(Label(section), () => Hud.SetJournalPage(target), 0, 22);
            button.Alignment = HorizontalAlignment.Left;
            button.ClipText = true;
            MenuTheme.Selected(button, current == section);
            side.AddChild(button);
        }

        page.AddChild(side);
        Control content = current switch
        {
            0 => Hud.BuildRequests(),
            1 => Hud.BuildNotes(),
            2 => Hud.BuildStats(),
            3 => Hud.BuildAwards(),
            4 => Hud.BuildHints(),
            5 => Hud.BuildRadio(),
            _ => Hud.BuildContractsTab(),
        };
        content.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        if (content is not ScrollContainer && current is not (1 or 5))
        {
            content = Scroller($"journal{current}", content);
        }

        content.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
        page.AddChild(content);
        return page;
    }
}
