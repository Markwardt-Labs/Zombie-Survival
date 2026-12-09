namespace Markwardt.ZombieSurvival;

/// <summary>The crafting page: recipes grouped by category with filters, and for the chosen one its ingredients with what the bag holds, the station it needs and a Make button. Recipes are made at the base.</summary>
public sealed class CraftingPage(MenuContext context) : MenuPage(context)
{
    private string? selectedId;

    private string? category;

    private bool readyOnly;

    private string? item;

    /// <inheritdoc/>
    public override MenuTab Tab => MenuTab.Crafting;

    /// <inheritdoc/>
    public override bool OwnScroll => !Compact;

    /// <summary>Gets the filter in effect.</summary>
    public CraftFilter Filter => new(category, readyOnly, item);

    /// <summary>Shows only the recipes that use or make an item.</summary>
    public void ShowItem(string? id)
    {
        item = id;
        category = null;
        selectedId = null;
        Refresh();
    }

    /// <summary>Selects a recipe by output id.</summary>
    public void Select(string? id)
    {
        selectedId = id;
        Refresh();
    }

    /// <summary>Sets the category and ready filters.</summary>
    public void SetFilter(string? newCategory, bool ready)
    {
        category = newCategory;
        readyOnly = ready;
        Refresh();
    }

    /// <inheritdoc/>
    public override Control Build()
    {
        IReadOnlyList<CraftEntry> entries = CraftingModel.Build(World.KnownRecipes(), World.CraftBlocker, World.Local.Bag.CountOf);
        IReadOnlyList<CraftGroup> groups = CraftingModel.Group(entries, Filter);
        VBoxContainer page = Stack(5);
        page.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
        if (DiscoveryRules.ShowFilters(entries.Count) || item != null)
        {
            page.AddChild(BuildFilters(entries));
        }
        else
        {
            category = null;
            readyOnly = false;
        }

        page.AddChild(BuildStatus(entries));
        CraftEntry? chosen = entries.FirstOrDefault(e => e.Recipe.Id == selectedId);
        if (Compact)
        {
            page.AddChild(BuildList(groups, chosen));
            return page;
        }

        HBoxContainer body = Row(10);
        body.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
        ScrollContainer list = Scroller("list", BuildList(groups, null));
        list.SizeFlagsStretchRatio = 1.15f;
        body.AddChild(list);
        ScrollContainer detail = Scroller("detail", chosen == null ? MenuTheme.Paragraph("Pick a recipe to see what it needs.", 12, MenuTheme.Muted) : BuildDetail(chosen));
        detail.SizeFlagsStretchRatio = 1f;
        body.AddChild(detail);
        page.AddChild(body);
        return page;
    }

    private Control BuildFilters(IReadOnlyList<CraftEntry> entries)
    {
        HFlowContainer chips = new();
        chips.AddThemeConstantOverride("h_separation", 3);
        chips.AddThemeConstantOverride("v_separation", 3);
        chips.AddChild(MenuTheme.Selected(UiKit.Button("All", () => SetFilter(null, readyOnly), 0, Compact ? 18 : 20), category == null));
        foreach (string each in CraftingModel.Categories.Where(c => entries.Any(e => e.Category == c)))
        {
            string name = each;
            chips.AddChild(MenuTheme.Selected(UiKit.Button(name, () => SetFilter(name, readyOnly), 0, Compact ? 18 : 20), category == name));
        }

        chips.AddChild(UiKit.Check("Can make now", readyOnly, value => SetFilter(category, value)));
        if (item != null)
        {
            chips.AddChild(MenuTheme.Selected(UiKit.Button($"Only {ItemCatalog.Get(item).Name}  x", () => ShowItem(null), 0, 20), true));
        }

        return chips;
    }

    private Control BuildStatus(IReadOnlyList<CraftEntry> entries)
    {
        bool atBase = World.CurrentBuilding >= 0 && World.CurrentBuilding == World.Campaign.Base;
        string text = CraftingModel.StatusText(atBase, World.Campaign.Base >= 0, CraftingModel.ReadyCount(entries));
        Label label = MenuTheme.Paragraph(text, 11, atBase ? MenuTheme.Good : MenuTheme.Warn);
        return label;
    }

    private Control BuildList(IReadOnlyList<CraftGroup> groups, CraftEntry? inline)
    {
        VBoxContainer list = Stack(2);
        list.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        if (groups.Count == 0)
        {
            list.AddChild(MenuTheme.Paragraph(item == null && category == null && !readyOnly ? "You do not know a recipe yet." : "No recipe matches the filter.", 12, MenuTheme.Muted));
        }

        foreach (CraftGroup group in groups)
        {
            list.AddChild(MenuTheme.SectionHeader(group.Category));
            foreach (CraftEntry entry in group.Entries)
            {
                list.AddChild(Row(entry));
                if (inline != null && inline.Recipe.Id == entry.Recipe.Id)
                {
                    list.AddChild(MenuTheme.Card(BuildDetail(entry), MenuTheme.Brass, true));
                }
            }
        }

        return list;
    }

