namespace Markwardt.ZombieSurvival;

/// <summary>Where a dock sits along one axis of its parent.</summary>
public enum DockAlign
{
    /// <summary>Against the left or top edge.</summary>
    Start,

    /// <summary>Centred.</summary>
    Center,

    /// <summary>Against the right or bottom edge.</summary>
    End,
}

/// <summary>Pure maths that keeps the interface the same physical size at every window size. The world is stretched from the 640x360 base canvas by the window; the interface is drawn in its own layer with a counter scale, so one interface unit is <see cref="BaseUiScale"/> window pixels (times the interface size setting) wherever the window is.</summary>
public static class UiMetrics
{
    /// <summary>The window pixels one interface unit covers at the 100 percent setting. At 1280x720 the world is stretched by exactly this.</summary>
    public static readonly float BaseUiScale = 2f;

    /// <summary>The size the interface and world are designed for.</summary>
    public static readonly Vector2 BaseSize = new(640f, 360f);

    /// <summary>Returns the factor the window applies to the base canvas, which keeps its aspect: the smaller of the two axis ratios.</summary>
    public static float Stretch(Vector2 window, Vector2 baseSize)
        => baseSize.X <= 0f || baseSize.Y <= 0f ? 1f : Math.Max(0.01f, Math.Min(window.X / baseSize.X, window.Y / baseSize.Y));

    /// <summary>Returns the window pixels one interface unit covers: <see cref="BaseUiScale"/> times the setting, but never more than the stretch times the setting, so a window smaller than twice the base canvas still fits at least the base canvas (divided by the setting) of interface.</summary>
    public static float PixelScale(Vector2 window, Vector2 baseSize, float setting)
        => Math.Max(0.5f, setting) * Math.Min(BaseUiScale, Stretch(window, baseSize));

    /// <summary>Returns the scale a canvas layer needs so its units cover <paramref name="pixelScale"/> window pixels while the canvas is stretched by <paramref name="stretch"/>.</summary>
    public static float LayerScale(float pixelScale, float stretch)
        => pixelScale / Math.Max(0.01f, stretch);

    /// <summary>Returns the size of the interface in its own units: the whole window, letterbox bars included.</summary>
    public static Vector2 Logical(Vector2 window, float pixelScale)
        => window / Math.Max(0.01f, pixelScale);

    /// <summary>Returns the size of the world view in base canvas units, which is larger than the base canvas along the axis where the window is longer.</summary>
    public static Vector2 Visible(Vector2 window, float stretch)
        => window / Math.Max(0.01f, stretch);

    /// <summary>Returns the part of a visible area, in base canvas units, that shows the picture of the base canvas centred; the rest is letterbox.</summary>
    public static Rect2 Picture(Vector2 visible, Vector2 baseSize)
        => new(((visible - baseSize) / 2f).Max(Vector2.Zero), baseSize);

    /// <summary>Returns the same picture area in interface units.</summary>
    public static Rect2 PictureLogical(Vector2 window, Vector2 baseSize, float pixelScale)
    {
        float stretch = Stretch(window, baseSize);
        Vector2 size = baseSize * stretch / Math.Max(0.01f, pixelScale);
        return new Rect2(((Logical(window, pixelScale) - size) / 2f).Max(Vector2.Zero), size);
    }

    /// <summary>Returns the scale, never above one, that makes a design block fit the available room.</summary>
    public static float FitScale(Vector2 available, Vector2 design)
        => design.X <= 0f || design.Y <= 0f || available.X <= 0f || available.Y <= 0f ? 1f : Math.Min(1f, Math.Min(available.X / design.X, available.Y / design.Y));

    /// <summary>Returns how far a block laid out for the base canvas moves so it sits against an edge or the centre of a parent of another size.</summary>
    public static Vector2 DockOffset(Vector2 parent, Vector2 design, DockAlign horizontal, DockAlign vertical)
        => new(Along(parent.X, design.X, horizontal), Along(parent.Y, design.Y, vertical));

    private static float Along(float parent, float design, DockAlign align)
        => align switch
        {
            DockAlign.Start => 0f,
            DockAlign.Center => MathF.Round((parent - design) / 2f),
            _ => parent - design,
        };
}
