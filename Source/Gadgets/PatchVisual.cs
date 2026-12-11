namespace Markwardt.ZombieSurvival;

/// <summary>Draws a patch of flames (with a warm light) or a drifting smoke cloud on the ground for a few seconds, then frees itself.</summary>
public sealed partial class PatchVisual : Node2D
{
    private readonly bool fire;

    private readonly float seconds;

    private static readonly float fadeSeconds = 0.6f;

    private readonly FireLight? light;

    private readonly IReadOnlyList<Vector2> spots = [];

    private readonly List<Node2D> layers = [];

    private float age;

    /// <summary>Creates the patch at a ground point.</summary>
    public PatchVisual(Vector2 position, bool fire, float seconds, float age = 0f)
    {
        this.age = age;
        Position = position;
        this.fire = fire;
        this.seconds = seconds;
        if (!fire)
        {
            ZIndex = 20;
            return;
        }

        // The burning ground lies under everyone; the flames of the far and the near half sort against whoever stands in them.
        YSortEnabled = true;
        spots = GroundFireRules.Spots((int)position.X, GadgetRules.FireRadius);
        float half = GadgetRules.FireRadius * GroundFireRules.Squash * 0.5f;
        AddChild(new Layer(PaintGround) { ZIndex = -1 });
        layers.Add(new Layer(layer => PaintFlames(layer, true)) { Position = new Vector2(0f, -half) });
        layers.Add(new Layer(layer => PaintFlames(layer, false)) { Position = new Vector2(0f, half) });
        foreach (Node2D layer in layers)
        {
            layer.Material = new CanvasItemMaterial { LightMode = CanvasItemMaterial.LightModeEnum.Unshaded };
            AddChild(layer);
        }

        light = new FireLight(120f, 1f, false, (int)position.X, 0.9f, false);
        AddChild(light);
    }

    public override void _Process(double delta)
    {
        age += (float)delta;
        if (age >= seconds)
        {
            QueueFree();
            return;
        }

        if (light != null)
        {
            light.Strength = Strength;
        }

        foreach (Node2D layer in layers)
        {
            layer.QueueRedraw();
        }

        QueueRedraw();
    }

    /// <summary>Returns how opaque a smoke cloud is: it thickens over its first moments and thins out over the whole time.</summary>
    public static float SmokeFade(float age, float seconds)
        => Math.Clamp(Math.Min(age / 0.4f, 1f - (age / Math.Max(0.01f, seconds))), 0f, 1f);

    private float Strength => Math.Clamp((seconds - age) / fadeSeconds, 0f, 1f);

    public override void _Draw()
    {
        if (fire)
        {
            return;
        }

        float fade = SmokeFade(age, seconds);
        IReadOnlyList<(Vector2 Center, float Size)> puffs = GroundFireRules.Puffs(GadgetRules.SmokeRadius, age);

        // Each puff is a shaded heap: a darker underside, the body and a lit crown, all in whole pixel rows.
        foreach ((Vector2 center, float size) in puffs)
        {
            FlamePaint.Oval(this, center + new Vector2(0f, 3f), size, size * 0.72f, new Color(0.5f, 0.5f, 0.55f, 0.42f * fade));
        }

        foreach ((Vector2 center, float size) in puffs)
        {
            FlamePaint.Oval(this, center, size * 0.82f, size * 0.62f, new Color(0.72f, 0.72f, 0.75f, 0.5f * fade));
            FlamePaint.Oval(this, center + new Vector2(-size * 0.18f, -size * 0.22f), size * 0.45f, size * 0.32f, new Color(0.86f, 0.86f, 0.88f, 0.5f * fade));
        }
    }

    private void PaintGround(Node2D layer)
    {
        float radius = GadgetRules.FireRadius;
        float depth = radius * GroundFireRules.Squash;
        FlamePaint.Oval(layer, Vector2.Zero, radius, depth, new Color(0.08f, 0.05f, 0.05f, 0.55f * Strength));
        FlamePaint.Oval(layer, Vector2.Zero, radius * 0.82f, depth * 0.82f, new Color(1f, 0.45f, 0.08f, 0.3f * Strength));
    }

    private void PaintFlames(Node2D layer, bool far)
    {
        float strength = Strength;
        float damp = FireLight.RainShrink(FireLight.Damp);
        float clock = GameSettings.Current.ReduceFlashing ? age * 0.3f : age;
        // A layer is drawn about its own origin, which stands off the middle of the patch.
        float shift = -layer.Position.Y;
        for (int i = 0; i < spots.Count; i++)
        {
            Vector2 spot = spots[i];
            if (spot.Y < 0f != far)
            {
                continue;
            }

            float flicker = 0.7f + (0.3f * MathF.Sin((clock * (9f + (i % 5))) + (i * 2.1f)));
            float tall = (i % 4 == 0 ? 22f : 10f + (i % 5 * 2f)) * (1.15f - (Math.Abs(spot.X) / GadgetRules.FireRadius * 0.5f));
            FlamePaint.Tongue(layer, spot.X, spot.Y + shift, tall * flicker * strength * damp * Math.Min(1f, 0.35f + (age * 2f)), 4 + (i % 3), clock + i);
        }

        for (int i = far ? 0 : 1; i < 8; i += 2)
        {
            float rise = ((clock * 0.55f) + (i / 8f)) % 1f;
            float x = ((((i * 0.618f) % 1f) - 0.5f) * GadgetRules.FireRadius * 1.5f) + (rise * 10f);
            if (far)
            {
                float size = 4f + (rise * 9f);
                layer.DrawRect(new Rect2((int)(x - (size / 2f)), (int)(shift - 20f - (rise * 36f)), (int)size, (int)(size * 0.8f)), new Color(0.1f, 0.09f, 0.1f, 0.4f * (1f - rise) * strength));
            }
            else
            {
                layer.DrawRect(new Rect2((int)x, (int)(shift - 10f - (rise * 34f)), 1, 2), new Color(1f, 0.78f, 0.3f, (1f - rise) * strength));
            }
        }
    }

    private sealed partial class Layer(Action<Node2D> paint) : Node2D
    {
        public override void _Draw()
            => paint(this);
    }
}
