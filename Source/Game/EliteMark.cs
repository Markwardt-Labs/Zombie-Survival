namespace Markwardt.ZombieSurvival;

/// <summary>The sign of an elite zombie: a pulsing red aura on the ground and a small crown floating over the head.</summary>
public sealed partial class EliteMark : Node2D
{
    private static readonly Color gold = new(0.98f, 0.8f, 0.22f);
    private static readonly Color goldDark = new(0.62f, 0.4f, 0.08f);
    private static readonly Color gem = new(1f, 0.15f, 0.12f);

    private readonly float height;

    private readonly float width;

    private float age;

    /// <summary>Creates the sign for a figure that is this tall and this wide at the feet, in pixels.</summary>
    public EliteMark(float height, float width)
    {
        this.height = height;
        this.width = width;
        ZIndex = 1;
    }

    public override void _Process(double delta)
    {
        age += (float)delta;
        QueueRedraw();
    }

    public override void _Draw()
    {
        float pulse = 0.5f + (0.5f * MathF.Sin(age * 4.2f));
        DrawSetTransform(Vector2.Zero, 0f, new Vector2(1f, 0.28f));
        DrawCircle(new Vector2(0f, 0f), width * (1.15f + (0.08f * pulse)), new Color(0.9f, 0.08f, 0.06f, 0.22f + (0.1f * pulse)));
        DrawCircle(new Vector2(0f, 0f), width * 0.8f, new Color(1f, 0.2f, 0.12f, 0.2f + (0.12f * pulse)));
        DrawSetTransform(Vector2.Zero, 0f, Vector2.One);
        float bob = MathF.Round(MathF.Sin(age * 2.6f) * 1.2f);
        Vector2 at = new(0f, MathF.Round(-height - 7f + bob));
        Vector2[] crown =
        [
            at + new Vector2(-6f, 4f), at + new Vector2(-6f, -3f), at + new Vector2(-3f, 0f), at + new Vector2(0f, -5f),
            at + new Vector2(3f, 0f), at + new Vector2(6f, -3f), at + new Vector2(6f, 4f),
        ];
        DrawColoredPolygon(crown, gold);
        DrawRect(new Rect2(at.X - 6f, at.Y + 2f, 12f, 2f), goldDark);
        DrawRect(new Rect2(at.X - 1f, at.Y - 1f, 2f, 2f), gem);
    }
}
