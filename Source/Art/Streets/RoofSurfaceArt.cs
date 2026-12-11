namespace Markwardt.ZombieSurvival;

/// <summary>Draws the marks of <see cref="RoofSurfacePlan"/> straight onto a roof, a few pixels at a time, so a whole roof costs no picture of its own.</summary>
internal static class RoofSurfaceArt
{
    /// <summary>Draws marks in their order on a roof of a style.</summary>
    public static void Draw(CanvasItem item, IEnumerable<RoofMark> marks, int style)
    {
        foreach (RoofMark mark in marks)
        {
            Draw(item, mark, style, new SeededRandom(mark.Seed));
        }
    }

    private static void Draw(CanvasItem item, RoofMark mark, int style, SeededRandom random)
    {
        Rect2 r = mark.Rect;
        Color seamDark = style switch { 0 => StreetPalette.Hex(0x24262c), 1 => StreetPalette.Hex(0x4a463f), _ => StreetPalette.Hex(0x5a5a60) };
        Color seamLight = style switch { 0 => StreetPalette.Hex(0x565862), 1 => StreetPalette.Hex(0x8a8478), _ => StreetPalette.Hex(0x9a9a9e) };
        switch (mark.Kind)
        {
            case RoofMarkKind.Shade:
                item.DrawRect(r, Wash(mark.Tone));
                break;
            case RoofMarkKind.Seam:
                for (float x = r.Position.X; x < r.End.X;)
                {
                    float run = MathF.Min(random.Int(22, 60), r.End.X - x);
                    float y = r.Position.Y + random.Int(-1, 2);
                    Dot(item, x, y, run, 1, seamDark);
                    Dot(item, x, y + 1, run, 1, seamLight);
                    x += run;
                }

                for (float x = r.Position.X + 7; x < r.End.X - 2; x += random.Int(12, 19))
                {
                    if (random.Chance(0.75f))
                    {
                        Dot(item, x, r.Position.Y + 4, 2, 1, seamLight.WithAlpha(0.7f));
                        Dot(item, x, r.Position.Y + 5, 2, 1, seamDark);
                    }
                }

                break;
            case RoofMarkKind.EndLap:
                Dot(item, r.Position.X, r.Position.Y + 2, 1, r.Size.Y - 2, seamDark);
                Dot(item, r.Position.X + 1, r.Position.Y + 2, 1, r.Size.Y - 2, seamLight.WithAlpha(0.8f));
                break;
            case RoofMarkKind.Joint:
                Joint(item, r, seamDark, seamLight, random);
                break;
            case RoofMarkKind.Stain:
                // Two or three faint pools run into each other, with grit left along the near edge.
                Color water = new(0.08f, 0.07f, 0.07f, -mark.Tone * 0.55f);
                for (int i = random.Int(2, 4); i > 0; i--)
                {
                    Vector2 size = (r.Size * random.Range(0.45f, 0.75f)).Round();
                    Vector2 at = r.Position + new Vector2(random.Int(0, (int)(r.Size.X - size.X) + 1), random.Int(0, (int)(r.Size.Y - size.Y) + 1));
                    Blob(item, new Rect2(at, size), water, random);
                }

                Speckle(item, new Rect2(r.Position.X, r.End.Y - 5, r.Size.X, 5), (int)(r.Size.X / 4f), new Color(0.08f, 0.07f, 0.06f, -mark.Tone * 2f), random);
                break;
            case RoofMarkKind.Crack:
                Crack(item, r, -mark.Tone, random);
                break;
            case RoofMarkKind.Repair:
                item.DrawRect(r, Wash(style == 1 ? mark.Tone * 0.7f : mark.Tone));
                if (style == 1)
                {
                    // Loose gravel has already crept back over the edges of it.
                    Speckle(item, r.Grow(3f), (int)(r.Size.X * 0.8f), StreetPalette.Hex(0x827b6e), random);
                }
                else
                {
                    Dot(item, r.Position.X, r.Position.Y, r.Size.X, 1, seamLight.WithAlpha(0.75f));
                    Dot(item, r.Position.X, r.End.Y - 1, r.Size.X, 1, seamDark);
                    Dot(item, r.Position.X, r.Position.Y + 1, 1, r.Size.Y - 2, seamLight.WithAlpha(0.5f));
                    Dot(item, r.End.X - 1, r.Position.Y + 1, 1, r.Size.Y - 2, seamDark.WithAlpha(0.8f));
                }

                break;
            case RoofMarkKind.Thin:
                // The covering shows faintly through, more where the pools overlap.
                Color tar = new(0.2f, 0.2f, 0.23f, -mark.Tone * 0.6f);
                for (int i = 0; i < 3; i++)
                {
                    Vector2 size = (r.Size * random.Range(0.5f, 0.8f)).Round();
                    Vector2 at = r.Position + new Vector2(random.Int(0, (int)(r.Size.X - size.X) + 1), random.Int(0, (int)(r.Size.Y - size.Y) + 1));
                    Blob(item, new Rect2(at, size), tar, random);
                }

                Speckle(item, r, (int)(r.Size.X * 0.7f), StreetPalette.Hex(0x827b6e), random);
                break;
            case RoofMarkKind.Heap:
                Blob(item, r, new Color(0.66f, 0.62f, 0.54f, mark.Tone * 0.8f), random);
                Speckle(item, r, (int)(r.Size.X * 1.5f), StreetPalette.Hex(0xa49c8a), random);
                Speckle(item, r, (int)r.Size.X, StreetPalette.Hex(0x55514a), random);
                break;
            case RoofMarkKind.Paver:
                Paver(item, r, mark.Tone, random);
                break;
            case RoofMarkKind.Moss:
                Speckle(item, r, (int)(r.Size.X * 0.9f), new Color(0.26f, 0.35f, 0.19f, 0.85f), random);
                Speckle(item, r, (int)(r.Size.X * 0.35f), new Color(0.42f, 0.53f, 0.27f, 0.9f), random);
                break;
            case RoofMarkKind.CopingJoint:
                Dot(item, r.Position.X, r.Position.Y, 1, r.Size.Y, StreetPalette.Concrete.Dark);
                Dot(item, r.Position.X + 1, r.Position.Y + 1, 1, r.Size.Y - 1, StreetPalette.Concrete.Glint.WithAlpha(0.6f));
                break;
            case RoofMarkKind.CopingBreak:
                for (int row = 0; row < (int)r.Size.Y; row++)
                {
                    float inset = row + random.Int(0, 2);
                    if (r.Size.X - (inset * 2) > 0)
                    {
                        Dot(item, r.Position.X + inset, r.Position.Y + row, r.Size.X - (inset * 2), 1, row == 0 ? StreetPalette.Concrete.Deep : StreetPalette.Concrete.Dark);
                    }
                }

                Dot(item, r.Position.X + 2, r.End.Y - 1, MathF.Max(1, r.Size.X - 7), 1, StreetPalette.Concrete.Glint);
                break;
            case RoofMarkKind.Relaid:
                for (int course = 0; course * 4 < (int)r.Size.Y; course++)
                {
                    for (float x = r.Position.X + ((course % 2) * 4); x < r.End.X; x += 8)
                    {
                        float tone = mark.Tone + random.Range(-0.07f, 0.07f);
                        Dot(item, x, r.Position.Y + (course * 4) + 1, MathF.Min(7, r.End.X - x), 3, Wash(tone));
                        Dot(item, x + 7, r.Position.Y + (course * 4) + 1, x + 7 < r.End.X ? 1 : 0, 3, new Color(0f, 0f, 0f, 0.3f));
                    }
                }

                break;
            case RoofMarkKind.Streak:
                for (float x = r.Position.X; x < r.End.X - 1; x += random.Int(2, 5))
                {
                    float length = random.Int((int)(r.Size.Y / 3), (int)r.Size.Y + 1);
                    Dot(item, x, r.Position.Y, 2, length * 0.6f, new Color(0.05f, 0.04f, 0.04f, -mark.Tone * 1.4f));
                    Dot(item, x, r.Position.Y + MathF.Floor(length * 0.6f), 1, length * 0.4f, new Color(0.05f, 0.04f, 0.04f, -mark.Tone));
                }

                break;
            case RoofMarkKind.Scupper:
                Dot(item, r.Position.X, r.Position.Y, r.Size.X, 6, StreetPalette.Concrete.Mid);
                Dot(item, r.Position.X, r.Position.Y, r.Size.X, 1, StreetPalette.Concrete.Glint);
                Dot(item, r.Position.X + 1, r.Position.Y + 2, r.Size.X - 2, 3, StreetPalette.Hex(0x121218));
                Dot(item, r.Position.X + 2, r.Position.Y + 6, r.Size.X - 4, 2, new Color(0.1f, 0.09f, 0.07f, 0.5f));
                Dot(item, r.Position.X + 3, r.Position.Y + 8, r.Size.X - 6, r.Size.Y - 8, new Color(0.1f, 0.09f, 0.07f, 0.35f));
                break;
        }
    }

