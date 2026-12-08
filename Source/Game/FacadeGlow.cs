namespace Markwardt.ZombieSurvival;

/// <summary>
/// The lit windows of one building front at night, a child of the facade sprite so it sorts with it: up to three additive layers (steady lamps and tubes, candles, televisions) painted from <see cref="WindowLights"/>. The layers are made the first time the night comes, from the plan of the facade, and the node
/// only sets their strength each frame: steady ones follow the night, candles waver slowly, televisions change a few times a second. During a blackout only the candles burn.
/// </summary>
public sealed partial class FacadeGlow : Node2D
{
    private readonly IReadOnlyList<LitWindow> windows;

    private readonly Vector2I size;

    private Sprite2D? steady;

    private Sprite2D? candles;

    private Sprite2D? tvs;

    private bool made;

    public FacadeGlow(IReadOnlyList<LitWindow> windows, Vector2I size)
    {
        this.windows = windows;
        this.size = size;
        LightMask = 2;
        Visible = false;
    }

    /// <summary>Gets how many windows are lit.</summary>
    public int Count => windows.Count;

    /// <summary>Sets the strength for the night (zero by day to one), whether the power is on, the clock and the color that cancels the scene ambient.</summary>
    public void Apply(float night, bool power, float time, Color counter)
    {
        bool show = windows.Count > 0 && night > 0.02f;
        if (Visible != show)
        {
            Visible = show;
        }

        if (!show)
        {
            return;
        }

        if (!made)
        {
            Make();
        }

        Set(steady, night * (power ? 1f : 0f), counter);
        Set(candles, night * WindowLights.Level(WindowLightKind.Candle, time, 7), counter);
        if (tvs != null)
        {
            // Televisions need power; each window has its own steps, so the layer shows the busiest level of the building.
            Set(tvs, night * (power ? WindowLights.Level(WindowLightKind.Tv, time, windows.First(w => w.Kind == WindowLightKind.Tv).Seed) : 0f), counter);
        }
    }

    private static void Set(Sprite2D? sprite, float strength, Color counter)
    {
        if (sprite != null)
        {
            sprite.Modulate = new Color(counter.R, counter.G, counter.B, strength);
        }
    }

    private void Make()
    {
        made = true;
        (bool hasSteady, bool hasCandles, bool hasTvs) = WindowLights.LayersOf(windows);
        steady = hasSteady ? Layer(WindowLights.Paint(windows, size, false, false)) : null;
        candles = hasCandles ? Layer(WindowLights.Paint(windows, size, true, false)) : null;
        tvs = hasTvs ? Layer(WindowLights.Paint(windows, size, false, true)) : null;
    }

    private Sprite2D Layer(Image image)
    {
        Sprite2D sprite = new()
        {
            Texture = ImageTexture.CreateFromImage(image),
            Centered = false,
            LightMask = 2,
            Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add },
            Modulate = new Color(1f, 1f, 1f, 0f),
        };
        AddChild(sprite);
        return sprite;
    }
}
