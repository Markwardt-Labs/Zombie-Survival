namespace Markwardt.ZombieSurvival;

public static partial class SocialArt
{
    private static readonly int goodsWidth = 30;

    private static readonly int goodsHeight = 32;

    private static readonly Dictionary<string, Action<PixelCanvas>> goods = new()
    {
        // Food and drink.
        ["kitchen"] = c => { Tripod(c, 15); Pot(c, 8, 16, 14, 10, 0x3a3c46); Steam(c, 13, 14); Flames(c, 11, 29); },
        ["teahouse"] = c => { Table(c, 2, 20, 26); Pot(c, 5, 11, 10, 9, 0x9a5a3a); c.Rect(15, 13, 4, 2, Tint(0x9a5a3a)); Mug(c, 19, 16, 0xe4dcc0); Mug(c, 24, 16, 0x2f7f86); Steam(c, 9, 9); },
        ["cookhouse"] = c => { Table(c, 1, 19, 28); c.Rect(3, 16, 16, 3, Tint(0x3a3c46)); c.Rect(19, 16, 6, 1, Tint(0x3a3c46)); for (int i = 0; i < 4; i++) { c.Rect(5, 14 - (i * 2), 11, 2, Tint(i % 2 == 0 ? 0xd8a860 : 0xb8863c)); } c.Rect(9, 7, 3, 2, Tint(0xf0d060)); },
        ["greengrocer"] = c => { Crate(c, 0, 20, 15, 12); Crate(c, 15, 20, 15, 12); Crate(c, 7, 10, 15, 10); Heap(c, 2, 18, 11, 0xc0442e); Heap(c, 17, 18, 11, 0x58a04a); Heap(c, 9, 8, 11, 0xd8a83a); },
        ["butcher"] = c => { Frame(c, 3, 2, 24); Ham(c, 7, 6); Sausage(c, 15, 4); Ham(c, 20, 7); Crate(c, 8, 24, 14, 8); },
        ["smokehouse"] = c => { Barrel(c, 6, 14, 18, 18); c.Rect(5, 12, 20, 3, Tint(0x3a3c46)); Steam(c, 11, 10); Steam(c, 17, 7); c.Rect(25, 22, 4, 10, Tint(0x6a4a30)); c.Rect(1, 25, 4, 7, Tint(0x6a4a30)); },
        ["cidery"] = c => { Barrel(c, 1, 19, 12, 13); Barrel(c, 15, 19, 12, 13); Barrel(c, 8, 7, 12, 12); Heap(c, 1, 17, 7, 0xc0442e); Mug(c, 22, 15, 0xd8a83a); },
        ["mill"] = c => { c.Ellipse(1, 17, 15, 15, Tint(0x8a8c90)); c.Ellipse(6, 22, 5, 5, Tint(0x45474f)); Sack(c, 15, 20, 0xe0d8c0); Sack(c, 19, 23, 0xd0c6a8); Sack(c, 17, 12, 0xe8e0cc); },
        ["round"] = c => { Barrel(c, 8, 16, 15, 16); c.Rect(5, 14, 21, 3, Tint(0x6a4a30)); Mug(c, 8, 8, 0xd8a83a); Mug(c, 17, 8, 0xd8a83a); c.Rect(8, 7, 4, 2, Tint(0xf0e8d0)); c.Rect(17, 7, 4, 2, Tint(0xf0e8d0)); },
        ["apiary"] = c => { Hive(c, 1, 14); Hive(c, 16, 18); c.Set(13, 9, Tint(0xe8c840)); c.Set(14, 9, Tint(0x201c18)); c.Set(22, 12, Tint(0xe8c840)); c.Set(5, 7, Tint(0xe8c840)); c.Set(18, 4, Tint(0xe8c840)); },

        // Growing and healing.
        ["seeds"] = c => { Sack(c, 0, 21, 0xb09a6c); Table(c, 10, 20, 19); for (int i = 0; i < 4; i++) { Sprout(c, 12 + (i * 5), 18, 3 + (i % 2 * 3)); } c.Rect(11, 17, 18, 3, Tint(0x6a4a30)); },
        ["bitterleaf"] = c => { Frame(c, 1, 3, 28); for (int i = 0; i < 4; i++) { Bundle(c, 4 + (i * 6), 6 + (i % 2 * 2), i % 2 == 0 ? 0x6a8a46 : 0x9a8a4a); } Pot(c, 10, 25, 10, 7, 0x8a6a4a); },
        ["healer"] = c => { Table(c, 2, 21, 26); Jar(c, 4, 13, 0x6a8a46); Jar(c, 10, 15, 0xd8a83a); c.Ellipse(17, 14, 9, 8, Tint(0x8a8c90)); c.Rect(17, 14, 9, 3, Tint(0x45474f)); c.Line(22, 15, 27, 8, Tint(0xc8c0a8), 2); },
        ["apothecary"] = c => { Table(c, 2, 21, 26); Carboy(c, 4, 7, 0x2f7f86); Carboy(c, 12, 10, 0x8a4a8a); Carboy(c, 20, 8, 0x58a04a); },
        ["clinic"] = c => { c.Rect(1, 20, 28, 4, Tint(0xe8e4d6)); c.Rect(3, 18, 7, 2, Tint(0xffffff)); c.Rect(12, 20, 12, 3, Tint(0x7a8a6a)); c.Line(4, 24, 8, 31, Tint(0x8a8c90)); c.Line(25, 24, 21, 31, Tint(0x8a8c90)); c.Line(8, 24, 4, 31, Tint(0x8a8c90)); c.Line(21, 24, 25, 31, Tint(0x8a8c90)); c.Rect(13, 10, 12, 9, Tint(0xe8e4d6)); c.Rect(18, 11, 2, 7, Tint(0xb02a28)); c.Rect(15, 13, 8, 2, Tint(0xb02a28)); },
        ["paws"] = c => { c.Rect(3, 17, 17, 15, Tint(0x8a5a38)); for (int i = 0; i < 8; i++) { c.Rect(2 + i, 16 - i, 19 - (i * 2), 1, Tint(0xa8402e)); } c.Ellipse(7, 21, 9, 9, Tint(0x201c18)); c.Rect(7, 26, 9, 6, Tint(0x201c18)); c.Rect(21, 28, 8, 4, Tint(0x2f7f86)); c.Rect(22, 28, 6, 1, Tint(0xc8e8f0)); c.Rect(22, 23, 6, 2, Tint(0xe8e4d6)); c.Set(21, 22, Tint(0xe8e4d6)); c.Set(21, 25, Tint(0xe8e4d6)); c.Set(28, 22, Tint(0xe8e4d6)); c.Set(28, 25, Tint(0xe8e4d6)); },

        // Making and mending.
        ["arms"] = c => { c.Rect(1, 21, 20, 11, Tint(0x6e8048)); c.Rect(1, 21, 20, 2, Tint(0xa4b870)); c.Rect(1, 21, 1, 11, Tint(0x3e4a28)); c.Rect(20, 21, 1, 11, Tint(0x3e4a28)); c.Rect(3, 26, 16, 2, Tint(0xf0d060)); Rifle(c, 22, 6); Rifle(c, 26, 8); for (int x = 4; x <= 14; x += 5) { c.Rect(x, 17, 3, 4, Tint(0xf0c850)); c.Rect(x, 16, 3, 1, Tint(0xc07848)); } },
        ["armorer"] = c => { Post(c, 14, 8); c.Rect(8, 12, 14, 12, Tint(0x8a909c)); c.Rect(10, 14, 3, 8, Tint(0xc0c6d0)); c.Rect(5, 12, 4, 4, Tint(0x6a707c)); c.Rect(21, 12, 4, 4, Tint(0x6a707c)); c.Ellipse(10, 2, 11, 10, Tint(0x8a909c)); c.Rect(10, 7, 11, 2, Tint(0x201c18)); c.Rect(9, 30, 13, 2, Tint(0x6a4a30)); },
        ["tinsmith"] = c => { Tin(c, 2, 24); Tin(c, 10, 24); Tin(c, 18, 24); Tin(c, 6, 16); Tin(c, 14, 16); Tin(c, 10, 8); },
        ["farrier"] = c => { Crate(c, 7, 24, 16, 8); c.Rect(4, 16, 20, 4, Tint(0x45474f)); c.Rect(4, 16, 20, 1, Tint(0x8a8c90)); c.Rect(23, 16, 5, 2, Tint(0x45474f)); c.Rect(10, 20, 9, 4, Tint(0x3a3c46)); Shoe(c, 1, 4); Shoe(c, 12, 2); Shoe(c, 22, 5); },
        ["salvage"] = c => { Tire(c, 2, 24); Tire(c, 2, 17); Tire(c, 2, 10); Tire(c, 15, 24); c.Line(17, 22, 27, 8, Tint(0x8a8c90), 2); c.Ellipse(24, 4, 6, 6, Tint(0x8a8c90)); Hole(c, 26, 4, 2, 3, false); },
        ["rider"] = c => { Wheel(c, 2, 14); c.Rect(21, 20, 8, 12, Tint(0xa8402e)); c.Rect(23, 17, 4, 3, Tint(0x3a3c46)); c.Line(22, 23, 28, 29, Tint(0x6a2a1c)); c.Ellipse(18, 4, 11, 10, Tint(0x2f4a86)); c.Rect(21, 8, 8, 3, Tint(0x201c18)); },
        ["cutlery"] = c => { c.Line(4, 31, 14, 18, Tint(0x6a4a30), 2); c.Line(24, 31, 14, 18, Tint(0x6a4a30), 2); c.Ellipse(6, 10, 17, 17, Tint(0xb0a890)); c.Ellipse(12, 16, 5, 5, Tint(0x45474f)); c.Rect(14, 18, 12, 2, Tint(0x45474f)); c.Set(23, 9, Tint(0xffd060)); c.Set(25, 7, Tint(0xffd060)); c.Set(26, 11, Tint(0xff9030)); },
        ["cobbler"] = c => { Post(c, 7, 18); Boot(c, 3, 6, 0x6a4028); Boot(c, 16, 22, 0x3a2a22); Boot(c, 20, 12, 0x8a6a40); c.Rect(18, 20, 12, 2, Tint(0x6a4a30)); },
        ["locksmith"] = c => { Post(c, 14, 6); c.Ellipse(6, 0, 12, 12, Tint(0xd8a83a)); Hole(c, 9, 3, 6, 6, true); c.Rect(10, 11, 4, 16, Tint(0xd8a83a)); c.Rect(14, 20, 5, 3, Tint(0xd8a83a)); c.Rect(14, 25, 4, 2, Tint(0xd8a83a)); c.Rect(6, 29, 20, 3, Tint(0x6a4a30)); },
        ["seams"] = c => { c.Rect(13, 20, 3, 10, Tint(0x6a4a30)); c.Rect(8, 29, 13, 3, Tint(0x6a4a30)); c.Rect(9, 7, 11, 14, Tint(0x8a4a6a)); c.Rect(7, 7, 15, 5, Tint(0x8a4a6a)); c.Rect(13, 3, 3, 4, Tint(0xe0c8a0)); c.Rect(14, 9, 1, 10, Tint(0xd8a83a)); c.Line(21, 12, 27, 24, Tint(0xe8c840)); },
        ["weaver"] = c => { Bolt(c, 1, 25, 0xa8402e); Bolt(c, 3, 18, 0x2f7f86); Bolt(c, 6, 11, 0xd8a83a); c.Rect(25, 6, 2, 26, Tint(0x6a4a30)); c.Rect(22, 6, 8, 2, Tint(0x6a4a30)); c.Rect(22, 8, 4, 12, Tint(0xc8c0a8)); },

        // Goods, water and the road.
        ["chandlery"] = c => { Coil(c, 1, 22); Coil(c, 14, 23); Coil(c, 3, 16); Post(c, 25, 8); c.Rect(21, 8, 7, 2, Tint(0x45474f)); Lantern(c, 18, 10); },
        ["netloft"] = c => { c.Rect(1, 5, 2, 27, Tint(0x6a4a30)); c.Rect(27, 5, 2, 27, Tint(0x6a4a30)); c.Rect(1, 5, 28, 2, Tint(0x8a6a48)); for (int i = 0; i < 6; i++) { c.Line(3 + (i * 4), 7, 3 + (i * 4) + 6, 26, Tint(0x9aa89a)); c.Line(3 + (i * 4) + 6, 7, 3 + (i * 4), 26, Tint(0x9aa89a)); } c.Ellipse(4, 24, 5, 5, Tint(0xa8402e)); c.Ellipse(18, 25, 5, 5, Tint(0xd8a83a)); },
        ["ferry"] = c => { c.Line(24, 31, 27, 3, Tint(0x8a6a48), 2); c.Ellipse(24, 0, 6, 10, Tint(0x8a6a48)); Ring(c, 3, 8); Crate(c, 1, 24, 18, 8); },
        ["surplus"] = c => { Jerrycan(c, 1, 18, 0x5a6a3a); Jerrycan(c, 11, 18, 0x5a6a3a); Jerrycan(c, 21, 20, 0x7a6a42); c.Rect(2, 14, 18, 4, Tint(0x8a8460)); c.Rect(2, 14, 18, 1, Tint(0xb0aa80)); },
        ["outfitter"] = c => { for (int i = 0; i < 20; i++) { c.Rect(15 - (i * 13 / 20), 12 + i, (i * 13 / 20 * 2) + 1, 1, Tint(0x4a7a52)); } c.Line(15, 12, 15, 31, Tint(0x2a4a32)); for (int i = 0; i < 12; i++) { c.Rect(15 - (i * 5 / 12), 20 + i, (i * 5 / 12 * 2) + 1, 1, Tint(0x201c18)); } c.Rect(14, 8, 2, 4, Tint(0x8a6a48)); c.Rect(24, 5, 2, 27, Tint(0x6a4a30)); c.Ellipse(21, 3, 8, 6, Tint(0xa8402e)); },
        ["fletcher"] = c => { c.Ellipse(3, 8, 20, 20, Tint(0xc8a860)); c.Ellipse(6, 11, 14, 14, Tint(0xe8e4d6)); c.Ellipse(9, 14, 8, 8, Tint(0xb02a28)); c.Line(13, 18, 25, 11, Tint(0x6a4a30)); c.Rect(24, 9, 3, 2, Tint(0xe8e4d6)); c.Line(13, 19, 24, 22, Tint(0x6a4a30)); c.Rect(23, 22, 3, 2, Tint(0x2f7f86)); c.Line(7, 27, 4, 31, Tint(0x6a4a30), 2); c.Line(19, 27, 22, 31, Tint(0x6a4a30), 2); },
        ["lamps"] = c => { c.Rect(1, 4, 28, 2, Tint(0x45474f)); Post(c, 3, 4); Post(c, 26, 4); Lantern(c, 5, 8); Lantern(c, 13, 11); Lantern(c, 21, 8); Jerrycan(c, 11, 22, 0x7a6a42); },

        // Words, trade and the watch.
        ["reading"] = c => { Crate(c, 5, 23, 20, 9); Books(c, 6, 22, 6); Books(c, 15, 22, 4); Books(c, 2, 31, 2); },
        ["charts"] = c => { Crate(c, 5, 21, 18, 11); for (int i = 0; i < 4; i++) { c.Rect(7 + (i * 4), 6 + (i % 2 * 3), 3, 15 - (i % 2 * 3), Tint(0xe8dcb0)); c.Rect(7 + (i * 4), 6 + (i % 2 * 3), 3, 2, Tint(0xa8402e)); } c.Ellipse(23, 24, 6, 6, Tint(0xd8a83a)); c.Set(25, 26, Tint(0x201c18)); },
        ["sparks"] = c => { c.Line(14, 1, 14, 31, Tint(0x8a8c90), 2); for (int i = 0; i < 4; i++) { c.Line(8 + i, 3 + (i * 4), 21 - i, 3 + (i * 4), Tint(0x8a8c90)); } c.Line(14, 6, 4, 31, Tint(0x45474f)); c.Line(15, 6, 26, 31, Tint(0x45474f)); c.Rect(16, 23, 12, 9, Tint(0x5a6a3a)); c.Rect(18, 25, 4, 4, Tint(0x201c18)); c.Set(25, 25, Tint(0x6ae060)); },
        ["backroom"] = c => { Crate(c, 2, 20, 16, 12); Crate(c, 14, 24, 14, 8); for (int y = 14; y < 23; y++) { c.Rect(1 + ((22 - y) / 2), y, 22 - (22 - y), 1, Tint(0x4a4650)); } c.Line(4, 22, 3, 28, Tint(0x4a4650), 2); c.Rect(21, 20, 3, 4, Tint(0xd8a83a)); c.Set(22, 19, Tint(0xd8a83a)); },
        ["post"] = c => { Post(c, 5, 2); c.Rect(7, 3, 16, 10, Tint(0x3e5a46)); c.Rect(9, 7, 12, 2, Tint(0xe8e4d6)); Post(c, 25, 14); c.Rect(10, 17, 18, 11, Tint(0x6a4a30)); c.Rect(12, 19, 6, 7, Tint(0xe8dcb0)); c.Rect(20, 19, 6, 5, Tint(0xe8dcb0)); c.Set(15, 19, Tint(0xb02a28)); c.Set(23, 19, Tint(0xb02a28)); },
        ["hall"] = c => { c.Line(20, 0, 20, 6, Tint(0x8a8c90)); c.Rect(15, 6, 11, 19, Tint(0xa8402e)); c.Rect(17, 8, 2, 15, Tint(0xd06048)); c.Rect(15, 11, 11, 2, Tint(0x6a2a1c)); c.Ellipse(1, 22, 10, 10, Tint(0xe8e4d6)); c.Rect(5, 25, 3, 3, Tint(0x201c18)); c.Rect(11, 29, 3, 3, Tint(0xd8a83a)); },
        ["sanctuary"] = c => { c.Rect(2, 26, 26, 6, Tint(0x8a8c90)); c.Rect(2, 26, 26, 1, Tint(0xb0b2b6)); c.Rect(7, 21, 16, 5, Tint(0x8a8c90)); Candle(c, 5, 18, 8); Candle(c, 11, 13, 8); Candle(c, 17, 16, 5); Candle(c, 23, 20, 6); },
        ["hollow"] = c => { c.Rect(1, 3, 28, 2, Tint(0x6a4a30)); Post(c, 2, 3); for (int i = 0; i < 4; i++) { c.Line(8 + (i * 6), 5, 8 + (i * 6), 10 + (i % 2 * 5), Tint(0x9a8a60)); c.Rect(6 + (i * 6), 11 + (i % 2 * 5), 4, 7, Tint(i % 2 == 0 ? 0x5a9a8a : 0x8a6aa8)); c.Set(7 + (i * 6), 13 + (i % 2 * 5), Tint(0xe8f0f0)); } c.Ellipse(11, 25, 9, 7, Tint(0xe0d8c0)); c.Set(13, 28, Tint(0x201c18)); c.Set(17, 28, Tint(0x201c18)); },
    };

