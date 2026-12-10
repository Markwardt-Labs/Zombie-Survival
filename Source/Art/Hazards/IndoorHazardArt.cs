namespace Markwardt.ZombieSurvival;

/// <summary>Paints the indoor hazards: boards gone soft with rot, whole, split and broken through, and a ceiling that sags, gives and lies in a heap on the floor.</summary>
public static class IndoorHazardArt
{
    /// <summary>The width of a picture of the boards.</summary>
    public static readonly int BoardsWidth = 60;

    /// <summary>The height of a picture of the boards; its middle is the middle of the hazard.</summary>
    public static readonly int BoardsHeight = 28;

    /// <summary>The width of a picture of the ceiling.</summary>
    public static readonly int SagWidth = 84;

    /// <summary>The height of a picture of the ceiling; its top row is the top of the room.</summary>
    public static readonly int SagHeight = 60;

    /// <summary>The lowest row of the belly of a sagging ceiling, which dust falls from.</summary>
    public static readonly int BellyBottom = 27;

    private static readonly Dictionary<string, Texture2D> textures = [];

    private static readonly Color wood = StreetPalette.Hex(0x6a4a32);

    private static readonly Color woodDark = StreetPalette.Hex(0x3e2a1e);

    private static readonly Color splinter = StreetPalette.Hex(0xc9a26a);

    private static readonly Color black = StreetPalette.Hex(0x0b0809);

    private static readonly Color plaster = StreetPalette.Hex(0xb4a98f);

    private static readonly Color plasterShade = StreetPalette.Hex(0x786c57);

    private static readonly Color damp = StreetPalette.Hex(0x8a6a3a);

    /// <summary>Returns the picture of the boards at a stage.</summary>
    public static Texture2D Boards(IndoorHazardStage stage, int seed)
        => Cached($"b:{(int)stage}:{seed % 4}", () => PaintBoards(stage, seed % 4));

    /// <summary>Returns the splintered front edge of a hole in the boards, which stands in front of the legs of whoever is in it.</summary>
    public static Texture2D BoardsLip(int seed)
        => Cached($"bl:{seed % 4}", () => PaintBoardsLip(seed % 4));

    /// <summary>Returns the picture of the ceiling: sagging while it holds, or the hole it leaves.</summary>
    public static Texture2D Sag(bool fallen, int seed)
        => Cached($"c:{fallen}:{seed % 4}", () => PaintSag(fallen, seed % 4));

    /// <summary>Returns what lies on the floor under a sagging ceiling: a damp patch and flakes of plaster.</summary>
    public static Texture2D Flakes(int seed)
        => Cached($"f:{seed % 4}", () => PaintFlakes(seed % 4));

    /// <summary>Returns the heap of a fallen ceiling.</summary>
    public static Texture2D Heap(int seed)
        => Cached($"h:{seed % 4}", () => PaintHeap(seed % 4));

    /// <summary>Returns the front of the heap, which covers the shins of whoever it landed on.</summary>
    public static Texture2D HeapFront(int seed)
        => Cached($"hf:{seed % 4}", () => PaintHeapFront(seed % 4));

