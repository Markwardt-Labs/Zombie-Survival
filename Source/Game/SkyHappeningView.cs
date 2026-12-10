namespace Markwardt.ZombieSurvival;

/// <summary>The searchlight of a night helicopter at one moment.</summary>
/// <param name="Lamp">Where the lamp is, in zone coordinates.</param>
/// <param name="Sweep">How far to the side of the lamp it points now.</param>
/// <param name="Strength">How bright it shows, from zero to one.</param>
/// <param name="Clock">Seconds since the helicopter came.</param>
public readonly record struct SkyBeam(Vector2 Lamp, float Sweep, float Strength, float Clock);

/// <summary>Draws the happening in the sky (<see cref="SkyHappenings"/>). Like the birds it stays on the screen with the backdrop and is drawn behind the buildings, and it fades in a storm or fog. Purely local decoration.</summary>
public sealed partial class SkyHappeningView : Node2D
{
    private static readonly float halfRange = 370f;

    private SkyHappening? happening;

    private float night;

    public SkyHappeningView()
    {
        LightMask = 2;
        Visible = false;
    }

    /// <summary>Gets or sets whether the view that owns the sky draws the searchlight beam itself, as a roof does since its deck would hide it.</summary>
    public bool BeamTaken { get; set; }

    /// <summary>Gets the searchlight beam shining now, or null when there is none.</summary>
    public SkyBeam? Beam
        => Visible && happening is { Kind: SkyHappeningKind.Helicopter } now && night > 0.4f
            ? new SkyBeam(Position + Belly(now), Sweep(now), night * Modulate.A, now.Elapsed)
            : null;

    /// <summary>Gets what is being drawn, or null for an empty sky.</summary>
    public SkyHappeningKind? Shown => Visible ? happening?.Kind : null;

    /// <summary>Shows a happening, or nothing, for the share of daylight and of fair weather, each from zero to one.</summary>
    public void Show(SkyHappening? now, float daylight, float fair)
    {
        happening = now;
        night = 1f - Math.Clamp(daylight, 0f, 1f);
        Visible = now != null && fair > 0.05f;
        if (!Visible)
        {
            return;
        }

        float edge = Math.Clamp(Math.Min(now!.Value.Elapsed, now.Value.Duration - now.Value.Elapsed) / 1.5f, 0f, 1f);
        Modulate = new Color(1f, 1f, 1f, fair * edge);
        QueueRedraw();
    }

    /// <summary>Keeps the picture on the screen for a camera centre x.</summary>
    public void Follow(float cameraX)
        => Position = new Vector2(MathF.Round(cameraX), 0f);

    public override void _Draw()
    {
        if (happening is not { } now)
        {
            return;
        }

        switch (now.Kind)
        {
            case SkyHappeningKind.Geese:
                DrawGeese(now);
                break;
            case SkyHappeningKind.Helicopter:
                DrawHelicopter(now);
                break;
            case SkyHappeningKind.Balloon:
                DrawBalloon(now);
                break;
            case SkyHappeningKind.Kite:
                DrawKite(now);
                break;
            case SkyHappeningKind.Jet:
                DrawJet(now);
                break;
            case SkyHappeningKind.Bats:
                DrawBats(now);
                break;
            case SkyHappeningKind.ShootingStars:
                DrawStars(now);
                break;
            case SkyHappeningKind.Rocket:
                DrawRocket(now);
                break;
            default:
                DrawLanterns(now);
                break;
        }
    }

    private static float Direction(SkyHappening now)
        => now.Rightward ? 1f : -1f;

    // Where a thing crossing the whole sky is, from one edge to the other over its time.
    private static float Across(SkyHappening now, float span = 0f)
        => Direction(now) * Mathf.Lerp(-halfRange - span, halfRange + span, now.Progress);

    private static float Roll(SkyHappening now, int index, int part)
        => FigureMath.Hash(now.Seed, index, part);

    // Solid things darken to a blue silhouette at night.
    private Color Shade()
        => Colors.White.Lerp(new Color(0.34f, 0.38f, 0.6f), night);