    /// <summary>Returns the key of what a lived-in place sets out beside its door: the pot of the kitchen, the nets of the net loft, the anvil of the farrier. Each place has its own.</summary>
    public static string HomeGoods(string placeKey)
        => $"hgoods:{placeKey}";

    /// <summary>Returns whether a place has goods of its own to set out.</summary>
    public static bool HasHomeGoods(string placeKey)
        => goods.ContainsKey(placeKey);

    private static PixelCanvas PaintHomeGoods(string placeKey)
    {
        // A margin at the sides and top keeps the edge of the goods whole.
        PixelCanvas c = new(goodsWidth + 4, goodsHeight + 2);
        if (goods.TryGetValue(placeKey, out Action<PixelCanvas>? paint))
        {
            PixelCanvas drawing = new(goodsWidth, goodsHeight);
            paint(drawing);
            c.Blit(drawing, 2, 2);
            c.Outline(StreetPalette.OutlineWarm);
            // The shade the goods throw on the wall sets brown things apart from the brown boards behind them.
            c.Outline(new Color(0.04f, 0.03f, 0.07f, 0.55f), true);
        }

        return c;
    }

    private static Color Tint(int rgb)
        => StreetPalette.Hex(rgb);

    // Cuts a see-through hole, round or square, since drawing with a clear color changes nothing.
    private static void Hole(PixelCanvas c, int x, int y, int width, int height, bool round)
    {
        for (int row = 0; row < height; row++)
        {
            for (int column = 0; column < width; column++)
            {
                float dx = ((column + 0.5f) - (width / 2f)) / (width / 2f);
                float dy = ((row + 0.5f) - (height / 2f)) / (height / 2f);
                if (!round || (dx * dx) + (dy * dy) <= 1f)
                {
                    c.Put(x + column, y + row, Colors.Transparent);
                }
            }
        }
    }

