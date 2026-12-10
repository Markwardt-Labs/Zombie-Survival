namespace Markwardt.ZombieSurvival;

/// <summary>One cell of the bag grid.</summary>
public sealed record BagCell(int Index, ItemStack? Stack, bool Held, int QuickNumber)
{
    /// <summary>Gets whether the cell is one of the eight slots the number keys pick.</summary>
    public bool Quick => QuickNumber > 0;
}

/// <summary>Pure rules of the inventory page: the cells, the verb of the main button, the count text and moving items between slots.</summary>
public static class InventoryModel
{
    /// <summary>The number of bag slots the number keys 1 to 8 reach.</summary>
    public static readonly int QuickSlots = 8;

    /// <summary>Returns a cell for every bag slot.</summary>
    public static IReadOnlyList<BagCell> Cells(Inventory bag)
    {
        int held = bag.HeldSlot;
        return Enumerable.Range(0, Inventory.SlotCount).Select(i => new BagCell(i, bag.Slots[i], i == held, i < QuickSlots ? i + 1 : 0)).ToList();
    }

    /// <summary>Returns the label of the main button of an item: what pressing it does.</summary>
    public static string Verb(ItemStack stack, bool held)
    {
        ItemDef def = stack.Def;
        if (def.IsWeapon)
        {
            return held ? "Put away" : "Equip";
        }

        if (def.IsTool)
        {
            return "Switch";
        }

        if (ArmorRules.IsWearable(def.Id))
        {
            return "Wear";
        }

        if (NoteCatalog.IsNote(def.Id))
        {
            return "Read";
        }

        return "Use";
    }

    /// <summary>Returns the small count shown on a slot: the stack size, the rounds loaded in a firearm or nothing for a single item.</summary>
    public static string CountText(ItemStack stack)
        => RangedRules.IsRanged(stack.Id) ? stack.Loaded.ToString(System.Globalization.CultureInfo.InvariantCulture) : stack.Count > 1 ? stack.Count.ToString(System.Globalization.CultureInfo.InvariantCulture) : string.Empty;

    /// <summary>Returns how many of the bag slots hold something.</summary>
    public static int Used(Inventory bag)
        => bag.Slots.Count(s => s != null);

    /// <summary>Returns the share of an item's condition left, from 0 to 1, or null for items that do not wear.</summary>
    public static float? Condition(ItemStack stack)
    {
        ItemDef def = stack.Def;
        if (ArmorRules.Of(stack.Id) is { } armor)
        {
            return Math.Clamp((stack.Durability > 0 ? stack.Durability : armor.Durability) / (float)armor.Durability, 0f, 1f);
        }

        if ((def.IsWeapon || def.IsTool) && def.Durability > 0)
        {
            return Math.Clamp(stack.Durability / (float)(def.IsWeapon ? ModRules.MaxDurability(stack) : def.Durability), 0f, 1f);
        }

        return null;
    }

    /// <summary>Returns a distance of the world as the player reads it: whole meters from ten up, one decimal below.</summary>
    public static string Meters(float pixels)
    {
        float meters = pixels / ProgressRules.PixelsPerMetre;
        return meters.ToString(meters < 10f ? "0.#" : "0", System.Globalization.CultureInfo.InvariantCulture) + " m";
    }

    /// <summary>Moves the item in a slot to a quick slot (1 to 8), swapping with what is there. Returns whether anything moved.</summary>
    public static bool MoveToQuick(Inventory bag, int slot, int quickNumber)
        => quickNumber >= 1 && quickNumber <= QuickSlots && bag.Swap(slot, quickNumber - 1);

    /// <summary>Returns the heading of the bag grid with how full it is.</summary>
    public static string Heading(Inventory bag)
        => $"Bag  {Used(bag)} / {Inventory.SlotCount}";
}
