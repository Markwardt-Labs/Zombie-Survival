namespace Markwardt.ZombieSurvival;

/// <summary>The moths that circle a lamp, candle or tube inside a building while it burns bright enough to draw them; they are gone with the light, by day and in a blackout.</summary>
public sealed partial class MothSwarm : Node2D
{
    private readonly RoomLamp lamp;

    private readonly Vector2 source;

    private float clock;

    private float shown;

    public MothSwarm(RoomLamp lamp, Vector2 source)
    {
        this.lamp = lamp;
        this.source = source;

        // Sorted just in front of the thing that burns, whatever height the light comes from.
        Position = new Vector2(source.X, Math.Max(source.Y, lamp.GetParent<Node2D>() is { } holder ? holder.Position.Y : source.Y) + 1f);
        clock = lamp.Seed % 100;
    }

    /// <summary>Gets whether the moths are out.</summary>
    public bool Out => shown > 0f;

    /// <summary>Returns whether the lamp of a seed draws moths: two in three do.</summary>
    public static bool Drawn(int seed)
        => Math.Abs(seed % 3) != 0;

    /// <summary>Moves them on and brings them out or in with the light.</summary>
    public void Step(float dt)
    {
        clock += dt;
        shown = Mathf.MoveToward(shown, lamp.Strength > 0.5f ? 1f : 0f, dt * 0.6f);
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (shown <= 0f)
        {
            return;
        }

        Vector2 centre = source - Position;
        int count = 2 + (Math.Abs(lamp.Seed) % 3);
        for (int i = 0; i < count; i++)
        {
            float phase = i * 2.4f;
            float radius = 7f + (i * 2.5f) + (MathF.Sin((clock * 1.3f) + phase) * 3f);
            float turn = (clock * (2.2f + (i * 0.5f)) * (i % 2 == 0 ? 1f : -1f)) + phase;
            Vector2 at = (centre + new Vector2(MathF.Cos(turn) * radius, (MathF.Sin(turn * 1.4f) * radius * 0.6f) + MathF.Sin(clock * 9f + phase))).Round();
            bool open = ((int)(clock * 11f) + i) % 2 == 0;
            Color wing = new(0.93f, 0.88f, 0.74f, 0.9f * shown);
            DrawRect(new Rect2(at, Vector2.One), new Color(0.4f, 0.32f, 0.24f, shown));
            DrawRect(new Rect2(at + new Vector2(-1f, open ? -1f : 0f), Vector2.One), wing);
            DrawRect(new Rect2(at + new Vector2(1f, open ? -1f : 0f), Vector2.One), wing);
        }
    }
}
