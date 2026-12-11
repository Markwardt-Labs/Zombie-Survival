namespace Markwardt.ZombieSurvival;

/// <summary>Draws the marks of <see cref="TunnelWearPlan"/> onto one chunk of a tunnel, cut off at the edges of the chunk so the next one carries on where it stopped.</summary>
internal sealed class TunnelWearArt(CanvasItem item, AccessType access, float from, float to)
{
    private static readonly Color black = new(0.01f, 0.012f, 0.016f);

    /// <summary>Draws the marks that reach into the chunk, in their order.</summary>
    public void Draw(IEnumerable<TunnelMark> marks)
    {
        foreach (TunnelMark mark in marks)
        {
            // Ragged shapes stray a few pixels past their rectangle.
            if (mark.Rect.End.X + 16f > from && mark.Rect.Position.X - 16f < to)
            {
                Draw(mark, new SeededRandom(mark.Seed));
            }
        }
    }

    private void Draw(TunnelMark mark, SeededRandom random)
    {
        Rect2 r = mark.Rect;
        switch (mark.Kind)
        {
            case TunnelMarkKind.Missing:
                Fallen(r, random);
                break;
            case TunnelMarkKind.Patch:
                Color patch = access switch
                {
                    AccessType.Subway => random.Chance(0.5f) ? new Color(0.62f, 0.66f, 0.55f, 0.5f) : new Color(0.38f, 0.17f, 0.12f, 0.65f),
                    AccessType.Sewer => random.Chance(0.5f) ? new Color(0.4f, 0.43f, 0.42f, 0.78f) : new Color(0.55f, 0.2f, 0.12f, 0.62f),
                    _ => random.Chance(0.5f) ? new Color(0.46f, 0.43f, 0.38f, 0.45f) : new Color(0.04f, 0.04f, 0.05f, 0.45f),
                };
                if (access == AccessType.LargeSewer)
                {
                    // A steel plate bolted over a breach.
                    Dot(r.Position.X, r.Position.Y, r.Size.X, r.Size.Y, new Color(0.17f, 0.19f, 0.21f));
                    Dot(r.Position.X, r.Position.Y, r.Size.X, 1, new Color(0.42f, 0.45f, 0.48f));
                    Dot(r.Position.X, r.End.Y - 1, r.Size.X, 1, black);
                    for (float x = r.Position.X + 3; x < r.End.X - 2; x += 10)
                    {
                        Dot(x, r.Position.Y + 3, 2, 2, new Color(0.45f, 0.47f, 0.5f));
                        Dot(x, r.End.Y - 5, 2, 2, new Color(0.45f, 0.47f, 0.5f));
                    }

                    Dot(r.Position.X + 4, r.End.Y, 2, random.Int(8, 24), new Color(0.4f, 0.2f, 0.08f, 0.5f));
                }
                else
                {
                    Cells(r, random, 0.88f, (x, y, w, h) =>
                    {
                        Dot(x, y, w, h, patch.Lightened(random.Range(-0.04f, 0.05f)).WithAlpha(patch.A));
                        Dot(x, y, w, 1, new Color(1f, 0.96f, 0.9f, 0.12f));
                    });
                }

                break;
            case TunnelMarkKind.Damp:
                for (float x = r.Position.X; x < r.End.X - 1; x += random.Int(3, 7))
                {
                    float length = random.Int((int)(r.Size.Y * 0.4f), (int)r.Size.Y);
                    Dot(x, r.Position.Y + (r.Size.Y - length) * 0.3f, random.Int(2, 5), length, new Color(0.01f, 0.025f, 0.03f, 0.28f));
                }

                Dot(r.Position.X + (r.Size.X / 2f), r.Position.Y + 6, 1, r.Size.Y * 0.7f, new Color(0.5f, 0.66f, 0.7f, 0.18f));
                Blob(new Rect2(r.Position.X - 3, r.End.Y - 10, r.Size.X + 6, 10), new Color(0.01f, 0.025f, 0.03f, 0.35f), random);
                break;
            case TunnelMarkKind.Lime:
                // A crust where the seep dries, with its runs hanging under it.
                Rect2 crust = new(r.Position, new Vector2(r.Size.X, MathF.Round(r.Size.Y * 0.4f)));
                Blob(crust, new Color(0.7f, 0.72f, 0.66f, 0.2f), random);
                Blob(crust.Grow(-3f), new Color(0.74f, 0.76f, 0.68f, 0.25f), random);
                Speckle(crust, (int)(r.Size.X / 3f), new Color(0.82f, 0.83f, 0.76f, 0.45f), random);
                for (float x = r.Position.X + 3; x < r.End.X - 3; x += random.Int(3, 8))
                {
                    float length = random.Int(4, Math.Max(5, (int)r.Size.Y));
                    Dot(x, crust.GetCenter().Y, random.Int(1, 3), length, new Color(0.7f, 0.72f, 0.66f, 0.2f));
                    Dot(x, crust.GetCenter().Y + length, 1, 2, new Color(0.8f, 0.82f, 0.74f, 0.4f));
                }

                break;
            case TunnelMarkKind.Moss:
                Blob(new Rect2(r.Position.X, r.End.Y - (r.Size.Y * 0.5f), r.Size.X, r.Size.Y * 0.8f), new Color(0.1f, 0.19f, 0.09f, 0.55f), random);
                Speckle(new Rect2(r.Position.X, r.Position.Y + (r.Size.Y * 0.3f), r.Size.X, r.Size.Y * 0.7f), (int)(r.Size.X * 1.2f), new Color(0.2f, 0.32f, 0.15f, 0.85f), random);
                Speckle(new Rect2(r.Position.X, r.Position.Y + (r.Size.Y * 0.5f), r.Size.X, r.Size.Y * 0.5f), (int)(r.Size.X * 0.4f), new Color(0.34f, 0.48f, 0.24f, 0.9f), random);
                break;
            case TunnelMarkKind.Crack:
                Crack(r, random);
                break;
            case TunnelMarkKind.Rust:
                Dot(r.Position.X + (r.Size.X / 2f) - 1, r.Position.Y, 3, 3, new Color(0.46f, 0.27f, 0.14f));
                for (float x = r.Position.X; x < r.End.X; x += 2)
                {
                    Dot(x, r.Position.Y + 3, 2, random.Int((int)(r.Size.Y * 0.3f), (int)r.Size.Y), new Color(0.42f, 0.2f, 0.07f, 0.34f));
                }

                break;
            case TunnelMarkKind.Spall:
                Blob(r, new Color(0.08f, 0.085f, 0.095f), random);
                Blob(r.Grow(-3f), new Color(0.12f, 0.12f, 0.125f), random);
                Speckle(r.Grow(-3f), (int)(r.Size.X / 2f), new Color(0.26f, 0.26f, 0.27f), random);
                for (float y = r.Position.Y + 4; y < r.End.Y - 3; y += 7)
                {
                    float inset = random.Int(3, Math.Max(4, (int)r.Size.X / 3));
                    Dot(r.Position.X + inset, y, r.Size.X - (inset * 2), 1, new Color(0.45f, 0.26f, 0.14f));
                    Dot(r.Position.X + inset, y + 1, r.Size.X - (inset * 2), 1, black.WithAlpha(0.6f));
                }

                Dot(r.Position.X + 6, r.End.Y, r.Size.X - 12, 1, new Color(0.5f, 0.52f, 0.55f, 0.6f));
                break;
            case TunnelMarkKind.Roots:
                for (int strand = 0; strand < 5; strand++)
                {
                    float x = r.Position.X + random.Int(0, Math.Max(1, (int)r.Size.X));
                    float length = random.Int((int)(r.Size.Y * 0.35f), (int)r.Size.Y);
                    Color root = strand % 2 == 0 ? new Color(0.3f, 0.23f, 0.16f) : new Color(0.2f, 0.15f, 0.11f);
                    for (float y = r.Position.Y; y < r.Position.Y + length; y += 4)
                    {
                        Dot(x, y, strand < 2 ? 2 : 1, 4, root);
                        x += random.Int(-1, 2);
                        if (random.Chance(0.12f))
                        {
                            Dot(x - 3, y + 2, 3, 1, root);
                        }
                    }
                }

                break;
            case TunnelMarkKind.Stain:
                Blob(r, new Color(0.02f, 0.025f, 0.03f, 0.38f), random);
                Blob(r.Grow(-MathF.Round(r.Size.Y * 0.25f)), new Color(0.02f, 0.025f, 0.03f, 0.3f), random);
                Dot(r.GetCenter().X - 4, r.GetCenter().Y - 1, 7, 1, new Color(0.5f, 0.6f, 0.7f, 0.2f));
                break;
            case TunnelMarkKind.Broken:
                // A slab sunk a little, split corner to corner with one corner gone.
                Dot(r.Position.X, r.Position.Y, r.Size.X, r.Size.Y, new Color(0f, 0f, 0f, 0.16f));
                int lean = random.Chance(0.5f) ? 1 : -1;
                float cx = lean > 0 ? r.Position.X + 2 : r.End.X - 3;
                for (float y = r.Position.Y; y < r.End.Y; y++)
                {
                    float run = random.Int(1, 4);
                    Dot(cx, y, run, 1, black.WithAlpha(0.75f));
                    Dot(cx, y + 1, run, 1, new Color(1f, 1f, 1f, 0.08f));
                    cx += lean * run;
                }

                float corner = lean > 0 ? r.End.X : r.Position.X;
                for (int row = 0; row < 5; row++)
                {
                    float width = 7 - row - random.Int(0, 2);
                    Dot(lean > 0 ? corner - width : corner, r.Position.Y + row, width, 1, black.WithAlpha(0.7f));
                }

                break;
            case TunnelMarkKind.Shade:
                Color shade = random.Chance(0.6f) ? new Color(0f, 0f, 0.005f, 0.14f) : new Color(0.72f, 0.7f, 0.62f, 0.045f);
                for (int i = 0; i < 4; i++)
                {
                    Vector2 shift = new(random.Int(-20, 21), random.Int(-8, 9));
                    Blob(new Rect2(r.Position + shift, r.Size).Grow(-i * 8f), shade.WithAlpha(shade.A * 0.7f), random);
                }

                break;
            case TunnelMarkKind.Grit:
                Speckle(r, (int)(r.Size.X * 0.5f), new Color(0.34f, 0.31f, 0.27f, 0.9f), random);
                Speckle(r, (int)(r.Size.X * 0.2f), new Color(0.52f, 0.5f, 0.45f, 0.8f), random);
                Speckle(r, (int)(r.Size.X * 0.3f), black.WithAlpha(0.7f), random);
                if (random.Chance(0.4f))
                {
                    // A scrap of paper or a flattened can in it.
                    Color scrap = random.Chance(0.5f) ? new Color(0.55f, 0.54f, 0.48f) : new Color(0.42f, 0.18f, 0.16f);
                    Dot(r.GetCenter().X, r.GetCenter().Y, 6, 3, scrap);
                    Dot(r.GetCenter().X, r.GetCenter().Y + 3, 6, 1, black.WithAlpha(0.5f));
                }

                break;
        }
    }

