namespace Markwardt.ZombieSurvival;

/// <summary>Paints the seventh round facade styles: a hardware store, a thrift shop, a florist, a barber, a butcher, a tavern, an internet cafe, a funeral home, a gym, a church hall, an auto repair shop and a tailor. They take the door, window and sign contract of the other painters (<see cref="ShopFront"/>) and keep inside the building line.</summary>
internal static class EighthStorefronts
{
    /// <summary>Returns the height of a style.</summary>
    public static int Height(FacadeStyle style, int seed)
        => style switch
        {
            FacadeStyle.HardwareStore => 126 + (FacadeLayout.Roll(seed, 1, 3) * 4),
            FacadeStyle.ThriftShop => 124 + (FacadeLayout.Roll(seed, 1, 3) * 3),
            FacadeStyle.Florist => 128 + (FacadeLayout.Roll(seed, 1, 3) * 3),
            FacadeStyle.BarberShop => 122 + (FacadeLayout.Roll(seed, 1, 3) * 3),
            FacadeStyle.Butcher => 130 + (FacadeLayout.Roll(seed, 1, 3) * 3),
            FacadeStyle.Tavern => 136 + (FacadeLayout.Roll(seed, 1, 3) * 4),
            FacadeStyle.InternetCafe => 130 + (FacadeLayout.Roll(seed, 1, 3) * 3),
            FacadeStyle.FuneralHome => 144 + (FacadeLayout.Roll(seed, 1, 3) * 4),
            FacadeStyle.Gym => 128 + (FacadeLayout.Roll(seed, 1, 3) * 4),
            FacadeStyle.ChurchHall => 142 + (FacadeLayout.Roll(seed, 1, 3) * 4),
            FacadeStyle.AutoRepair => 128 + (FacadeLayout.Roll(seed, 1, 3) * 3),
            _ => 128 + (FacadeLayout.Roll(seed, 1, 3) * 3),
        };

    /// <summary>Paints a style.</summary>
    public static void Paint(FacadeContext f)
    {
        switch (f.Style)
        {
            case FacadeStyle.HardwareStore:
                HardwareStore(f);
                break;
            case FacadeStyle.ThriftShop:
                ThriftShop(f);
                break;
            case FacadeStyle.Florist:
                Florist(f);
                break;
            case FacadeStyle.BarberShop:
                BarberShop(f);
                break;
            case FacadeStyle.Butcher:
                Butcher(f);
                break;
            case FacadeStyle.Tavern:
                Tavern(f);
                break;
            case FacadeStyle.InternetCafe:
                InternetCafe(f);
                break;
            case FacadeStyle.FuneralHome:
                FuneralHome(f);
                break;
            case FacadeStyle.Gym:
                Gym(f);
                break;
            case FacadeStyle.ChurchHall:
                ChurchHall(f);
                break;
            case FacadeStyle.AutoRepair:
                AutoRepair(f);
                break;
            default:
                Tailor(f);
                break;
        }
    }

    private static (int X0, int X1, int Top) Wall(FacadeContext f, WallMaterial material, Ramp wall, Ramp trim, ParapetStyle parapet, int parapetHeight = 7, int windows = 0, Ramp? windowFrame = null, bool arch = false)
    {
        int x0 = 3;
        int x1 = f.W - 4;
        int wallW = x1 - x0 + 1;
        int top = f.H - 98;
        FacadeWalls.Fill(f, x0, top, wallW, f.H - top, material, wall);
        FacadeRoofs.Parapet(f, x0, x1, top, parapet, trim, parapetHeight);
        if (windows > 0)
        {
            foreach (int x in FacadeLayout.SlotCenters(x0 + 14, x1 - 14, wallW < 140 ? Math.Min(windows, 2) : windows))
            {
                FacadeOpenings.Window(f, x - 7, f.H - 94, 14, 19, windowFrame ?? trim, arch: arch);
            }
        }

        return (x0, x1, top);
    }

    private static void Front(FacadeContext f, int x0, int x1, ShopFrontOptions options)
        => ShopFront.Paint(f, x0, x1, options);

    private static void Board(FacadeCanvas c, FacadeContext f, int x, int y, int w, int h, Color face, Color edge)
    {
        c.Rect(x - 1, y - 1, w + 2, h + 2, f.Ink);
        c.Rect(x, y, w, h, face);
        c.Rect(x, y, w, 1, face.Lightened(0.2f));
        c.Rect(x, y + h - 1, w, 1, edge);
    }

