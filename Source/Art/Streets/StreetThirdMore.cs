namespace Markwardt.ZombieSurvival;

/// <summary>Painters of the third round of street props that fill the gaps the district audit found: city and school buses with liveries, delivery vans with company logos, a motorboat, utility poles with crossarms, sandwich boards, shopping carts, vending machines, scrap heaps and drinking fountains.</summary>
internal static class StreetThirdMore
{
    /// <summary>Maps prop ids to their painters.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator, int>> Painters = new()
    {
        ["city_bus"] = CityBus,
        ["delivery_van"] = DeliveryVan,
        ["motorboat"] = Motorboat,
        ["utility_pole"] = UtilityPole,
        ["sandwich_board"] = SandwichBoard,
        ["shopping_carts"] = ShoppingCarts,
        ["vending_pair"] = VendingPair,
        ["scrap_heap"] = ScrapHeap,
        ["water_fountain"] = WaterFountain,
    };

    /// <summary>The company logos of the delivery vans, one per look.</summary>
    public static readonly string[] Companies = ["FRESH MART", "SWIFT POST", "BLUE BEAR", "HALE PIPE", "DAILY NEWS", "PIZZA ROMA"];

    /// <summary>The bus liveries (body, stripe and line number) of the six looks.</summary>
    private static readonly (int Body, int Stripe, string Line)[] liveries =
    [
        (0xc8c0a8, 0x3a6aa0, "12"), (0xd8b028, 0x2a2a30, "SCHOOL"), (0x4a7a5a, 0xe8e4d8, "7"), (0xa83a34, 0xe8e4d8, "41"), (0xd8d4cc, 0xc03a34, "3"), (0x3a5882, 0xd8b028, "22"),
    ];

    private static readonly Color dirt = StreetPalette.Hex(0x5a4e3a);

    private static int Ground(PixelCanvas c)
        => c.Height - 1;

    private static void Wheel(PixelCanvas c, int cx, int gy, int d)
    {
        c.Ellipse(cx - (d / 2), gy - d + 1, d, d, StreetPalette.Soot);
        c.Ellipse(cx - (d / 2) + 2, gy - d + 3, d - 4, d - 4, StreetPalette.Steel.Dark);
        c.Set(cx - 1, gy - (d / 2), StreetPalette.Steel.Light);
    }

    public static void CityBus(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        (int body, int stripe, string line) = liveries[seed % liveries.Length];
        StreetRamp paint = StreetRamp.Of(StreetPalette.Hex(body).Mixed(dirt, 0.15f));
        StreetRamp band = StreetRamp.Hex(stripe);
        int w = c.Width - 3;
        c.Polygon([new(2, gy - 6), new(2, 8), new(6, 4), new(w - 12, 4), new(w - 2, 14), new(w, 22), new(w, gy - 6)], paint.Mid);
        c.Rect(4, 5, w - 18, 1, paint.Light);
        c.Rect(3, gy - 10, w - 2, 3, paint.Dark);
        c.Rect(3, 28, w - 4, 4, band.Mid);
        c.Rect(3, 28, w - 4, 1, band.Light);
        c.Rect(3, 31, w - 4, 1, band.Dark);
        for (int x = 8; x < w - 30; x += 18)
        {
            c.Rect(x, 10, 14, 13, StreetPalette.Glass.Dark);
            c.Rect(x, 10, 14, 1, StreetPalette.Glass.Light);
            c.Rect(x + 13, 10, 1, 13, paint.Dark);
            if (r.Randf() < 0.35f)
            {
                c.Line(x + 2, 12, x + 11, 20, StreetPalette.Glass.Deep, 1);
            }
        }

        c.Polygon([new(w - 26, 10), new(w - 14, 10), new(w - 5, 20), new(w - 26, 20)], StreetPalette.Glass.Dark);
        c.Rect(w - 26, 10, 12, 1, StreetPalette.Glass.Light);
        c.Rect(w - 28, 8, 1, 22, paint.Deep);
        c.Rect(w - 25, 25, 10, gy - 31, paint.Dark);
        c.Rect(w - 24, 26, 3, gy - 33, StreetPalette.Glass.Dark);
        c.Rect(w - 20, 26, 3, gy - 33, StreetPalette.Glass.Dark);
        c.Rect(10, 4, 28, 7, StreetPalette.Soot);
        PixelText.Draw(c, line, 12, 5, StreetPalette.Hex(0xe0c050));
        if (seed % 3 == 0)
        {
            StreetPaint.Blotch(c, 40, 16, 12, 3, StreetPalette.Soot, r, 0.9f);
        }

        c.Rect(w - 2, 30, 2, 4, StreetPalette.Hex(0xe8d890));
        c.Rect(0, gy - 6, w + 3, 3, StreetPalette.Iron.Deep);
        Wheel(c, 28, gy, 14);
        Wheel(c, w - 34, gy, 14);
        c.Outline(StreetPalette.Outline);
    }

