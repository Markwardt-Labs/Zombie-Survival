namespace Markwardt.ZombieSurvival;

/// <summary>The tiling ground textures of the city.</summary>
public sealed class GroundSet
{
    public required Texture2D Asphalt { get; init; }

    public required Texture2D Sidewalk { get; init; }

    public required Texture2D Curb { get; init; }

    public required Texture2D RoadDash { get; init; }

    public required Texture2D Crosswalk { get; init; }

    public required Texture2D Roof { get; init; }

    public required Texture2D Grass { get; init; }

    public required Texture2D Gravel { get; init; }

    public required Texture2D[] Skies { get; init; }

    public required Texture2D[] Decals { get; init; }
}
