namespace Markwardt.ZombieSurvival;

/// <summary>A flat painted thing lying on the pavement or the road.</summary>
public enum GroundMark
{
    /// <summary>Zebra bars across the road.</summary>
    Crosswalk,

    /// <summary>A white stop line across one lane.</summary>
    StopLine,

    /// <summary>A lane arrow pointing right; flipped it points left.</summary>
    Arrow,

    /// <summary>A solid double yellow line, tiling along the street.</summary>
    DoubleYellow,

    /// <summary>Parking bay lines along the curb.</summary>
    ParkingBays,

    /// <summary>A round manhole cover.</summary>
    ManholeRound,

    /// <summary>A rectangular utility cover.</summary>
    ManholeUtility,

    /// <summary>A storm drain grate at the curb.</summary>
    DrainGrate,

    /// <summary>A wide puddle.</summary>
    PuddleWide,

    /// <summary>A small puddle.</summary>
    PuddleSmall,

    /// <summary>Scattered dead leaves.</summary>
    Leaves,

    /// <summary>A drift of leaves against the curb.</summary>
    LeafPile,

    /// <summary>Paper, cans and wrappers.</summary>
    Litter,

    /// <summary>A dropped paper cup.</summary>
    Cup,

    /// <summary>Weeds growing from a crack.</summary>
    Weeds,

    /// <summary>A rectangle of newer asphalt patching the road.</summary>
    TarPatch,

    /// <summary>A pothole.</summary>
    Pothole,

    /// <summary>A long crack.</summary>
    LongCrack,

    /// <summary>A crosswalk drawn as two rails with rungs.</summary>
    LadderCrosswalk,

    /// <summary>A dark scar of fresh asphalt over a repair.</summary>
    AsphaltPatch,

    /// <summary>A shiny oil stain.</summary>
    OilStain,

    /// <summary>Two curved tire marks.</summary>
    SkidMarks,

    /// <summary>A striped speed hump across a lane.</summary>
    SpeedHump,

    /// <summary>Hopscotch squares in chalk.</summary>
    ChalkHopscotch,

    /// <summary>Broken glass on the ground.</summary>
    BrokenGlass,

    /// <summary>A patch of cobbled road for Old Town.</summary>
    CobbleRoad,

    /// <summary>Joined concrete slabs of an industrial road.</summary>
    ConcreteSlabs,

    /// <summary>Gravel spilled over a military road.</summary>
    GravelScatter,

    /// <summary>Planks of a waterfront boardwalk.</summary>
    Boardwalk,

    /// <summary>A long strip of fresh asphalt over a dug trench.</summary>
    RoadRepair,

    /// <summary>Two tram rails on ties, along the road.</summary>
    TramRails,

    /// <summary>A gutter drain with an iron grate at the curb.</summary>
    GutterDrain,

    /// <summary>A long irregular puddle.</summary>
    PuddleLong,

    /// <summary>A round puddle with rain rings.</summary>
    PuddleRing,

    /// <summary>Three puddles joined by a trickle.</summary>
    PuddleChain,

    /// <summary>Sand blown across the road.</summary>
    SandDrift,

    /// <summary>A splash of spilled paint.</summary>
    PaintSpill,

    /// <summary>Feathers from a bird or a pillow.</summary>
    FeatherScatter,

    /// <summary>Spent brass casings.</summary>
    ShellScatter,

    /// <summary>Flattened, trampled grass and weeds.</summary>
    TrampledGrass,

    /// <summary>Chalk arrows left by scavengers.</summary>
    ChalkArrows,

    /// <summary>A long seam of black tar over a crack.</summary>
    TarSeam,

    /// <summary>Fallen leaves drifted into a heap.</summary>
    LeafDrift,

    /// <summary>A scorched black patch.</summary>
    ScorchMark,

    /// <summary>Streaks of rust run-off.</summary>
    RustStreak,

    /// <summary>A trail of muddy footprints.</summary>
    FootprintTrail,

    /// <summary>Two lines of dried mud tracks.</summary>
    MudTracks,

    /// <summary>Loose sheets of paper.</summary>
    PaperLitter,

    /// <summary>Seaweed and shells washed on to the road.</summary>
    KelpWrack,

