namespace Markwardt.ZombieSurvival;

/// <summary>Paints the roadside styles of a garage and a diner: a gas station with a canopy over pumps, a row of numbered garage bays and a drive through with a service window.</summary>
internal static class RoadsidePainter
{
    private static readonly Color[] brands = [new(0.78f, 0.2f, 0.18f), new(0.2f, 0.4f, 0.72f), new(0.22f, 0.6f, 0.36f), new(0.88f, 0.54f, 0.16f)];

    /// <summary>Returns the height of a style: a gas station is tall enough for its price sign, a bay row and a drive through are low.</summary>
    public static int Height(FacadeStyle style, int seed)
        => style switch
        {
            FacadeStyle.GasStation => 126 + (FacadeLayout.Roll(seed, 1, 3) * 3),
            FacadeStyle.GarageRow => 112 + (FacadeLayout.Roll(seed, 1, 3) * 3),
            _ => 118 + (FacadeLayout.Roll(seed, 1, 3) * 3),
        };

    /// <summary>Paints a kiosk beside a flat canopy on two columns with one or two pumps under it and a price sign on a pole.</summary>
    public static void GasStation(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 4;
        int x1 = f.W - 5;
        int wallW = x1 - x0 + 1;
        int g = f.Ground;
        bool kioskLeft = f.Chance(0.5f);
        int kw = Math.Clamp(wallW * 55 / 100, 80, 112);
        int kx0 = kioskLeft ? x0 : x1 - kw + 1;
        int kx1 = kx0 + kw - 1;
        int wallTop = f.H - 70;
        Color brand = f.Pick(brands);
        Ramp brandR = Ramp.Of(brand);
        Ramp wallR = Ramp.Of(f.Pick(new Color(0.8f, 0.78f, 0.7f), new Color(0.7f, 0.74f, 0.76f), new Color(0.84f, 0.8f, 0.66f)));
        Ramp trimR = Ramp.Of(new Color(0.72f, 0.72f, 0.74f));
        Ramp stoneR = Ramp.Of(new Color(0.5f, 0.5f, 0.54f));
        Ramp steel = Ramp.Of(new Color(0.62f, 0.64f, 0.68f));
        Color glow = f.Pick(new Color(1f, 0.82f, 0.4f), new Color(0.5f, 0.9f, 1f), new Color(1f, 0.5f, 0.45f));
        FacadeWalls.Fill(f, kx0, wallTop, kw, f.H - wallTop, WallMaterial.Stucco, wallR);
        FacadeRoofs.Parapet(f, kx0, kx1, wallTop, ParapetStyle.Plain, brandR, 6);
        FacadeWalls.Plinth(f, kx0, kw, 4, stoneR);

        // The canopy covers the pump side and reaches a little way over the kiosk.
        int cy = f.H - 96;
        int cx0 = kioskLeft ? kx1 - 6 : x0;
        int cx1 = kioskLeft ? x1 : kx0 + 6;
        int cw = cx1 - cx0 + 1;
        int farColumn = kioskLeft ? x1 - 4 : x0;
        int nearColumn = kioskLeft ? cx0 + 4 : cx1 - 9;
        int areaX0 = kioskLeft ? kx1 + 4 : x0 + 6;
        int areaX1 = kioskLeft ? x1 - 6 : kx0 - 4;
        int lotX0 = kioskLeft ? kx1 + 1 : x0;
        int lotX1 = kioskLeft ? x1 : kx0 - 1;
        int pumps = areaX1 - areaX0 > 70 ? 2 : 1;
        BackWall(f, lotX0, lotX1 - lotX0 + 1, cy + 9, areaX0 + ((areaX1 - areaX0) / 2), pumps == 2, wallR, brandR);
        foreach (int colX in new[] { farColumn, nearColumn })
        {
            c.Rect(colX - 1, cy + 9, 7, g - cy - 9, f.Ink);
            c.Rect(colX, cy + 9, 5, g - cy - 9, steel.Base);
            c.Rect(colX, cy + 9, 1, g - cy - 9, steel.High);
            c.Rect(colX + 4, cy + 9, 1, g - cy - 9, steel.Shade);
            c.Rect(colX - 2, g - 4, 9, 4, stoneR.Base);
            c.Rect(colX - 2, g - 4, 9, 1, stoneR.High);
        }

        // The island and the pumps stand between the columns, in front of a low block wall around the lot, so the building line has no gap at its foot.
        LotWall(f, lotX0, lotX1 - lotX0 + 1, f.H - 40, wallR, stoneR);
        c.Rect(areaX0, g - 3, areaX1 - areaX0 + 1, 3, stoneR.Light);
        c.Rect(areaX0, g - 3, areaX1 - areaX0 + 1, 1, stoneR.High);
        Color body = f.Pick(new Color(0.84f, 0.84f, 0.82f), brand.Mixed(Colors.White, 0.35f), new Color(0.3f, 0.34f, 0.4f));
        for (int i = 0; i < pumps; i++)
        {
            int px = areaX0 + ((areaX1 - areaX0) * (i + 1) / (pumps + 1));
            Pump(f, px, g - 3, body, brandR, glow);
        }

        // The slab: a bright top, a stripe in the brand color and a dark underside.
        FacadeWalls.Band(c, cx0, cy, cw, 9, trimR);
        c.Rect(cx0 + 1, cy + 4, cw - 2, 3, brandR.Base);
        c.Rect(cx0 + 1, cy + 4, cw - 2, 1, brandR.High);
        c.Rect(cx0 + 1, cy + 9, cw - 2, 2, new Color(0.05f, 0.04f, 0.08f, 0.45f));
        f.Use(cx0 - 1, cy - 1, cw + 2, 12);
        for (int px = cx0 + 3; px < cx1 - 3; px += 5)
        {
            c.Set(px, cy + 8, Colors.White.Darkened(0.2f));
        }

        // The price sign on a pole stands on the canopy at the far end.
        int poleX = Math.Clamp(farColumn + 2, x0 + 22, x1 - 22);
        c.Rect(poleX - 1, 19, 3, cy - 18, f.Ink);
        c.Rect(poleX, 19, 1, cy - 19, steel.High);
        FacadeDecor.NeonSign(f, poleX - 17, 3, 34, 16, "GAS", glow);
        f.Use(poleX - 2, 18, 5, cy - 18);

        // The kiosk: a sign board, a window and a glass door.
        int doorX = kioskLeft ? kx0 + 24 : kx1 - 24;
        int winX = kioskLeft ? kx0 + 44 : kx0 + 8;
        int winW = kw - 44 - 8;
        if (winW >= 14)
        {
            FacadeOpenings.Window(f, winX, f.H - 44, Math.Min(winW, 50), 28, trimR, bars: f.Chance(0.3f));
        }

        int bottom = FacadeOpenings.Stoop(f, doorX, 28, 1, stoneR);
        FacadeOpenings.Door(f, doorX, bottom, 28, 46, Ramp.Of(brand.Mixed(new Color(0.2f, 0.2f, 0.24f), 0.5f)), trimR, DoorStyle.Glass);
        FacadeWeather.Apply(f, new Rect2I(kx0, wallTop + 20, kw, f.H - wallTop - 20), wallR);
        int boardW = Math.Min(kw - 10, PixelFont.Measure(f.Name) + 12);
        FacadeDecor.SignBoard(f, kx0 + ((kw - boardW) / 2), wallTop + 6, boardW, 12, Ramp.Of(new Color(0.16f, 0.18f, 0.24f)), new Color(0.94f, 0.88f, 0.5f), f.Name, true, 1);
        FacadeDecor.Tires(f, kioskLeft ? kx0 + 1 : kx1 - 14, f.Int(2, 4));
    }

