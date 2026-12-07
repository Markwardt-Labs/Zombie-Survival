namespace Markwardt.ZombieSurvival;

/// <summary>Paints an auto garage with roll up bay doors, tires, a sign board and an office door.</summary>
internal static class GaragePainter
{
    public static int Height(int w, int seed)
        => 120 + (FacadeLayout.Roll(seed, 1, 4) * 5);

    public static void Paint(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 4;
        int x1 = f.W - 5;
        int wallW = x1 - x0 + 1;
        int wallTop = f.H - 88;
        WallMaterial material = f.Pick(WallMaterial.Brick, WallMaterial.Concrete, WallMaterial.Stucco, WallMaterial.Brick);
        Ramp wallR = Ramp.Of(material == WallMaterial.Brick ? FacadeColors.Brick(f) : FacadeColors.Wall(f).Mixed(new Color(0.55f, 0.55f, 0.58f), 0.4f));
        Ramp trimR = Ramp.Of(f.Pick(new Color(0.78f, 0.74f, 0.6f), new Color(0.5f, 0.52f, 0.56f)));
        Ramp rollR = Ramp.Of(f.Pick(new Color(0.62f, 0.62f, 0.64f), new Color(0.6f, 0.36f, 0.3f), new Color(0.36f, 0.5f, 0.6f)));
        Ramp stoneR = Ramp.Of(new Color(0.46f, 0.46f, 0.5f));
        FacadeWalls.Fill(f, x0, wallTop, wallW, f.H - wallTop, material, wallR);
        FacadeRoofs.Parapet(f, x0, x1, wallTop, f.Pick(ParapetStyle.Plain, ParapetStyle.Stepped, ParapetStyle.Curved), trimR, 7);
        int poleX = f.Int(x0 + 16, x1 - 30);
        c.Rect(poleX - 1, wallTop - 14, 3, 16, f.Ink);
        c.Rect(poleX, wallTop - 14, 1, 16, new Color(0.56f, 0.58f, 0.6f));
        c.Ellipse(poleX - 9, wallTop - 28, 19, 16, f.Ink);
        c.Ellipse(poleX - 8, wallTop - 27, 17, 14, new Color(0.78f, 0.2f, 0.18f));
        c.Ellipse(poleX - 5, wallTop - 24, 11, 8, new Color(0.9f, 0.88f, 0.8f));
        PixelFont.Draw(c, "OIL", poleX - 5, wallTop - 22, new Color(0.7f, 0.2f, 0.16f));
        int boardW = Math.Min(wallW - 20, PixelFont.Measure(f.Name, 2) + 18);
        if (boardW < PixelFont.Measure(f.Name, 2) + 10)
        {
            boardW = Math.Min(wallW - 20, PixelFont.Measure(f.Name) + 18);
        }

        FacadeDecor.SignBoard(f, ((x0 + x1) / 2) - (boardW / 2), wallTop + 11, boardW, 16, Ramp.Of(f.Pick(new Color(0.2f, 0.24f, 0.32f), new Color(0.5f, 0.18f, 0.16f), new Color(0.2f, 0.2f, 0.22f))), new Color(0.94f, 0.88f, 0.5f), f.Name, true, 2);
        int bays = wallW > 190 ? 2 : 1;
        bool officeLeft = f.Chance(0.5f);
        int bayW = 46;
        int firstX = officeLeft ? x1 - 8 - (bays * (bayW + 6)) : x0 + 8;
        for (int i = 0; i < bays; i++)
        {
            int bx = firstX + (i * (bayW + 6));
            FacadeDecor.RollUpDoor(f, bx, f.H - 1, bayW, 46, rollR);
            FacadeWalls.Band(c, bx - 4, f.H - 54, bayW + 8, 4, trimR);
        }

        int officeX = officeLeft ? x0 + 8 + 22 : x1 - 8 - 22;
        int bottom = FacadeOpenings.Stoop(f, officeX, 28, 1, stoneR);
        FacadeOpenings.Door(f, officeX, bottom, 28, 46, Ramp.Of(FacadeColors.Door(f)), trimR, DoorStyle.Glass);
        f.DoorX = officeX;
        f.SignY = wallTop + 11;
        if (wallW > 170)
        {
            int wx = officeLeft ? officeX + 28 : officeX - 28 - 20;
            if (wx > x0 + 4 && wx + 20 < x1 - 4 && Math.Abs(wx + 10 - firstX) > 0 && (officeLeft ? wx + 20 < firstX : wx > firstX + (bays * (bayW + 6))))
            {
                FacadeOpenings.Window(f, wx, f.H - 38, 20, 16, trimR, bars: true);
            }
        }

        FacadeWalls.Plinth(f, x0, wallW, 4, stoneR);
        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 28, wallW, f.H - wallTop - 28), wallR);
        FacadeDecor.Tires(f, officeLeft ? x1 - 22 - (bays * 0) : x0 + 2, f.Int(2, 4));
        if (f.Chance(0.4f))
        {
            FacadeDecor.Bin(f, officeLeft ? officeX + 22 : officeX - 32);
        }
    }
}
