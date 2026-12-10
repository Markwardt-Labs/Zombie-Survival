namespace Markwardt.ZombieSurvival;

/// <summary>Paints the fittings fixed to back walls and the damage done to those walls, and keeps one picture of each kind and look.</summary>
public static partial class FittingArt
{
    private static readonly Dictionary<(RoomFittingKind Kind, int Look), Texture2D> textures = [];

    private static readonly int[] frameColors = [0x6a4a30, 0x3e3a42, 0x8a7a56];

    private static readonly int[] cloths = [0x7a4a40, 0x4a5a76, 0x5a6a48, 0x8a7a56, 0x6a4a66];

    /// <summary>Returns the picture of a fitting.</summary>
    public static Texture2D Get(RoomFittingKind kind, int look)
    {
        if (!textures.TryGetValue((kind, look), out Texture2D? texture))
        {
            PixelCanvas canvas = Paint(kind, look);
            texture = canvas.ToTexture();
            canvas.Image.Dispose();
            textures[(kind, look)] = texture;
        }

        return texture;
    }

    /// <summary>Paints a fitting at exactly its planned size.</summary>
    public static PixelCanvas Paint(RoomFittingKind kind, int look)
    {
        (int width, int height, int _) = RoomFittings.Size(kind);
        PixelCanvas c = new(width, height);
        using RandomNumberGenerator r = InteriorPalette.Random(((int)kind * 31) + look, 41);
        if (RoomFittings.IsDamage(kind))
        {
            PaintDamage(c, kind, r);

            // Mirrored and flipped looks keep two patches from reading as the same stamp.
            if (look == 1)
            {
                c.Image.FlipX();
            }
            else if (look == 2 && kind != RoomFittingKind.Leak)
            {
                c.Image.FlipX();
                c.Image.FlipY();
            }
        }
        else
        {
            PaintFitting(c, kind, look, r);
        }

        return c;
    }

    private static InteriorMat Mat(int hex)
        => InteriorMat.Hex(hex);

    private static Color Hex(int hex)
        => InteriorPalette.Hex(hex);

    // A framed sheet: a wooden or metal frame round a paper ground.
    private static void Framed(PixelCanvas c, int x, int y, int w, int h, int frame, int ground)
    {
        c.Part(x, y, w, h, Mat(frame));
        c.Rect(x + 2, y + 2, w - 4, h - 4, Hex(ground));
    }

