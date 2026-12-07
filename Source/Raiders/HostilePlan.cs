namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of the enemy survivors: when scouts and ambushes come, how outposts hold and which districts they hold.</summary>
public static class HostilePlan
{
    /// <summary>The first group in which scouts raid outposts.</summary>
    public static readonly int ScoutGroup = 3;

    /// <summary>The seconds an ambush of a party needs to wait for the next.</summary>
    public static readonly float CaravanCooldown = 600f;

    /// <summary>How close a player must be to an outpost door for a fight there to be played out instead of settled by a roll.</summary>
    public static readonly float PresenceRadius = 700f;

    /// <summary>The seconds scouts bash at the door of an outpost with no keeper before they walk in anyway.</summary>
    public static readonly float BreakInSeconds = 25f;

    /// <summary>The districts the enemy holds with camps.</summary>
    public static IReadOnlyList<District> HeldDistricts { get; } = [District.Industrial, District.OldTown];

    /// <summary>Returns the first group in which the camp of a district is manned.</summary>
    public static int CampGroup(District district)
        => district == District.OldTown ? 5 : 4;

    /// <summary>Returns whether a district is one the enemy holds with a camp.</summary>
    public static bool IsHeldDistrict(District district)
        => HeldDistricts.Contains(district);

    /// <summary>Returns the seconds until the next scouts, from a roll between zero and one; they come more often at higher groups. Before the scout group they never come.</summary>
    public static float ScoutInterval(int group, float roll)
        => group < ScoutGroup ? float.PositiveInfinity : (360f + (240f * Math.Clamp(roll, 0f, 1f))) * (1f - (0.12f * (Math.Min(group, ZombieRoster.MaxGroup) - ScoutGroup)));

    /// <summary>Returns how many scouts come: two or three, and three at the last group.</summary>
    public static int ScoutCount(int group, float roll)
        => group >= 5 || roll >= 0.5f ? 3 : 2;

    /// <summary>Returns how many raiders an ambush has besides its leader: three or four.</summary>
    public static int CaravanSize(float roll)
        => roll >= 0.5f ? 4 : 3;

    /// <summary>Returns the odds that an outpost holds against scouts: nothing without a keeper, then more for a better keeper and for every barricade on the door, less for every scout past two.</summary>
    public static float HoldChance(int watch, int barricade, int scouts)
        => watch <= 0 ? 0f : Math.Clamp(0.15f + (0.2f * watch) + (0.12f * Math.Clamp(barricade, 0, DoorState.MaxBarricade)) - (0.06f * Math.Max(0, scouts - 2)), 0.05f, 0.9f);

    /// <summary>Returns the share of an item in the base storage scouts carry off when they take an outpost, or zero most of the time.</summary>
    public static float StealShare(float roll)
        => roll < 0.15f ? 0.08f : 0f;

    /// <summary>Returns whether a hostile that is not guarding a post runs for it at this health.</summary>
    public static bool ShouldFlee(float health, float maxHealth)
        => maxHealth > 0f && health > 0f && health <= maxHealth * 0.5f;

    /// <summary>Returns whether a party is together enough to be ambushed: two or more living players within a distance of each other.</summary>
    public static bool IsParty(IReadOnlyList<float> positionsX, float within = 500f)
        => positionsX.Count >= 2 && positionsX.Max() - positionsX.Min() <= within;

    /// <summary>Returns whether the enemy is camped at a district at a group. Camps only man their post once the group they belong to is reached.</summary>
    public static bool CampActive(District district, int group)
        => IsHeldDistrict(district) && group >= CampGroup(district);
}
