namespace Markwardt.ZombieSurvival;

/// <summary>The painted picture behind the loading screen: a view of the city painted on a worker, fading in once it is ready (slowly when flashing is reduced), with a dark band along the bottom so the message, the bar and the line stay readable.</summary>
public sealed partial class LoadingBackdrop : Control
{
    private readonly SceneView scene;

    private readonly Control band = new() { MouseFilter = MouseFilterEnum.Ignore };

    private float shown;

    /// <summary>Creates a backdrop that starts painting the picture for a seed at once.</summary>
    public LoadingBackdrop(int seed, SceneKind? kind = null)
    {
        MouseFilter = MouseFilterEnum.Ignore;
        SetAnchorsPreset(LayoutPreset.FullRect);
        scene = new SceneView(kind ?? MenuScenes.PickLoading(seed), seed) { Modulate = new Color(1f, 1f, 1f, 0f) };
        scene.SetAnchorsPreset(LayoutPreset.FullRect);
        AddChild(scene);
        band.SetAnchorsPreset(LayoutPreset.FullRect);
        band.Draw += DrawBand;
        AddChild(band);
    }

    /// <summary>Gets the picture shown.</summary>
    public SceneKind Kind => scene.Kind;

    /// <summary>Gets how far the picture has faded in, from 0 to 1.</summary>
    public float Shown => shown;

    /// <summary>Returns the seconds the picture takes to fade in or out: gentler when screen flashing is reduced.</summary>
    public static float FadeSeconds(bool reduceFlashing)
        => reduceFlashing ? 1.2f : 0.45f;

    public override void _Process(double delta)
    {
        if (!scene.Painted || shown >= 1f)
        {
            return;
        }

        shown = Math.Min(1f, shown + ((float)delta / FadeSeconds(GameSettings.Current.ReduceFlashing)));
        scene.Modulate = new Color(1f, 1f, 1f, shown);
        band.QueueRedraw();
    }

    public override void _Notification(int what)
    {
        if (what == NotificationResized)
        {
            band.QueueRedraw();
        }
    }

    private void DrawBand()
    {
        // A soft shade from the lower third down, so the picture stays visible and the words stay readable.
        float top = Size.Y * 0.68f;
        Color clear = new(0.02f, 0.015f, 0.03f, 0f);
        Color dark = new(0.02f, 0.015f, 0.03f, 0.85f);
        float middle = top + ((Size.Y - top) * 0.55f);
        band.DrawPolygon([new Vector2(0f, top), new Vector2(Size.X, top), new Vector2(Size.X, middle), new Vector2(0f, middle)], [clear, clear, dark, dark]);
        band.DrawPolygon([new Vector2(0f, middle), new Vector2(Size.X, middle), new Vector2(Size.X, Size.Y), new Vector2(0f, Size.Y)], [dark, dark, dark, dark]);
    }
}