    private static void Crate(PixelCanvas c, int x, int y, int width, int height)
    {
        c.Rect(x, y, width, height, Tint(0x8a6238));
        c.Rect(x, y, width, 1, Tint(0xb08a54));
        c.Rect(x, y + (height / 2), width, 1, Tint(0x5a3e24));
        c.Rect(x, y, 1, height, Tint(0x5a3e24));
        c.Rect(x + width - 1, y, 1, height, Tint(0x5a3e24));
    }

    private static void Table(PixelCanvas c, int x, int y, int width)
    {
        c.Rect(x, y, width, 3, Tint(0x8a6238));
        c.Rect(x, y, width, 1, Tint(0xb08a54));
        c.Rect(x + 2, y + 3, 2, goodsHeight - y - 3, Tint(0x5a3e24));
        c.Rect(x + width - 4, y + 3, 2, goodsHeight - y - 3, Tint(0x5a3e24));
    }

    private static void Barrel(PixelCanvas c, int x, int y, int width, int height)
    {
        c.Rect(x, y, width, height, Tint(0x8a6238));
        c.Rect(x, y, 2, height, Tint(0xb08a54));
        c.Rect(x + width - 2, y, 2, height, Tint(0x5a3e24));
        c.Rect(x, y + 2, width, 2, Tint(0x45474f));
        c.Rect(x, y + height - 4, width, 2, Tint(0x45474f));
    }

