namespace Markwardt.ZombieSurvival;

internal sealed partial class FigureRenderer
{
    private static readonly Color[] blankets = [new(0.55f, 0.2f, 0.2f), new(0.25f, 0.4f, 0.55f), new(0.4f, 0.5f, 0.3f), new(0.6f, 0.5f, 0.28f), new(0.4f, 0.32f, 0.45f)];

    /// <summary>Paints what a calm idle pose holds: a book, a writing board, the blanket over a sleeper or a stirring ladle.</summary>
    private void DrawIdleProp(FigureBuffer b, FigurePose pose, FigureLayout l)
    {
        if (pose.Prop == 0 || zombie)
        {
            return;
        }

        switch (pose.Prop)
        {
            case 1 or 2:
                {
                    Vector2 c = l.HandN + new Vector2(1.5f, -0.5f);
                    Color cover = new(0.5f, 0.16f, 0.14f);
                    b.Begin();
                    b.Polygon([c + new Vector2(-4f, -2.5f), c + new Vector2(4f, -2.5f), c + new Vector2(4f, 2.5f), c + new Vector2(-4f, 2.5f)], (x, y) => x == (int)MathF.Floor(c.X) ? cover.Darkened(0.35f) : y > c.Y + 1.2f ? new Color(0.85f, 0.8f, 0.66f) : new Color(0.93f, 0.9f, 0.78f));
                    if (pose.Prop == 2)
                    {
                        b.Stamp(c + new Vector2(2.5f, -3.5f), new Color(0.95f, 0.93f, 0.84f));
                        b.Stamp(c + new Vector2(3.5f, -4.5f), new Color(0.95f, 0.93f, 0.84f));
                    }

                    b.End(0.3f);
                    break;
                }

            case 3:
                {
                    Vector2 c = l.HandN + new Vector2(2f, 3f);
                    b.Begin();
                    b.Polygon([c + new Vector2(-4f, -2f), c + new Vector2(4f, -2.5f), c + new Vector2(4.5f, 2f), c + new Vector2(-3.5f, 2.5f)], (x, y) => ((x + y) & 3) == 0 ? new Color(0.78f, 0.76f, 0.7f) : new Color(0.93f, 0.92f, 0.86f));
                    b.Stamp(l.HandN + new Vector2(1f, 1f), new Color(0.15f, 0.12f, 0.1f));
                    b.End(0.3f);
                    break;
                }

            case 4:
                {
                    Color blanket = blankets[Math.Abs(look.Seed) % blankets.Length];
                    float left = l.AnkleN.X - 2f;
                    float right = l.Hip.X + 5f;
                    float top = l.Hip.Y - 5f;
                    b.Begin();
                    b.Polygon([new Vector2(left, top + 2f), new Vector2(left + 8f, top), new Vector2(right - 6f, top - 1f), new Vector2(right, top + 1f), new Vector2(right, 62f), new Vector2(left, 62f)], (x, y) => y < top + 2f ? blanket.Lightened(0.2f) : (x + (y / 3)) % 5 == 0 ? blanket.Darkened(0.18f) : blanket);
                    b.End(0.3f);
                    break;
                }

            case 5:
                {
                    Vector2 c = l.HandN + new Vector2(1f, 0f);
                    Color haft = new(0.55f, 0.38f, 0.22f);
                    b.Begin();
                    b.Capsule(c + new Vector2(-1f, -2f), c + new Vector2(5f, 4.5f), 0.6f, 0.6f, (t, w) => w < 0f ? haft.Lightened(0.15f) : haft, false, false);
                    b.Capsule(c + new Vector2(5.5f, 5f), c + new Vector2(7f, 6.5f), 1.6f, 1.6f, (t, w) => new Color(0.42f, 0.44f, 0.5f), true, true);
                    b.End(0.3f);
                    break;
                }

            case 6:
                {
                    Vector2 c = l.HandN + new Vector2(1.5f, 0f);
                    Color bowl = new(0.55f, 0.38f, 0.22f);
                    b.Begin();
                    b.Polygon([c + new Vector2(-3.5f, -1.5f), c + new Vector2(3.5f, -1.5f), c + new Vector2(2.5f, 2.5f), c + new Vector2(-2.5f, 2.5f)], (x, y) => y < c.Y - 0.5f ? new Color(0.78f, 0.52f, 0.22f) : y > c.Y + 1.5f ? bowl.Darkened(0.3f) : bowl);
                    b.Stamp(c + new Vector2(-1f, -2f), new Color(0.86f, 0.7f, 0.3f));
                    b.End(0.3f);
                    break;
                }

            case 7:
                {
                    Vector2 c = l.HandN + new Vector2(0f, 3f);
                    Color cloth = new(0.4f, 0.46f, 0.58f);
                    b.Begin();
                    b.Polygon([c + new Vector2(-4f, -1.5f), c + new Vector2(4f, -2f), c + new Vector2(5f, 4f), c + new Vector2(-3f, 5f)], (x, y) => x > c.X + 1f && y < c.Y + 1.5f ? new Color(0.62f, 0.34f, 0.28f) : ((x + y) & 3) == 0 ? cloth.Darkened(0.15f) : cloth);
                    b.Stamp(c + new Vector2(2f, -2.5f), new Color(0.92f, 0.92f, 0.9f));
                    b.Stamp(c + new Vector2(3f, -1.5f), new Color(0.92f, 0.92f, 0.9f));
                    b.End(0.3f);
                    break;
                }

            case 8 or 9:
                {
                    Vector2 from = l.HandF + new Vector2(-10f, 3f);
                    Vector2 to = l.HandN + new Vector2(8f, -1f);
                    Color wood = new(0.5f, 0.34f, 0.2f);
                    Color iron = new(0.34f, 0.36f, 0.4f);
                    b.Begin();
                    b.Capsule(from, from.Lerp(to, 0.38f), 1.5f, 1.2f, (t, w) => wood, true, false);
                    b.Capsule(from.Lerp(to, 0.38f), to, 0.9f, 0.7f, (t, w) => w < 0f ? iron.Lightened(0.2f) : iron, false, true);
                    Vector2 rag = from.Lerp(to, pose.Prop == 8 ? 0.6f : 0.74f);
                    b.Polygon([rag + new Vector2(-1.5f, -1.5f), rag + new Vector2(2f, -1.5f), rag + new Vector2(2.5f, 2.5f), rag + new Vector2(-1f, 3f)], (x, y) => ((x + y) & 1) == 0 ? new Color(0.85f, 0.84f, 0.78f) : new Color(0.7f, 0.66f, 0.56f));
                    b.End(0.3f);
                    break;
                }

            case 10 or 11:
                {
                    Vector2 c = l.HandN + new Vector2(2f, -0.5f);
                    b.Begin();
                    b.Polygon([c + new Vector2(-5f, -3.5f), c + new Vector2(5f, -3.5f), c + new Vector2(5f, 3.5f), c + new Vector2(-5f, 3.5f)], (x, y) => x == (int)MathF.Floor(c.X) ? new Color(0.72f, 0.68f, 0.54f) : ((x + (2 * y)) % 6 == 0) ? new Color(0.62f, 0.78f, 0.84f) : new Color(0.9f, 0.86f, 0.7f));
                    b.Stamp(c + new Vector2(2.5f, 0.5f), new Color(0.8f, 0.16f, 0.14f));
                    b.Stamp(c + new Vector2(-2f, -1f), new Color(0.3f, 0.3f, 0.34f));
                    b.Stamp(c + new Vector2(-1f, 0f), new Color(0.3f, 0.3f, 0.34f));
                    if (pose.Prop == 11)
                    {
                        b.Stamp(c + new Vector2(1.5f, 0.5f), new Color(0.86f, 0.66f, 0.52f));
                        b.Stamp(c + new Vector2(0.5f, 0.5f), new Color(0.86f, 0.66f, 0.52f));
                    }

                    b.End(0.3f);
                    break;
                }

            default:
                break;
        }
    }
}
