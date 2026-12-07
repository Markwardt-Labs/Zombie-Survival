namespace Markwardt.ZombieSurvival;

/// <summary>Paints a brick school with a pedimented entrance, a clock cupola and a flagpole.</summary>
internal static class SchoolPainter
{
    public static int Height(int w, int seed)
        => 164 + (FacadeLayout.Roll(seed, 1, 4) * 5);

    public static void Paint(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 3;
        int x1 = f.W - 4;
        int wallW = x1 - x0 + 1;
        int mid = f.W / 2;
        int wallTop = f.H - 108;
        Ramp wallR = Ramp.Of(FacadeColors.Brick(f));
        Ramp trimR = Ramp.Of(new Color(0.74f, 0.72f, 0.64f));
        Ramp roofR = Ramp.Of(FacadeColors.Roof(f));
        Ramp stoneR = Ramp.Of(new Color(0.52f, 0.52f, 0.54f));
        int s = 42;
        int g0 = f.H - 58;
        FacadeWalls.Fill(f, x0, wallTop, wallW, f.H - wallTop, WallMaterial.Brick, wallR);
        FacadeRoofs.Parapet(f, x0, x1, wallTop, ParapetStyle.Plain, trimR, 7);
        int px0 = mid - 40;
        int pw = 80;
        FacadeWalls.Fill(f, px0, wallTop - 2, pw, f.H - wallTop + 2, WallMaterial.Stone, trimR);
        for (int i = 0; i < 14; i++)
        {
            int span = ((i + 1) * (pw + 8)) / 28;
            c.Rect(mid - span, wallTop - 14 + i, span * 2, 1, i == 13 ? trimR.Shade : trimR.Base);
            c.Set(mid - span, wallTop - 14 + i, trimR.High);
            c.Set(mid + span - 1, wallTop - 14 + i, trimR.Shade);
        }

        FacadeWalls.Band(c, px0 - 4, wallTop - 1, pw + 8, 4, trimR);
        int cupolaBase = wallTop - 12;
        c.Rect(mid - 13, cupolaBase - 24, 26, 25, f.Ink);
        FacadeWalls.Fill(f, mid - 12, cupolaBase - 23, 24, 24, WallMaterial.Siding, trimR);
        FacadeDecor.Clock(f, mid, cupolaBase - 12, 6);
        for (int i = 0; i < 11; i++)
        {
            int span = ((i + 1) * 15 / 11);
            c.Rect(mid - span - 1, cupolaBase - 36 + i, (span * 2) + 2, 1, f.Ink);
            c.Rect(mid - span, cupolaBase - 36 + i, (span * 2), 1, i % 3 == 2 ? roofR.Dark : roofR.Base);
        }

        c.Rect(mid, cupolaBase - 42, 1, 6, f.Ink);
        c.Set(mid, cupolaBase - 42, new Color(0.9f, 0.8f, 0.4f));
        FacadeWalls.Band(c, x0, g0 - 1, wallW, 3, trimR);
        FacadeWalls.Band(c, x0, g0 - s - 1 + 2, wallW, 3, trimR);
        int pitch = 28;
        int wings = (px0 - 4 - x0) / pitch;
        for (int side = 0; side < 2; side++)
        {
            int start = side == 0 ? x0 + 6 : px0 + pw + 8;
            int end = side == 0 ? px0 - 6 : x1 - 6;
            int count = Math.Max(1, (end - start) / pitch);
            int[] centers = FacadeLayout.SlotCenters(start, end, count);
            foreach (int cx in centers)
            {
                FacadeOpenings.Window(f, cx - 8, g0 - s + 8, 16, 24, trimR, arch: false);
                FacadeOpenings.Window(f, cx - 8, f.H - 38, 16, 24, trimR, bars: f.Chance(0.4f));
            }
        }

        _ = wings;
        int boardW = Math.Min(pw - 6, PixelFont.Measure(f.Name) + 8);
        FacadeDecor.SignBoard(f, mid - (boardW / 2), wallTop + 5, boardW, boardW < PixelFont.Measure(f.Name) + 8 ? 15 : 12, Ramp.Of(new Color(0.2f, 0.22f, 0.3f)), new Color(0.88f, 0.84f, 0.66f), f.Name, false, 1);
        FacadeOpenings.Window(f, mid - 8, g0 - s + 12, 16, 22, trimR);
        FacadeOpenings.Window(f, mid - 32, g0 - s + 12, 14, 22, trimR);
        FacadeOpenings.Window(f, mid + 18, g0 - s + 12, 14, 22, trimR);
        FacadeWalls.Plinth(f, x0, wallW, 6, stoneR);
        int bottom = FacadeOpenings.Stoop(f, mid, 44, 3, stoneR);
        FacadeWalls.Band(c, mid - 26, bottom - 52, 52, 5, trimR);
        FacadeOpenings.Door(f, mid, bottom, 40, 46, Ramp.Of(FacadeColors.Door(f)), trimR, DoorStyle.Double);
        f.DoorX = mid;
        f.DoorW = 40;
        f.SignY = wallTop + 5;
        FacadeDecor.Lamp(f, mid - 31, bottom - 38, FacadeColors.Warm);
        FacadeDecor.Lamp(f, mid + 31, bottom - 38, FacadeColors.Warm);
        FacadeDecor.Flag(f, x0 + 16, wallTop + 2, 30, new Color(0.7f, 0.2f, 0.2f), new Color(0.88f, 0.86f, 0.8f));
        FacadeRoofs.Chimney(f, x1 - 24, wallTop + 4, 18, Ramp.Of(FacadeColors.Brick(f)));
        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 20, wallW, f.H - wallTop - 20), wallR);
        if (f.Chance(0.4f))
        {
            FacadeDecor.Bin(f, mid + 42);
        }
    }
}
