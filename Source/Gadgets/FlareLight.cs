namespace Markwardt.ZombieSurvival;

/// <summary>A burning flare on the ground: a small sputtering flame and a bright red light that fades out over its last seconds. It works in tunnels and rooms like any other light.</summary>
public sealed partial class FlareLight : Node2D
{
    private static readonly float lightRadius = 230f;

    private readonly PointLight2D light = new();

    private readonly Node2D flame;

    private readonly RandomNumberGenerator random = new();

    private float left;

    private float time;

    private float redraw;

    private float spark = 5f;

    /// <summary>Creates a flare that burns for some seconds.</summary>
    public FlareLight(int id, float seconds)
    {
        Id = id;
        left = seconds;
        random.Seed = (ulong)(id + 5);
        light.Texture = LightTextures.Radial;
        light.TextureScale = lightRadius / 64f;
        light.Color = new Color(1f, 0.18f, 0.1f);
        light.Position = new Vector2(0f, -5f);
        AddChild(light);
        flame = new FlamePaint(Paint) { LightMask = 2 };
        AddChild(flame);
    }

    /// <summary>Gets the id of the flare.</summary>
    public int Id { get; }

    /// <summary>Keeps the flame bright against the scene tint, as fires do.</summary>
    public void Apply(LightRig rig)
    {
        Color ambient = rig.Ambient;
        flame.Modulate = new Color(1f / Math.Max(0.05f, ambient.R), 1f / Math.Max(0.05f, ambient.G), 1f / Math.Max(0.05f, ambient.B));
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        time += dt;
        left -= dt;
        redraw -= dt;
        float fade = Math.Clamp(left / 3f, 0f, 1f);
        light.Energy = fade * (1.5f + (0.25f * MathF.Sin(time * 17f)) + (0.15f * MathF.Sin(time * 41f)));
        if (redraw <= 0f)
        {
            redraw = 0.07f;
            spark = random.RandfRange(3f, 8f);
            flame.QueueRedraw();
        }

        if (left <= 0f)
        {
            QueueFree();
        }
    }

    private void Paint(Node2D layer)
    {
        float fade = Math.Clamp(left / 3f, 0.2f, 1f);
        Color stick = new(0.55f, 0.1f, 0.08f);
        Color core = new(1f, 0.92f, 0.8f, fade);
        Color glow = new(1f, 0.3f, 0.2f, fade);
        layer.DrawRect(new Rect2(-4f, -2f, 8f, 2f), stick);
        layer.DrawRect(new Rect2(-4f, -2f, 2f, 1f), new Color(0.9f, 0.85f, 0.8f));
        layer.DrawPolygon([new Vector2(-2f, -2f), new Vector2(0f, -2f - spark), new Vector2(2f, -2f)], [glow, core, glow]);
        layer.DrawRect(new Rect2(-1f, -5f, 2f, 3f), core);
        layer.DrawRect(new Rect2(-7f, -1f, 14f, 1f), new Color(1f, 0.25f, 0.15f, 0.35f * fade));
    }

    private sealed partial class FlamePaint(Action<Node2D> paint) : Node2D
    {
        public override void _Draw()
            => paint(this);
    }
}
