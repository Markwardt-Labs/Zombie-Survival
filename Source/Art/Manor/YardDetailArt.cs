namespace Markwardt.ZombieSurvival;

/// <summary>Draws the marks of <see cref="YardDetailPlan"/> straight onto the ground of the manor.</summary>
internal static class YardDetailArt
{
    /// <summary>Draws marks in their order.</summary>
    public static void Draw(CanvasItem item, IEnumerable<YardMark> marks)
    {
        foreach (YardMark mark in marks)
        {
            Draw(item, mark, new SeededRandom(mark.Seed));
        }
    }

    private static void Draw(CanvasItem item, YardMark mark, SeededRandom random)
    {
        Rect2 r = mark.Rect;
        Color blade = ManorPalette.Hex(0x5c7644);
        Color tip = ManorPalette.Hex(0x7c9456);
        Color root = ManorPalette.Hex(0x26341e);
        switch (mark.Kind)
        {
            case YardMarkKind.Lush:
                Blob(item, r, new Color(0.1f, 0.2f, 0.08f, 0.22f), random);
                for (int i = 0; i < 16; i++)
                {
                    Vector2 at = Within(r, random);
                    Dot(item, at.X, at.Y, 1, 3, root);
                    Dot(item, at.X - 1, at.Y - 1, 1, 2, blade);
                    Dot(item, at.X + 1, at.Y - 1, 1, 2, tip.WithAlpha(0.8f));
                }

                break;
            case YardMarkKind.Bare:
                // Overlapping scrapes, so no two patches have the same outline, with grass still standing in them.
                for (int i = 0; i < 3; i++)
                {
                    Vector2 size = (r.Size * random.Range(0.45f, 0.7f)).Round();
                    Vector2 at = r.Position + new Vector2(random.Int(0, (int)(r.Size.X - size.X) + 1), random.Int(0, (int)(r.Size.Y - size.Y) + 1));
                    Blob(item, new Rect2(at, size), new Color(0.34f, 0.27f, 0.17f, 0.42f), random);
                }

                for (int i = 0; i < 18; i++)
                {
                    Vector2 at = Within(r.Grow(-3f), random);
                    Dot(item, at.X, at.Y, 2, 1, ManorPalette.Hex(i % 3 == 0 ? 0x8a7a60 : 0x4a3a28));
                }

                for (int i = 0; i < 6; i++)
                {
                    Vector2 at = Within(r, random);
                    Dot(item, at.X, at.Y, 1, 3, blade);
                    Dot(item, at.X + 1, at.Y - 1, 1, 2, tip.WithAlpha(0.8f));
                }

                break;
            case YardMarkKind.Clover:
                for (int i = 0; i < 14; i++)
                {
                    Vector2 at = Within(r, random);
                    Color leaf = ManorPalette.Hex(i % 4 == 0 ? 0x7aa060 : 0x5a8448);
                    Dot(item, at.X - 1, at.Y, 2, 2, leaf);
                    Dot(item, at.X + 1, at.Y - 1, 2, 2, leaf);
                    Dot(item, at.X + 1, at.Y + 1, 1, 1, root);
                }

                break;
            case YardMarkKind.Daisies:
                for (int i = 0; i < 7; i++)
                {
                    Vector2 at = Within(r, random);
                    Dot(item, at.X, at.Y + 1, 1, 2, root);
                    Dot(item, at.X - 1, at.Y, 3, 1, ManorPalette.Hex(0xd6d4c8));
                    Dot(item, at.X, at.Y - 1, 1, 3, ManorPalette.Hex(0xd6d4c8));
                    Dot(item, at.X, at.Y, 1, 1, ManorPalette.Hex(0xd8b23c));
                }

                break;
            case YardMarkKind.Dandelions:
                for (int i = 0; i < 5; i++)
                {
                    Vector2 at = Within(r, random);
                    Dot(item, at.X, at.Y + 1, 1, 3, blade);
                    Dot(item, at.X - 2, at.Y + 4, 5, 1, root);
                    if (i == 0)
                    {
                        // One has gone to seed.
                        Dot(item, at.X - 1, at.Y - 2, 3, 3, new Color(0.85f, 0.86f, 0.82f, 0.8f));
                    }
                    else
                    {
                        Dot(item, at.X - 1, at.Y - 1, 3, 2, ManorPalette.Hex(0xd8ac2c));
                        Dot(item, at.X, at.Y - 1, 1, 1, ManorPalette.Hex(0xf0d45c));
                    }
                }

                break;
            case YardMarkKind.Tuft:
                Dot(item, r.Position.X + 1, r.End.Y - 1, r.Size.X - 2, 2, new Color(0.05f, 0.08f, 0.04f, 0.45f));
                for (float x = r.Position.X + 2; x < r.End.X - 2; x += 2)
                {
                    float height = random.Int(4, (int)r.Size.Y);
                    float lean = random.Int(-1, 2);
                    Dot(item, x, r.End.Y - height * 0.6f, 1, height * 0.6f, random.Chance(0.5f) ? root : blade);
                    Dot(item, x + lean, r.End.Y - height, 1, height * 0.45f, random.Chance(0.4f) ? tip : blade);
                }

                break;
            case YardMarkKind.Leaves:
                for (int i = 0; i < 12; i++)
                {
                    Vector2 at = Within(r, random);
                    Color leaf = ManorPalette.Hex((i % 4) switch { 0 => 0x9a6a2c, 1 => 0x7a4a26, 2 => 0xa8862e, _ => 0x6a5030 });
                    Dot(item, at.X, at.Y + 1, 3, 1, new Color(0f, 0f, 0f, 0.25f));
                    Dot(item, at.X, at.Y, 2, 1, leaf);
                    Dot(item, at.X + 1, at.Y - 1, 2, 1, leaf);
                }

                break;
            case YardMarkKind.Stones:
                for (int i = 0; i < 4; i++)
                {
                    Vector2 at = Within(r, random);
                    float width = random.Int(3, 6);
                    Dot(item, at.X + 1, at.Y + 2, width, 1, new Color(0f, 0f, 0f, 0.35f));
                    Dot(item, at.X, at.Y, width, 2, ManorPalette.Hex(0x6e6c66));
                    Dot(item, at.X, at.Y, width - 1, 1, ManorPalette.Hex(0x96948a));
                }

                break;
            case YardMarkKind.PathEdge:
                for (int i = 0; i < 12; i++)
                {
                    Vector2 at = Within(r, random);
                    Dot(item, at.X, at.Y, 2, 2, i % 3 == 0 ? blade : ManorPalette.Hex(0x425434));
                    Dot(item, at.X, at.Y - 1, 1, 1, tip.WithAlpha(0.8f));
                }

                break;
            case YardMarkKind.Rut:
                Blob(item, r, new Color(0.14f, 0.1f, 0.06f, 0.35f), random);
                Blob(item, r.Grow(-2f), new Color(0.14f, 0.11f, 0.08f, 0.3f), random);
                Dot(item, r.Position.X + 5, r.End.Y - 1, r.Size.X - 10, 1, new Color(0.8f, 0.72f, 0.56f, 0.3f));
                break;
        }
    }

