namespace Markwardt.ZombieSurvival;

public partial class GameHud
{
    // The worn column of the inventory: the survivor as others see them, with the armor on, and what is worn on the head and body.
    private Control BuildWornColumn()
    {
        Inventory bag = world.Local.Bag;
        VBoxContainer column = new() { CustomMinimumSize = new Vector2(118, 0) };
        column.AddThemeConstantOverride("separation", 4);
        column.AddChild(UiKit.Label("Worn", 13, UiKit.Muted));
        CharacterPreview preview = new(world.Local.Look, 1.7f, world.Local.Weapon);
        preview.SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter;
        column.AddChild(preview);
        foreach (ArmorSlot part in Enum.GetValues<ArmorSlot>())
        {
            ItemStack? piece = bag.Worn[ArmorRules.IndexOf(part)];
            ArmorDef? armor = piece == null ? null : ArmorRules.Of(piece.Id);
            HBoxContainer line = new();
            line.AddThemeConstantOverride("separation", 4);
            if (piece == null || armor == null)
            {
                column.AddChild(UiKit.Label($"{part}: nothing", 11, UiKit.Muted));
                continue;
            }

            line.AddChild(new TextureRect { Texture = ArtLibrary.ItemIcon(piece.Id), CustomMinimumSize = new Vector2(20, 20), ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered, TextureFilter = CanvasItem.TextureFilterEnum.Nearest });
            ArmorSlot taken = part;
            Button off = UiKit.Button("Off", () => world.TakeOffArmor(taken), 34, 20);
            off.TooltipText = $"Take off the {piece.Def.Name}";
            line.AddChild(off);
            column.AddChild(line);
            column.AddChild(UiKit.Label($"{piece.Def.Name} {armor.Reduction * 100f:0}%", 10, UiKit.Text));
            column.AddChild(UiKit.Label($"Condition {piece.Durability} / {armor.Durability}", 10, UiKit.Muted));
        }

        column.AddChild(UiKit.Label($"Stops {world.ArmorStopped * 100f:0}% of hits", 10, UiKit.Accent));
        return column;
    }

    // Extra lines of the item details for guns, mods and armor.
    private void AddCombatDetails(VBoxContainer details, ItemStack stack, Inventory bag)
    {
        if (RangedRules.Of(stack.Id) is { } spec)
        {
            int magazine = ModRules.Magazine(spec, stack.Mods);
            string pellets = spec.Spread ? $" x{spec.Pellets}" : string.Empty;
            details.AddChild(UiKit.Label($"Shot {spec.Damage:0}{pellets}   Range {spec.Range * ModRules.Range(stack.Mods):0}", 12, UiKit.Muted));
            details.AddChild(UiKit.Label($"Loaded {stack.Loaded} / {magazine}   {ItemCatalog.Get(spec.Ammo).Name} {bag.CountOf(spec.Ammo)}", 12, UiKit.Muted));
            float noise = ModRules.ShotNoise(spec, stack.Mods);
            details.AddChild(UiKit.Label(noise <= 0f ? "Silent" : $"Heard {noise:0} px away", 12, UiKit.Muted));
        }

        if (stack.Def.IsWeapon && ModRules.Parse(stack.Mods).Count > 0)
        {
            details.AddChild(UiKit.Label($"Mods: {ModRules.Describe(stack.Mods)}", 12, UiKit.Accent));
        }

        if (ArmorRules.Of(stack.Id) is { } armor)
        {
            details.AddChild(UiKit.Label($"{armor.Slot}   stops {armor.Reduction * 100f:0}%", 12, UiKit.Muted));
            details.AddChild(UiKit.Label($"Condition {(stack.Durability > 0 ? stack.Durability : armor.Durability)} / {armor.Durability}", 12, UiKit.Muted));
        }
    }

    private void AddCombatButtons(HBoxContainer buttons, ItemStack stack)
    {
        if (RangedRules.IsRanged(stack.Id) && world.Local.Bag.Equipped?.Id == stack.Id)
        {
            buttons.AddChild(UiKit.Button("Reload", () =>
            {
                ClosePanel();
                world.StartReload();
            }, 60, 24));
        }
    }
}