    private static void Sack(PixelCanvas c, int x, int y, int rgb)
    {
        c.Ellipse(x, y + 2, 11, goodsHeight - y - 2, Tint(rgb));
        c.Rect(x + 1, goodsHeight - 3, 9, 3, Tint(rgb).Shadowed(0.2f));
        c.Rect(x + 3, y, 5, 3, Tint(rgb));
        c.Rect(x + 3, y + 2, 5, 1, Tint(0x6a4a30));
    }

    private static void Pot(PixelCanvas c, int x, int y, int width, int height, int rgb)
    {
        c.Rect(x, y + 2, width, height - 2, Tint(rgb));
        c.Rect(x - 1, y + 1, width + 2, 2, Tint(rgb).Lightened(0.25f));
        c.Rect(x + 2, y + 4, 2, height - 6, Tint(rgb).Lightened(0.2f));
        c.Rect(x + (width / 2) - 1, y, 3, 1, Tint(rgb).Lightened(0.25f));
    }

    private static void Tripod(PixelCanvas c, int x)
    {
        c.Line(x, 5, x - 12, 31, Tint(0x45474f));
        c.Line(x, 5, x + 12, 31, Tint(0x45474f));
        c.Line(x, 5, x, 16, Tint(0x45474f));
    }

    private static void Flames(PixelCanvas c, int x, int bottom)
    {
        c.Rect(x - 1, bottom + 1, 11, 2, Tint(0x6a4a30));
        for (int i = 0; i < 4; i++)
        {
            int height = 2 + (i % 2 * 2);
            c.Rect(x + (i * 2), bottom - height + 1, 2, height, Tint(i % 2 == 0 ? 0xe86a28 : 0xffc040));
        }
    }

