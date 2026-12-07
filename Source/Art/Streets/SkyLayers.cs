namespace Markwardt.ZombieSurvival;

/// <summary>The painted layers of one sky, back to front: the 640x200 backdrop with stars, sun or moon, the clouds and three ranks of distant skyline (far to near). Clouds and skyline are transparent and tile horizontally.</summary>
public sealed record SkyLayers(Texture2D Backdrop, Texture2D Clouds, Texture2D[] Skyline);
