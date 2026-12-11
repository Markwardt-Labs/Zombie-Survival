namespace Markwardt.ZombieSurvival;

/// <summary>The tiling ground surfaces, sky backdrop and decals of the city, painted once for a seed.</summary>
public sealed class GroundArt
{
    private GroundArt()
    {
    }

    /// <summary>Gets the 512x64 tiling asphalt.</summary>
    public Texture2D Asphalt { get; private init; } = null!;

    /// <summary>Gets the 256x32 tiling paving slabs.</summary>
    public Texture2D Sidewalk { get; private init; } = null!;

    /// <summary>Gets the 32x12 curb face, tiling horizontally.</summary>
    public Texture2D Curb { get; private init; } = null!;

    /// <summary>Gets the 28x3 worn yellow dash.</summary>
    public Texture2D RoadDash { get; private init; } = null!;

    /// <summary>Gets the 48x10 worn zebra stripes, tiling horizontally.</summary>
    public Texture2D Crosswalk { get; private init; } = null!;

    /// <summary>Gets the 32x32 tiling flat roof surface.</summary>
    public Texture2D Roof { get; private init; } = null!;

    /// <summary>Gets the 384x256 tiling grass.</summary>
    public Texture2D Grass { get; private init; } = null!;

    /// <summary>Gets the 128x128 tiling gravel and dirt.</summary>
    public Texture2D Gravel { get; private init; } = null!;

    /// <summary>Gets the four skies (night, dawn, day, dusk), each as separate 640x200 layers.</summary>
    public SkyLayers[] Skies { get; private init; } = [];

    /// <summary>Gets twelve small ground decals.</summary>
    public Texture2D[] Decals { get; private init; } = [];

    /// <summary>Paints everything for the seed to canvases and images without touching a texture, so it can run on a worker thread.</summary>
    public static Painted Paint(int seed)
        => new(
            [GroundTiles.Asphalt(seed), GroundTiles.Sidewalk(seed), GroundTiles.Curb(seed), GroundTiles.RoadDash(seed), GroundTiles.Crosswalk(seed), GroundTiles.Roof(seed), GroundTiles.Grass(seed), GroundTiles.Gravel(seed)],
            [.. Enum.GetValues<SkyPhase>().Select(phase => GroundSky.Layers(seed, phase))],
            [.. GroundDecals.All(seed)]);

    /// <summary>Paints and uploads everything for the seed on the calling thread, which must be the main one.</summary>
    public static GroundArt Build(int seed)
        => Paint(seed).Upload();

    /// <summary>The ground art as pixels, before it is uploaded.</summary>
    public sealed class Painted(PixelCanvas[] tiles, SkyPaint[] skies, PixelCanvas[] decals)
    {
        /// <summary>Makes the textures; call it on the main thread.</summary>
        public GroundArt Upload()
            => new()
            {
                Asphalt = tiles[0].ToTexture(),
                Sidewalk = tiles[1].ToTexture(),
                Curb = tiles[2].ToTexture(),
                RoadDash = tiles[3].ToTexture(),
                Crosswalk = tiles[4].ToTexture(),
                Roof = tiles[5].ToTexture(),
                Grass = tiles[6].ToTexture(),
                Gravel = tiles[7].ToTexture(),
                Skies = [.. skies.Select(s => s.Upload())],
                Decals = [.. decals.Select(d => (Texture2D)d.ToTexture())],
            };
    }
}