    private static void Steam(PixelCanvas c, int x, int y)
    {
        Color vapor = new(0.85f, 0.86f, 0.88f, 0.75f);
        c.Set(x, y, vapor);
        c.Set(x + 1, y - 2, vapor);
        c.Set(x, y - 4, vapor);
        c.Set(x + 1, y - 6, vapor);
    }

    private static void Mug(PixelCanvas c, int x, int y, int rgb)
    {
        c.Rect(x, y - 2, 4, 6, Tint(rgb));
        c.Set(x + 4, y - 1, Tint(rgb));
        c.Set(x + 4, y + 1, Tint(rgb));
    }

    private static void Heap(PixelCanvas c, int x, int y, int width, int rgb)
    {
        for (int i = 0; i + 3 <= width; i += 3)
        {
            c.Rect(x + i, y - 1 - (i % 2), 3, 3 + (i % 2), Tint(rgb));
            c.Set(x + i, y - 1 - (i % 2), Tint(rgb).Lightened(0.35f));
        }
    }

    private static void Frame(PixelCanvas c, int x, int y, int width)
    {
        c.Rect(x, y, width, 2, Tint(0x8a6238));
        c.Rect(x, y, 2, goodsHeight - y, Tint(0x5a3e24));
        c.Rect(x + width - 2, y, 2, goodsHeight - y, Tint(0x5a3e24));
    }

