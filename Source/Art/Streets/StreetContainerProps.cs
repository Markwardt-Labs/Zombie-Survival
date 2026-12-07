namespace Markwardt.ZombieSurvival;

/// <summary>Painters of the props that exist to be searched: cargo and army crates, lockers, crash carts, maintenance boxes, ticket machines, kiosks and reliquary chests.</summary>
internal static class StreetContainerProps
{
    /// <summary>Maps prop ids to their painters.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator, int>> Painters = new()
    {
        ["duffel_st"] = DuffelBag,
        ["cargo_crate"] = CargoCrate,
        ["bus_locker"] = BusLocker,
        ["army_crate"] = ArmyCrate,
        ["crash_cart_st"] = CrashCart,
        ["maint_box"] = MaintenanceBox,
        ["toolbox_st"] = Toolbox,
        ["emergency_locker"] = EmergencyLocker,
        ["ticket_machine"] = TicketMachine,
        ["subway_kiosk"] = SubwayKiosk,
        ["reliquary_chest"] = ReliquaryChest,
    };

    public static void DuffelBag(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = c.Height - 2;
        StreetRamp bag = seed % 2 == 0 ? StreetRamp.Hex(0x3e5a74) : StreetRamp.Hex(0x6a3a34);
        StreetPaint.Disc(c, 2, gy - 10, 22, 11, bag);
        c.Rect(3, gy - 6, 20, 1, bag.Deep);
        c.Rect(11, gy - 6, 4, 1, StreetPalette.Steel.Glint);
        c.Rect(6, gy - 12, 14, 1, StreetPalette.Soot);
        c.Rect(6, gy - 11, 1, 3, StreetPalette.Soot);
        c.Rect(19, gy - 11, 1, 3, StreetPalette.Soot);
        c.Rect(4, gy - 9, 3, 2, bag.Light);
        StreetPaint.Blotch(c, 17, gy - 3, 3, 2, StreetPalette.Soot, r, 0.8f);
        c.Outline(StreetPalette.Outline);
    }

    public static void CargoCrate(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int gy = c.Height - 2;
        StreetPaint.Boards(c, 2, 3, 36, gy - 3, StreetPalette.WoodGrey, r, false);
        StreetPaint.Slab(c, 2, 3, 36, 3, StreetPalette.Wood);
        StreetPaint.Slab(c, 2, gy - 3, 36, 4, StreetPalette.Wood);
        StreetPaint.Slab(c, 2, 3, 4, gy - 3, StreetPalette.WoodDark);
        StreetPaint.Slab(c, 34, 3, 4, gy - 3, StreetPalette.WoodDark);
        c.Line(6, gy - 4, 34, 6, StreetPalette.WoodDark.Mid, 2);
        c.Rect(15, 11, 10, 1, StreetPalette.Cloth.Light);
        c.Rect(15, 11, 1, 5, StreetPalette.Cloth.Light);
        c.Rect(18, 14, 7, 1, StreetPalette.Cloth.Light);
        c.Rect(18, 18, 7, 1, StreetPalette.Cloth.Light);
        c.Rect(8, 5, 2, 2, StreetPalette.Steel.Mid);
        c.Rect(30, 5, 2, 2, StreetPalette.Steel.Mid);
        StreetPaint.Blotch(c, 28, gy - 10, 4, 3, StreetPalette.Soot, r, 0.8f);
        c.Outline(StreetPalette.Outline);
    }

