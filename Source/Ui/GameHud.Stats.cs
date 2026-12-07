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
        root.AddChild(toast);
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

    /// <summary>Returns the heading of the objectives in the survey, with a button that opens the full list.</summary>
    private Control ObjectivesHeader(CampaignState campaign)
    {
        HBoxContainer head = new();
        head.AddThemeConstantOverride("separation", 8);
        Label title = UiKit.Label($"Objectives  ({campaign.Done.Count} of {Objectives.All.Count} done)", 13, UiKit.Muted);
        title.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        head.AddChild(title);
        head.AddChild(UiKit.Button("View all", OpenJournalGoals, 64, 18));
        return head;
    }

    private static string RewardText(Objective objective)
        => string.Join(", ", objective.Reward.Select(r => $"{r.Value} {ItemCatalog.Get(r.Key).Name.ToLowerInvariant()}"));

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

    internal Control BuildGoals()
    {
        CampaignState campaign = world.Campaign;
        int tier = Objectives.OpenTier(campaign.Done);
        int top = Objectives.All.Max(o => o.Tier);
        VBoxContainer list = new() { CustomMinimumSize = new Vector2(MenuMetrics.Fit(524), 0) };
        list.AddThemeConstantOverride("separation", 3);
        List<Objective> open = Objectives.Open(campaign.Done).ToList();
        list.AddChild(UiKit.Label($"{campaign.Done.Count} of {Objectives.All.Count} done.  Tier {tier} of {top} is open: the next tier opens when three quarters of this one are done.", 10, UiKit.Muted));
        if (open.Count == 0)
        {
            list.AddChild(UiKit.Label("Every open objective is done.", 12, perkColor));
        }

        int shownTier = 0;
        foreach (Objective objective in open)
        {
            if (objective.Tier != shownTier)
            {
                shownTier = objective.Tier;
                list.AddChild(UiKit.Label($"Tier {shownTier}", 11, UiKit.Accent, true));
            }

            list.AddChild(GoalRow(objective, campaign));
        }

        return ScrollBox(list);
    }

    private Control GoalRow(Objective objective, CampaignState campaign)
    {
        int value = Math.Min(objective.Target, Objectives.Value(objective.Stat, campaign.Stats));
        VBoxContainer row = new() { CustomMinimumSize = new Vector2(MenuMetrics.Fit(510), 0) };
        row.AddThemeConstantOverride("separation", 0);
        HBoxContainer line = new();
        line.AddThemeConstantOverride("separation", 8);
        Label name = UiKit.Label(objective.Name, 12, UiKit.Text);
        name.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        line.AddChild(name);
        StatBar bar = new(new Color(0.85f, 0.62f, 0.25f), new Vector2(90, 5)) { SizeFlagsVertical = Control.SizeFlags.ShrinkCenter };
        bar.SetFraction(value / (float)objective.Target);
        line.AddChild(bar);
        Label progress = UiKit.Label($"{value} / {objective.Target}", 11, UiKit.Muted, false, HorizontalAlignment.Right);
        progress.CustomMinimumSize = new Vector2(72, 0);
        line.AddChild(progress);
        row.AddChild(line);
        row.AddChild(UiKit.Label($"Reward: {RewardText(objective)}", 9, new Color(0.5f, 0.47f, 0.45f)));
        return row;
    }

    internal Control BuildStats()
    {
        IReadOnlyDictionary<ObjectiveStat, int> stats = world.Campaign.Stats;
        ProgressStats progress = world.Progress;
        int Get(ObjectiveStat stat)
            => stats.GetValueOrDefault(stat);

        HBoxContainer columns = new() { CustomMinimumSize = new Vector2(MenuMetrics.Fit(524), 0) };
        columns.AddThemeConstantOverride("separation", 18);
        GridContainer left = new() { Columns = 2 };
        left.AddThemeConstantOverride("h_separation", 14);
        left.AddThemeConstantOverride("v_separation", 1);
        (string, string)[] rows =
        [
            ("Play time", ProgressRules.FormatTime(world.PlayedSeconds)),
            ("Distance walked", ProgressRules.FormatDistance(progress.Distance)),
            ("Days survived", Get(ObjectiveStat.Nights).ToString(System.Globalization.CultureInfo.InvariantCulture)),
            ("Deaths", progress.Deaths.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            ("Zombies put down", Get(ObjectiveStat.Kills).ToString(System.Globalization.CultureInfo.InvariantCulture)),
            ("Hostile survivors put down", progress.HostileKills.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            ("Guardians killed", $"{Get(ObjectiveStat.ElitesKilled)} of {SourceCatalog.All.Count}"),
            ("Buildings cleared", Get(ObjectiveStat.Cleared).ToString(System.Globalization.CultureInfo.InvariantCulture)),
            ("Containers searched", Get(ObjectiveStat.Searched).ToString(System.Globalization.CultureInfo.InvariantCulture)),
            ("Items crafted", Get(ObjectiveStat.Crafted).ToString(System.Globalization.CultureInfo.InvariantCulture)),
            ("Survivors recruited", (Get(ObjectiveStat.Survivors) + Get(ObjectiveStat.Specialists)).ToString(System.Globalization.CultureInfo.InvariantCulture)),
            ("Requests finished", Get(ObjectiveStat.Requests).ToString(System.Globalization.CultureInfo.InvariantCulture)),
            ("Notes read", $"{Get(ObjectiveStat.Notes)} of {NoteCatalog.Count}"),
            ("Districts visited", $"{Get(ObjectiveStat.Districts)} of {Enum.GetValues<District>().Length}"),
            ("Tunnels crossed", progress.Tunnels.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            ("Hordes survived", Get(ObjectiveStat.Hordes).ToString(System.Globalization.CultureInfo.InvariantCulture)),
            ("Raids repelled", progress.Raids.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            ("Difficulty", world.Difficulty.Name),
        ];
        foreach ((string label, string value) in rows)
        {
            Label name = UiKit.Label(label, 11, UiKit.Muted);
            name.CustomMinimumSize = new Vector2(150, 0);
            left.AddChild(name);
            left.AddChild(UiKit.Label(value, 11, UiKit.Text));
        }

        columns.AddChild(left);
        VBoxContainer right = new() { CustomMinimumSize = new Vector2(190, 0) };
        right.AddThemeConstantOverride("separation", 1);
        right.AddChild(UiKit.Label($"Zombies by kind ({progress.KindsKilled} of {Enum.GetValues<ZombieKind>().Length})", 11, UiKit.Accent, true));
        if (progress.KindKills.Count == 0)
        {
            right.AddChild(UiKit.Label("None put down yet", 11, UiKit.Muted));
        }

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
        list.AddChild(UiKit.Label($"{world.Achievements.Count} of {AchievementCatalog.All.Count} achievements unlocked", 11, UiKit.Muted));
        IReadOnlyDictionary<ObjectiveStat, int> stats = world.Campaign.Stats;
        foreach (Achievement achievement in AchievementCatalog.All.OrderByDescending(a => world.Achievements.Contains(a.Id)))
        {
            bool done = world.Achievements.Contains(achievement.Id);
            HBoxContainer line = new();
            line.AddThemeConstantOverride("separation", 8);
            Label mark = UiKit.Label(done ? "*" : "-", 12, done ? goldColor : UiKit.Muted);
            mark.CustomMinimumSize = new Vector2(10, 0);
            line.AddChild(mark);
            Label name = UiKit.Label(achievement.Name, 12, done ? goldColor : UiKit.Muted, true);
            name.CustomMinimumSize = new Vector2(150, 0);
            line.AddChild(name);
            Label description = UiKit.Label(achievement.Description, 10, done ? UiKit.Text : new Color(0.5f, 0.47f, 0.45f));
            description.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            line.AddChild(description);
            Label progress = UiKit.Label(done ? "Done" : $"{achievement.Progress(stats)} / {achievement.Target}", 10, done ? perkColor : UiKit.Muted, false, HorizontalAlignment.Right);
            progress.CustomMinimumSize = new Vector2(64, 0);
            line.AddChild(progress);
            list.AddChild(line);
        }

        return ScrollBox(list);
    }

    internal Control BuildHints()
    {
        VBoxContainer list = new() { CustomMinimumSize = new Vector2(MenuMetrics.Fit(524), 0) };
        list.AddThemeConstantOverride("separation", 5);
        List<Hint> shown = world.ShownHints();
        list.AddChild(UiKit.Label($"{shown.Count} of {HintPlan.All.Count} hints found. A new one turns up now and then as you play, at most one every four minutes.", 10, UiKit.Muted));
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
