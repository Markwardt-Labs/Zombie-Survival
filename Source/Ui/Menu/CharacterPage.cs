namespace Markwardt.ZombieSurvival;

/// <summary>The character page: portrait, condition bars, statuses with plain descriptions, gear, skills and the record of the run, plus the appearance editor.</summary>
public sealed class CharacterPage(MenuContext context) : MenuPage(context)
{
    private AppearancePage? editor;

    /// <inheritdoc/>
    public override MenuTab Tab => MenuTab.Character;

    /// <inheritdoc/>
    public override bool OwnScroll => editor != null;

    /// <summary>Gets whether the appearance editor is showing instead of the character sheet.</summary>
    public bool Editing => editor != null;

    /// <summary>Opens the appearance editor.</summary>
    public void BeginCustomize()
    {
        editor = new AppearancePage(Context, Finish);
        Refresh();
    }

    /// <summary>Gets the editor page while it is open, for automated runs.</summary>
    public AppearancePage? Editor => editor;

    /// <inheritdoc/>
    public override Control Build()
    {
        if (editor != null)
        {
            return editor.Build();
        }

        PlayerActor local = World.Local;
        VBoxContainer page = Stack(8);
        HBoxContainer top = new();
        top.AddThemeConstantOverride("separation", 14);
        top.AddChild(BuildPortrait(local));
        VBoxContainer right = Stack(5);
        right.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        right.AddChild(MenuTheme.SectionHeader("Condition"));
        float health = Math.Clamp(local.Health / World.MaxHealthNow, 0f, 1f);
        right.AddChild(MenuTheme.BarRow(MenuIcons.Named("heart"), "Health", health, health < 0.25f ? MenuTheme.Blood : new Color(0.8f, 0.3f, 0.25f), $"{local.Health:0} / {World.MaxHealthNow:0}  {CharacterModel.HealthWord(health)}", 12, Compact ? 58 : 110));
        right.AddChild(MenuTheme.BarRow(MenuIcons.Named("bolt"), "Stamina", Math.Clamp(local.Stamina / PlayerActor.MaxStamina, 0f, 1f), new Color(0.85f, 0.7f, 0.25f), $"{local.Stamina:0} / {PlayerActor.MaxStamina:0}", 12, Compact ? 58 : 110));
        right.AddChild(MenuTheme.BarRow(MenuIcons.Named("shield"), "Armor", World.ArmorStopped / ArmorRules.MaxReduction, new Color(0.55f, 0.7f, 0.85f), $"stops {World.ArmorStopped * 100f:0}% of damage", 12, Compact ? 58 : 110));
        SurvivalState body = World.Survival;
        right.AddChild(NeedRow("hungry", "Food", body.Food, SurvivalRules.HungryAt, new Color(0.78f, 0.55f, 0.28f)));
        right.AddChild(NeedRow("thirsty", "Water", body.Water, SurvivalRules.ThirstyAt, new Color(0.35f, 0.6f, 0.85f)));
        right.AddChild(NeedRow("tired", "Rest", body.Rest, SurvivalRules.TiredAt, new Color(0.62f, 0.52f, 0.8f)));
        bool uneasy = body.Temperature <= SurvivalRules.ColdAt || body.Temperature >= SurvivalRules.HotAt;
        right.AddChild(MenuTheme.BarRow(MenuIcons.Named(body.Temperature > 0f ? "hot" : "cold"), "Warmth", (body.Temperature + 100f) / 200f, uneasy ? MenuTheme.Warn : MenuTheme.Good, CharacterModel.WarmthWord(body.Temperature), 12, Compact ? 58 : 110));
        foreach (StatusLine status in CharacterModel.Statuses(World.Illness.Sick, World.Illness.SickLeft, health, body.Signs).Concat(CharacterModel.Needs(body)).Concat(CharacterModel.Conditions(World.Vitals)))
        {
            right.AddChild(StatusCard(status));
        }

        top.AddChild(right);
        page.AddChild(top);
        page.AddChild(MenuTheme.SectionHeader("Gear"));
        page.AddChild(BuildGear(local));
        if (Enum.GetValues<SkillKind>().Any(k => SkillRules.Shown(World.Skills.Xp(k))))
        {
            page.AddChild(MenuTheme.SectionHeader("Skills"));
            page.AddChild(BuildSkills());
        }

        IReadOnlyList<(string Label, string Value)> record = StatsRows.Record(World.Campaign.Stats, World.Progress, World.PlayedSeconds);
        if (record.Count > 0)
        {
            page.AddChild(MenuTheme.SectionHeader("Record"));
            page.AddChild(BuildRecord(record));
        }

        return page;
    }

    private Control NeedRow(string icon, string name, float value, float low, Color color)
        => MenuTheme.BarRow(MenuIcons.Named(icon), name, value / 100f, value <= low ? MenuTheme.Warn : color, $"{Math.Ceiling(value):0}%", 12, Compact ? 58 : 110);

    private void Finish()
    {
        editor = null;
        Refresh();
    }

