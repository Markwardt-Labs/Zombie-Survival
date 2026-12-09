namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of the supply routes: how risky a link is, when incidents happen, which ones and what claiming a station costs.</summary>
public static class RoutePlan
{
    /// <summary>The seconds between the warning of an ambush and the zombies appearing.</summary>
    public static readonly float WarningSeconds = 20f;

    /// <summary>The seconds a player holds still to clear a blockage.</summary>
    public static readonly float ClearSeconds = 8f;

    /// <summary>How near a player stands to a blocked outpost to clear it.</summary>
    public static readonly float ClearReach = 150f;

    /// <summary>How near a player stands to a station to claim it.</summary>
    public static readonly float ClaimReach = 150f;

    /// <summary>The planks the barricade of a new station outpost takes.</summary>
    public static readonly int ClaimPlanks = 4;

    /// <summary>The nails the barricade of a new station outpost takes.</summary>
    public static readonly int ClaimNails = 4;

    /// <summary>The sandbags or scrap pieces the barricade of a new station outpost takes.</summary>
    public static readonly int ClaimFill = 2;

    /// <summary>Returns the risk of crossing a kind of access: streets 1, subway 2, rubble and sewers 3, large sewers and catacombs 4.</summary>
    public static int AccessRisk(AccessType access)
        => access switch
        {
            AccessType.Street => 1,
            AccessType.Subway => 2,
            AccessType.Rubble or AccessType.Sewer => 3,
            _ => 4,
        };

    /// <summary>Returns the extra risk of a district: none in the suburbs and midtown, one downtown and in the Medical District, two further in.</summary>
    public static int GroupRisk(District district)
        => district switch
        {
            District.Suburbs or District.Midtown => 0,
            District.Downtown or District.Medical => 1,
            _ => 2,
        };

    /// <summary>Returns the risk of a link: the worse access of its ends and the worse district, less what the guards at both ends watch, plus two for every end that has no keeper.</summary>
    public static int LinkRisk(AccessType a, AccessType b, District districtA, District districtB, int watchA, int watchB, int unmannedEnds)
        => Math.Clamp(Math.Max(AccessRisk(a), AccessRisk(b)) + Math.Max(GroupRisk(districtA), GroupRisk(districtB)) - Math.Max(0, watchA) - Math.Max(0, watchB) + (2 * Math.Max(0, unmannedEnds)), 0, 8);

    /// <summary>Returns how a risk is shown: low up to 1, medium up to 3, high above.</summary>
    public static RouteRating Rate(int risk)
        => risk <= 1 ? RouteRating.Low : risk <= 3 ? RouteRating.Medium : RouteRating.High;

    /// <summary>Returns the seconds until the next check for an incident: three to six minutes, shortened by up to half for the risk of the worst link.</summary>
    public static float Cooldown(int worstRisk, float roll)
        => (180f + (180f * Math.Clamp(roll, 0f, 1f))) * (1f - (0.1f * Math.Clamp(worstRisk, 0, 5)));

    /// <summary>Returns the odds that a check on a link of a risk finds an incident.</summary>
    public static float Chance(int risk)
        => Math.Clamp(0.1f + (0.15f * risk), 0.1f, 0.85f);

    /// <summary>Picks the incident for a roll: ambush three parts, blockage two, and theft two once the zombie group is 3 or more.</summary>
    public static RouteIncident Pick(int group, float roll)
    {
        float theft = group >= 3 ? 2f : 0f;
        float point = Math.Clamp(roll, 0f, 0.9999f) * (5f + theft);
        return point < 3f ? RouteIncident.Ambush : point < 5f ? RouteIncident.Blocked : RouteIncident.Theft;
    }

    /// <summary>Returns the zombies of an ambush: three, one more for every two risk points and for every two groups past the first.</summary>
    public static int AmbushCount(int risk, int group)
        => Math.Clamp(3 + (Math.Max(0, risk) / 2) + (Math.Max(0, group - 1) / 2), 3, 10);

    /// <summary>Returns the zombies that are found behind a cleared blockage: two or three.</summary>
    public static int ClearCount(float roll)
        => roll >= 0.5f ? 3 : 2;

    /// <summary>Returns where the broken crates of a theft lie by an outpost: beside it, clear of any rubble heap on the street that would hide them.</summary>
    public static float TheftCratesX(float outpost, IReadOnlyList<float> heaps, float width)
    {
        foreach (float offset in new[] { 70f, -70f, 170f, -170f })
        {
            float x = outpost + offset;
            if (x > 40f && x < width - 40f && heaps.All(h => Math.Abs(h - x) > RubbleReach))
            {
                return x;
            }
        }

        return Math.Clamp(outpost + 70f, 40f, width - 40f);
    }

    /// <summary>How far a rubble heap hides what lies beside it.</summary>
    public static readonly float RubbleReach = 90f;

    /// <summary>Returns the share of each item in the base storage that thieves take: 6 to 12 percent.</summary>
    public static float TheftShare(float roll)
        => 0.06f + (0.06f * Math.Clamp(roll, 0f, 1f));

    /// <summary>Returns the fortified level of a station outpost: its replacement barricade is worth two, three once the building materials source is connected.</summary>
    public static int Fortified(bool materialsConnected)
        => materialsConnected ? 3 : 2;

    /// <summary>Returns what claiming a station takes from a bag (planks, nails and two sandbags or scrap, sandbags first), or null when the bag cannot pay.</summary>
    public static Dictionary<string, int>? ClaimCost(Func<string, int> count)
    {
        if (count("planks") < ClaimPlanks || count("nails") < ClaimNails)
        {
            return null;
        }

        int sandbags = Math.Min(ClaimFill, count("sandbags"));
        int scrap = ClaimFill - sandbags;
        if (count("scrap") < scrap)
        {
            return null;
        }

        Dictionary<string, int> cost = new() { ["planks"] = ClaimPlanks, ["nails"] = ClaimNails };
        if (sandbags > 0)
        {
            cost["sandbags"] = sandbags;
        }

        if (scrap > 0)
        {
            cost["scrap"] = scrap;
        }

        return cost;
    }

    /// <summary>Returns the words that say what a station claim takes.</summary>
    public static string ClaimText()
        => $"{ClaimPlanks} planks, {ClaimNails} nails and {ClaimFill} sandbags or scrap";
}