    private void Dot(float x, float y, float w, float h, Color color)
    {
        float left = MathF.Max(MathF.Round(x), from);
        float right = MathF.Min(MathF.Round(x) + MathF.Round(w), to);
        h = MathF.Round(h);
        if (right > left && h > 0f)
        {
            item.DrawRect(new Rect2(left, MathF.Round(y), right - left, h), color);
        }
    }

    // What has come away from the wall: most from the middle, a few single pieces round the edge.
    private void Fallen(Rect2 r, SeededRandom random)
    {
        if (access == AccessType.Subway)
        {
            // Tiles leave the bed they were set in.
            Cells(r, random, 1f, (x, y, w, h) =>
            {
                Dot(x - 1, y - 1, w + 1, h + 1, new Color(0.17f, 0.14f, 0.12f));
                Dot(x - 1, y - 1, w + 1, 2, black.WithAlpha(0.45f));
                for (int i = random.Int(1, 4); i > 0; i--)
                {
                    Dot(x + random.Int(0, (int)w - 2), y + random.Int(1, (int)h - 1), random.Int(2, 5), 1, new Color(0.28f, 0.23f, 0.18f));
                }
            });
        }
        else
        {
            Cells(r, random, 1f, (x, y, w, h) =>
            {
                Dot(x, y, w, h, new Color(0.02f, 0.016f, 0.016f, 0.94f));
                Dot(x, y, w, 2, black.WithAlpha(0.8f));
                Dot(x + 1, y + h - 1, w * random.Range(0.3f, 0.9f), 1, new Color(0.5f, 0.42f, 0.34f, 0.6f));
            });
        }

        Dot(r.Position.X + 3, r.End.Y + 1, r.Size.X - 8, 2, new Color(0f, 0f, 0f, 0.16f));
    }

