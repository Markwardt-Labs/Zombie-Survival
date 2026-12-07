namespace Markwardt.ZombieSurvival;

/// <summary>Paints a tall hotel with a street canopy, a vertical sign and many windows.</summary>
internal static class HotelPainter
{
    public static int Height(int w, int seed)
        => FacadeLayout.Roll(seed, 1, 2) == 0 ? 196 : 200;

    public static void Paint(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int floors = f.H >= 200 ? 5 : 4;
        int s = floors == 5 ? 27 : 34;
        int x0 = 3;
        int x1 = f.W - 4;
        int wallW = x1 - x0 + 1;
        int mid = f.W / 2;
        int g0 = f.H - 58;
        int wallTop = g0 - (s * (floors - 1)) - 22;
        WallMaterial material = f.Pick(WallMaterial.Brick, WallMaterial.Stucco, WallMaterial.Stone);
        Ramp wallR = Ramp.Of(material == WallMaterial.Brick ? FacadeColors.Brick(f) : FacadeColors.Wall(f));
        Ramp trimR = Ramp.Of(f.Pick(new Color(0.8f, 0.76f, 0.64f), new Color(0.7f, 0.7f, 0.68f)));
        Ramp goldR = Ramp.Of(new Color(0.7f, 0.56f, 0.28f));
        Ramp stoneR = Ramp.Of(new Color(0.5f, 0.5f, 0.54f));
        FacadeWalls.Fill(f, x0, wallTop, wallW, f.H - wallTop, material, wallR);
        FacadeWalls.Quoins(f, x0, wallTop + 22, wallW, f.H - wallTop - 28, trimR);
        int rx = f.Int(x0 + 30, x1 - 60);
        if (f.Chance(0.5f))
        {
            FacadeRoofs.AcUnit(f, rx, wallTop + 2, 18);
            FacadeRoofs.Vent(f, rx + 26, wallTop + 2);
        }
        else
        {
            FacadeRoofs.Antenna(f, rx, wallTop + 2, 10);
            FacadeRoofs.Dish(f, rx + 20, wallTop + 2);
        }

        FacadeRoofs.Parapet(f, x0, x1, wallTop, f.Pick(ParapetStyle.Stepped, ParapetStyle.Pediment, ParapetStyle.Plain), trimR, 8);
        int boardW = Math.Min(wallW - 60, PixelFont.Measure(f.Name) + 18);
        FacadeDecor.SignBoard(f, mid - (boardW / 2), wallTop + 9, boardW, 12, Ramp.Of(new Color(0.2f, 0.16f, 0.2f)), new Color(0.86f, 0.74f, 0.4f), f.Name, true, 1);
        bool signLeft = f.Chance(0.5f);
        int reserveL = signLeft ? 26 : 8;
        int reserveR = signLeft ? 8 : 26;
        int pitch = 24;
        int count = Math.Max(4, (wallW - reserveL - reserveR) / pitch);
        int start = x0 + reserveL + ((wallW - reserveL - reserveR - (count * pitch)) / 2);
        for (int i = 1; i < floors; i++)
        {
            int top = g0 - (s * i);
            int wy = top + 7;
            FacadeWalls.Band(c, x0, top + s - 1, wallW, 3, trimR);
            for (int k = 0; k < count; k++)
            {
                int wx = start + (k * pitch) + 5;
                FacadeOpenings.Window(f, wx, wy, 14, 17, trimR, arch: i == floors - 1, bars: false);
                if (i % 2 == 0 && k % 3 == 1 && f.Chance(0.4f))
                {
                    FacadeDecor.Balcony(f, wx - 3, wy + 20, 20, stoneR);
                }
            }
        }

        FacadeWalls.Band(c, x0, g0 - 1, wallW, 3, trimR);
        int signX = signLeft ? x0 + 5 : x1 - 18;
        int signY = wallTop + 26;
        c.Rect(signX - 1, signY - 1, 16, 48, f.Ink);
        c.Rect(signX, signY, 14, 46, new Color(0.2f, 0.16f, 0.2f));
        c.Rect(signX, signY, 14, 1, new Color(0.4f, 0.36f, 0.4f));
        c.Rect(signX, signY, 1, 46, new Color(0.34f, 0.3f, 0.34f));
        Color glow = f.Pick(new Color(1f, 0.45f, 0.45f), new Color(1f, 0.82f, 0.4f), new Color(0.5f, 0.9f, 1f));
        if (f.Ruined(0.3f))
        {
            glow = glow.Darkened(0.55f);
        }

        for (int i = 0; i < 5; i++)
        {
            PixelFont.Draw(c, "HOTEL"[i].ToString(), signX + 5, signY + 4 + (i * 8), glow.WithAlpha(0.3f), 1);
            PixelFont.Draw(c, "HOTEL"[i].ToString(), signX + 4, signY + 4 + (i * 8), glow, 1);
        }

        f.Use(signX - 1, signY - 1, 16, 48);
        f.SignY = wallTop + 9;
        FacadeWalls.Plinth(f, x0, wallW, 7, stoneR);
        int doorX = mid;
        int sideLeft = doorX - 52;
        int sideRight = doorX + 52;
        int[] lc = FacadeLayout.SlotCenters(x0 + 8, sideLeft, Math.Max(1, (sideLeft - x0) / 40));
        int[] rc = FacadeLayout.SlotCenters(sideRight, x1 - 8, Math.Max(1, (x1 - sideRight) / 40));
        foreach (int cx in lc.Concat(rc))
        {
            FacadeOpenings.Window(f, cx - 9, f.H - 44, 18, 30, trimR, arch: true, bars: f.Chance(0.3f));
        }

        int bottom = FacadeOpenings.Stoop(f, doorX, 44, 2, stoneR);
        FacadeOpenings.Door(f, doorX, bottom, 40, 46, Ramp.Of(new Color(0.34f, 0.24f, 0.2f)), goldR, DoorStyle.Double);
        f.DoorX = doorX;
        f.DoorW = 40;
        int canopyY = bottom - 54;
        FacadeWalls.Band(c, doorX - 50, canopyY, 100, 6, goldR);
        c.Rect(doorX - 50, canopyY + 6, 100, 1, f.Ink);
        c.Rect(doorX - 49, canopyY + 7, 98, 2, new Color(0.05f, 0.04f, 0.08f, 0.4f));
        for (int px = doorX - 46; px < doorX + 46; px += 6)
        {
            c.Set(px, canopyY + 3, goldR.High);
        }

        foreach (int sx in new[] { doorX - 50, doorX + 45 })
        {
            c.Rect(sx - 1, canopyY + 7, 7, f.H - canopyY - 7 - 7, f.Ink);
            c.Rect(sx, canopyY + 7, 5, f.H - canopyY - 7 - 7, goldR.Base);
            c.Rect(sx, canopyY + 7, 1, f.H - canopyY - 7 - 7, goldR.High);
            c.Rect(sx + 4, canopyY + 7, 1, f.H - canopyY - 7 - 7, goldR.Shade);
        }

        f.Use(doorX - 50, canopyY, 100, 9);
        FacadeDecor.Lamp(f, doorX - 44, canopyY + 10, FacadeColors.Warm);
        FacadeDecor.Lamp(f, doorX + 44, canopyY + 10, FacadeColors.Warm);
        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 24, wallW, f.H - wallTop - 24), wallR);
        if (f.Chance(0.4f))
        {
            FacadeDecor.Bin(f, signLeft ? x1 - 16 : x0 + 8);
        }
    }
}