    private static void PaintFitting(PixelCanvas c, RoomFittingKind kind, int look, RandomNumberGenerator r)
    {
        int w = c.Width;
        int h = c.Height;
        InteriorMat wood = Mat(look == 1 ? 0x5a4030 : look == 2 ? 0x9a7a56 : 0x7a5a3c);
        InteriorMat steel = Mat(0x8a8e94);
        InteriorMat dark = Mat(0x3e3a42);
        InteriorMat cloth = Mat(cloths[(look + (int)kind) % cloths.Length]);
        int frame = frameColors[look];
        switch (kind)
        {
            case RoomFittingKind.Photos:
                Photo(c, 0, 2, 12, 14, frame, r);
                Photo(c, 14, 0, 15, 11, frameColors[(look + 1) % 3], r);
                Photo(c, 4 + (look * 3), 17, 9, 7, frame, r);
                Photo(c, 18, 13, 10, 10, frameColors[(look + 2) % 3], r);
                break;
            case RoomFittingKind.CoatHooks:
                c.Part(0, 0, w, 5, wood);
                for (int i = 0; i < 4; i++)
                {
                    c.Rect(3 + (i * 8), 4, 2, 3, steel.Dark);
                }

                Coat(c, 2 + (look * 7), 6, cloth);
                c.Part(w - 9, 6, 6, 10, Mat(cloths[(look + 2) % cloths.Length]));
                break;
            case RoomFittingKind.KnickShelf:
                c.Part(0, h - 4, w, 4, wood);
                c.Rect(3, h - 1, 2, 1, wood.Deep);
                c.Part(2, h - 12, 5, 8, Mat(0x6a8a9a));
                c.Part(9, h - 10, 8, 6, Mat(frame));
                c.Rect(11, h - 8, 4, 2, Hex(0xc8b89a));
                c.Part(20, h - 9, 3, 5, Mat(0x8a5a44));
                c.Rect(24, h - 14, 4, 10, Mat(cloths[look]).Mid);
                c.Rect(27, h - 12, 2, 8, Mat(cloths[look + 1]).Dark);
                break;
            case RoomFittingKind.Mirror:
                c.Part(0, 0, w, h, wood);
                c.Rect(2, 2, w - 4, h - 4, Hex(0x8aa0ac));
                c.Rect(2, 2, w - 4, 6, Hex(0x9ab4be));
                c.Line(4, h - 8, w - 6, 5, Hex(0xcfdde2));
                if (look == 2)
                {
                    c.Line(3, 8, w - 4, h - 6, Hex(0x3e464c));
                    c.Line(9, 13, 4, h - 4, Hex(0x3e464c));
                }

                break;
            case RoomFittingKind.Radiator:
                if (look == 1)
                {
                    // A flat panel with a sock and a cloth drying on it.
                    c.Part(0, 2, w, h - 5, Mat(0xd0ccc0));
                    c.Rect(2, 5, w - 4, 1, steel.Mid);
                    c.Rect(4, 0, 9, 9, cloth.Mid);
                    c.Rect(4, 0, 9, 2, cloth.Light);
                    c.Rect(19, 1, 3, 8, Hex(0x8a8a90));
                    c.Rect(19, 7, 6, 2, Hex(0x8a8a90));
                    c.Rect(3, h - 3, 2, 3, steel.Deep);
                    c.Rect(w - 5, h - 3, 2, 3, steel.Deep);
                }
                else if (look == 2)
                {
                    // Old cast iron: fat rounded columns, a valve and a pipe, rust weeping.
                    InteriorMat cast = Mat(0x7a746a);
                    for (int x = 1; x + 5 <= w - 3; x += 6)
                    {
                        c.Round(x, 0, 5, h - 3, cast);
                    }

                    c.Rect(1, 4, w - 4, 1, cast.Dark);
                    c.Rect(w - 3, h - 7, 3, 2, Hex(0xa8703a));
                    c.Rect(w - 2, h - 5, 1, 5, cast.Mid);
                    c.Rect(8, h - 8, 1, 5, Hex(0x8a5030));
                    c.Rect(3, h - 3, 2, 3, cast.Deep);
                    c.Rect(w - 8, h - 3, 2, 3, cast.Deep);
                }
                else
                {
                    InteriorMat iron = Mat(0xb4b0a4);
                    for (int x = 1; x + 3 <= w - 1; x += 4)
                    {
                        c.Part(x, 0, 4, h - 3, iron);
                    }

                    c.Rect(0, 3, w, 2, iron.Dark);
                    c.Rect(0, h - 7, w, 2, iron.Dark);
                    c.Rect(3, h - 3, 2, 3, iron.Deep);
                    c.Rect(w - 5, h - 3, 2, 3, iron.Deep);
                }

                break;
            case RoomFittingKind.UtensilRail:
                c.Rect(0, 1, w, 2, steel.Dark);
                c.Rect(0, 1, w, 1, steel.Light);
                c.Ellipse(2, 5, 10, 10, dark.Mid);
                c.Rect(6, 2, 2, 4, dark.Dark);
                c.Rect(15, 3, 1, 10, steel.Mid);
                c.Ellipse(13, 12, 5, 4, steel.Mid);
                c.Rect(21, 3, 1, 12, steel.Mid);
                c.Rect(20, 13, 3, 5, steel.Light);
                c.Part(25, 6, 7, 9, Mat(0xa0603a));
                c.Rect(28, 2, 1, 4, dark.Dark);
                break;
            case RoomFittingKind.SpiceShelf:
                c.Part(0, 7, w, 3, wood);
                c.Part(0, h - 3, w, 3, wood);
                for (int x = 1; x + 4 <= w; x += 5)
                {
                    if (r.Randf() > 0.2f)
                    {
                        c.Part(x, 1, 4, 6, Mat(cloths[r.RandiRange(0, 4)]));
                    }

                    if (r.Randf() > 0.3f)
                    {
                        c.Part(x, 10, 4, 5, Mat(cloths[r.RandiRange(0, 4)]));
                    }
                }

                break;
            case RoomFittingKind.TowelRail:
                c.Rect(0, 1, w, 2, steel.Mid);
                c.Rect(0, 1, 2, 4, steel.Dark);
                c.Rect(w - 2, 1, 2, 4, steel.Dark);
                Towel(c, 3, 2, 8, h - 4, look == 1 ? 0xc8c4b8 : 0x8aa4b0);
                Towel(c, 13, 2, 8, h - 9, look == 2 ? 0xb07a6a : 0xc0b89a);
                break;
            case RoomFittingKind.PipeValve:
                InteriorMat pipe = Mat(look == 0 ? 0x8a8a84 : look == 1 ? 0x7a6a50 : 0x6a7a72);
                c.Part(2, 0, 5, h, pipe);
                c.Part(11, 0, 4, h, pipe);
                for (int y = 8; y + 13 < h; y += 26)
                {
                    c.Part(1, y, 7, 4, steel);
                    c.Part(10, y + 9, 6, 4, steel);
                }

                c.Ellipse(8, 40, 10, 10, Hex(0x9a3a30));
                c.Ellipse(11, 43, 4, 4, Hex(0x5a2a24));
                c.Rect(6, 44, 4, 2, steel.Dark);
                c.Speckle(2, h - 20, 5, 18, Hex(0x7a4a30), look + 3, 0.3f, 0.4f);
                break;
            case RoomFittingKind.EyeChart:
                Framed(c, 0, 0, w, h, 0xb4aa94, 0xe2ddcc);
                int row = 3;
                for (int size = 5; size >= 2; size--)
                {
                    int count = 7 - size;
                    for (int i = 0; i < count; i++)
                    {
                        c.Rect((w / 2) - ((count * (size + 1)) / 2) + (i * (size + 1)), row, Math.Max(1, size - 1), size, Hex(0x26242a));
                    }

                    row += size + 3;
                }

                c.Rect(3, h - 4, w - 6, 1, Hex(0x9a3a30));
                break;
            case RoomFittingKind.Dispenser:
                if (look == 1)
                {
                    // Paper towels, one sheet hanging out.
                    c.Part(0, 0, w, 10, steel);
                    c.Rect(2, 2, w - 4, 2, dark.Dark);
                    c.Rect(2, 9, w - 4, 6, Hex(0xe4e0d4));
                    c.Rect(2, 14, 3, 2, Hex(0xc8c4b8));
                }
                else if (look == 2)
                {
                    // A pump bottle in a wire bracket.
                    c.Part(2, 5, 6, 9, Mat(0x5a9a6a));
                    c.Rect(4, 2, 2, 3, dark.Mid);
                    c.Rect(4, 1, 4, 2, Hex(0xd8d8d0));
                    c.Rect(3, 8, 4, 3, Hex(0xe0dccc));
                    c.Rect(1, 12, 8, 1, steel.Light);
                    c.Rect(1, 6, 1, 7, steel.Mid);
                    c.Rect(8, 6, 1, 7, steel.Dark);
                }
                else
                {
                    c.Part(0, 0, w, 11, Mat(0xd0cec4));
                    c.Rect(2, 3, w - 4, 4, Hex(0x6aa0b0));
                    c.Rect(3, 11, 4, 2, dark.Mid);
                    c.Rect(4, 14, 1, 2, Hex(0x9ac0cc));
                }

                break;
            case RoomFittingKind.Lightbox:
                c.Part(0, 0, w, h, steel);
                c.Rect(2, 2, w - 4, h - 4, Hex(0xb8c4c0));
                c.Rect(4, 3, w - 8, h - 6, Hex(0x23282c));
                Color bone = Hex(0xaab6b4);
                if (look == 1)
                {
                    c.Line(9, h - 5, w - 10, 5, bone, 2);
                    c.Line(12, h - 4, w - 7, 8, bone);
                }
                else
                {
                    c.Rect(w / 2, 4, 2, h - 8, bone);
                    for (int y = 6; y < h - 6; y += 3)
                    {
                        c.Line(w / 2, y, (w / 2) - 7, y + 2, bone);
                        c.Line((w / 2) + 1, y, (w / 2) + 8, y + 2, bone);
                    }
                }

                break;
            case RoomFittingKind.GreenCross:
                c.Part(0, 0, w, h, Mat(0xd0cec4));
                c.Rect(6, 3, 6, 12, Hex(0x3a8a52));
                c.Rect(3, 6, 12, 6, Hex(0x3a8a52));
                break;
            case RoomFittingKind.ChildDrawings:
                for (int i = 0; i < 3; i++)
                {
                    int x = (i * 14);
                    int y = (i + look) % 2 == 0 ? 1 : 6;
                    c.Part(x, y, 12, 16, Mat(0xe0dac6));
                    c.Rect(x + 5, y, 2, 2, Hex(0x9a3a30));
                    Doodle(c, x + 2, y + 4, (i + look) % 3);
                }

                break;
            case RoomFittingKind.ClassPegs:
                c.Part(0, 0, w, 4, wood);
                for (int i = 0; i < 5; i++)
                {
                    int x = 3 + (i * 9);
                    c.Rect(x, 3, 2, 3, steel.Dark);
                    if ((i + look) % 3 != 0)
                    {
                        c.Part(x - 2, 5, 7, 12 + ((i * 3) % 5), Mat(cloths[(i + look) % cloths.Length]));
                    }
                }

                break;
            case RoomFittingKind.LetterStrip:
                c.Part(0, 0, w, h, Mat(0xd8d2be));
                for (int i = 0; i < 9; i++)
                {
                    Color ink = Mat(cloths[(i + look) % cloths.Length]).Dark;
                    int x = 2 + (i * 6);
                    c.Rect(x, 3, 3, 1, ink);
                    c.Rect(x + ((i + look) % 2 * 2), 3, 1, 6, ink);
                    c.Rect(x, 6 + (i % 3 == 0 ? 2 : 0), 3, 1, ink);
                }

                break;
            case RoomFittingKind.WantedBoard:
                Framed(c, 0, 0, w, h, 0x5a4030, 0x9a7a52);
                for (int i = 0; i < 6; i++)
                {
                    int x = 3 + ((i % 3) * 11);
                    int y = 3 + ((i / 3) * 12) + r.RandiRange(0, 1);
                    c.Rect(x, y, 9, 11, Hex(i == look ? 0xe0d4b0 : 0xd0cab8));
                    c.Ellipse(x + 2, y + 2, 5, 5, Hex(0x6a584a));
                    c.Rect(x + 1, y + 7, 7, 2, Hex(0x4a423c));
                    c.Set(x + 4, y, Hex(0x9a3a30));
                    if (i == (look * 2) % 6)
                    {
                        c.Line(x, y, x + 8, y + 10, Hex(0x8a2a24));
                    }
                }

                break;
            case RoomFittingKind.KeyCabinet:
                c.Part(0, 0, w, h, steel);
                c.Rect(2, 2, w - 4, h - 4, dark.Dark);
                for (int y = 4; y < h - 5; y += 6)
                {
                    for (int x = 4; x < w - 3; x += 4)
                    {
                        c.Set(x, y, steel.Light);
                        if (r.Randf() < 0.6f)
                        {
                            c.Rect(x, y + 1, 1, 3, Hex(0xb89a4a));
                        }
                    }
                }

                break;
            case RoomFittingKind.HeightChart:
                c.Part(0, 0, w, h, Mat(0xc8c2b0));
                for (int y = 3; y < h - 2; y += 4)
                {
                    c.Rect(1, y, y % 12 == 3 ? w - 2 : 6, 1, Hex(0x3e3a42));
                }

                break;
            case RoomFittingKind.Tallies:
                Color chalk = Hex(0xd8d4c8) with { A = 0.8f };
                for (int group = 0; group < 6 - look; group++)
                {
                    int x = 1 + ((group % 3) * 9);
                    int y = (group / 3) * 10;
                    for (int i = 0; i < 4; i++)
                    {
                        c.Rect(x + (i * 2), y + r.RandiRange(0, 1), 1, 7, chalk);
                    }

                    c.Line(x - 1, y + 5, x + 8, y + 1, chalk);
                }

                break;
            case RoomFittingKind.ClockRow:
                for (int i = 0; i < 3; i++)
                {
                    int x = i * 17;
                    c.Ellipse(x, 0, 13, 13, wood.Deep);
                    c.Ellipse(x + 1, 1, 11, 11, Hex(0xdcd6c2));
                    c.Line(x + 6, 6, x + 6 + ((i + look) % 3) - 1, 2, Hex(0x26242a));
                    c.Line(x + 6, 6, x + 9 - (i * 2), 6 + i, Hex(0x26242a));
                    c.Rect(x + 3, 14, 7, 2, Hex(0xb89a4a));
                }

                break;
            case RoomFittingKind.Corkboard:
                Framed(c, 0, 0, w, h, frame, 0xa07a4e);
                for (int i = 0; i < 6; i++)
                {
                    int x = r.RandiRange(3, w - 11);
                    int y = r.RandiRange(3, h - 10);
                    c.Rect(x, y, 8, 7, Hex(i % 3 == 0 ? 0xd8c86a : i % 3 == 1 ? 0xd8d4c4 : 0x9ab4c4));
                    c.Rect(x + 1, y + 3, 6, 1, Hex(0x6a6660));
                    c.Set(x + 4, y, Hex(0x9a3a30));
                }

                break;
            case RoomFittingKind.Whiteboard:
                Framed(c, 0, 0, w, h - 3, 0x8a8e94, 0xd8dcd8);
                c.Rect(4, h - 4, w - 8, 3, steel.Mid);
                c.Rect(10, h - 5, 4, 1, Hex(0x3a6a9a));
                Color marker = Hex(look == 0 ? 0x3a6a9a : look == 1 ? 0x9a3a30 : 0x3a7a52);
                int last = h - 10;
                for (int x = 5; x < w - 8; x += 7)
                {
                    int next = Math.Clamp(last + r.RandiRange(-7, 4), 5, h - 10);
                    c.Line(x, last, x + 7, next, marker);
                    last = next;
                }

                c.Rect(5, 5, 14, 1, Hex(0x26242a));
                c.Rect(5, 8, 10, 1, Hex(0x26242a));
                break;
            case RoomFittingKind.PipeRun:
                InteriorMat run = Mat(look == 0 ? 0x7a7a76 : look == 1 ? 0x8a5a3a : 0x5a7266);
                c.Part(0, 2, w, 6, run);
                c.Part(0, 11, w, 4, Mat(0x6a6a68));
                for (int x = 6; x < w - 4; x += 20)
                {
                    c.Part(x, 0, 4, 10, steel);
                    c.Part(x + 9, 10, 3, 7, steel);
                }

                break;
            case RoomFittingKind.HazardPlacard:
                c.Part(0, 0, w, h, Mat(look == 1 ? 0xb8b4a8 : 0xc8a43a));
                if (look == 2)
                {
                    c.Ellipse(3, 3, 12, 12, Hex(0x9a3a30));
                    c.Rect(5, 8, 8, 2, Hex(0xe0dac6));
                }
                else
                {
                    c.Polygon([new Vector2I(9, 3), new Vector2I(15, 14), new Vector2I(3, 14)], Hex(0x26242a));
                    c.Rect(8, 7, 2, 4, Hex(0xd8c04a));
                    c.Rect(8, 12, 2, 1, Hex(0xd8c04a));
                }

                break;
            case RoomFittingKind.ChainHoist:
                c.Part(2, 0, 12, 5, dark);
                c.Part(5, 5, 6, 6, steel);
                for (int y = 11; y < h - 12; y += 4)
                {
                    c.Rect(6, y, 2, 3, steel.Dark);
                    c.Set(6, y, steel.Light);
                    c.Rect(10, y + 2, 1, 3, steel.Deep);
                }

                c.Part(4, h - 13, 7, 6, Mat(0xb89a3a));
                c.Rect(7, h - 7, 2, 5, dark.Mid);
                c.Rect(4, h - 3, 4, 2, dark.Mid);
                c.Rect(4, h - 5, 1, 2, dark.Mid);
                break;
            case RoomFittingKind.HoseReel:
                c.Part(0, 0, w, h, Mat(0x8a3a30));
                c.Ellipse(3, 4, 16, 16, Hex(0xb4a888));
                c.Ellipse(6, 7, 10, 10, Hex(0x8a8068));
                c.Ellipse(9, 10, 4, 4, dark.Dark);
                c.Rect(15, 17, 3, 6, Hex(0xb89a4a));
                break;
            case RoomFittingKind.ToolShadow:
                Framed(c, 0, 0, w, h, 0x5a4030, look == 2 ? 0x7a6a52 : 0x8a7a5c);
                for (int y = 4; y < h - 3; y += 4)
                {
                    for (int x = 4; x < w - 3; x += 4)
                    {
                        c.Set(x, y, Hex(0x4a3c2c));
                    }
                }

                // A saw, a hammer, spanners and the pale outline of one that was taken.
                c.Polygon([new Vector2I(4, 6), new Vector2I(18, 6), new Vector2I(18, 12)], steel.Light);
                c.Part(17, 4, 4, 9, Mat(0x9a5a30));
                c.Rect(25, 8, 2, 14, wood.Light);
                c.Part(22, 5, 9, 4, dark);
                for (int i = 0; i < 3; i++)
                {
                    int x = 33 + (i * 3);
                    if (i == look)
                    {
                        c.Rect(x, 6, 1, 12 - (i * 2), Hex(0xd8d0b8));
                    }
                    else
                    {
                        c.Rect(x, 6, 1, 12 - (i * 2), steel.Mid);
                        c.Rect(x - 1, 4, 3, 2, steel.Light);
                    }
                }

                c.Part(5, 17, 12, 4, steel);
                c.Rect(8, 21, 3, 4, Hex(0x9a3a30));
                break;
            case RoomFittingKind.Hubcaps:
                for (int i = 0; i < 3; i++)
                {
                    int x = i * 14;
                    c.Ellipse(x, (i + look) % 2, 12, 12, steel.Dark);
                    c.Ellipse(x + 1, ((i + look) % 2) + 1, 10, 10, steel.Light);
                    c.Ellipse(x + 4, ((i + look) % 2) + 4, 4, 4, steel.Dark);
                }

                break;
            case RoomFittingKind.MenuSlate:
                Framed(c, 0, 0, w, h, frame, 0x2c322e);
                Color white = Hex(0xc8ccc0);
                c.Rect(8, 4, w - 16, 2, white);
                for (int y = 9; y < h - 3; y += 4)
                {
                    c.Rect(4, y, r.RandiRange(9, 18), 1, white with { A = 0.7f });
                    c.Rect(w - 9, y, 5, 1, Hex(0xd8c86a));
                }

                break;
            case RoomFittingKind.TicketRail:
                c.Rect(0, 1, w, 2, steel.Mid);
                for (int i = 0; i < 5; i++)
                {
                    if ((i + look) % 4 == 0)
                    {
                        continue;
                    }

                    int x = 1 + (i * 7);
                    int length = r.RandiRange(8, 11);
                    c.Rect(x, 2, 5, length, Hex(0xdcd8c8));
                    c.Rect(x + 1, 4, 3, 1, Hex(0x6a6660));
                    c.Rect(x + 1, 7, 3, 1, Hex(0x6a6660));
                    c.Rect(x + 1, 0, 3, 3, dark.Mid);
                }

                break;
            case RoomFittingKind.Dartboard:
                c.Ellipse(0, 0, 18, 18, dark.Deep);
                c.Ellipse(2, 2, 14, 14, Hex(0xc8bc9a));
                c.Ellipse(4, 4, 10, 10, Hex(0x3a6a44));
                c.Ellipse(6, 6, 6, 6, Hex(0xc8bc9a));
                c.Ellipse(8, 8, 2, 2, Hex(0x9a3a30));
                c.Line(10 + look, 7 - look, 14 + look, 3, steel.Light);
                break;
            case RoomFittingKind.BarMirror:
                c.Part(0, 0, w, h, wood);
                c.Rect(3, 3, w - 6, h - 10, Hex(0x7a8e96));
                c.Line(6, h - 10, 20, 4, Hex(0xb8ccd0));
                c.Part(1, h - 6, w - 2, 4, wood);
                for (int x = 5; x < w - 6; x += 5)
                {
                    if (r.Randf() < 0.25f)
                    {
                        continue;
                    }

                    InteriorMat glass = Mat(r.Randf() < 0.5f ? 0x4a7a4a : r.Randf() < 0.5f ? 0x9a6a30 : 0x8aa4b0);
                    int tall = r.RandiRange(8, 12);
                    c.Rect(x, h - 6 - tall + 3, 3, tall - 3, glass.Mid);
                    c.Rect(x + 1, h - 6 - tall, 1, 3, glass.Light);
                }

                break;
            case RoomFittingKind.BreadPeel:
                c.Ellipse(1, 0, 14, 16, wood.Light);
                c.Rect(7, 14, 3, h - 16, wood.Mid);
                c.Ellipse(6, h - 5, 5, 5, wood.Dark);
                c.Part(16, 8, 12, 3, wood);
                c.Part(16, 28, 12, 3, wood);
                c.Ellipse(17, 2, 10, 7, Hex(0xb07a3a));
                c.Ellipse(17, 22, 10, 7, Hex(0x9a642e));
                c.Line(19, 4, 22, 6, Hex(0xd8a860));
                break;
            case RoomFittingKind.PriceBoard:
                Framed(c, 0, 0, w, h, 0x5a6a76, 0xd8d4c4);
                c.Rect(4, 4, w - 8, 4, cloth.Mid);
                for (int y = 11; y < h - 3; y += 4)
                {
                    c.Ellipse(4, y - 1, 3, 3, Hex(0x3a6a9a));
                    c.Rect(9, y, r.RandiRange(6, 11), 1, Hex(0x4a4640));
                    c.Rect(w - 7, y, 3, 1, Hex(0x9a3a30));
                }

                break;
            case RoomFittingKind.PriceCards:
                c.Rect(0, 0, w, 1, dark.Mid);
                for (int i = 0; i < 3; i++)
                {
                    int x = (i * 12);
                    c.Rect(x + 4, 1, 1, 3, dark.Mid);
                    c.Part(x, 3, 10, 10, Mat(i == look ? 0xc85a3a : 0xd8c04a));
                    c.Rect(x + 2, 6, 6, 3, Hex(0x3a2a24));
                    c.Rect(x + 3, 7, 1, 1, Hex(0xe0dac6));
                }

                break;
            case RoomFittingKind.GoodsShelf:
                c.Part(0, 9, w, 3, wood);
                c.Part(0, h - 3, w, 3, wood);
                for (int x = 1; x + 6 <= w; x += r.RandiRange(6, 9))
                {
                    if (r.Randf() < 0.7f)
                    {
                        c.Part(x, r.RandiRange(1, 3), 5, 8, Mat(cloths[r.RandiRange(0, 4)]));
                    }

                    if (r.Randf() < 0.45f)
                    {
                        c.Part(x, h - 9, 6, 6, Mat(r.Randf() < 0.5f ? 0xa8a49a : cloths[r.RandiRange(0, 4)]));
                    }
                }

                break;
            case RoomFittingKind.Cross:
                InteriorMat cross = Mat(look == 2 ? 0xb89a4a : 0x6a4a30);
                c.Part(6, 0, 6, h, cross);
                c.Part(0, 6, w, 6, cross);
                c.Rect(7, 7, 4, 4, cross.Mid);
                break;
            case RoomFittingKind.HymnBoard:
                c.Part(0, 0, w, h, wood);
                for (int i = 0; i < 4; i++)
                {
                    if ((i + look) % 5 == 0)
                    {
                        continue;
                    }

                    c.Rect(3, 4 + (i * 6), w - 6, 4, Hex(0xd8d2be));
                    for (int d = 0; d < 3; d++)
                    {
                        c.Rect(5 + (d * 3), 5 + (i * 6), r.RandiRange(1, 2), 2, Hex(0x26242a));
                    }
                }

                break;
            case RoomFittingKind.Sconce:
                InteriorMat brass = Mat(0xa8883c);
                if (look == 1)
                {
                    // A twin arm bracket with two candle stubs.
                    c.Part(3, 12, 4, 10, brass);
                    c.Rect(1, 12, 8, 1, brass.Mid);
                    c.Rect(0, 9, 3, 4, brass.Dark);
                    c.Rect(7, 9, 3, 4, brass.Dark);
                    c.Rect(0, 4, 3, 5, Hex(0xd8d2b8));
                    c.Rect(7, 6, 3, 3, Hex(0xd8d2b8));
                    c.Set(1, 3, Hex(0x2a262c));
                    c.Set(8, 5, Hex(0x2a262c));
                }
                else if (look == 2)
                {
                    // A black iron lantern on a hook, a pane cracked.
                    c.Rect(1, 1, 7, 1, dark.Mid);
                    c.Rect(1, 1, 1, 6, dark.Mid);
                    c.Rect(6, 2, 1, 4, dark.Dark);
                    c.Part(2, 6, 8, 3, dark);
                    c.Rect(3, 9, 6, 8, Hex(0x8aa0ac));
                    c.Rect(3, 9, 1, 8, dark.Mid);
                    c.Rect(8, 9, 1, 8, dark.Mid);
                    c.Rect(5, 13, 2, 4, Hex(0xd8d2b8));
                    c.Line(4, 9, 7, 12, Hex(0xdceaf0));
                    c.Part(2, 17, 8, 3, dark);
                }
                else
                {
                    c.Part(1, 14, 8, 8, brass);
                    c.Rect(4, 10, 2, 5, brass.Dark);
                    c.Rect(1, 9, 8, 2, brass.Mid);
                    c.Rect(3, 3, 3, 6, Hex(0xd8d2b8));
                    c.Set(4, 2, Hex(0x2a262c));
                    c.Rect(3, 9, 1, 4, Hex(0xd8d2b8));
                }

                break;
            case RoomFittingKind.Portrait:
                InteriorMat gilt = Mat(0xa8883c);
                c.Part(0, 0, w, h, gilt);
                c.Rect(3, 3, w - 6, h - 6, Hex(look == 0 ? 0x3a3040 : look == 1 ? 0x2e3a34 : 0x44302c));
                c.Ellipse(8, 6, 9, 11, Hex(0xb8947a));
                c.Rect(8, 5, 9, 4, Hex(look == 1 ? 0xb0aca4 : 0x4a3428));
                c.Polygon([new Vector2I(5, h - 4), new Vector2I(8, 17), new Vector2I(16, 17), new Vector2I(19, h - 4)], cloth.Dark);
                c.Rect(11, 17, 2, 5, Hex(0xd8d2c0));
                break;
            case RoomFittingKind.PosterCase:
                c.Part(0, 0, w, h, Mat(0x8a6a34));
                c.Rect(3, 3, w - 6, h - 6, Hex(look == 0 ? 0x5a2c34 : look == 1 ? 0x2c3a5a : 0x3a4a34));
                c.Ellipse(8, 7, 10, 12, Hex(0xc8a888));
                c.Polygon([new Vector2I(5, 26), new Vector2I(13, 16), new Vector2I(21, 26)], Hex(0xd8c04a));
                c.Rect(5, h - 9, 16, 3, Hex(0xdcd6c2));
                for (int x = 2; x < w - 1; x += 4)
                {
                    c.Set(x, 1, Hex(0xe8d890));
                    c.Set(x, h - 2, Hex(0xe8d890));
                }

                break;
            case RoomFittingKind.Masks:
                Mask(c, 0, 0, 0xd8d2c0, true);
                Mask(c, 17, 2, look == 1 ? 0xb89a4a : 0x9a8a7a, false);
                break;
            case RoomFittingKind.Mailboxes:
                c.Part(0, 0, w, h, Mat(look == 0 ? 0x8a8e94 : look == 1 ? 0x8a6a48 : 0x6a7a66));
                for (int y = 0; y < 2; y++)
                {
                    for (int x = 0; x < 4; x++)
                    {
                        int px = 2 + (x * 9);
                        int py = 2 + (y * 13);
                        bool open = x + (y * 4) == (look * 3) % 8;
                        c.Part(px, py, 9, 12, open ? Mat(0x2e2a30) : Mat(look == 1 ? 0x9a7a52 : 0xa4a8ae));
                        c.Rect(px + 2, py + 3, 5, 1, Hex(open ? 0xd8d4c4 : 0x3e3a42));
                        c.Rect(px + 4, py + 7, 1, 2, Hex(0x3e3a42));
                    }
                }

                break;
            case RoomFittingKind.FuseBox:
                c.Part(0, 4, w, h - 4, steel);
                c.Rect(7, 0, 2, 5, dark.Mid);
                if (look == 0)
                {
                    c.Rect(2, 6, w - 4, h - 8, dark.Dark);
                    for (int y = 8; y < h - 4; y += 5)
                    {
                        c.Rect(4, y, 3, 3, Hex(0xd0cec4));
                        c.Rect(9, y, 3, 3, Hex(0xd0cec4));
                    }
                }
                else
                {
                    c.Rect(w - 4, 11, 2, 5, steel.Deep);
                    c.Polygon([new Vector2I(8, 7), new Vector2I(5, 14), new Vector2I(9, 14), new Vector2I(7, 19), new Vector2I(12, 11), new Vector2I(9, 11)], Hex(0xc8a43a));
                }

                break;
            case RoomFittingKind.VentGrille:
                if (look == 1)
                {
                    // A round louvre.
                    c.Ellipse(4, 0, 10, 10, steel.Dark);
                    c.Ellipse(5, 1, 8, 8, steel.Mid);
                    for (int y = 3; y < 8; y += 2)
                    {
                        c.Rect(6, y, 6, 1, dark.Deep);
                    }

                    c.Set(6, 2, steel.Light);
                }
                else if (look == 2)
                {
                    // The cover gone slack off one corner of a black duct.
                    c.Rect(1, 0, w - 4, h - 3, Hex(0x14161a));
                    c.Line(2, 2, w - 2, 6, steel.Mid, 3);
                    c.Line(2, 5, w - 2, 9, steel.Dark, 2);
                    c.Line(2, 1, w - 2, 5, steel.Light);
                    c.Set(2, 1, dark.Deep);
                }
                else
                {
                    c.Part(0, 0, w, h, steel);
                    for (int y = 2; y < h - 2; y += 2)
                    {
                        c.Rect(2, y, w - 4, 1, dark.Deep);
                    }
                }

                break;
            case RoomFittingKind.Extinguisher:
                if (look == 1)
                {
                    // The bracket is empty: a clean outline where the bottle was and its hose clip.
                    c.Rect(1, 5, 8, h - 6, Hex(0xe4e0d4) with { A = 0.35f });
                    c.Part(0, 8, 10, 3, steel);
                    c.Part(0, 18, 10, 3, steel);
                    c.Rect(4, 2, 2, 6, dark.Mid);
                    c.Rect(2, 0, 6, 3, Hex(0x9a3a30));
                }
                else if (look == 2)
                {
                    // A hose nozzle and a fire axe sign in place of a bottle.
                    c.Part(0, 0, 10, 10, Mat(0x9a3a30));
                    c.Line(3, 7, 7, 2, Hex(0xe8e4d4));
                    c.Rect(6, 2, 3, 3, Hex(0xe8e4d4));
                    c.Ellipse(0, 11, 10, 12, Hex(0x8a3028));
                    c.Ellipse(2, 13, 6, 8, Hex(0xb8524a));
                    c.Ellipse(4, 15, 2, 4, Hex(0x3e3a42));
                }
                else
                {
                    c.Part(1, 6, 8, h - 7, Mat(0x9a3a30));
                    c.Rect(3, 2, 3, 4, dark.Mid);
                    c.Rect(5, 1, 4, 2, dark.Dark);
                    c.Rect(8, 3, 1, 7, dark.Deep);
                    c.Rect(3, 12, 4, 4, Hex(0xd8d2c0));
                }

                break;
            case RoomFittingKind.LifeRing:
                c.Ellipse(1, 1, 20, 20, Hex(0xc8603a));
                c.Ellipse(6, 6, 10, 10, Hex(0x2a262c));
                c.Ellipse(7, 7, 8, 8, Hex(0x6a5a4a));
                c.Rect(9, 1, 4, 5, Hex(0xdcd8cc));
                c.Rect(9, 16, 4, 5, Hex(0xdcd8cc));
                c.Rect(1, 9, 5, 4, Hex(0xdcd8cc));
                c.Rect(16, 9, 5, 4, Hex(0xdcd8cc));
                break;
            default:
                Framed(c, 0, 0, w, h, 0x5a4030, 0xb8b090);
                c.Polygon([new Vector2I(4, 8), new Vector2I(15, 4), new Vector2I(22, 12), new Vector2I(14, 20), new Vector2I(5, 18)], Hex(0x8a9a6a));
                c.Polygon([new Vector2I(24, 14), new Vector2I(34, 8), new Vector2I(36, 22), new Vector2I(26, 23)], Hex(0x9a8a60));
                c.Line(3, 22, w - 4, 6 + (look * 3), Hex(0x6a8aa0));
                for (int i = 0; i < 6; i++)
                {
                    int x = r.RandiRange(5, w - 6);
                    int y = r.RandiRange(5, h - 6);
                    c.Rect(x, y, 2, 2, Hex(i % 2 == 0 ? 0x9a3a30 : 0x3a4a8a));
                }

                break;
        }
    }