    private static void HardwareStore(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        Ramp wall = Ramp.Of(f.Pick(new Color(0.62f, 0.64f, 0.6f), new Color(0.56f, 0.6f, 0.66f), new Color(0.7f, 0.62f, 0.5f)));
        Ramp green = Ramp.Of(new Color(0.18f, 0.42f, 0.26f));
        (int x0, int x1, int top) = Wall(f, WallMaterial.Concrete, wall, Ramp.Of(new Color(0.84f, 0.82f, 0.76f)), ParapetStyle.Plain, 6, 3, green);
        int mid = f.W / 2;
        Board(c, f, mid - 30, top - 24, 60, 17, new Color(0.9f, 0.76f, 0.16f), new Color(0.6f, 0.46f, 0.1f));
        PixelFont.Draw(c, "TOOLS", mid - 11, top - 19, new Color(0.18f, 0.12f, 0.1f));
        c.Rect(mid - 28, top - 7, 3, 7, f.Ink);
        c.Rect(mid + 25, top - 7, 3, 7, f.Ink);
        f.Use(mid - 31, top - 25, 62, 19);
        Front(f, x0, x1, new ShopFrontOptions { Display = ShopDisplay.Goods, Frame = green, DoorRamp = green, Awning = (new Color(0.2f, 0.5f, 0.3f), new Color(0.92f, 0.92f, 0.86f)), Sign = ShopSign.Board, SignRamp = Ramp.Of(new Color(0.16f, 0.3f, 0.2f)), SignText = new Color(0.96f, 0.92f, 0.7f), Door = DoorStyle.Glass, Layout = f.Int(0, 3), Dividers = 2, Bulkhead = WallMaterial.Concrete, BulkheadRamp = Ramp.Of(new Color(0.42f, 0.42f, 0.44f)) });
        int bx = f.DoorX > f.W / 2 ? x0 + 10 : x1 - 26;
        c.Rect(bx, f.H - 26, 2, 25, new Color(0.6f, 0.46f, 0.26f));
        c.Rect(bx + 6, f.H - 26, 2, 25, new Color(0.6f, 0.46f, 0.26f));
        for (int i = 0; i < 5; i++)
        {
            c.Rect(bx, f.H - 22 + (i * 5), 8, 1, new Color(0.7f, 0.56f, 0.34f));
        }

        c.Rect(bx + 11, f.H - 11, 8, 9, new Color(0.74f, 0.2f, 0.16f));
        c.Rect(bx + 11, f.H - 11, 8, 1, new Color(0.9f, 0.4f, 0.3f));
        c.Rect(bx + 12, f.H - 20, 6, 9, new Color(0.6f, 0.62f, 0.66f));
        FacadeWeather.Apply(f, new Rect2I(x0, top + 8, x1 - x0, f.H - top - 90), wall);
    }

    private static void ThriftShop(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        Color tone = f.Pick(new Color(0.6f, 0.78f, 0.74f), new Color(0.84f, 0.7f, 0.5f), new Color(0.74f, 0.66f, 0.82f));
        Ramp wall = Ramp.Of(tone);
        (int x0, int x1, int top) = Wall(f, WallMaterial.Stucco, wall, Ramp.Of(new Color(0.94f, 0.92f, 0.86f)), ParapetStyle.Curved, 7, 3, Ramp.Of(new Color(0.4f, 0.3f, 0.3f)));
        // A hand lettered banner hung across the parapet.
        int bw = Math.Min(70, x1 - x0 - 20);
        int bx = x0 + 10;
        c.Rect(bx, top - 14, bw, 11, f.Ink);
        c.Rect(bx + 1, top - 13, bw - 2, 9, new Color(0.96f, 0.9f, 0.5f));
        PixelFont.Draw(c, "OPEN", bx + (bw / 2) - 8, top - 11, new Color(0.7f, 0.18f, 0.2f));
        c.Set(bx, top - 3, f.Ink);
        c.Set(bx + bw - 1, top - 3, f.Ink);
        f.Use(bx, top - 15, bw, 13);
        Front(f, x0, x1, new ShopFrontOptions { Display = ShopDisplay.Goods, Decal = "USED", Frame = Ramp.Of(new Color(0.36f, 0.28f, 0.26f)), DoorRamp = Ramp.Of(tone.Darkened(0.35f)), Awning = (new Color(0.2f, 0.56f, 0.56f), new Color(0.96f, 0.94f, 0.88f)), Sign = ShopSign.Board, SignRamp = Ramp.Of(new Color(0.3f, 0.22f, 0.3f)), SignText = new Color(0.98f, 0.86f, 0.5f), Door = DoorStyle.Glass, Layout = f.Int(0, 3), Dividers = 1, Bulkhead = WallMaterial.Tile, BulkheadRamp = Ramp.Of(new Color(0.78f, 0.74f, 0.66f)) });
        // A rack of hung clothes beside the door.
        int rx = f.DoorX > f.W / 2 ? x0 + 9 : x1 - 28;
        c.Rect(rx, f.H - 22, 20, 1, new Color(0.5f, 0.5f, 0.54f));
        c.Rect(rx, f.H - 22, 1, 21, new Color(0.5f, 0.5f, 0.54f));
        c.Rect(rx + 19, f.H - 22, 1, 21, new Color(0.5f, 0.5f, 0.54f));
        Color[] cloth = [new(0.8f, 0.3f, 0.3f), new(0.3f, 0.5f, 0.8f), new(0.9f, 0.8f, 0.3f), new(0.4f, 0.7f, 0.4f), new(0.7f, 0.4f, 0.7f)];
        for (int i = 0; i < 5; i++)
        {
            c.Rect(rx + 2 + (i * 3), f.H - 21, 3, 11 - (i % 2 * 2), cloth[i]);
        }

        FacadeWeather.Apply(f, new Rect2I(x0, top + 8, x1 - x0, f.H - top - 90), wall);
    }

