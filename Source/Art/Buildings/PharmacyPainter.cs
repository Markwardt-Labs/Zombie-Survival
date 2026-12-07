namespace Markwardt.ZombieSurvival;

/// <summary>Paints a pharmacy with a cross sign, bottle display and green or red trim.</summary>
internal static class PharmacyPainter
{
    public static int Height(int w, int seed)
        => 116 + (FacadeLayout.Roll(seed, 1, 4) * 5);

    public static void Paint(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 3;
        int x1 = f.W - 4;
        int wallW = x1 - x0 + 1;
        int wallTop = f.H - 104;
        bool green = f.Chance(0.6f);
        Color accent = green ? new Color(0.22f, 0.6f, 0.36f) : new Color(0.75f, 0.2f, 0.2f);
        WallMaterial material = f.Pick(WallMaterial.Stucco, WallMaterial.Brick, WallMaterial.Tile, WallMaterial.Concrete);
        Ramp wallR = Ramp.Of(material == WallMaterial.Brick ? FacadeColors.Brick(f) : FacadeColors.Wall(f).Mixed(new Color(0.8f, 0.8f, 0.78f), 0.4f));
        Ramp trimR = Ramp.Of(new Color(0.78f, 0.78f, 0.72f));
        Ramp accentR = Ramp.Of(accent.Mixed(new Color(0.5f, 0.5f, 0.55f), 0.15f));
        FacadeWalls.Fill(f, x0, wallTop, wallW, f.H - wallTop, material, wallR);
        FacadeRoofs.Parapet(f, x0, x1, wallTop, f.Pick(ParapetStyle.Plain, ParapetStyle.Curved, ParapetStyle.Pediment), trimR, 7);
        int rx = f.Int(x0 + 8, x1 - 26);
        if (f.Chance(0.5f))
        {
            FacadeRoofs.AcUnit(f, rx, wallTop + 2);
        }
        else
        {
            FacadeRoofs.Dish(f, rx, wallTop + 2);
        }

        c.Rect(x0, wallTop + 8, wallW, 4, accentR.Base);
        c.Rect(x0, wallTop + 8, wallW, 1, accentR.Light);
        c.Rect(x0, wallTop + 11, wallW, 1, accentR.Shade);
        bool crossLeft = f.Chance(0.5f);
        int crossX = crossLeft ? x0 + 20 : x1 - 20;
        int[] cx = FacadeLayout.SlotCenters(crossLeft ? x0 + 38 : x0 + 6, crossLeft ? x1 - 6 : x1 - 38, wallW < 150 ? 1 : 2);
        foreach (int x in cx)
        {
            FacadeOpenings.Window(f, x - 9, f.H - 96, 18, 20, trimR, bars: f.Chance(0.4f));
        }

        FacadeDecor.MedicalCross(f, crossX, f.H - 88, 19, accent);
        FacadeWalls.Band(c, x0, f.H - 76, wallW, 3, trimR);
        ShopFront.Paint(f, x0, x1, new ShopFrontOptions
        {
            Display = ShopDisplay.Bottles,
            Decal = f.Chance(0.5f) ? "RX" : "OPEN",
            Frame = trimR,
            DoorRamp = accentR,
            Awning = f.Chance(0.5f) ? (accent.Mixed(new Color(0.5f, 0.5f, 0.55f), 0.15f), new Color(0.84f, 0.84f, 0.8f)) : null,
            Sign = ShopSign.Board,
            SignRamp = Ramp.Of(new Color(0.9f, 0.9f, 0.86f).Mixed(new Color(0.5f, 0.5f, 0.55f), 0.25f)),
            SignText = accent.Darkened(0.2f),
            Layout = f.Int(0, 3),
            Dividers = f.Int(0, 2),
            Bulkhead = WallMaterial.Tile,
            BulkheadRamp = accentR.Mixed(new Color(0.8f, 0.8f, 0.8f), 0.2f),
        });
        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 14, wallW, f.H - wallTop - 90), wallR);
        if (f.Chance(0.3f + (0.2f * f.Ruin)))
        {
            FacadeDecor.Bin(f, f.DoorX > f.W / 2 ? x0 + 8 : x1 - 18);
        }
    }
}
