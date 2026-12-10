namespace Markwardt.ZombieSurvival;

/// <summary>Paints a police station with blue lamps, a badge, barred windows and a flag.</summary>
internal static class PolicePainter
{
    public static int Height(int w, int seed)
        => 132 + (FacadeLayout.Roll(seed, 1, 4) * 6);

    public static void Paint(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 3;
        int x1 = f.W - 4;
        int wallW = x1 - x0 + 1;
        int mid = f.W / 2;
        int wallTop = f.H - 102;
        WallMaterial material = f.Pick(WallMaterial.Brick, WallMaterial.Concrete, WallMaterial.Brick);
        Ramp wallR = Ramp.Of(material == WallMaterial.Brick ? FacadeColors.Brick(f).Darkened(0.1f) : new Color(0.58f, 0.58f, 0.6f));
        Ramp trimR = Ramp.Of(new Color(0.72f, 0.72f, 0.7f));
        Ramp blueR = Ramp.Of(new Color(0.22f, 0.32f, 0.56f));
        Ramp stoneR = Ramp.Of(new Color(0.5f, 0.5f, 0.54f));
        FacadeWalls.Fill(f, x0, wallTop, wallW, f.H - wallTop, material, wallR);
        int mastX = f.Chance(0.5f) ? x0 + 20 : x1 - 20;
        FacadeRoofs.Antenna(f, mastX, wallTop + 2, 26);
        FacadeRoofs.Dish(f, mastX + (mastX < mid ? 22 : -22), wallTop + 2);
        FacadeRoofs.Parapet(f, x0, x1, wallTop, ParapetStyle.Plain, trimR, 7);
        c.Rect(x0, wallTop + 8, wallW, 4, blueR.Base);
        c.Rect(x0, wallTop + 8, wallW, 1, blueR.Light);
        c.Rect(x0, wallTop + 11, wallW, 1, blueR.Shade);
        int pitch = 30;
        int count = Math.Max(4, wallW / pitch);
        int[] cx = FacadeLayout.SlotCenters(x0 + 6, x1 - 6, count);
        int badge = count / 2;
        for (int i = 0; i < count; i++)
        {
            if (count % 2 == 0 || i != badge)
            {
                FacadeOpenings.Window(f, cx[i] - 8, f.H - 94, 16, 22, trimR, bars: f.Chance(0.6f));
            }
        }

        int bx = mid;
        int by = wallTop + 12;
        Color gold = new(0.82f, 0.66f, 0.24f);
        Vector2I[] shield = [new(bx - 9, by), new(bx + 9, by), new(bx + 9, by + 11), new(bx, by + 21), new(bx - 9, by + 11)];
        c.Polygon([new(bx - 10, by - 1), new(bx + 10, by - 1), new(bx + 10, by + 12), new(bx, by + 23), new(bx - 10, by + 12)], f.Ink);
        c.Polygon(shield, gold);
        c.Polygon([new(bx - 7, by + 2), new(bx + 7, by + 2), new(bx + 7, by + 10), new(bx, by + 17), new(bx - 7, by + 10)], blueR.Base);
        c.Rect(bx - 1, by + 5, 3, 6, gold);
        c.Rect(bx - 3, by + 7, 7, 2, gold);
        c.Rect(bx - 9, by, 18, 1, gold.Lightened(0.3f));
        f.Use(bx - 10, by - 1, 21, 24);
        FacadeWalls.Band(c, x0, f.H - 59, wallW, 3, trimR);
        FacadeWalls.Plinth(f, x0, wallW, 6, stoneR);
        int boardW = Math.Min(wallW - 120, PixelFont.Measure(f.Name) + 14);
        boardW = Math.Max(boardW, 80);
        // A two line board is taller, so it sits four rows higher (just under the upper windows) to stay clear of the top of the door.
        int boardH = boardW < PixelFont.Measure(f.Name) + 10 ? 15 : 11;
        int boardY = f.H - 67 - (boardH > 11 ? 4 : 0);
        FacadeDecor.SignBoard(f, mid - (boardW / 2), boardY, boardW, boardH, blueR.Mixed(new Color(0.1f, 0.1f, 0.2f), 0.2f), new Color(0.92f, 0.92f, 0.9f), f.Name, false, 1);
        int side = (mid - 30 - (x0 + 6)) / 36;
        foreach (int sgn in new[] { -1, 1 })
        {
            for (int i = 0; i < Math.Max(1, side); i++)
            {
                int wx = mid + (sgn * (50 + (i * 38)));
                if (wx - 10 > x0 + 4 && wx + 10 < x1 - 4)
                {
                    FacadeOpenings.Window(f, wx - 10, f.H - 38, 20, 22, trimR, bars: true);
                }
            }
        }

        int bottom = FacadeOpenings.Stoop(f, mid, 44, 3, stoneR);
        FacadeOpenings.Door(f, mid, bottom, 40, 46, Ramp.Of(new Color(0.3f, 0.34f, 0.42f)), trimR, DoorStyle.Double);
        f.DoorX = mid;
        f.DoorW = 40;
        f.SignY = boardY;
        FacadeDecor.Lamp(f, mid - 31, bottom - 38, new Color(0.3f, 0.5f, 1f));
        FacadeDecor.Lamp(f, mid + 31, bottom - 38, new Color(0.3f, 0.5f, 1f));
        FacadeDecor.Flag(f, mastX < mid ? x1 - 20 : x0 + 20, wallTop + 2, 28, new Color(0.2f, 0.28f, 0.55f), new Color(0.84f, 0.84f, 0.8f));
        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 14, wallW, f.H - wallTop - 14), wallR);
        if (f.Chance(0.4f))
        {
            FacadeDecor.Bin(f, mid + 40);
        }
    }
}
