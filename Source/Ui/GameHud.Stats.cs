namespace Markwardt.ZombieSurvival;

public partial class GameHud
{
    private static readonly Color goldColor = new(1f, 0.85f, 0.4f);

    private static Control ScrollBox(VBoxContainer content)
    {
        if (MenuMetrics.PageWidth > 0f)
        {
            content.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            return content;
        }

        ScrollContainer scroll = new() { CustomMinimumSize = new Vector2(MenuMetrics.Fit(540), 214), HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        scroll.AddChild(content);
        return scroll;
    }

    internal Control BuildStats()
    {
        IReadOnlyDictionary<PlayStat, int> stats = world.Campaign.Stats;
        ProgressStats progress = world.Progress;
        // Beside the section list a narrow page stacks the kills under the numbers like the compact layout does, so nothing is wider than the page.
        bool narrow = MenuMetrics.Compact || (MenuMetrics.PageWidth > 0f && MenuMetrics.PageWidth < 460f);
        BoxContainer columns = narrow ? new VBoxContainer() : new HBoxContainer();
        columns.CustomMinimumSize = new Vector2(MenuMetrics.Fit(524), 0);
        columns.AddThemeConstantOverride("separation", narrow ? 6 : 18);
        GridContainer left = new() { Columns = 2 };
        left.AddThemeConstantOverride("h_separation", 14);
        left.AddThemeConstantOverride("v_separation", 1);
        IReadOnlyList<(string Label, string Value)> rows = StatsRows.Build(stats, progress, world.PlayedSeconds, world.Difficulty.Name);
        foreach ((string label, string value) in rows)
        {
            Label name = UiKit.Label(label, 11, UiKit.Muted);
            name.CustomMinimumSize = new Vector2(narrow ? 120 : 150, 0);
            left.AddChild(name);
            left.AddChild(UiKit.Label(value, 11, UiKit.Text));
        }

        columns.AddChild(left);
        if (progress.KindKills.Count > 0)
        {
            // Fixed width and pinned to the left, so a kill count sits beside its kind instead of at the far edge of a wide page.
            VBoxContainer right = new() { CustomMinimumSize = new Vector2(190, 0), SizeFlagsHorizontal = Control.SizeFlags.ShrinkBegin };
            right.AddThemeConstantOverride("separation", 1);
            right.AddChild(UiKit.Label("Zombies by kind", 11, UiKit.Accent, true));
            foreach (KeyValuePair<ZombieKind, int> pair in progress.KindKills.OrderByDescending(k => k.Value))
            {
                HBoxContainer line = new();
                Label kind = UiKit.Label(pair.Key.ToString(), 11, UiKit.Muted);
                kind.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
                line.AddChild(kind);
                line.AddChild(UiKit.Label(pair.Value.ToString(System.Globalization.CultureInfo.InvariantCulture), 11, UiKit.Text));
                right.AddChild(line);
            }

            columns.AddChild(right);
        }

        VBoxContainer holder = new() { CustomMinimumSize = new Vector2(MenuMetrics.Fit(524), 0) };
        if (world.CanReplayEnding)
        {
            holder.AddChild(ReplayEndingButton());
        }

        holder.AddChild(columns);
        return ScrollBox(holder);
    }

    internal Control BuildAwards()
    {
        VBoxContainer list = new() { CustomMinimumSize = new Vector2(MenuMetrics.Fit(524), 0) };
        list.AddThemeConstantOverride("separation", 2);
        List<Achievement> earned = AchievementCatalog.All.Where(a => world.Achievements.Contains(a.Id)).ToList();
        list.AddChild(UiKit.Label(earned.Count == 0 ? "Nothing earned yet." : $"{earned.Count} earned.", 10, UiKit.Muted));

        foreach (Achievement achievement in earned)
        {
            HBoxContainer line = new();
            line.AddThemeConstantOverride("separation", 8);
            TextureRect mark = new() { Texture = AchievementIcons.Texture(achievement.Id), CustomMinimumSize = new Vector2(20, 20), StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered, ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, TextureFilter = CanvasItem.TextureFilterEnum.Nearest, SizeFlagsVertical = Control.SizeFlags.ShrinkBegin };
            line.AddChild(mark);
            Label name = UiKit.Label(achievement.Name, 12, goldColor, true);
            // A long name wraps inside its column instead of pushing the description of its line out of line with the others.
            name.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            name.CustomMinimumSize = new Vector2(MenuMetrics.Compact ? 130 : 176, 0);
            line.AddChild(name);
            Label description = UiKit.Label(achievement.Description, 10, UiKit.Text);
            description.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            description.CustomMinimumSize = new Vector2(40, 0);
            description.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            line.AddChild(description);
            list.AddChild(line);
        }

        int locked = AchievementCatalog.All.Count - earned.Count;
        if (locked > 0)
        {
            // Feats not earned are only dark plates, so nothing about them is given away.
            HFlowContainer plates = new() { CustomMinimumSize = new Vector2(MenuMetrics.Fit(510), 0) };
            plates.AddThemeConstantOverride("h_separation", 2);
            plates.AddThemeConstantOverride("v_separation", 2);
            for (int i = 0; i < locked; i++)
            {
                plates.AddChild(new TextureRect { Texture = AchievementIcons.Silhouette(), CustomMinimumSize = new Vector2(12, 12), StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered, ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, TextureFilter = CanvasItem.TextureFilterEnum.Nearest });
            }

            list.AddChild(plates);
        }

        return ScrollBox(list);
    }

    internal Control BuildHints()
    {
        VBoxContainer list = new() { CustomMinimumSize = new Vector2(MenuMetrics.Fit(524), 0) };
        list.AddThemeConstantOverride("separation", 5);
        List<Hint> shown = world.ShownHints();
        list.AddChild(UiKit.Label("A new hint turns up now and then as you play, at most one every four minutes.", 10, UiKit.Muted));
        foreach (Hint hint in shown)
        {
            VBoxContainer entry = new() { CustomMinimumSize = new Vector2(MenuMetrics.Fit(510), 0) };
            entry.AddThemeConstantOverride("separation", 0);
            entry.AddChild(UiKit.Label(hint.Title, 12, UiKit.Accent, true));
            entry.AddChild(WrappedLabel(KeyBindings.Fill(hint.Text), 11, UiKit.Text, 510));
            list.AddChild(entry);
        }

        return ScrollBox(list);
    }
}
