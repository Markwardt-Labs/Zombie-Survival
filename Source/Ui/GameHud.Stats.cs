namespace Markwardt.ZombieSurvival;

public partial class GameHud
{
    private static readonly Color goldColor = new(1f, 0.85f, 0.4f);

    private readonly List<Control> toasts = [];

    /// <summary>Shows a banner that an achievement was unlocked, for a few seconds, under the other banners.</summary>
    public void ShowAchievement(Achievement achievement)
    {
        PanelContainer toast = new() { MouseFilter = Control.MouseFilterEnum.Ignore, Modulate = new Color(1, 1, 1, 0), CustomMinimumSize = new Vector2(270, 0) };
        toast.AddThemeStyleboxOverride("panel", UiKit.Box(new Color(0.09f, 0.075f, 0.06f, 0.94f), goldColor, 2, 6, 3));
        VBoxContainer rows = new() { MouseFilter = Control.MouseFilterEnum.Ignore };
        rows.AddThemeConstantOverride("separation", 0);
        rows.AddChild(UiKit.Label("Achievement unlocked", 9, UiKit.Muted));
        rows.AddChild(UiKit.Label(achievement.Name, 15, goldColor, true));
        rows.AddChild(UiKit.Label(achievement.Description, 10, UiKit.Text));
        toast.AddChild(rows);
        toast.Position = new Vector2(185, 104 + (toasts.Count * 56));
        topCenter.AddChild(toast);
        toasts.Add(toast);
        Tween tween = CreateTween();
        tween.TweenProperty(toast, "modulate:a", 1f, 0.3);
        tween.TweenInterval(4.5);
        tween.TweenProperty(toast, "modulate:a", 0f, 0.8);
        tween.TweenCallback(Callable.From(() =>
        {
            toasts.Remove(toast);
            toast.QueueFree();
        }));
    }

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
        HBoxContainer columns = new() { CustomMinimumSize = new Vector2(MenuMetrics.Fit(524), 0) };
        columns.AddThemeConstantOverride("separation", 18);
        GridContainer left = new() { Columns = 2 };
        left.AddThemeConstantOverride("h_separation", 14);
        left.AddThemeConstantOverride("v_separation", 1);
        IReadOnlyList<(string Label, string Value)> rows = StatsRows.Build(stats, progress, world.PlayedSeconds, world.Difficulty.Name);
        foreach ((string label, string value) in rows)
        {
            Label name = UiKit.Label(label, 11, UiKit.Muted);
            name.CustomMinimumSize = new Vector2(150, 0);
            left.AddChild(name);
            left.AddChild(UiKit.Label(value, 11, UiKit.Text));
        }

        columns.AddChild(left);
        if (progress.KindKills.Count > 0)
        {
            VBoxContainer right = new() { CustomMinimumSize = new Vector2(190, 0) };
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
        if (earned.Count == 0)
        {
            list.AddChild(UiKit.Label("Nothing earned yet.", 11, UiKit.Muted));
        }

        foreach (Achievement achievement in earned)
        {
            HBoxContainer line = new();
            line.AddThemeConstantOverride("separation", 8);
            Label mark = UiKit.Label("*", 12, goldColor);
            mark.CustomMinimumSize = new Vector2(10, 0);
            line.AddChild(mark);
            Label name = UiKit.Label(achievement.Name, 12, goldColor, true);
            name.CustomMinimumSize = new Vector2(150, 0);
            line.AddChild(name);
            Label description = UiKit.Label(achievement.Description, 10, UiKit.Text);
            description.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            line.AddChild(description);
            list.AddChild(line);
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
            entry.AddChild(WrappedLabel(hint.Text, 11, UiKit.Text, 510));
            list.AddChild(entry);
        }

        return ScrollBox(list);
    }
}