    private Control BuildPortrait(PlayerActor local)
    {
        VBoxContainer column = Stack(4);
        column.CustomMinimumSize = new Vector2(Compact ? 112 : 132, 0);
        CharacterPreview preview = new(local.Look, Compact ? 1.9f : 2.2f, local.Weapon) { SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter };
        column.AddChild(preview);
        column.AddChild(UiKit.Label(local.DisplayName, 14, MenuTheme.Brass, true, HorizontalAlignment.Center));
        column.AddChild(UiKit.Label(CharacterModel.LookSummary(local.Look), 10, MenuTheme.Muted, false, HorizontalAlignment.Center));
        HBoxContainer badges = new() { Alignment = BoxContainer.AlignmentMode.Center };
        badges.AddChild(MenuTheme.Badge(World.Difficulty.Name, MenuTheme.Rust.Lightened(0.2f)));
        column.AddChild(badges);
        column.AddChild(UiKit.Button("Change appearance", BeginCustomize, 0, 22));
        return column;
    }

    private static Control StatusCard(StatusLine status)
    {
        Color color = MenuTheme.SeverityColor(status.Severity);
        VBoxContainer lines = Stack(1);
        lines.AddChild(UiKit.Label(status.Name, 12, color, true));
        lines.AddChild(MenuTheme.Paragraph(status.Text, 11, MenuTheme.Text));
        if (status.Icon.Length == 0)
        {
            return MenuTheme.Card(lines, color.Darkened(0.2f));
        }

        HBoxContainer row = new() { MouseFilter = Control.MouseFilterEnum.Ignore };
        row.AddThemeConstantOverride("separation", 6);
        TextureRect icon = MenuTheme.IconRect(MenuIcons.Named(status.Icon), 16);
        icon.SizeFlagsVertical = Control.SizeFlags.ShrinkBegin;
        row.AddChild(icon);
        lines.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        row.AddChild(lines);
        return MenuTheme.Card(row, color.Darkened(0.2f));
    }

    private Control BuildGear(PlayerActor local)
    {
        Inventory bag = local.Bag;
        VBoxContainer lines = Stack(3);
        ItemStack? held = bag.Equipped;
        if (held == null)
        {
            lines.AddChild(MenuTheme.StatRow("Weapon", "Fists", MenuTheme.Muted, MenuIcons.Named("skull")));
        }
        else
        {
            ItemDef def = held.Def;
            string detail = RangedRules.Of(held.Id) is { } spec ? $"shot {spec.Damage:0}, {held.Loaded} loaded" : $"damage {def.Damage:0}, reach {InventoryModel.Meters(def.Reach)}";
            lines.AddChild(MenuTheme.StatRow("Weapon", $"{def.Name}  {detail}", MenuTheme.Text, ArtLibrary.ItemIcon(held)));
            List<string> mods = ModRules.Parse(held.Mods);
            if (mods.Count > 0)
            {
                lines.AddChild(MenuTheme.StatRow("Mods", ModRules.Describe(held.Mods), MenuTheme.Brass));
            }
        }

        foreach (ArmorSlot part in Enum.GetValues<ArmorSlot>())
        {
            ItemStack? piece = bag.Worn[ArmorRules.IndexOf(part)];
            ArmorDef? armor = piece == null ? null : ArmorRules.Of(piece.Id);
            lines.AddChild(piece == null || armor == null ? MenuTheme.StatRow(part.ToString(), "nothing worn", MenuTheme.Faint) : MenuTheme.StatRow(part.ToString(), $"{piece.Def.Name}  stops {armor.Reduction * 100f:0}%", MenuTheme.Text, ArtLibrary.ItemIcon(piece.Id)));
        }

        lines.AddChild(MenuTheme.StatRow("Bag", $"{InventoryModel.Used(bag)} of {Inventory.SlotCount} slots used", MenuTheme.Text));
        return lines;
    }

    private Control BuildSkills()
    {
        VBoxContainer lines = Stack(3);
        foreach (SkillKind kind in Enum.GetValues<SkillKind>().Where(k => SkillRules.Shown(World.Skills.Xp(k))))
        {
            int level = World.Skills.Level(kind);
            HBoxContainer row = Row(6);
            Label name = UiKit.Label(SkillRules.Name(kind), 12, MenuTheme.Text);
            name.CustomMinimumSize = new Vector2(Compact ? 74 : 92, 0);
            row.AddChild(name);
            row.AddChild(new SegmentBar(level >= SkillRules.MaxLevel ? MenuTheme.Good : new Color(0.85f, 0.62f, 0.25f), SkillRules.MaxLevel, new Vector2(Compact ? 70 : 100, 8), level / (float)SkillRules.MaxLevel) { SizeFlagsVertical = Control.SizeFlags.ShrinkCenter });
            row.AddChild(UiKit.Label($"Lv {level}", 12, level >= SkillRules.MaxLevel ? MenuTheme.Good : MenuTheme.Text));
            foreach (SkillPerk perk in SkillRules.Perks(kind).Where(p => SkillRules.Unlocked(level, p.Level)))
            {
                row.AddChild(MenuTheme.Badge(perk.Name, MenuTheme.Good));
            }

            lines.AddChild(row);
        }

        return lines;
    }

    private Control BuildRecord(IReadOnlyList<(string Label, string Value)> rows)
    {
        GridContainer grid = new() { Columns = Compact ? 1 : 2 };
        grid.AddThemeConstantOverride("h_separation", 24);
        grid.AddThemeConstantOverride("v_separation", 2);
        foreach ((string label, string value) in rows)
        {
            Control row = MenuTheme.StatRow(label, value);
            row.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            grid.AddChild(row);
        }

        return grid;
    }
}
