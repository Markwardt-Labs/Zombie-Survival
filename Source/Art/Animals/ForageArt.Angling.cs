namespace Markwardt.ZombieSurvival;

public static partial class ForageArt
{
    /// <summary>The width of the catch board.</summary>
    public static readonly int BoardWidth = 108;

    /// <summary>The height of the catch board.</summary>
    public static readonly int BoardHeight = 42;

    private static readonly Dictionary<string, Texture2D> boards = [];

    /// <summary>Returns the pool a burst water main left in a street: broken paving round murky water and the pipe still running into it; its foot is the bottom middle.</summary>
    public static Texture2D Flood(int variant)
        => Cached($"flood{variant % 2}", () => PaintFlood(variant % 2));

    /// <summary>Returns the dark shape of a hooked catch under the water, in three sizes.</summary>
    public static Texture2D Shadow(int size)
        => Cached($"shadow{Math.Clamp(size, 0, 2)}", () => PaintShadow(Math.Clamp(size, 0, 2)));

    /// <summary>Returns the groundbait floating on the water.</summary>
    public static Texture2D Chum(string item)
        => Cached($"chum{item}", () => PaintChum(item));

    /// <summary>Returns the catch board with the heaviest fish of each kind mounted on it and a chalk outline for each not landed yet; its foot is the bottom middle.</summary>
    public static Texture2D CatchBoard(IReadOnlyDictionary<CatchLook, CatchRecord> records)
    {
        string key = string.Join(",", AnglingRules.Species.Select(look => records.TryGetValue(look, out CatchRecord? r) ? r.Grams : -1));
        if (!boards.TryGetValue(key, out Texture2D? texture))
        {
            // A new record paints a new board, and the older pictures are of no more use.
            if (boards.Count > 8)
            {
                boards.Clear();
            }

            texture = PaintBoard(records).ToTexture();
            boards[key] = texture;
        }

        return texture;
    }

    /// <summary>Returns the length in pixels a mounted fish of a weight is painted.</summary>
    public static int MountedLength(CatchLook look, int grams)
    {
        (int min, int max) = AnglingRules.GramsOf(look);
        float size = max > min ? Math.Clamp((grams - min) / (float)(max - min), 0f, 1f) : 0f;
        return look == CatchLook.Crayfish ? 7 + (int)MathF.Round(size * 5f) : 11 + (int)MathF.Round(size * 10f);
    }

    private static PixelCanvas PaintFlood(int variant)
    {
        PixelCanvas c = new(PondWidth, PondHeight);
        Color asphalt = StreetPalette.Hex(0x3c3c44);
        Color broken = StreetPalette.Hex(0x6a686a);
        Color earth = StreetPalette.Hex(0x5a4430);
        Color deep = StreetPalette.Hex(0x2c3c3a);
        Color mid = StreetPalette.Hex(0x4a6660);
        Color light = StreetPalette.Hex(0x8aa8a0);
        Color foam = StreetPalette.Hex(0xe4f0f0);

        // The hole in the road: a ragged lip of paving over wet earth.
        c.Ellipse(1, 4, 82, 25, new Color(0f, 0f, 0f, 0.25f));
        c.Ellipse(3, 4, 78, 23, earth);
        c.Ellipse(6, 6, 72, 20, deep);
        c.Ellipse(8, 8, 68, 15, mid);
        c.Ellipse(14, 9, 46, 8, light.WithAlpha(0.45f));
        for (int i = 0; i < 15; i++)
        {
            float angle = (i + (variant * 0.5f)) / 15f * MathF.Tau;
            int x = 42 + (int)(MathF.Cos(angle) * 37f);
            int y = 15 + (int)(MathF.Sin(angle) * 11f);
            int w = 6 + ((i + variant) % 3 * 2);
            c.Polygon([new Vector2I(x - (w / 2), y), new Vector2I(x - 1, y - 3), new Vector2I(x + (w / 2), y - 1), new Vector2I(x + 1, y + 2)], i % 2 == 0 ? asphalt : broken);
            c.Line(x - (w / 2) + 1, y - 1, x + 1, y - 3, broken.Lightened(0.2f));
        }

        // The main that burst, standing broken out of the pool and still throwing water.
        int pipe = variant == 0 ? 12 : 64;
        Color iron = StreetPalette.Hex(0x8a5434);
        c.Rect(pipe, 0, 7, 12, StreetPalette.Outline);
        c.Rect(pipe + 1, 1, 5, 10, iron);
        c.Rect(pipe + 1, 1, 2, 10, iron.Lightened(0.28f));
        c.Rect(pipe - 1, 3, 9, 3, StreetPalette.Hex(0x4c3020));
        int mouth = variant == 0 ? pipe + 6 : pipe;
        int way = variant == 0 ? 1 : -1;
        for (int jet = 0; jet < 3; jet++)
        {
            int reach = 9 + (jet * 4);
            c.Line(mouth, 1 + jet, mouth + (way * (reach / 2)), jet, foam);
            c.Line(mouth + (way * (reach / 2)), jet, mouth + (way * reach), 12 + (jet * 2), jet == 1 ? foam : light);
            c.Rect(mouth + (way * reach) - 2, 13 + (jet * 2), 5, 1, foam);
        }

        c.Rect(pipe - 2, 11, 11, 1, foam);

        // Things the water has carried in.
        c.Line(30, 14, 40, 14, light);
        c.Line(52, 17, 58, 17, light);
        c.Rect(48 - (variant * 24), 11, 7, 3, StreetPalette.Hex(0x8a6a42));
        c.Set(22 + (variant * 30), 18, StreetPalette.Hex(0xd8d4c0));
        c.Rect(23 + (variant * 30), 18, 3, 1, StreetPalette.Hex(0xd8d4c0));
        return c;
    }

