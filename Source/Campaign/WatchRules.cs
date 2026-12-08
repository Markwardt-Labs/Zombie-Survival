namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of the watchtower: it turns the density of the dead in a district into a few plain words. It never gives a count and only covers districts the players have walked.</summary>
public static class WatchRules
{
    /// <summary>Returns how thick the dead are in a district at a group: the district's density times the density of the group.</summary>
    public static float Density(District district, int group)
        => ZombieRoster.DistrictDensity(district) * ZombieRoster.DensityFactor(group);

    /// <summary>Returns the word for a density: sparse, scattered, crowded or thick.</summary>
    public static string Word(float density)
        => density switch
        {
            < 1.05f => "sparse",
            < 1.35f => "scattered",
            < 1.7f => "crowded",
            _ => "thick",
        };

    /// <summary>Returns the line the tower reports for a district.</summary>
    public static string Line(District district, int group)
        => $"{ContractText.DistrictName(district)}: the dead are {Word(Density(district, group))}.";

    /// <summary>Returns the lines of the districts a tower covers, in order, from the districts walked.</summary>
    public static IEnumerable<string> Report(IEnumerable<int> walked, int group)
        => walked.Where(d => Enum.IsDefined((District)d)).Order().Select(d => Line((District)d, group));
}
