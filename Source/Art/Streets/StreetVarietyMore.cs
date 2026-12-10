namespace Markwardt.ZombieSurvival;

/// <summary>Painters of the second round of street props, added where the district audit found the sidewalks empty: mailboxes, picket fences, toys and wheelie bins in the Suburbs; bus shelters, hot dog carts, cash machines and advertising billboards in the cities; wheelchairs and hazard drums in the Medical District; jerry cans, razor wire and ammunition pallets in the Military Reserve; cable spools, pipe stacks and forklifts in the Industrial Zone; boats, nets and fish crates on the Waterfront; wells and hay carts in Old Town. Every base spans its foot width.</summary>
internal static class StreetVarietyMore
{
    /// <summary>Maps prop ids to their painters.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator, int>> Painters = new()
    {
        ["mailbox_row"] = MailboxRow,
        ["picket_fence"] = PicketFence,
        ["kid_toys"] = KidToys,
        ["wheelie_bins"] = WheelieBins,
        ["for_sale_sign"] = ForSaleSign,
        ["bus_shelter"] = BusShelter,
        ["hotdog_cart"] = HotdogCart,
        ["atm_kiosk"] = AtmKiosk,
        ["billboard_ads"] = BillboardAds,
        ["wheelchair_st"] = WheelchairStreet,
        ["hazard_drums"] = HazardDrums,
        ["jerry_cans"] = JerryCans,
        ["razor_wire"] = RazorWire,
        ["ammo_pallet"] = AmmoPallet,
        ["big_spool"] = BigSpool,
        ["pipe_pile"] = PipePile,
        ["forklift"] = Forklift,
        ["rowboat_hull"] = RowboatHull,
        ["net_pile"] = NetPile,
        ["fish_crates"] = FishCrates,
        ["stone_well"] = StoneWell,
        ["hay_cart"] = HayCart,
    };

    private static readonly Color[] paints = [StreetPalette.Hex(0xb8483a), StreetPalette.Hex(0x3a6aa0), StreetPalette.Hex(0x4a8a5a), StreetPalette.Hex(0xd0a83c), StreetPalette.Hex(0x8a5aa8)];

    private static int Bottom(PixelCanvas c)
        => c.Height - 1;

    private static void Mailbox(PixelCanvas c, int x, int b, StreetRamp body)
    {
        c.Rect(x + 3, b - 12, 2, 12, StreetPalette.WoodGrey.Mid);
        c.Rect(x + 3, b - 12, 1, 12, StreetPalette.WoodGrey.Light);
        StreetPaint.Slab(c, x, b - 20, 8, 8, body);
        c.Rect(x + 1, b - 19, 6, 1, body.Glint);
        c.Rect(x + 7, b - 24, 1, 5, StreetPalette.Hex(0xc03a34));
    }

    public static void MailboxRow(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int b = Bottom(c);
        Mailbox(c, 0, b, StreetRamp.Of(paints[seed % paints.Length]));
        Mailbox(c, 13, b, StreetRamp.Hex(0x4a4c5a));
        Mailbox(c, 26, b, StreetRamp.Of(paints[(seed + 2) % paints.Length]));
        c.Outline(StreetPalette.Outline);
    }