    private static void Florist(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        Ramp wall = Ramp.Of(f.Pick(new Color(0.7f, 0.84f, 0.66f), new Color(0.9f, 0.82f, 0.86f), new Color(0.86f, 0.9f, 0.7f)));
        Ramp trim = Ramp.Of(new Color(0.96f, 0.96f, 0.9f));
        (int x0, int x1, int top) = Wall(f, WallMaterial.Stucco, wall, trim, ParapetStyle.Curved, 7);
        // A trellis arch of leaves over the roofline with a few blooms.
        int mid = f.W / 2;
        for (int i = -24; i <= 24; i += 2)
        {
            int y = top - 5 - (int)(14 * Math.Sqrt(Math.Max(0, 1 - (i * i / 576.0))));
            c.Rect(mid + i, y, 2, 2, i % 4 == 0 ? new Color(0.24f, 0.5f, 0.22f) : new Color(0.34f, 0.64f, 0.28f));
            if (i % 8 == 0)
            {
                c.Rect(mid + i, y - 1, 2, 2, f.Pick(new Color(0.9f, 0.3f, 0.5f), new Color(0.96f, 0.84f, 0.3f), new Color(0.96f, 0.96f, 0.96f)));
            }
        }

        foreach (int post in new[] { -24, 24 })
        {
            c.Rect(mid + post, top - 4, 2, 4, new Color(0.34f, 0.26f, 0.2f));
        }

        f.Use(mid - 26, top - 20, 52, 20);
        foreach (int x in FacadeLayout.SlotCenters(x0 + 14, x1 - 14, f.W < 140 ? 2 : 3))
        {
            FacadeOpenings.Window(f, x - 7, f.H - 94, 14, 18, trim, flowers: true);
        }

        Front(f, x0, x1, new ShopFrontOptions { Display = ShopDisplay.None, Frame = Ramp.Of(new Color(0.24f, 0.42f, 0.28f)), DoorRamp = Ramp.Of(new Color(0.24f, 0.42f, 0.28f)), Awning = (new Color(0.9f, 0.5f, 0.62f), new Color(0.98f, 0.94f, 0.9f)), Sign = ShopSign.Board, SignRamp = Ramp.Of(new Color(0.22f, 0.38f, 0.26f)), SignText = new Color(0.98f, 0.82f, 0.86f), Door = DoorStyle.Glass, Layout = f.Int(0, 3), Dividers = 3, Bulkhead = WallMaterial.Tile, BulkheadRamp = Ramp.Of(new Color(0.84f, 0.88f, 0.8f)) });
        int bx = f.DoorX > f.W / 2 ? x0 + 9 : x1 - 30;
        for (int i = 0; i < 3; i++)
        {
            int px = bx + (i * 9);
            c.Rect(px, f.H - 9, 8, 8, new Color(0.46f, 0.36f, 0.3f));
            c.Rect(px, f.H - 9, 8, 1, new Color(0.62f, 0.5f, 0.4f));
            Color bloom = f.Pick(new Color(0.9f, 0.3f, 0.4f), new Color(0.96f, 0.8f, 0.3f), new Color(0.8f, 0.5f, 0.9f), new Color(0.96f, 0.96f, 0.96f));
            c.Rect(px + 3, f.H - 17, 1, 8, new Color(0.26f, 0.5f, 0.24f));
            c.Ellipse(px + 1, f.H - 21, 6, 5, bloom);
        }
    }

    private static void BarberShop(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        Ramp wall = Ramp.Of(f.Pick(new Color(0.9f, 0.86f, 0.76f), new Color(0.78f, 0.84f, 0.88f), new Color(0.74f, 0.3f, 0.28f)));
        Ramp trim = Ramp.Of(new Color(0.2f, 0.22f, 0.3f));
        (int x0, int x1, int top) = Wall(f, WallMaterial.Brick, Ramp.Of(FacadeColors.Brick(f)), Ramp.Of(new Color(0.9f, 0.88f, 0.82f)), ParapetStyle.Stepped, 7, 3, Ramp.Of(new Color(0.9f, 0.88f, 0.82f)));
        int mid = f.W / 2;
        // A big scissors and comb over the entrance.
        c.Line(mid - 10, top - 4, mid + 8, top - 22, new Color(0.7f, 0.72f, 0.78f));
        c.Line(mid + 10, top - 4, mid - 8, top - 22, new Color(0.7f, 0.72f, 0.78f));
        c.Ellipse(mid - 14, top - 8, 8, 8, f.Ink);
        c.Ellipse(mid - 13, top - 7, 6, 6, new Color(0.5f, 0.1f, 0.12f));
        c.Ellipse(mid + 6, top - 8, 8, 8, f.Ink);
        c.Ellipse(mid + 7, top - 7, 6, 6, new Color(0.5f, 0.1f, 0.12f));
        f.Use(mid - 16, top - 24, 34, 24);
        Front(f, x0, x1, new ShopFrontOptions { Display = ShopDisplay.Bottles, Frame = trim, DoorRamp = Ramp.Of(new Color(0.16f, 0.2f, 0.3f)), Awning = (new Color(0.76f, 0.14f, 0.16f), new Color(0.96f, 0.96f, 0.94f)), Sign = ShopSign.Neon, SignText = new Color(0.4f, 0.8f, 1f), Door = DoorStyle.Glass, Layout = f.Int(0, 3), Bulkhead = WallMaterial.Tile, BulkheadRamp = Ramp.Of(new Color(0.2f, 0.24f, 0.34f)) });
        // The striped pole on a bracket.
        int px = f.DoorX > f.W / 2 ? x0 + 8 : x1 - 15;
        c.Rect(px - 1, top + 5, 8, 26, f.Ink);
        for (int y = 0; y < 24; y++)
        {
            int stripe = (y + (px * 0)) / 4 % 3;
            c.Rect(px, top + 6 + y, 6, 1, stripe == 0 ? new Color(0.8f, 0.14f, 0.16f) : stripe == 1 ? new Color(0.96f, 0.96f, 0.96f) : new Color(0.2f, 0.34f, 0.74f));
        }

        c.Rect(px - 1, top + 3, 8, 3, new Color(0.84f, 0.84f, 0.88f));
        c.Rect(px - 1, top + 30, 8, 2, new Color(0.84f, 0.84f, 0.88f));
        f.Use(px - 2, top + 2, 10, 31);
        _ = wall;
    }