    private static void Ham(PixelCanvas c, int x, int y)
    {
        c.Line(x + 3, y - 3, x + 3, y, Tint(0x9a8a60));
        c.Ellipse(x, y, 7, 12, Tint(0xa84a40));
        c.Rect(x + 1, y + 3, 2, 5, Tint(0xd89080));
        c.Rect(x + 2, y + 11, 3, 3, Tint(0xe8dcc0));
    }

    private static void Sausage(PixelCanvas c, int x, int y)
    {
        for (int i = 0; i < 4; i++)
        {
            c.Ellipse(x, y + (i * 5), 4, 5, Tint(0x8a3a2c));
        }
    }

    private static void Hive(PixelCanvas c, int x, int y)
    {
        c.Rect(x, y + 3, 13, goodsHeight - y - 6, Tint(0xd8b25a));
        c.Rect(x - 1, y, 15, 3, Tint(0x8a6238));
        for (int row = y + 7; row < goodsHeight - 5; row += 4)
        {
            c.Rect(x, row, 13, 1, Tint(0x8a6a30));
        }

        c.Rect(x + 4, goodsHeight - 6, 5, 2, Tint(0x201c18));
        c.Rect(x + 1, goodsHeight - 3, 2, 3, Tint(0x5a3e24));
        c.Rect(x + 10, goodsHeight - 3, 2, 3, Tint(0x5a3e24));
    }

