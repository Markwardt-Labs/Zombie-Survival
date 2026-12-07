namespace Markwardt.ZombieSurvival;

/// <summary>Paints a stone library with arched windows, a gabled entrance pavilion and lanterns.</summary>
internal static class LibraryPainter
{
    public static int Height(int w, int seed)
        => 152 + (FacadeLayout.Roll(seed, 1, 4) * 6);

    public static void Paint(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 5;
        int x1 = f.W - 6;
        int wallW = x1 - x0 + 1;
        int mid = f.W / 2;
        WallMaterial material = f.Pick(WallMaterial.Stone, WallMaterial.Stone, WallMaterial.Brick);
        Ramp wallR = Ramp.Of(material == WallMaterial.Brick ? FacadeColors.Brick(f) : f.Pick(new Color(0.6f, 0.58f, 0.52f), new Color(0.54f, 0.56f, 0.6f), new Color(0.62f, 0.54f, 0.46f)));
        Ramp trimR = Ramp.Of(new Color(0.76f, 0.74f, 0.66f));
        Ramp roofR = Ramp.Of(FacadeColors.Roof(f));
        Ramp stoneR = Ramp.Of(new Color(0.5f, 0.5f, 0.54f));
        int wallTop = f.H - 104;
        int pavTop = f.H - 124;
        int pavW = 80;
        int px0 = mid - (pavW / 2);
        FacadeWalls.Fill(f, x0, wallTop, wallW, f.H - wallTop, material, wallR);
        FacadeRoofs.Hip(f, x0 - 3, px0 + 6, wallTop - 18, wallTop + 3, 10, roofR);
        FacadeRoofs.Hip(f, px0 + pavW - 6, x1 + 3, wallTop - 18, wallTop + 3, 10, roofR);
        int chimX = f.Chance(0.5f) ? x0 + 18 : x1 - 28;
        FacadeRoofs.Chimney(f, chimX, wallTop + 2, 14, material == WallMaterial.Brick ? Ramp.Of(FacadeColors.Brick(f)) : stoneR);
        FacadeWalls.Fill(f, px0, pavTop, pavW, f.H - pavTop, WallMaterial.Stone, trimR);
        FacadeRoofs.Gable(f, px0 - 3, px0 + pavW + 3, pavTop + 1, pavTop - 24, roofR, (x, y, w, h) => FacadeWalls.Fill(f, x, y, w, h, WallMaterial.Stone, trimR), 3, 4);
        FacadeOpenings.Window(f, mid - 6, pavTop - 17, 12, 12, trimR, arch: true, sill: false);
        FacadeWalls.Band(c, px0 - 2, pavTop, pavW + 4, 4, trimR);
        int boardW = Math.Min(pavW - 8, PixelFont.Measure(f.Name) + 8);
        FacadeDecor.SignBoard(f, mid - (boardW / 2), pavTop + 7, boardW, boardW < PixelFont.Measure(f.Name) + 8 ? 15 : 11, Ramp.Of(new Color(0.22f, 0.2f, 0.2f)), new Color(0.88f, 0.82f, 0.62f), f.Name, false, 1);
        FacadeWalls.Plinth(f, x0, wallW, 6, stoneR);
        int bottom = FacadeOpenings.Stoop(f, mid, 44, 3, stoneR);
        FacadeParts.ArchedPortal(f, mid, bottom, 36, trimR);
        FacadeOpenings.Door(f, mid, bottom, 36, 46, Ramp.Of(FacadeColors.Wood(f)), trimR, DoorStyle.Double);
        f.DoorX = mid;
        f.DoorW = 36;
        f.SignY = pavTop + 7;
        FacadeDecor.Lamp(f, mid - 34, bottom - 40, FacadeColors.Warm);
        FacadeDecor.Lamp(f, mid + 34, bottom - 40, FacadeColors.Warm);
        foreach (int sgn in new[] { -1, 1 })
        {
            int start = sgn < 0 ? x0 + 6 : px0 + pavW + 8;
            int end = sgn < 0 ? px0 - 6 : x1 - 6;
            int count = Math.Max(1, (end - start) / 30);
            int[] centers = FacadeLayout.SlotCenters(start, end, count);
            foreach (int cx in centers)
            {
                FacadeOpenings.Window(f, cx - 7, f.H - 54, 14, 40, trimR, arch: true, bars: false);
                FacadeOpenings.Window(f, cx - 6, wallTop + 14, 12, 14, trimR);
            }
        }

        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 4, wallW, f.H - wallTop - 4), wallR);
        if (f.Chance(0.4f))
        {
            FacadeDecor.Bin(f, mid + 44);
        }
    }
}
