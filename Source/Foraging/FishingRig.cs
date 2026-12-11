namespace Markwardt.ZombieSurvival;

/// <summary>The line of a cast: the bobber floats in the pond and dips under at a bite, and once the hook is set the shadow of the catch pulls about, throws spray, leaps, and the line draws tight with the strain.</summary>
public sealed partial class FishingRig : Node2D
{
    private readonly Sprite2D bobber = new() { Centered = true };

    private readonly Sprite2D shadow = new() { Centered = true, Visible = false };

    private readonly Sprite2D leaper = new() { Centered = true, Visible = false };

    private float time;

    private float leapTime;

    private bool lured;

    private FishLine line = new(FishPhase.Waiting, CatchLook.Perch, 0, Vector2.Zero, 0f);

    public FishingRig(Vector2 water, bool lure = false)
    {
        Position = water;
        ZAsRelative = false;
        ZIndex = 1200;
        LightMask = 2;
        Name = "FishingRig";
        lured = lure;
        bobber.Texture = ForageArt.Bobber(lure);
        AddChild(shadow);
        AddChild(bobber);
        AddChild(leaper);
        bobber.Position = new Vector2(0f, -3f);
    }

    /// <summary>Gets or sets whether the line carries a feather lure, which shows on the bobber.</summary>
    public bool Lured
    {
        get => lured;
        set
        {
            if (lured != value)
            {
                lured = value;
                bobber.Texture = ForageArt.Bobber(value);
            }
        }
    }

    /// <summary>Gets or sets where the rod tip is, relative to the world.</summary>
    public Vector2 RodTip { get; set; }

    /// <summary>Gets or sets what the line is doing.</summary>
    public FishLine Line
    {
        get => line;
        set
        {
            if (value.Phase == FishPhase.Leaping && line.Phase != FishPhase.Leaping)
            {
                leapTime = 0f;
            }

            line = value;
        }
    }

    private bool Hooked => line.Phase is FishPhase.Resting or FishPhase.Running or FishPhase.Leaping;

    public override void _Process(double delta)
    {
        time += (float)delta;
        leapTime += (float)delta;
        float bob = MathF.Sin(time * 3f) * 0.8f;
        bool biting = line.Phase == FishPhase.Biting;
        bobber.Visible = !Hooked;

        // A bite drags the float under in sharp jerks.
        bool under = biting && (time * 5f) % 1f < 0.6f;
        bobber.Position = new Vector2(biting ? MathF.Round(MathF.Sin(time * 30f)) : 0f, under ? 1f : -3f + MathF.Round(bob));
        bobber.Modulate = under ? new Color(0.6f, 0.75f, 0.85f, 0.8f) : Colors.White;
        shadow.Visible = Hooked && line.Phase != FishPhase.Leaping && AnglingRules.IsFish(line.Look);
        leaper.Visible = line.Phase == FishPhase.Leaping;
        if (shadow.Visible)
        {
            shadow.Texture = ForageArt.Shadow(line.Size);
            float thrash = line.Phase == FishPhase.Running ? MathF.Sin(time * 18f) : MathF.Sin(time * 2f);
            shadow.Position = line.Offset.Round() + new Vector2(0f, MathF.Round(thrash));
            shadow.FlipH = MathF.Sin(time * (line.Phase == FishPhase.Running ? 3f : 0.9f)) > 0f;
        }

        if (leaper.Visible)
        {
            float t = Math.Clamp(leapTime / 0.55f, 0f, 1f);
            leaper.Texture = ForageArt.Catch(line.Look, (time * 9f) % 1f < 0.5f);
            leaper.Position = (line.Offset + new Vector2(0f, -4f - (MathF.Sin(MathF.PI * t) * (14f + (line.Size * 4f))))).Round();
            leaper.Rotation = Mathf.Lerp(0.8f, -0.8f, t);
            leaper.Scale = line.Size >= 2 ? new Vector2(2f, 2f) : Vector2.One;
        }

        QueueRedraw();
    }

    public override void _Draw()
    {
        bool hooked = Hooked;
        float strain = Math.Clamp(line.Strain, 0f, 1f);
        Vector2 end = hooked ? line.Offset + new Vector2(0f, leaper.Visible ? leaper.Position.Y - line.Offset.Y : -1f) : bobber.Position + new Vector2(0f, -4f);
        Vector2 tip = RodTip - Position;

        // A slack line hangs; a strained one draws straight, hums and glints warm.
        float sag = hooked ? 8f * (1f - strain) : 6f;
        float hum = strain > 0.7f ? MathF.Sin(time * 60f) * (strain - 0.7f) * 5f : 0f;
        Vector2 mid = new(((tip.X + end.X) / 2f) + hum, hooked ? ((tip.Y + end.Y) / 2f) + sag : Math.Max(tip.Y, end.Y) + sag);
        Color pale = new(0.92f, 0.9f, 0.82f, 0.85f);
        Color color = pale.Lerp(new Color(1f, 0.36f, 0.24f, 1f), Math.Clamp((strain - 0.4f) / 0.5f, 0f, 1f));
        Vector2 previous = tip;
        for (int i = 1; i <= 10; i++)
        {
            float t = i / 10f;
            Vector2 point = ((1 - t) * (1 - t) * tip) + (2f * (1 - t) * t * mid) + (t * t * end);
            DrawLine(previous.Round(), point.Round(), color, 1f);
            previous = point;
        }

        Vector2 water = hooked ? line.Offset : Vector2.Zero;
        bool thrash = line.Phase is FishPhase.Running or FishPhase.Leaping;
        DrawSetTransform(water, 0f, new Vector2(1f, 0.45f));
        float ring = (time * (thrash ? 3.4f : 1.4f)) % 1f;
        Color ripple = new(0.85f, 0.95f, 1f, (thrash ? 1f : 0.7f) * (1f - ring));
        DrawArc(Vector2.Zero, 3f + (ring * (thrash ? 12f + (line.Size * 3f) : 9f)), 0f, MathF.Tau, 16, ripple, 1f);
        if (line.Phase == FishPhase.Biting)
        {
            DrawArc(Vector2.Zero, 4f + (((time * 5f) % 1f) * 7f), 0f, MathF.Tau, 16, new Color(1f, 1f, 1f, 0.9f), 1f);
        }

        DrawSetTransform(Vector2.Zero, 0f, Vector2.One);
        if (!thrash && line.Phase != FishPhase.Biting)
        {
            return;
        }

        // Spray thrown up where the catch breaks the surface.
        int drops = thrash ? 6 + (line.Size * 3) : 4;
        for (int i = 0; i < drops; i++)
        {
            float t = ((time * 2.6f) + (i * 0.37f)) % 1f;
            float way = ((i % 2 == 0 ? 1f : -1f) * (3f + (i * 1.7f % 7f)));
            Vector2 drop = water + new Vector2(way * t, -MathF.Sin(MathF.PI * t) * (5f + (i % 3 * 2f)));
            DrawRect(new Rect2(drop.Round(), new Vector2(1f, i % 3 == 0 ? 2f : 1f)), new Color(0.88f, 0.96f, 1f, 1f - (t * 0.5f)));
        }
    }
}
