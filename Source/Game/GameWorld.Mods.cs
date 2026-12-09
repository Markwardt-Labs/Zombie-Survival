namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>The seconds the player works at the bench when repairing a weapon or fitting a mod.</summary>
    public static readonly float BenchWorkSeconds = 1.3f;

    /// <summary>Gets the share of damage the local player's armor stops, for the inventory.</summary>
    public float ArmorStopped => WornReduction();

    /// <summary>Fits a mod to the held weapon at the base, paying its cost from the bag.</summary>
    public void FitMod(string modId)
    {
        WeaponMod? mod = ModRules.Find(modId);
        int slot = Local.Bag.HeldSlot;
        ItemStack? held = Local.Bag.Equipped;
        if (mod == null || held == null || CurrentBuilding < 0 || CurrentBuilding != Campaign.Base || ModRules.Blocker(held, mod, Campaign.HasProject, Local.Bag.CountOf) != null)
        {
            return;
        }

        foreach (KeyValuePair<string, int> cost in mod.Cost)
        {
            Local.Bag.Remove(cost.Key, cost.Value);
        }

        Local.Bag.Slots[slot] = ModRules.Apply(held, mod);
        PlaySound("hammer", Local.Position, Local.Zone);
        Local.StartWork(CrewTool.Wrench, BenchWorkSeconds);
        BagChanged();
        Hud.RefreshBasePanel();
    }
}