    private static void Butcher(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        Ramp tile = Ramp.Of(new Color(0.9f, 0.9f, 0.86f));
        (int x0, int x1, int top) = Wall(f, WallMaterial.Tile, tile, Ramp.Of(new Color(0.72f, 0.14f, 0.16f)), ParapetStyle.Plain, 6, 3, Ramp.Of(new Color(0.72f, 0.14f, 0.16f)));
        // A pink pig on a board above the roofline.
        int mid = f.W / 2;
        Board(c, f, mid - 24, top - 24, 48, 18, new Color(0.96f, 0.9f, 0.8f), new Color(0.74f, 0.66f, 0.56f));
        c.Ellipse(mid - 12, top - 21, 20, 12, new Color(0.94f, 0.62f, 0.66f));
        c.Ellipse(mid + 5, top - 21, 9, 9, new Color(0.94f, 0.62f, 0.66f));
        c.Rect(mid + 12, top - 17, 3, 3, new Color(0.84f, 0.46f, 0.52f));
        c.Rect(mid + 8, top - 22, 2, 2, f.Ink);
        c.Rect(mid - 22, top - 6, 3, 6, f.Ink);
        c.Rect(mid + 19, top - 6, 3, 6, f.Ink);
        c.Rect(mid - 9, top - 10, 2, 3, new Color(0.84f, 0.46f, 0.52f));
        c.Rect(mid - 1, top - 10, 2, 3, new Color(0.84f, 0.46f, 0.52f));
        f.Use(mid - 25, top - 25, 50, 25);
        Front(f, x0, x1, new ShopFrontOptions { Display = ShopDisplay.Goods, Frame = Ramp.Of(new Color(0.5f, 0.1f, 0.12f)), DoorRamp = Ramp.Of(new Color(0.8f, 0.8f, 0.78f)), Awning = (new Color(0.76f, 0.14f, 0.16f), new Color(0.96f, 0.96f, 0.94f)), Sign = ShopSign.Board, SignRamp = Ramp.Of(new Color(0.4f, 0.08f, 0.1f)), SignText = new Color(0.98f, 0.9f, 0.84f), Door = DoorStyle.Steel, Layout = f.Int(0, 3), Dividers = 2, Bulkhead = WallMaterial.Tile, BulkheadRamp = Ramp.Of(new Color(0.8f, 0.8f, 0.78f)) });
        int hx = f.DoorX > f.W / 2 ? x0 + 12 : x1 - 28;
        c.Rect(hx - 2, f.H - 36, 22, 2, new Color(0.6f, 0.6f, 0.64f));
        for (int i = 0; i < 3; i++)
        {
            c.Rect(hx + (i * 8), f.H - 34, 1, 5, new Color(0.6f, 0.6f, 0.64f));
            c.Ellipse(hx - 1 + (i * 8), f.H - 29, 4, 9, new Color(0.84f, 0.32f, 0.34f));
        }
    }