    /// <summary>Faded painted stall lines.</summary>
    StallLines,

    /// <summary>Chalk marks of a quarantine line: a circled cross, tallies and a pointing arrow.</summary>
    ChalkTally,

    /// <summary>Two lines of tyre tracks of heavy vehicles.</summary>
    TireTracks,

    /// <summary>Bricks, plaster and glass thrown over the road by a collapse.</summary>
    DebrisScatter,

    /// <summary>Face masks and gloves dropped in the gutter.</summary>
    DroppedMasks,

    /// <summary>Burnt out signal flares and the scorch and ash around them.</summary>
    SpentFlares,

    /// <summary>A ragged line of white lime powder, as laid along a cordon.</summary>
    LimeLine,

    /// <summary>Crushed cans, bottle caps, wrappers and cigarette ends along the curb.</summary>
    GutterLitter,
}

/// <summary>Painters of the street detail layered on the ground: sidewalk and curb styles and the flat marks. Plain CPU painting that touches no texture, so it can run on a worker thread.</summary>
public static class GroundDetail
{
    /// <summary>The number of sidewalk styles, style 0 being the original slabs.</summary>
    public static readonly int SidewalkStyles = 12;

    /// <summary>The number of curb styles, style 0 being the original grey curb.</summary>
    public static readonly int CurbStyles = 8;

    /// <summary>Paints the long picture of a sidewalk of a style from 1 up that streets are laid with: blocks of the style that differ in their slabs, with stains, weeds and cracks that do not repeat from block to block.</summary>
    public static PixelCanvas SidewalkStrip(int style)
    {
        PixelCanvas strip = new(GroundTiles.SidewalkWidth, 32);
        // Flags have no square joints, so blocks of them would not meet: they are laid over the whole strip at once.
        if (style == 8)
        {
            GroundDetailMore.Flagstone(strip, StreetPalette.Random(1500 + style));
        }
        else
        {
            for (int block = 0; block * 32 < strip.Width; block++)
            {
                strip.Image.BlitRect(Sidewalk(style, block).Image, new Rect2I(0, 0, 32, 32), new Vector2I(block * 32, 0));
            }
        }

        RandomNumberGenerator r = StreetPalette.Random(1700 + style);
        for (int i = 0; i < 18; i++)
        {
            int cx = r.RandiRange(0, strip.Width - 1);
            int cy = r.RandiRange(4, 27);
            int rx = r.RandiRange(3, 8);
            int ry = r.RandiRange(2, 4);
            for (int y = -ry; y <= ry; y++)
            {
                for (int x = -rx; x <= rx; x++)
                {
                    if (((x * x) / (float)(rx * rx)) + ((y * y) / (float)(ry * ry)) <= 1f && r.Randf() < 0.5f)
                    {
                        int px = (cx + x + strip.Width) % strip.Width;
                        strip.Put(px, cy + y, strip.Get(px, cy + y).Darkened(0.12f));
                    }
                }
            }
        }

        for (int i = 0; i < 12; i++)
        {
            GroundTiles.Weed(strip, r.RandiRange(0, strip.Width - 1), r.RandiRange(3, 31), r.Randf() < 0.3f);
        }

        // Planks do not crack as stone does.
        for (int i = 0; i < (style == 4 ? 0 : 4); i++)
        {
            int x = (i * 64) + r.RandiRange(0, 50);
            int y = r.RandiRange(4, 26);
            for (int s = 0; s < r.RandiRange(8, 16); s++)
            {
                int px = (x + s) % strip.Width;
                strip.Put(px, y, strip.Get(px, y).Darkened(0.4f));
                y = Math.Clamp(y + r.RandiRange(-1, 1), 1, 30);
            }
        }

        return strip;
    }