    /// <summary>Returns the canvas of the boards, for tests and galleries.</summary>
    public static PixelCanvas PaintBoards(IndoorHazardStage stage, int seed)
    {
        PixelCanvas c = new(BoardsWidth, BoardsHeight);
        SeededRandom random = SeededRandom.From(seed, 9932);
        float cx = c.Width / 2f;
        float cy = c.Height / 2f;
        float rx = IndoorHazardRules.FloorHalfWidth + 3f;
        float ry = IndoorHazardRules.FloorHalfDepth + 2f;
        float phaseA = random.Range(0f, MathF.Tau);
        float phaseB = random.Range(0f, MathF.Tau);
        float Edge(int x, int y)
        {
            float dx = (x + 0.5f - cx) / rx;
            float dy = (y + 0.5f - cy) / ry;
            float angle = MathF.Atan2(dy, dx);
            float wobble = 1f + (0.1f * MathF.Sin((angle * 5f) + phaseA)) + (0.07f * MathF.Sin((angle * 11f) + phaseB));
            return MathF.Sqrt((dx * dx) + (dy * dy)) / wobble;
        }

        for (int y = 0; y < c.Height; y++)
        {
            for (int x = 0; x < c.Width; x++)
            {
                float d = Edge(x, y);
                if (d > 1.12f)
                {
                    continue;
                }

                if (d > 1f)
                {
                    // The torn covering curls up round the soft spot, pale where it catches the light.
                    c.Set(x, y, y < cy ? woodDark : splinter.Darkened(0.2f));
                    continue;
                }

                if (stage == IndoorHazardStage.Sprung && d < 0.82f)
                {
                    c.Set(x, y, black);
                    continue;
                }

                // Planks run side to side and dip toward the middle, where the shadow gathers.
                int bow = (int)MathF.Round(MathF.Max(0f, 1f - MathF.Abs((x + 0.5f - cx) / rx)) * 2.4f);
                int row = y - bow + 40;
                float dip = MathF.Max(0f, 1f - d);
                Color plank = (row / 4 % 2 == 0 ? wood : wood.Darkened(0.14f)).Darkened(dip * 0.52f);
                if (row % 4 == 0)
                {
                    plank = black.Mixed(woodDark, 0.4f);
                }
                else if (row % 4 == 1)
                {
                    plank = plank.Lightened(0.14f * (1f - dip));
                }

                if (FigureMath.Hash(seed, x, y) > 0.9f)
                {
                    plank = plank.Mixed(StreetPalette.Hex(0x57683c), 0.55f);
                }

                c.Set(x, y, plank);
            }
        }

        // Nail heads along the joists the boards are nailed to.
        foreach (int nx in (ReadOnlySpan<int>)[(int)cx - 17, (int)cx + 16])
        {
            for (int i = 0; i < 3; i++)
            {
                if (Edge(nx, (int)cy - 5 + (i * 5)) < 0.9f && stage != IndoorHazardStage.Sprung)
                {
                    c.Set(nx, (int)cy - 5 + (i * 5), StreetPalette.Hex(0x9aa0aa));
                }
            }
        }

        int mx = (int)cx + random.Int(-5, 6);
        int my = (int)cy;
        if (stage == IndoorHazardStage.Whole)
        {
            // One board already split along the grain, with a sliver of the dark under it.
            c.Line(mx - 9, my + 1, mx - 2, my - 1, black);
            c.Line(mx - 2, my - 1, mx + 8, my + 2, black);
            c.Line(mx - 1, my, mx + 7, my + 3, black);
            c.Line(mx - 8, my, mx - 3, my - 2, splinter.Darkened(0.1f));
        }
        else if (stage == IndoorHazardStage.Cracked)
        {
            c.Ellipse(mx - 6, my - 3, 13, 7, black);
            c.Line(mx - 20, my + 4, mx - 8, my - 1, black, 2);
            c.Line(mx + 6, my, mx + 14, my - 7, black, 2);
            c.Line(mx + 5, my + 2, mx + 18, my + 5, black);
            c.Line(mx - 4, my - 3, mx - 10, my - 7, black);
            // The broken ends tip down into the gap and show the clean wood.
            c.Line(mx - 8, my - 2, mx - 2, my + 1, splinter, 2);
            c.Line(mx + 7, my - 1, mx + 1, my + 2, splinter, 2);
            c.Set(mx - 2, my + 2, splinter);
            c.Set(mx + 1, my + 3, splinter);
        }
        else
        {
            // Two joists still cross the hole, far down in the dark.
            foreach (int jx in (ReadOnlySpan<int>)[(int)cx - 11, (int)cx + 10])
            {
                c.Rect(jx, (int)cy - 7, 3, 14, woodDark.Darkened(0.2f));
                c.Rect(jx, (int)cy - 7, 1, 14, woodDark.Lightened(0.12f));
            }

            for (int i = 0; i < 11; i++)
            {
                float angle = (i * MathF.Tau / 11f) + random.Range(-0.15f, 0.15f);
                float length = random.Range(0.32f, 0.5f);
                int x0 = (int)(cx + (MathF.Cos(angle) * rx * 0.86f));
                int y0 = (int)(cy + (MathF.Sin(angle) * ry * 0.86f));
                int x1 = (int)(cx + (MathF.Cos(angle + 0.12f) * rx * (0.86f - length)));
                int y1 = (int)(cy + (MathF.Sin(angle + 0.12f) * ry * (0.86f - length)));
                c.Line(x0, y0, x1, y1, i % 3 == 0 ? splinter : wood, i % 2 == 0 ? 2 : 1);
                c.Set(x1, y1, splinter);
            }

            for (int i = 0; i < 7; i++)
            {
                int x = random.Int(2, c.Width - 4);
                int y = random.Chance(0.5f) ? random.Int(0, 4) : random.Int(c.Height - 5, c.Height - 1);
                c.Rect(x, y, random.Int(2, 4), 1, i % 2 == 0 ? splinter : wood);
            }
        }

        return c;
    }

