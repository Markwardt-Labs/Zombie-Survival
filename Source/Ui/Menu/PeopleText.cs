namespace Markwardt.ZombieSurvival;

/// <summary>Pure text of the people page. Totals of who exists (specialists, free places) are never printed; the capacity of the base only once a base is set.</summary>
public static class PeopleText
{
    /// <summary>Returns the heading over the survivors: their number, with the capacity of the base once there is a base.</summary>
    public static string SurvivorsHeader(int count, int capacity, bool baseSet)
        => baseSet ? $"Survivors  {count} of {capacity}" : $"Survivors  {count}";

    /// <summary>Returns the heading over the specialists met, with no total.</summary>
    public static string SpecialistsHeader(int count)
        => $"Specialists  {count}  (not counted in the capacity)";

    /// <summary>Returns the source a role needs, or null when it needs none.</summary>
    public static SourceKind? RoleSource(SurvivorRole role)
        => role switch
        {
            SurvivorRole.Crafter => SourceKind.Materials,
            SurvivorRole.Medic => SourceKind.Medicine,
            SurvivorRole.Farmer => SourceKind.Food,
            SurvivorRole.Engineer => SourceKind.Parts,
            _ => null,
        };

    /// <summary>Returns the line of what the roster gives the base, listing only the parts above zero, or an empty text.</summary>
    public static string Effects(int guard, int craft, int engineer, int farm, float healing, double farmInterval)
    {
        List<string> parts = [];
        if (guard > 0)
        {
            parts.Add($"Guard strength {guard}");
        }

        if (craft > 0)
        {
            parts.Add($"Craft speed {craft}");
        }

        if (engineer > 0)
        {
            parts.Add($"Engineer level {engineer}");
        }

        if (farm > 0)
        {
            parts.Add($"Harvest {farm} beans per {farmInterval:0} s");
        }

        if (healing > 0f)
        {
            parts.Add($"Healing {healing:0} per s");
        }

        return string.Join("    ", parts);
    }
}