    // The service wall under the canopy, in its shade, so the sky never shows through the station: a shutter to the workshop between the pumps (or beside a lone one) and a stripe in the brand color.
    private static void BackWall(FacadeContext f, int x, int w, int top, int middle, bool twoPumps, Ramp wallR, Ramp brand)
    {
        FacadeCanvas c = f.C;
        int bottom = f.H - 40;
        Ramp shade = Ramp.Of(wallR.Base.Mixed(new Color(0.24f, 0.25f, 0.32f), 0.55f));
        c.Rect(x, top, w, bottom - top, shade.Base);
        for (int px = x + 5; px < x + w - 1; px += 6)
        {
            c.Rect(px, top, 1, bottom - top, shade.Shade);
            c.Rect(px + 1, top, 1, bottom - top, shade.Light);
        }

        c.Rect(x, top + 8, w, 3, brand.Shade);
        int sw = Math.Min(22, w - 24);
        if (sw >= 12)
        {
            int sx = Math.Clamp(twoPumps ? middle - (sw / 2) : middle + 10, x + 3, x + w - sw - 3);
            c.Rect(sx - 1, top + 15, sw + 2, bottom - top - 15, f.Ink);
            for (int row = top + 16; row < bottom; row += 4)
            {
                c.Rect(sx, row, sw, Math.Min(3, bottom - row), shade.Base.Darkened(0.18f));
                c.Rect(sx, row, sw, 1, shade.Light);
            }
        }

        c.Rect(x, top, w, 5, new Color(0.05f, 0.04f, 0.08f, 0.4f));
        c.Rect(x, top, 1, bottom - top, f.Ink);
    }