    private static PixelCanvas PaintBoardsLip(int seed)
    {
        PixelCanvas c = new(44, 14);
        SeededRandom random = SeededRandom.From(seed, 9933);
        for (int x = 1; x < 42; x += 5)
        {
            float middle = 1f - (Math.Abs(x - 21) / 21f);
            int height = 4 + (int)(middle * 4f) + random.Int(0, 4);
            int lean = random.Int(-2, 3);
            c.Polygon([new(x, 13), new(x + 5, 13), new(x + 3 + lean, 13 - height)], x % 2 == 0 ? wood : wood.Darkened(0.18f));
            c.Line(x + 3 + lean, 13 - height, x + 4, 12, splinter);
        }

        c.Rect(2, 12, 40, 2, woodDark);
        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }

    /// <summary>Returns the canvas of the ceiling, for tests and galleries.</summary>
    public static PixelCanvas PaintSag(bool fallen, int seed)
    {
        PixelCanvas c = new(SagWidth, SagHeight);
        SeededRandom random = SeededRandom.From(seed, 9934);
        int mid = SagWidth / 2;
        for (int i = 0; i < 46; i++)
        {
            // The brown tide mark the water left round the whole of it.
            float angle = i * MathF.Tau / 46f;
            int x = mid + (int)(MathF.Cos(angle) * (38f + random.Range(-2f, 2f)));
            int y = 3 + (int)(MathF.Abs(MathF.Sin(angle)) * (12f + random.Range(-2f, 3f)));
            c.Rect(x - 1, y, 3, 2, damp.WithAlpha(0.8f));
        }

        if (fallen)
        {
            c.Polygon([new(mid - 33, 0), new(mid + 31, 0), new(mid + 26, 10), new(mid + 29, 17), new(mid + 12, 15), new(mid + 2, 23), new(mid - 14, 17), new(mid - 28, 20), new(mid - 24, 9)], black);
            for (int i = 0; i < 4; i++)
            {
                c.Rect(mid - 24 + (i * 15), 0, 3, 13 - (i % 2 * 3), woodDark);
                c.Rect(mid - 24 + (i * 15), 0, 1, 13 - (i % 2 * 3), wood);
            }

            // Laths hang where they snapped, with crumbs of plaster still on them.
            for (int i = 0; i < 5; i++)
            {
                int x0 = mid - 27 + (i * 13) + random.Int(-3, 4);
                int x1 = x0 + random.Int(-9, 10);
                int y1 = random.Int(24, 46);
                c.Line(x0, 11, x1, y1, wood, 2);
                c.Set(x1, y1 + 1, splinter);
                c.Rect((x0 + x1) / 2 - 1, (11 + y1) / 2, 4, 3, plaster);
                c.Rect((x0 + x1) / 2 - 1, ((11 + y1) / 2) + 2, 4, 1, plasterShade);
            }

            c.Line(mid - 33, 1, mid - 24, 10, plaster, 2);
            c.Line(mid + 31, 1, mid + 27, 11, plasterShade, 2);
            c.Outline(StreetPalette.OutlineWarm);
            return c;
        }

        // A droop of waterlogged plaster still hung from the ceiling at both sides: lit above and dark underneath where it hangs lowest.
        for (int x = mid - 39; x <= mid + 39; x++)
        {
            float t = (x - mid) / 39f;
            float sag = MathF.Max(0f, 1f - (t * t));
            float lump = MathF.Sin((x * 0.31f) + seed) * 1.2f;
            int bottom = (int)MathF.Round(3f + (sag * sag * (BellyBottom - 3 + lump)));
            for (int y = 0; y <= bottom; y++)
            {
                float down = y / (float)bottom;
                // The strip along the top is the ceiling itself, which sets the droop off from a pale wall.
                Color color = y < 3 ? plasterShade.Darkened(y == 2 ? 0.35f : 0.12f) : down > 0.82f ? plasterShade.Darkened(0.28f) : down > 0.6f ? plasterShade : plaster;
                float stain = MathF.Sqrt(((x - mid - 4) * (x - mid - 4) / 300f) + ((y - (BellyBottom * 0.68f)) * (y - (BellyBottom * 0.68f)) / 60f));
                if (y >= 3 && stain < 1f)
                {
                    color = color.Mixed(damp, 0.62f * (1f - (stain * 0.5f)));
                }

                if (FigureMath.Hash(seed, x, y) > 0.93f)
                {
                    color = color.Darkened(0.12f);
                }

                c.Set(x, y, color);
            }
        }

        // Cracks run up from the lowest point.
        int low = BellyBottom - 2;
        c.Line(mid + 3, low, mid - 5, low - 8, black);
        c.Line(mid - 5, low - 8, mid - 8, low - 20, black);
        c.Line(mid - 5, low - 8, mid - 20, low - 14, black);
        c.Line(mid + 3, low, mid + 11, low - 9, black);
        c.Line(mid + 11, low - 9, mid + 22, low - 13, black);
        c.Line(mid + 11, low - 9, mid + 8, low - 21, black);

        // A split along one side shows the laths, one end of which has come loose.
        c.Polygon([new(mid + 17, 5), new(mid + 29, 4), new(mid + 26, 11), new(mid + 16, 12)], black);
        c.Line(mid + 17, 7, mid + 27, 6, wood);
        c.Line(mid + 17, 10, mid + 26, 9, wood);
        c.Line(mid + 23, 10, mid + 27, 18 + random.Int(0, 4), wood, 2);
        c.Rect(mid + 2, low + 2, 2, 3, StreetPalette.Hex(0x9ad0e8));
        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }

