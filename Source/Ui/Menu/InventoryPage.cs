namespace Markwardt.ZombieSurvival;

/// <summary>The inventory page: the survivor with the worn armor and the held weapon on the left, the bag grid in the middle and the details and buttons of the selected item on the right.</summary>
public sealed class InventoryPage(MenuContext context) : MenuPage(context)
{
    private int selected = -1;

    private int selectedWorn = -1;

    /// <inheritdoc/>
    public override MenuTab Tab => MenuTab.Inventory;

    /// <inheritdoc/>
    public override bool OwnScroll => !Compact;

    /// <summary>Gets the bag slot that is selected, or minus one.</summary>
    public int Selected => selected;

    /// <summary>Selects a bag slot, or clears the selection with minus one.</summary>
    public void Select(int slot)
    {
        selected = slot;
        selectedWorn = -1;
        Refresh();
    }

    /// <inheritdoc/>
    public override Control Build()
    {
        Inventory bag = World.Local.Bag;
        if (selected >= 0 && bag.Slots[selected] == null)
        {
            selected = -1;
        }

        if (selectedWorn >= 0 && bag.Worn[selectedWorn] == null)
        {
            selectedWorn = -1;
        }

        BoxContainer page = Compact ? new VBoxContainer() : new HBoxContainer();
        page.AddThemeConstantOverride("separation", 12);
        page.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
        if (Compact)
        {
            HBoxContainer top = Row(10);
            top.AddChild(BuildEquipment(bag));
            top.AddChild(BuildGrid(bag));
            page.AddChild(top);
        }
        else
        {
            HBoxContainer carried = Row(12);
            carried.AddChild(BuildEquipment(bag));
            carried.AddChild(BuildGrid(bag));

            // A short window cannot hold the bag and its note, so they scroll together.
            ScrollContainer left = Scroller("carried", carried);
            left.SizeFlagsHorizontal = Control.SizeFlags.ShrinkBegin;
            page.AddChild(left);
        }

        if (Compact)
        {
            page.AddChild(BuildDetails(bag));
            return page;
        }

        ScrollContainer detail = Scroller("detail", BuildDetails(bag));
        detail.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        page.AddChild(detail);
        return page;
    }

    private Control BuildEquipment(Inventory bag)
    {
        VBoxContainer column = Stack(4);
        column.CustomMinimumSize = new Vector2(Compact ? 116 : 118, 0);
        column.AddChild(MenuTheme.SectionHeader("Equipped"));
        CharacterPreview preview = new(World.Local.Look, 1.4f, World.Local.Weapon) { SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter };
        column.AddChild(preview);
        HBoxContainer slots = Row(3);
        slots.Alignment = BoxContainer.AlignmentMode.Center;
        foreach (ArmorSlot part in Enum.GetValues<ArmorSlot>())
        {
            int index = ArmorRules.IndexOf(part);
            ItemStack? piece = bag.Worn[index];
            slots.AddChild(Labeled(part.ToString(), MenuTheme.SlotButton(piece, new MenuTheme.SlotStyle(34, selectedWorn == index, false, string.Empty, piece == null ? $"{part}: nothing worn" : $"{piece.Def.Name} (click for details)"), () =>
            {
                selectedWorn = piece == null ? -1 : index;
                selected = -1;
                Refresh();
            })));
        }

        ItemStack? weapon = bag.Equipped;
        slots.AddChild(Labeled("Hand", MenuTheme.SlotButton(weapon, new MenuTheme.SlotStyle(34, weapon != null && selected == bag.HeldSlot, false, string.Empty, weapon == null ? "Fists" : $"{weapon.Def.Name} (held)"), () =>
        {
            selected = bag.HeldSlot;
            selectedWorn = -1;
            Refresh();
        })));
        column.AddChild(slots);
        column.AddChild(UiKit.Label($"Stops {World.ArmorStopped * 100f:0}% of damage", 10, MenuTheme.Brass, false, HorizontalAlignment.Center));
        if (weapon != null && ModRules.Parse(weapon.Mods).Count > 0)
        {
            Label mods = MenuTheme.Paragraph($"Mods: {ModRules.Describe(weapon.Mods)}", 10, MenuTheme.Muted);
            column.AddChild(mods);
        }

        return column;
    }

    private static Control Labeled(string caption, Control slot)
    {
        VBoxContainer box = Stack(0);
        box.AddChild(slot);
        box.AddChild(UiKit.Label(caption, 9, MenuTheme.Muted, false, HorizontalAlignment.Center));
        return box;
    }