    private static Color Wash(float tone)
        => tone < 0f ? new Color(0f, 0f, 0.01f, -tone) : new Color(1f, 0.98f, 0.94f, tone);

    private static void Dot(CanvasItem item, float x, float y, float w, float h, Color color)
    {
        w = MathF.Round(w);
        h = MathF.Round(h);
        if (w > 0f && h > 0f)
        {
            item.DrawRect(new Rect2(MathF.Round(x), MathF.Round(y), w, h), color);
        }
    }

    private static void Joint(CanvasItem item, Rect2 r, Color dark, Color light, SeededRandom random)
    {
        bool along = r.Size.X > r.Size.Y;
        float length = along ? r.Size.X : r.Size.Y;
        for (float at = 0; at < length;)
        {
            float run = MathF.Min(random.Int(14, 46), length - at);
            float shift = random.Chance(0.2f) ? 1 : 0;
            if (along)
            {
                Dot(item, r.Position.X + at, r.Position.Y + shift, run, 1, dark);
                Dot(item, r.Position.X + at, r.Position.Y + shift + 1, run, 1, light.WithAlpha(0.75f));
            }
            else
            {
                Dot(item, r.Position.X + shift, r.Position.Y + at, 1, run, dark);
                Dot(item, r.Position.X + shift + 1, r.Position.Y + at, 1, run, light.WithAlpha(0.75f));
            }

            at += run;
            // Here and there something green has found the joint.
            if (random.Chance(0.06f))
            {
                Vector2 spot = along ? r.Position + new Vector2(at, 0) : r.Position + new Vector2(0, at);
                Dot(item, spot.X - 2, spot.Y, 4, 2, new Color(0.3f, 0.4f, 0.2f, 0.9f));
                Dot(item, spot.X - 1, spot.Y - 1, 2, 1, new Color(0.44f, 0.55f, 0.28f, 0.9f));
            }
        }
    }

