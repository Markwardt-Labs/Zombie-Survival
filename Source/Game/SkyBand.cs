namespace Markwardt.ZombieSurvival;

/// <summary>One scrolling layer of the sky: a tiled texture that slides at a fraction of the camera's speed, crossfaded between two skies. A factor of zero stays fixed on the screen.</summary>
public sealed partial class SkyBand : Node2D
{
    private readonly float width;

    private readonly float factor;

    private readonly Func<SkyLayers, Texture2D?> pick;

    private SkyLayers? from;

    private SkyLayers? to;

    private float blend;

    public SkyBand(float width, float factor, Func<SkyLayers, Texture2D?> pick)
    {
        this.width = width;
        this.factor = factor;
        this.pick = pick;
        LightMask = 2;
    }

    /// <summary>Places the layer for a camera centre x so it moves at its fraction of the world's speed.</summary>
    public void Follow(float cameraX)
        => Position = new Vector2(MathF.Round((1f - factor) * cameraX), 0f);

    /// <summary>Sets the skies to draw and how far to fade toward the second.</summary>
    public void Show(SkyLayers first, SkyLayers second, float amount)
    {
        if (first != from || second != to || Math.Abs(amount - blend) > 0.01f)
        {
            from = first;
            to = second;
            blend = amount;
            QueueRedraw();
        }
    }

    public override void _Draw()
    {
        if (from is null || to is null)
        {
            return;
        }

        // The visible part of the layer is 640 px centred on factor * cameraX; the backdrop origin sits one tile left of the screen so its middle tile is exactly the screen.
        Rect2 area = factor <= 0f ? new Rect2(-960, 0, 1920, 200) : new Rect2(-400, 0, (factor * width) + 800, 200);
        Texture2D? first = pick(from);
        if (first != null)
        {
            DrawTextureRect(first, area, true);
        }

        Texture2D? second = pick(to);
        if (blend > 0.01f && to != from && second != null)
        {
            DrawTextureRect(second, area, true, new Color(1, 1, 1, blend));
        }
    }
}
