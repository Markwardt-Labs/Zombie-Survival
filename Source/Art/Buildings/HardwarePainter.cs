namespace Markwardt.ZombieSurvival;

/// <summary>Paints a hardware store with a loud sign, a corrugated or brick front, a tool window and goods piled by the door.</summary>
internal static class HardwarePainter
{
    public static int Height(int w, int seed)
        => 128 + (FacadeLayout.Roll(seed, 1, 5) * 4);

    public static void Paint(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 3;
        int x1 = f.W - 4;
        int wallW = x1 - x0 + 1;
        int wallTop = f.H - 110;
        WallMaterial material = f.Pick(WallMaterial.Brick, WallMaterial.Corrugated, WallMaterial.Siding, WallMaterial.Concrete);
        Ramp wallR = Ramp.Of(material == WallMaterial.Brick ? FacadeColors.Brick(f) : FacadeColors.Wall(f));
        Ramp trimR = Ramp.Of(FacadeColors.Trim(f));
        Ramp doorR = Ramp.Of(FacadeColors.Door(f));
        FacadeWalls.Fill(f, x0, wallTop, wallW, f.H - wallTop, material, wallR);
        FacadeRoofs.Parapet(f, x0, x1, wallTop, f.Pick(ParapetStyle.Plain, ParapetStyle.Stepped), trimR, 7);
        int rx = f.Int(x0 + 8, Math.Max(x0 + 9, x1 - 24));
        if (f.Chance(0.5f))
        {
            FacadeRoofs.Vent(f, rx, wallTop + 2);
        }
        else
        {
            FacadeRoofs.Antenna(f, rx, wallTop + 2, 12);
        }

        int n = wallW < 150 ? 2 : 3;
        int[] cx = FacadeLayout.SlotCenters(x0 + 8, x1 - 8, n);
        foreach (int x in cx)
        {
            FacadeOpenings.Window(f, x - 8, f.H - 98, 16, 20, trimR, bars: f.Chance(0.4f));
        }

        FacadeWalls.Band(c, x0, f.H - 76 + 2, wallW, 3, trimR);
        Ramp signR = Ramp.Of(f.Pick(new Color(0.72f, 0.22f, 0.18f), new Color(0.82f, 0.64f, 0.16f), new Color(0.16f, 0.4f, 0.28f)));
        int layout = f.Int(0, 2);
        ShopFront.Paint(f, x0, x1, new ShopFrontOptions
        {
            Display = ShopDisplay.Goods,
            Decal = f.Pick("TOOLS", "PAINT", "LUMBER"),
            Frame = trimR,
            DoorRamp = doorR,
            Awning = null,
            Sign = ShopSign.Board,
            SignRamp = signR,
            SignText = new Color(0.94f, 0.9f, 0.76f),
            Layout = layout,
            Dividers = f.Int(1, 3),
            Bulkhead = f.Pick(WallMaterial.Planks, WallMaterial.Brick),
            BulkheadRamp = Ramp.Of(FacadeColors.Wood(f)),
        });

        int side = f.DoorX > f.W / 2 ? x0 + 4 : x1 - 26;
        int baseY = f.H - 1;
        if (f.Chance(0.6f))
        {
            // A stepladder leaning on the wall.
            Color rail = new(0.7f, 0.5f, 0.2f);
            c.Line(side + 2, baseY, side + 8, baseY - 34, f.Ink);
            c.Line(side + 3, baseY, side + 9, baseY - 34, rail);
            c.Line(side + 13, baseY, side + 9, baseY - 34, f.Ink);
            c.Line(side + 12, baseY, side + 8, baseY - 34, rail.Shadowed(0.2f));
            for (int y = baseY - 6; y > baseY - 32; y -= 6)
            {
                c.Rect(side + 5 + ((baseY - y) / 10), y, 7 - ((baseY - y) / 10), 1, f.Ink);
            }
        }

        Ramp bucket = Ramp.Of(f.Pick(new Color(0.6f, 0.62f, 0.66f), new Color(0.72f, 0.3f, 0.24f), new Color(0.3f, 0.5f, 0.7f)));
        for (int i = 0; i < 3; i++)
        {
            int bx = side + 12 + (i * 5);
            int by = baseY - 6 - ((i == 1) ? 6 : 0);
            c.Rect(bx - 1, by - 1, 7, 8, f.Ink);
            c.Rect(bx, by, 5, 6, i == 1 ? bucket.Light : bucket.Base);
            c.Rect(bx, by, 5, 1, bucket.High);
            c.Rect(bx, by + 5, 5, 1, bucket.Shade);
        }

        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 8, wallW, f.H - wallTop - 90), wallR);
    }
}
