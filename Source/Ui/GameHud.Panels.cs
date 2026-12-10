namespace Markwardt.ZombieSurvival;

public partial class GameHud
{
    /// <summary>Gets how many pixels taller the open panel wants to be than the screen, or zero.</summary>
    public float PanelOverflow => menu != null || npcPanel != null ? 0f : openPanel?.Overflow ?? pauseMenu?.Overflow ?? 0f;

    /// <summary>Gets the scale the open modal panel is drawn at, or one when there is none.</summary>
    public float PanelScale => menu != null ? 1f : npcPanel?.FrameScale ?? openPanel?.FrameScale ?? pauseMenu?.FrameScale ?? 1f;

    /// <summary>Gets where the open panel is drawn on the screen, or an empty rectangle.</summary>
    public Rect2 PanelRect => menu?.ShownRect ?? npcPanel?.ShownRect ?? openPanel?.ShownRect ?? pauseMenu?.ShownRect ?? new Rect2();

    /// <summary>Opens or closes the pause menu, or closes whatever panel is open.</summary>
    public void TogglePause()
    {
        if (npcPanel != null)
        {
            world.CloseNpcPanel();
            return;
        }

        if (dialogue != null)
        {
            world.EndTalk(null);
            return;
        }

        if (pauseMenu != null && pauseMenu.Back())
        {
            return;
        }

        if (openPanel != null || pauseMenu != null || menu != null)
        {
            ClosePanel();
            return;
        }

        OpenPause();
    }

    /// <summary>Gets the pause screen while it is open, for automated runs.</summary>
    public PauseMenu? Pause => pauseMenu;

    private void OpenPause()
    {
        CloseModal(false);
        CloseMenu(false);
        pauseMenu = new PauseMenu(world, ClosePanel, ChoosePause);
        root.AddChild(pauseMenu);
        PlayMenuSound("menu_open");
    }

    private void ChoosePause(string page)
    {
        switch (page)
        {
            case "Character":
                OpenCharacter();
                break;
            case "Settings":
                OpenSettings();
                break;
            default:
                OpenMenu(MenuMemory.Opening(DiscoveryRules.VisibleTabs(world.Discoveries)));
                break;
        }
    }

    /// <summary>Opens the manor stash.</summary>
    public void OpenStash()
        => Open(new ModalPanel("Storage", BuildStash, ClosePanel));

    /// <summary>Opens the manor upgrade planner.</summary>
    public void OpenLedger()
        => Open(new ModalPanel("Manor", BuildLedger, ClosePanel));

    private void Open(ModalPanel panel)
    {
        if (dialogue != null)
        {
            panel.QueueFree();
            return;
        }

        CloseModal(false);
        CloseMenu(false);
        openPanel = panel;
        root.AddChild(panel);
        PlayMenuSound("menu_open");
    }

    /// <summary>Puts away the panel and the game menu when the player dies, so nothing can be taken from behind the death screen. The pause menu stays, since the player opened it to leave or save.</summary>
    public void CloseForDeath()
    {
        if (openPanel != null)
        {
            UiKit.FadeOut(openPanel);
            openPanel = null;
        }

        CloseMenu(false);
    }

    private void ClosePanel()
    {
        CloseModal();
        CloseMenu();
    }

    // Panels fade out instead of vanishing; the sound plays only when the player closes one, not when one replaces another.
    private void CloseModal(bool sound = true)
    {
        if (openPanel != null)
        {
            UiKit.FadeOut(openPanel);
            openPanel = null;
            if (sound)
            {
                PlayMenuSound("menu_close");
            }
        }

        if (pauseMenu != null)
        {
            UiKit.FadeOut(pauseMenu);
            pauseMenu = null;
            if (sound)
            {
                PlayMenuSound("menu_close");
            }
        }
    }

    private void PlayMenuSound(string name)
        => world.PlaySound(name, Vector2.Zero, 0, 0.8f, true);

