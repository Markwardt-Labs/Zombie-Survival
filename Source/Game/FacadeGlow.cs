namespace Markwardt.ZombieSurvival;

/// <summary>
/// The lit windows of one building front at night, a child of the facade sprite so it sorts with it: up to three additive layers (steady lamps and tubes, candles, televisions) painted from <see cref="WindowLights"/>, each with the patches its ground floor windows throw on the pavement below. The layers are made the first time the night comes, from the plan of the facade, and the node
/// only sets their strength each frame: steady ones follow the night, candles waver slowly, televisions change a few times a second. During a blackout only the candles burn. A front that gets somebody living in it (the player's base) is planned again.
/// </summary>
public sealed partial class FacadeGlow : Node2D
{
    private readonly Func<bool, IReadOnlyList<LitWindow>> plan;

    private readonly Vector2I size;

    private readonly IReadOnlyDictionary<Vector2I, float>? veils;

    private IReadOnlyList<LitWindow> windows;

    private bool occupied;

    private Layers steady;

    private Layers candles;

    private Layers tvs;

    private bool made;

    public FacadeGlow(Func<bool, IReadOnlyList<LitWindow>> plan, bool occupied, Vector2I size, int building = -1, IReadOnlyDictionary<Vector2I, float>? veils = null)
    {
        this.veils = veils;
        this.plan = plan;
        this.occupied = occupied;
        this.size = size;
        Building = building;
        windows = plan(occupied);
        LightMask = 2;
        Visible = false;
    }

    /// <summary>Gets the building the front belongs to.</summary>
    public int Building { get; }

    /// <summary>Gets how many windows are lit.</summary>
    public int Count => windows.Count;

    /// <summary>Gets how many patches of light the front throws on the pavement when all its lamps burn.</summary>
    public int Patches => windows.Count(w => WindowLights.Spills(w, size));

    /// <summary>Sets whether somebody holds the building now, which keeps lamps burning behind its windows.</summary>
    public void SetOccupied(bool value)
    {
        if (value == occupied)
        {
            return;
        }

        occupied = value;
        windows = plan(value);
        foreach (Node child in GetChildren())
        {
            child.QueueFree();
        }

        steady = default;
        candles = default;
        tvs = default;
        made = false;
    }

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
        if (tvs.Glass != null)
        {
            // Televisions need power; each window has its own steps, so the layer shows the busiest level of the building.
            Set(tvs, night * (power ? WindowLights.Level(WindowLightKind.Tv, time, windows.First(w => w.Kind == WindowLightKind.Tv).Seed) : 0f), counter);
        }
    }

    private static void Set(Layers layers, float strength, Color counter)
    {
        Color color = new(counter.R, counter.G, counter.B, strength);
        if (layers.Glass != null)
        {
            layers.Glass.Modulate = color;
        }

        if (layers.Spill != null)
        {
            layers.Spill.Modulate = color;
        }
    }

    private void Make()
    {
        made = true;
        (bool hasSteady, bool hasCandles, bool hasTvs) = WindowLights.LayersOf(windows);
        steady = hasSteady ? Make(false, false) : default;
        candles = hasCandles ? Make(true, false) : default;
        tvs = hasTvs ? Make(false, true) : default;
    }

    private Layers Make(bool candleLayer, bool tvLayer)
    {
        Sprite2D glass = Layer(WindowLights.Paint(windows, size, candleLayer, tvLayer, veils), Vector2.Zero);
        bool low = windows.Any(w => WindowLights.Spills(w, size) && (w.Kind == WindowLightKind.Candle) == candleLayer && (w.Kind == WindowLightKind.Tv) == tvLayer);
        Sprite2D? spill = low ? Layer(WindowLights.PaintSpill(windows, size, candleLayer, tvLayer), new Vector2(-WindowLights.SpillPad, size.Y)) : null;
        return new Layers(glass, spill);
    }

    private Sprite2D Layer(Image image, Vector2 at)
    {
        Sprite2D sprite = new()
        {
            Texture = ImageTexture.CreateFromImage(image),
            Centered = false,
            Position = at,
            LightMask = 2,
            Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add },
            Modulate = new Color(1f, 1f, 1f, 0f),
        };
        AddChild(sprite);
        return sprite;
    }

    private readonly record struct Layers(Sprite2D? Glass, Sprite2D? Spill);
}