    /// <summary>Paints a 32 x 32 tiling sidewalk of a style from 1 to <see cref="SidewalkStyles"/> minus one. Variants of a style share its joints and differ in what is random about it.</summary>
    public static PixelCanvas Sidewalk(int style, int variant = 0)
    {
        if (style >= 7)
        {
            return GroundDetailMore.Sidewalk(style, variant);
        }

        RandomNumberGenerator r = StreetPalette.Random(900 + style + (variant * 101));
        PixelCanvas c = new(32, 32);
        switch (style)
        {
            case 1:
                BigSlabs(c, r, StreetPalette.Hex(0x92929a), 16);
                break;
            case 2:
                Pavers(c, r);
                break;
            case 3:
                Poured(c, r);
                break;
            case 4:
                Boardwalk(c, r);
                break;
            case 5:
                Cobbles(c, r);
                break;
            default:
                BigSlabs(c, r, StreetPalette.Hex(0x6c7480), 16);
                Wet(c, r);
                break;
        }

        return c;
    }

    /// <summary>Paints a 32 x 12 tiling curb of a style from 1 to <see cref="CurbStyles"/> minus one: yellow paint, granite, red paint or broken concrete.</summary>
    public static PixelCanvas Curb(int style)
    {
        RandomNumberGenerator r = StreetPalette.Random(950 + style);
        PixelCanvas c = new(32, 12);
        (Color top, Color face, int joint) = style switch
        {
            1 => (StreetPalette.Hex(0xd8b830), StreetPalette.Hex(0xb89a20), 16),
            2 => (StreetPalette.Hex(0x9a9aa2), StreetPalette.Hex(0x6e6c72), 11),
            3 => (StreetPalette.Hex(0xb83a30), StreetPalette.Hex(0x962a26), 16),
            5 => (StreetPalette.Hex(0xc4a478), StreetPalette.Hex(0x9a7e58), 16),
            6 => (StreetPalette.Hex(0x8a8a8c), StreetPalette.Hex(0x5e5c60), 13),
            7 => (StreetPalette.Hex(0x8e9a8a), StreetPalette.Hex(0x66705f), 16),
            _ => (StreetPalette.Hex(0xa8a8b0), StreetPalette.Hex(0x7a7a84), 16),
        };
        for (int x = 0; x < 32; x++)
        {
            c.Put(x, 0, top.Lightened(0.15f));
            c.Put(x, 1, top);
            c.Put(x, 2, top.Darkened(0.08f));
            c.Put(x, 3, StreetPalette.Hex(0x5a5a66));
            for (int y = 4; y <= 8; y++)
            {
                float roll = r.Randf();
                Color col = y < 6 ? face : face.Darkened(0.1f);
                c.Put(x, y, roll < 0.15f ? col.Darkened(0.1f) : roll < 0.25f ? col.Lightened(0.06f) : col);
            }

            c.Put(x, 9, StreetPalette.Hex(0x30303a));
            c.Put(x, 10, (x & 1) == 0 ? StreetPalette.Hex(0x2a2a34) : StreetPalette.Hex(0x34343e));
            c.Put(x, 11, (x & 1) == 1 ? StreetPalette.Hex(0x2a2a34) : StreetPalette.Hex(0x383842));
        }

        for (int y = 0; y <= 8; y++)
        {
            c.Put(0, y, StreetPalette.Hex(0x4a4a56));
            c.Put(1, y, face.Lightened(0.12f));
            c.Put(joint % 32, y, StreetPalette.Hex(0x4a4a54));
        }

        if (style is 4 or 6)
        {
            for (int i = 0; i < 3; i++)
            {
                int x = r.RandiRange(3, 26);
                c.Rect(x, 4, r.RandiRange(3, 5), 4, StreetPalette.Hex(0x2c2c36));
                c.Rect(x + 1, 3, 2, 1, StreetPalette.Hex(0x9a9aa2));
            }
        }

        if (style == 7)
        {
            for (int i = 0; i < 18; i++)
            {
                c.Put(r.RandiRange(1, 31), r.RandiRange(1, 5), r.Randf() < 0.5f ? StreetPalette.Hex(0x4a6a3a) : StreetPalette.Hex(0x5a7a42));
            }
        }

        if (style == 1 || style == 3)
        {
            for (int i = 0; i < 12; i++)
            {
                c.Put(r.RandiRange(1, 31), r.RandiRange(4, 8), top.Darkened(0.35f));
            }
        }

        return c;
    }