    private Control BuildStash(ModalPanel panel)
    {
        HBoxContainer row = new();
        row.AddThemeConstantOverride("separation", 16);
        VBoxContainer stash = new() { CustomMinimumSize = new Vector2(220, 0) };
        stash.AddThemeConstantOverride("separation", 4);
        stash.AddChild(UiKit.Label("Storage", 13, UiKit.Muted));
        bool any = false;
        foreach (KeyValuePair<string, int> item in world.Manor.Stash.Where(s => s.Value > 0).OrderBy(s => s.Key))
        {
            any = true;
            string id = item.Key;
            HBoxContainer line = ItemLine(id, item.Value);
            line.AddChild(UiKit.Button("Take", () => world.ManorTake(id, 1), 44, 20));
            line.AddChild(UiKit.Button("All", () => world.ManorTake(id, 99), 34, 20));
            stash.AddChild(line);
        }

        if (!any)
        {
            stash.AddChild(UiKit.Label("Empty", 12, UiKit.Muted));
        }

        row.AddChild(stash);
        VBoxContainer pack = new() { CustomMinimumSize = new Vector2(220, 0) };
        pack.AddThemeConstantOverride("separation", 4);
        pack.AddChild(UiKit.Label("Backpack", 13, UiKit.Muted));
        foreach (string id in world.Local.Bag.Slots.Where(s => s != null && !s.Def.IsWeapon).Select(s => s!.Id).Distinct())
        {
            string itemId = id;
            int storable = world.Local.Bag.CountStorable(id);
            if (storable == 0)
            {
                continue;
            }

            HBoxContainer line = ItemLine(id, storable);
            line.AddChild(UiKit.Button("Give", () => world.ManorDeposit(itemId, 1), 44, 20));
            line.AddChild(UiKit.Button("All", () => world.ManorDeposit(itemId, 99), 34, 20));
            pack.AddChild(line);
        }

        if (world.Local.Bag.Slots.Any(s => s != null && !s.Def.IsWeapon && world.Local.Bag.CountStorable(s.Id) < world.Local.Bag.CountOf(s.Id)))
        {
            pack.AddChild(UiKit.Label("Worn gear and used lamps stay with you", 11, UiKit.Muted));
        }

        row.AddChild(pack);
        return row;
    }

    private HBoxContainer ItemLine(string id, int count)
    {
        HBoxContainer line = new() { CustomMinimumSize = new Vector2(210, 24) };
        line.AddThemeConstantOverride("separation", 4);
        line.AddChild(new TextureRect { Texture = ArtLibrary.ItemIcon(id), CustomMinimumSize = new Vector2(20, 20), ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered, TextureFilter = CanvasItem.TextureFilterEnum.Nearest });
        Label label = UiKit.Label($"{ItemCatalog.Get(id).Name} x{count}", 12);
        label.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        line.AddChild(label);
        return line;
    }

    private Control BuildLedger(ModalPanel panel)
    {
        ManorState manor = world.Manor;
        VBoxContainer box = new() { CustomMinimumSize = new Vector2(430, 0) };
        box.AddThemeConstantOverride("separation", 5);
        box.AddChild(UiKit.Label($"Gate {manor.GateHealth:0} / {manor.MaxGateHealth:0}", 12, manor.GateBroken ? UiKit.Danger : UiKit.Text));
        foreach (ManorUpgradeInfo info in ManorState.Catalog)
        {
            bool built = manor.Upgrades.Contains(info.Upgrade);
            bool locked = info.Requires != null && !manor.Upgrades.Contains(info.Requires.Value);
            HBoxContainer row = new();
            row.AddThemeConstantOverride("separation", 8);
            VBoxContainer text = new() { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
            text.AddChild(UiKit.Label(info.Name, 13, built ? new Color(0.6f, 0.85f, 0.6f) : UiKit.Accent));
            text.AddChild(UiKit.Label(info.Description, 11, UiKit.Muted));
            if (!built)
            {
                HBoxContainer costs = new();
                costs.AddThemeConstantOverride("separation", 8);
                foreach (KeyValuePair<string, int> cost in info.Cost)
                {
                    bool enough = manor.Stash.GetValueOrDefault(cost.Key) >= cost.Value;
                    costs.AddChild(UiKit.Label($"{ItemCatalog.Get(cost.Key).Name} {manor.Stash.GetValueOrDefault(cost.Key)}/{cost.Value}", 11, enough ? new Color(0.65f, 0.85f, 0.65f) : new Color(0.85f, 0.5f, 0.45f)));
                }

                text.AddChild(costs);
            }

            row.AddChild(text);
            ManorUpgrade upgrade = info.Upgrade;
            Button button = UiKit.Button(built ? "Built" : "Build", () => world.ManorBuy(upgrade), 60, 24);
            button.Disabled = built || locked || !manor.CanBuy(info);
            button.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
            row.AddChild(button);
            box.AddChild(row);
        }

        return box;
    }
}