    // A picture centred on a point, mirrored when it travels left.
    private void Stamp(Texture2D texture, Vector2 at, bool rightward, Color tint)
    {
        DrawSetTransform(new Vector2(MathF.Round(at.X), MathF.Round(at.Y)), 0f, new Vector2(rightward ? 1f : -1f, 1f));
        DrawTexture(texture, new Vector2(-(texture.GetWidth() / 2), -(texture.GetHeight() / 2)), tint);
        DrawSetTransform(Vector2.Zero);
    }

    private void DrawGeese(SkyHappening now)
    {
        int count = 9 + (int)(Roll(now, 0, 1) * 6f);
        float lead = Across(now, 90f);
        for (int i = 0; i < count; i++)
        {
            int step = (i + 1) / 2;
            float side = i % 2 == 0 ? 1f : -1f;
            float x = lead - (Direction(now) * step * 15f);
            float y = now.Height + (side * step * 5f) + (MathF.Sin((now.Elapsed * 1.3f) + i) * 1.5f);
            // Up, level, down and level again.
            int beat = (int)((now.Elapsed * 5f) + (i * 0.7f)) % 4;
            int pose = beat == 3 ? 1 : beat;
            Stamp(SkyHappeningArt.Texture(now.Kind, pose), new Vector2(x, y), now.Rightward, Shade());
        }
    }

    private static Vector2 HelicopterAt(SkyHappening now)
        => new(Across(now, 30f), now.Height + 8f + (MathF.Sin(now.Elapsed * 0.9f) * 3f));

    private static Vector2 Belly(SkyHappening now)
        => HelicopterAt(now) + new Vector2(8f * Direction(now), 6f);

    private static float Sweep(SkyHappening now)
        => MathF.Sin(now.Elapsed * 0.8f) * 38f;

    private void DrawHelicopter(SkyHappening now)
    {
        Vector2 at = HelicopterAt(now);
        float direction = Direction(now);
        if (night > 0.4f && !BeamTaken)
        {
            float swing = Sweep(now);
            Vector2 belly = Belly(now);
            Color beam = new(0.86f, 0.93f, 1f);
            DrawPolygon(
                [belly, new Vector2(belly.X + swing - 22f, 150f), new Vector2(belly.X + swing + 22f, 150f)],
                [new Color(beam, 0.32f * night), new Color(beam, 0f), new Color(beam, 0f)]);
        }

        Stamp(SkyHappeningArt.Texture(now.Kind, (int)(now.Elapsed * 14f) % SkyHappeningArt.RotorPoses), at, now.Rightward, Shade());
        if (now.Elapsed % 1f < 0.18f)
        {
            Vector2 lamp = at + new Vector2(-21f * direction, -6f);
            DrawCircle(lamp, 3f, new Color(1f, 0.2f, 0.16f, 0.3f));
            DrawRect(new Rect2(lamp - new Vector2(1f, 1f), new Vector2(2f, 2f)), new Color(1f, 0.35f, 0.28f));
        }

        if ((now.Elapsed + 0.5f) % 1f < 0.12f)
        {
            DrawRect(new Rect2(at + new Vector2(14f * direction, 7f), new Vector2(2f, 2f)), new Color(0.95f, 0.97f, 1f));
        }
    }

    private void DrawBalloon(SkyHappening now)
    {
        // It drifts only part of the way, bobbing as the burner is pumped.
        Vector2 at = new(
            (Roll(now, 0, 2) * 300f) - 150f + (Direction(now) * (now.Progress - 0.5f) * 190f),
            Math.Max(30f, now.Height) + (MathF.Sin(now.Elapsed * 0.45f) * 4f) - (now.Progress * 12f));
        Stamp(SkyHappeningArt.Texture(now.Kind, 0), at, true, Shade());
        bool burning = now.Elapsed % 6f < 1.6f;
        if (!burning)
        {
            return;
        }

        Vector2 burner = at + new Vector2(0f, 13f);
        float flicker = 0.7f + (0.3f * MathF.Sin(now.Elapsed * 37f));
        DrawCircle(burner + new Vector2(0f, -6f), 12f, new Color(1f, 0.6f, 0.2f, (0.1f + (0.18f * night)) * flicker));
        DrawRect(new Rect2(burner + new Vector2(-1f, -4f * flicker), new Vector2(3f, 4f * flicker)), new Color(1f, 0.62f, 0.2f));
        DrawRect(new Rect2(burner + new Vector2(0f, -2f), new Vector2(1f, 2f)), new Color(1f, 0.95f, 0.7f));
    }