    private static PixelCanvas PaintShadow(int size)
    {
        int length = 12 + (size * 5);
        int depth = 4 + (size * 2);
        PixelCanvas c = new(length + 6, depth + 1);
        Color dark = new(0.04f, 0.1f, 0.14f, 0.75f);
        c.Ellipse(0, 0, length, depth, dark);
        c.Polygon([new Vector2I(length - 2, depth / 2), new Vector2I(length + 4, 0), new Vector2I(length + 3, depth / 2), new Vector2I(length + 4, depth)], dark);
        return c;
    }

    private static PixelCanvas PaintChum(string item)
    {
        PixelCanvas c = new(30, 9);
        Color bit = StreetPalette.Hex(item switch { "sweetcorn" => 0xf0d048, "berries" => 0xc0304a, _ => 0xd89890 });
        foreach ((int x, int y) in new[] { (3, 4), (7, 2), (10, 6), (14, 3), (17, 5), (21, 2), (24, 6), (27, 4), (12, 1), (19, 7) })
        {
            c.Rect(x, y, 2, 1, bit);
            c.Set(x, y, bit.Lightened(0.35f));
            c.Set(x, y + 1, new Color(0.85f, 0.95f, 1f, 0.35f));
        }

        return c;
    }

    private static PixelCanvas PaintBoard(IReadOnlyDictionary<CatchLook, CatchRecord> records)
    {
        PixelCanvas c = new(BoardWidth, BoardHeight);
        Color frame = StreetPalette.Hex(0x4a2e1a);
        Color plank = StreetPalette.Hex(0x8a6038);
        Color chalk = new(0.92f, 0.9f, 0.82f, 0.3f);
        Color nail = StreetPalette.Hex(0xc0c4cc);
        c.Rect(0, 0, BoardWidth, BoardHeight, StreetPalette.Outline);
        c.Rect(1, 1, BoardWidth - 2, BoardHeight - 2, frame);
        c.Rect(3, 3, BoardWidth - 6, BoardHeight - 6, plank);
        for (int y = 12; y < BoardHeight - 4; y += 10)
        {
            c.Rect(3, y, BoardWidth - 6, 1, plank.Darkened(0.25f));
        }

        for (int i = 0; i < AnglingRules.Species.Count; i++)
        {
            CatchLook look = AnglingRules.Species[i];
            int column = i % 4;
            int row = i / 4;
            int cx = 16 + (column * 25) + (row * 12);
            int cy = 11 + (row * 19);
            if (!records.TryGetValue(look, out CatchRecord? record))
            {
                c.Line(cx - 7, cy, cx - 3, cy - 3, chalk);
                c.Line(cx - 3, cy - 3, cx + 4, cy - 2, chalk);
                c.Line(cx + 4, cy - 2, cx + 8, cy + 2, chalk);
                c.Line(cx + 8, cy + 2, cx + 8, cy - 3, chalk);
                c.Line(cx + 4, cy + 2, cx - 3, cy + 3, chalk);
                c.Line(cx - 3, cy + 3, cx - 7, cy, chalk);
                c.Set(cx, cy - 6, nail);
                continue;
            }

            MountFish(c, look, cx, cy, MountedLength(look, record.Grams));

            // A brass tag under it, with a bright one for a big fish.
            bool big = record.Grams >= AnglingRules.Grams(look, AnglingRules.BigSize);
            c.Rect(cx - 4, cy + 6, 9, 3, StreetPalette.Hex(big ? 0xf0cc50 : 0x9a8050));
            c.Rect(cx - 2, cy + 7, 5, 1, frame);
            c.Set(cx, cy - 6, nail);
        }

        // A rod laid across the last empty corner.
        c.Line(88, 37, 102, 22, StreetPalette.Hex(0x3a2414), 1);
        c.Line(102, 22, 101, 31, new Color(0.85f, 0.88f, 0.9f, 0.8f));
        c.Rect(87, 35, 3, 3, StreetPalette.Hex(0x30343c));
        return c;
    }