    private static void Sprout(PixelCanvas c, int x, int bottom, int height)
    {
        c.Rect(x + 1, bottom - height - 2, 1, height + 2, Tint(0x58a04a));
        c.Rect(x - 1, bottom - height - 2, 2, 2, Tint(0x7cc468));
        c.Rect(x + 2, bottom - height - 1, 2, 2, Tint(0x7cc468));
    }

    private static void Bundle(PixelCanvas c, int x, int y, int rgb)
    {
        c.Rect(x + 2, y - 2, 1, 4, Tint(0x9a8a60));
        for (int i = 0; i < 9; i++)
        {
            int half = 1 + (i / 3);
            c.Rect(x + 2 - Math.Min(2, half), y + 2 + i, (Math.Min(2, half) * 2) + 1, 1, Tint(rgb).Lightened(i % 2 * 0.15f));
        }
    }

    private static void Jar(PixelCanvas c, int x, int y, int rgb)
    {
        c.Rect(x, y + 1, 5, goodsHeight - 11 - y - 1, Tint(rgb));
        c.Rect(x + 1, y - 1, 3, 2, Tint(0x8a6238));
        c.Rect(x + 1, y + 3, 3, 2, Tint(0xe8e4d6));
    }

    private static void Carboy(PixelCanvas c, int x, int y, int rgb)
    {
        c.Ellipse(x, y + 4, 8, 17 - y + 4, Tint(rgb));
        c.Rect(x, y + 12, 8, Math.Max(1, 21 - y - 12), Tint(rgb));
        c.Rect(x + 3, y, 2, 5, Tint(rgb).Lightened(0.3f));
        c.Rect(x + 1, y + 7, 2, 5, Tint(rgb).Lightened(0.45f));
    }

    private static void Rifle(PixelCanvas c, int x, int y)
    {
        c.Rect(x, y, 2, 14, Tint(0x9aa2b0));
        c.Rect(x, y, 1, 14, Tint(0xd8dee8));
        c.Rect(x - 1, y + 14, 3, 12 - (y - 6), Tint(0xa06a3c));
    }

    private static void Jerrycan(PixelCanvas c, int x, int y, int rgb)
    {
        c.Rect(x, y + 2, 8, goodsHeight - y - 2, Tint(rgb));
        c.Rect(x + 1, y, 3, 2, Tint(rgb));
        c.Rect(x + 5, y, 2, 2, Tint(0x201c18));
        c.Line(x + 1, y + 4, x + 6, goodsHeight - 2, Tint(rgb).Lightened(0.25f));
    }

    private static void Post(PixelCanvas c, int x, int y)
        => c.Rect(x, y, 3, goodsHeight - y, Tint(0x6a4a30));

    private static void Tin(PixelCanvas c, int x, int y)
    {
        c.Rect(x, y, 8, 8, Tint(0xa0a8b4));
        c.Rect(x, y, 8, 1, Tint(0xd8dee8));
        c.Rect(x + 1, y + 1, 2, 7, Tint(0xc8ced8));
        c.Rect(x, y + 5, 8, 1, Tint(0x6a707c));
    }

