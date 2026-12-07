namespace Markwardt.ZombieSurvival;

/// <summary>Paints a picture house with a blade sign, a bulb lined marquee, poster cases and double doors.</summary>
internal static class TheaterPainter
{
    public static int Height(int w, int seed)
        => 150 + (FacadeLayout.Roll(seed, 1, 4) * 6);

    public static void Paint(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 3;
        int x1 = f.W - 4;
        int wallW = x1 - x0 + 1;
        int wallTop = f.H - 128;
        WallMaterial material = f.Pick(WallMaterial.Stucco, WallMaterial.Concrete, WallMaterial.Brick);
        Ramp wallR = Ramp.Of(material == WallMaterial.Brick ? FacadeColors.Brick(f) : FacadeColors.Wall(f));
        Ramp trimR = Ramp.Of(f.Pick(Color.FromHtml("d8ccb0"), Color.FromHtml("c0b090"), Color.FromHtml("a89c8c")));
        Ramp goldR = Ramp.Of(new Color(0.78f, 0.62f, 0.3f));
        Ramp doorR = Ramp.Of(f.Pick(new Color(0.42f, 0.14f, 0.16f), new Color(0.2f, 0.26f, 0.4f), new Color(0.16f, 0.3f, 0.26f)));
        FacadeWalls.Fill(f, x0, wallTop, wallW, f.H - wallTop, material, wallR);

        int mid = (x0 + x1) / 2;
        int towerW = Math.Max(26, wallW / 4);
        FacadeWalls.Fill(f, mid - (towerW / 2), wallTop - 14, towerW, 16, material, wallR);
        FacadeRoofs.Parapet(f, mid - (towerW / 2), mid + (towerW / 2), wallTop - 14, ParapetStyle.Stepped, trimR, 6);
        FacadeRoofs.Parapet(f, x0, x1, wallTop, f.Pick(ParapetStyle.Plain, ParapetStyle.Curved, ParapetStyle.Stepped), trimR, 6);
        FacadeWalls.Band(c, x0, wallTop + 6, wallW, 3, trimR);

        // Recessed painted panels and a poster hoarding above the marquee.
        int panels = Math.Max(2, wallW / 50);
        int[] px = FacadeLayout.SlotCenters(x0 + 10, x1 - 10, panels);
        for (int i = 0; i < panels; i++)
        {
            int pw = 20;
            int ph = 28;
            int top = wallTop + 18;
            c.Rect(px[i] - (pw / 2) - 1, top - 1, pw + 2, ph + 2, f.Ink);
            Color fill = f.Pick(Color.FromHtml("3a2a4a"), Color.FromHtml("2a3a4a"), Color.FromHtml("4a2a2a"), Color.FromHtml("2e4034"));
            c.Rect(px[i] - (pw / 2), top, pw, ph, fill);
            int shape = f.Int(0, 3);
            Color hue = f.Pick(Color.FromHtml("d8a840"), Color.FromHtml("c85a4a"), Color.FromHtml("8ac0c8"), Color.FromHtml("e0d8b8"));
            hue = hue.Mixed(fill, 0.35f);
            if (shape == 0)
            {
                c.Ellipse(px[i] - 6, top + 5, 12, 12, hue);
                c.Rect(px[i] - 7, top + 19, 14, 3, hue.Shadowed(0.2f));
            }
            else if (shape == 1)
            {
                c.Polygon([new(px[i] - 7, top + 20), new(px[i], top + 4), new(px[i] + 7, top + 20)], hue);
                c.Rect(px[i] - 7, top + 22, 14, 2, hue.Shadowed(0.2f));
            }
            else
            {
                c.Rect(px[i] - 6, top + 4, 12, 14, hue);
                c.Rect(px[i] - 6, top + 4, 12, 1, hue.Highlighted(0.2f));
                c.Rect(px[i] - 5, top + 20, 10, 2, hue.Shadowed(0.25f));
            }

            c.Rect(px[i] - (pw / 2), top + ph - 3, pw, 1, new Color(0.05f, 0.05f, 0.07f, 0.4f));
            f.Use(px[i] - (pw / 2) - 1, top - 1, pw + 2, ph + 2);
        }

        // The blade sign: a tall board of dead bulbs on the tower.
        int bladeX = mid + (towerW / 2) - 3;
        c.Rect(bladeX - 1, wallTop - 20, 8, 56, f.Ink);
        c.Rect(bladeX, wallTop - 19, 6, 54, goldR.Shade);
        c.Rect(bladeX, wallTop - 19, 1, 54, goldR.Light);
        for (int y = wallTop - 17; y < wallTop + 33; y += 4)
        {
            c.Rect(bladeX + 2, y, 2, 2, goldR.High.Mixed(new Color(0.4f, 0.4f, 0.44f), 0.3f));
        }

        FacadeWalls.Band(c, x0, f.H - 82, wallW, 3, trimR);
        int mw = Math.Min(wallW - 12, Math.Max(90, PixelFont.Measure(f.Name) + 30));
        int my = f.H - 78;
        int mx = mid - (mw / 2);
        c.Rect(mx - 1, my - 1, mw + 2, 21, f.Ink);
        c.Rect(mx, my, mw, 19, goldR.Base);
        c.Rect(mx, my, mw, 2, goldR.High);
        c.Rect(mx, my + 17, mw, 2, goldR.Shade);
        for (int x = mx + 3; x < mx + mw - 3; x += 5)
        {
            c.Set(x, my + 18, goldR.High.Mixed(new Color(0.4f, 0.4f, 0.44f), 0.25f));
            c.Set(x, my + 1, goldR.Dark);
        }

        Ramp boardR = Ramp.Of(new Color(0.12f, 0.1f, 0.14f));
        FacadeDecor.SignBoard(f, mx + 4, my + 3, mw - 8, 12, boardR, new Color(0.9f, 0.82f, 0.56f), f.Name, false, 1);
        c.Rect(mx + 6, my + 19, 2, 8, f.Ink);
        c.Rect(mx + mw - 8, my + 19, 2, 8, f.Ink);
        f.Use(mx - 1, my - 1, mw + 2, 21);

        FacadeWalls.Plinth(f, x0, wallW, 6, Ramp.Of(new Color(0.4f, 0.4f, 0.44f)));
        int bottom = FacadeOpenings.Stoop(f, mid, 40, f.Int(0, 2), Ramp.Of(new Color(0.5f, 0.5f, 0.54f)));
        FacadeOpenings.Door(f, mid, bottom, 40, 46, doorR, goldR, DoorStyle.Double);
        f.DoorX = mid;
        f.DoorW = 40;
        for (int side = -1; side <= 1; side += 2)
        {
            int cx = mid + (side * 44);
            if (cx - 14 < x0 + 4 || cx + 14 > x1 - 4)
            {
                continue;
            }

            c.Rect(cx - 11, f.H - 53, 22, 30, f.Ink);
            c.Rect(cx - 10, f.H - 52, 20, 28, goldR.Shade);
            c.Rect(cx - 9, f.H - 51, 18, 26, new Color(0.12f, 0.12f, 0.16f));
            Color hue = f.Pick(Color.FromHtml("a05a4a"), Color.FromHtml("4a6a90"), Color.FromHtml("b09a50"));
            c.Rect(cx - 7, f.H - 49, 14, 18, hue.Mixed(new Color(0.15f, 0.15f, 0.2f), 0.45f));
            c.Rect(cx - 5, f.H - 46, 10, 6, hue.Mixed(new Color(0.8f, 0.76f, 0.6f), 0.3f));
            c.Rect(cx - 7, f.H - 29, 14, 3, new Color(0.7f, 0.66f, 0.54f));
            c.Rect(cx - 9, f.H - 51, 18, 1, new Color(0.7f, 0.74f, 0.8f, 0.5f));
            f.Use(cx - 11, f.H - 53, 22, 30);
        }

        int booth = mid + (f.Chance(0.5f) ? -1 : 1) * Math.Min(wallW / 2 - 24, 74);
        if (booth - 8 > x0 + 4 && booth + 8 < x1 - 4 && f.IsFree(booth - 10, f.H - 44, 20, 28))
        {
            FacadeOpenings.Window(f, booth - 8, f.H - 40, 16, 24, goldR, bars: true);
        }

        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 10, wallW, f.H - wallTop - 90), wallR);
    }
}