    private static void Tavern(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        Ramp timber = Ramp.Of(new Color(0.28f, 0.2f, 0.16f));
        Ramp plaster = Ramp.Of(new Color(0.84f, 0.78f, 0.66f));
        (int x0, int x1, int top) = Wall(f, WallMaterial.Stucco, plaster, timber, ParapetStyle.Plain, 5);
        for (int x = x0 + 4; x < x1 - 6; x += 18)
        {
            c.Rect(x, top, 3, f.H - top - 54, timber.Base);
        }

        c.Line(x0 + 4, top + 22, x0 + 20, top + 4, timber.Base);
        c.Line(x1 - 4, top + 22, x1 - 20, top + 4, timber.Base);
        foreach (int x in FacadeLayout.SlotCenters(x0 + 18, x1 - 18, f.W < 150 ? 2 : 3))
        {
            FacadeOpenings.Window(f, x - 6, f.H - 93, 12, 17, timber, shutters: true, shutterRamp: Ramp.Of(new Color(0.2f, 0.34f, 0.26f)));
        }

        FacadeRoofs.Chimney(f, f.W / 2 + (f.Chance(0.5f) ? 18 : -18), top, 20, Ramp.Of(FacadeColors.Brick(f)));
        Front(f, x0, x1, new ShopFrontOptions { Display = ShopDisplay.Bottles, Frame = timber, DoorRamp = Ramp.Of(new Color(0.34f, 0.2f, 0.14f)), Awning = (new Color(0.2f, 0.34f, 0.26f), new Color(0.84f, 0.76f, 0.5f)), Sign = ShopSign.Board, SignRamp = Ramp.Of(new Color(0.18f, 0.12f, 0.1f)), SignText = new Color(0.94f, 0.8f, 0.4f), Door = DoorStyle.Panel, Layout = f.Int(0, 3), Dividers = 3, Bulkhead = WallMaterial.Brick, BulkheadRamp = Ramp.Of(new Color(0.4f, 0.22f, 0.2f)) });
        // A swinging hanging sign with a mug and a barrel by the wall.
        int sx = f.DoorX > f.W / 2 ? x0 + 14 : x1 - 24;
        c.Rect(sx - 4, top + 7, 14, 1, timber.Dark);
        c.Rect(sx - 3, top + 8, 1, 3, timber.Dark);
        c.Rect(sx + 8, top + 8, 1, 3, timber.Dark);
        c.Rect(sx - 4, top + 11, 14, 12, f.Ink);
        c.Rect(sx - 3, top + 12, 12, 10, new Color(0.84f, 0.66f, 0.26f));
        c.Rect(sx, top + 14, 5, 6, new Color(0.96f, 0.96f, 0.9f));
        c.Rect(sx + 5, top + 15, 2, 3, new Color(0.96f, 0.96f, 0.9f));
        f.Use(sx - 5, top + 6, 16, 18);
        int bx = f.DoorX > f.W / 2 ? x1 - 24 : x0 + 8;
        c.Ellipse(bx, f.H - 18, 14, 17, f.Ink);
        c.Ellipse(bx + 1, f.H - 17, 12, 15, new Color(0.5f, 0.34f, 0.2f));
        c.Rect(bx + 1, f.H - 12, 12, 1, new Color(0.3f, 0.3f, 0.34f));
        c.Rect(bx + 1, f.H - 7, 12, 1, new Color(0.3f, 0.3f, 0.34f));
    }

    private static void InternetCafe(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        Ramp dark = Ramp.Of(new Color(0.16f, 0.18f, 0.24f));
        (int x0, int x1, int top) = Wall(f, WallMaterial.Concrete, Ramp.Of(new Color(0.32f, 0.34f, 0.4f)), Ramp.Of(new Color(0.5f, 0.52f, 0.58f)), ParapetStyle.Plain, 5, 3, dark);
        int mid = f.W / 2;
        c.Ellipse(mid - 11, top - 25, 22, 22, f.Ink);
        c.Ellipse(mid - 9, top - 23, 18, 18, new Color(0.16f, 0.5f, 0.76f));
        PixelFont.Draw(c, "@", mid - 2, top - 17, new Color(0.9f, 0.98f, 1f));
        c.Rect(mid - 1, top - 4, 3, 4, f.Ink);
        f.Use(mid - 12, top - 26, 24, 24);
        FacadeRoofs.Dish(f, x1 - 14, top);
        Front(f, x0, x1, new ShopFrontOptions { Display = ShopDisplay.Desks, Frame = dark, DoorRamp = dark, Sign = ShopSign.Neon, SignText = new Color(0.4f, 0.9f, 1f), Door = DoorStyle.Glass, Layout = f.Int(0, 3), Dividers = 3, Bulkhead = WallMaterial.Concrete, BulkheadRamp = Ramp.Of(new Color(0.22f, 0.24f, 0.3f)) });
        FacadeWeather.Apply(f, new Rect2I(x0, top + 8, x1 - x0, f.H - top - 90), Ramp.Of(new Color(0.32f, 0.34f, 0.4f)));
    }