    private static Vector2 Within(Rect2 r, SeededRandom random)
        => new(MathF.Round(r.Position.X + random.Range(1f, MathF.Max(1f, r.Size.X - 3f))), MathF.Round(r.Position.Y + random.Range(1f, MathF.Max(1f, r.Size.Y - 3f))));

    private static void Dot(CanvasItem item, float x, float y, float w, float h, Color color)
    {
        w = MathF.Round(w);
        h = MathF.Round(h);
        if (w > 0f && h > 0f)
        {
            item.DrawRect(new Rect2(MathF.Round(x), MathF.Round(y), w, h), color);
        }
    }

    // A ragged patch: rows of two pixels within an ellipse, each with its own ends.
    private static void Blob(CanvasItem item, Rect2 r, Color color, SeededRandom random)
    {
        float half = r.Size.Y / 2f;
        if (r.Size.X < 4f || half < 2f)
        {
            return;
        }

        float cx = MathF.Round(r.GetCenter().X);
        for (float y = 0; y < r.Size.Y; y += 2)
        {
            float t = (y + 1 - half) / half;
            float reach = (r.Size.X / 2f) * MathF.Sqrt(MathF.Max(0f, 1f - (t * t)));
            float left = reach - random.Int(0, 5);
            float right = reach - random.Int(0, 5);
            Dot(item, cx - left, r.Position.Y + y, left + right, 2, color);
        }
    }
}
