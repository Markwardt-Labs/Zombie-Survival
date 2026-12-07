namespace Markwardt.ZombieSurvival;

/// <summary>Paints small cottages with big thatched or shingled roofs, stone bases and timber framing.</summary>
internal static class CottagePainter
{
    public static int Height(int w, int seed)
        => 112 + (FacadeLayout.Roll(seed, 1, 5) * 4);

    public static void Paint(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 10;
        int x1 = f.W - 11;
        int wallW = x1 - x0 + 1;
        int wallTop = f.H - 64;
        int mid = f.W / 2;
        int roofKind = f.Int(0, 3);
        Ramp roofR = roofKind == 0 ? Ramp.Of(new Color(0.66f, 0.52f, 0.28f)) : Ramp.Of(FacadeColors.Roof(f));
        Ramp stoneR = Ramp.Of(f.Pick(new Color(0.52f, 0.5f, 0.5f), new Color(0.5f, 0.46f, 0.4f), new Color(0.46f, 0.5f, 0.52f)));
        Ramp plasterR = Ramp.Of(FacadeColors.Wall(f).Mixed(new Color(0.8f, 0.76f, 0.66f), 0.5f));
        Ramp beamR = Ramp.Of(new Color(0.34f, 0.24f, 0.2f));
        Ramp doorR = Ramp.Of(FacadeColors.Wood(f));
        Ramp trimR = beamR;
        bool timber = f.Chance(0.6f);
        WallMaterial upper = timber ? WallMaterial.Stucco : f.Pick(WallMaterial.Stone, WallMaterial.Siding, WallMaterial.Brick);
        Ramp upperR = upper == WallMaterial.Stone ? stoneR : upper == WallMaterial.Brick ? Ramp.Of(FacadeColors.Brick(f)) : plasterR;

        FacadeWalls.Fill(f, x0, wallTop, wallW, f.H - wallTop, upper, upperR);
        int lowerTop = f.H - 24;
        FacadeWalls.Fill(f, x0, lowerTop, wallW, 24, WallMaterial.Stone, stoneR);
        c.Rect(x0, lowerTop, wallW, 1, stoneR.High);
        c.Rect(x0, lowerTop - 1, wallW, 1, upperR.Shade);

        if (timber)
        {
            c.Rect(x0, lowerTop - 5, wallW, 3, beamR.Base);
            c.Rect(x0, lowerTop - 5, wallW, 1, beamR.Light);
            c.Rect(x0, lowerTop - 3, wallW, 1, beamR.Shade);
            c.Rect(x0, wallTop + 4, wallW, 3, beamR.Base);
            c.Rect(x0, wallTop + 4, wallW, 1, beamR.Light);
            for (int px = x0; px < x1 - 1; px += (wallW - 4) / 3)
            {
                c.Rect(px, wallTop + 4, 4, lowerTop - wallTop - 8, beamR.Base);
                c.Rect(px, wallTop + 4, 1, lowerTop - wallTop - 8, beamR.Light);
                c.Rect(px + 3, wallTop + 4, 1, lowerTop - wallTop - 8, beamR.Shade);
            }

            c.Rect(x1 - 3, wallTop + 4, 4, lowerTop - wallTop - 8, beamR.Base);
            c.Rect(x1 - 3, wallTop + 4, 1, lowerTop - wallTop - 8, beamR.Light);
            for (int i = 0; i < 3; i++)
            {
                c.Line(x0 + 4 + i, wallTop + 8, x0 + 20 + i, lowerTop - 9, beamR.Base);
                c.Line(x1 - 4 - i, wallTop + 8, x1 - 20 - i, lowerTop - 9, beamR.Base);
            }
        }

        int rise = wallTop - 6;
        FacadeRoofs.Hip(f, x0 - 8, x1 + 8, 6, wallTop + 6, Math.Min(rise + 8, (wallW / 2) - 12), roofR, true, roofKind == 0);
        c.Rect(x0 - 3, wallTop + 6, wallW + 6, 2, new Color(0.05f, 0.04f, 0.08f, 0.5f));
        c.Rect(x0 - 2, wallTop + 8, wallW + 4, 1, new Color(0.05f, 0.04f, 0.08f, 0.3f));

        int dormers = wallW > 100 && f.Chance(0.7f) ? 1 : 0;
        if (dormers == 1)
        {
            FacadeParts.Dormer(f, f.Chance(0.5f) ? mid : mid + 18, wallTop - 1, 22, upperR, roofR, beamR);
        }

        bool chimLeft = f.Chance(0.5f);
        int chimX = chimLeft ? x0 + 6 : x1 - 18;
        int inset = Math.Min(rise + 8, (wallW / 2) - 12);
        int chimBase = 20;
        for (int yy = 10; yy < wallTop; yy++)
        {
            float t = (yy - 6) / (float)(wallTop + 6 - 6 - 1);
            int ins = (int)(inset * (1f - t));
            if (chimX - 3 >= x0 - 8 + ins && chimX + 13 <= x1 + 8 - ins)
            {
                chimBase = yy + 8;
                break;
            }
        }

        FacadeRoofs.Chimney(f, chimX, chimBase, Math.Min(18, chimBase - 4), stoneR, false);

        int doorX = f.Chance(0.5f) ? mid + (wallW / 5) : mid - (wallW / 5);
        int winX = doorX > mid ? x0 + 8 : x1 - 8 - 24;
        FacadeOpenings.Window(f, winX, f.H - 42, 24, 20, beamR, flowers: true, shutters: true, shutterRamp: doorR);
        if (wallW > 135)
        {
            int otherX = doorX > mid ? x1 - 32 : x0 + 10;
            if (Math.Abs(otherX + 12 - doorX) > 30)
            {
                FacadeOpenings.Window(f, otherX, f.H - 40, 18, 18, beamR, flowers: false);
            }
        }

        int steps = f.Int(1, 3);
        int bottom = FacadeOpenings.Stoop(f, doorX, 28, steps, stoneR);
        FacadeOpenings.Door(f, doorX, bottom, 28, 46, doorR, beamR, DoorStyle.Arch);
        f.DoorX = doorX;
        f.SignY = bottom - 60;
        if (f.Chance(0.5f) && f.Ruin < 3)
        {
            FacadeDecor.Lamp(f, doorX + (doorX > mid ? -21 : 21), bottom - 36, FacadeColors.Warm);
        }

        if (f.Chance(0.6f))
        {
            FacadeDecor.Ivy(f, doorX + (doorX > mid ? 18 : -18), wallTop + 14, f.Int(22, 40));
        }

        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 10, wallW, f.H - wallTop - 10), upperR);
        if (f.Chance(0.3f + (0.2f * f.Ruin)))
        {
            FacadeDecor.Bin(f, doorX > mid ? x0 + 3 : x1 - 12);
        }
    }
}