    private static void FuneralHome(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 4;
        int x1 = f.W - 5;
        int wallW = x1 - x0 + 1;
        int top = f.H - 96;
        Ramp stone = Ramp.Of(f.Pick(new Color(0.62f, 0.62f, 0.64f), new Color(0.54f, 0.5f, 0.48f), new Color(0.74f, 0.72f, 0.66f)));
        Ramp white = Ramp.Of(new Color(0.92f, 0.92f, 0.88f));
        FacadeWalls.Fill(f, x0, top, wallW, f.H - top, WallMaterial.Stone, stone);
        FacadeWalls.Cornice(f, x0 + 2, top - 1, wallW - 4, white, true);
        int mid = f.W / 2;
        // A pediment over a porch with four columns, a cupola on the ridge.
        c.Polygon([new(mid - 30, top - 2), new(mid, top - 22), new(mid + 30, top - 2)], f.Ink);
        c.Polygon([new(mid - 27, top - 3), new(mid, top - 20), new(mid + 27, top - 3)], white.Base);
        c.Polygon([new(mid - 20, top - 4), new(mid, top - 15), new(mid + 20, top - 4)], stone.Dark);
        c.Rect(mid - 5, top - 36, 10, 14, f.Ink);
        c.Rect(mid - 4, top - 35, 8, 12, white.Base);
        c.Rect(mid - 2, top - 33, 4, 6, new Color(0.1f, 0.1f, 0.14f));
        c.Polygon([new(mid - 7, top - 36), new(mid, top - 44), new(mid + 7, top - 36)], f.Ink);
        c.Polygon([new(mid - 5, top - 37), new(mid, top - 42), new(mid + 5, top - 37)], new Color(0.3f, 0.32f, 0.38f));
        f.Use(mid - 31, top - 45, 62, 44);
        // Each wing gets as many tall shuttered windows as it has room for, with a pilaster between them.
        int wing = Math.Max(1, (mid - 36 - x0 - 10) / 34);
        foreach (int side in new[] { -1, 1 })
        {
            foreach (int x in FacadeLayout.SlotCenters(side < 0 ? x0 + 12 : mid + 36, side < 0 ? mid - 36 : x1 - 12, wing))
            {
                FacadeOpenings.Window(f, x - 6, f.H - 88, 12, 22, white, arch: true, shutters: true, shutterRamp: Ramp.Of(new Color(0.18f, 0.18f, 0.22f)));
            }
        }

        // Plain pilasters at both corners, a brass plaque and a lamp by the door and an urn on each side of the steps.
        FacadeWalls.Pilaster(c, x0 + 1, top + 2, 4, f.H - top - 2, white);
        FacadeWalls.Pilaster(c, x1 - 5, top + 2, 4, f.H - top - 2, white);
        c.Rect(mid + 22, f.H - 44, 8, 6, f.Ink);
        c.Rect(mid + 23, f.H - 43, 6, 4, new Color(0.7f, 0.58f, 0.24f));
        c.Rect(mid + 24, f.H - 42, 4, 1, new Color(0.34f, 0.26f, 0.1f));
        f.Use(mid + 22, f.H - 44, 8, 6);
        foreach (int ux in new[] { mid - 30, mid + 30 })
        {
            c.Rect(ux - 3, f.H - 12, 7, 11, f.Ink);
            c.Rect(ux - 2, f.H - 11, 5, 9, white.Shade);
            c.Rect(ux - 3, f.H - 14, 7, 3, new Color(0.26f, 0.44f, 0.26f));
        }

        for (int i = 0; i < 4; i++)
        {
            int cx = mid - 24 + (i * 16);
            FacadeWalls.Pilaster(c, cx, top + 2, 5, f.H - top - 2, white);
        }

        int doorW = 28;
        int doorX = mid;
        int bottom = FacadeOpenings.Stoop(f, doorX, doorW, 2, Ramp.Of(new Color(0.6f, 0.6f, 0.62f)));
        FacadeOpenings.Door(f, doorX, bottom, doorW, 46, Ramp.Of(new Color(0.14f, 0.12f, 0.14f)), white, DoorStyle.Panel);
        f.DoorX = doorX;
        f.DoorW = doorW;
        c.Ellipse(doorX - 4, bottom - 40, 8, 8, new Color(0.26f, 0.44f, 0.26f));
        c.Ellipse(doorX - 2, bottom - 38, 4, 4, stone.Base);
        int boardW = Math.Clamp(PixelFont.Measure(f.Name) + 8, 48, 80);
        FacadeDecor.SignBoard(f, mid - (boardW / 2), top + 8, boardW, 11, Ramp.Of(new Color(0.12f, 0.12f, 0.16f)), new Color(0.9f, 0.84f, 0.6f), f.Name);
        FacadeWeather.Apply(f, new Rect2I(x0, top + 20, wallW, f.H - top - 60), stone);
    }

    private static void Gym(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        Color accent = f.Pick(new Color(0.9f, 0.4f, 0.1f), new Color(0.2f, 0.7f, 0.8f), new Color(0.8f, 0.2f, 0.5f));
        Ramp wall = Ramp.Of(new Color(0.46f, 0.48f, 0.5f));
        (int x0, int x1, int top) = Wall(f, WallMaterial.Concrete, wall, Ramp.Of(accent.Darkened(0.3f)), ParapetStyle.Plain, 6);
        c.Rect(x0, top + 8, x1 - x0 + 1, 3, accent);
        int mid = f.W / 2;
        // A barbell painted large above the shop front.
        c.Rect(mid - 20, top - 12, 40, 3, new Color(0.7f, 0.72f, 0.76f));
        foreach (int dx in new[] { -22, -17, 14, 19 })
        {
            c.Rect(mid + dx, top - 18, 4, 18, f.Ink);
            c.Rect(mid + dx + 1, top - 17, 2, 16, dx is -17 or 14 ? new Color(0.3f, 0.32f, 0.36f) : accent);
        }

        f.Use(mid - 24, top - 19, 48, 19);
        Front(f, x0, x1, new ShopFrontOptions { Display = ShopDisplay.Machines, Frame = Ramp.Of(accent.Darkened(0.4f)), DoorRamp = Ramp.Of(accent.Darkened(0.5f)), Sign = ShopSign.Neon, SignText = accent.Lightened(0.3f), Door = DoorStyle.Glass, Layout = f.Int(0, 3), Dividers = 3, Bulkhead = WallMaterial.Concrete, BulkheadRamp = Ramp.Of(new Color(0.3f, 0.32f, 0.34f)) });
        foreach (int x in FacadeLayout.SlotCenters(x0 + 18, x1 - 18, f.W < 140 ? 2 : 3))
        {
            c.Rect(x - 8, top + 14, 16, 12, f.Ink);
            c.Rect(x - 7, top + 15, 14, 10, new Color(0.2f, 0.26f, 0.32f));
            c.Rect(x - 4, top + 20, 8, 1, new Color(0.7f, 0.74f, 0.8f));
            c.Rect(x - 5, top + 18, 2, 5, new Color(0.7f, 0.74f, 0.8f));
            c.Rect(x + 3, top + 18, 2, 5, new Color(0.7f, 0.74f, 0.8f));
            f.Use(x - 8, top + 14, 16, 12);
        }
    }