    /// <summary>Paints one flat mark; the painted size differs per mark.</summary>
    public static PixelCanvas Mark(GroundMark mark)
    {
        if (mark >= GroundMark.LadderCrosswalk)
        {
            return GroundDetailMore.Mark(mark);
        }

        RandomNumberGenerator r = StreetPalette.Random(1200 + (int)mark);
        Color white = new(0.84f, 0.82f, 0.76f);
        Color yellow = new(0.82f, 0.68f, 0.16f);
        switch (mark)
        {
            case GroundMark.Crosswalk:
                {
                    PixelCanvas c = new(34, 62);
                    for (int k = 0; k < 10; k++)
                    {
                        Bar(c, r, 2, 2 + (k * 6), 30, 3, white);
                    }

                    return c;
                }

            case GroundMark.StopLine:
                {
                    PixelCanvas c = new(6, 28);
                    Bar(c, r, 0, 0, 5, 28, white);
                    return c;
                }

            case GroundMark.Arrow:
                {
                    PixelCanvas c = new(28, 11);
                    Bar(c, r, 0, 4, 18, 3, white);
                    for (int i = 0; i < 5; i++)
                    {
                        int height = ((4 - i) * 2) + 3;
                        Bar(c, r, 18 + i, 5 - (height / 2), 1, height, white);
                    }

                    return c;
                }

            case GroundMark.DoubleYellow:
                {
                    PixelCanvas c = new(64, 5);
                    Bar(c, r, 0, 0, 64, 1, yellow);
                    Bar(c, r, 0, 3, 64, 1, yellow);
                    return c;
                }

            case GroundMark.ParkingBays:
                {
                    PixelCanvas c = new(58, 20);
                    Bar(c, r, 0, 0, 58, 1, white);
                    foreach (int x in new[] { 0, 28, 57 })
                    {
                        Bar(c, r, x, 0, 1, 19, white);
                    }

                    return c;
                }

            case GroundMark.ManholeRound:
                return Cover(18, 9, true);
            case GroundMark.ManholeUtility:
                return Cover(22, 10, false);
            case GroundMark.DrainGrate:
                {
                    PixelCanvas c = new(20, 6);
                    c.Rect(0, 0, 20, 6, StreetPalette.Hex(0x1a1a22));
                    c.Rect(0, 0, 20, 1, StreetPalette.Hex(0x6a6a74));
                    for (int x = 2; x < 19; x += 3)
                    {
                        c.Rect(x, 1, 1, 4, StreetPalette.Hex(0x50505c));
                    }

                    return c;
                }

            case GroundMark.PuddleWide:
                return Puddle(28, 10, r);
            case GroundMark.PuddleSmall:
                return Puddle(14, 5, r);
            case GroundMark.Leaves:
                {
                    PixelCanvas c = new(20, 10);
                    Color[] tones = [StreetPalette.Hex(0x8a5a2a), StreetPalette.Hex(0xa87a30), StreetPalette.Hex(0x6a6a2c), StreetPalette.Hex(0x7a3a24)];
                    for (int i = 0; i < 16; i++)
                    {
                        Color tone = tones[r.RandiRange(0, 3)];
                        int x = r.RandiRange(0, 18);
                        int y = r.RandiRange(0, 8);
                        c.Set(x, y, tone);
                        c.Set(x + 1, y, tone.Darkened(0.15f));
                    }

                    return c;
                }

            case GroundMark.LeafPile:
                {
                    PixelCanvas c = new(14, 7);
                    Color[] tones = [StreetPalette.Hex(0x8a5a2a), StreetPalette.Hex(0xa87a30), StreetPalette.Hex(0x6a6a2c), StreetPalette.Hex(0x7a3a24)];
                    for (int y = 0; y < 7; y++)
                    {
                        int half = 6 - Math.Abs(y - 3) * 2;
                        for (int x = 7 - half; x <= 7 + half; x++)
                        {
                            if (r.Randf() < 0.85f)
                            {
                                c.Set(x, y, tones[r.RandiRange(0, 3)]);
                            }
                        }
                    }

                    return c;
                }

            case GroundMark.Litter:
                {
                    PixelCanvas c = new(16, 8);
                    for (int i = 0; i < 4; i++)
                    {
                        int x = r.RandiRange(0, 12);
                        int y = r.RandiRange(0, 5);
                        c.Rect(x, y, 3, 2, i % 2 == 0 ? new Color(0.78f, 0.76f, 0.7f) : new Color(0.62f, 0.66f, 0.7f));
                        c.Set(x, y + 1, StreetPalette.Hex(0x4a4a54));
                    }

                    c.Rect(10, 5, 2, 3, StreetPalette.Hex(0x9aa0aa));
                    c.Set(10, 5, StreetPalette.Hex(0xd0d4da));
                    return c;
                }

            case GroundMark.Cup:
                {
                    PixelCanvas c = new(6, 5);
                    c.Rect(0, 1, 5, 3, new Color(0.88f, 0.86f, 0.8f));
                    c.Rect(0, 2, 5, 1, StreetPalette.Hex(0xb03a30));
                    c.Set(5, 2, new Color(0.88f, 0.86f, 0.8f));
                    return c;
                }

            case GroundMark.Weeds:
                {
                    PixelCanvas c = new(10, 7);
                    for (int i = 0; i < 6; i++)
                    {
                        int x = r.RandiRange(1, 8);
                        int h = r.RandiRange(2, 6);
                        for (int y = 0; y < h; y++)
                        {
                            c.Set(x + (y / 3 * (i % 2 == 0 ? 1 : -1)), 6 - y, y == h - 1 ? StreetPalette.Hex(0x7a9a48) : StreetPalette.Hex(0x4a6a34));
                        }
                    }

                    c.Rect(2, 6, 6, 1, StreetPalette.Hex(0x1a1a22));
                    return c;
                }

            case GroundMark.TarPatch:
                {
                    PixelCanvas c = new(26, 11);
                    c.Rect(0, 0, 26, 11, StreetPalette.Hex(0x2a2a32));
                    c.Frame(0, 0, 26, 11, StreetPalette.Hex(0x15151c));
                    for (int i = 0; i < 40; i++)
                    {
                        c.Set(r.RandiRange(1, 24), r.RandiRange(1, 9), StreetPalette.Hex(0x3a3a44));
                    }

                    return c;
                }

            case GroundMark.Pothole:
                {
                    PixelCanvas c = new(16, 8);
                    c.Ellipse(0, 0, 16, 8, StreetPalette.Hex(0x4a4a54));
                    c.Ellipse(1, 1, 14, 6, StreetPalette.Hex(0x15151b));
                    c.Ellipse(6, 4, 6, 3, StreetPalette.Hex(0x0c0c12));
                    return c;
                }

            default:
                {
                    PixelCanvas c = new(40, 8);
                    int y = 4;
                    for (int x = 0; x < 40; x++)
                    {
                        c.Put(x, y, StreetPalette.Hex(0x14141a));
                        c.Set(x, y + 1, StreetPalette.Hex(0x4e4e5a));
                        y = Math.Clamp(y + r.RandiRange(-1, 1), 1, 5);
                    }

                    return c;
                }
        }
    }