    // The pieces of the covering within a rectangle, laid as the wall painter lays them. Those near the middle are
    // the likeliest to be drawn, so the whole has a broken outline instead of a square one.
    private void Cells(Rect2 r, SeededRandom random, float share, Action<float, float, float, float> draw)
    {
        Vector2I cell = TunnelWearPlan.CellOf(access);
        if (access == AccessType.LargeSewer)
        {
            return;
        }

        Vector2 middle = r.GetCenter();
        for (float y = r.Position.Y; y < r.End.Y; y += cell.Y)
        {
            int row = (int)(y / cell.Y);
            float offset = access == AccessType.Subway ? 0f : (row % 2) * (cell.X / 2f);
            for (float x = r.Position.X - offset; x < r.End.X; x += cell.X)
            {
                float dx = (x + (cell.X / 2f) - middle.X) / MathF.Max(cell.X, r.Size.X / 2f);
                float dy = (y + (cell.Y / 2f) - middle.Y) / MathF.Max(cell.Y, r.Size.Y / 2f);
                if (random.Chance(share * Math.Clamp(1.35f - ((dx * dx) + (dy * dy)), 0.12f, 1f)))
                {
                    draw(x + 1, y + 1, cell.X - (access == AccessType.Subway ? 1 : 2), cell.Y - (access == AccessType.Subway ? 1 : 2));
                }
            }
        }
    }

