namespace Markwardt.ZombieSurvival;

/// <summary>One light of a tunnel: the lamp, the fungus or the daylight falling in, drawn with the light it gives (see <see cref="TunnelDecor"/>). Nothing in it moves or flickers.</summary>
public sealed partial class TunnelLampNode : Node2D
{
    private static readonly Color daylight = new(0.82f, 0.9f, 1f);

    private static readonly Color moonlight = new(0.5f, 0.62f, 1f);

    private readonly TunnelLightKind kind;

    // The height the shaft falls from; zero for a way up that gives a pool of light but no visible beam.
    private readonly float beam;

    private readonly PointLight2D? light;

    private readonly Node2D glow = new() { LightMask = 2 };

    private float day = -1f;

    /// <summary>Creates the light at <paramref name="at"/>; <paramref name="beam"/> is how far above it daylight comes in.</summary>
    public TunnelLampNode(TunnelLightKind kind, Vector2 at, float beam = 0f)
    {
        this.kind = kind;
        this.beam = beam;
        Position = at;
        if (kind != TunnelLightKind.DeadBulkhead)
        {
            (float radius, float energy, Color color, float drop) = kind switch
            {
                TunnelLightKind.Emergency => (82f, 0.9f, new Color(1f, 0.3f, 0.24f), 10f),
                TunnelLightKind.Bulkhead => (120f, 0.75f, new Color(1f, 0.82f, 0.55f), 24f),
                TunnelLightKind.Fungus => (46f, 0.7f, new Color(0.35f, 1f, 0.7f), -6f),
                _ => (130f, 1f, daylight, -24f),
            };
            light = new PointLight2D { Texture = LightTextures.Radial, TextureScale = radius / 64f, Energy = energy, Color = color, Position = new Vector2(0f, drop) };
            AddChild(light);
        }

        glow.Draw += PaintGlow;
        AddChild(glow);
    }

    /// <summary>Keeps what glows bright against the scene tint and lets the daylight follow the clock.</summary>
    public void Apply(LightRig rig)
    {
        Color ambient = rig.Ambient;
        glow.Modulate = new Color(1f / Math.Max(0.05f, ambient.R), 1f / Math.Max(0.05f, ambient.G), 1f / Math.Max(0.05f, ambient.B));
        if (kind != TunnelLightKind.Shaft || Math.Abs(rig.Cycle.Daylight - day) < 0.02f)
        {
            return;
        }

        day = rig.Cycle.Daylight;
        if (light != null)
        {
            light.Energy = 0.25f + (0.85f * day);
            light.Color = moonlight.Lerp(daylight, day);
        }

        glow.QueueRedraw();
    }

    public override void _Draw()
    {
        if (kind is not (TunnelLightKind.Bulkhead or TunnelLightKind.DeadBulkhead))
        {
            return;
        }

        DrawRect(new Rect2(-1f, -22f, 2f, 16f), new Color(0.16f, 0.16f, 0.19f));
        DrawRect(new Rect2(-7f, -6f, 14f, 11f), new Color(0.34f, 0.35f, 0.38f));
        DrawRect(new Rect2(-5f, -4f, 10f, 7f), new Color(0.1f, 0.1f, 0.11f));
    }

    private void PaintGlow()
    {
        switch (kind)
        {
            case TunnelLightKind.Bulkhead:
                glow.DrawRect(new Rect2(-5f, -4f, 10f, 7f), new Color(0.86f, 0.68f, 0.4f));
                glow.DrawRect(new Rect2(-2f, -3f, 4f, 4f), new Color(1f, 0.9f, 0.66f));
                Cage();
                break;
            case TunnelLightKind.DeadBulkhead:
                glow.DrawRect(new Rect2(-5f, -4f, 10f, 7f), new Color(0.07f, 0.07f, 0.09f));
                Cage();
                break;
            case TunnelLightKind.Fungus:
                for (int i = 0; i < 11; i++)
                {
                    int h = ((i * 37) + (int)Position.X) % 29;
                    Vector2 cap = new(h - 14f, -((i * 5) + (int)Position.X) % 9);
                    glow.DrawRect(new Rect2(cap.X, cap.Y, 2 + (i % 2), 1), new Color(0.42f, 0.82f, 0.62f));
                    glow.DrawRect(new Rect2(cap.X + 1f, cap.Y + 1f, 1, 2), new Color(0.18f, 0.42f, 0.34f));
                }

                break;
            case TunnelLightKind.Shaft when beam > 0f:
                float share = Math.Max(0f, day);
                Color near = moonlight.Lerp(daylight, share) with { A = 0.05f + (0.16f * share) };
                glow.DrawPolygon([new Vector2(-11f, -beam), new Vector2(11f, -beam), new Vector2(30f, 6f), new Vector2(-30f, 6f)], [near, near, near with { A = 0f }, near with { A = 0f }]);
                break;
        }
    }

    private void Cage()
    {
        foreach (float x in new[] { -3f, 2f })
        {
            glow.DrawRect(new Rect2(x, -5f, 1f, 9f), new Color(0.16f, 0.15f, 0.15f));
        }
    }
}