    private static void Photo(PixelCanvas c, int x, int y, int w, int h, int frame, RandomNumberGenerator r)
    {
        c.Part(x, y, w, h, Mat(frame));
        c.Rect(x + 2, y + 2, w - 4, h - 4, Hex(r.Randf() < 0.5f ? 0xb8b0a0 : 0x9aa4a8));
        int heads = Math.Max(1, (w - 5) / 4);
        for (int i = 0; i < heads; i++)
        {
            int hx = x + 3 + (i * 4);
            c.Rect(hx, y + h - 6, 2, 2, Hex(0x8a6a56));
            c.Rect(hx - 1, y + h - 4, 4, 2, Hex(cloths[r.RandiRange(0, 4)]));
        }
    }

    private static void Coat(PixelCanvas c, int x, int y, InteriorMat cloth)
    {
        c.Polygon([new Vector2I(x + 4, y), new Vector2I(x + 8, y), new Vector2I(x + 12, y + 6), new Vector2I(x + 11, y + 24), new Vector2I(x + 1, y + 24), new Vector2I(x, y + 6)], cloth.Mid);
        c.Rect(x + 6, y + 3, 1, 21, cloth.Deep);
        c.Line(x + 2, y + 6, x + 2, y + 18, cloth.Dark);
        c.Line(x + 10, y + 6, x + 10, y + 18, cloth.Dark);
        c.Rect(x + 4, y, 4, 3, cloth.Light);
    }