    /// <summary>Paints a worn bar of road paint: ragged ends and a few rubbed patches. Wear scattered pixel by pixel reads as lettering, so it comes in clumps.</summary>
    internal static void Bar(PixelCanvas c, RandomNumberGenerator r, int x, int y, int w, int h, Color color)
    {
        bool lying = w >= h;
        int length = lying ? w : h;
        int thickness = lying ? h : w;
        float[] wear = new float[length * thickness];
        Array.Fill(wear, 1f);
        // Short strokes, such as the columns of an arrow head, stay whole or the shape is lost.
        bool worn = length >= 12;
        for (int patch = 0; worn && patch < 1 + (length * thickness / 45); patch++)
        {
            int start = r.RandiRange(0, length - 1);
            int row = r.RandiRange(0, thickness - 1);
            int reach = r.RandiRange(2, 6);
            float left = r.Randf() < 0.3f ? 0.15f : 0.6f;
            for (int along = start; along < Math.Min(length, start + reach); along++)
            {
                for (int across = row; across < Math.Min(thickness, row + 2); across++)
                {
                    wear[(across * length) + along] = left;
                }
            }
        }

        for (int across = 0; across < thickness; across++)
        {
            for (int along = 0; along < length; along++)
            {
                float left = wear[(across * length) + along];
                if (worn && (along == 0 || along == length - 1) && r.Randf() < 0.35f)
                {
                    continue;
                }

                c.Set(lying ? x + along : x + across, lying ? y + across : y + along, color.WithAlpha(left));
            }
        }
    }