    private static void Shoe(PixelCanvas c, int x, int y)
    {
        c.Ellipse(x, y, 8, 8, Tint(0x8a8c90));
        Hole(c, x + 2, y + 2, 4, 4, true);
        Hole(c, x + 2, y + 5, 4, 3, false);
    }

    private static void Tire(PixelCanvas c, int x, int y)
    {
        c.Rect(x + 1, y, 11, 8, Tint(0x25262c));
        c.Rect(x, y + 1, 13, 6, Tint(0x25262c));
        c.Rect(x + 3, y + 1, 7, 2, Tint(0x45474f));
    }

    private static void Wheel(PixelCanvas c, int x, int y)
    {
        c.Ellipse(x, y, 18, 18, Tint(0x25262c));
        c.Ellipse(x + 3, y + 3, 12, 12, Tint(0xa0a8b4));
        c.Ellipse(x + 5, y + 5, 8, 8, Tint(0x45474f));
        c.Rect(x + 8, y + 3, 2, 12, Tint(0xa0a8b4));
        c.Rect(x + 3, y + 8, 12, 2, Tint(0xa0a8b4));
    }

    private static void Boot(PixelCanvas c, int x, int y, int rgb)
    {
        c.Rect(x, y, 5, 8, Tint(rgb));
        c.Rect(x, y + 5, 9, 4, Tint(rgb));
        c.Rect(x, y + 9, 10, 1, Tint(0x201c18));
        c.Rect(x + 1, y + 1, 3, 1, Tint(rgb).Lightened(0.3f));
    }

    private static void Bolt(PixelCanvas c, int x, int y, int rgb)
    {
        c.Rect(x, y, 18, 7, Tint(rgb));
        c.Rect(x, y, 18, 1, Tint(rgb).Lightened(0.3f));
        c.Ellipse(x + 15, y, 5, 7, Tint(rgb).Shadowed(0.25f));
        c.Set(x + 17, y + 3, Tint(0xe8dcc0));
    }

    private static void Coil(PixelCanvas c, int x, int y)
    {
        c.Ellipse(x, y, 13, 9, Tint(0xc0a870));
        c.Ellipse(x + 2, y + 2, 9, 5, Tint(0x8a7444));
        c.Ellipse(x + 4, y + 3, 5, 3, Tint(0x45381e));
    }

    private static void Lantern(PixelCanvas c, int x, int y)
    {
        c.Rect(x + 2, y - 2, 1, 2, Tint(0x45474f));
        c.Rect(x, y, 5, 2, Tint(0x45474f));
        c.Rect(x, y + 2, 5, 5, Tint(0xd8b25a));
        c.Rect(x + 1, y + 3, 3, 3, Tint(0xf8e8a0));
        c.Rect(x, y + 7, 5, 2, Tint(0x45474f));
    }

    private static void Ring(PixelCanvas c, int x, int y)
    {
        c.Ellipse(x, y, 15, 15, Tint(0xd8502e));
        c.Rect(x + 6, y, 3, 15, Tint(0xe8e4d6));
        c.Rect(x, y + 6, 15, 3, Tint(0xe8e4d6));
        Hole(c, x + 4, y + 4, 7, 7, true);
    }

    private static void Candle(PixelCanvas c, int x, int y, int height)
    {
        c.Rect(x, y, 3, height, Tint(0xe8dcc0));
        c.Rect(x + 1, y - 3, 1, 3, Tint(0xffc040));
        c.Set(x + 1, y - 2, Tint(0xfff0a0));
    }

    private static void Books(PixelCanvas c, int x, int bottom, int count)
    {
        int[] colors = [0xa8402e, 0x2f7f86, 0xd8a83a, 0x5a6a3a, 0x6a4a86, 0xc8c0a8];
        for (int i = 0; i < count; i++)
        {
            int shift = i * 3 % 4;
            c.Rect(x + shift, bottom - ((i + 1) * 3), 8, 3, Tint(colors[i % colors.Length]));
            c.Rect(x + shift + 6, bottom - ((i + 1) * 3) + 1, 2, 1, Tint(0xe8e4d6));
        }
    }
}
