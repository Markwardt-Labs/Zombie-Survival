namespace Markwardt.ZombieSurvival;

/// <summary>The assumptions about a looter walking a district: how long a search of one container really takes once doors, zombies, walking and trips back to the base are counted, and how much of the play time goes into looting at all.</summary>
public static class RouteModel
{
    /// <summary>The seconds one search takes with no skill (the code uses 0.95).</summary>
    public static readonly float SearchSeconds = 0.95f;

    /// <summary>The walking speed in pixels per second: walking is 84, sprinting 136, and a looter mixes them.</summary>
    public static readonly float WalkPixelsPerSecond = 100f;

    /// <summary>The seconds to find and search a prop in the street, such as a car trunk or a dumpster, which takes two to four seconds and needs no door.</summary>
    public static readonly float StreetSearchSeconds = 6f;

    /// <summary>The seconds spent at a door going in or coming out.</summary>
    public static readonly float DoorSeconds = 5f;

    /// <summary>The seconds it takes to put down one zombie of group one, healing and repositioning included.</summary>
    public static readonly float SecondsPerZombie = 4.5f;

    /// <summary>The items a looter carries home in one trip: a sixteen slot bag of mixed stacks.</summary>
    public static readonly float ItemsPerTrip = 45f;

    /// <summary>The seconds of a round trip to the base for each group of the district walked, from the street door of the base.</summary>
    public static readonly float TripSecondsPerGroup = 70f;

    /// <summary>The share of play time spent on the looting route; the rest goes to the base, crafting, healing, hordes, elites, outposts and waiting out the night.</summary>
    public static readonly float Focus = 0.4f;

    /// <summary>The share of the containers of a district a looter opens in the end; locked, trapped and out of the way ones stay shut.</summary>
    public static readonly float Thoroughness = 0.8f;

    /// <summary>Returns the group of a district, which sets how hard its zombies are and when it opens.</summary>
    public static int GroupOf(District district)
        => SourceCatalog.All.First(s => s.District == district).Group;

    /// <summary>Returns the average seconds of play for one search in a district, counting the walk, the doors, the zombies and the trips home.</summary>
    public static float SecondsPerSearch(DistrictSupply supply)
    {
        int group = GroupOf(supply.District);
        float doorToDoor = supply.StreetPixels / Math.Max(1f, supply.BuildingsPerStreet) / WalkPixelsPerSecond;
        float fight = supply.ZombiesPerBuilding * ZombieRoster.DensityFactor(group) * ZombieRoster.HealthFactor(group) * SecondsPerZombie;
        float perBuilding = (2f * DoorSeconds) + doorToDoor + fight;
        float perContainer = SearchSeconds + (supply.InteriorPixelsPerContainer / WalkPixelsPerSecond);
        float interior = perContainer + (perBuilding / Math.Max(1f, supply.ContainersPerBuilding));
        float outdoorShare = supply.Containers <= 0f ? 0f : supply.StreetContainers / supply.Containers;
        float trips = TripSecondsPerGroup * group / Math.Max(1f, ItemsPerTrip / Math.Max(0.5f, supply.ItemsPerSearch));
        return (interior * (1f - outdoorShare)) + (StreetSearchSeconds * outdoorShare) + trips;
    }

    /// <summary>Returns the searches a player makes in a minute of play, taking the focus into account.</summary>
    public static float SearchesPerMinute(DistrictSupply supply, float? focus = null)
        => 60f / SecondsPerSearch(supply) * (focus ?? Focus);

    /// <summary>Returns the containers a looter will open in a district in the end.</summary>
    public static float Searchable(DistrictSupply supply)
        => supply.Containers * Thoroughness;

    /// <summary>Returns how many of an item a player brings in per minute of play searching a district, before it runs out.</summary>
    public static float IncomePerMinute(DistrictSupply supply, string item, float? focus = null)
        => SearchesPerMinute(supply, focus) * supply.PerSearch.GetValueOrDefault(item);

    /// <summary>Returns the minutes of play it takes to open every container a looter will open in a district.</summary>
    public static float MinutesToExhaust(DistrictSupply supply, float? focus = null)
        => Searchable(supply) / SearchesPerMinute(supply, focus);
}
