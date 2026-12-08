namespace Markwardt.ZombieSurvival;

/// <summary>Paints the sixth round facade styles: a patisserie, a pawn shop, a laundromat with a long window, a tattoo parlor, a low bank branch, a post office, a fire station with two bay doors and a school gym. All stay inside the building line and take the door, windows and sign contract of the other painters.</summary>
internal static class StorefrontPainter
{
    /// <summary>Returns the height of a style.</summary>
    public static int Height(FacadeStyle style, int seed)
        => style switch
        {
            FacadeStyle.Patisserie => 140 + (FacadeLayout.Roll(seed, 1, 3) * 4),
            FacadeStyle.PawnShop => 118 + (FacadeLayout.Roll(seed, 1, 3) * 4),
            FacadeStyle.LaundryFront => 112 + (FacadeLayout.Roll(seed, 1, 3) * 3),
            FacadeStyle.TattooParlor => 116 + (FacadeLayout.Roll(seed, 1, 3) * 4),
            FacadeStyle.BankBranch => 118 + (FacadeLayout.Roll(seed, 1, 3) * 4),
            FacadeStyle.PostOffice => 132 + (FacadeLayout.Roll(seed, 1, 3) * 4),
            FacadeStyle.FireStation => 150 + (FacadeLayout.Roll(seed, 1, 3) * 6),
            _ => 128 + (FacadeLayout.Roll(seed, 1, 3) * 5),
        };

    /// <summary>Paints a style.</summary>
    public static void Paint(FacadeContext f)
    {
        switch (f.Style)
        {
            case FacadeStyle.Patisserie:
                Patisserie(f);
                break;
            case FacadeStyle.PawnShop:
                PawnShop(f);
                break;
            case FacadeStyle.LaundryFront:
                LaundryFront(f);
                break;
            case FacadeStyle.TattooParlor:
                TattooParlor(f);
                break;
            case FacadeStyle.BankBranch:
                BankBranch(f);
                break;
            case FacadeStyle.PostOffice:
                PostOffice(f);
                break;
            case FacadeStyle.FireStation:
                FireStation(f);
                break;
            default:
                SchoolGym(f);
                break;
        }
    }