    private static PixelCanvas Cover(int w, int h, bool round)
    {
        PixelCanvas c = new(w, h);
        Color rim = StreetPalette.Hex(0x14141a);
        Color plate = StreetPalette.Hex(0x4a4a54);
        if (round)
        {
            c.Ellipse(0, 0, w, h, rim);
            c.Ellipse(1, 1, w - 2, h - 2, plate);
            c.Ellipse(3, 2, w - 6, h - 4, plate.Darkened(0.2f));
        }
        else
        {
            c.Rect(0, 0, w, h, rim);
            c.Rect(1, 1, w - 2, h - 2, plate);
        }

        for (int x = 3; x < w - 3; x += 3)
        {
            c.Rect(x, 2, 1, h - 4, plate.Lightened(0.14f));
        }

        for (int y = 2; y < h - 2; y += 3)
        {
            c.Rect(3, y, w - 6, 1, plate.Darkened(0.25f));
        }

        return c;
    }

    private static PixelCanvas Puddle(int w, int h, RandomNumberGenerator r)
    {
        PixelCanvas c = new(w, h);
        c.Ellipse(0, 0, w, h, StreetPalette.Hex(0x1c2430).WithAlpha(0.7f));
        c.Ellipse(1, 1, w - 3, h - 3, StreetPalette.Hex(0x2c3c52).WithAlpha(0.8f));
        for (int i = 0; i < w / 3; i++)
        {
            c.Set(r.RandiRange(w / 4, (w * 3) / 4), r.RandiRange(1, Math.Max(1, h - 2)), StreetPalette.Hex(0x7a94b0).WithAlpha(0.7f));
        }

        c.Rect(w / 4, 1, w / 3, 1, StreetPalette.Hex(0x9ab4d0).WithAlpha(0.6f));
        return c;
    }