    private void DrawKite(SkyHappening now)
    {
        Vector2 at = new(Across(now, 40f), now.Height + 10f + (MathF.Sin(now.Elapsed * 1.7f) * 12f) + (MathF.Sin(now.Elapsed * 3.9f) * 3f));
        float direction = Direction(now);
        Vector2 last = at + new Vector2(0f, 8f);
        for (int i = 1; i <= 7; i++)
        {
            Vector2 next = at + new Vector2(-direction * i * 6f, 8f + (i * 2f) + (MathF.Sin((now.Elapsed * 6f) - i) * 3f));
            DrawLine(last, next, new Color(0.2f, 0.18f, 0.22f, 0.8f), 1f);
            if (i % 2 == 0)
            {
                DrawRect(new Rect2(next - new Vector2(2f, 1f), new Vector2(4f, 2f)), (i % 4 == 0 ? new Color(0.9f, 0.3f, 0.25f) : new Color(0.95f, 0.8f, 0.3f)) * Shade());
            }

            last = next;
        }

        Stamp(SkyHappeningArt.Texture(now.Kind, 0), at, now.Rightward, Shade());
    }

    private void DrawJet(SkyHappening now)
    {
        float x = Across(now, 20f);
        float y = Math.Min(now.Height, 40f) - (now.Progress * 8f);
        float direction = Direction(now);
        for (int i = 0; i < 40; i++)
        {
            float back = 10f + (i * 7f);
            float alpha = 0.55f * (1f - (i / 40f)) * (1f - (night * 0.7f));
            float thickness = 1f + (i / 14);
            DrawRect(new Rect2(MathF.Round(x - (direction * back)) - 4f, MathF.Round(y + (back * 0.02f) - (thickness / 2f)), 7f, thickness), new Color(0.95f, 0.96f, 1f, alpha));
        }

        Stamp(SkyHappeningArt.Texture(now.Kind, 0), new Vector2(x, y), now.Rightward, Shade());
    }

    private void DrawBats(SkyHappening now)
    {
        float roost = (Roll(now, 0, 3) * 360f) - 180f;
        // A dark wing is lost against a night sky, so after dusk the moon picks the swarm out.
        Color tint = Colors.White.Lerp(new Color(1.35f, 1.7f, 1.9f), Math.Clamp((night - 0.5f) * 2f, 0f, 1f));
        for (int i = 0; i < 34; i++)
        {
            float age = now.Elapsed - (i * 0.28f);
            if (age < 0f)
            {
                continue;
            }

            float x = roost + (Direction(now) * age * (14f + (Roll(now, i, 4) * 22f))) + (MathF.Sin((age * 5f) + i) * 7f);
            float y = 112f - (age * (4f + (Roll(now, i, 5) * 7f))) + (MathF.Sin((age * 7f) + (i * 2f)) * 4f);
            if (y > -6f && MathF.Abs(x) < halfRange)
            {
                Stamp(SkyHappeningArt.Texture(now.Kind, (int)((now.Elapsed * 11f) + i) % SkyHappeningArt.BatPoses), new Vector2(x, y), true, tint);
            }
        }
    }

    private void DrawStars(SkyHappening now)
    {
        for (int i = 0; i < 7; i++)
        {
            float start = (i * (now.Duration - 2f) / 7f) + (Roll(now, i, 6) * 1.5f);
            float t = (now.Elapsed - start) / 0.9f;
            if (t is < 0f or > 1f)
            {
                continue;
            }

            Vector2 from = new((Roll(now, i, 7) * 560f) - 280f, 6f + (Roll(now, i, 8) * 46f));
            Vector2 way = new(Direction(now) * 96f, 34f);
            Vector2 head = from + (way * t);
            float glow = MathF.Sin(t * MathF.PI);
            for (int k = 0; k < 8; k++)
            {
                Vector2 a = head - (way.Normalized() * (k * 5f));
                Vector2 b = head - (way.Normalized() * ((k + 1) * 5f));
                DrawLine(a, b, new Color(0.9f, 0.94f, 1f, glow * (1f - (k / 8f))), 1f);
            }

            DrawRect(new Rect2(head - new Vector2(1f, 1f), new Vector2(2f, 2f)), new Color(1f, 1f, 1f, glow));
        }
    }