    private Control BuildGrid(Inventory bag)
    {
        VBoxContainer column = Stack(4);
        column.AddChild(MenuTheme.SectionHeader(InventoryModel.Heading(bag)));
        GridContainer grid = new() { Columns = 4 };
        grid.AddThemeConstantOverride("h_separation", 3);
        grid.AddThemeConstantOverride("v_separation", 3);
        foreach (BagCell cell in InventoryModel.Cells(bag))
        {
            int index = cell.Index;
            ItemStack? stack = cell.Stack;
            string tip = stack == null ? (cell.Quick ? $"Quick slot {cell.QuickNumber}: empty" : "Empty") : $"{stack.Def.Name}{(cell.Held ? " (held)" : string.Empty)}\n{stack.Def.Description}";
            grid.AddChild(MenuTheme.SlotButton(stack, new MenuTheme.SlotStyle(36, selected == index, cell.Held, cell.Quick ? cell.QuickNumber.ToString(System.Globalization.CultureInfo.InvariantCulture) : string.Empty, tip), () => Select(stack == null ? -1 : index), stack == null ? null : () => World.UseSlot(index)));
        }

        column.AddChild(grid);
        column.AddChild(MenuTheme.Paragraph("Slots 1 to 8 are the quick slots. Right click uses an item.", 9, MenuTheme.Muted));
        column.CustomMinimumSize = new Vector2(153, 0);
        return column;
    }

    private Control BuildDetails(Inventory bag)
    {
        VBoxContainer details = Stack(4);
        details.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        details.CustomMinimumSize = new Vector2(Compact ? 0 : 150, 0);
        details.AddChild(MenuTheme.SectionHeader("Details"));
        ItemStack? stack = selectedWorn >= 0 ? bag.Worn[selectedWorn] : selected >= 0 ? bag.Slots[selected] : null;
        if (stack == null)
        {
            details.AddChild(MenuTheme.Paragraph("Pick an item to see what it does.", 12, MenuTheme.Muted));
            return details;
        }

        ItemDef def = stack.Def;
        HBoxContainer title = Row(6);
        title.AddChild(MenuTheme.IconRect(ArtLibrary.ItemIcon(stack), 24));
        VBoxContainer names = Stack(0);
        Label name = UiKit.Label(def.Name, 15, MenuTheme.Brass, true);
        name.ClipText = true;
        name.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
        names.AddChild(name);
        HBoxContainer badges = Row(3);
        badges.AddChild(MenuTheme.Badge(KindName(def), MenuTheme.CategoryColor(def.Kind)));
        if (selectedWorn >= 0)
        {
            badges.AddChild(MenuTheme.Badge("worn", MenuTheme.Olive));
        }
        else if (selected == bag.HeldSlot)
        {
            badges.AddChild(MenuTheme.Badge("held", MenuTheme.Olive));
        }

        if (selected >= 0 && selected < InventoryModel.QuickSlots)
        {
            badges.AddChild(MenuTheme.Badge($"quick {selected + 1}", MenuTheme.Brass));
        }

        names.AddChild(badges);
        names.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        title.AddChild(names);
        details.AddChild(title);
        details.AddChild(MenuTheme.Paragraph(def.Description, 12, MenuTheme.Text));
        AddFacts(details, stack, bag);
        details.AddChild(MenuTheme.StatRow("Barter value", ItemValues.Of(stack.Id).ToString(System.Globalization.CultureInfo.InvariantCulture), MenuTheme.Text));
        details.AddChild(BuildButtons(stack, bag));
        if (selectedWorn < 0 && selected >= 0)
        {
            details.AddChild(BuildQuickRow(selected));
        }

        return details;
    }

    private static string KindName(ItemDef def)
        => ArmorRules.IsWearable(def.Id) ? "Armor" : def.Kind switch
        {
            ItemKind.Weapon => "Weapon",
            ItemKind.Medicine => "Medicine",
            ItemKind.Food => "Food",
            ItemKind.Tool => "Tool",
            ItemKind.Gadget => "Gadget",
            _ => "Material",
        };