    // One fish mounted head to the left, in the colors of its kind.
    private static void MountFish(PixelCanvas c, CatchLook look, int cx, int cy, int length)
    {
        int left = cx - (length / 2);
        if (look == CatchLook.Crayfish)
        {
            Color shell = StreetPalette.Hex(0xc04e2c);
            c.Ellipse(left + 2, cy - 2, length - 3, 5, shell);
            c.Ellipse(left - 2, cy - 5, 4, 3, shell.Lightened(0.15f));
            c.Ellipse(left - 2, cy + 2, 4, 3, shell.Lightened(0.15f));
            c.Rect(left + length - 1, cy - 2, 2, 5, shell.Darkened(0.2f));
            c.Set(left + 3, cy - 1, StreetPalette.Outline);
            return;
        }

        (int back, int belly, int depth) = look switch
        {
            CatchLook.Perch => (0x7ca04c, 0xd8d890, 7),
            CatchLook.Carp => (0xb08a3c, 0xf0d890, 9),
            CatchLook.Trout => (0x6a8a9a, 0xf0f0e8, 6),
            CatchLook.Catfish => (0x3a3438, 0xa89c90, 8),
            CatchLook.Pike => (0x3e6030, 0xd0dca8, 6),
            _ => (0x4a5a34, 0xc8c070, 3),
        };
        Color body = StreetPalette.Hex(back);
        Color under = StreetPalette.Hex(belly);
        for (int i = 0; i < length; i++)
        {
            float t = (i + 0.5f) / length;
            int half = look == CatchLook.Eel ? 1 : Math.Max(1, (int)MathF.Round(MathF.Sin(MathF.PI * (0.1f + (t * 0.82f))) * depth / 2f));
            int middle = look == CatchLook.Eel ? cy + (int)MathF.Round(MathF.Sin(t * MathF.Tau * 1.3f) * 2f) : cy;
            c.Rect(left + i, middle - half - 1, 1, 1, StreetPalette.Outline);
            c.Rect(left + i, middle - half, 1, half, body);
            c.Rect(left + i, middle, 1, half, under);
            c.Rect(left + i, middle + half, 1, 1, StreetPalette.Outline);
            if ((look == CatchLook.Perch && i % 4 == 2) || (look == CatchLook.Pike && i % 3 == 1))
            {
                c.Rect(left + i, middle - half, 1, half, look == CatchLook.Perch ? body.Darkened(0.4f) : under);
            }
        }

        c.Polygon([new Vector2I(left + length - 1, cy), new Vector2I(left + length + 3, cy - 3), new Vector2I(left + length + 2, cy), new Vector2I(left + length + 3, cy + 3)], body.Darkened(0.2f));
        c.Set(left + 1, cy - 1, StreetPalette.Hex(0xf6f6f2));
        c.Set(left + 2, cy - 1, StreetPalette.Outline);
        if (look == CatchLook.Catfish)
        {
            c.Line(left, cy + 1, left - 3, cy + 4, body);
            c.Line(left, cy, left - 3, cy - 2, body);
        }
    }
}
