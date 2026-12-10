namespace Markwardt.ZombieSurvival;

/// <summary>What shows of the wait of someone knocked down (a party member, a specialist, or a dog with only the pool): the blood spreading under them, an arm waved for help while they still can, and the rag they bind round the wound before they push themselves up. The wait of anyone is read as the same course, scaled to how long theirs takes.</summary>
public sealed partial class DownedSigns : Node2D
{
    private readonly BloodPool pool = new();

    private int wave;

    private int swing;

    private bool bound;

    private int up;

    private float facing = 1f;

    /// <summary>Gets or sets whether only the pool shows, as under a dog, which has no arm to wave and binds nothing.</summary>
    public bool PoolOnly { get; init; }

    /// <summary>Adds signs and their pool to a node, the pool under everything else the node draws.</summary>
    public static DownedSigns Under(Node2D parent, bool poolOnly = false)
    {
        DownedSigns signs = new() { PoolOnly = poolOnly };
        parent.AddChild(signs);
        parent.AddChild(signs.Pool);
        parent.MoveChild(signs.Pool, 0);
        return signs;
    }

    /// <summary>Gets the pool, drawn under the figure.</summary>
    public Node2D Pool => pool;

    /// <summary>Gets the stage of the wait now shown, or minus one while nobody lies here.</summary>
    public int Stage { get; private set; } = -1;

    /// <summary>Gets how far the blood has spread, from zero to one.</summary>
    public float Spread => pool.Spread;

    /// <summary>Gets how high the waving arm is, zero while it is down.</summary>
    public int Wave => wave;

    /// <summary>Shows the signs for the seconds someone has lain of the seconds they lie in all, or nothing.</summary>
    public void Show(bool lying, float seconds, bool facingRight, float total)
    {
        float course = PartyRules.DownCourse(seconds, total);
        int stage = lying ? PartyRules.DownStage(course) : -1;
        float spread = lying ? MathF.Round(PartyRules.DownPool(course) * 12f) / 12f : 0f;
        int arm = lying && !PoolOnly ? PartyRules.DownWave(course) : 0;
        int sway = arm > 0 ? (int)MathF.Round(MathF.Sin(seconds * 9f) * 3f) : 0;
        float side = facingRight ? 1f : -1f;
        pool.Set(spread, side);
        if (stage == Stage && arm == wave && sway == swing && side == facing)
        {
            return;
        }

        Stage = stage;
        wave = arm;
        swing = sway;
        facing = side;
        bound = stage >= 1 && !PoolOnly;
        up = stage >= 2 ? 1 : 0;
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (Stage < 0 || PoolOnly)
        {
            return;
        }

        if (wave > 0)
        {
            Color edge = new(0.14f, 0.09f, 0.08f);
            Color skin = new(0.86f, 0.64f, 0.5f);
            Vector2 shoulder = new(facing * 8f, -9f);
            Vector2 hand = new(MathF.Round((facing * 9f) + swing), -9f - wave);
            DrawLine(shoulder, hand, edge, 5f);
            DrawLine(shoulder, hand, skin, 2f);
            DrawRect(new Rect2(hand + new Vector2(-3f, -4f), new Vector2(6f, 5f)), edge);
            DrawRect(new Rect2(hand + new Vector2(-2f, -3f), new Vector2(4f, 3f)), skin);
        }

        if (bound)
        {
            // A torn strip wound round the ribs and soaking through, higher once the member is up on an elbow.
            Vector2 at = new(MathF.Round(facing * 5f) - 1f, -9f - (up * 7f));
            Color cloth = new(0.86f, 0.82f, 0.72f);
            for (int row = 0; row < 7; row++)
            {
                float lean = MathF.Round(row * 0.4f * facing);
                DrawRect(new Rect2(at + new Vector2(lean, row), new Vector2(3f, 1f)), row % 3 == 2 ? cloth.Darkened(0.2f) : cloth);
            }

            DrawRect(new Rect2(at + new Vector2(MathF.Round(facing), 3f), new Vector2(2f, 2f)), new Color(0.6f, 0.08f, 0.08f));
            DrawRect(new Rect2(at + new Vector2(MathF.Round(3f * facing), 7f), new Vector2(2f, 2f)), cloth.Darkened(0.1f));
        }
    }

    private sealed partial class BloodPool : Node2D
    {
        private float facing = 1f;

        public float Spread { get; private set; }

        public void Set(float spread, float side)
        {
            if (spread == Spread && side == facing)
            {
                return;
            }

            Spread = spread;
            facing = side;
            QueueRedraw();
        }

        public override void _Draw()
        {
            if (Spread <= 0f)
            {
                return;
            }

            Ellipse(new Vector2(facing * 6f, 0f), 24f * Spread, 7f * Spread, new Color(0.36f, 0.02f, 0.03f, 0.92f));
            Ellipse(new Vector2(facing * 9f, 1f), 15f * Spread, 4f * Spread, new Color(0.56f, 0.05f, 0.05f, 0.92f));
        }

        private void Ellipse(Vector2 center, float rx, float ry, Color color)
        {
            Vector2[] points = new Vector2[16];
            for (int i = 0; i < points.Length; i++)
            {
                float angle = i * MathF.Tau / points.Length;
                points[i] = (center + new Vector2(MathF.Cos(angle) * Math.Max(2f, rx), MathF.Sin(angle) * Math.Max(1f, ry))).Round();
            }

            DrawColoredPolygon(points, color);
        }
    }
}
