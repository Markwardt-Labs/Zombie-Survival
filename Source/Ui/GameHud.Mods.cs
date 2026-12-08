namespace Markwardt.ZombieSurvival;

public partial class GameHud
{
    /// <summary>Opens the base panel on its Modify tab, for automated runs.</summary>
    public void OpenBaseMods()
        => SelectBaseTab(2);

    // The Modify tab: the held weapon, the mods it carries and the mods that can be fitted, paid from the bag.
    private Control BuildMods()
    {
        VBoxContainer box = new() { CustomMinimumSize = new Vector2(MenuMetrics.Fit(610), 0) };
        box.AddThemeConstantOverride("separation", 4);
        ItemStack? held = world.Local.Bag.Equipped;
        if (held == null)
        {
            box.AddChild(UiKit.Label("Hold a weapon first: press its number key, then open this tab.", 12, UiKit.Danger));
        }
        else
        {
            HBoxContainer title = new();
            title.AddThemeConstantOverride("separation", 6);
            title.AddChild(new TextureRect { Texture = ArtLibrary.ItemIcon(held.Id), CustomMinimumSize = new Vector2(24, 24), ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered, TextureFilter = CanvasItem.TextureFilterEnum.Nearest });
            List<string> fitted = ModRules.Parse(held.Mods);
            title.AddChild(UiKit.Label($"{held.Def.Name}   mods {fitted.Count} of {ModRules.MaxMods}: {(fitted.Count == 0 ? "none" : ModRules.Describe(held.Mods))}", 13, UiKit.Accent));
            box.AddChild(title);
        }

        VBoxContainer rows = new() { CustomMinimumSize = new Vector2(MenuMetrics.Fit(590), 0) };
        rows.AddThemeConstantOverride("separation", 3);
        foreach (WeaponMod mod in ModRules.All.Where(world.ModKnown))
        {
            string? blocker = ModRules.Blocker(held, mod, world.Campaign.HasProject, world.Local.Bag.CountOf);
            string cost = string.Join(", ", mod.Cost.Select(c => $"{c.Value} {ItemCatalog.Get(c.Key).Name.ToLowerInvariant()}"));
            HBoxContainer line = new();
            line.AddThemeConstantOverride("separation", 6);
            Label name = UiKit.Label($"{mod.Name}  ({(mod.Melee && mod.Ranged ? "any weapon" : mod.Melee ? "melee" : "guns and bows")})", 12, blocker == null ? UiKit.Text : UiKit.Muted);
            name.CustomMinimumSize = new Vector2(220, 0);
            line.AddChild(name);
            Label effect = UiKit.Label(mod.Description, 11, UiKit.Muted);
            effect.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            line.AddChild(effect);
            string id = mod.Id;
            Button button = UiKit.Button("Fit", () => world.FitMod(id), 40, 20);
            button.Disabled = blocker != null;
            button.TooltipText = blocker ?? cost;
            line.AddChild(button);
            rows.AddChild(line);
            Label detail = UiKit.Label(blocker == null || blocker == "Missing materials" ? cost : $"{blocker}. {cost}", 10, UiKit.Muted);
            detail.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            detail.CustomMinimumSize = new Vector2(580, 0);
            rows.AddChild(detail);
        }

        ScrollContainer scroll = new() { CustomMinimumSize = new Vector2(610, 220), HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        scroll.AddChild(rows);
        box.AddChild(scroll);
        return box;
    }
}
