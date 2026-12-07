namespace Markwardt.ZombieSurvival;

/// <summary>How wide each kind of building may be on its street; the facade art defines the ranges.</summary>
public static class BuildingSizes
{
    /// <summary>Returns the allowed facade width range of a kind of building.</summary>
    public static Vector2I Range(BuildingType type)
        => type == BuildingType.Manor ? new Vector2I(400, 520) : FacadePainter.WidthRange(Enum.Parse<BuildingKind>(type.ToString()));

    /// <summary>Returns the empty pixels on each side of a kind's facade image, which neighbouring buildings overlap so that walls touch.</summary>
    public static int Inset(BuildingType type)
        => type == BuildingType.Manor ? 0 : FacadePainter.WallInset(Enum.Parse<BuildingKind>(type.ToString()));

    /// <summary>Returns the range of the width of the wall itself, without the empty sides of the image.</summary>
    public static Vector2I WallRange(BuildingType type)
        => Range(type) - new Vector2I(2 * Inset(type), 2 * Inset(type));
}
