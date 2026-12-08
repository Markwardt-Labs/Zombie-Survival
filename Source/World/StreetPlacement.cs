namespace Markwardt.ZombieSurvival;

/// <summary>Where on a street an outdoor prop makes sense: only on the sidewalks, only on the road, or on either.</summary>
public enum StreetPlacement
{
    /// <summary>Street furniture, fixtures, stalls and heavy clutter: stands on the back or front sidewalk rows.</summary>
    Sidewalk,

    /// <summary>Vehicles, barricades and road signs: stands on the road rows either side of the lane.</summary>
    Road,

    /// <summary>Litter, cones, dumpsters and flat decals that turn up on the sidewalk as well as the road.</summary>
    Any,
}

/// <summary>Tells which rows of a street a <see cref="StreetPlacement"/> may use.</summary>
public static class StreetPlacements
{
    /// <summary>The foot y at which the road starts: the front sidewalk row ends above it and the upper road row begins at it.</summary>
    public static readonly float RoadTop = CityMap.FloorTop + 45f;

    /// <summary>Returns whether a prop with a placement may stand with its foot at a y of a street.</summary>
    public static bool Allows(StreetPlacement placement, float footY)
        => placement switch
        {
            StreetPlacement.Sidewalk => footY < RoadTop,
            StreetPlacement.Road => footY >= RoadTop,
            _ => true,
        };

    /// <summary>Returns whether a prop with a placement may stand in a row of the placer.</summary>
    public static bool Allows(StreetPlacement placement, StreetPropPlacer.Row row)
        => placement == StreetPlacement.Any || (placement == StreetPlacement.Sidewalk) == (row is StreetPropPlacer.Row.Back or StreetPropPlacer.Row.Front);
}
