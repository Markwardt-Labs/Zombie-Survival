namespace Markwardt.ZombieSurvival;

/// <summary>Builds the content of the craft and services panels: the rows of a board with their costs as item chips, what they do, the uses left of the day as pips and a button. The craft panel adds the bench beside the rows with the weapon and armor that are worked on.</summary>
public static class ServicesView
{
    /// <summary>Builds the content for a board. <paramref name="take"/> is called with the entry the player takes.</summary>
    public static PanelContent Build(PanelArgs args, ServiceBoard board, BenchModel? bench, string quote, string summary, Color summaryColor, Func<string, int> have, Action<ServiceEntry> take)
    {
        VBoxContainer list = new() { MouseFilter = Control.MouseFilterEnum.Ignore };
        list.AddThemeConstantOverride("separation", 3);
        PanelContent content = new() { Main = list, Quote = quote, Summary = summary, SummaryColor = summaryColor };
        bool titled = board.Sections.Count > 1 || board.Kind == PanelKind.Services;
        if (bench != null && !args.Columns)
        {
            list.AddChild(Bench(bench, true));
        }

        foreach (ServiceSection section in board.Sections)
        {
            if (titled)
            {
                list.AddChild(PanelParts.Header(section.Title));
            }

            if (section.Quote.Length > 0 && section.Quote != quote)
            {
                list.AddChild(PanelParts.Quote(section.Quote, 9));
            }

            foreach (ServiceEntry entry in section.Entries)
            {
                list.AddChild(Row(content, entry, have, take));
            }
        }

        if (content.Rows.Count == 0)
        {
            list.AddChild(PanelParts.Quote("Nothing to offer you right now."));
        }

        if (bench != null && args.Columns)
        {
            content.Side = Bench(bench, false);
        }

        return content;
    }

    private static Control Row(PanelContent content, ServiceEntry entry, Func<string, int> have, Action<ServiceEntry> take)
    {
        int number = content.Rows.Count + 1;
        PickRow line = new(true, 3) { Enabled = entry.Enabled, Use = () => take(entry) };
        content.Rows.Add(line);
        VBoxContainer rows = new() { MouseFilter = Control.MouseFilterEnum.Ignore };
        rows.AddThemeConstantOverride("separation", 1);
        line.AddChild(rows);
        HBoxContainer top = new() { MouseFilter = Control.MouseFilterEnum.Ignore };
        top.AddThemeConstantOverride("separation", 5);
        rows.AddChild(top);
        if (number <= 9)
        {
            top.AddChild(PanelParts.Badge(number, false, entry.Enabled));
        }

        top.AddChild(entry.Effect != null || entry.Gains.Count == 0 ? PanelParts.Glyph(PanelParts.GlyphOf(entry.Effect), 20f) : PanelParts.Icon(entry.Gains[0].Item, 20f));
        VBoxContainer text = new() { MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(40f, 0f) };
        text.AddThemeConstantOverride("separation", 0);
        text.AddChild(PanelParts.Fit(entry.Title, 12, MenuTheme.Text));
        string detail = entry.Detail.Length > 0 ? entry.Detail : entry.Gains.Count > 0 ? string.Join(", ", entry.Gains.Select(g => $"{g.Count} {SocialVisualRules.Counted(ItemCatalog.Get(g.Item).Name.ToLowerInvariant(), g.Count)}")) : string.Empty;
        if (detail.Length > 0)
        {
            Label sub = PanelParts.Quote(detail, 9);
            sub.MouseFilter = Control.MouseFilterEnum.Ignore;
            text.AddChild(sub);
        }

        top.AddChild(text);
        Button button = UiKit.Button(ButtonText(entry), () => take(entry), 46, 22);
        button.Disabled = !entry.Enabled;
        button.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
        UiKit.SetSize(button, 11);
        top.AddChild(button);
        bool anyCost = entry.Costs.Count > 0;
        if (anyCost || entry.PerDay > 0)
        {
            HBoxContainer foot = new() { MouseFilter = Control.MouseFilterEnum.Ignore };
            foot.AddThemeConstantOverride("separation", 6);
            foot.AddChild(new Control { CustomMinimumSize = new Vector2(39f, 0f), MouseFilter = Control.MouseFilterEnum.Ignore });
            foreach (ItemAmount cost in entry.Costs)
            {
                foot.AddChild(PanelParts.Chip(cost.Item, cost.Count, have(cost.Item), true));
            }

            foot.AddChild(new Control { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, MouseFilter = Control.MouseFilterEnum.Ignore });
            if (entry.PerDay > 0)
            {
                Pips pips = new(entry.PerDay, entry.Left, MenuTheme.Brass) { TooltipText = PanelText.Uses(entry.Left, entry.PerDay), MouseFilter = Control.MouseFilterEnum.Pass, SizeFlagsVertical = Control.SizeFlags.ShrinkCenter };
                foot.AddChild(pips);
            }

            rows.AddChild(foot);
        }

        if (!entry.Enabled && entry.Reason != null)
        {
            Label reason = PanelParts.Quote(entry.Reason, 9);
            reason.AddThemeColorOverride("font_color", PanelParts.Short);
            reason.MouseFilter = Control.MouseFilterEnum.Ignore;
            rows.AddChild(reason);
        }

        line.Dim(!entry.Enabled);
        return line;
    }