    private void AddFacts(VBoxContainer details, ItemStack stack, Inventory bag)
    {
        ItemDef def = stack.Def;
        if (def.IsWeapon && !RangedRules.IsRanged(stack.Id))
        {
            details.AddChild(MenuTheme.StatRow("Damage", $"{def.Damage:0}"));
            details.AddChild(MenuTheme.StatRow("Reach", InventoryModel.Meters(def.Reach)));
        }

        if (RangedRules.Of(stack.Id) is { } spec)
        {
            int magazine = ModRules.Magazine(spec, stack.Mods);
            details.AddChild(MenuTheme.StatRow("Shot", $"{spec.Damage:0}{(spec.Spread ? $" x{spec.Pellets}" : string.Empty)}   range {InventoryModel.Meters(spec.Range * ModRules.Range(stack.Mods))}"));
            details.AddChild(MenuTheme.StatRow("Loaded", $"{stack.Loaded} / {magazine}   {ItemCatalog.Get(spec.Ammo).Name} {bag.CountOf(spec.Ammo)}"));
            float noise = ModRules.ShotNoise(spec, stack.Mods);
            details.AddChild(MenuTheme.StatRow("Noise", noise <= 0f ? "silent" : $"draws the dead from {InventoryModel.Meters(RangedRules.LureRadius(noise))}"));
        }

        if (def.IsWeapon && ModRules.Parse(stack.Mods).Count > 0)
        {
            details.AddChild(MenuTheme.StatRow("Mods", ModRules.Describe(stack.Mods), MenuTheme.Brass));
        }

        if (ArmorRules.Of(stack.Id) is { } armor)
        {
            details.AddChild(MenuTheme.StatRow("Covers", $"{armor.Slot}, stops {armor.Reduction * 100f:0}%"));
        }

        if (def.IsTool)
        {
            details.AddChild(MenuTheme.StatRow("Charge", $"{stack.Durability * 100 / Math.Max(1, def.Durability)}%   spare batteries {bag.CountOf("battery")}"));
        }

        if (InventoryModel.Condition(stack) is { } condition)
        {
            HBoxContainer row = Row(6);
            Label label = UiKit.Label("Condition", 12, MenuTheme.Muted);
            label.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            row.AddChild(label);
            row.AddChild(new SegmentBar(condition < 0.25f ? MenuTheme.Blood : condition < 0.5f ? MenuTheme.Warn : MenuTheme.Good, 8, new Vector2(70, 8), condition) { SizeFlagsVertical = Control.SizeFlags.ShrinkCenter });
            details.AddChild(row);
        }

        if (def.Heal > 0 || def.Stamina > 0)
        {
            details.AddChild(MenuTheme.StatRow("Restores", $"{(def.Heal > 0 ? $"{def.Heal:0} health" : string.Empty)}{(def.Heal > 0 && def.Stamina > 0 ? ", " : string.Empty)}{(def.Stamina > 0 ? $"{def.Stamina:0} stamina" : string.Empty)}", MenuTheme.Good));
        }

        if (NutritionRules.Describe(NutritionRules.Of(def.Id)) is { Length: > 0 } nourishment)
        {
            details.AddChild(MenuTheme.StatRow("Gives", nourishment, MenuTheme.Good));
        }
    }

    private Control BuildButtons(ItemStack stack, Inventory bag)
    {
        HFlowContainer buttons = new();
        buttons.AddThemeConstantOverride("h_separation", 4);
        buttons.AddThemeConstantOverride("v_separation", 4);
        if (selectedWorn >= 0)
        {
            ArmorSlot part = (ArmorSlot)selectedWorn;
            buttons.AddChild(UiKit.Button("Take off", () =>
            {
                World.TakeOffArmor(part);
                selectedWorn = -1;
                Refresh();
            }, 70, 24));
            return buttons;
        }

        int slot = selected;
        bool held = bag.HeldSlot == slot;
        buttons.AddChild(UiKit.Button(InventoryModel.Verb(stack, held), () => World.UseSlot(slot), 70, 24));
        if (RangedRules.IsRanged(stack.Id) && bag.Equipped?.Id == stack.Id)
        {
            buttons.AddChild(UiKit.Button("Reload", () =>
            {
                Hud.CloseMenu();
                World.StartReload();
            }, 60, 24));
        }

        if (World.IsUnlocked(MenuTab.Crafting) && World.KnownRecipes().Any(r => r.Inputs.ContainsKey(stack.Id) || r.Output == stack.Id))
        {
            string id = stack.Id;
            buttons.AddChild(UiKit.Button("Recipes", () => Hud.OpenCraftingFor(id), 64, 24));
        }

        buttons.AddChild(UiKit.Button("Drop", () =>
        {
            World.DropSlot(slot);
            selected = -1;
            Refresh();
        }, 52, 24));
        buttons.AddChild(UiKit.Button("Discard", () =>
        {
            World.DiscardSlot(slot);
            selected = -1;
            Refresh();
        }, 64, 24));
        return buttons;
    }

    private Control BuildQuickRow(int slot)
    {
        VBoxContainer box = Stack(2);
        box.AddChild(UiKit.Label("Move to quick slot", 10, MenuTheme.Muted));
        HFlowContainer row = new();
        row.AddThemeConstantOverride("h_separation", 2);
        row.AddThemeConstantOverride("v_separation", 2);
        for (int number = 1; number <= InventoryModel.QuickSlots; number++)
        {
            int target = number;
            Button button = MenuTheme.Selected(UiKit.Button(number.ToString(System.Globalization.CultureInfo.InvariantCulture), () =>
            {
                if (InventoryModel.MoveToQuick(World.Local.Bag, slot, target))
                {
                    selected = target - 1;
                    World.BagChanged();
                }
            }, 24, 20), slot == number - 1);
            row.AddChild(button);
        }

        box.AddChild(row);
        return box;
    }
}