    // A ragged patch: rows of two pixels within an ellipse, each with its own ends.
    private static void Blob(CanvasItem item, Rect2 r, Color color, SeededRandom random)
    {
        float cx = r.GetCenter().X;
        float half = r.Size.Y / 2f;
        if (r.Size.X < 4f || half < 2f)
        {
            return;
        }

        for (float y = 0; y < r.Size.Y; y += 2)
        {
            float t = (y + 1 - half) / half;
            float reach = (r.Size.X / 2f) * MathF.Sqrt(MathF.Max(0f, 1f - (t * t)));
            float left = reach - random.Int(0, 5);
            float right = reach - random.Int(0, 5);
            Dot(item, cx - left, r.Position.Y + y, left + right, 2, color);
        }
    }

    private static void Speckle(CanvasItem item, Rect2 r, int count, Color color, SeededRandom random)
    {
        for (int i = 0; i < count; i++)
        {
            // Gathered toward the middle, thinning at the edges.
            float x = r.Position.X + ((random.Float() + random.Float()) / 2f * (r.Size.X - 2));
            float y = r.Position.Y + ((random.Float() + random.Float()) / 2f * (r.Size.Y - 1));
            Dot(item, x, y, random.Int(1, 3), 1, color);
        }
    }

    private static void Crack(CanvasItem item, Rect2 r, float strength, SeededRandom random)
    {
        Color dark = new(0.06f, 0.06f, 0.07f, strength + 0.25f);
        Color light = new(1f, 1f, 1f, 0.12f);
        float y = r.Position.Y + (r.Size.Y / 2f);
        float drift = random.Chance(0.5f) ? 1f : -1f;
        float x = r.Position.X;
        while (x < r.End.X - 3)
        {
            float run = random.Int(2, 5);
            Dot(item, x, y, run, 1, dark);
            Dot(item, x, y + 1, run - 1, 1, light);
            x += run;
            float step = random.Chance(0.7f) ? drift : -drift;
            y = Math.Clamp(y + step, r.Position.Y, r.End.Y - 2);
            if (random.Chance(0.12f))
            {
                // A branch runs off toward the near side.
                float bx = x;
                float by = y;
                for (int i = random.Int(3, 8); i > 0 && by < r.End.Y - 2; i--)
                {
                    by++;
                    bx += random.Int(0, 2);
                    Dot(item, bx, by, 1, 1, dark);
                }
            }
        }
    }

    private static void Paver(CanvasItem item, Rect2 r, float tone, SeededRandom random)
    {
        // Laid flush, so it reads as part of the floor and not as something to pick up.
        Dot(item, r.Position.X, r.Position.Y, r.Size.X, r.Size.Y, StreetPalette.Concrete.Mid.Mixed(StreetPalette.Hex(0x756f66), 0.7f));
        Dot(item, r.Position.X, r.Position.Y, r.Size.X, r.Size.Y, Wash(tone));
        Dot(item, r.Position.X, r.Position.Y, r.Size.X, 1, StreetPalette.Concrete.Glint.WithAlpha(0.3f));
        Dot(item, r.Position.X, r.End.Y - 1, r.Size.X, 1, StreetPalette.Concrete.Deep.WithAlpha(0.7f));
        Dot(item, r.End.X - 1, r.Position.Y + 1, 1, r.Size.Y - 2, StreetPalette.Concrete.Dark.WithAlpha(0.7f));
        if (random.Chance(0.2f))
        {
            Dot(item, r.Position.X + random.Int(4, 9), r.Position.Y + 1, 1, 4, StreetPalette.Concrete.Deep);
            Dot(item, r.Position.X + random.Int(9, 14), r.Position.Y + 5, 1, 5, StreetPalette.Concrete.Deep);
        }
    }
}