    private static string ButtonText(ServiceEntry entry)
        => entry.Effect switch
        {
            DialogueEffectKind.Mod => "Fit",
            DialogueEffectKind.Repair => "Repair",
            DialogueEffectKind.Mend => "Mend",
            DialogueEffectKind.Wager => "Bet",
            DialogueEffectKind.Hint => "Read",
            DialogueEffectKind.Reveal => "Ask",
            _ => "Use",
        };

    private static Control Bench(BenchModel bench, bool compact)
    {
        PanelContainer card = new() { MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsVertical = Control.SizeFlags.ShrinkBegin };
        card.AddThemeStyleboxOverride("panel", MenuTheme.CardBox(MenuTheme.Rust.Darkened(0.1f)));
        VBoxContainer box = new() { MouseFilter = Control.MouseFilterEnum.Ignore };
        box.AddThemeConstantOverride("separation", 3);
        card.AddChild(box);
        if (!compact)
        {
            box.AddChild(PanelParts.Header("On the bench"));
        }

        HBoxContainer weapon = new() { MouseFilter = Control.MouseFilterEnum.Ignore };
        weapon.AddThemeConstantOverride("separation", 5);
        if (bench.Item != null)
        {
            weapon.AddChild(PanelParts.Icon(bench.Item, compact ? 22f : 28f));
        }

        VBoxContainer words = new() { MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(40f, 0f) };
        words.AddThemeConstantOverride("separation", 1);
        Label line = PanelParts.Quote(bench.WeaponLine, 10);
        line.AddThemeColorOverride("font_color", bench.Item == null ? MenuTheme.Muted : MenuTheme.Text);
        words.AddChild(line);
        if (bench.Item != null)
        {
            words.AddChild(Bar(1f - bench.Wear));
            words.AddChild(PanelParts.Quote(compact ? $"{bench.ModLine}. {bench.ArmorLine}" : bench.ModLine, 9));
        }

        weapon.AddChild(words);
        box.AddChild(weapon);
        if (!compact || bench.Item == null)
        {
            box.AddChild(PanelParts.Quote(bench.ArmorLine, 9));
        }

        if (bench.ArmorPieces > 0 && !compact)
        {
            box.AddChild(Bar(1f - bench.ArmorWear));
        }

        return card;
    }

    private static Control Bar(float fraction)
    {
        Control bar = new() { CustomMinimumSize = new Vector2(40f, 5f), MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        float share = Math.Clamp(fraction, 0f, 1f);
        Color fill = share > 0.6f ? MenuTheme.Good : share > 0.3f ? MenuTheme.Warn : MenuTheme.Blood;
        bar.Draw += () =>
        {
            bar.DrawRect(new Rect2(Vector2.Zero, bar.Size), MenuTheme.Ink);
            bar.DrawRect(new Rect2(1f, 1f, Math.Max(0f, (bar.Size.X - 2f) * share), bar.Size.Y - 2f), fill);
            bar.DrawRect(new Rect2(Vector2.Zero, bar.Size), MenuTheme.Rust.Darkened(0.3f), false, 1f);
        };
        return bar;
    }
}
