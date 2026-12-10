namespace Markwardt.ZombieSurvival;

/// <summary>The skills page: a card for each of the five skills with its level, a segmented bar, the experience, what the level gives and the two perks.</summary>
public sealed class SkillsPage(MenuContext context) : MenuPage(context)
{
    /// <inheritdoc/>
    public override MenuTab Tab => MenuTab.Skills;

    /// <inheritdoc/>
    public override Control Build()
    {
        VBoxContainer page = Stack(5);
        List<SkillKind> shown = [.. Enum.GetValues<SkillKind>().Where(k => SkillRules.Shown(World.Skills.Xp(k)))];
        foreach (SkillKind kind in shown)
        {
            page.AddChild(new FocusPane(BuildCard(kind)));
        }

        if (shown.Count == 0)
        {
            page.AddChild(new FocusPane(MenuTheme.EmptyState("skills", "Nothing practiced yet. A skill shows here once you start doing it.")));
            return page;
        }

        page.AddChild(MenuTheme.Paragraph("Skills grow by doing. Each level gives a small bonus, and levels 3, 5, 8 and 10 unlock a perk.", 10, MenuTheme.Muted));
        return page;
    }

    private Control BuildCard(SkillKind kind)
    {
        int xp = World.Skills.Xp(kind);
        int level = World.Skills.Level(kind);
        (int into, int needed) = SkillRules.Progress(xp);
        bool max = level >= SkillRules.MaxLevel;
        VBoxContainer card = Stack(2);
        HBoxContainer top = Row(8);
        Label name = UiKit.Label(SkillRules.Name(kind), 14, MenuTheme.Brass, true);
        name.CustomMinimumSize = new Vector2(Compact ? 90 : 110, 0);
        top.AddChild(name);
        top.AddChild(UiKit.Label($"Level {level}", 13, max ? MenuTheme.Good : MenuTheme.Text));
        top.AddChild(new SegmentBar(max ? MenuTheme.Good : new Color(0.85f, 0.62f, 0.25f), SkillRules.MaxLevel, new Vector2(Compact ? 80 : 130, 9), level / (float)SkillRules.MaxLevel) { SizeFlagsVertical = Control.SizeFlags.ShrinkCenter });
        Label experience = UiKit.Label(needed == 0 ? $"{xp} xp  MAX" : $"{into} / {needed} xp", 11, MenuTheme.Muted, false, HorizontalAlignment.Right);
        experience.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        top.AddChild(experience);
        card.AddChild(top);
        if (needed > 0)
        {
            StatBar bar = new(new Color(0.85f, 0.62f, 0.25f), new Vector2(0, 3)) { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
            bar.SetFraction(into / (float)needed);
            card.AddChild(bar);
        }

        card.AddChild(MenuTheme.Paragraph($"{SkillRules.Summary(kind, level)}.  {SkillRules.Blurb(kind)}", 10, MenuTheme.Muted));
        BoxContainer perks = Compact ? new VBoxContainer() : new HBoxContainer();
        perks.AddThemeConstantOverride("separation", 8);
        foreach (SkillPerk perk in SkillRules.ShownPerks(kind, level))
        {
            bool unlocked = SkillRules.Unlocked(level, perk.Level);
            Label label = MenuTheme.Paragraph($"Lv{perk.Level} {perk.Name}: {perk.Description}", 10, unlocked ? MenuTheme.Good : MenuTheme.Faint);
            label.SizeFlagsStretchRatio = 1f;
            perks.AddChild(label);
        }

        card.AddChild(perks);
        return MenuTheme.Card(card, max ? MenuTheme.Good.Darkened(0.3f) : MenuTheme.Rust.Darkened(0.2f));
    }
}
