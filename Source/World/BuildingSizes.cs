namespace Markwardt.ZombieSurvival;

/// <summary>How wide each kind of building may be on its street; the facade art defines the ranges.</summary>
public static class BuildingSizes
{
    /// <summary>Returns the allowed facade width range of a kind of building.</summary>
    public static Vector2I Range(BuildingType type)
        => type == BuildingType.Manor ? new Vector2I(400, 520) : FacadePainter.WidthRange(Enum.Parse<BuildingKind>(type.ToString()));
}
