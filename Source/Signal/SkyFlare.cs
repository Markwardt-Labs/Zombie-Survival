namespace Markwardt.ZombieSurvival;

/// <summary>A distress flare fired into the sky: it climbs on a trail of smoke, hangs there burning red, washes the street below in its light and sinks until it is spent. Its place is the foot of whoever fired it.</summary>
public sealed partial class SkyFlare : Node2D
{
    private static readonly float climbSeconds = 1.3f;

    private static readonly float muzzle = 36f;

    private readonly PointLight2D light = new();

    private readonly Node2D flame;

    private float age;

    private float redraw;

    private readonly Func<Color> ambient;

    /// <summary>Creates a flare; <paramref name="ambient"/> is the tint of the scene, which a burning thing does not take, and <paramref name="age"/> the seconds it has burned when it is first seen.</summary>
    public SkyFlare(Func<Color> ambient, float age = 0f)
    {
        this.ambient = ambient;
        this.age = age;
        ZIndex = 40;
        Name = "SkyFlare";
        light.Texture = LightTextures.Radial;
        light.TextureScale = 6f;
        light.Color = new Color(1f, 0.22f, 0.14f);
        AddChild(light);
        flame = new FlamePaint(Paint) { LightMask = 2 };
        Brighten();
        AddChild(flame);
        Place();
    }

    /// <summary>Gets how high above its foot the flare burns now.</summary>
    public float Height
        => age < climbSeconds
            ? muzzle + ((SignalRules.FlareHeight - muzzle) * (1f - MathF.Pow(1f - (age / climbSeconds), 2f)))
            : SignalRules.FlareHeight - ((age - climbSeconds) * 3.5f);

    public override void _Process(double delta)
    {
        age += (float)delta;
        redraw -= (float)delta;
        if (age >= SignalRules.FlareSeconds)
        {
            QueueFree();
            return;
        }

        Place();
        Brighten();
        if (redraw <= 0f)
        {
            redraw = 0.05f;
            flame.QueueRedraw();
        }
    }

    private float Fade => Math.Clamp((SignalRules.FlareSeconds - age) / 4f, 0f, 1f);

    private float Sway => age < climbSeconds ? 0f : MathF.Sin((age - climbSeconds) * 1.1f) * 9f;

    // Undoes the night tint on the flame and its smoke, as fires do.
    private void Brighten()
    {
        Color tint = ambient();
        flame.Modulate = new Color(1f / Math.Max(0.05f, tint.R), 1f / Math.Max(0.05f, tint.G), 1f / Math.Max(0.05f, tint.B));
    }

    private void Place()
    {
        light.Position = new Vector2(Sway, -Height * 0.55f);
        light.Energy = Fade * (0.9f + (0.12f * MathF.Sin(age * 13f)));
    }

    private void Paint(Node2D layer)
    {
        float height = Height;
        Vector2 at = new(MathF.Round(Sway), MathF.Round(-height));
        float fade = Fade;

        // The smoke it climbed on, thinning and drifting from the bottom up.
        int puffs = 14;
        for (int i = 0; i < puffs; i++)
        {
            float share = i / (float)puffs;
            float born = share * climbSeconds;
            if (born > age)
            {
                break;
            }

            float old = age - born;
            float left = Math.Clamp(1f - (old / 6f), 0f, 1f);
            if (left <= 0f)
            {
                continue;
            }

            float y = muzzle + ((SignalRules.FlareHeight - muzzle) * (1f - MathF.Pow(1f - share, 2f)));
            float x = (old * 3f) + (MathF.Sin(i * 2.3f) * 2f);
            float size = 2f + (old * 0.9f);
            layer.DrawRect(new Rect2(MathF.Round(x - (size / 2f)), MathF.Round(-y), MathF.Round(size), MathF.Round(size * 0.8f)), new Color(0.86f, 0.78f, 0.8f, 0.7f * left));
        }

        if (age >= climbSeconds)
        {
            // A little canopy holds it up.
            layer.DrawRect(new Rect2(at.X - 5f, at.Y - 13f, 10f, 3f), new Color(0.86f, 0.84f, 0.8f, fade));
            layer.DrawRect(new Rect2(at.X - 3f, at.Y - 15f, 6f, 2f), new Color(0.86f, 0.84f, 0.8f, fade));
            layer.DrawLine(at + new Vector2(-4f, -10f), at, new Color(0.2f, 0.18f, 0.2f, fade));
            layer.DrawLine(at + new Vector2(4f, -10f), at, new Color(0.2f, 0.18f, 0.2f, fade));
        }

        // The glare of the burning head.
        float flicker = MathF.Sin(age * 37f) > 0f ? 1f : 0f;
        layer.DrawCircle(at, 16f + flicker, new Color(1f, 0.16f, 0.1f, 0.16f * fade));
        layer.DrawCircle(at, 9f + flicker, new Color(1f, 0.2f, 0.12f, 0.34f * fade));
        layer.DrawRect(new Rect2(at.X - 4f, at.Y - 3f, 8f, 7f), new Color(1f, 0.28f, 0.2f, fade));
        layer.DrawRect(new Rect2(at.X - 1f, at.Y - 6f - flicker, 2f, 13f + (flicker * 2f)), new Color(1f, 0.55f, 0.35f, fade));
        layer.DrawRect(new Rect2(at.X - 8f - flicker, at.Y - 1f, 16f + (flicker * 2f), 2f), new Color(1f, 0.55f, 0.35f, fade));
        layer.DrawRect(new Rect2(at.X - 2f, at.Y - 2f, 4f, 5f), new Color(1f, 0.96f, 0.86f, fade));

        // Sparks dripping from it.
        for (int i = 0; i < 4; i++)
        {
            float t = (age * 1.4f) + (i * 0.26f);
            float phase = t - MathF.Floor(t);
            layer.DrawRect(new Rect2(at.X + MathF.Round(MathF.Sin(i * 1.9f) * 5f), at.Y + MathF.Round(phase * 22f), 1f, 2f), new Color(1f, 0.6f, 0.3f, fade * (1f - phase)));
        }
    }

    private sealed partial class FlamePaint(Action<Node2D> paint) : Node2D
    {
        public override void _Draw()
            => paint(this);
    }
}
