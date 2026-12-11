namespace Markwardt.ZombieSurvival;

/// <summary>Paints the handcart with whatever is roped onto its bed, and the piles of salvage on their pallets.</summary>
public static class HaulArt
{
    /// <summary>The width of a cart picture.</summary>
    public static readonly int CartWidth = 76;

    /// <summary>The height of a cart picture; the ground is its bottom row.</summary>
    public static readonly int CartHeight = 52;

    /// <summary>The column of a cart picture that stands on the position of the cart. The handles point left.</summary>
    public static readonly int CartMiddle = 40;

    /// <summary>The number of turns of the spokes that make the wheel roll.</summary>
    public static readonly int WheelFrames = 4;

    /// <summary>The width of a pile picture.</summary>
    public static readonly int PileWidth = 48;

    /// <summary>The height of a pile picture; the ground is its bottom row.</summary>
    public static readonly int PileHeight = 36;

    private static readonly int loadWidth = 18;

    private static readonly Dictionary<string, Texture2D> textures = [];

    /// <summary>Returns the picture of a cart, made once for each load, wheel turn and whether it is held.</summary>
    public static Texture2D Cart(IReadOnlyList<SalvageKind> loads, int wheel, bool held)
        => Cached($"c:{string.Join(',', loads.Select(l => (int)l))}:{wheel}:{held}", () => PaintCart(loads, wheel, held));

    /// <summary>Returns the picture of a pile, or of its bare pallet.</summary>
    public static Texture2D Pile(SalvageKind kind, bool present)
        => Cached($"p:{(present ? (int)kind : -1)}", () => PaintPile(kind, present));

    /// <summary>Returns the canvas of a cart, for tests and galleries.</summary>
    public static PixelCanvas PaintCart(IReadOnlyList<SalvageKind> loads, int wheel, bool held)
    {
        PixelCanvas c = new(CartWidth, CartHeight);
        int ground = CartHeight - 2;
        int rear = CartMiddle - 19;
        int front = CartMiddle + 22;
        StreetRamp wood = StreetPalette.Wood;
        StreetRamp iron = StreetPalette.Iron;

        // The far wheel and the stay under the handles of a cart set down.
        c.Ellipse(CartMiddle + 8, ground - 18, 16, 16, StreetPalette.Rubber.Deep);
        if (!held)
        {
            c.Line(rear + 4, ground - 13, rear + 1, ground, iron.Dark, 2);
            c.Rect(rear - 1, ground, 5, 1, iron.Deep);
        }

        // The handles run back to the hands.
        c.Line(rear + 3, ground - 15, rear - 8, ground - 22, wood.Dark, 2);
        c.Line(rear + 3, ground - 16, rear - 8, ground - 23, wood.Light);
        c.Rect(rear - 11, ground - 24, 4, 3, wood.Deep);

        // The bed: a floor, a front board and slatted sides.
        c.Rect(rear, ground - 15, front - rear, 3, wood.Mid);
        c.Rect(rear, ground - 15, front - rear, 1, wood.Light);
        c.Rect(rear, ground - 12, front - rear, 1, wood.Deep);
        c.Rect(front - 2, ground - 24, 3, 10, wood.Dark);
        c.Rect(front - 2, ground - 24, 3, 1, wood.Light);
        c.Rect(rear, ground - 20, 2, 6, wood.Dark);

        for (int i = 0; i < loads.Count && i < HaulRules.Capacity; i++)
        {
            (int x, int bottom) = i switch
            {
                0 => (CartMiddle - 16, ground - 18),
                1 => (CartMiddle + 3, ground - 18),
                _ => (CartMiddle - 7, ground - 30),
            };
            Load(c, loads[i], x, bottom);
        }

        // A rope over a full bed.
        if (loads.Count > 0)
        {
            int top = loads.Count >= 3 ? ground - 42 : ground - 30;
            Color rope = StreetPalette.Hex(0xcbb98a);
            c.Line(rear + 1, ground - 16, CartMiddle + 1, top, rope);
            c.Line(CartMiddle + 1, top, front - 3, ground - 16, rope);
        }

        c.Rect(rear, ground - 18, front - rear - 2, 2, wood.Dark);
        c.Rect(rear, ground - 19, front - rear - 2, 1, wood.Light);
        Wheel(c, CartMiddle + 5, ground - 17, wheel);
        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }

