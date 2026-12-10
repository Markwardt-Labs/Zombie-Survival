namespace Markwardt.ZombieSurvival;

/// <summary>The line and bobber of the local player's cast: the bobber floats in the pond, ripples now and then and dips just before a bite.</summary>
public sealed partial class FishingRig : Node2D
{
    private readonly Sprite2D bobber = new() { Centered = true };

    private float time;

    private bool lured;

    public FishingRig(Vector2 water, bool lure = false)
    {
        Position = water;
        ZAsRelative = false;
        ZIndex = 1200;
        LightMask = 2;
        Name = "FishingRig";
        lured = lure;
        bobber.Texture = ForageArt.Bobber(lure);
        AddChild(bobber);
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

    /// <summary>Gets or sets how far the wait has gone, from 0 to 1.</summary>
    public float Progress { get; set; }

    public override void _Process(double delta)
    {
        time += (float)delta;
        float bob = MathF.Sin(time * 3f) * 0.8f;
        float dip = Progress > 0.88f ? MathF.Abs(MathF.Sin(time * 22f)) * 3f + 1f : 0f;
        bobber.Position = new Vector2(Progress > 0.88f ? MathF.Sin(time * 30f) * 0.8f : 0f, -3f + MathF.Round(bob) + MathF.Round(dip));
        QueueRedraw();
    }

    public override void _Draw()
    {
        Vector2 tip = RodTip - Position;
        Vector2 end = bobber.Position + new Vector2(0f, -4f);
        Vector2 mid = new((tip.X + end.X) / 2f, Math.Max(tip.Y, end.Y) + 6f);
        Color line = new(0.92f, 0.9f, 0.82f, 0.85f);
        Vector2 previous = tip;
        for (int i = 1; i <= 10; i++)
        {
            float t = i / 10f;
            Vector2 point = ((1 - t) * (1 - t) * tip) + (2f * (1 - t) * t * mid) + (t * t * end);
            DrawLine(previous.Round(), point.Round(), line, 1f);
            previous = point;
        }

        DrawSetTransform(Vector2.Zero, 0f, new Vector2(1f, 0.45f));
        float ring = (time * 1.4f) % 1f;
        Color ripple = new(0.85f, 0.95f, 1f, 0.7f * (1f - ring));
        DrawArc(new Vector2(0f, 0f), 3f + (ring * 9f), 0f, MathF.Tau, 16, ripple, 1f);
        if (Progress > 0.88f)
        {
            DrawArc(new Vector2(0f, 0f), 4f + (((time * 5f) % 1f) * 6f), 0f, MathF.Tau, 16, new Color(1f, 1f, 1f, 0.9f), 1f);
        }
    }
}
