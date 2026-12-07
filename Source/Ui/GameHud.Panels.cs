namespace Markwardt.ZombieSurvival;

public partial class GameHud
{
    private int selected = -1;

    /// <summary>Gets how many pixels taller the open panel wants to be than the screen, or zero.</summary>
    public float PanelOverflow => openPanel?.Overflow ?? 0f;

    /// <summary>Gets where the open panel is drawn on the screen, or an empty rectangle.</summary>
    public Rect2 PanelRect => openPanel?.ShownRect ?? new Rect2();

    /// <summary>Opens or closes the pause menu, or closes whatever panel is open.</summary>
    public void TogglePause()
    {
        if (openPanel != null)
        {
            ClosePanel();
            return;
        }

        Open(new ModalPanel("Paused", BuildPause, ClosePanel));
    }

    /// <summary>Opens or closes the inventory.</summary>
    public void ToggleInventory()
    {
        if (openPanel is { Title: "Inventory" })
        {
            ClosePanel();
        }
        else if (openPanel == null)
        {
            selected = -1;
            Open(new ModalPanel("Inventory", BuildInventory, ClosePanel));
        }
    }

    /// <summary>Opens the character customization, which applies every change to the player straight away.</summary>
    public void OpenCharacter()
        => Open(new ModalPanel("Character", _ => new CharacterEditor(world.Local.Look, null, world.ChangeLook, null, ClosePanel), () => Open(new ModalPanel("Paused", BuildPause, ClosePanel))));

    /// <summary>Opens the manor stash.</summary>
    public void OpenStash()
        => Open(new ModalPanel("Stash", BuildStash, ClosePanel));

    /// <summary>Opens the manor upgrade planner.</summary>
    public void OpenLedger()
        => Open(new ModalPanel("Manor", BuildLedger, ClosePanel));

    private void Open(ModalPanel panel)
    {
        ClosePanel();
        openPanel = panel;
        root.AddChild(panel);
    }

    private void ClosePanel()
    {
        if (openPanel != null)
        {
            root.RemoveChild(openPanel);
            openPanel.QueueFree();
            openPanel = null;
        }
    }

    private Control BuildPause(ModalPanel panel)
    {
        VBoxContainer box = new() { CustomMinimumSize = new Vector2(240, 0) };
        box.AddThemeConstantOverride("separation", 6);
        box.AddChild(UiKit.Button("Resume", ClosePanel, 0, 28));
        if (world.IsHost)
        {
            box.AddChild(UiKit.Button("Save game", world.SaveGame, 0, 28));
        }

        box.AddChild(UiKit.Button("Character", OpenCharacter, 0, 28));
        box.AddChild(UiKit.Button("Settings", () => Open(new ModalPanel("Settings", _ => SettingsForm.Build(), ClosePanel)), 0, 28));
        box.AddChild(UiKit.Button("Leave to menu", () => world.LeaveToMenu(), 0, 28));
        box.AddChild(new HSeparator());
        box.AddChild(UiKit.Label("Move  WASD    Sprint  Shift", 11, UiKit.Muted));
        box.AddChild(UiKit.Label("Attack  Space / Click    Interact  E", 11, UiKit.Muted));
        box.AddChild(UiKit.Label("Barricade  R    Unbarricade  X    Push furniture  C    Heal  Q    Items  1 to 8", 11, UiKit.Muted));
        box.AddChild(UiKit.Label("Inventory  Tab    Survey and compass  B    People  N    Pause  Esc", 11, UiKit.Muted));
        box.AddChild(UiKit.Label("Skills  K    Journal  J  (requests, notes, goals, stats, awards, hints)", 11, UiKit.Muted));
        box.AddChild(UiKit.Label("Reload gun or bow  T", 11, UiKit.Muted));
        return box;
    }

