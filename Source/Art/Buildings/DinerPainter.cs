namespace Markwardt.ZombieSurvival;

/// <summary>Paints a low roadside diner with chrome and neon trim, a striped awning and a rooftop pole sign.</summary>
internal static class DinerPainter
{
    public static int Height(int w, int seed)
        => 112 + (FacadeLayout.Roll(seed, 1, 4) * 4);

    public static void Paint(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 4;
        int x1 = f.W - 5;
        int wallW = x1 - x0 + 1;
        int wallTop = f.H - 86;
        Color paint = f.Pick(new Color(0.62f, 0.7f, 0.72f), new Color(0.78f, 0.62f, 0.62f), new Color(0.84f, 0.8f, 0.7f), new Color(0.5f, 0.66f, 0.6f));
        Ramp wallR = Ramp.Of(paint.Mixed(new Color(0.5f, 0.5f, 0.55f), 0.3f));
        Ramp chrome = Ramp.Of(new Color(0.66f, 0.7f, 0.74f));
        Ramp trimR = Ramp.Of(new Color(0.82f, 0.8f, 0.74f));
        Color glow = f.Pick(new Color(1f, 0.4f, 0.55f), new Color(0.3f, 0.85f, 1f), new Color(1f, 0.7f, 0.25f));
        (Color a, Color b) = FacadeColors.Awning(f);
        FacadeWalls.Fill(f, x0, wallTop, wallW, f.H - wallTop, WallMaterial.Siding, wallR);

        int poleX = f.Chance(0.5f) ? x0 + (wallW / 4) : x1 - (wallW / 4);
        int signW = 40;
        int signTop = 3;
        c.Rect(poleX - 1, signTop + 20, 4, wallTop - signTop - 20, f.Ink);
        c.Rect(poleX, signTop + 20, 2, wallTop - signTop - 20, chrome.Shade);
        c.Rect(poleX - 14, signTop + 20, 3, wallTop - signTop - 20 + 2, f.Ink);
        c.Rect(poleX + 15, signTop + 20, 3, wallTop - signTop - 20 + 2, f.Ink);
        c.Rect(poleX - 13, signTop + 20, 1, wallTop - signTop - 20, chrome.Shade);
        c.Rect(poleX + 16, signTop + 20, 1, wallTop - signTop - 20, chrome.Shade);
        FacadeDecor.NeonSign(f, poleX - (signW / 2) + 1, signTop, signW, 20, "DINER", glow);
        c.Rect(poleX - (signW / 2) + 1, signTop + 19, signW, 1, glow.Darkened(0.4f));

        FacadeRoofs.Parapet(f, x0, x1, wallTop, ParapetStyle.Plain, chrome, 7);
        int boardW = Math.Min(wallW - 30, PixelFont.Measure(f.Name, 2) + 20);
        if (boardW < PixelFont.Measure(f.Name, 2) + 12)
        {
            boardW = Math.Min(wallW - 30, PixelFont.Measure(f.Name) + 16);
        }

        int bx = ((x0 + x1) / 2) - (boardW / 2);
        FacadeDecor.NeonSign(f, bx, wallTop + 9, boardW, 12, f.Name, glow);
        for (int side = 0; side < 2; side++)
        {
            int sx = side == 0 ? x0 + 3 : bx + boardW + 3;
            int ex = side == 0 ? bx - 3 : x1 - 3;
            if (ex - sx > 4)
            {
                c.Rect(sx, wallTop + 13, ex - sx, 4, chrome.Base);
                c.Rect(sx, wallTop + 13, ex - sx, 1, chrome.High);
                c.Rect(sx, wallTop + 15, ex - sx, 1, chrome.Shade);
                c.Rect(sx, wallTop + 17, ex - sx, 1, glow.WithAlpha(0.9f));
                c.Rect(sx, wallTop + 18, ex - sx, 1, glow.WithAlpha(0.3f));
            }
        }

        for (int px = x0; px < x1; px += 4)
        {
            c.Rect(px, wallTop + 6, 2, 2, (px / 4) % 2 == 0 ? new Color(0.12f, 0.12f, 0.14f) : new Color(0.85f, 0.85f, 0.82f));
        }

        FacadeDecor.Awning(f, x0 + 2, f.H - 60, wallW - 4, 10, a, b, true);
        FacadeWalls.Pilaster(c, x0, wallTop + 6, 6, f.H - wallTop - 6, chrome);
        FacadeWalls.Pilaster(c, x1 - 5, wallTop + 6, 6, f.H - wallTop - 6, chrome);
        int doorX = f.Chance(0.5f) ? ((x0 + x1) / 2) : (f.Chance(0.5f) ? x1 - 30 : x0 + 30);
        int doorLo = doorX - 17;
        int doorHi = doorX + 17;
        FacadeWalls.Plinth(f, x0, wallW, 5, chrome);
        if (doorLo - (x0 + 7) > 30)
        {
            FacadeParts.ShopWindow(f, x0 + 7, f.H - 49, doorLo - (x0 + 7) - 1, 40, chrome, ShopDisplay.Booths, null, Math.Max(1, (doorLo - x0) / 45));
        }

        if ((x1 - 6) - doorHi > 30)
        {
            FacadeParts.ShopWindow(f, doorHi + 1, f.H - 49, (x1 - 6) - doorHi - 1, 40, chrome, ShopDisplay.Booths, null, Math.Max(1, (x1 - doorHi) / 45));
        }

        int bottom = FacadeOpenings.Stoop(f, doorX, 28, 1, Ramp.Of(new Color(0.5f, 0.5f, 0.54f)));
        FacadeOpenings.Door(f, doorX, bottom, 28, 46, Ramp.Of(glow.Darkened(0.35f)), chrome, DoorStyle.Glass);
        f.DoorX = doorX;
        f.SignY = wallTop + 9;
        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 24, wallW, f.H - wallTop - 24), wallR);
        if (f.Chance(0.4f))
        {
            FacadeDecor.Bin(f, doorX > f.W / 2 ? x0 + 8 : x1 - 18);
        }
    }
}