    private static void LotWall(FacadeContext f, int x, int w, int top, Ramp wallR, Ramp stoneR)
    {
        FacadeCanvas c = f.C;
        Ramp dark = Ramp.Of(wallR.Base.Mixed(new Color(0.4f, 0.4f, 0.44f), 0.55f));
        FacadeWalls.Fill(f, x, top, w, f.H - top, WallMaterial.Concrete, dark);
        FacadeWalls.Band(c, x - 1, top - 2, w + 2, 4, stoneR);
        for (int px = x + 16; px < x + w - 4; px += 24)
        {
            c.Rect(px, top + 4, 1, f.H - top - 8, dark.Shade);
        }
    }

    private static void Pump(FacadeContext f, int cx, int baseY, Color body, Ramp brand, Color glow)
    {
        FacadeCanvas c = f.C;
        int x = cx - 6;
        int top = baseY - 30;
        c.Rect(x - 1, top - 1, 14, 31, f.Ink);
        c.Rect(x, top, 12, 30, body);
        c.Rect(x, top, 1, 30, body.Lightened(0.3f));
        c.Rect(x + 11, top, 1, 30, body.Shadowed(0.3f));
        c.Rect(x, top, 12, 9, new Color(0.18f, 0.2f, 0.26f));
        c.Rect(x + 2, top + 2, 8, 4, glow.Darkened(0.6f));
        c.Rect(x + 2, top + 2, 8, 1, glow.Darkened(0.35f));
        c.Rect(x, top + 10, 12, 3, brand.Base);
        c.Rect(x, top + 10, 12, 1, brand.High);
        c.Rect(x + 3, top + 17, 6, 9, new Color(0.16f, 0.17f, 0.2f));
        c.Line(x + 12, top + 15, x + 15, top + 20, f.Ink);
        c.Line(x + 15, top + 20, x + 14, top + 28, f.Ink);
        c.Rect(x + 13, top + 14, 2, 3, brand.Dark);
        f.Use(x - 1, top - 1, 17, 31);
    }