    public static void DeliveryVan(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        Color[] bodies = [StreetPalette.Hex(0xd4d0c4), StreetPalette.Hex(0x3a5882), StreetPalette.Hex(0xd8d4cc), StreetPalette.Hex(0xe8e4d8), StreetPalette.Hex(0xc4c0b4), StreetPalette.Hex(0xb8483a)];
        StreetRamp body = StreetRamp.Of(bodies[seed % bodies.Length].Mixed(dirt, 0.15f));
        Color[] inks = [StreetPalette.Hex(0x3a8a4a), StreetPalette.Hex(0xe8c040), StreetPalette.Hex(0x7ab8e8), StreetPalette.Hex(0x2a4a8a), StreetPalette.Hex(0xc03a34), StreetPalette.Hex(0xe8e4d8)];
        string company = Companies[seed % Companies.Length];
        StreetVehicles.Van(c, r, seed, body, p =>
        {
            p.Rect(10, 10, 52, 22, body.Mid);
            p.Rect(10, 10, 52, 1, body.Light);
            p.Rect(10, 31, 52, 2, body.Dark);
            Color ink = inks[seed % inks.Length];
            p.Rect(12, 12, 48, 14, ink.Shadowed(0.25f));
            p.Rect(12, 12, 48, 1, ink);
            PixelText.DrawCentered(p, company.Length > 10 ? company[..10] : company, 36, 16, StreetPalette.Hex(0xf0ece0));
            p.Rect(18, 24, 36, 1, ink.Highlighted(0.3f));
            p.Rect(14, 28, 44, 2, ink);
            p.Rect(12, 11, 1, 22, body.Dark);
            p.Rect(61, 11, 1, 22, body.Dark);
        });
    }

