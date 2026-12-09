namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private float bedrollLeft;

    /// <summary>Gets whether the base has a repair rack, which makes repairs cheaper and repair kits stronger.</summary>
    public bool HasRepairRack => Campaign != null && Campaign.HasProject(BaseProjects.RepairRack);

    /// <summary>Makes the local player say something in a speech bubble above their head, unless one is up already.</summary>
    public void LocalSay(string text)
    {
        if (Local == null || Local.GetChildren().Any(c => c is SpeechBubble))
        {
            return;
        }

        Local.AddChild(new SpeechBubble(text, 46f));
    }

    // Uses the field kits and scouting tools of the bag; returns true when the item is one of them, even when nothing happened.
    private bool TryUseFieldItem(ItemDef def, int slot)
    {
        switch (def.Id)
        {
            case "repairkit":
            case "quickpatch":
            case "masterkit":
                UseRepairKit(slot);
                return true;
            case "patchkit":
            case "tailorkit":
                UsePatchKit(slot);
                return true;
            case "binoculars":
                UseBinoculars();
                return true;
            case "compass":
                UseCompass();
                return true;
            default:
                return false;
        }
    }

    private void UseRepairKit(int slot)
    {
        int held = Local.Bag.HeldSlot;
        if (held < 0 || Local.Busy)
        {
            return;
        }

        string kit = Local.Bag.Slots[slot]!.Id;
        ItemStack weapon = Local.Bag.Slots[held]!;
        int full = ModRules.MaxDurability(weapon);
        if (weapon.Durability >= full)
        {
            return;
        }

        Local.Bag.Slots[held] = weapon with { Durability = FieldRules.Restored(weapon.Durability, full, FieldRules.KitShare(kit) + SkillRules.KitBonus(Skills.Level(SkillKind.Mechanics)), HasRepairRack) };
        GrantXp(SkillKind.Mechanics, SkillRules.MendXp);
        Local.Bag.TakeOne(slot);
        PlaySound(kit is "quickpatch" ? "taperip" : "repair", Local.Position, Local.Zone, 0.7f);
        Local.StartWork(FieldUseLook.RepairKit, FieldUseLook.KitSeconds, false);
        BagChanged();
    }

    private void UsePatchKit(int slot)
    {
        float share = FieldRules.KitShare(Local.Bag.Slots[slot]!.Id) + SkillRules.KitBonus(Skills.Level(SkillKind.Mechanics));
        bool mended = false;
        for (int i = 0; i < Local.Bag.Worn.Length; i++)
        {
            ItemStack? piece = Local.Bag.Worn[i];
            if (piece == null)
            {
                continue;
            }

            int full = ArmorRules.StartDurability(piece.Id);
            if (piece.Durability < full)
            {
                Local.Bag.Worn[i] = piece with { Durability = FieldRules.Restored(piece.Durability, full, share, false) };
                mended = true;
            }
        }

        if (!mended)
        {
            return;
        }

        Local.Bag.TakeOne(slot);
        PlaySound("repair", Local.Position, Local.Zone, 0.6f);
        Local.StartWork(FieldUseLook.PatchKit, FieldUseLook.KitSeconds, false);
        BagChanged();
    }

    private void UseBinoculars()
    {
        if (Local.Busy || Local.IsHiding)
        {
            return;
        }

        int west = 0;
        int east = 0;
        foreach (ZombieActor zombie in Zombies.Values)
        {
            if (zombie.Zone != Local.Zone || !zombie.Targetable)
            {
                continue;
            }

            float dx = zombie.Position.X - Local.Position.X;
            if (Math.Abs(dx) > FieldRules.ScanRange)
            {
                continue;
            }

            if (dx < 0f)
            {
                west++;
            }
            else
            {
                east++;
            }
        }

        PlaySound("binoculars", Local.Position, Local.Zone, 0.5f);
        Local.StartWork(CrewTool.Binoculars, FieldUseLook.HeldSeconds, false);
        LocalSay(FieldRules.Scan(west, east));
    }

    private void UseCompass()
    {
        LocationInfo? target = Tracked is { } id ? KnownInfo(id) : null;
        float? angle = target != null ? CampaignState.Bearing(City.ZonePoint(Local.Zone, Local.Position.X), target.Point) : null;
        PlaySound("click", Local.Position, Local.Zone, 0.5f);
        Local.StartWork(CrewTool.Compass, FieldUseLook.HeldSeconds, false);
        LocalSay(FieldRules.Reading(angle, target?.Name));
    }

    private void TickFieldItems(float dt)
        => bedrollLeft = Math.Max(0f, bedrollLeft - dt);
}