    /// <summary>Paints a low block with a row of roll up bays, each with its number painted large on the door, a name board over the bays and a small office door at one end.</summary>
    public static void GarageRow(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 4;
        int x1 = f.W - 5;
        int wallW = x1 - x0 + 1;
        int wallTop = f.H - 72;
        WallMaterial material = f.Pick(WallMaterial.Brick, WallMaterial.Concrete, WallMaterial.Concrete);
        Ramp wallR = Ramp.Of(material == WallMaterial.Brick ? FacadeColors.Brick(f) : FacadeColors.Wall(f).Mixed(new Color(0.55f, 0.55f, 0.58f), 0.5f));
        Ramp trimR = Ramp.Of(f.Pick(new Color(0.78f, 0.74f, 0.6f), new Color(0.5f, 0.52f, 0.56f)));
        Ramp rollR = Ramp.Of(f.Pick(new Color(0.62f, 0.62f, 0.64f), new Color(0.6f, 0.36f, 0.3f), new Color(0.36f, 0.5f, 0.6f), new Color(0.74f, 0.62f, 0.3f)));
        Ramp stoneR = Ramp.Of(new Color(0.46f, 0.46f, 0.5f));
        FacadeWalls.Fill(f, x0, wallTop, wallW, f.H - wallTop, material, wallR);
        FacadeRoofs.Parapet(f, x0, x1, wallTop, f.Pick(ParapetStyle.Plain, ParapetStyle.Stepped), trimR, 7);
        int bayW = 38;
        int pitch = 44;
        int bays = Math.Clamp((wallW - 8 - 34) / pitch, 2, 4);
        bool officeLeft = f.Chance(0.5f);
        int rowW = (bays * pitch) - (pitch - bayW);
        int bayStart = officeLeft ? x1 - 6 - rowW : x0 + 6;
        int digit = 1 + FacadeLayout.Roll(f.Seed, 3, 5);
        for (int i = 0; i < bays; i++)
        {
            int bx = bayStart + (i * pitch) + 3;
            FacadeDecor.RollUpDoor(f, bx, f.H - 1, bayW - 6, 40, rollR);
            FacadeWalls.Band(c, bx - 4, f.H - 47, bayW - 6 + 8, 4, trimR);
            string text = (digit + i).ToString();
            int tx = bx + ((bayW - 6) / 2) - 4;
            PixelFont.Draw(c, text, tx + 1, f.H - 36, new Color(0.12f, 0.12f, 0.16f), 3);
            PixelFont.Draw(c, text, tx, f.H - 37, new Color(0.96f, 0.94f, 0.86f), 3);
        }

        int officeX = officeLeft ? x0 + 20 : x1 - 20;
        int bottom = FacadeOpenings.Stoop(f, officeX, 24, 1, stoneR);
        FacadeOpenings.Door(f, officeX, bottom, 24, 44, Ramp.Of(FacadeColors.Door(f)), trimR, DoorStyle.Steel);
        PixelFont.Draw(c, "OFFICE", officeX - (PixelFont.Measure("OFFICE") / 2), bottom - 55, new Color(0.9f, 0.86f, 0.7f));
        f.Use(officeX - (PixelFont.Measure("OFFICE") / 2) - 1, bottom - 56, PixelFont.Measure("OFFICE") + 2, 7);
        FacadeWalls.Plinth(f, x0, wallW, 4, stoneR);
        int boardW = Math.Min(rowW - 4, PixelFont.Measure(f.Name) + 14);
        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 22, wallW, f.H - wallTop - 22), wallR);
        FacadeDecor.SignBoard(f, bayStart + ((rowW - boardW) / 2), wallTop + 8, boardW, 12, Ramp.Of(f.Pick(new Color(0.2f, 0.24f, 0.32f), new Color(0.5f, 0.18f, 0.16f), new Color(0.2f, 0.2f, 0.22f))), new Color(0.94f, 0.88f, 0.5f), f.Name, true, 1);
        if (f.Chance(0.4f))
        {
            FacadeDecor.Bin(f, officeLeft ? x0 + 40 : x1 - 50);
        }
    }

    /// <summary>Paints a fast food building with a pole sign, an entrance with windows at one end and a service window under a striped canopy at the other, with a menu board and speaker standing in front of it.</summary>
    public static void DriveThrough(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 4;
        int x1 = f.W - 5;
        int wallW = x1 - x0 + 1;
        int g = f.Ground;
        int wallTop = f.H - 72;
        Color brand = f.Pick(brands);
        Ramp brandR = Ramp.Of(brand);
        Ramp wallR = Ramp.Of(f.Pick(new Color(0.84f, 0.8f, 0.7f), new Color(0.78f, 0.62f, 0.62f), new Color(0.62f, 0.7f, 0.72f), new Color(0.84f, 0.74f, 0.5f)));
        Ramp chrome = Ramp.Of(new Color(0.66f, 0.7f, 0.74f));
        Ramp stoneR = Ramp.Of(new Color(0.5f, 0.5f, 0.54f));
        Color glow = f.Pick(new Color(1f, 0.4f, 0.55f), new Color(0.3f, 0.85f, 1f), new Color(1f, 0.7f, 0.25f));
        bool serviceRight = f.Chance(0.5f);
        int serviceW = 58;
        int sx0 = serviceRight ? x1 - serviceW + 1 : x0;
        int sx1 = sx0 + serviceW - 1;
        int ex0 = serviceRight ? x0 : sx1 + 1;
        int ex1 = serviceRight ? sx0 - 1 : x1;
        FacadeWalls.Fill(f, x0, wallTop, wallW, f.H - wallTop, WallMaterial.Stucco, wallR);
        FacadeRoofs.Parapet(f, x0, x1, wallTop, ParapetStyle.Plain, brandR, 7);
        FacadeWalls.Plinth(f, x0, wallW, 4, chrome);

        // The pole sign over the entrance end.
        int poleX = serviceRight ? x0 + 26 : x1 - 26;
        c.Rect(poleX - 1, 16, 3, wallTop - 14, f.Ink);
        c.Rect(poleX, 16, 1, wallTop - 16, chrome.High);
        FacadeDecor.NeonSign(f, poleX - 23, 3, 46, 13, "DRIVE THRU", glow);
        f.Use(poleX - 2, 15, 5, wallTop - 15);

        // The service end: a window with a counter under a striped canopy on two posts.
        int canopyY = f.H - 62;
        FacadeWalls.Band(c, sx0, canopyY, serviceW, 7, brandR);
        for (int px = sx0 + 1; px < sx1; px += 6)
        {
            c.Rect(px, canopyY + 1, 3, 5, Colors.White.Darkened(0.12f));
        }

        c.Rect(sx0, canopyY + 7, serviceW, 2, new Color(0.05f, 0.04f, 0.08f, 0.45f));
        f.Use(sx0, canopyY - 1, serviceW, 11);
        int hatchX = serviceRight ? sx0 + 6 : sx1 - 6 - 22;
        FacadeOpenings.Window(f, hatchX, g - 44, 22, 16, chrome, sill: false);
        FacadeWalls.Band(c, hatchX - 3, g - 28, 28, 3, chrome);
        foreach (int postX in new[] { sx0 + 1, sx1 - 3 })
        {
            c.Rect(postX - 1, canopyY + 9, 5, g - canopyY - 9, f.Ink);
            c.Rect(postX, canopyY + 9, 3, g - canopyY - 9, chrome.Base);
            c.Rect(postX, canopyY + 9, 1, g - canopyY - 9, chrome.High);
        }

        // The menu board and its speaker stand in the lane in front of the wall.
        int menuX = serviceRight ? sx1 - 24 : sx0 + 8;
        int menuTop = g - 40;
        c.Rect(menuX - 1, menuTop - 1, 18, 28, f.Ink);
        c.Rect(menuX, menuTop, 16, 26, new Color(0.14f, 0.14f, 0.18f));
        c.Rect(menuX, menuTop, 16, 4, brandR.Base);
        c.Rect(menuX, menuTop, 16, 1, brandR.High);
        for (int row = 0; row < 5; row++)
        {
            Color tone = row % 2 == 0 ? new Color(0.9f, 0.84f, 0.6f) : new Color(0.7f, 0.74f, 0.8f);
            c.Rect(menuX + 2, menuTop + 6 + (row * 4), 9, 1, tone.Darkened(0.2f));
            c.Rect(menuX + 12, menuTop + 6 + (row * 4), 2, 1, tone.Darkened(0.2f));
        }

        c.Rect(menuX + 6, menuTop + 26, 4, 14, f.Ink);
        c.Rect(menuX + 7, menuTop + 26, 2, 13, chrome.Shade);
        c.Rect(menuX + 13, menuTop + 32, 5, 5, f.Ink);
        c.Rect(menuX + 14, menuTop + 33, 3, 3, new Color(0.3f, 0.32f, 0.36f));
        f.Use(menuX - 1, menuTop - 1, 22, 42);

        // The entrance end: a glass door with a booth window on each side where there is room.
        int doorX = (ex0 + ex1) / 2;
        int doorLo = doorX - 17;
        int doorHi = doorX + 17;
        if (doorLo - (ex0 + 4) > 22)
        {
            FacadeParts.ShopWindow(f, ex0 + 4, g - 49, doorLo - (ex0 + 4) - 1, 40, chrome, ShopDisplay.Booths, null, 1);
        }

        if ((ex1 - 4) - doorHi > 22)
        {
            FacadeParts.ShopWindow(f, doorHi + 1, g - 49, (ex1 - 4) - doorHi - 1, 40, chrome, ShopDisplay.Booths, null, 1);
        }

        int bottom = FacadeOpenings.Stoop(f, doorX, 28, 1, stoneR);
        FacadeOpenings.Door(f, doorX, bottom, 28, 46, Ramp.Of(brand.Darkened(0.3f)), chrome, DoorStyle.Glass);
        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 24, wallW, f.H - wallTop - 24), wallR);
        int boardW = Math.Min(ex1 - ex0 - 8, PixelFont.Measure(f.Name) + 14);
        FacadeDecor.NeonSign(f, ((ex0 + ex1) / 2) - (boardW / 2), wallTop + 9, boardW, 12, f.Name, glow);
    }
}