    public static void PicketFence(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int b = Bottom(c);
        StreetRamp white = StreetRamp.Hex(0xd8d4c8);
        c.Rect(0, b - 15, c.Width, 2, white.Dark);
        c.Rect(0, b - 8, c.Width, 2, white.Dark);
        for (int x = 0; x < c.Width - 3; x += 5)
        {
            int h = 18 - (r.RandiRange(0, 1) * (seed % 2 == 0 ? 1 : 0)) - (x % 15 == 0 ? 2 : 0);
            c.Rect(x, b - h, 4, h, white.Mid);
            c.Rect(x, b - h, 1, h, white.Light);
            c.Rect(x + 3, b - h, 1, h, white.Dark);
            c.Set(x + 1, b - h - 1, white.Light);
            c.Set(x + 2, b - h - 1, white.Mid);
        }

        for (int i = 0; i < 6; i++)
        {
            c.Set(r.RandiRange(0, c.Width - 1), r.RandiRange(b - 16, b - 2), StreetPalette.Hex(0x8a8a78));
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void KidToys(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int b = Bottom(c);
        StreetRamp red = StreetRamp.Of(paints[seed % paints.Length]);
        StreetPaint.Disc(c, 1, b - 11, 11, 11, StreetPalette.Rubber);
        c.Ellipse(4, b - 8, 5, 5, red.Mid);
        StreetPaint.Disc(c, 13, b - 6, 7, 6, StreetPalette.Rubber);
        c.Line(6, b - 6, 11, b - 14, red.Mid, 2);
        c.Rect(8, b - 17, 7, 2, StreetPalette.Rubber.Light);
        c.Rect(15, b - 12, 2, 7, red.Dark);
        StreetPaint.Disc(c, 16, b - 9, 8, 8, StreetRamp.Of(paints[(seed + 1) % paints.Length]));
        c.Outline(StreetPalette.Outline);
    }

    public static void WheelieBins(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int b = Bottom(c);
        StreetRamp green = StreetRamp.Hex(0x3a6a44);
        StreetRamp blue = StreetRamp.Hex(0x3a5a8a);
        StreetPaint.Slab(c, 1, b - 26, 17, 26, green);
        c.Rect(0, b - 28, 19, 3, green.Light);
        c.Rect(7, b - 20, 5, 1, green.Deep);
        StreetPaint.Slab(c, 21, b - 24, 16, 24, blue);
        c.Rect(20, b - 26, 18, 3, blue.Light);
        c.Rect(26, b - 18, 5, 1, blue.Deep);
        c.Rect(3, b - 2, 3, 2, StreetPalette.Rubber.Mid);
        c.Rect(30, b - 2, 3, 2, StreetPalette.Rubber.Mid);
        if (seed % 2 == 0)
        {
            c.Rect(14, b - 30, 5, 3, StreetPalette.Hex(0xd8d0b8));
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void ForSaleSign(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int b = Bottom(c);
        c.Rect(3, b - 14, 2, 14, StreetPalette.WoodGrey.Mid);
        StreetPaint.Slab(c, 0, b - 28, 16, 14, StreetRamp.Hex(0xe0dcd0));
        c.Rect(2, b - 26, 12, 3, StreetPalette.Hex(0xc03a34));
        c.Rect(3, b - 21, 9, 1, StreetPalette.Hex(0x4a4a58));
        c.Rect(3, b - 19, 7, 1, StreetPalette.Hex(0x4a4a58));
        c.Rect(0, b - 16, 16, 1, StreetPalette.Hex(0x9a9486));
        c.Rect(5, b - 14, 6, 2, StreetPalette.Hex(0xc8c0a8));
        c.Outline(StreetPalette.Outline);
    }

    public static void BusShelter(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int b = Bottom(c);
        StreetRamp frame = StreetRamp.Hex(0x4a5260);
        StreetPaint.Slab(c, 0, 2, c.Width, 5, frame);
        c.Rect(2, 7, 3, b - 7, frame.Mid);
        c.Rect(c.Width - 5, 7, 3, b - 7, frame.Mid);
        c.Rect(5, 9, c.Width - 10, b - 22, StreetPalette.Glass.Dark);
        for (int x = 8; x < c.Width - 10; x += 9)
        {
            c.Rect(x, 11, 4, 1, StreetPalette.Glass.Glint);
            c.Rect(x + 1, 12, 2, 1, StreetPalette.Glass.Light);
        }

        StreetRamp ad = StreetRamp.Of(paints[seed % paints.Length]);
        StreetPaint.Slab(c, c.Width - 24, 12, 18, b - 38, ad);
        c.Rect(c.Width - 21, 15, 12, 2, ad.Glint);
        c.Rect(c.Width - 21, 20, 8, 1, ad.Light);
        c.Ellipse(c.Width - 18, 24, 6, 6, StreetPalette.Hex(0xe8d8b8));
        StreetPaint.Slab(c, 10, b - 14, 28, 3, StreetPalette.Wood);
        c.Rect(12, b - 11, 2, 11, frame.Dark);
        c.Rect(34, b - 11, 2, 11, frame.Dark);
        c.Rect(2, b - 2, c.Width - 4, 2, frame.Deep);
        c.Outline(StreetPalette.Outline);
    }

    public static void HotdogCart(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int b = Bottom(c);
        StreetRamp body = StreetRamp.Of(paints[(seed + 3) % paints.Length]);
        StreetPaint.Slab(c, 3, b - 20, 38, 15, body);
        c.Rect(5, b - 17, 34, 2, body.Glint);
        c.Rect(6, b - 13, 12, 6, StreetPalette.Soot);
        c.Rect(7, b - 12, 10, 1, StreetPalette.Hex(0xc87a50));
        StreetPaint.Slab(c, 22, b - 25, 14, 5, StreetPalette.Steel);
        for (int i = 0; i < 9; i++)
        {
            int half = (int)(MathF.Sqrt(1f - (((8f - i) / 9f) * ((8f - i) / 9f))) * 19f);
            for (int x = 22 - half; x <= 22 + half; x++)
            {
                c.Set(x, b - 42 + i, (((x + 40) / 5) % 2 == 0) ? StreetPalette.Hex(0xc8483a) : StreetPalette.Hex(0xe8e4d8));
            }
        }

        c.Rect(21, b - 34, 2, 14, StreetPalette.Steel.Mid);
        StreetPaint.Disc(c, 7, b - 9, 10, 10, StreetPalette.Rubber);
        StreetPaint.Disc(c, 31, b - 9, 10, 10, StreetPalette.Rubber);
        c.Outline(StreetPalette.Outline);
    }

    public static void AtmKiosk(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int b = Bottom(c);
        StreetRamp body = StreetRamp.Hex(0x5a6070);
        StreetPaint.Slab(c, 1, 4, c.Width - 2, b - 4, body);
        c.Rect(3, 7, c.Width - 6, 12, StreetPalette.Soot);
        c.Rect(5, 9, c.Width - 10, 8, StreetPalette.Hex(0x264a56));
        c.Rect(6, 10, 6, 1, StreetPalette.Hex(0x6aa0a8));
        for (int i = 0; i < 6; i++)
        {
            c.Rect(5 + ((i % 3) * 5), 23 + ((i / 3) * 3), 3, 2, StreetPalette.Steel.Light);
        }

        c.Rect(5, 33, c.Width - 10, 3, StreetPalette.Soot);
        c.Rect(0, 0, c.Width, 4, StreetPalette.Hex(0x3a6aa0));
        c.Rect(3, 1, 8, 1, StreetPalette.Hex(0xe8e4d8));
        c.Outline(StreetPalette.Outline);
    }

    private static readonly string[] adBrands = ["COLA", "BURGER", "LOTTO", "JEANS", "SMILE", "GAS 99", "VOTE", "RADIO"];

    // Two lines that suit each brand, so no board tells people to drink a lottery ticket.
    private static readonly string[][] adSlogans = [["DRINK UP", "TRY IT"], ["EAT FRESH", "OPEN 24H"], ["YOU WIN", "TRY IT"], ["TRY IT", "BE SEEN"], ["BE SEEN", "CALL NOW"], ["OPEN 24H", "LOW RATES"], ["BE SEEN", "CALL NOW"], ["CALL NOW", "OPEN 24H"]];

    private static string Slogan(int seed)
        => adSlogans[seed % adBrands.Length][(seed / adBrands.Length) % 2];

    private static void AdText(PixelCanvas c, RandomNumberGenerator r, int seed, int x, StreetRamp ad)
    {
        string brand = adBrands[seed % adBrands.Length];
        int room = c.Width - 6 - x;
        int scale = PixelText.Measure(brand, 2) <= room ? 2 : 1;
        int width = PixelText.Measure(brand, scale);
        int centre = x + (room / 2);
        PixelText.DrawCentered(c, brand, centre, scale == 2 ? 12 : 16, ad.Glint, scale);
        PixelText.DrawCentered(c, Slogan(seed), centre, 28, ad.Light);
        c.Rect(centre - (width / 2), 24, width, 1, ad.Dark);
    }

    public static void BillboardAds(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int b = Bottom(c);
        StreetRamp frame = StreetRamp.Hex(0x3a3c48);
        c.Rect(8, 44, 5, b - 44, frame.Mid);
        c.Rect(c.Width - 13, 44, 5, b - 44, frame.Mid);
        c.Rect(6, b - 3, 9, 3, frame.Dark);
        c.Rect(c.Width - 15, b - 3, 9, 3, frame.Dark);
        StreetPaint.Slab(c, 0, 2, c.Width, 44, frame);
        StreetRamp ad = StreetRamp.Of(paints[seed % paints.Length]);
        c.Rect(3, 5, c.Width - 6, 38, ad.Mid);
        c.Rect(3, 5, c.Width - 6, 1, ad.Glint);
        switch (seed % 3)
        {
            case 0:
                c.Ellipse(8, 12, 22, 22, StreetPalette.Hex(0xe8c8a0));
                c.Rect(14, 20, 3, 3, StreetPalette.Soot);
                c.Rect(22, 20, 3, 3, StreetPalette.Soot);
                c.Rect(15, 27, 10, 2, StreetPalette.Hex(0xc03a34));
                AdText(c, r, seed, 36, ad);
                break;
            case 1:
                c.Rect(8, 10, 14, 26, StreetPalette.Hex(0xc03a34));
                c.Rect(8, 10, 14, 4, StreetPalette.Hex(0xd8d0b8));
                c.Rect(10, 18, 10, 6, StreetPalette.Hex(0xe8e4d8));
                AdText(c, r, seed, 28, ad);
                break;
            default:
                PixelText.DrawCentered(c, adBrands[seed % adBrands.Length], c.Width / 2, 8, ad.Glint, 2);
                PixelText.DrawCentered(c, Slogan(seed), c.Width / 2, 20, ad.Light);
                for (int i = 0; i < 4; i++)
                {
                    StreetPaint.Slab(c, 8 + (i * 17), 26, 13, 12, StreetRamp.Of(paints[(seed + i) % paints.Length]));
                }

                break;
        }

        StreetTags.Weather(c, seed % 8);
        c.Outline(StreetPalette.Outline);
    }

    public static void WheelchairStreet(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int b = Bottom(c);
        StreetRamp steel = StreetPalette.Steel;
        StreetPaint.Disc(c, 1, b - 17, 17, 17, StreetPalette.Rubber);
        c.Ellipse(4, b - 14, 11, 11, steel.Dark);
        c.Ellipse(8, b - 10, 3, 3, steel.Glint);
        StreetPaint.Disc(c, 15, b - 5, 5, 5, StreetPalette.Rubber);
        c.Rect(5, b - 20, 12, 3, StreetPalette.Hex(0x3a4a6a));
        c.Rect(3, b - 30, 3, 14, steel.Mid);
        c.Rect(3, b - 30, 6, 2, steel.Light);
        c.Rect(5, b - 28, 4, 8, StreetPalette.Hex(0x3a4a6a));
        c.Outline(StreetPalette.Outline);
    }

    public static void HazardDrums(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int b = Bottom(c);
        StreetRamp yellow = StreetRamp.Hex(0xc8a828);
        for (int i = 0; i < 3; i++)
        {
            int x = i * 11;
            int h = i == 1 ? 22 : 20;
            StreetPaint.Cyl(c, x, b - h, 12, h, i == 2 ? StreetRamp.Hex(0x4a6a8a) : yellow);
            c.Rect(x, b - h + 3, 12, 1, StreetPalette.Soot);
            c.Rect(x, b - 4, 12, 1, StreetPalette.Soot);
            c.Rect(x + 4, b - h + 8, 4, 4, StreetPalette.Soot);
            c.Set(x + 6, b - h + 10, yellow.Glint);
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void JerryCans(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int b = Bottom(c);
        StreetRamp olive = StreetRamp.Hex(0x5a6a3a);
        for (int i = 0; i < 3; i++)
        {
            int x = i * 9;
            int y = b - 16 - (i == 1 ? 7 : 0);
            if (i == 1)
            {
                StreetPaint.Slab(c, x, b - 8, 10, 8, olive);
            }

            StreetPaint.Slab(c, x, y, 10, i == 1 ? 8 : 16, i == 2 ? StreetRamp.Hex(0x8a3a30) : olive);
            c.Rect(x + 6, y - 2, 3, 2, olive.Dark);
            c.Rect(x + 2, y + 3, 5, 1, olive.Deep);
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void RazorWire(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int b = Bottom(c);
        for (int x = 2; x < c.Width - 2; x += 18)
        {
            StreetPaint.Slab(c, x, b - 22, 3, 22, StreetPalette.Iron);
        }

        c.Rect(2, b - 3, c.Width - 4, 2, StreetPalette.Iron.Deep);
        for (int row = 0; row < 3; row++)
        {
            int y = b - 17 + (row * 6);
            for (int x = 3; x < c.Width - 8; x += 6)
            {
                c.Line(x, y - 3, x + 3, y + 3, StreetPalette.Steel.Mid);
                c.Line(x + 3, y + 3, x + 6, y - 3, StreetPalette.Steel.Dark);
                c.Set(x, y - 4, StreetPalette.Steel.Glint);
            }
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void AmmoPallet(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int b = Bottom(c);
        c.Rect(0, b - 5, c.Width, 5, StreetPalette.WoodGrey.Mid);
        for (int x = 3; x < c.Width - 3; x += 10)
        {
            c.Rect(x, b - 5, 3, 5, StreetPalette.WoodDark.Mid);
        }

        StreetRamp olive = StreetRamp.Hex(0x5a6040);
        StreetPaint.Slab(c, 1, b - 18, 21, 13, olive);
        StreetPaint.Slab(c, 23, b - 18, 22, 13, StreetRamp.Hex(0x6a6a48));
        StreetPaint.Slab(c, 8, b - 30, 24, 12, StreetRamp.Hex(0x4a5238));
        c.Rect(4, b - 14, 7, 2, StreetPalette.Hex(0xd0b030));
        c.Rect(27, b - 14, 8, 2, StreetPalette.Hex(0xd0b030));
        c.Rect(12, b - 26, 9, 2, StreetPalette.Hex(0xd0b030));
        c.Outline(StreetPalette.Outline);
    }

    public static void BigSpool(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int b = Bottom(c);
        StreetRamp wood = StreetPalette.Wood;
        StreetPaint.Disc(c, 1, b - 32, 32, 32, wood);
        c.Ellipse(11, b - 22, 12, 12, wood.Deep);
        c.Ellipse(14, b - 19, 6, 6, StreetPalette.Soot);
        for (int i = 0; i < 6; i++)
        {
            double a = i * Math.PI / 3;
            c.Set(17 + (int)(Math.Cos(a) * 11), (b - 16) + (int)(Math.Sin(a) * 11), wood.Dark);
        }

        c.Rect(10, b - 8, 14, 7, StreetRamp.Hex(0x2a2a30).Mid);
        c.Rect(10, b - 8, 14, 1, StreetPalette.Iron.Light);
        c.Outline(StreetPalette.Outline);
    }

    public static void PipePile(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int b = Bottom(c);
        StreetRamp[] tones = [StreetPalette.Rust, StreetPalette.Steel, StreetRamp.Hex(0x6a6a70)];
        for (int row = 0; row < 3; row++)
        {
            int count = 5 - row;
            int x0 = row * 5;
            for (int i = 0; i < count; i++)
            {
                StreetPaint.Disc(c, x0 + (i * 11), b - 10 - (row * 9), 10, 10, tones[(i + row + seed) % 3]);
                c.Ellipse(x0 + (i * 11) + 3, b - 7 - (row * 9), 4, 4, StreetPalette.Soot);
            }
        }

        c.Rect(0, b - 2, c.Width, 2, StreetPalette.WoodDark.Mid);
        c.Outline(StreetPalette.Outline);
    }

    public static void Forklift(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int b = Bottom(c);
        StreetRamp body = StreetRamp.Hex(0xd0a020);
        StreetPaint.Slab(c, 24, b - 22, 34, 16, body);
        StreetPaint.Slab(c, 40, b - 40, 16, 20, StreetPalette.IronDark);
        c.Rect(42, b - 38, 12, 14, StreetPalette.Glass.Dark);
        c.Rect(26, b - 24, 30, 2, body.Glint);
        c.Rect(38, b - 46, 20, 2, StreetPalette.Iron.Mid);
        c.Rect(40, b - 44, 2, 4, StreetPalette.Iron.Dark);
        c.Rect(54, b - 44, 2, 4, StreetPalette.Iron.Dark);
        c.Rect(8, b - 44, 3, 44, StreetPalette.Iron.Mid);
        c.Rect(13, b - 44, 3, 44, StreetPalette.Iron.Mid);
        c.Rect(4, b - 3, 22, 3, StreetPalette.Steel.Mid);
        c.Rect(18, b - 34, 5, 2, StreetPalette.RustDeep.Mid);
        StreetPaint.Disc(c, 28, b - 12, 14, 12, StreetPalette.Rubber);
        StreetPaint.Disc(c, 48, b - 10, 12, 10, StreetPalette.Rubber);
        c.Outline(StreetPalette.Outline);
    }

    public static void RowboatHull(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int b = Bottom(c);
        StreetRamp hull = StreetRamp.Of(paints[seed % paints.Length]);
        for (int x = 0; x < c.Width - 2; x++)
        {
            float t = (x + 1f) / (c.Width - 1);
            float edge = MathF.Abs((2f * t) - 1f);
            int top = (int)(11f + (edge * edge * 9f));
            int bottom = (int)(edge * edge * edge * 9f);
            c.Rect(x + 1, b - top, 1, top - bottom, x % 9 < 1 ? hull.Dark : hull.Mid);
            c.Set(x + 1, b - top, hull.Glint);
            c.Set(x + 1, b - top + 1, hull.Light);
        }

        c.Rect(c.Width / 2 - 14, b - 17, 28, 3, StreetPalette.WoodDark.Mid);
        c.Rect(c.Width / 2 - 14, b - 17, 28, 1, StreetPalette.WoodDark.Light);
        c.Rect(10, b - 5, c.Width - 20, 1, StreetPalette.Hex(0xe8e0d0));
        c.Outline(StreetPalette.Outline);
    }

    public static void NetPile(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int b = Bottom(c);
        StreetRamp net = StreetRamp.Hex(0x6a7a58);
        for (int y = 0; y < 18; y++)
        {
            float f = y / 18f;
            int half = (int)(MathF.Sqrt(1f - ((1f - f) * (1f - f))) * (c.Width / 2f - 1f));
            for (int x = (c.Width / 2) - half; x <= (c.Width / 2) + half; x++)
            {
                bool mesh = ((x + y) % 3 == 0) || ((x - y) % 4 == 0);
                c.Set(x, b - 18 + y, mesh ? net.Light : net.Dark);
            }
        }

        c.Rect(c.Width - 12, b - 12, 6, 6, StreetPalette.Hex(0xc8582a));
        c.Rect(6, b - 10, 5, 5, StreetPalette.Hex(0xd8d0b8));
        c.Outline(StreetPalette.Outline);
    }

    public static void FishCrates(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int b = Bottom(c);
        StreetRamp wood = StreetRamp.Hex(0x9a8a6a);
        for (int i = 0; i < 3; i++)
        {
            int x = i * 12;
            StreetPaint.Slab(c, x, b - 14, 13, 14, wood);
            c.Rect(x + 2, b - 12, 9, 1, wood.Deep);
            c.Rect(x + 2, b - 8, 9, 1, wood.Deep);
            c.Rect(x + 3, b - 16, 3, 3, StreetPalette.Hex(0xa8b4c0));
            c.Rect(x + 7, b - 15, 3, 2, StreetPalette.Hex(0xc0c8d0));
        }

        StreetPaint.Slab(c, 6, b - 28, 13, 14, wood);
        StreetPaint.Slab(c, 20, b - 28, 13, 14, StreetRamp.Hex(0x8a7a5a));
        c.Rect(8, b - 30, 4, 3, StreetPalette.Hex(0xb0b8c4));
        c.Outline(StreetPalette.Outline);
    }

    public static void StoneWell(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int b = Bottom(c);
        StreetRamp stone = StreetRamp.Hex(0x8a867c);
        StreetPaint.Cyl(c, 2, b - 18, 34, 18, stone);
        for (int y = b - 17; y < b; y += 4)
        {
            c.Rect(2, y, 34, 1, stone.Dark);
            for (int x = 5 + ((y / 4) % 2 * 6); x < 36; x += 12)
            {
                c.Rect(x, y, 1, Math.Min(4, b + 1 - y), stone.Dark);
            }
        }

        c.Ellipse(4, b - 22, 30, 8, stone.Light);
        c.Ellipse(8, b - 21, 22, 5, StreetPalette.Soot);
        c.Rect(3, b - 40, 3, 22, StreetPalette.WoodDark.Mid);
        c.Rect(32, b - 40, 3, 22, StreetPalette.WoodDark.Mid);
        c.Rect(0, b - 44, 38, 5, StreetPalette.Brick.Mid);
        c.Rect(0, b - 44, 38, 1, StreetPalette.Brick.Light);
        c.Rect(18, b - 38, 1, 12, StreetPalette.Hex(0xb8a070));
        c.Rect(16, b - 27, 5, 4, StreetPalette.WoodDark.Dark);
        c.Outline(StreetPalette.Outline);
    }

    public static void HayCart(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int b = Bottom(c);
        StreetRamp hay = StreetRamp.Hex(0xc8a848);
        StreetPaint.Slab(c, 4, b - 22, 52, 10, StreetPalette.Wood);
        for (int y = 0; y < 14; y++)
        {
            float f = y / 14f;
            int half = (int)(MathF.Sqrt(1f - ((1f - f) * (1f - f))) * 26f);
            for (int x = 30 - half; x <= 30 + half; x++)
            {
                c.Set(x, b - 36 + y, ((x * 7 + y * 3) % 5 == 0) ? hay.Dark : (((x + y) % 4 == 0) ? hay.Glint : hay.Mid));
            }
        }

        StreetPaint.Disc(c, 6, b - 18, 18, 18, StreetPalette.WoodDark);
        c.Ellipse(11, b - 13, 8, 8, StreetPalette.Soot);
        StreetPaint.Disc(c, 38, b - 18, 18, 18, StreetPalette.WoodDark);
        c.Ellipse(43, b - 13, 8, 8, StreetPalette.Soot);
        c.Rect(54, b - 14, 6, 2, StreetPalette.Wood.Dark);
        c.Outline(StreetPalette.Outline);
    }
}
