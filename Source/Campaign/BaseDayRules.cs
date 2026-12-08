namespace Markwardt.ZombieSurvival;

/// <summary>What a new day brings to the base besides raids.</summary>
public enum BaseDayKind : byte
{
    /// <summary>Nothing in particular happens.</summary>
    Ordinary = 0,

    /// <summary>A quiet day: the dead keep away and no world event breaks it.</summary>
    Quiet = 1,

    /// <summary>A caller turns up at the gate.</summary>
    Visitor = 2,

    /// <summary>A patrol of the wardens looks the base over.</summary>
    Inspection = 3,
}

/// <summary>The pure rules of the days at the base, rolled from the seed and the day so every peer agrees: some days are quiet, some bring a visitor and some an inspection, and the base only has them once it is set up.</summary>
public static class BaseDayRules
{
    /// <summary>The days a base must have stood before anything of this kind comes.</summary>
    public static readonly int FirstDay = 3;

    /// <summary>The seconds a quiet day holds back the next world event.</summary>
    public static readonly float QuietHold = 150f;

    /// <summary>The defense a base needs to pass an inspection.</summary>
    public static readonly int PassDefense = 8;

    /// <summary>The share a gatehouse adds to the chance of a visitor.</summary>
    public static readonly float GatehouseVisitors = 0.05f;

    /// <summary>The share a quiet room adds to the chance of a quiet day.</summary>
    public static readonly float QuietRoomBonus = 0.1f;

    /// <summary>The defense a gatehouse takes off what an inspection asks for.</summary>
    public static readonly int GatehouseEase = 2;

    /// <summary>Returns the dressing the base wears for the kind of day: lanterns and laundry on a quiet day, wardens at the gate on an inspection, nothing otherwise.</summary>
    public static BaseDayLook LookOf(BaseDayKind kind)
        => kind switch
        {
            BaseDayKind.Quiet => BaseDayLook.Quiet,
            BaseDayKind.Inspection => BaseDayLook.Inspection,
            _ => BaseDayLook.None,
        };

    /// <summary>Returns what the day brings, from a roll between zero and one. A visitor is likelier with the radio network and the trader rank, and an inspection comes only once the wardens know the base.</summary>
    public static BaseDayKind Roll(int day, bool hasBase, bool raidedYesterday, bool radioNetwork, int traderRank, int wardenRank, float roll, bool gatehouse = false, bool quietRoom = false, float scoutBonus = 0f)
    {
        if (!hasBase || day < FirstDay)
        {
            return BaseDayKind.Ordinary;
        }

        float visitor = 0.18f + (radioNetwork ? 0.08f : 0f) + (gatehouse ? GatehouseVisitors : 0f) + scoutBonus + (0.03f * Math.Clamp(traderRank, 0, 4));
        float inspection = day >= 6 ? 0.08f + (0.03f * Math.Clamp(wardenRank, 0, 4)) : 0f;
        float quiet = (raidedYesterday ? 0.12f : 0.3f) + (quietRoom ? QuietRoomBonus : 0f);
        if (roll < visitor)
        {
            return BaseDayKind.Visitor;
        }

        if (roll < visitor + inspection)
        {
            return BaseDayKind.Inspection;
        }

        return roll < visitor + inspection + quiet ? BaseDayKind.Quiet : BaseDayKind.Ordinary;
    }

    /// <summary>Returns whether an inspection is passed: the base has a defense of at least <see cref="PassDefense"/> and at least one survivor stands guard.</summary>
    public static bool Passes(int defense, int survivors, bool gatehouse = false, int ease = 0)
        => defense >= PassDefense - (gatehouse ? GatehouseEase : 0) - ease && survivors >= 1;
}
