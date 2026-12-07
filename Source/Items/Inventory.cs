namespace Markwardt.ZombieSurvival;

/// <summary>A fixed size bag of item stacks, plus the equipped weapon.</summary>
public sealed class Inventory
{
    public static readonly int SlotCount = 16;

    public ItemStack?[] Slots { get; } = new ItemStack?[SlotCount];

    public ItemStack? Equipped { get; set; }

    /// <summary>Adds items, stacking where possible; returns how many did not fit.</summary>
    public int Add(string id, int count = 1)
    {
        ItemDef def = ItemCatalog.Get(id);
        int left = count;
        if (def.MaxStack > 1)
        {
            for (int i = 0; i < Slots.Length && left > 0; i++)
            {
                ItemStack? stack = Slots[i];
                if (stack != null && stack.Id == id && stack.Count < def.MaxStack)
                {
                    int moved = Math.Min(left, def.MaxStack - stack.Count);
                    Slots[i] = stack with { Count = stack.Count + moved };
                    left -= moved;
                }
            }
        }

        for (int i = 0; i < Slots.Length && left > 0; i++)
        {
            if (Slots[i] == null)
            {
                int moved = Math.Min(left, def.MaxStack);
                Slots[i] = ItemStack.Create(id, moved);
                left -= moved;
            }
        }

        return left;
    }

    /// <summary>Adds an existing stack (keeping its durability); returns false if it did not fit.</summary>
    public bool AddStack(ItemStack stack)
    {
        if (stack.Def.IsWeapon)
        {
            for (int i = 0; i < Slots.Length; i++)
            {
                if (Slots[i] == null)
                {
                    Slots[i] = stack;
                    return true;
                }
            }

            return false;
        }

        return Add(stack.Id, stack.Count) == 0;
    }

    /// <summary>Counts all items of an id in the bag.</summary>
    public int CountOf(string id)
        => Slots.Where(s => s != null && s.Id == id).Sum(s => s!.Count);

    /// <summary>Removes up to the requested number of items; returns true only if all were removed.</summary>
    public bool Remove(string id, int count)
    {
        if (CountOf(id) < count)
        {
            return false;
        }

        int left = count;
        for (int i = Slots.Length - 1; i >= 0 && left > 0; i--)
        {
            ItemStack? stack = Slots[i];
            if (stack != null && stack.Id == id)
            {
                int taken = Math.Min(left, stack.Count);
                left -= taken;
                Slots[i] = stack.Count - taken > 0 ? stack with { Count = stack.Count - taken } : null;
            }
        }

        return true;
    }

    /// <summary>Removes one item from a slot and returns it.</summary>
    public ItemStack? TakeOne(int slot)
    {
        ItemStack? stack = Slots[slot];
        if (stack == null)
        {
            return null;
        }

        Slots[slot] = stack.Count > 1 ? stack with { Count = stack.Count - 1 } : null;
        return stack with { Count = 1 };
    }

    /// <summary>Swaps the weapon in a slot with the equipped one.</summary>
    public void Equip(int slot)
    {
        ItemStack? stack = Slots[slot];
        if (stack == null || !stack.Def.IsWeapon)
        {
            return;
        }

        Slots[slot] = Equipped;
        Equipped = stack;
    }

    /// <summary>Puts the equipped weapon back into the bag when there is room.</summary>
    public void Unequip()
    {
        if (Equipped != null && AddStack(Equipped))
        {
            Equipped = null;
        }
    }

    /// <summary>Wears down the equipped weapon; returns true if it broke.</summary>
    public bool Wear(int amount = 1)
    {
        if (Equipped == null)
        {
            return false;
        }

        int durability = Equipped.Durability - amount;
        if (durability <= 0)
        {
            Equipped = null;
            return true;
        }

        Equipped = Equipped with { Durability = durability };
        return false;
    }

    /// <summary>Converts the inventory to a serializable form.</summary>
    public InventoryData ToData()
        => new() { Slots = Slots.Select(s => s).ToList(), Equipped = Equipped };

    /// <summary>Replaces the contents from a serializable form.</summary>
    public void Load(InventoryData data)
    {
        Array.Clear(Slots);
        for (int i = 0; i < Math.Min(SlotCount, data.Slots.Count); i++)
        {
            ItemStack? stack = data.Slots[i];
            Slots[i] = stack != null && ItemCatalog.Exists(stack.Id) ? stack : null;
        }

        Equipped = data.Equipped != null && ItemCatalog.Exists(data.Equipped.Id) ? data.Equipped : null;
    }
}

/// <summary>Serializable inventory contents.</summary>
public sealed record InventoryData
{
    public List<ItemStack?> Slots { get; init; } = [];

    public ItemStack? Equipped { get; init; }
}
