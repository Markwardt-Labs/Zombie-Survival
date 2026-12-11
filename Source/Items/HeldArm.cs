namespace Markwardt.ZombieSurvival;

/// <summary>The arm a standing figure reaches out with to what it holds up (a rod, a map, a pick), so nothing held floats clear of the body. A figure that bends to its work has the arm painted into its pose already.</summary>
public sealed partial class HeldArm : Node2D
{
    /// <summary>The share of the figure's height the shoulder stands at.</summary>
    public static readonly float Shoulder = 0.64f;

    private Vector2 grip;

    private float height = 40f;

    private Color sleeve = Colors.Gray;

    private Color skin = Colors.Tan;

    /// <summary>Returns the pixels of an arm from the shoulder over a low elbow to the hand, each touching the next.</summary>
    public static IReadOnlyList<Vector2I> Path(float bodyHeight, Vector2 hand)
    {
        Vector2 from = new(0f, -MathF.Round(bodyHeight * Shoulder));
        Vector2 elbow = (((from + hand) / 2f) + new Vector2(-1f, 3f)).Round();
        List<Vector2I> pixels = [];
        foreach ((Vector2 a, Vector2 b) in new[] { (from, elbow), (elbow, hand.Round()) })
        {
            int steps = (int)Math.Max(1f, Math.Max(Math.Abs(b.X - a.X), Math.Abs(b.Y - a.Y)));
            for (int i = 0; i <= steps; i++)
            {
                Vector2 at = a.Lerp(b, i / (float)steps).Round();
                Vector2I pixel = new((int)at.X, (int)at.Y);
                if (pixels.Count == 0 || pixels[^1] != pixel)
                {
                    pixels.Add(pixel);
                }
            }
        }

        return pixels;
    }

    /// <summary>Reaches from the shoulder of a figure of a height to a hand, in the colours of what it wears.</summary>
    public void Reach(float bodyHeight, Vector2 hand, Color shirt, Color flesh)
    {
        if (height == bodyHeight && grip == hand && sleeve == shirt && skin == flesh)
        {
            return;
        }

        (height, grip, sleeve, skin) = (bodyHeight, hand, shirt, flesh);
        QueueRedraw();
    }

    public override void _Draw()
    {
        IReadOnlyList<Vector2I> pixels = Path(height, grip);
        Color outline = new(0.1f, 0.07f, 0.09f);
        foreach (Vector2I p in pixels)
        {
            DrawRect(new Rect2(p.X - 2, p.Y - 2, 4, 4), outline);
        }

        DrawRect(new Rect2(pixels[^1].X - 2, pixels[^1].Y - 2, 5, 5), outline);
        foreach (Vector2I p in pixels)
        {
            DrawRect(new Rect2(p.X - 1, p.Y - 1, 2, 2), sleeve);
        }

        DrawRect(new Rect2(pixels[^1].X - 1, pixels[^1].Y - 1, 3, 3), skin);
    }
}
