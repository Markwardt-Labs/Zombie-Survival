namespace Markwardt.ZombieSurvival;

/// <summary>What the quick heal key reaches for.</summary>
public static class QuickHealRules
{
    private static readonly string[] preferred = ["bandage", "painkillers", "beans", "bar", "medkit"];

    /// <summary>Returns the bag slot to use, or minus one when nothing safe heals: the everyday remedies first, then any other medicine and then any food, the one that heals most first. Nothing that makes the eater drowsy or may make them sick is picked.</summary>
    public static int Pick(IReadOnlyList<ItemStack?> slots)
    {
        foreach (string id in preferred)
        {
            for (int i = 0; i < slots.Count; i++)
            {
                if (slots[i]?.Id == id)
                {
                    return i;
                }
            }
        }

        int best = -1;
        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i]?.Def is not { IsUsable: true, Heal: > 0 } def || !Safe(def.Id))
            {
                continue;
            }

            if (best < 0 || Better(def, slots[best]!.Def))
            {
                best = i;
            }
        }

        return best;
    }

    /// <summary>Returns whether using a food, drink or medicine would do nothing, so it is kept: it only heals a full body, and neither binds a bleed, feeds a need nor starts a condition worth having while unhurt.</summary>
    public static bool Wasted(ItemDef def, bool fullHealth, bool bleeding, bool wanted)
        => def.Heal > 0 && fullHealth && def.Stamina <= 0 && !(bleeding && VitalRules.StopsBleeding(def.Id)) && !wanted && !VitalRules.Of(def.Id).Any(e => e.Kind is not (VitalKind.Mending or VitalKind.Drowsy));

    private static bool Safe(string id)
        => IllnessRules.SicknessChance(id, false) <= 0f && !VitalRules.Of(id).Any(e => e.Kind == VitalKind.Drowsy);

    private static bool Better(ItemDef candidate, ItemDef held)
    {
        bool medicine = candidate.Kind == ItemKind.Medicine;
        return medicine != (held.Kind == ItemKind.Medicine) ? medicine : candidate.Heal > held.Heal;
    }
}