    private Control Row(CraftEntry entry)
    {
        string id = entry.Recipe.Id;
        bool on = selectedId == id;
        Button button = UiKit.Button(entry.Recipe.Count > 1 ? $"{entry.Output.Name} x{entry.Recipe.Count}" : entry.Output.Name, () => Select(on ? null : id), 0, 22);
        button.Icon = ArtLibrary.ItemIcon(entry.Output.Id);
        button.ExpandIcon = false;
        button.Alignment = HorizontalAlignment.Left;
        button.ClipText = true;
        button.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
        button.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        button.AddThemeConstantOverride("icon_max_width", 20);
        button.AddThemeColorOverride("font_color", entry.State switch { CraftState.Ready => MenuTheme.Text, CraftState.Missing => MenuTheme.Warn, _ => MenuTheme.Faint });
        button.TooltipText = $"{entry.Output.Description}\n{string.Join(", ", entry.Lines.Select(l => $"{l.Need} {l.Name}"))}";
        MenuTheme.Selected(button, on);
        HBoxContainer row = Row(4);
        row.AddChild(button);
        (string text, Color color) = entry.State switch
        {
            CraftState.Ready => ("Ready", MenuTheme.Good),
            CraftState.Missing => ("Short", MenuTheme.Warn),
            _ => ("Locked", MenuTheme.Blood),
        };
        Control badge = MenuTheme.Badge(text, color);
        badge.CustomMinimumSize = new Vector2(44, 0);
        badge.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
        row.AddChild(badge);
        return row;
    }

    private Control BuildDetail(CraftEntry entry)
    {
        VBoxContainer box = Stack(4);
        box.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        HBoxContainer title = Row(6);
        title.AddChild(MenuTheme.IconRect(ArtLibrary.ItemIcon(entry.Output.Id), 24));
        Label name = UiKit.Label(entry.Recipe.Count > 1 ? $"{entry.Output.Name} x{entry.Recipe.Count}" : entry.Output.Name, 15, MenuTheme.Brass, true);
        name.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        name.ClipText = true;
        name.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
        title.AddChild(name);
        box.AddChild(title);
        box.AddChild(MenuTheme.Paragraph(entry.Output.Description, 11, MenuTheme.Text));
        box.AddChild(MenuTheme.SectionHeader("Ingredients"));
        foreach (CraftLine line in entry.Lines)
        {
            HBoxContainer row = Row(5);
            row.AddChild(MenuTheme.IconRect(ArtLibrary.ItemIcon(line.Id), 20));
            Label label = UiKit.Label(line.Name, 12, line.Enough ? MenuTheme.Text : MenuTheme.Muted);
            label.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            label.ClipText = true;
            label.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
            row.AddChild(label);
            row.AddChild(UiKit.Label($"{line.Have} / {line.Need}", 12, line.Enough ? MenuTheme.Good : MenuTheme.Blood, false, HorizontalAlignment.Right));
            box.AddChild(row);
        }

        box.AddChild(MenuTheme.SectionHeader("Needs"));
        bool atBase = World.CurrentBuilding >= 0 && World.CurrentBuilding == World.Campaign.Base;
        box.AddChild(MenuTheme.StatRow("Place", "The base", atBase ? MenuTheme.Good : MenuTheme.Blood));
        Recipe recipe = entry.Recipe;
        if (entry.Station != null)
        {
            box.AddChild(MenuTheme.StatRow("Station", entry.Station, World.Campaign.HasProject(recipe.Station!) ? MenuTheme.Good : MenuTheme.Blood));
        }

        if (recipe.Source is { } source)
        {
            box.AddChild(MenuTheme.StatRow("Source", SourceCatalog.Of(source).Name, World.Campaign.IsConnected(source) ? MenuTheme.Good : MenuTheme.Blood));
        }

        if (recipe.Engineers > 0)
        {
            box.AddChild(MenuTheme.StatRow("Engineers", $"{World.EngineersWorking} of {recipe.Engineers} working", World.EngineersWorking >= recipe.Engineers ? MenuTheme.Good : MenuTheme.Blood));
        }

        string? reason = CraftingModel.Reason(entry);
        if (reason != null)
        {
            box.AddChild(MenuTheme.Paragraph(reason, 11, entry.State == CraftState.Missing ? MenuTheme.Warn : MenuTheme.Blood));
        }

        string id = recipe.Id;
        Button make = UiKit.Button("Make", () => World.CraftSkilled(id), 90, 24);
        make.Disabled = entry.State != CraftState.Ready;
        make.TooltipText = reason ?? "Make it from the bag";
        box.AddChild(make);
        return box;
    }
}