    private static void ChurchHall(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 4;
        int x1 = f.W - 5;
        int wallW = x1 - x0 + 1;
        int top = f.H - 90;
        Ramp brick = Ramp.Of(FacadeColors.Brick(f).Mixed(new Color(0.55f, 0.4f, 0.3f), 0.3f));
        Ramp trim = Ramp.Of(new Color(0.9f, 0.88f, 0.8f));
        Ramp slate = Ramp.Of(new Color(0.3f, 0.32f, 0.38f));
        FacadeWalls.Fill(f, x0, top, wallW, f.H - top, WallMaterial.Brick, brick);
        int mid = f.W / 2;
        // A steep gable with a cross.
        FacadeRoofs.Gable(f, x0, x1, top, top - 30, slate, (x, y, w, h) => FacadeWalls.Fill(f, x, y, w, h, WallMaterial.Brick, brick), 2, 3);
        c.Rect(mid - 1, top - 44, 3, 16, f.Ink);
        c.Rect(mid - 5, top - 40, 11, 3, f.Ink);
        c.Rect(mid, top - 43, 1, 14, trim.Base);
        c.Rect(mid - 4, top - 39, 9, 1, trim.Base);
        c.Ellipse(mid - 5, top - 24, 10, 10, f.Ink);
        c.Ellipse(mid - 4, top - 23, 8, 8, new Color(0.34f, 0.5f, 0.74f));
        c.Rect(mid, top - 23, 1, 8, trim.Base);
        c.Rect(mid - 4, top - 19, 8, 1, trim.Base);
        f.Use(mid - 6, top - 45, 12, 44);
        // Buttresses stand between the tall windows of each side, which grow in number with the width of the hall.
        int wing = Math.Max(1, (mid - 40 - x0 - 8) / 30);
        foreach (int side in new[] { -1, 1 })
        {
            int[] centers = FacadeLayout.SlotCenters(side < 0 ? x0 + 14 : mid + 40, side < 0 ? mid - 40 : x1 - 14, wing);
            foreach (int x in centers)
            {
                FacadeOpenings.Window(f, x - 5, f.H - 74, 10, 24, trim, arch: true);
                c.Rect(x - 4, f.H - 44, 8, 1, trim.Shade);
            }

            for (int i = 0; i + 1 < centers.Length; i++)
            {
                FacadeWalls.Pilaster(c, (centers[i] + centers[i + 1]) / 2 - 2, top + 8, 5, f.H - top - 8, Ramp.Of(new Color(0.6f, 0.58f, 0.56f)));
            }
        }

        FacadeWalls.Pilaster(c, x0 + 1, top + 4, 5, f.H - top - 4, Ramp.Of(new Color(0.6f, 0.58f, 0.56f)));
        FacadeWalls.Pilaster(c, x1 - 5, top + 4, 5, f.H - top - 4, Ramp.Of(new Color(0.6f, 0.58f, 0.56f)));
        FacadeWalls.Band(c, x0, f.H - 12, x1 - x0 + 1, 3, Ramp.Of(new Color(0.58f, 0.58f, 0.6f)));

        int doorW = 30;
        int bottom = FacadeOpenings.Stoop(f, mid, doorW, 3, Ramp.Of(new Color(0.58f, 0.58f, 0.6f)));
        FacadeOpenings.Door(f, mid, bottom, doorW, 44, Ramp.Of(new Color(0.34f, 0.16f, 0.12f)), trim, DoorStyle.Double);
        c.Rect(mid + 20, f.H - 54, 7, 5, f.Ink);
        c.Rect(mid + 21, f.H - 53, 5, 3, new Color(0.7f, 0.58f, 0.24f));
        f.Use(mid + 20, f.H - 54, 7, 5);
        f.DoorX = mid;
        f.DoorW = doorW;
        FacadeDecor.SignBoard(f, mid - 26, f.H - 66, 52, 11, Ramp.Of(new Color(0.18f, 0.16f, 0.2f)), new Color(0.94f, 0.9f, 0.7f), f.Name);
        // A notice board on the wall.
        int nx = x0 + 8;
        c.Rect(nx, f.H - 38, 18, 14, f.Ink);
        c.Rect(nx + 1, f.H - 37, 16, 12, new Color(0.5f, 0.38f, 0.24f));
        for (int i = 0; i < 4; i++)
        {
            c.Rect(nx + 2 + (i * 4), f.H - 35 + (i % 2 * 3), 3, 4, new Color(0.94f, 0.94f, 0.88f));
        }

        f.Use(nx, f.H - 38, 18, 14);
        FacadeWeather.Apply(f, new Rect2I(x0, top + 6, wallW, f.H - top - 20), brick);
    }

