namespace Markwardt.ZombieSurvival;

/// <summary>A real fire (a burning can, a brazier or a hearth): a flickering painted flame and a warm light. Fire is the only light the city still has besides batteries.</summary>
public sealed partial class FireLight : Node2D
{
    private readonly PointLight2D light = new();

    /// <summary>Gets or sets how hard it rains on the fires in the zone of the player, from zero to one: every fire burns lower and gives off steam.</summary>
    public static float Damp { get; set; }

    /// <summary>Gets how far above the position of a fire (without a bowl, at a scale of one) the base of its flame is drawn.</summary>
    public static readonly float FlameRise = 22f;

    private readonly Node2D flame;

    private readonly float energy;

    private readonly float scale;

    private readonly bool bowl;

    private readonly float phase;

    private readonly RandomNumberGenerator random = new();

    private float time;

    private float redraw;

    private float strength = 1f;

    private float[] tongues = [8f, 11f, 7f];

    /// <summary>Gets whether a body close by is warmed: false for the light of a candle, a lantern or a raider's torch.</summary>
    public bool Warms { get; init; } = true;

    public FireLight(float radius, float scale = 1f, bool bowl = false, int seed = 0, float energy = 1f, bool flameShown = true)
    {
        this.energy = energy;
        this.scale = scale;
        this.bowl = bowl;
        phase = (seed % 97) * 0.37f;
        random.Seed = (ulong)(seed + 11);
        light.Texture = LightTextures.Radial;
        light.TextureScale = radius / 64f;
        light.Color = new Color(1f, 0.62f, 0.3f);
        light.Position = new Vector2(0f, -14f * scale);
        light.Energy = 1f;
        AddChild(light);
        AddChild(new DrawLayerNode(PaintBowl));
        flame = new DrawLayerNode(PaintFlame) { LightMask = 2, Visible = flameShown };
        AddChild(flame);
    }

    /// <summary>Returns the factor on the height of a flame and the light of a fire in the rain: a full downpour takes four tenths off.</summary>
    public static float RainShrink(float damp)
        => 1f - (0.4f * Math.Clamp(damp, 0f, 1f));

    /// <summary>Gets or sets how much of its light and flame the fire shows, from zero to one, so a fire that burns out can fade instead of vanishing.</summary>
    public float Strength
    {
        get => strength;
        set
        {
            strength = Math.Clamp(value, 0f, 1f);
            flame.Modulate = flame.Modulate with { A = strength };
        }
    }

    /// <summary>Gets or sets the factor on how tall the flame stands, for a fire that is running out of wood.</summary>
    public float Height { get; set; } = 1f;

    /// <summary>Keeps the flame bright against the scene tint.</summary>
    public void Apply(LightRig rig)
    {
        Color ambient = rig.Ambient;
        flame.Modulate = new Color(1f / Math.Max(0.05f, ambient.R), 1f / Math.Max(0.05f, ambient.G), 1f / Math.Max(0.05f, ambient.B), strength);
    }

    public override void _Process(double delta)
    {
        time += (float)delta;
        redraw -= (float)delta;
        // With reduced flashing the fire keeps only its slow sway: no fast light flutter and a flame that changes shape a few times a second at most.
        bool calm = GameSettings.Current.ReduceFlashing;
        light.Energy = calm
            ? energy * strength * RainShrink(Damp) * (1f + (0.08f * MathF.Sin((time * 4f) + phase)))
            : energy * strength * RainShrink(Damp) * (1f + (0.16f * MathF.Sin((time * 13f) + phase)) + (0.1f * MathF.Sin((time * 31f) + (phase * 2f))) + (0.05f * MathF.Sin(time * 47f)));
        if (redraw <= 0f)
        {
            redraw = calm ? 0.3f : 0.09f;
            for (int i = 0; i < tongues.Length; i++)
            {
                tongues[i] = random.RandfRange(6f, 12f);
            }

            flame.QueueRedraw();
        }
    }

    private void PaintBowl(Node2D layer)
    {
        if (!bowl)
        {
            return;
        }

        Color iron = new(0.26f, 0.25f, 0.29f);
        Color rim = new(0.5f, 0.48f, 0.52f);
        layer.DrawPolygon([new Vector2(-7f, -14f), new Vector2(7f, -14f), new Vector2(4f, -8f), new Vector2(-4f, -8f)], [iron, iron, iron, iron]);
        layer.DrawRect(new Rect2(-8f, -15f, 16f, 2f), rim);
        layer.DrawLine(new Vector2(-3f, -8f), new Vector2(-6f, 0f), iron, 2f);
        layer.DrawLine(new Vector2(3f, -8f), new Vector2(6f, 0f), iron, 2f);
        layer.DrawLine(new Vector2(0f, -8f), new Vector2(0f, 0f), iron, 2f);
    }

    private void PaintFlame(Node2D layer)
    {
        float shrink = RainShrink(Damp) * Height;
        Vector2 baseAt = bowl ? new Vector2(0f, -14f) : new Vector2(0f, -FlameRise * scale);
        Color ember = new(0.95f, 0.35f, 0.08f);
        Color body = new(1f, 0.55f, 0.12f);
        Color inner = new(1f, 0.85f, 0.35f);
        layer.DrawRect(new Rect2(baseAt.X - (5f * scale), baseAt.Y - 1f, 10f * scale, 2f), ember);
        for (int i = 0; i < tongues.Length; i++)
        {
            float x = baseAt.X + ((i - 1) * 3.4f * scale);
            float h = tongues[i] * scale * shrink * (i == 1 ? 1.2f : 0.9f);
            layer.DrawPolygon([new Vector2(x - (2.6f * scale), baseAt.Y), new Vector2(x + (0.4f * scale), baseAt.Y - h), new Vector2(x + (2.6f * scale), baseAt.Y)], [body, body, ember]);
            layer.DrawPolygon([new Vector2(x - (1.4f * scale), baseAt.Y), new Vector2(x, baseAt.Y - (h * 0.62f)), new Vector2(x + (1.4f * scale), baseAt.Y)], [inner, inner, body]);
        }

        if (Damp > 0.05f)
        {
            for (int i = 0; i < 3; i++)
            {
                float rise = ((time * 9f) + (i * 5f) + phase) % 16f;
                float fade = Math.Clamp(1f - (rise / 16f), 0f, 1f) * Math.Clamp(Damp * 1.4f, 0f, 1f);
                layer.DrawRect(new Rect2(baseAt.X + ((i - 1) * 3f) + MathF.Round(MathF.Sin((time * 2f) + i) * 1.5f), baseAt.Y - 8f - rise, 3f, 2f), new Color(0.88f, 0.9f, 0.92f, 0.55f * fade));
            }
        }
    }

    private sealed partial class DrawLayerNode(Action<Node2D> paint) : Node2D
    {
        public override void _Draw()
            => paint(this);
    }
}