    private static PixelCanvas PaintFlakes(int seed)
    {
        PixelCanvas c = new(72, 32);
        SeededRandom random = SeededRandom.From(seed, 9935);
        float cx = c.Width / 2f;
        float cy = c.Height / 2f;
        for (int y = 0; y < c.Height; y++)
        {
            for (int x = 0; x < c.Width; x++)
            {
                float dx = (x + 0.5f - cx) / (IndoorHazardRules.CeilingHalfWidth * 0.8f);
                float dy = (y + 0.5f - cy) / (IndoorHazardRules.CeilingHalfDepth * 0.72f);
                float d = (dx * dx) + (dy * dy);
                if (d <= 1f)
                {
                    c.Set(x, y, new Color(0.14f, 0.1f, 0.06f, d > 0.7f ? 0.28f : 0.46f));
                }
            }
        }

        // Flakes of paint and plaster ring the whole of what would be buried.
        for (int i = 0; i < 46; i++)
        {
            float angle = random.Range(0f, MathF.Tau);
            float reach = random.Range(0.25f, 1.05f);
            int x = (int)(cx + (MathF.Cos(angle) * IndoorHazardRules.CeilingHalfWidth * reach));
            int y = (int)(cy + (MathF.Sin(angle) * IndoorHazardRules.CeilingHalfDepth * reach));
            int w = random.Int(1, 4);
            c.Rect(x, y, w, 1, i % 3 == 0 ? plasterShade : plaster);
            if (w > 2)
            {
                c.Rect(x, y + 1, w - 1, 1, plasterShade.Darkened(0.3f));
            }
        }

        return c;
    }

    private static PixelCanvas PaintHeap(int seed)
    {
        PixelCanvas c = new(76, 38);
        SeededRandom random = SeededRandom.From(seed, 9936);
        float cx = c.Width / 2f;
        c.Ellipse(4, 14, 68, 22, new Color(0.62f, 0.58f, 0.5f, 0.55f));
        for (int i = 0; i < 30; i++)
        {
            float spread = random.Range(-1f, 1f);
            int x = (int)(cx + (spread * 28f));
            int y = 24 + random.Int(-7, 8) - (int)((1f - Math.Abs(spread)) * 6f);
            int w = random.Int(5, 13);
            int h = random.Int(3, 7);
            c.Polygon([new(x - (w / 2), y + (h / 2)), new(x - (w / 3), y - (h / 2)), new(x + (w / 3), y - (h / 2) - random.Int(0, 3)), new(x + (w / 2), y + (h / 3))], i % 3 == 0 ? plasterShade : i % 7 == 0 ? plaster.Mixed(damp, 0.5f) : plaster);
            c.Line(x - (w / 3), y - (h / 2), x + (w / 3), y - (h / 2), plaster.Lightened(0.2f));
        }

        for (int i = 0; i < 6; i++)
        {
            int x0 = random.Int(6, 62);
            int y0 = random.Int(10, 28);
            c.Line(x0, y0, x0 + random.Int(-14, 15), y0 + random.Int(-8, 9), i % 2 == 0 ? wood : woodDark, 2);
        }

        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }

    private static PixelCanvas PaintHeapFront(int seed)
    {
        PixelCanvas c = new(46, 14);
        SeededRandom random = SeededRandom.From(seed, 9937);
        for (int i = 0; i < 9; i++)
        {
            int x = 4 + (i * 4) + random.Int(-2, 3);
            float middle = 1f - (Math.Abs(x - 23) / 23f);
            int h = 3 + (int)(middle * 5f) + random.Int(0, 3);
            c.Polygon([new(x - 4, 13), new(x - 2, 13 - h), new(x + 3, 13 - h + 2), new(x + 5, 13)], i % 2 == 0 ? plaster : plasterShade);
            c.Line(x - 2, 13 - h, x + 3, 13 - h + 2, plaster.Lightened(0.2f));
        }

        c.Line(6, 12, 30, 4, wood, 2);
        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }

    private static Texture2D Cached(string key, Func<PixelCanvas> paint)
    {
        if (!textures.TryGetValue(key, out Texture2D? texture))
        {
            texture = paint().ToTexture();
            textures[key] = texture;
        }

        return texture;
    }
}