    private static void AutoRepair(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        Ramp block = Ramp.Of(f.Pick(new Color(0.62f, 0.6f, 0.56f), new Color(0.5f, 0.54f, 0.6f)));
        Ramp red = Ramp.Of(new Color(0.76f, 0.2f, 0.16f));
        int x0 = 3;
        int x1 = f.W - 4;
        int wallW = x1 - x0 + 1;
        int top = f.H - 86;
        FacadeWalls.Fill(f, x0, top, wallW, f.H - top, WallMaterial.Concrete, block);
        FacadeRoofs.Parapet(f, x0, x1, top, ParapetStyle.Plain, Ramp.Of(new Color(0.34f, 0.34f, 0.38f)), 6);
        c.Rect(x0, top + 14, wallW, 4, red.Base);
        // A tyre sign on a pole above the roof.
        int mid = f.W / 2;
        c.Rect(mid - 1, top - 20, 3, 20, f.Ink);
        c.Ellipse(mid - 12, top - 36, 24, 24, f.Ink);
        c.Ellipse(mid - 10, top - 34, 20, 20, new Color(0.14f, 0.14f, 0.16f));
        c.Ellipse(mid - 5, top - 29, 10, 10, new Color(0.9f, 0.78f, 0.2f));
        PixelFont.Draw(c, "A", mid - 1, top - 26, f.Ink);
        f.Use(mid - 13, top - 37, 26, 36);
        // One big roll up bay door and a side door.
        bool bayLeft = f.Chance(0.5f);
        int bayW = Math.Min(56, wallW - 56);
        int bx = bayLeft ? x0 + 6 : x1 - bayW - 5;
        int by = f.H - 54;
        c.Rect(bx - 2, by - 2, bayW + 4, 56, f.Ink);
        c.Rect(bx, by, bayW, 54, new Color(0.06f, 0.06f, 0.08f));
        for (int y = by + 16; y < f.H - 1; y++)
        {
            int row = (y - by) % 4;
            c.Rect(bx + 1, y, bayW - 2, 1, row == 0 ? new Color(0.84f, 0.84f, 0.86f) : row == 3 ? new Color(0.5f, 0.5f, 0.54f) : new Color(0.7f, 0.7f, 0.74f));
        }

        for (int i = 0; i < 4; i++)
        {
            c.Rect(bx + 4 + (i * (bayW - 12) / 3), by + 4, 7, 6, new Color(0.3f, 0.38f, 0.46f));
        }

        f.Use(bx - 2, by - 2, bayW + 4, 56);
        int doorX = bayLeft ? x1 - 22 : x0 + 22;
        int bottom = FacadeOpenings.Stoop(f, doorX, 26, 0, Ramp.Of(new Color(0.5f, 0.5f, 0.54f)));
        FacadeOpenings.Door(f, doorX, bottom, 26, 46, red, Ramp.Of(new Color(0.84f, 0.84f, 0.8f)), DoorStyle.Steel);
        f.DoorX = doorX;
        f.DoorW = 26;
        FacadeDecor.SignBoard(f, x0 + 8, top + 22, wallW - 16, 12, Ramp.Of(new Color(0.14f, 0.14f, 0.18f)), new Color(0.96f, 0.84f, 0.3f), f.Name);
        int tx = bayLeft ? x1 - 46 : x0 + 30;
        for (int i = 0; i < 3; i++)
        {
            c.Ellipse(tx, f.H - 8 - (i * 6), 14, 8, f.Ink);
            c.Ellipse(tx + 1, f.H - 7 - (i * 6), 12, 6, new Color(0.2f, 0.2f, 0.22f));
            c.Ellipse(tx + 5, f.H - 5 - (i * 6), 4, 2, new Color(0.5f, 0.5f, 0.54f));
        }

        f.Use(tx, f.H - 26, 14, 24);
        FacadeWeather.Apply(f, new Rect2I(x0, top + 36, wallW, f.H - top - 50), block);
    }

    private static void Tailor(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        Ramp green = Ramp.Of(f.Pick(new Color(0.16f, 0.3f, 0.24f), new Color(0.2f, 0.24f, 0.4f), new Color(0.38f, 0.16f, 0.2f)));
        Ramp gold = Ramp.Of(new Color(0.8f, 0.64f, 0.26f));
        (int x0, int x1, int top) = Wall(f, WallMaterial.Stucco, Ramp.Of(new Color(0.84f, 0.8f, 0.7f)), gold, ParapetStyle.Curved, 7, 3, green, true);
        int mid = f.W / 2;
        // A great gilt spool and needle on the roofline.
        c.Rect(mid - 9, top - 20, 18, 3, f.Ink);
        c.Rect(mid - 8, top - 19, 16, 1, gold.Light);
        c.Rect(mid - 9, top - 4, 18, 3, f.Ink);
        c.Rect(mid - 8, top - 3, 16, 1, gold.Base);
        c.Rect(mid - 7, top - 18, 14, 14, f.Ink);
        for (int y = 0; y < 13; y++)
        {
            c.Rect(mid - 6, top - 17 + y, 12, 1, y % 2 == 0 ? new Color(0.78f, 0.2f, 0.26f) : new Color(0.58f, 0.12f, 0.18f));
        }

        c.Line(mid + 10, top - 24, mid + 22, top - 4, new Color(0.84f, 0.86f, 0.9f));
        c.Set(mid + 10, top - 24, f.Ink);
        f.Use(mid - 10, top - 25, 34, 24);
        Front(f, x0, x1, new ShopFrontOptions { Display = ShopDisplay.Goods, Decal = "SUITS", Frame = green, DoorRamp = green, Awning = (green.Base, gold.Base), Sign = ShopSign.Board, SignRamp = green, SignText = gold.Light, Door = DoorStyle.Glass, Layout = f.Int(0, 3), Dividers = 2, Striped = false, Bulkhead = WallMaterial.Tile, BulkheadRamp = Ramp.Of(new Color(0.22f, 0.2f, 0.2f)) });
    }
}
