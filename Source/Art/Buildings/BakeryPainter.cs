namespace Markwardt.ZombieSurvival;

/// <summary>Paints a warm bakery with a striped awning, a bread window and a hanging sign.</summary>
internal static class BakeryPainter
{
    public static int Height(int w, int seed)
        => 120 + (FacadeLayout.Roll(seed, 1, 4) * 5);

    public static void Paint(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 4;
        int x1 = f.W - 5;
        int wallW = x1 - x0 + 1;
        int wallTop = f.H - 104;
        Ramp wallR = Ramp.Of(f.Pick(new Color(0.76f, 0.62f, 0.5f), new Color(0.78f, 0.7f, 0.5f), new Color(0.7f, 0.5f, 0.46f), new Color(0.72f, 0.66f, 0.56f)));
        WallMaterial material = f.Pick(WallMaterial.Stucco, WallMaterial.Siding, WallMaterial.Stucco);
        Ramp trimR = Ramp.Of(new Color(0.86f, 0.8f, 0.66f));
        Ramp woodR = Ramp.Of(FacadeColors.Wood(f));
        (Color a, Color b) = f.Pick((new Color(0.7f, 0.28f, 0.26f), new Color(0.85f, 0.8f, 0.68f)), (new Color(0.3f, 0.5f, 0.45f), new Color(0.85f, 0.8f, 0.68f)), (new Color(0.8f, 0.6f, 0.26f), new Color(0.85f, 0.8f, 0.68f)));
        FacadeWalls.Fill(f, x0, wallTop, wallW, f.H - wallTop, material, wallR);
        int chimX = f.Chance(0.5f) ? x0 + 12 : x1 - 24;
        FacadeRoofs.Chimney(f, chimX, wallTop + 4, 16, Ramp.Of(FacadeColors.Brick(f)));
        FacadeRoofs.Parapet(f, x0, x1, wallTop, f.Pick(ParapetStyle.Curved, ParapetStyle.Stepped, ParapetStyle.Pediment), trimR, 8);
        FacadeWalls.Band(c, x0, wallTop + 8, wallW, 3, trimR);
        int n = wallW < 140 ? 2 : 3;
        int[] cx = FacadeLayout.SlotCenters(x0 + 6, x1 - 30, n);
        foreach (int x in cx)
        {
            FacadeOpenings.Window(f, x - 8, f.H - 96, 16, 20, woodR, flowers: true, shutters: true, shutterRamp: Ramp.Of(a));
        }

        FacadeWalls.Band(c, x0, f.H - 76, wallW, 3, trimR);
        ShopFront.Paint(f, x0, x1, new ShopFrontOptions
        {
            Display = ShopDisplay.Bread,
            Decal = "BREAD",
            Frame = woodR,
            DoorRamp = Ramp.Of(a.Mixed(new Color(0.4f, 0.3f, 0.25f), 0.3f)),
            Awning = (a, b),
            Sign = ShopSign.Board,
            SignRamp = Ramp.Of(new Color(0.3f, 0.2f, 0.16f)),
            SignText = new Color(0.9f, 0.8f, 0.5f),
            Door = DoorStyle.Glass,
            Layout = f.Int(0, 3),
            Dividers = 1,
            Bulkhead = WallMaterial.Planks,
            BulkheadRamp = woodR,
        });
        int hx = f.DoorX > f.W / 2 ? x0 + 3 : x1 - 43;
        FacadeDecor.HangingSign(f, hx, f.H - 100, 29, 11, Ramp.Of(new Color(0.78f, 0.66f, 0.44f)), new Color(0.34f, 0.2f, 0.14f), "BAKERY");
        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 14, wallW, f.H - wallTop - 90), wallR);
        if (f.Chance(0.35f + (0.2f * f.Ruin)))
        {
            FacadeDecor.Bin(f, f.DoorX > f.W / 2 ? x0 + 8 : x1 - 18);
        }
    }
}
