namespace Markwardt.ZombieSurvival;

/// <summary>Paints a two floor clinic with a large cross, double glass doors and a green name board.</summary>
internal static class ClinicPainter
{
    public static int Height(int w, int seed)
        => 124 + (FacadeLayout.Roll(seed, 1, 4) * 6);

    public static void Paint(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 3;
        int x1 = f.W - 4;
        int wallW = x1 - x0 + 1;
        int wallTop = f.H - 106;
        Color accent = f.Pick(new Color(0.24f, 0.56f, 0.42f), new Color(0.26f, 0.46f, 0.6f), new Color(0.7f, 0.22f, 0.22f));
        WallMaterial material = f.Pick(WallMaterial.Stucco, WallMaterial.Tile, WallMaterial.Siding);
        Ramp wallR = Ramp.Of(f.Pick(new Color(0.78f, 0.78f, 0.72f), new Color(0.7f, 0.76f, 0.76f), new Color(0.76f, 0.72f, 0.66f)));
        Ramp trimR = Ramp.Of(new Color(0.84f, 0.84f, 0.8f));
        Ramp accentR = Ramp.Of(accent);
        FacadeWalls.Fill(f, x0, wallTop, wallW, f.H - wallTop, material, wallR);
        FacadeRoofs.Parapet(f, x0, x1, wallTop, f.Pick(ParapetStyle.Plain, ParapetStyle.Stepped), trimR, 7);
        c.Rect(x0, wallTop + 8, wallW, 3, accentR.Base);
        c.Rect(x0, wallTop + 8, wallW, 1, accentR.Light);
        int rx = f.Int(x0 + 8, x1 - 40);
        FacadeRoofs.AcUnit(f, rx, wallTop + 2, 18);
        FacadeRoofs.Vent(f, rx + 26, wallTop + 2);
        int n = wallW < 190 ? 4 : 5;
        int[] cx = FacadeLayout.SlotCenters(x0 + 6, x1 - 6, n);
        int mid = (n % 2 == 1) ? n / 2 : -1;
        foreach (int i in Enumerable.Range(0, n))
        {
            if (i != mid)
            {
                FacadeOpenings.Window(f, cx[i] - 10, f.H - 98, 20, 20, trimR, bars: false);
            }
        }

        FacadeWalls.Band(c, x0, f.H - 78 + 2, wallW, 3, trimR);
        ShopFront.Paint(f, x0, x1, new ShopFrontOptions
        {
            Display = ShopDisplay.Desks,
            Decal = "CLINIC",
            Frame = trimR,
            DoorRamp = accentR,
            Awning = null,
            Sign = ShopSign.Board,
            SignRamp = accentR.Mixed(new Color(0.3f, 0.3f, 0.3f), 0.2f),
            SignText = new Color(0.9f, 0.92f, 0.86f),
            Door = DoorStyle.Double,
            DoorWidth = 40,
            Layout = 2,
            Dividers = 1,
            Bulkhead = WallMaterial.Tile,
            BulkheadRamp = wallR,
        });
        FacadeDecor.MedicalCross(f, f.DoorX, f.H - 90, 22, accent);
        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 14, wallW, f.H - wallTop - 90), wallR);
        if (f.Chance(0.4f))
        {
            FacadeDecor.Bin(f, x1 - 18);
        }
    }
}