    public static void BusLocker(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int gy = c.Height - 2;
        StreetRamp steel = StreetRamp.Hex(0x4a647c);
        StreetPaint.Slab(c, 2, 2, 26, gy - 1, steel);
        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 2; col++)
            {
                int x = 4 + (col * 12);
                int y = 4 + (row * 13);
                StreetPaint.Slab(c, x, y, 11, 12, steel);
                c.Rect(x + 3, y + 2, 5, 1, steel.Deep);
                c.Rect(x + 3, y + 4, 5, 1, steel.Deep);
                c.Rect(x + 8, y + 7, 1, 2, StreetPalette.Steel.Glint);
                c.Rect(x + 2, y + 9, 4, 2, StreetPalette.Cloth.Light);
            }
        }

        StreetPaint.Blotch(c, 20, gy - 8, 3, 4, StreetPalette.Rust.Mid, r, 1f);
        StreetPaint.Slab(c, 0, gy - 1, 30, 3, StreetPalette.Concrete);
        c.Outline(StreetPalette.Outline);
    }

    public static void ArmyCrate(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int gy = c.Height - 2;
        StreetRamp olive = StreetRamp.Hex(0x5a6648);
        StreetPaint.Slab(c, 2, 6, 40, gy - 5, olive);
        StreetPaint.Slab(c, 0, 3, 44, 5, StreetRamp.Of(olive.Light));
        c.Rect(4, 12, 36, 1, olive.Deep);
        c.Rect(8, 15, 12, 1, StreetRamp.Hex(0xc4b890).Mid);
        c.Rect(8, 18, 8, 1, StreetRamp.Hex(0xc4b890).Mid);
        c.Rect(26, 14, 8, 6, StreetRamp.Hex(0xc4b890).Mid);
        c.Rect(28, 16, 4, 2, olive.Deep);
        StreetPaint.Slab(c, 6, 8, 3, 4, StreetPalette.Steel);
        StreetPaint.Slab(c, 35, 8, 3, 4, StreetPalette.Steel);
        c.Rect(18, 4, 8, 2, StreetPalette.Soot);
        StreetPaint.Blotch(c, 12, gy - 4, 5, 2, StreetPalette.Soot, r, 0.7f);
        c.Outline(StreetPalette.Outline);
    }

    public static void CrashCart(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int gy = c.Height - 2;
        StreetRamp red = StreetRamp.Hex(0xa83a34);
        StreetPaint.Slab(c, 3, 10, 24, gy - 14, red);
        for (int i = 0; i < 4; i++)
        {
            c.Rect(5, 13 + (i * 5), 20, 1, red.Deep);
            c.Rect(13, 15 + (i * 5), 4, 1, StreetPalette.Steel.Glint);
        }

        StreetPaint.Slab(c, 2, 8, 26, 3, StreetPalette.Steel);
        StreetPaint.Slab(c, 6, 2, 14, 7, StreetPalette.IronDark);
        c.Rect(8, 4, 5, 3, StreetPalette.Glass.Mid);
        c.Rect(15, 4, 3, 1, StreetPalette.RedLight);
        c.Rect(21, 9, 5, 1, StreetPalette.Iron.Mid);
        c.Rect(13, 22, 4, 1, StreetPalette.Cloth.Glint);
        c.Rect(14, 21, 2, 3, StreetPalette.Cloth.Glint);
        StreetPaint.Disc(c, 4, gy - 4, 5, 5, StreetPalette.Rubber);
        StreetPaint.Disc(c, 21, gy - 4, 5, 5, StreetPalette.Rubber);
        StreetPaint.Blotch(c, 22, gy - 12, 3, 2, StreetPalette.Blood, r, 0.8f);
        c.Outline(StreetPalette.Outline);
    }

    public static void MaintenanceBox(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int gy = c.Height - 2;
        StreetRamp grey = StreetRamp.Hex(0x5e6a62);
        StreetPaint.Slab(c, 2, 3, 24, gy - 2, grey);
        c.Rect(13, 5, 1, gy - 6, grey.Deep);
        for (int x = 4; x < 24; x += 4)
        {
            c.Rect(x, gy - 6, 2, 3, StreetPalette.Hex(0xd8c040));
        }

        c.Polygon([new(7, 12), new(11, 5), new(15, 12)], StreetPalette.Hex(0xd8c040));
        c.Rect(10, 8, 1, 2, StreetPalette.Soot);
        StreetPaint.Slab(c, 16, 14, 5, 5, StreetPalette.Steel);
        c.Rect(18, 16, 1, 1, StreetPalette.Soot);
        StreetPaint.Blotch(c, 6, gy - 10, 3, 4, StreetPalette.Rust.Mid, r, 1f);
        StreetPaint.Slab(c, 0, gy - 1, 28, 3, StreetPalette.Concrete);
        c.Outline(StreetPalette.Outline);
    }

    public static void Toolbox(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int gy = c.Height - 2;
        StreetRamp red = StreetRamp.Hex(0xa8382e);
        StreetPaint.Slab(c, 2, gy - 9, 24, 10, red);
        c.Rect(3, gy - 5, 22, 1, red.Deep);
        c.Rect(7, gy - 12, 14, 1, StreetPalette.Steel.Mid);
        c.Rect(7, gy - 11, 1, 3, StreetPalette.Steel.Mid);
        c.Rect(20, gy - 11, 1, 3, StreetPalette.Steel.Mid);
        StreetPaint.Slab(c, 12, gy - 6, 4, 3, StreetPalette.Steel);
        c.Rect(5, gy - 8, 3, 1, red.Glint);
        StreetPaint.Blotch(c, 20, gy - 3, 3, 2, StreetPalette.Soot, r, 0.8f);
        c.Outline(StreetPalette.Outline);
    }

    public static void EmergencyLocker(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int gy = c.Height - 2;
        StreetRamp red = StreetRamp.Hex(0x9c3a30);
        StreetPaint.Slab(c, 2, 2, 20, gy - 1, red);
        c.Rect(5, 5, 14, 3, StreetPalette.Hex(0xe8e0d0));
        c.Rect(7, 6, 10, 1, red.Deep);
        StreetPaint.Slab(c, 5, 11, 14, 22, StreetPalette.IronDark);
        c.Rect(6, 12, 12, 20, StreetPalette.Glass.Dark);
        c.Rect(7, 13, 3, 12, StreetPalette.Glass.Light);
        c.Rect(9, 19, 6, 8, red.Mid);
        c.Rect(11, 36, 2, 5, StreetPalette.Steel.Mid);
        StreetPaint.Crack(c, 14, 14, 8, StreetPalette.Soot, r);
        StreetPaint.Slab(c, 0, gy - 1, 24, 3, StreetPalette.Concrete);
        c.Outline(StreetPalette.Outline);
    }

    public static void TicketMachine(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int gy = c.Height - 2;
        StreetRamp blue = StreetRamp.Hex(0x34527a);
        StreetPaint.Slab(c, 2, 2, 20, gy - 1, blue);
        c.Rect(4, 4, 16, 3, StreetPalette.Hex(0xd8c040));
        StreetPaint.Slab(c, 5, 9, 14, 10, StreetPalette.IronDark);
        c.Rect(6, 10, 12, 8, StreetPalette.Glass.Deep);
        c.Rect(7, 11, 4, 1, StreetPalette.Glass.Mid);
        StreetPaint.Slab(c, 5, 22, 5, 7, StreetPalette.Iron);
        c.Rect(7, 24, 1, 3, StreetPalette.Soot);
        c.Rect(13, 22, 6, 2, StreetPalette.Soot);
        c.Rect(13, 27, 6, 5, blue.Deep);
        c.Rect(14, 28, 4, 1, StreetPalette.Cloth.Light);
        StreetPaint.Crack(c, 8, 12, 6, StreetPalette.Soot, r);
        StreetPaint.Slab(c, 0, gy - 1, 24, 3, StreetPalette.Concrete);
        c.Outline(StreetPalette.Outline);
    }

    public static void SubwayKiosk(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int gy = c.Height - 2;
        StreetRamp tile = StreetRamp.Hex(0x6a7a70);
        StreetPaint.Slab(c, 3, 10, 38, gy - 9, tile);
        StreetPaint.Slab(c, 0, 4, 44, 7, StreetRamp.Hex(0x9c3a30));
        for (int x = 3; x < 42; x += 8)
        {
            c.Rect(x, 5, 4, 5, StreetPalette.Hex(0xe0d8c0));
        }

        StreetPaint.Slab(c, 7, 17, 30, 14, StreetPalette.IronDark);
        c.Rect(8, 18, 28, 12, StreetPalette.Glass.Deep);
        c.Rect(10, 19, 6, 8, StreetPalette.Glass.Dark);
        StreetPaint.Slab(c, 5, 32, 34, 4, StreetPalette.Steel);
        c.Rect(18, 36, 8, 6, StreetPalette.IronDark.Deep);
        c.Rect(26, 22, 6, 5, StreetPalette.Cloth.Mid);
        StreetPaint.Crack(c, 20, 20, 7, StreetPalette.Soot, r);
        StreetPaint.Blotch(c, 10, gy - 6, 4, 3, StreetPalette.Soot, r, 0.8f);
        c.Outline(StreetPalette.Outline);
    }

    public static void ReliquaryChest(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int gy = c.Height - 2;
        StreetRamp wood = StreetRamp.Hex(0x4a3226);
        StreetRamp gold = StreetRamp.Hex(0xb09040);
        StreetPaint.Slab(c, 2, gy - 14, 32, 15, wood);
        StreetPaint.Disc(c, 2, 4, 32, 12, wood);
        c.Rect(2, 13, 32, 2, gold.Dark);
        for (int x = 6; x < 32; x += 8)
        {
            c.Rect(x, 8, 2, gy - 8, gold.Mid);
            c.Set(x, 9, gold.Glint);
        }

        StreetPaint.Slab(c, 15, gy - 12, 6, 7, gold);
        c.Rect(17, gy - 9, 2, 3, StreetPalette.Soot);
        c.Rect(17, 6, 2, 4, gold.Light);
        c.Rect(15, 7, 6, 1, gold.Light);
        StreetPaint.Blotch(c, 8, gy - 4, 3, 2, StreetPalette.Soot, r, 0.8f);
        c.Outline(StreetPalette.Outline);
    }
}