    private Control BuildInventory(ModalPanel panel)
    {
        Inventory bag = world.Local.Bag;
        HBoxContainer row = new();
        row.AddThemeConstantOverride("separation", 12);
        row.AddChild(BuildWornColumn());
        GridContainer grid = new() { Columns = 4 };
        grid.AddThemeConstantOverride("h_separation", 3);
        grid.AddThemeConstantOverride("v_separation", 3);
        for (int i = 0; i < Inventory.SlotCount; i++)
        {
            grid.AddChild(SlotButton(bag.Slots[i], i));
        }

        row.AddChild(grid);
        VBoxContainer details = new() { CustomMinimumSize = new Vector2(190, 0) };
        details.AddThemeConstantOverride("separation", 4);
        ItemStack? stack = selected >= 0 ? bag.Slots[selected] : null;
        if (stack == null)
        {
            details.AddChild(UiKit.Label(string.Empty, 12));
        }
        else
        {
            ItemDef def = stack.Def;
            details.AddChild(UiKit.Label(def.Name, 15, UiKit.Accent, true));
            Label description = UiKit.Label(def.Description, 12, UiKit.Text);
            description.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            description.CustomMinimumSize = new Vector2(190, 0);
            details.AddChild(description);
            if (def.IsWeapon)
            {
                details.AddChild(UiKit.Label($"Damage {def.Damage:0}   Reach {def.Reach:0}", 12, UiKit.Muted));
                details.AddChild(UiKit.Label($"Condition {stack.Durability} / {ModRules.MaxDurability(stack)}", 12, UiKit.Muted));
            }

            AddCombatDetails(details, stack, bag);

            if (def.IsTool)
            {
                details.AddChild(UiKit.Label($"Charge {stack.Durability * 100 / Math.Max(1, def.Durability)}%   Spare batteries {bag.CountOf("battery")}", 12, UiKit.Muted));
            }

            HBoxContainer buttons = new();
            buttons.AddThemeConstantOverride("separation", 4);
            int slot = selected;
            string verb = def.IsWeapon ? (bag.HeldSlot == slot ? "Put away" : "Equip") : def.IsTool ? "Switch" : ArmorRules.IsWearable(def.Id) ? "Wear" : "Use";
            buttons.AddChild(UiKit.Button(verb, () => world.UseSlot(slot), 70, 24));
            AddCombatButtons(buttons, stack);
            buttons.AddChild(UiKit.Button("Discard", () =>
            {
                world.DiscardSlot(slot);
                selected = -1;
            }, 60, 24));

            details.AddChild(buttons);
        }

        row.AddChild(details);
        return row;
    }

    private Control SlotButton(ItemStack? stack, int index)
    {
        Button button = new() { CustomMinimumSize = new Vector2(40, 40), FocusMode = Control.FocusModeEnum.None, ToggleMode = false };
        bool isSelected = selected == index;
        bool isHeld = index >= 0 && world.Local.Bag.HeldSlot == index;
        button.AddThemeStyleboxOverride("normal", UiKit.Box(new Color(0.1f, 0.085f, 0.1f), isSelected ? UiKit.Accent : isHeld ? new Color(0.6f, 0.8f, 0.5f) : new Color(0.38f, 0.27f, 0.18f), isSelected || isHeld ? 2 : 1, 0, 2));
        button.AddThemeStyleboxOverride("hover", UiKit.Box(new Color(0.16f, 0.12f, 0.12f), UiKit.Accent, 1, 0, 2));
        button.AddThemeStyleboxOverride("pressed", UiKit.Box(new Color(0.2f, 0.14f, 0.12f), UiKit.Accent, 2, 0, 2));
        if (stack != null)
        {
            TextureRect icon = new() { ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered, Texture = ArtLibrary.ItemIcon(stack.Id), Position = new Vector2(8, 8), Size = new Vector2(24, 24), MouseFilter = Control.MouseFilterEnum.Ignore, TextureFilter = CanvasItem.TextureFilterEnum.Nearest };
            button.AddChild(icon);
            if (stack.Count > 1 || RangedRules.IsRanged(stack.Id))
            {
                Label count = UiKit.Label((RangedRules.IsRanged(stack.Id) ? stack.Loaded : stack.Count).ToString(System.Globalization.CultureInfo.InvariantCulture), 10, UiKit.Text, false, HorizontalAlignment.Right);
                count.Position = new Vector2(10, 27);
                count.Size = new Vector2(28, 12);
                count.AddThemeConstantOverride("outline_size", 3);
                count.AddThemeColorOverride("font_outline_color", Colors.Black);
                button.AddChild(count);
            }

            button.TooltipText = isHeld ? stack.Def.Name + " (held)" : stack.Def.Name;
        }

        button.Pressed += () =>
        {
            selected = stack == null ? -1 : index;
            openPanel?.Refresh();
        };
        button.GuiInput += input =>
        {
            if (input is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Right } && index >= 0 && stack != null)
            {
                world.UseSlot(index);
            }
        };
        return button;
    }

    private Control BuildStash(ModalPanel panel)
    {
        HBoxContainer row = new();
        row.AddThemeConstantOverride("separation", 16);
        VBoxContainer stash = new() { CustomMinimumSize = new Vector2(220, 0) };
        stash.AddThemeConstantOverride("separation", 4);
        stash.AddChild(UiKit.Label("Stash", 13, UiKit.Muted));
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
            HBoxContainer line = ItemLine(id, world.Local.Bag.CountOf(id));
            line.AddChild(UiKit.Button("Give", () => world.ManorDeposit(itemId, 1), 44, 20));
            line.AddChild(UiKit.Button("All", () => world.ManorDeposit(itemId, 99), 34, 20));
            pack.AddChild(line);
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
