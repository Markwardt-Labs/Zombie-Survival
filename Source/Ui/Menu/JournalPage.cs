namespace Markwardt.ZombieSurvival;

/// <summary>The journal page: a list on the left of the sections that have something (notes, requests, stats, awards, hints, radio, jobs) and the chosen one on the right.</summary>
public sealed class JournalPage(MenuContext context) : MenuPage(context)
{
    /// <inheritdoc/>
    public override MenuTab Tab => MenuTab.Journal;

    /// <inheritdoc/>
    public override bool OwnScroll => true;

    /// <summary>Returns the name of a journal section.</summary>
    public static string Label(int section)
        => JournalSections.Name(section);

    private ScrollContainer SideScroller(Container side)
    {
        ScrollContainer scroll = Scroller("journalSide", side);
        scroll.SizeFlagsHorizontal = Control.SizeFlags.ShrinkBegin;
        scroll.CustomMinimumSize = new Vector2(118f + MenuMetrics.ScrollBarWidth, 40f);
        return scroll;
    }

    /// <inheritdoc/>
    public override Control Build()
    {
        BoxContainer page = Compact ? Stack(3) : Row(10);
        Container side;
        if (Compact)
        {
            HFlowContainer chips = new();
            chips.AddThemeConstantOverride("h_separation", 2);
            chips.AddThemeConstantOverride("v_separation", 2);
            side = chips;
        }
        else
        {
            VBoxContainer column = Stack(2);
            column.CustomMinimumSize = new Vector2(UiText.ButtonWidth(118), 0);
            side = column;
        }

        int current = Hud.ShownSection(Hud.JournalPage);
        foreach (int section in DiscoveryRules.VisibleSections(World.Discoveries))
        {
            int target = section;
            Button button = UiKit.Button(Label(section), () => Hud.SetJournalPage(target), 0, Compact ? 18 : 22);
            button.Alignment = HorizontalAlignment.Left;
            button.ClipText = !Compact;
            MenuTheme.Selected(button, current == section);
            side.AddChild(button);
        }

        // On a short window the list of sections is taller than the page, so it scrolls instead of losing its last buttons.
        page.AddChild(Compact ? side : SideScroller(side));
        float shown = MenuMetrics.PageWidth;
        if (!Compact && shown > 0f)
        {
            // The list beside the content takes its width off what the content may use.
            MenuMetrics.PageWidth = Math.Max(160f, shown - 118f - MenuMetrics.ScrollBarWidth - 10f);
        }

        Control content;
        try
        {
            content = current switch
            {
                0 => Hud.BuildRequests(),
                1 => Hud.BuildNotes(),
                2 => Hud.BuildStats(),
                3 => Hud.BuildAwards(),
                4 => Hud.BuildHints(),
                5 => Hud.BuildRadio(),
                7 => Hud.BuildPets(),
                _ => Hud.BuildContractsTab(),
            };
        }
        finally
        {
            MenuMetrics.PageWidth = shown;
        }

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