    /// <summary>Returns the canvas of a pile, for tests and galleries.</summary>
    public static PixelCanvas PaintPile(SalvageKind kind, bool present)
    {
        PixelCanvas c = new(PileWidth, PileHeight);
        int ground = PileHeight - 2;
        StreetRamp wood = StreetPalette.WoodGrey;
        c.Rect(3, ground - 4, 42, 2, wood.Mid);
        c.Rect(3, ground - 4, 42, 1, wood.Light);
        c.Rect(3, ground, 42, 1, wood.Dark);
        foreach (int x in new[] { 3, 22, 41 })
        {
            c.Rect(x, ground - 2, 4, 2, wood.Deep);
        }

        if (present)
        {
            Load(c, kind, 5, ground - 5);
            Load(c, kind, 25, ground - 5);
            Load(c, kind, 15, ground - 17);
        }
        else
        {
            // What was left behind on a stripped pallet: straw and a snapped band.
            Color straw = StreetPalette.Hex(0xb09a58);
            c.Line(8, ground - 5, 14, ground - 6, straw);
            c.Line(20, ground - 5, 24, ground - 5, straw);
            c.Line(30, ground - 5, 39, ground - 7, StreetPalette.Iron.Mid);
        }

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

    // A spoked wheel 17 px across with an iron tyre; the spokes turn with the frame.
    private static void Wheel(PixelCanvas c, int left, int top, int frame)
    {
        c.Ellipse(left, top, 18, 18, StreetPalette.IronDark.Dark);
        c.Ellipse(left + 2, top + 2, 14, 14, StreetPalette.Wood.Deep);
        c.Ellipse(left + 3, top + 3, 12, 12, StreetPalette.Hex(0x241a18));
        int cx = left + 9;
        int cy = top + 9;
        for (int i = 0; i < 6; i++)
        {
            float angle = (i * MathF.Tau / 6f) + (frame * MathF.Tau / 6f / WheelFrames);
            c.Line(cx, cy, cx + (int)MathF.Round(MathF.Cos(angle) * 6f), cy + (int)MathF.Round(MathF.Sin(angle) * 6f), StreetPalette.Wood.Light);
        }

        c.Rect(cx - 1, cy - 1, 3, 3, StreetPalette.Steel.Mid);
        c.Set(cx, cy - 1, StreetPalette.Steel.Light);
    }

    // One load, 18 px wide and up to 12 high, standing on a row.
    private static void Load(PixelCanvas c, SalvageKind kind, int x, int bottom)
    {
        int w = loadWidth;
        int top = bottom - 11;
        switch (kind)
        {
            case SalvageKind.Lumber:
                for (int row = 0; row < 4; row++)
                {
                    int y = top + (row * 3);
                    StreetRamp plank = row % 2 == 0 ? StreetPalette.Wood : StreetPalette.Bark;
                    int shift = row % 2;
                    c.Rect(x + shift, y, w - 1, 3, plank.Mid);
                    c.Rect(x + shift, y, w - 1, 1, plank.Light);
                    c.Rect(x + shift, y, 2, 3, StreetPalette.Hex(0xd9b378));
                }

                c.Rect(x + 6, top, 1, 12, StreetPalette.Hex(0x3a2a20));
                c.Rect(x + 12, top, 1, 12, StreetPalette.Hex(0x3a2a20));
                break;
            case SalvageKind.Masonry:
                for (int row = 0; row < 3; row++)
                {
                    int y = bottom - 2 - (row * 3);
                    for (int i = 0; i < 3; i++)
                    {
                        int bx = x + (i * 6) + (row % 2 == 0 ? 0 : 2);
                        c.Rect(bx, y, 5, 3, StreetPalette.Brick.Mid);
                        c.Rect(bx, y, 5, 1, StreetPalette.Brick.Light);
                    }
                }

                StreetRamp sack = StreetPalette.Cloth;
                c.Rect(x + 2, top, 13, 3, sack.Mid);
                c.Rect(x + 3, top, 11, 1, sack.Light);
                c.Set(x + 15, top + 1, sack.Dark);
                break;
            case SalvageKind.ScrapIron:
                c.Rect(x, bottom - 3, w, 4, StreetPalette.Rust.Mid);
                c.Rect(x, bottom - 3, w, 1, StreetPalette.Rust.Light);
                c.Line(x + 1, bottom - 5, x + 15, top + 1, StreetPalette.Steel.Mid, 2);
                c.Line(x + 1, bottom - 6, x + 15, top, StreetPalette.Steel.Light);
                c.Line(x + 3, top + 2, x + 16, bottom - 5, StreetPalette.IronDark.Light, 3);
                c.Rect(x + 6, top + 4, 8, 4, StreetPalette.Rust.Dark);
                c.Rect(x + 6, top + 4, 8, 1, StreetPalette.Rust.Light);
                c.Ellipse(x + 1, top + 5, 5, 5, StreetPalette.Steel.Dark);
                c.Set(x + 3, top + 7, StreetPalette.Soot);
                break;
            case SalvageKind.Provisions:
                Color card = StreetPalette.Hex(0xa87c4a);
                c.Rect(x, bottom - 6, 11, 7, card);
                c.Rect(x, bottom - 6, 11, 1, StreetPalette.Hex(0xcfa56e));
                c.Rect(x + 4, bottom - 6, 2, 7, StreetPalette.Hex(0xd8cfae));
                for (int i = 0; i < 3; i++)
                {
                    int tx = x + 1 + (i * 3);
                    c.Rect(tx, top, 3, 5, StreetPalette.Steel.Light);
                    c.Rect(tx, top + 2, 3, 2, i == 1 ? StreetPalette.RedLight : StreetPalette.Leaf.Light);
                }

                c.Rect(x + 12, bottom - 9, 6, 10, StreetPalette.Hex(0x6f9cc4));
                c.Rect(x + 12, bottom - 9, 2, 10, StreetPalette.Hex(0x9cc2e0));
                c.Rect(x + 13, top, 3, 2, StreetPalette.Hex(0x2e4a6a));
                break;
            case SalvageKind.MedicalStores:
                Color white = StreetPalette.Hex(0xd8d8d0);
                c.Rect(x + 1, top + 1, w - 2, 11, white);
                c.Rect(x + 1, top + 1, w - 2, 2, StreetPalette.Hex(0xf0f0ea));
                c.Rect(x + 1, bottom - 1, w - 2, 2, StreetPalette.Hex(0x9a9a98));
                c.Rect(x + 8, top + 4, 3, 7, StreetPalette.RedLight);
                c.Rect(x + 6, top + 6, 7, 3, StreetPalette.RedLight);
                c.Rect(x + 3, top + 3, 1, 8, StreetPalette.Iron.Light);
                c.Rect(x + 15, top + 3, 1, 8, StreetPalette.Iron.Light);
                break;
            default:
                Color paint = StreetPalette.Hex(0x4a6a52);
                c.Rect(x + 1, bottom - 7, 12, 8, paint);
                c.Rect(x + 1, bottom - 7, 12, 1, StreetPalette.Hex(0x78987c));
                for (int i = 0; i < 3; i++)
                {
                    c.Rect(x + 3 + (i * 3), top, 2, 5, StreetPalette.Steel.Mid);
                    c.Rect(x + 3 + (i * 3), top, 2, 1, StreetPalette.Steel.Light);
                }

                c.Rect(x + 2, bottom - 4, 10, 1, StreetPalette.Hex(0x2c4234));
                c.Ellipse(x + 10, bottom - 7, 8, 8, StreetPalette.Rust.Mid);
                c.Rect(x + 13, bottom - 8, 2, 2, StreetPalette.Rust.Light);
                c.Rect(x + 13, bottom, 2, 1, StreetPalette.Rust.Light);
                c.Rect(x + 13, bottom - 4, 2, 2, StreetPalette.Soot);
                break;
        }
    }
}
