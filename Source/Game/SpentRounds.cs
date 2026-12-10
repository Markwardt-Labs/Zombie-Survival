namespace Markwardt.ZombieSurvival;

/// <summary>What falls out of the hands at work: an empty magazine, spent brass or shotgun hulls from a reload, or the halves of a snapped lockpick. It drops to the floor, lies a few seconds and goes.</summary>
public sealed partial class SpentRounds : Node2D
{
    private static readonly float fall = 0.35f;

    private static readonly float life = 6f;

    private readonly CrewTool kind;

    private readonly float height;

    private float age;

    /// <summary>Creates what falls from the hands at <paramref name="height"/> above the feet at <paramref name="ground"/>.</summary>
    public SpentRounds(Vector2 ground, CrewTool kind, float height)
    {
        this.kind = kind;
        this.height = height;
        Position = ground;
    }

    /// <summary>Returns how many pieces a reload drops.</summary>
    public static int Pieces(CrewTool tool)
        => tool switch
        {
            CrewTool.Magazine => 1,
            CrewTool.Cartridge => 4,
            CrewTool.Shell => 2,
            CrewTool.Lockpick => 2,
            _ => 0,
        };

    /// <inheritdoc/>
    public override void _Ready()
    {
        if (Pieces(kind) == 0)
        {
            QueueFree();
        }
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        age += (float)delta;
        if (age >= life)
        {
            QueueFree();
            return;
        }

        Modulate = new Color(1f, 1f, 1f, Math.Clamp(life - age, 0f, 1f));
        QueueRedraw();
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        for (int i = 0; i < Pieces(kind); i++)
        {
            float t = Math.Clamp((age - (i * 0.07f)) / fall, 0f, 1f);
            float up = height * (1f - (t * t));
            float x = (i * 4f) - (Pieces(kind) * 2f) + (i % 2 == 0 ? 0f : 2f * t);
            Vector2 at = new(MathF.Round(x), MathF.Round(-up + (i % 2) - 1f));
            if (kind == CrewTool.Magazine)
            {
                // Falls upright and clatters onto its side.
                DrawRect(t < 1f ? new Rect2(at.X - 2f, at.Y - 7f, 4f, 7f) : new Rect2(at.X - 3f, at.Y - 3f, 7f, 3f), new Color(0.08f, 0.08f, 0.1f));
                DrawRect(t < 1f ? new Rect2(at.X - 1f, at.Y - 6f, 1f, 5f) : new Rect2(at.X - 2f, at.Y - 2f, 5f, 1f), new Color(0.62f, 0.64f, 0.68f));
            }
            else if (kind == CrewTool.Lockpick)
            {
                // The bent working end and the grip it broke from, bright enough to find on a dark floor.
                DrawRect(i == 0 ? new Rect2(at.X - 1f, at.Y - 1f, 6f, 1f) : new Rect2(at.X, at.Y - 1f, 3f, 2f), new Color(0.86f, 0.88f, 0.94f));
                DrawRect(i == 0 ? new Rect2(at.X + 4f, at.Y - 3f, 1f, 2f) : new Rect2(at.X + 3f, at.Y - 1f, 3f, 2f), i == 0 ? new Color(0.86f, 0.88f, 0.94f) : new Color(0.92f, 0.72f, 0.26f));
            }
            else
            {
                Color body = kind == CrewTool.Shell ? new Color(0.82f, 0.18f, 0.14f) : new Color(0.9f, 0.72f, 0.32f);
                DrawRect(new Rect2(at.X, at.Y - 1f, kind == CrewTool.Shell ? 4f : 2f, 2f), body);
                DrawRect(new Rect2(at.X, at.Y - 1f, 1f, 2f), new Color(0.98f, 0.86f, 0.46f));
            }
        }
    }
}