    private static void Patisserie(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 4;
        int x1 = f.W - 5;
        int wallW = x1 - x0 + 1;
        int wallTop = f.H - 100;
        Ramp wallR = Ramp.Of(f.Pick(new Color(0.86f, 0.72f, 0.7f), new Color(0.72f, 0.82f, 0.78f), new Color(0.88f, 0.82f, 0.64f)));
        Ramp trimR = Ramp.Of(new Color(0.94f, 0.9f, 0.8f));
        Ramp woodR = Ramp.Of(f.Pick(new Color(0.34f, 0.22f, 0.18f), new Color(0.22f, 0.3f, 0.3f)));
        Color pink = f.Pick(new Color(0.9f, 0.55f, 0.62f), new Color(0.5f, 0.78f, 0.7f), new Color(0.92f, 0.78f, 0.4f));
        FacadeWalls.Fill(f, x0, wallTop, wallW, f.H - wallTop, WallMaterial.Stucco, wallR);
        FacadeRoofs.Parapet(f, x0, x1, wallTop, ParapetStyle.Curved, trimR, 8);
        FacadeWalls.Band(c, x0, wallTop + 9, wallW, 3, trimR);

        // A tiered cake on the roofline as the sign above the name.
        int mid = f.W / 2;
        for (int i = 0; i < 3; i++)
        {
            int w = 34 - (i * 9);
            int y = wallTop - 14 - (i * 7);
            c.Rect(mid - (w / 2) - 1, y - 1, w + 2, 8, f.Ink);
            c.Rect(mid - (w / 2), y, w, 6, i % 2 == 0 ? pink : new Color(0.96f, 0.92f, 0.84f));
            c.Rect(mid - (w / 2), y, w, 1, new Color(1f, 0.98f, 0.94f));
            c.Rect(mid - (w / 2), y + 5, w, 1, pink.Shadowed(0.25f));
        }

        c.Ellipse(mid - 2, wallTop - 34, 5, 5, new Color(0.8f, 0.16f, 0.2f));
        c.Set(mid - 1, wallTop - 33, new Color(1f, 0.7f, 0.7f));
        f.Use(mid - 18, wallTop - 35, 36, 33);
        foreach (int x in FacadeLayout.SlotCenters(x0 + 12, x1 - 12, wallW < 140 ? 2 : 3))
        {
            FacadeOpenings.Window(f, x - 7, f.H - 96, 14, 18, woodR, flowers: true, arch: true);
        }

        ShopFront.Paint(f, x0, x1, new ShopFrontOptions
        {
            Display = ShopDisplay.Bread,
            Decal = "CAKES",
            Frame = woodR,
            DoorRamp = Ramp.Of(pink.Mixed(new Color(0.3f, 0.2f, 0.2f), 0.4f)),
            Awning = (pink, new Color(0.96f, 0.92f, 0.84f)),
            Sign = ShopSign.Board,
            SignRamp = Ramp.Of(new Color(0.34f, 0.2f, 0.2f)),
            SignText = new Color(0.98f, 0.9f, 0.7f),
            Door = DoorStyle.Glass,
            Layout = f.Int(0, 3),
            Dividers = 2,
            Bulkhead = WallMaterial.Tile,
            BulkheadRamp = Ramp.Of(new Color(0.9f, 0.88f, 0.82f)),
        });
        int bx = f.DoorX > f.W / 2 ? x0 + 6 : x1 - 18;
        c.Polygon([new(bx, f.H - 2), new(bx + 6, f.H - 20), new(bx + 12, f.H - 2)], f.Ink);
        c.Polygon([new(bx + 1, f.H - 3), new(bx + 6, f.H - 18), new(bx + 11, f.H - 3)], new Color(0.16f, 0.2f, 0.18f));
        c.Rect(bx + 4, f.H - 14, 4, 1, new Color(0.94f, 0.92f, 0.84f));
        c.Rect(bx + 3, f.H - 10, 6, 1, new Color(0.94f, 0.92f, 0.84f));
        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 14, wallW, f.H - wallTop - 90), wallR);
    }

    private static void PawnShop(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 3;
        int x1 = f.W - 4;
        int wallW = x1 - x0 + 1;
        int wallTop = f.H - 98;
        Ramp wallR = Ramp.Of(FacadeColors.Brick(f).Mixed(new Color(0.3f, 0.26f, 0.26f), 0.4f));
        Ramp trimR = Ramp.Of(new Color(0.78f, 0.62f, 0.2f));
        Ramp ironR = Ramp.Of(new Color(0.22f, 0.22f, 0.26f));
        FacadeWalls.Fill(f, x0, wallTop, wallW, f.H - wallTop, WallMaterial.Brick, wallR);
        FacadeRoofs.Parapet(f, x0, x1, wallTop, ParapetStyle.Stepped, Ramp.Of(new Color(0.5f, 0.46f, 0.44f)), 7);
        foreach (int x in FacadeLayout.SlotCenters(x0 + 14, x1 - 14, wallW < 140 ? 2 : 3))
        {
            FacadeOpenings.Window(f, x - 7, f.H - 94, 14, 20, Ramp.Of(new Color(0.4f, 0.32f, 0.28f)), bars: true);
        }

        ShopFront.Paint(f, x0, x1, new ShopFrontOptions
        {
            Display = ShopDisplay.Goods,
            Frame = ironR,
            DoorRamp = ironR,
            Sign = ShopSign.Neon,
            SignText = new Color(1f, 0.8f, 0.25f),
            Door = DoorStyle.Steel,
            Layout = f.Int(0, 2),
            Bulkhead = WallMaterial.Concrete,
            BulkheadRamp = Ramp.Of(new Color(0.34f, 0.34f, 0.38f)),
        });

        // A grille over the shop window and the three gold balls on a bracket.
        int winTop = f.H - 54;
        for (int x = x0 + 8; x < x1 - 6; x += 5)
        {
            if (Math.Abs(x - f.DoorX) > (f.DoorW / 2) + 5)
            {
                c.Rect(x, winTop + 1, 1, 40, new Color(0.08f, 0.08f, 0.1f, 0.85f));
            }
        }

        int bx = f.DoorX > f.W / 2 ? x0 + 4 : x1 - 22;
        c.Rect(bx + 8, f.H - 96, 2, 18, f.Ink);
        c.Line(bx + 9, f.H - 80, bx + 2, f.H - 74, f.Ink);
        c.Line(bx + 9, f.H - 80, bx + 16, f.H - 74, f.Ink);
        foreach ((int px, int py) in new[] { (bx + 9, f.H - 88), (bx + 2, f.H - 73), (bx + 16, f.H - 73) })
        {
            c.Ellipse(px - 4, py - 4, 9, 9, f.Ink);
            c.Ellipse(px - 3, py - 3, 7, 7, trimR.Base);
            c.Set(px - 2, py - 2, trimR.High);
            c.Set(px + 1, py + 2, trimR.Dark);
        }

        f.Use(bx - 2, f.H - 98, 22, 30);
        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 10, wallW, f.H - wallTop - 66), wallR);
    }

    private static void LaundryFront(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 3;
        int x1 = f.W - 4;
        int wallW = x1 - x0 + 1;
        int wallTop = f.H - 92;
        Ramp wallR = Ramp.Of(f.Pick(new Color(0.78f, 0.82f, 0.86f), new Color(0.84f, 0.84f, 0.74f), new Color(0.66f, 0.78f, 0.8f)));
        Ramp frameR = Ramp.Of(new Color(0.3f, 0.5f, 0.74f));
        FacadeWalls.Fill(f, x0, wallTop, wallW, f.H - wallTop, WallMaterial.Concrete, wallR);
        FacadeRoofs.Parapet(f, x0, x1, wallTop, ParapetStyle.Plain, frameR, 6);
        FacadeRoofs.Vent(f, x0 + 12, wallTop);

        // Big painted machine drums on the wall above the window.
        int drums = wallW < 140 ? 2 : 3;
        foreach (int cx in FacadeLayout.SlotCenters(x0 + 18, x1 - 18, drums))
        {
            c.Ellipse(cx - 11, wallTop + 10, 22, 22, f.Ink);
            c.Ellipse(cx - 10, wallTop + 11, 20, 20, new Color(0.9f, 0.92f, 0.94f));
            c.Ellipse(cx - 7, wallTop + 14, 14, 14, new Color(0.3f, 0.5f, 0.74f));
            c.Ellipse(cx - 5, wallTop + 16, 10, 10, new Color(0.5f, 0.7f, 0.9f));
            c.Rect(cx - 4, wallTop + 17, 3, 1, new Color(0.9f, 0.96f, 1f));
            c.Rect(cx - 8, wallTop + 3, 16, 2, f.Ink);
            c.Rect(cx - 7, wallTop + 4, 14, 1, frameR.Light);
        }

        f.Use(x0 + 4, wallTop + 2, wallW - 8, 32);
        ShopFront.Paint(f, x0, x1, new ShopFrontOptions
        {
            Display = ShopDisplay.Machines,
            Decal = "OPEN 24H",
            Frame = frameR,
            DoorRamp = frameR,
            Awning = (new Color(0.3f, 0.5f, 0.74f), new Color(0.94f, 0.94f, 0.96f)),
            Sign = ShopSign.Board,
            SignRamp = Ramp.Of(new Color(0.16f, 0.3f, 0.5f)),
            SignText = new Color(0.96f, 0.96f, 1f),
            Door = DoorStyle.Glass,
            Layout = 2,
            DoorWidth = 30,
            Bulkhead = WallMaterial.Tile,
            BulkheadRamp = Ramp.Of(new Color(0.84f, 0.86f, 0.9f)),
        });
        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 36, wallW, 10), wallR);
    }

    private static void TattooParlor(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 3;
        int x1 = f.W - 4;
        int wallW = x1 - x0 + 1;
        int wallTop = f.H - 98;
        Ramp wallR = Ramp.Of(f.Pick(new Color(0.2f, 0.18f, 0.24f), new Color(0.16f, 0.2f, 0.22f), new Color(0.26f, 0.16f, 0.2f)));
        Color glow = f.Pick(new Color(1f, 0.3f, 0.6f), new Color(0.3f, 0.9f, 1f), new Color(0.8f, 0.4f, 1f));
        FacadeWalls.Fill(f, x0, wallTop, wallW, f.H - wallTop, WallMaterial.Brick, wallR);
        FacadeRoofs.Parapet(f, x0, x1, wallTop, ParapetStyle.Plain, Ramp.Of(new Color(0.14f, 0.12f, 0.16f)), 6);

        // A big neon sign on the wall.
        int signW = Math.Min(wallW - 30, 62);
        int sx = (f.W / 2) - (signW / 2);
        FacadeDecor.NeonSign(f, sx, wallTop + 12, signW, 14, "INK", glow);
        c.Rect(sx + 4, wallTop + 30, signW - 8, 1, glow.Mixed(new Color(0.1f, 0.08f, 0.12f), 0.4f));
        f.Use(sx - 1, wallTop + 10, signW + 2, 24);

        ShopFront.Paint(f, x0, x1, new ShopFrontOptions
        {
            Display = ShopDisplay.None,
            Frame = Ramp.Of(new Color(0.1f, 0.1f, 0.12f)),
            DoorRamp = Ramp.Of(new Color(0.14f, 0.12f, 0.16f)),
            Sign = ShopSign.Neon,
            SignText = glow,
            Door = DoorStyle.Panel,
            Layout = f.Int(0, 2),
            Bulkhead = WallMaterial.Concrete,
            BulkheadRamp = Ramp.Of(new Color(0.16f, 0.14f, 0.18f)),
        });

        // Flash sheets pasted over the window.
        int winTop = f.H - 54;
        int px = x0 + 9;
        int index = 0;
        Color[] inks = [new(0.8f, 0.2f, 0.22f), new(0.2f, 0.4f, 0.8f), new(0.9f, 0.7f, 0.2f), new(0.3f, 0.7f, 0.4f)];
        while (px < x1 - 14)
        {
            if (Math.Abs(px + 5 - f.DoorX) > (f.DoorW / 2) + 8)
            {
                c.Rect(px, winTop + 6 + ((index % 2) * 9), 10, 13, f.Ink);
                c.Rect(px + 1, winTop + 7 + ((index % 2) * 9), 8, 11, new Color(0.9f, 0.86f, 0.74f));
                Color ink = inks[(index + f.Seed) % inks.Length];
                c.Ellipse(px + 2, winTop + 9 + ((index % 2) * 9), 6, 6, ink);
                c.Rect(px + 4, winTop + 8 + ((index % 2) * 9), 1, 9, ink.Shadowed(0.3f));
            }

            px += 13;
            index++;
        }

        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 36, wallW, 10), wallR);
    }

    private static void BankBranch(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 3;
        int x1 = f.W - 4;
        int wallW = x1 - x0 + 1;
        int mid = f.W / 2;
        int g = f.Ground;
        int roofY = f.H - 94;
        Ramp stoneR = Ramp.Of(f.Pick(new Color(0.78f, 0.76f, 0.7f), new Color(0.66f, 0.7f, 0.74f), new Color(0.8f, 0.72f, 0.62f)));
        Ramp glassFrame = Ramp.Of(new Color(0.2f, 0.26f, 0.3f));
        FacadeWalls.Fill(f, x0, roofY, wallW, f.H - roofY, WallMaterial.Concrete, stoneR);

        // A flat slab over the front and a fascia that carries the name.
        FacadeWalls.Band(c, x0 - 1, roofY - 2, wallW + 2, 7, Ramp.Of(new Color(0.34f, 0.38f, 0.42f)));
        int boardW = Math.Min(wallW - 20, PixelFont.Measure(f.Name) + 14);
        FacadeDecor.SignBoard(f, mid - (boardW / 2), roofY + 8, boardW, 13, Ramp.Of(new Color(0.1f, 0.26f, 0.22f)), new Color(0.94f, 0.86f, 0.5f), f.Name, true, 1);
        FacadeDecor.Clock(f, x1 - 14, roofY + 28, 7);
        f.Use(x1 - 23, roofY + 20, 18, 18);

        // Slim columns, tall glass between them and glass doors in the middle.
        int cols = Math.Clamp(wallW / 40, 3, 5);
        int[] cx = FacadeLayout.SlotCenters(x0 + 8, x1 - 8, cols + 1);
        int doorX = mid;
        FacadeWalls.Plinth(f, x0, wallW, 5, Ramp.Of(new Color(0.46f, 0.46f, 0.5f)));
        int top = roofY + 24;
        for (int i = 0; i < cx.Length; i++)
        {
            FacadeDecor.Column(f, cx[i] - 2, top, 5, g - top - 5, Ramp.Of(new Color(0.9f, 0.88f, 0.82f)));
        }

        for (int i = 0; i + 1 < cx.Length; i++)
        {
            int gx = cx[i] + 4;
            int gw = cx[i + 1] - cx[i] - 8;
            if (gw >= 8 && Math.Abs(((cx[i] + cx[i + 1]) / 2) - doorX) > 18)
            {
                FacadeOpenings.Window(f, gx, top + 3, gw, 34, glassFrame, sill: false);
            }
        }

        int bottom = FacadeOpenings.Stoop(f, doorX, 30, 1, Ramp.Of(new Color(0.5f, 0.5f, 0.54f)));
        FacadeOpenings.Door(f, doorX, bottom, 30, 46, glassFrame, Ramp.Of(new Color(0.9f, 0.88f, 0.82f)), DoorStyle.Double);

        // A cash machine nook at the side.
        int ax = f.Chance(0.5f) ? x0 + 7 : x1 - 20;
        c.Rect(ax, g - 38, 13, 30, f.Ink);
        c.Rect(ax + 1, g - 37, 11, 28, new Color(0.2f, 0.22f, 0.28f));
        c.Rect(ax + 2, g - 34, 9, 7, new Color(0.3f, 0.8f, 0.5f));
        c.Rect(ax + 2, g - 24, 9, 2, new Color(0.7f, 0.72f, 0.76f));
        c.Rect(ax + 3, g - 20, 7, 1, f.Ink);
        f.Use(ax - 1, g - 39, 15, 32);
        FacadeWeather.Apply(f, new Rect2I(x0, roofY + 6, wallW, 20), stoneR);
    }

    private static void PostOffice(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 3;
        int x1 = f.W - 4;
        int wallW = x1 - x0 + 1;
        int mid = f.W / 2;
        int g = f.Ground;
        int wallTop = f.H - 100;
        Ramp wallR = Ramp.Of(FacadeColors.Brick(f));
        Ramp trimR = Ramp.Of(new Color(0.9f, 0.88f, 0.8f));
        Color blue = new(0.2f, 0.3f, 0.6f);
        FacadeWalls.Fill(f, x0, wallTop, wallW, f.H - wallTop, WallMaterial.Brick, wallR);
        FacadeRoofs.Parapet(f, x0, x1, wallTop, ParapetStyle.Pediment, trimR, 12);
        FacadeWalls.Band(c, x0, wallTop + 12, wallW, 3, trimR);

        // A flag pole, a name board with a blue stripe and two storeys of windows.
        FacadeDecor.Flag(f, x0 + 12, wallTop + 2, 26, new Color(0.7f, 0.18f, 0.2f), new Color(0.94f, 0.94f, 0.96f));
        int boardW = Math.Min(wallW - 24, PixelFont.Measure(f.Name) + 12);
        FacadeDecor.SignBoard(f, mid - (boardW / 2), wallTop + 18, boardW, 12, Ramp.Of(blue), new Color(0.96f, 0.96f, 1f), f.Name, true, 1);
        int count = wallW < 150 ? 3 : 4;
        foreach (int x in FacadeLayout.SlotCenters(x0 + 12, x1 - 12, count))
        {
            if (Math.Abs(x - mid) > 14)
            {
                FacadeOpenings.Window(f, x - 7, g - 72, 14, 22, trimR, arch: true);
            }
        }

        FacadeWalls.Plinth(f, x0, wallW, 5, Ramp.Of(new Color(0.5f, 0.5f, 0.54f)));
        int bottom = FacadeOpenings.Stoop(f, mid, 30, 2, Ramp.Of(new Color(0.5f, 0.5f, 0.54f)));
        FacadeParts.ArchedPortal(f, mid, bottom, 30, trimR);
        FacadeOpenings.Door(f, mid, bottom, 30, 44, Ramp.Of(blue.Mixed(new Color(0.2f, 0.2f, 0.2f), 0.2f)), trimR, DoorStyle.Double);

        // The blue collection box on the sidewalk.
        int bx = f.Chance(0.5f) ? x0 + 8 : x1 - 22;
        c.Rect(bx, g - 22, 14, 22, f.Ink);
        c.Rect(bx + 1, g - 21, 12, 20, blue);
        c.Rect(bx + 1, g - 21, 12, 3, blue.Highlighted(0.3f));
        c.Rect(bx + 3, g - 14, 8, 2, f.Ink);
        c.Rect(bx + 1, g - 9, 12, 1, blue.Shadowed(0.3f));
        f.Use(bx - 1, g - 23, 16, 24);
        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 32, wallW, f.H - wallTop - 60), wallR);
    }

    private static void FireStation(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 4;
        int x1 = f.W - 5;
        int wallW = x1 - x0 + 1;
        int g = f.Ground;
        int wallTop = f.H - 92;
        Ramp wallR = Ramp.Of(FacadeColors.Brick(f).Mixed(new Color(0.7f, 0.3f, 0.26f), 0.25f));
        Ramp trimR = Ramp.Of(new Color(0.88f, 0.86f, 0.78f));
        Ramp red = Ramp.Of(new Color(0.76f, 0.16f, 0.16f));
        FacadeWalls.Fill(f, x0, wallTop, wallW, f.H - wallTop, WallMaterial.Brick, wallR);
        FacadeRoofs.Parapet(f, x0, x1, wallTop, ParapetStyle.Stepped, trimR, 8);

        // The hose tower at one end.
        bool towerLeft = f.Chance(0.5f);
        int tw = 30;
        int tx = towerLeft ? x0 : x1 - tw + 1;
        int towerTop = 22;
        FacadeWalls.Fill(f, tx, towerTop, tw, f.H - towerTop, WallMaterial.Brick, wallR);
        FacadeWalls.Band(c, tx - 2, towerTop - 3, tw + 4, 6, trimR);
        FacadeWalls.Band(c, tx - 2, towerTop + 28, tw + 4, 3, trimR);
        FacadeOpenings.Window(f, tx + (tw / 2) - 5, towerTop + 8, 10, 14, trimR, arch: true);
        FacadeOpenings.Window(f, tx + (tw / 2) - 5, towerTop + 40, 10, 14, trimR);
        FacadeDecor.Clock(f, tx + (tw / 2), towerTop + 70, 6);
        f.Use(tx - 2, towerTop - 3, tw + 4, 84);

        // Two tall arched bay doors, red, with glass lights across the top.
        int bayW = 42;
        int bayRegion0 = towerLeft ? tx + tw + 4 : x0 + 4;
        int bayRegion1 = towerLeft ? x1 - 4 : tx - 4;
        int bays = (bayRegion1 - bayRegion0) >= (bayW * 2) + 10 ? 2 : 1;
        int[] centers = FacadeLayout.SlotCenters(bayRegion0 + (bayW / 2), bayRegion1 - (bayW / 2), bays);
        int doorBay = f.Int(0, bays);
        for (int i = 0; i < bays; i++)
        {
            int bx = centers[i] - (bayW / 2);
            int by = g - 54;
            c.Shape(bx - 2, by - 2, bayW + 4, 56, true, f.Ink);
            c.Shape(bx, by, bayW, 54, true, trimR.Base);
            c.Shape(bx + 2, by + 2, bayW - 4, 52, true, new Color(0.05f, 0.05f, 0.08f));
            if (i == doorBay)
            {
                int bottom = g;
                FacadeOpenings.Door(f, centers[i], bottom, 30, 48, red, trimR, DoorStyle.Steel);
            }
            else
            {
                for (int py = by + 12; py < g - 1; py++)
                {
                    int row = (py - by) % 4;
                    int inset = FacadeCanvas.ArchInset(bayW - 4, py - by - 2);
                    c.Rect(bx + 2 + inset, py, bayW - 4 - (inset * 2), 1, row == 0 ? red.Light : row == 3 ? red.Dark : red.Base);
                }

                for (int k = 0; k < 4; k++)
                {
                    int inset = FacadeCanvas.ArchInset(bayW - 4, 4);
                    c.Rect(bx + 6 + (k * 8), by + 5, 6, 5, new Color(0.3f, 0.38f, 0.48f));
                    _ = inset;
                }
            }
        }

        int boardW = Math.Min(bayRegion1 - bayRegion0 - 4, PixelFont.Measure(f.Name) + 12);
        FacadeDecor.SignBoard(f, ((bayRegion0 + bayRegion1) / 2) - (boardW / 2), wallTop + 2, boardW, 12, red, new Color(0.98f, 0.94f, 0.8f), f.Name, true, 1);
        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 18, wallW, 20), wallR);
    }

    private static void SchoolGym(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 3;
        int x1 = f.W - 4;
        int wallW = x1 - x0 + 1;
        int mid = f.W / 2;
        int g = f.Ground;
        int wallTop = f.H - 108;
        Ramp wallR = Ramp.Of(FacadeColors.Brick(f).Mixed(new Color(0.8f, 0.7f, 0.5f), 0.15f));
        Ramp trimR = Ramp.Of(new Color(0.84f, 0.82f, 0.74f));
        Color team = f.Pick(new Color(0.2f, 0.3f, 0.6f), new Color(0.7f, 0.2f, 0.2f), new Color(0.2f, 0.5f, 0.3f));
        FacadeWalls.Fill(f, x0, wallTop, wallW, f.H - wallTop, WallMaterial.Brick, wallR);
        FacadeRoofs.Parapet(f, x0, x1, wallTop, ParapetStyle.Plain, trimR, 7);

        // A row of tall clerestory windows high on the wall and a stripe in the team color.
        int n = Math.Clamp((wallW - 24) / 24, 3, 6);
        foreach (int x in FacadeLayout.SlotCenters(x0 + 14, x1 - 14, n))
        {
            FacadeOpenings.Window(f, x - 8, wallTop + 12, 16, 12, trimR, sill: false);
        }

        c.Rect(x0, wallTop + 30, wallW, 6, f.Ink);
        c.Rect(x0, wallTop + 31, wallW, 4, team);
        c.Rect(x0, wallTop + 31, wallW, 1, team.Highlighted(0.3f));
        PixelFont.Draw(c, "GYM", mid - (PixelFont.Measure("GYM", 3) / 2), wallTop + 41, trimR.Light, 3);
        f.Use(mid - 20, wallTop + 40, 40, 17);
        f.SignArea = new Rect2I(mid - 20, wallTop + 40, 40, 17);
        FacadeWalls.Plinth(f, x0, wallW, 5, Ramp.Of(new Color(0.5f, 0.5f, 0.54f)));
        FacadeWalls.Band(c, x0, g - 52, wallW, 3, trimR);

        // Double steel doors in the middle under a flat canopy, with a bench each side.
        int bottom = FacadeOpenings.Stoop(f, mid, 36, 1, Ramp.Of(new Color(0.5f, 0.5f, 0.54f)));
        FacadeOpenings.Door(f, mid, bottom, 36, 46, Ramp.Of(team.Mixed(new Color(0.3f, 0.3f, 0.3f), 0.3f)), trimR, DoorStyle.Double);
        c.Rect(mid - 26, g - 56, 52, 4, f.Ink);
        c.Rect(mid - 25, g - 56, 50, 3, trimR.Base);
        c.Rect(mid - 25, g - 56, 50, 1, trimR.High);
        f.Use(mid - 27, g - 57, 54, 6);
        foreach (int side in new[] { -1, 1 })
        {
            int bx = mid + (side * 50) - 10;
            if (bx > x0 + 4 && bx + 20 < x1 - 4)
            {
                c.Rect(bx, g - 10, 20, 3, f.Ink);
                c.Rect(bx + 1, g - 10, 18, 2, FacadeColors.Wood(f));
                c.Rect(bx + 2, g - 8, 2, 8, f.Ink);
                c.Rect(bx + 16, g - 8, 2, 8, f.Ink);
            }
        }

        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 8, wallW, 60), wallR);
    }
}
