namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Wears the armor in a bag slot. A piece already worn on that part of the body goes back to the bag slot in its place.</summary>
    public bool WearSlot(int slot)
    {
        ItemStack? stack = slot >= 0 && slot < Inventory.SlotCount ? Local.Bag.Slots[slot] : null;
        if (Local.Dead || stack == null || ArmorRules.Of(stack.Id) is not { } armor)
        {
            return false;
        }

        int index = ArmorRules.IndexOf(armor.Slot);
        ItemStack piece = stack.Durability > 0 ? stack : stack with { Durability = ArmorRules.StartDurability(stack.Id) };
        Local.Bag.Slots[slot] = Local.Bag.Worn[index];
        Local.Bag.Worn[index] = piece;
        PlaySound(ClothingRules.Of(stack.Id).Noise >= 1.15f ? "armorclank" : "equip", Local.Position, Local.Zone, 0.7f);
        BagChanged();
        return true;
    }

    /// <summary>Takes off the armor worn on a part of the body and puts it in the first free bag slot; with no room it stays on.</summary>
    public bool TakeOffArmor(ArmorSlot part)
    {
        int index = ArmorRules.IndexOf(part);
        ItemStack? piece = Local.Bag.Worn[index];
        int free = Array.FindIndex(Local.Bag.Slots, s => s == null);
        if (Local.Dead || piece == null || free < 0)
        {
            return false;
        }

        Local.Bag.Slots[free] = piece;
        Local.Bag.Worn[index] = null;
        PlaySound("equip", Local.Position, Local.Zone, 0.5f);
        BagChanged();
        return true;
    }

    /// <summary>Returns the share of damage the local player's armor stops: the worn pieces added up, and the best passive piece carried in the bag.</summary>
    private float WornReduction()
        => ArmorRules.Total(Local.Bag.Worn, Local.Bag.Slots);

    /// <summary>Wears down the worn armor for a hit of the given raw damage; a piece that wears out breaks.</summary>
    private void AbsorbWithArmor(float damage)
    {
        if (Local.Bag.Worn.All(w => w == null))
        {
            return;
        }

        (ItemStack?[] after, List<string> broken) = ArmorRules.Absorb(Local.Bag.Worn, damage, ProjectGoods.ArmorWear(Campaign.HasProject(BaseProjects.ArmorRack)));
        for (int i = 0; i < after.Length; i++)
        {
            Local.Bag.Worn[i] = after[i];
        }

        if (Campaign.HasProject(BaseProjects.ArmorRack))
        {
            ShowStation(BaseProjects.ArmorRack);
        }

        foreach (string id in broken)
        {
            PlaySound("break", Local.Position, Local.Zone);
            Local.Pulse(TellPulse.Snap);
        }

        int worst = after.Where(a => a != null).Select(a => FigureTellRules.WearStage(a!.Durability / (float)Math.Max(1, ArmorRules.StartDurability(a.Id)))).DefaultIfEmpty(0).Max();
        Local.Pulse(TellPulse.Flake, 1 + (worst * 2));

        inventoryDirty = true;
        if (broken.Count > 0)
        {
            BagChanged();
        }
        else
        {
            Hud.RefreshBag(Local.Bag);
        }
    }

    // The figure shows the helmet and vest that are worn; they travel to the other players with the look.
    private void RefreshWornLook()
    {
        int head = ArmorRules.HeadLook(Local.Bag.Worn);
        int body = ArmorRules.BodyLook(Local.Bag.Worn);
        if (Local.Look.Helmet == head && Local.Look.Vest == body)
        {
            return;
        }

        SurvivorLook look = Local.Look with { Helmet = head, Vest = body };
        Local.SetLook(look);
        if (!built)
        {
            return;
        }

        if (IsHost)
        {
            HostLookChanged(Local.PeerId, look);
        }
        else
        {
            RpcId(1, nameof(RpcLook), look.Encode());
        }
    }

    /// <summary>Uses a combat item from the bag: wearable armor is put on.</summary>
    private bool TryUseCombatItem(ItemDef def, int slot)
    {
        if (ArmorRules.IsWearable(def.Id))
        {
            WearSlot(slot);
            return true;
        }

        return false;
    }
}
