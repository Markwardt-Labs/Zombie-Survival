namespace Markwardt.ZombieSurvival;

/// <summary>A fixed size bag of item stacks. The bag is the toolbar: a weapon in a slot can be held, which is the equipped weapon, and with none held the player uses fists.</summary>
public sealed class Inventory
{
    public static readonly int SlotCount = 16;

    public ItemStack?[] Slots { get; } = new ItemStack?[SlotCount];

    /// <summary>Gets the armor being worn, indexed by <see cref="ArmorSlot"/>: head then body. Worn pieces are not in the bag.</summary>
    public ItemStack?[] Worn { get; } = new ItemStack?[2];

    private int held = -1;

    /// <summary>Gets the slot of the weapon in hand, or minus one when the player uses fists. It lets go of a slot that no longer holds a weapon.</summary>
    public int HeldSlot
    {
        get
        {
            if (held >= 0 && Slots[held] is not { Def.IsWeapon: true })
            {
                held = -1;
            }

            return held;
        }
    }

    /// <summary>Gets the weapon in hand, or null when the player uses fists.</summary>
    public ItemStack? Equipped => HeldSlot >= 0 ? Slots[held] : null;

    /// <summary>Adds items, stacking where possible; returns how many did not fit.</summary>
    public int Add(string id, int count = 1)
    {
        _ = HeldSlot;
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

    /// <summary>Returns how many more items of an id the bag can take.</summary>
    public int RoomFor(string id)
    {
        int max = ItemCatalog.Get(id).MaxStack;
        return Slots.Sum(s => s == null ? Math.Max(1, max) : s.Id == id && max > 1 ? Math.Max(0, max - s.Count) : 0);
    }

    /// <summary>Puts a stack into the bag as it is, so a single item keeps its condition, mods and loaded rounds; returns how many did not fit.</summary>
    public int Put(ItemStack stack)
    {
        if (stack.Def.MaxStack > 1)
        {
            return Add(stack.Id, stack.Count);
        }

        _ = HeldSlot;
        int left = stack.Count;
        for (int i = 0; i < Slots.Length && left > 0; i++)
        {
            if (Slots[i] == null)
            {
                Slots[i] = stack with { Count = 1 };
                left--;
            }
        }

        return left;
    }

    /// <summary>Counts all items of an id in the bag.</summary>
    public int CountOf(string id)
        => Slots.Where(s => s != null && s.Id == id).Sum(s => s!.Count);

    /// <summary>Counts the items of an id that storage can take. Storage keeps only how many it holds, so worn gear and part used lamps stay in the bag, or they would come out as new.</summary>
    public int CountStorable(string id)
        => Slots.Where(s => s != null && s.Id == id && IsStorable(s)).Sum(s => s!.Count);

    /// <summary>Removes up to the requested number of items; returns true only if all were removed.</summary>
    public bool Remove(string id, int count)
        => CountOf(id) >= count && TakeFromEnd(id, count, _ => true);

    /// <summary>Removes items that storage can take, see <see cref="CountStorable"/>; returns true only if all were removed.</summary>
    public bool RemoveStorable(string id, int count)
        => CountStorable(id) >= count && TakeFromEnd(id, count, IsStorable);

    // Armor with no condition at all is from a save before it wore, and counts as new, as when it is put on.
    private static bool IsStorable(ItemStack stack)
        => stack.Def.Durability <= 0 || stack.Durability >= stack.Def.Durability || (stack.Durability <= 0 && ArmorRules.IsWearable(stack.Id));

    private bool TakeFromEnd(string id, int count, Func<ItemStack, bool> allowed)
    {
        int left = count;
        for (int i = Slots.Length - 1; i >= 0 && left > 0; i--)
        {
            ItemStack? stack = Slots[i];
            if (stack != null && stack.Id == id && allowed(stack))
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

    /// <summary>Takes the weapon in a slot into the hand, or puts it away again when it is already held.</summary>
    public void Equip(int slot)
    {
        if (slot == HeldSlot)
        {
            held = -1;
            return;
        }

        if (Slots[slot] is { Def.IsWeapon: true })
        {
            held = slot;
        }
    }

    /// <summary>Swaps the contents of two slots, keeping a held weapon in hand. Returns false when nothing changed.</summary>
    public bool Swap(int a, int b)
    {
        if (a == b || a < 0 || b < 0 || a >= SlotCount || b >= SlotCount || (Slots[a] == null && Slots[b] == null))
        {
            return false;
        }

        _ = HeldSlot;
        (Slots[a], Slots[b]) = (Slots[b], Slots[a]);
        held = held == a ? b : held == b ? a : held;
        return true;
    }

    /// <summary>Wears down the held weapon; returns true if it broke.</summary>
    public bool Wear(int amount = 1)
    {
        int slot = HeldSlot;
        if (slot < 0)
        {
            return false;
        }

        ItemStack weapon = Slots[slot]!;
        int durability = weapon.Durability - amount;
        if (durability <= 0)
        {
            Slots[slot] = null;
            held = -1;
            return true;
        }

        Slots[slot] = weapon with { Durability = durability };
        return false;
    }

    /// <summary>Gives the held weapon full condition.</summary>
    public void RepairHeld()
    {
        int slot = HeldSlot;
        if (slot >= 0)
        {
            Slots[slot] = Slots[slot]! with { Durability = ModRules.MaxDurability(Slots[slot]!) };
        }
    }

    /// <summary>Converts the inventory to a serializable form.</summary>
    public InventoryData ToData()
        => new() { Slots = Slots.Select(s => s).ToList(), Held = HeldSlot, Worn = Worn.ToList() };

    /// <summary>Replaces the contents from a serializable form; returns what did not fit, which only an older save with a held weapon beside a full bag has.</summary>
    public List<ItemStack> Load(InventoryData data)
    {
        Array.Clear(Slots);
        for (int i = 0; i < Math.Min(SlotCount, data.Slots.Count); i++)
        {
            ItemStack? stack = data.Slots[i];
            Slots[i] = stack != null && ItemCatalog.Exists(stack.Id) ? stack : null;
        }

        Array.Clear(Worn);
        for (int i = 0; i < Math.Min(Worn.Length, data.Worn.Count); i++)
        {
            ItemStack? piece = data.Worn[i];
            Worn[i] = piece != null && ArmorRules.Of(piece.Id) is { } armor && (int)armor.Slot == i ? piece : null;
        }

        held = data.Held >= 0 && data.Held < SlotCount ? data.Held : -1;
        if (data.Equipped != null && ItemCatalog.Exists(data.Equipped.Id))
        {
            // Older saves kept the held weapon outside the bag.
            int free = Array.FindIndex(Slots, s => s == null);
            if (free >= 0)
            {
                Slots[free] = data.Equipped;
                held = free;
            }
            else
            {
                return [data.Equipped];
            }
        }

        return [];
    }
}

/// <summary>Serializable inventory contents.</summary>
public sealed record InventoryData
{
    public List<ItemStack?> Slots { get; init; } = [];

    /// <summary>Gets the slot of the held weapon, or minus one.</summary>
    public int Held { get; init; } = -1;

    /// <summary>Gets the weapon older saves kept outside the bag; new saves leave it empty.</summary>
    public ItemStack? Equipped { get; init; }

    /// <summary>Gets the worn armor, head then body; older saves have none.</summary>
    public List<ItemStack?> Worn { get; init; } = [];
}
