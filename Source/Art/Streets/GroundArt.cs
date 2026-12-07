namespace Markwardt.ZombieSurvival;

/// <summary>The tiling ground surfaces, sky backdrop, decals and vignette of the city, painted once for a seed.</summary>
public sealed class GroundArt
{
    private GroundArt()
    {
    }

    /// <summary>Gets the 64x64 tiling asphalt.</summary>
    public Texture2D Asphalt { get; private init; } = null!;

    /// <summary>Gets the 32x32 tiling paving slabs.</summary>
    public Texture2D Sidewalk { get; private init; } = null!;

    /// <summary>Gets the 32x12 curb face, tiling horizontally.</summary>
    public Texture2D Curb { get; private init; } = null!;

    /// <summary>Gets the 28x3 worn yellow dash.</summary>
    public Texture2D RoadDash { get; private init; } = null!;

    /// <summary>Gets the 48x10 worn zebra stripes, tiling horizontally.</summary>
    public Texture2D Crosswalk { get; private init; } = null!;

    /// <summary>Gets the 32x32 tiling flat roof surface.</summary>
    public Texture2D Roof { get; private init; } = null!;

    /// <summary>Gets the 32x32 tiling grass.</summary>
    public Texture2D Grass { get; private init; } = null!;

    /// <summary>Gets the 32x32 tiling gravel and dirt.</summary>
    public Texture2D Gravel { get; private init; } = null!;

    /// <summary>Gets the four 640x200 skies (night, dawn, day, dusk), each with a skyline along the bottom.</summary>
    public Texture2D[] Skies { get; private init; } = [];

    /// <summary>Gets twelve small ground decals.</summary>
    public Texture2D[] Decals { get; private init; } = [];

    /// <summary>Gets the 640x360 dithered corner vignette.</summary>
    public Texture2D Vignette { get; private init; } = null!;

    /// <summary>Paints everything for the seed.</summary>
    public static GroundArt Build(int seed)
        => new()
        {
            Asphalt = GroundTiles.Asphalt(seed).ToTexture(),
            Sidewalk = GroundTiles.Sidewalk(seed).ToTexture(),
            Curb = GroundTiles.Curb(seed).ToTexture(),
            RoadDash = GroundTiles.RoadDash(seed).ToTexture(),
            Crosswalk = GroundTiles.Crosswalk(seed).ToTexture(),
            Roof = GroundTiles.Roof(seed).ToTexture(),
            Grass = GroundTiles.Grass(seed).ToTexture(),
            Gravel = GroundTiles.Gravel(seed).ToTexture(),
            Skies = Enum.GetValues<SkyPhase>().Select(phase => (Texture2D)GroundSky.Sky(seed, phase)).ToArray(),
            Decals = GroundDecals.All(seed).Select(d => (Texture2D)d.ToTexture()).ToArray(),
            Vignette = GroundSky.Vignette(),
        };
}
