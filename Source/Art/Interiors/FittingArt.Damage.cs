namespace Markwardt.ZombieSurvival;

public static partial class FittingArt
{
    private static void PaintDamage(PixelCanvas c, RoomFittingKind kind, RandomNumberGenerator r)
    {
        int w = c.Width;
        int h = c.Height;
        switch (kind)
        {
            case RoomFittingKind.Crack:
                Color line = new(0.1f, 0.08f, 0.09f, 0.65f);
                int x = w / 2;
                for (int y = 0; y < h; y += 4)
                {
                    int next = Math.Clamp(x + r.RandiRange(-4, 4), 2, w - 3);
                    c.Line(x, y, next, Math.Min(h - 1, y + 4), line);
                    if (r.Randf() < 0.3f)
                    {
                        c.Line(next, y + 2, next + (r.Randf() < 0.5f ? -6 : 6), y + r.RandiRange(4, 9), line with { A = 0.4f });
                    }

                    x = next;
                }

                break;
            case RoomFittingKind.Hole:
                Vector2I[] edge = [new(4, 3), new(11, 0), new(14, 4), new(21, 3), new(w - 1, 11), new(18, 14), new(15, h - 1), new(8, 16), new(1, 13), new(3, 8)];
                c.Polygon(edge, Hex(0x2a2024));
                for (int y = 5; y < h - 3; y += 4)
                {
                    c.Rect(r.RandiRange(3, 6), y, w - r.RandiRange(8, 11), 1, Hex(0x7a5a3c));
                }

                for (int i = 0; i < edge.Length; i++)
                {
                    Vector2I a = edge[i];
                    Vector2I b = edge[(i + 1) % edge.Length];
                    c.Line(a.X, a.Y, b.X, b.Y, new Color(0.85f, 0.82f, 0.74f, 0.55f));
                }

                break;
            case RoomFittingKind.Peel:
                c.Polygon([new Vector2I(2, 0), new Vector2I(w - 4, 0), new Vector2I(w - 6, 14), new Vector2I(12, 18), new Vector2I(4, 12)], new Color(0.62f, 0.57f, 0.47f, 0.85f));
                c.Polygon([new Vector2I(4, 12), new Vector2I(12, 18), new Vector2I(w - 6, 14), new Vector2I(w - 3, 24), new Vector2I(10, h - 1), new Vector2I(1, 25)], Hex(0xb8ae94));
                c.Line(4, 12, 12, 18, Hex(0x5a5044));
                c.Line(12, 18, w - 6, 14, Hex(0x5a5044));
                c.Line(1, 25, 10, h - 1, new Color(0.1f, 0.08f, 0.09f, 0.45f));
                break;
            default:
                Color stain = new(0.34f, 0.22f, 0.1f, 0.2f);
                c.Polygon([new Vector2I(1, 0), new Vector2I(w - 2, 0), new Vector2I(w - 6, 14), new Vector2I(w - 12, 24), new Vector2I(8, 20), new Vector2I(3, 10)], stain);
                c.Polygon([new Vector2I(6, 0), new Vector2I(w - 8, 0), new Vector2I(w - 11, 12), new Vector2I(10, 14)], stain);
                for (int i = 0; i < 4; i++)
                {
                    int drip = r.RandiRange(5, w - 7);
                    c.Rect(drip, 10, 1, r.RandiRange(16, h - 12), stain);
                }

                break;
        }
    }
}
