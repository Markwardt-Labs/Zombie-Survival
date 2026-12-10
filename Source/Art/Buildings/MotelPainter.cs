namespace Markwardt.ZombieSurvival;

/// <summary>Paints a motel: two storeys of room doors with numbers, windows and a railed walkway, an office with a glass door at one end, an outside stair and a tall pole sign on the roof.</summary>
internal static class MotelPainter
{
    /// <summary>Returns the height: two storeys and a pole sign.</summary>
    public static int Height(int seed)
        => 158 + (FacadeLayout.Roll(seed, 1, 3) * 3);

    public static void Paint(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 3;
        int x1 = f.W - 4;
        int wallW = x1 - x0 + 1;
        int g = f.Ground;
        int slabY = f.H - 52;
        int wallTop = slabY - 46;
        WallMaterial material = f.Pick(WallMaterial.Stucco, WallMaterial.Siding, WallMaterial.Brick);
        Ramp wallR = Ramp.Of(material == WallMaterial.Brick ? FacadeColors.Brick(f) : FacadeColors.Wall(f));
        Ramp trimR = Ramp.Of(new Color(0.84f, 0.82f, 0.74f));
        Ramp stoneR = Ramp.Of(new Color(0.5f, 0.5f, 0.54f));
        Ramp iron = Ramp.Of(new Color(0.3f, 0.32f, 0.36f));
        Color accent = f.Pick(new Color(0.2f, 0.42f, 0.5f), new Color(0.62f, 0.26f, 0.22f), new Color(0.24f, 0.46f, 0.34f), new Color(0.7f, 0.5f, 0.2f));
        Color glow = f.Pick(new Color(1f, 0.45f, 0.45f), new Color(1f, 0.82f, 0.4f), new Color(0.5f, 0.9f, 1f));
        bool officeLeft = f.Chance(0.5f);
        int officeW = 64;
        int stairW = 30;
        int ox0 = officeLeft ? x0 : x1 - officeW + 1;
        int ox1 = ox0 + officeW - 1;
        int sx0 = officeLeft ? ox1 + 1 : ox0 - stairW;
        int roomsX0 = officeLeft ? sx0 + stairW + 2 : x0 + 2;
        int roomsX1 = officeLeft ? x1 - 2 : sx0 - 3;
        FacadeWalls.Fill(f, x0, wallTop, wallW, f.H - wallTop, material, wallR);
        FacadeRoofs.Parapet(f, x0, x1, wallTop, ParapetStyle.Plain, Ramp.Of(accent), 6);
        FacadeWalls.Plinth(f, x0, wallW, 4, stoneR);

        // The pole sign on the roof, with a vacancy panel under the name.
        int poleX = officeLeft ? x1 - 36 : x0 + 36;
        int boardTop = wallTop - 56;
        c.Rect(poleX - 15, boardTop + 24, 3, wallTop - boardTop - 24, f.Ink);
        c.Rect(poleX + 13, boardTop + 24, 3, wallTop - boardTop - 24, f.Ink);
        c.Rect(poleX - 14, boardTop + 24, 1, wallTop - boardTop - 24, iron.High);
        c.Rect(poleX + 14, boardTop + 24, 1, wallTop - boardTop - 24, iron.High);
        FacadeDecor.NeonSign(f, poleX - 22, boardTop, 44, 14, "MOTEL", glow);
        c.Rect(poleX - 22, boardTop + 15, 44, 10, f.Ink);
        c.Rect(poleX - 21, boardTop + 16, 42, 8, new Color(0.12f, 0.1f, 0.14f));
        PixelFont.Draw(c, "NO VACANCY", poleX - 20, boardTop + 17, glow.Darkened(0.55f));
        f.Use(poleX - 23, boardTop - 1, 46, 27);
        f.Use(poleX - 16, boardTop + 24, 33, wallTop - boardTop - 24);

        // The room units: a door with a number plate and a window, on both storeys.
        int pitch = 30;
        int units = Math.Max(2, (roomsX1 - roomsX0 + 1) / pitch);
        int rowX0 = roomsX0 + (((roomsX1 - roomsX0 + 1) - (units * pitch)) / 2);
        int baseNumber = 100 + (FacadeLayout.Roll(f.Seed, 5, 4) * 4);
        for (int floor = 0; floor < 2; floor++)
        {
            int floorBottom = floor == 0 ? g - 3 : slabY - 6;
            for (int i = 0; i < units; i++)
            {
                int ux = rowX0 + (i * pitch);
                Door(f, ux + 2, floorBottom, 14, 28, accent);
                FacadeOpenings.Window(f, ux + 19, floorBottom - 24, 11, 14, trimR, sill: true, bars: floor == 0 && f.Chance(0.25f));
                string number = (((floor == 0 ? 1 : 2) * 100) + ((baseNumber + i) % 100)).ToString();
                int plateW = PixelFont.Measure(number) + 4;
                c.Rect(ux + 8 - (plateW / 2), floorBottom - 38, plateW, 9, f.Ink);
                c.Rect(ux + 9 - (plateW / 2), floorBottom - 37, plateW - 2, 7, new Color(0.84f, 0.76f, 0.5f));
                PixelFont.Draw(c, number, ux + 10 - (plateW / 2), floorBottom - 36, new Color(0.22f, 0.18f, 0.16f));
                f.Use(ux + 7 - (plateW / 2), floorBottom - 38, plateW + 2, 9);
            }
        }

        // The walkway: a slab and a railing along the upper storey, posts down to the ground and the stair.
        int slabX0 = officeLeft ? sx0 : x0;
        int slabX1 = officeLeft ? x1 : sx0 + stairW - 1;
        FacadeWalls.Band(c, slabX0, slabY - 5, slabX1 - slabX0 + 1, 5, trimR);
        c.Rect(slabX0, slabY, slabX1 - slabX0 + 1, 2, new Color(0.05f, 0.04f, 0.08f, 0.45f));
        c.Rect(slabX0, slabY - 15, slabX1 - slabX0 + 1, 1, f.Ink);
        c.Rect(slabX0, slabY - 14, slabX1 - slabX0 + 1, 1, iron.High);
        for (int px = slabX0 + 1; px < slabX1; px += 3)
        {
            c.Rect(px, slabY - 13, 1, 8, iron.Base);
        }

        for (int i = 0; i <= units; i += 2)
        {
            int postX = rowX0 + (i * pitch) - 3;
            if (postX > slabX0 && postX < slabX1 - 2)
            {
                c.Rect(postX, slabY, 3, g - slabY - 3, f.Ink);
                c.Rect(postX, slabY, 2, g - slabY - 3, iron.Base);
            }
        }

        f.Use(slabX0, slabY - 16, slabX1 - slabX0 + 1, 18);
        int stairX = sx0 + 2;
        int stepCount = 11;
        int[] stepX = [.. Enumerable.Range(0, stepCount).Select(step => officeLeft ? stairX + (step * 2) : stairX + ((stepCount - 1 - step) * 2))];
        c.Line(stepX[0] + 5, g - 3, stepX[^1] + 5, g - 4 - ((stepCount - 1) * 5), f.Ink);
        for (int step = 0; step < stepCount; step++)
        {
            int sy = g - 4 - (step * 5);
            c.Rect(stepX[step], sy, 10, 2, step % 2 == 0 ? iron.High : iron.Light);
            c.Rect(stepX[step], sy + 2, 10, 1, f.Ink);
        }

        f.Use(stairX, slabY - 16, stairW - 2, g - slabY + 12);

        // The office: a big window and the front door, with the name board on the wall above it.
        int doorX = officeLeft ? ox0 + 44 : ox0 + 20;
        int winX = officeLeft ? ox0 + 4 : ox0 + 38;
        FacadeParts.ShopWindow(f, winX, g - 48, 22, 38, trimR, ShopDisplay.Desks, null, 1);
        int bottom = FacadeOpenings.Stoop(f, doorX, 28, 1, stoneR);
        FacadeOpenings.Door(f, doorX, bottom, 28, 46, Ramp.Of(accent.Darkened(0.2f)), trimR, DoorStyle.Glass);
        PixelFont.Draw(c, "OFFICE", doorX - (PixelFont.Measure("OFFICE") / 2), bottom - 56, new Color(0.9f, 0.86f, 0.7f));
        f.Use(doorX - (PixelFont.Measure("OFFICE") / 2) - 1, bottom - 57, PixelFont.Measure("OFFICE") + 2, 7);
        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 10, wallW, f.H - wallTop - 10), wallR);
        int boardW = Math.Min(officeW - 4, PixelFont.Measure(f.Name) + 10);
        FacadeDecor.SignBoard(f, ox0 + ((officeW - boardW) / 2), wallTop + 14, boardW, 12, Ramp.Of(new Color(0.18f, 0.16f, 0.2f)), new Color(0.9f, 0.82f, 0.5f), f.Name, true, 1);
    }

    private static void Door(FacadeContext f, int x, int bottom, int w, int h, Color accent)
    {
        FacadeCanvas c = f.C;
        int top = bottom - h + 1;
        Ramp leaf = Ramp.Of(accent);
        c.Rect(x - 1, top - 1, w + 2, h + 1, f.Ink);
        c.Rect(x, top, w, h, leaf.Base);
        c.Rect(x, top, w, 1, leaf.High);
        c.Rect(x, top, 1, h, leaf.Light);
        c.Rect(x + w - 1, top, 1, h, leaf.Shade);
        c.Rect(x + 2, top + 3, w - 4, 7, leaf.Shade);
        c.Rect(x + 2, top + 13, w - 4, h - 16, leaf.Shade);
        c.Rect(x + w - 5, top + (h / 2), 2, 2, new Color(0.9f, 0.78f, 0.4f));
        c.Rect(x - 1, bottom, w + 2, 1, f.Ink);
        f.Use(x - 2, top - 2, w + 4, h + 3);
    }
}
