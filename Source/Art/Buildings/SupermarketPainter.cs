namespace Markwardt.ZombieSurvival;

/// <summary>Paints a wide supermarket with a big roof sign, a glass front, automatic doors and a cart corral.</summary>
internal static class SupermarketPainter
{
    public static int Height(int w, int seed)
        => 118 + (FacadeLayout.Roll(seed, 1, 4) * 6);

    public static void Paint(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 4;
        int x1 = f.W - 5;
        int wallW = x1 - x0 + 1;
        int wallTop = f.H - 84;
        Color brand = f.Pick(new Color(0.7f, 0.22f, 0.2f), new Color(0.2f, 0.5f, 0.3f), new Color(0.2f, 0.38f, 0.65f), new Color(0.82f, 0.56f, 0.16f));
        Ramp brandR = Ramp.Of(brand.Mixed(new Color(0.5f, 0.5f, 0.55f), 0.18f));
        WallMaterial material = f.Pick(WallMaterial.Concrete, WallMaterial.Stucco, WallMaterial.Brick);
        Ramp wallR = Ramp.Of(material == WallMaterial.Brick ? FacadeColors.Brick(f) : FacadeColors.Wall(f).Mixed(new Color(0.7f, 0.7f, 0.7f), 0.4f));
        Ramp trimR = Ramp.Of(new Color(0.8f, 0.8f, 0.76f));
        FacadeWalls.Fill(f, x0, wallTop, wallW, f.H - wallTop, material, wallR);

        int text2 = PixelFont.Measure(f.Name, 2);
        int signW = Math.Min(wallW - 60, Math.Max(90, text2 + 20));
        int signX = f.Chance(0.5f) ? ((x0 + x1) / 2) - (signW / 2) : x0 + 20;
        int signY = wallTop - 25;
        c.Rect(signX + 8, signY + 22, 5, 25, f.Ink);
        c.Rect(signX + 9, signY + 22, 3, 25, trimR.Shade);
        c.Rect(signX + signW - 13, signY + 22, 5, 25, f.Ink);
        c.Rect(signX + signW - 12, signY + 22, 3, 25, trimR.Shade);
        FacadeDecor.SignBoard(f, signX, signY, signW, 22, brandR, new Color(0.94f, 0.92f, 0.84f), f.Name, true, 2);
        FacadeRoofs.Parapet(f, x0, x1, wallTop, ParapetStyle.Plain, trimR, 7);
        int rx = f.Int(x0 + 8, x1 - 60);
        if (Math.Abs(rx - signX) < 20 || (rx > signX - 40 && rx < signX + signW))
        {
            rx = signX > (x0 + x1) / 2 ? x0 + 12 : x1 - 70;
        }

        FacadeRoofs.AcUnit(f, rx, wallTop + 2, 18);
        FacadeRoofs.AcUnit(f, rx + 26, wallTop + 2, 18);
        c.Rect(x0, wallTop + 8, wallW, 3, brandR.Base);
        c.Rect(x0, wallTop + 8, wallW, 1, brandR.Light);
        FacadeWalls.Band(c, x0 - 1, f.H - 66, wallW + 2, 4, trimR);
        c.Rect(x0, f.H - 62, wallW, 8, brandR.Base);
        c.Rect(x0, f.H - 62, wallW, 1, brandR.Light);
        c.Rect(x0, f.H - 55, wallW, 1, brandR.Shade);
        for (int px = x0 + 3; px < x1 - 8; px += 24)
        {
            PixelFont.Draw(c, "OPEN 24 HR", px, f.H - 60, brandR.High.WithAlpha(0.35f));
            px += 20;
        }

        FacadeWalls.Plinth(f, x0, wallW, 5, trimR);
        int doorX = f.Chance(0.5f) ? (x0 + x1) / 2 : (f.Chance(0.5f) ? x0 + (wallW / 3) : x1 - (wallW / 3));
        int doorLo = doorX - 23;
        int doorHi = doorX + 23;
        bool corralLeft = doorX > (x0 + x1) / 2;
        int corralW = 40;
        ShopDisplay display = f.Pick(ShopDisplay.Goods, ShopDisplay.Goods, ShopDisplay.Bottles);
        if (doorLo - (x0 + 7) > 24)
        {
            FacadeParts.ShopWindow(f, x0 + 7, f.H - 53, doorLo - (x0 + 7) - 1, 43, trimR, display, "SALE", Math.Max(1, (doorLo - x0) / 50));
        }

        if ((x1 - 6) - doorHi > 24)
        {
            FacadeParts.ShopWindow(f, doorHi + 1, f.H - 53, (x1 - 6) - doorHi - 1, 43, trimR, display, "FRESH", Math.Max(1, (x1 - doorHi) / 50));
        }

        FacadeWalls.Pilaster(c, x0, f.H - 66, 6, 66, trimR);
        FacadeWalls.Pilaster(c, x1 - 5, f.H - 66, 6, 66, trimR);
        int bottom = FacadeOpenings.Stoop(f, doorX, 40, 1, Ramp.Of(new Color(0.5f, 0.5f, 0.54f)));
        FacadeOpenings.Door(f, doorX, bottom, 40, 46, Ramp.Of(new Color(0.55f, 0.58f, 0.6f)), trimR, DoorStyle.Double);
        f.DoorX = doorX;
        f.DoorW = 40;
        f.SignY = signY;
        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 14, wallW, 14), wallR);
        FacadeDecor.CartCorral(f, corralLeft ? x0 + 10 : x1 - 10 - corralW, corralW);
        if (f.Chance(0.4f + (0.2f * f.Ruin)))
        {
            FacadeDecor.Bin(f, corralLeft ? x1 - 16 : x0 + 8);
        }
    }
}