    // A ragged patch: rows of two pixels within an ellipse, each with its own ends.
    private void Blob(Rect2 r, Color color, SeededRandom random)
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
            Dot(cx - left, r.Position.Y + y, left + right, 2, color);
        }
    }

    private void Speckle(Rect2 r, int count, Color color, SeededRandom random)
    {
        for (int i = 0; i < count; i++)
        {
            float x = r.Position.X + ((random.Float() + random.Float()) / 2f * (r.Size.X - 2));
            float y = r.Position.Y + (random.Float() * (r.Size.Y - 1));
            Dot(x, y, random.Int(1, 3), random.Int(1, 3), color);
        }
    }

    private void Crack(Rect2 r, SeededRandom random)
    {
        // Down a wall from near its top corner, or along a floor.
        bool down = r.Size.Y >= r.Size.X * 0.6f;
        Vector2 at = down ? new Vector2(r.GetCenter().X, r.Position.Y) : new Vector2(r.Position.X, r.GetCenter().Y);
        float length = down ? r.Size.Y : r.Size.X;
        for (float step = 0; step < length;)
        {
            int run = random.Int(2, 5);
            int turn = random.Int(-2, 3);
            if (down)
            {
                Dot(at.X, at.Y, 1, run, black.WithAlpha(0.85f));
                Dot(at.X + 1, at.Y, 1, run, new Color(1f, 1f, 1f, 0.09f));
                at = new Vector2(Math.Clamp(at.X + turn, r.Position.X, r.End.X), at.Y + run);
            }
            else
            {
                Dot(at.X, at.Y, run, 1, black.WithAlpha(0.85f));
                Dot(at.X, at.Y + 1, run, 1, new Color(1f, 1f, 1f, 0.09f));
                at = new Vector2(at.X + run, Math.Clamp(at.Y + turn, r.Position.Y, r.End.Y));
            }

            step += run;
            if (random.Chance(0.14f))
            {
                Vector2 branch = at;
                for (int i = random.Int(3, 9); i > 0; i--)
                {
                    branch += down ? new Vector2(turn >= 0 ? -1 : 1, random.Int(0, 2)) : new Vector2(random.Int(0, 2), turn >= 0 ? -1 : 1);
                    Dot(branch.X, branch.Y, 1, 1, black.WithAlpha(0.8f));
                }
            }
        }
    }
}
