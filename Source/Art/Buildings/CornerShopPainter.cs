namespace Markwardt.ZombieSurvival;

/// <summary>Paints a small two floor corner shop with an awning, a sign board and a flat above.</summary>
internal static class CornerShopPainter
{
    public static int Height(int w, int seed)
        => 124 + (FacadeLayout.Roll(seed, 1, 5) * 4);

    public static void Paint(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 3;
        int x1 = f.W - 4;
        int wallW = x1 - x0 + 1;
        int wallTop = f.H - 106;
        WallMaterial material = f.Pick(WallMaterial.Brick, WallMaterial.Stucco, WallMaterial.Siding, WallMaterial.Brick);
        Ramp wallR = Ramp.Of(material == WallMaterial.Brick ? FacadeColors.Brick(f) : FacadeColors.Wall(f));
        Ramp trimR = Ramp.Of(FacadeColors.Trim(f));
        Ramp doorR = Ramp.Of(FacadeColors.Door(f));
        (Color a, Color b) = FacadeColors.Awning(f);
        FacadeWalls.Fill(f, x0, wallTop, wallW, f.H - wallTop, material, wallR);
        FacadeRoofs.Parapet(f, x0, x1, wallTop, f.Pick(ParapetStyle.Plain, ParapetStyle.Stepped, ParapetStyle.Curved), trimR, 7);
        int rx = f.Int(x0 + 8, x1 - 24);
        switch (f.Int(0, 4))
        {
            case 0:
                FacadeRoofs.Antenna(f, rx, wallTop + 2, 14);
                break;
            case 1:
                FacadeRoofs.Vent(f, rx, wallTop + 2);
                break;
            case 2:
                FacadeRoofs.Chimney(f, rx, wallTop + 4, 12, Ramp.Of(FacadeColors.Brick(f)));
                break;
            default:
                FacadeRoofs.AcUnit(f, rx, wallTop + 2);
                break;
        }

        int n = wallW < 140 ? 2 : 3;
        int[] cx = FacadeLayout.SlotCenters(x0 + 6, x1 - 6, n);
        bool shutters = f.Chance(0.4f);
        Ramp shutterR = Ramp.Of(FacadeColors.Door(f));
        bool flowers = f.Chance(0.4f);
        foreach (int x in cx)
        {
            FacadeOpenings.Window(f, x - 8, f.H - 98, 16, 20, trimR, shutters: shutters, flowers: flowers, shutterRamp: shutterR);
        }

        FacadeWalls.Band(c, x0, f.H - 78 + 2, wallW, 3, trimR);
        Ramp signR = Ramp.Of(f.Pick(new Color(0.2f, 0.32f, 0.26f), new Color(0.2f, 0.26f, 0.4f), new Color(0.38f, 0.2f, 0.22f), new Color(0.24f, 0.2f, 0.18f)));
        ShopFront.Paint(f, x0, x1, new ShopFrontOptions
        {
            Display = ShopDisplay.Goods,
            Decal = FacadeParts.StockWord(f),
            Frame = trimR,
            DoorRamp = doorR,
            Awning = (a, b),
            Sign = ShopSign.Board,
            SignRamp = signR,
            SignText = f.Pick(new Color(0.88f, 0.82f, 0.6f), new Color(0.86f, 0.86f, 0.8f)),
            Layout = f.Int(0, 3),
            Dividers = f.Int(0, 3),
            Bulkhead = f.Pick(WallMaterial.Tile, WallMaterial.Brick, WallMaterial.Planks),
            BulkheadRamp = f.Chance(0.5f) ? wallR.Mixed(new Color(0.3f, 0.3f, 0.34f), 0.2f) : Ramp.Of(FacadeColors.Wood(f)),
            Striped = f.Chance(0.8f),
        });

        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 8, wallW, f.H - wallTop - 90), wallR);
        if (f.Chance(0.4f + (0.2f * f.Ruin)))
        {
            FacadeDecor.Bin(f, f.DoorX > f.W / 2 ? x0 + 8 : x1 - 18);
        }
    }
}