    private void DrawRocket(SkyHappening now)
    {
        float x = (Roll(now, 0, 9) * 400f) - 200f;
        float apex = 18f + (Roll(now, 0, 10) * 24f);
        Color colour = (now.Seed % 3) switch { 0 => new Color(1f, 0.28f, 0.2f), 1 => new Color(0.4f, 1f, 0.45f), _ => new Color(1f, 0.82f, 0.3f) };
        float climb = 3f;
        if (now.Elapsed < climb)
        {
            float t = now.Elapsed / climb;
            float y = Mathf.Lerp(150f, apex, 1f - ((1f - t) * (1f - t)));
            for (int k = 0; k < 10; k++)
            {
                DrawRect(new Rect2(x + (MathF.Sin((k * 1.7f) + (now.Elapsed * 20f)) * (k / 6f)), y + (k * 4f), 1f, 3f), new Color(1f, 0.75f, 0.4f, 0.8f * (1f - (k / 10f))));
            }

            DrawRect(new Rect2(x - 1f, y - 1f, 3f, 3f), colour.Lightened(0.4f));
            return;
        }

        float age = now.Elapsed - climb;
        float fade = Math.Clamp(1f - (age / (now.Duration - climb - 1f)), 0f, 1f);
        Vector2 centre = new(x, apex);
        DrawCircle(centre, 34f, new Color(colour, 0.2f * Math.Clamp(1f - (age / 2f), 0f, 1f)));
        for (int i = 0; i < 40; i++)
        {
            float angle = (i * Mathf.Tau / 40f) + (Roll(now, i, 11) * 0.4f);
            float speed = (i % 3 == 0 ? 20f : 38f) + (Roll(now, i, 12) * 22f);
            float reach = speed * (1f - MathF.Exp(-age * 1.6f));
            Vector2 spark = centre + new Vector2(MathF.Cos(angle) * reach, (MathF.Sin(angle) * reach) + (age * age * 1.3f));
            float twinkle = age > 2f && MathF.Sin((age * 14f) + i) < 0f ? 0.4f : 1f;
            // Each spark drags a short tail back toward the burst.
            Vector2 back = (centre - spark).Normalized();
            DrawLine(spark, spark + (back * Math.Min(11f, reach * 0.5f)), new Color(colour, fade * 0.55f * twinkle), 1f);
            DrawRect(new Rect2(spark - new Vector2(1.5f, 1.5f), new Vector2(3f, 3f)), new Color(colour.Lightened(0.25f), fade * twinkle));
        }
    }

    private void DrawLanterns(SkyHappening now)
    {
        float centre = (Roll(now, 0, 13) * 300f) - 150f;
        for (int i = 0; i < 11; i++)
        {
            float age = now.Elapsed - (Roll(now, i, 14) * 10f);
            if (age < 0f)
            {
                continue;
            }

            float x = centre + ((Roll(now, i, 15) - 0.5f) * 200f) + (Direction(now) * age * 2.2f) + (MathF.Sin((age * 0.7f) + i) * 3f);
            float y = 126f - (age * (2.4f + (Roll(now, i, 16) * 1.4f)));
            float flicker = 0.85f + (0.15f * MathF.Sin((now.Elapsed * 9f) + (i * 2f)));
            DrawCircle(new Vector2(x, y), 10f, new Color(1f, 0.62f, 0.25f, 0.1f * flicker));
            DrawCircle(new Vector2(x, y), 6f, new Color(1f, 0.7f, 0.3f, 0.14f * flicker));
            Stamp(SkyHappeningArt.Texture(now.Kind, 0), new Vector2(x, y), true, new Color(flicker, flicker, flicker));
        }
    }
}
