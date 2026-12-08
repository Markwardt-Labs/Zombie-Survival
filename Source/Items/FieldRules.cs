namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of the field kits and scouting tools: how much a repair kit or patch kit restores, when a bedroll can be used and what binoculars and a compass tell.</summary>
public static class FieldRules
{
    /// <summary>The share of a weapon's full condition a repair kit gives back.</summary>
    public static readonly float RepairShare = 0.45f;

    /// <summary>How much more a repair kit restores at a base with a repair rack.</summary>
    public static readonly float RackBonus = 0.25f;

    /// <summary>The share of an armor piece's full condition a patch kit gives back.</summary>
    public static readonly float PatchShare = 0.4f;

    /// <summary>Returns the share of full condition a repair kit gives back: a tape patch 20 percent, the repair kit 45, the armorer's kit 80 for a weapon, and for worn armor the patch kit 40 and the tailor's kit 75.</summary>
    public static float KitShare(string kit)
        => kit switch
        {
            "quickpatch" => 0.2f,
            "masterkit" => 0.8f,
            "tailorkit" => 0.75f,
            "patchkit" => PatchShare,
            _ => RepairShare,
        };

    /// <summary>The share of maximum health a night on a bedroll restores.</summary>
    public static readonly float BedrollHealth = 0.35f;

    /// <summary>The seconds before a bedroll can be used again.</summary>
    public static readonly float BedrollCooldown = 180f;

    /// <summary>The distance within which an awake zombie keeps a player from resting.</summary>
    public static readonly float RestDistance = 320f;

    /// <summary>How far along the street binoculars see, in pixels.</summary>
    public static readonly float ScanRange = 900f;

    /// <summary>Returns the condition a weapon or armor piece has after a repair of a share of its full condition, never above full.</summary>
    public static int Restored(int durability, int full, float share, bool rack)
        => Math.Min(full, durability + (int)MathF.Ceiling(full * share * (rack ? 1f + RackBonus : 1f)));

    /// <summary>Returns the scrap a repair at the bench costs: one with a repair rack, two without.</summary>
    public static int BenchScrap(bool rack)
        => rack ? 1 : 2;

    /// <summary>Returns whether a bedroll can be used: nothing awake close by, the cooldown is over and something would be restored.</summary>
    public static bool CanRest(float nearestAwake, float cooldownLeft, bool hurtOrTired)
        => nearestAwake > RestDistance && cooldownLeft <= 0f && hurtOrTired;

    /// <summary>Returns what the player says after looking along the street: how many of the dead there are to the west and to the east.</summary>
    public static string Scan(int west, int east)
    {
        int total = west + east;
        if (total == 0)
        {
            return "Nothing moving out there.";
        }

        string where = west == 0 ? "to the east" : east == 0 ? "to the west" : "on both sides";
        return total switch
        {
            1 => $"One of them, {where}.",
            <= 3 => $"A couple of them, {where}.",
            <= 7 => $"A handful, {where}.",
            <= 14 => $"A dozen or so, {where}.",
            _ => $"A crowd, {where}. Best to go around.",
        };
    }

    /// <summary>Returns the compass point an angle on the city plane (zero is east, a quarter turn is south) points at.</summary>
    public static string Direction(float radians)
    {
        string[] points = ["east", "south east", "south", "south west", "west", "north west", "north", "north east"];
        int index = (int)MathF.Round(radians / (MathF.PI / 4f));
        return points[((index % 8) + 8) % 8];
    }

    /// <summary>Returns what the player says after reading the compass; with nothing tracked the needle just wanders.</summary>
    public static string Reading(float? radians, string? place)
        => radians == null ? "The needle wanders. Nothing is marked on the map." : $"The needle points {Direction(radians.Value)}, toward the {place ?? "place"} I marked.";
}
