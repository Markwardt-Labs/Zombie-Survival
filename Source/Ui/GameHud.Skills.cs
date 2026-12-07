namespace Markwardt.ZombieSurvival;

public partial class GameHud
{
    private static readonly Color perkColor = new(0.6f, 0.95f, 0.6f);

    /// <summary>Opens or closes the panel of the five skills.</summary>
    public void ToggleSkills()
    {
        if (openPanel is { Title: "Skills" })
        {
            ClosePanel();
        }
        else if (openPanel == null)
        {
            Open(new ModalPanel("Skills", BuildSkills, ClosePanel));
        }
    }

    /// <summary>Redraws the skills panel if it is open.</summary>
    public void RefreshSkills()
    {
        if (openPanel is { Title: "Skills" })
        {
            openPanel.Refresh();
        }
    }

    private Control BuildSkills(ModalPanel panel)
    {
        VBoxContainer box = new() { CustomMinimumSize = new Vector2(540, 0) };
        box.AddThemeConstantOverride("separation", 5);
        foreach (SkillKind kind in Enum.GetValues<SkillKind>())
        {
            box.AddChild(SkillRow(kind));
        }

        box.AddChild(UiKit.Label("Skills grow by doing. Each level gives a small bonus, and levels 5 and 10 unlock a perk.", 10, UiKit.Muted));
        return box;
    }

    private Control SkillRow(SkillKind kind)
    {
        int xp = world.Skills.Xp(kind);
        int level = world.Skills.Level(kind);
        (int into, int needed) = SkillRules.Progress(xp);
        VBoxContainer row = new();
        row.AddThemeConstantOverride("separation", 1);
        HBoxContainer top = new();
        top.AddThemeConstantOverride("separation", 8);
        Label name = UiKit.Label(SkillRules.Name(kind), 14, UiKit.Accent, true);
        name.CustomMinimumSize = new Vector2(120, 0);
        top.AddChild(name);
        Label levelLabel = UiKit.Label($"Level {level}", 13, level >= SkillRules.MaxLevel ? perkColor : UiKit.Text);
        levelLabel.CustomMinimumSize = new Vector2(60, 0);
        top.AddChild(levelLabel);
        StatBar bar = new(new Color(0.85f, 0.62f, 0.25f), new Vector2(220, 9)) { SizeFlagsVertical = Control.SizeFlags.ShrinkCenter };
        bar.SetFraction(needed == 0 ? 1f : into / (float)needed);
        top.AddChild(bar);
        top.AddChild(UiKit.Label(needed == 0 ? $"{xp} xp  MAX" : $"{into} / {needed} xp", 11, UiKit.Muted));
        row.AddChild(top);
        row.AddChild(UiKit.Label($"{SkillRules.Summary(kind, level)}.  {SkillRules.Blurb(kind)}", 10, UiKit.Muted));
        HBoxContainer perks = new();
        perks.AddThemeConstantOverride("separation", 8);
        foreach (SkillPerk perk in SkillRules.Perks(kind))
        {
            bool unlocked = SkillRules.Unlocked(level, perk.Level);
            Label label = UiKit.Label($"Lv{perk.Level} {perk.Name}: {perk.Description}", 10, unlocked ? perkColor : new Color(0.45f, 0.42f, 0.42f));
            label.CustomMinimumSize = new Vector2(266, 0);
            perks.AddChild(label);
        }

        row.AddChild(perks);
        return row;
    }
}
