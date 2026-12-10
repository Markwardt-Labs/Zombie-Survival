namespace Markwardt.ZombieSurvival;

/// <summary>The burst of a pipe bomb or the white flash of a flashbang: its light, and for the bomb a ball of fire, flying scraps, rolling smoke and a scorch that fades from the ground.</summary>
public sealed partial class BlastEffect : Node2D
{
    private readonly bool flash;

    private readonly float life;

    private readonly PointLight2D light;

    private readonly Node2D? scorch;

    private float age;

    /// <summary>Creates the burst at a ground point; <paramref name="flash"/> is a flashbang.</summary>
    public BlastEffect(Vector2 position, bool flash)
    {
        this.flash = flash;
        life = flash ? 0.5f : 3f;
        Position = position;
        light = new PointLight2D { Texture = LightTextures.Radial, TextureScale = (flash ? 260f : 190f) / 64f, Color = flash ? new Color(0.9f, 0.95f, 1f) : new Color(1f, 0.6f, 0.25f), Position = new Vector2(0f, -14f) };
        AddChild(light);
        ZIndex = 35;
        if (!flash)
        {
            // The scorch lies on the ground with the footprints, under people and parked cars.
            scorch = new Node2D { ZAsRelative = false, ZIndex = -2 };
            scorch.Draw += PaintScorch;
            AddChild(scorch);
        }
    }

    public override void _Process(double delta)
    {
        age += (float)delta;
        float glow = Math.Clamp(1f - (age / (flash ? 0.5f : 0.6f)), 0f, 1f);
        light.Energy = glow * (GameSettings.Current.ReduceFlashing ? 0.7f : flash ? 2.6f : 1.8f);
        QueueRedraw();
        scorch?.QueueRedraw();
        if (age >= life)
        {
            QueueFree();
        }
    }

    public override void _Draw()
    {
        if (flash)
        {
            float fade = Math.Clamp(1f - (age / 0.3f), 0f, 1f) * (GameSettings.Current.ReduceFlashing ? 0.4f : 0.9f);
            DrawCircle(new Vector2(0f, -10f), 6f + (age * 90f), new Color(1f, 1f, 1f, fade));
            for (int i = 0; i < 10; i++)
            {
                Vector2 way = Way(i, 10);
                DrawLine(new Vector2(0f, -8f) + (way * (8f + (age * 120f))), new Vector2(0f, -8f) + (way * (22f + (age * 150f))), new Color(1f, 1f, 0.92f, fade), 1f);
            }

            return;
        }

        if (age < 0.45f)
        {
            float t = age / 0.45f;
            for (int i = 0; i < 7; i++)
            {
                Vector2 at = new Vector2(0f, -12f) + (Way(i, 7) * (6f + (30f * t)));
                DrawCircle(at, 12f * (1f - (t * 0.6f)), new Color(1f, 0.45f, 0.08f, 1f - t));
                DrawCircle(at * 0.8f, 8f * (1f - t), new Color(1f, 0.9f, 0.45f, 1f - t));
            }
        }

        if (age < 0.9f)
        {
            for (int i = 0; i < 16; i++)
            {
                float speed = 60f + (((i * 37) % 11) * 9f);
                float rise = 70f + (((i * 23) % 7) * 16f);
                float height = Math.Min(0f, (-rise * age) + (130f * age * age));
                Vector2 at = new((Way(i, 16).X * speed * age) + ((i % 3) - 1), (Way(i, 16).Y * speed * 0.3f * age) + height - 2f);
                DrawRect(new Rect2(at, new Vector2(2f, 2f)), i % 3 == 0 ? new Color(1f, 0.7f, 0.2f) : new Color(0.3f, 0.3f, 0.34f));
            }
        }

        if (age > 0.15f)
        {
            float smoke = Math.Clamp(1f - ((age - 0.15f) / 2f), 0f, 1f);
            for (int i = 0; i < 6; i++)
            {
                Vector2 at = new((i - 2.5f) * (7f + (age * 5f)), -10f - (age * (14f + ((i % 3) * 7f))));
                DrawCircle(at, 7f + (age * 5f), new Color(0.22f, 0.21f, 0.22f, 0.55f * smoke));
            }
        }
    }

    private void PaintScorch()
    {
        float burn = Math.Clamp(1f - (age / life), 0f, 1f);
        scorch!.DrawSetTransform(Vector2.Zero, 0f, new Vector2(1f, 0.35f));
        scorch.DrawCircle(Vector2.Zero, 26f, new Color(0.06f, 0.05f, 0.05f, 0.65f * burn));
        scorch.DrawCircle(Vector2.Zero, 14f, new Color(0.02f, 0.02f, 0.02f, 0.7f * burn));
    }

    // A direction around the burst, flattened to lie on the ground.
    private static Vector2 Way(int i, int of)
        => new(MathF.Cos(i * MathF.Tau / of), MathF.Sin(i * MathF.Tau / of) * 0.6f);
}
