namespace Markwardt.ZombieSurvival;

/// <summary>The painted layers of one sky, back to front: the 640x200 backdrop with stars, sun or moon, the clouds and three ranks of distant skyline (far to near). Clouds and skyline are transparent and tile horizontally.</summary>
public sealed record SkyLayers(Texture2D Backdrop, Texture2D Clouds, Texture2D[] Skyline)
{
    /// <summary>Gets the far horizon with its smoke columns, drawn behind the skyline ranks; null for the shared sky of the menu, which has none.</summary>
    public Texture2D? Horizon { get; init; }
}

/// <summary>The images of one sky before they are textures, so they can be painted on a worker thread.</summary>
public sealed record SkyPaint(Image Backdrop, Image Clouds, Image[] Skyline)
{
    /// <summary>Makes the textures; call it on the main thread.</summary>
    public SkyLayers Upload()
        => new(ImageTexture.CreateFromImage(Backdrop), ImageTexture.CreateFromImage(Clouds), [.. Skyline.Select(i => (Texture2D)ImageTexture.CreateFromImage(i))]);
}