    public static void Motorboat(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        StreetRamp hull = StreetRamp.Of(StreetPalette.CarPaints[(seed + 3) % StreetPalette.CarPaints.Length]);
        c.Polygon([new(2, gy - 16), new(10, gy - 3), new(70, gy - 3), new(c.Width - 2, gy - 18), new(c.Width - 2, gy - 20), new(2, gy - 20)], hull.Mid);
        c.Rect(2, gy - 20, c.Width - 4, 2, StreetPalette.Hex(0xe8e4d8));
        c.Rect(6, gy - 10, c.Width - 16, 2, hull.Dark);
        c.Rect(8, gy - 5, 60, 1, hull.Deep);
        c.Polygon([new(26, gy - 22), new(30, gy - 34), new(50, gy - 34), new(54, gy - 22)], StreetPalette.Glass.Dark);
        c.Rect(26, gy - 22, 28, 2, StreetPalette.Hex(0xe8e4d8));
        c.Line(30, gy - 34, 50, gy - 34, StreetPalette.Glass.Light, 1);
        c.Rect(5, gy - 30, 8, 10, StreetPalette.IronDark.Mid);
        c.Rect(4, gy - 14, 4, 12, StreetPalette.IronDark.Mid);
        if (seed % 2 == 0)
        {
            c.Line(58, gy - 22, 58, gy - 44, StreetPalette.Steel.Mid, 1);
            c.Rect(58, gy - 44, 4, 3, StreetPalette.Hex(0xc03a34));
        }

        for (int i = 0; i < 8; i++)
        {
            c.Set(r.RandiRange(10, c.Width - 10), r.RandiRange(gy - 18, gy - 6), StreetPalette.RustDeep.Light);
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void UtilityPole(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        StreetRamp wood = StreetPalette.Wood;
        int mid = c.Width / 2;
        c.Rect(mid - 2, 6, 4, gy - 6, wood.Mid);
        c.Rect(mid - 2, 6, 1, gy - 6, wood.Light);
        c.Rect(mid + 1, 6, 1, gy - 6, wood.Dark);
        c.Rect(1, 8, c.Width - 2, 3, wood.Dark);
        c.Rect(1, 8, c.Width - 2, 1, wood.Mid);
        c.Rect(c.Width / 4 - 1, 16, c.Width / 2 + 2, 2, wood.Dark);
        foreach (int x in new[] { 2, 6, c.Width - 4, c.Width - 8 })
        {
            c.Rect(x, 4, 2, 4, StreetPalette.Hex(0x7a9a8a));
        }

        if (seed % 2 == 0)
        {
            StreetPaint.Cyl(c, mid + 3, 24, 7, 14, StreetPalette.IronDark);
            c.Rect(mid + 2, 24, 9, 2, StreetPalette.Iron.Dark);
        }

        c.Rect(mid - 3, gy - 28, 6, 2, StreetPalette.Hex(0xc8c0a0));
        c.Rect(mid - 4, gy - 4, 8, 4, StreetPalette.Concrete.Dark);
        c.Outline(StreetPalette.Outline);
    }

    public static void SandwichBoard(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        string[] lines = ["OPEN", "SALE", "FOOD", "EXIT", "HELP", "LOST"];
        Color ink = new[] { StreetPalette.Hex(0xe8e4d8), StreetPalette.Hex(0xe0c050), StreetPalette.Hex(0xd88a8a) }[seed % 3];
        c.Polygon([new(2, 3), new(c.Width - 3, 3), new(c.Width - 1, gy), new(0, gy)], StreetPalette.Wood.Mid);
        c.Rect(3, 5, c.Width - 6, gy - 7, StreetPalette.Hex(0x3a4e46));
        c.Rect(3, 5, c.Width - 6, 1, StreetPalette.Hex(0x6a7e74));
        c.Rect(3, 5, 1, gy - 7, StreetPalette.Hex(0x4e645a));
        PixelText.DrawCentered(c, lines[seed % lines.Length], c.Width / 2, 9, ink);
        c.Rect(4, 17, c.Width - 8, 1, ink.Shadowed(0.3f));
        c.Rect(5, 19, c.Width - 10, 1, ink.Shadowed(0.4f));
        c.Outline(StreetPalette.Outline);
    }

    private static void Cart(PixelCanvas c, int x, int gy, bool tipped)
    {
        StreetRamp steel = StreetPalette.Steel;
        Color handle = StreetPalette.Hex(0xc03a34);
        if (tipped)
        {
            c.Polygon([new(x, gy - 6), new(x + 20, gy - 13), new(x + 23, gy - 5), new(x + 4, gy - 2)], steel.Dark);
            for (int i = 0; i < 5; i++)
            {
                c.Line(x + 3 + (i * 4), gy - 6 - i, x + 5 + (i * 4), gy - 3, steel.Light, 1);
            }

            c.Line(x, gy - 6, x + 20, gy - 13, steel.Glint, 1);
            c.Rect(x - 3, gy - 8, 4, 2, handle);
            c.Ellipse(x + 20, gy - 12, 5, 5, StreetPalette.Rubber.Mid);
            c.Ellipse(x + 8, gy - 14, 5, 5, StreetPalette.Rubber.Mid);
            return;
        }

        c.Polygon([new(x + 1, gy - 20), new(x + 21, gy - 20), new(x + 18, gy - 10), new(x + 4, gy - 10)], steel.Dark);
        for (int i = 0; i < 5; i++)
        {
            c.Line(x + 3 + (i * 4), gy - 19, x + 5 + (i * 3), gy - 11, steel.Light, 1);
        }

        c.Line(x + 3, gy - 15, x + 19, gy - 15, steel.Mid, 1);
        c.Rect(x + 1, gy - 21, 21, 1, steel.Glint);
        c.Rect(x + 1, gy - 20, 21, 1, steel.Light);
        c.Rect(x + 4, gy - 10, 15, 1, steel.Mid);
        c.Line(x + 21, gy - 21, x + 23, gy - 26, steel.Mid, 1);
        c.Rect(x + 22, gy - 28, 4, 2, handle);
        c.Line(x + 6, gy - 9, x + 5, gy - 6, steel.Dark, 1);
        c.Line(x + 17, gy - 9, x + 18, gy - 6, steel.Dark, 1);
        c.Ellipse(x + 3, gy - 5, 5, 5, StreetPalette.Rubber.Mid);
        c.Ellipse(x + 16, gy - 5, 5, 5, StreetPalette.Rubber.Mid);
        c.Set(x + 5, gy - 3, steel.Glint);
        c.Set(x + 18, gy - 3, steel.Glint);
    }

    public static void ShoppingCarts(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        Cart(c, 0, gy, false);
        Cart(c, 10, gy, false);
        Cart(c, 24, gy - 1, seed % 2 == 0);
        Cart(c, 27, gy, false);
        c.Outline(StreetPalette.Outline);
    }

    // Nothing is left to take from a double machine: each side is sold out or was broken into long ago.
    private static void Machine(PixelCanvas c, int x, int gy, StreetRamp body, RandomNumberGenerator r, bool broken)
    {
        StreetPaint.Slab(c, x, 4, 24, gy - 4, body);
        Rect2I window = new(x + 3, 8, 14, gy - 22);
        Rect2I bin = new(x + 3, gy - 12, 14, 8);
        c.Rect(window.Position.X - 1, window.Position.Y - 1, window.Size.X + 2, window.Size.Y + 2, StreetPalette.Iron.Dark);
        c.Rect(x + 18, 10, 4, 14, StreetPalette.Iron.Dark);
        c.Rect(x + 19, 12, 2, 2, StreetPalette.Hex(broken ? 0x4a2a28 : 0xc03a34));
        c.Rect(x + 19, 17, 2, 1, StreetPalette.Steel.Mid);
        c.Rect(x + 19, 20, 2, 1, StreetPalette.Steel.Mid);
        c.Rect(bin.Position.X, bin.Position.Y, bin.Size.X, bin.Size.Y, StreetPalette.Soot);
        c.Rect(bin.Position.X, bin.Position.Y, bin.Size.X, 1, StreetPalette.Iron.Mid);
        int seed = r.RandiRange(0, 900) + x;
        if (broken)
        {
            VendingArt.Smashed(c, window, bin, seed);
        }
        else
        {
            VendingArt.Stock(c, window, seed, soldOut: true);
        }
    }

    public static void VendingPair(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        Machine(c, 0, gy, StreetRamp.Hex(new[] { 0xa83a34, 0x3a6aa0, 0x4a7a5a }[seed % 3]), r, VendingRules.PairBroken(seed, 0));
        Machine(c, 26, gy, StreetRamp.Hex(new[] { 0x3a6aa0, 0xd8b028, 0xa83a34 }[seed % 3]), r, VendingRules.PairBroken(seed, 1));
        // Shards under whichever front was broken.
        for (int machine = 0; machine < 2; machine++)
        {
            if (VendingRules.PairBroken(seed, machine))
            {
                int x = machine * 26;
                c.Line(x + 3, gy - 1, x + 5, gy - 2, StreetPalette.Glass.Light);
                c.Line(x + 11, gy - 1, x + 12, gy - 1, StreetPalette.Glass.Light);
                c.Line(x + 16, gy - 2, x + 18, gy - 1, StreetPalette.Glass.Mid);
            }
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void ScrapHeap(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        c.Polygon([new(0, gy - 1), new(6, gy - 14), new(20, gy - 22), new(34, gy - 28), new(48, gy - 18), new(c.Width - 2, gy - 1)], StreetPalette.RustDeep.Mid);
        for (int i = 0; i < 22; i++)
        {
            int x = r.RandiRange(2, c.Width - 12);
            int y = gy - r.RandiRange(2, 24);
            Color col = new[] { StreetPalette.Rust.Mid, StreetPalette.Steel.Dark, StreetPalette.Iron.Mid, StreetPalette.Rust.Light, StreetPalette.IronDark.Mid }[r.RandiRange(0, 4)];
            int width = r.RandiRange(3, 10);
            int height = r.RandiRange(1, 3);
            // Only scraps with something of the heap under them, so none hangs in the air beside it.
            if (c.Get(x + (width / 2), y + height).A > 0.5f)
            {
                c.Rect(x, y, width, height, col);
            }
        }

        c.Line(30, gy - 27, 37, gy - 34, StreetPalette.Steel.Mid, 1);
        c.Line(12, gy - 18, 6, gy - 28, StreetPalette.Iron.Light, 1);
        c.Ellipse(40, gy - 14, 12, 12, StreetPalette.Soot);
        c.Ellipse(44, gy - 10, 4, 4, StreetPalette.Steel.Dark);
        c.Outline(StreetPalette.Outline);
    }

    public static void WaterFountain(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        StreetRamp paint = StreetRamp.Of(new[] { StreetPalette.Hex(0x3a6aa0), StreetPalette.Hex(0x4a7a5a), StreetPalette.Hex(0xb08a3c) }[seed % 3]);
        StreetPaint.Cyl(c, 4, 12, 7, gy - 12, paint);
        StreetPaint.Slab(c, 1, gy - 5, 13, 5, StreetPalette.Concrete);
        StreetPaint.Slab(c, 0, 6, 15, 7, StreetPalette.Steel);
        c.Rect(2, 7, 11, 3, StreetPalette.Hex(0x2e4252));
        c.Rect(3, 7, 4, 1, StreetPalette.Glass.Light);
        c.Rect(11, 1, 3, 6, StreetPalette.Steel.Mid);
        c.Rect(11, 1, 1, 5, StreetPalette.Steel.Light);
        c.Rect(8, 2, 3, 1, StreetPalette.Steel.Mid);
        c.Set(8, 3, StreetPalette.Glass.Light);
        c.Set(6, 11, StreetPalette.Rust.Mid);
        c.Outline(StreetPalette.Outline);
    }
}