    private static void BigSlabs(PixelCanvas c, RandomNumberGenerator r, Color baseColor, int size)
    {
        for (int ty = 0; ty < 32 / size; ty++)
        {
            for (int tx = 0; tx < 32 / size; tx++)
            {
                Color tone = baseColor.Mixed(StreetPalette.Hex(r.Randf() < 0.5f ? 0x7c7c88 : 0x94948a), r.Randf() * 0.4f);
                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        float roll = r.Randf();
                        Color col = roll < 0.1f ? tone.Darkened(0.07f) : roll < 0.18f ? tone.Lightened(0.05f) : tone;
                        if (x == 0 || y == 0)
                        {
                            col = StreetPalette.Hex(0x4a4a54);
                        }
                        else if (x == 1 || y == 1)
                        {
                            col = tone.Lightened(0.22f);
                        }
                        else if (x == size - 1 || y == size - 1)
                        {
                            col = tone.Darkened(0.12f);
                        }

                        c.Put((tx * size) + x, (ty * size) + y, col);
                    }
                }

                int sx = (tx * size) + (size / 2);
                for (int y = 0; y < size; y++)
                {
                    c.Put(sx, (ty * size) + y, tone.Darkened(0.1f));
                }
            }
        }
    }

    private static void Pavers(PixelCanvas c, RandomNumberGenerator r)
    {
        Color grout = StreetPalette.Hex(0x4a4650);
        c.Rect(0, 0, 32, 32, grout);
        Color[] bricks = [StreetPalette.Hex(0x8a5a4a), StreetPalette.Hex(0x7a4e44), StreetPalette.Hex(0x9a6a54), StreetPalette.Hex(0x76706c)];
        for (int row = 0; row < 8; row++)
        {
            int offset = (row % 2) * 4;
            for (int col = 0; col < 4; col++)
            {
                Color tone = bricks[r.RandiRange(0, 3)];
                int x0 = (col * 8) + offset;
                for (int y = 0; y < 3; y++)
                {
                    for (int x = 0; x < 7; x++)
                    {
                        Color px = y == 0 ? tone.Lightened(0.14f) : (y == 2 ? tone.Darkened(0.14f) : tone);
                        c.Put((x0 + x) % 32, (row * 4) + y, px);
                    }
                }
            }
        }
    }

    private static void Poured(PixelCanvas c, RandomNumberGenerator r)
    {
        Color baseColor = StreetPalette.Hex(0x8c8c90);
        c.Rect(0, 0, 32, 32, baseColor);
        for (int i = 0; i < 150; i++)
        {
            c.Put(r.RandiRange(0, 31), r.RandiRange(0, 31), r.Randf() < 0.55f ? baseColor.Darkened(0.07f) : baseColor.Lightened(0.06f));
        }

        for (int i = 0; i < 32; i++)
        {
            c.Put(i, 0, StreetPalette.Hex(0x3e3e46));
            c.Put(i, 1, baseColor.Lightened(0.16f));
            c.Put(0, i, StreetPalette.Hex(0x3e3e46));
            c.Put(1, i, baseColor.Lightened(0.12f));
            c.Put(i, 16, baseColor.Darkened(0.2f));
        }

        for (int i = 0; i < 3; i++)
        {
            int x = r.RandiRange(3, 28);
            int y = r.RandiRange(3, 28);
            c.Set(x, y, StreetPalette.Hex(0x2c2c34));
            c.Set(x + 1, y + 1, StreetPalette.Hex(0x2c2c34));
        }
    }

    private static void Boardwalk(PixelCanvas c, RandomNumberGenerator r)
    {
        for (int row = 0; row < 8; row++)
        {
            Color tone = StreetPalette.Hex(0x6a5a48).Mixed(StreetPalette.Hex(0x8a7458), r.Randf());
            int joint = r.RandiRange(0, 31);
            for (int y = 0; y < 4; y++)
            {
                for (int x = 0; x < 32; x++)
                {
                    Color px = y == 0 ? tone.Lightened(0.14f) : (y == 3 ? tone.Darkened(0.4f) : tone);
                    if (x == joint)
                    {
                        px = tone.Darkened(0.45f);
                    }
                    else if (r.Randf() < 0.07f)
                    {
                        px = px.Darkened(0.12f);
                    }

                    c.Put(x, (row * 4) + y, px);
                }
            }

            c.Put((joint + 9) % 32, (row * 4) + 1, StreetPalette.Hex(0x2a2420));
        }
    }

    private static void Cobbles(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Rect(0, 0, 32, 32, StreetPalette.Hex(0x3e3a40));
        for (int row = 0; row < 5; row++)
        {
            int y = row * 6 + (row == 4 ? 0 : 0);
            int x = (row % 2) * 4;
            while (x < 32 + (row % 2 * 4))
            {
                int w = r.RandiRange(6, 9);
                Color tone = StreetPalette.Hex(0x6a666c).Mixed(StreetPalette.Hex(0x8a847c), r.Randf() * 0.6f);
                for (int py = 0; py < 5; py++)
                {
                    int inset = py == 0 || py == 4 ? 1 : 0;
                    for (int px = inset; px < w - 1 - inset; px++)
                    {
                        Color col = py == 0 ? tone.Lightened(0.14f) : (py == 4 ? tone.Darkened(0.2f) : tone);
                        c.Put((x + px) % 32, (y + py) % 32, col);
                    }
                }

                x += w;
            }
        }
    }

    private static void Wet(PixelCanvas c, RandomNumberGenerator r)
    {
        for (int i = 0; i < 8; i++)
        {
            int x = r.RandiRange(0, 25);
            int y = r.RandiRange(2, 30);
            int len = r.RandiRange(4, 9);
            for (int k = 0; k < len; k++)
            {
                c.Set(x + k, y, StreetPalette.Hex(0x9ab0c8).WithAlpha(0.45f));
            }
        }

        for (int i = 0; i < 60; i++)
        {
            c.Set(r.RandiRange(0, 31), r.RandiRange(0, 31), StreetPalette.Hex(0x1c2838).WithAlpha(0.3f));
        }
    }
}