    private static void Towel(PixelCanvas c, int x, int y, int w, int h, int color)
    {
        InteriorMat m = Mat(color);
        c.Part(x, y, w, h, m);
        c.Rect(x + 1, y + h - 5, w - 2, 2, m.Dark);
    }

    private static void Doodle(PixelCanvas c, int x, int y, int what)
    {
        if (what == 0)
        {
            c.Polygon([new Vector2I(x, y + 4), new Vector2I(x + 4, y), new Vector2I(x + 8, y + 4)], Hex(0x9a3a30));
            c.Rect(x + 1, y + 4, 6, 5, Hex(0x5a7ab0));
            c.Rect(x, y + 10, 8, 1, Hex(0x4a8a4a));
        }
        else if (what == 1)
        {
            c.Ellipse(x + 4, y, 4, 4, Hex(0xd8a830));
            c.Rect(x + 2, y + 5, 1, 5, Hex(0x3e3a42));
            c.Rect(x, y + 6, 5, 1, Hex(0x3e3a42));
            c.Ellipse(x + 1, y + 2, 3, 3, Hex(0x3e3a42));
            c.Rect(x, y + 10, 8, 1, Hex(0x4a8a4a));
        }
        else
        {
            c.Rect(x + 3, y + 4, 2, 6, Hex(0x7a5030));
            c.Ellipse(x, y, 8, 6, Hex(0x4a8a4a));
            c.Rect(x, y + 10, 8, 1, Hex(0x7a5030));
        }
    }

    private static void Mask(PixelCanvas c, int x, int y, int color, bool happy)
    {
        InteriorMat m = Mat(color);
        c.Ellipse(x, y, 13, 14, m.Mid);
        c.Rect(x + 3, y + 4, 2, 2, Hex(0x26242a));
        c.Rect(x + 8, y + 4, 2, 2, Hex(0x26242a));
        int mouth = happy ? y + 9 : y + 11;
        c.Rect(x + 4, mouth + (happy ? 1 : -1), 5, 1, Hex(0x26242a));
        c.Set(x + 3, mouth + (happy ? 0 : 0), Hex(0x26242a));
        c.Set(x + 9, mouth, Hex(0x26242a));
    }
}
