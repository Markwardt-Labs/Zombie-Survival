namespace Markwardt.ZombieSurvival;

/// <summary>Paints a laundromat with big windows showing washing machines and a neon sign.</summary>
internal static class LaundromatPainter
{
    public static int Height(int w, int seed)
        => 110 + (FacadeLayout.Roll(seed, 1, 4) * 4);

    public static void Paint(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 3;
        int x1 = f.W - 4;
        int wallW = x1 - x0 + 1;
        int wallTop = f.H - 94;
        WallMaterial material = f.Pick(WallMaterial.Concrete, WallMaterial.Brick, WallMaterial.Stucco);
        Color tint = f.Pick(new Color(0.42f, 0.62f, 0.7f), new Color(0.66f, 0.52f, 0.7f), new Color(0.5f, 0.66f, 0.5f), new Color(0.74f, 0.66f, 0.4f));
        Ramp wallR = Ramp.Of(material == WallMaterial.Brick ? FacadeColors.Brick(f) : tint.Mixed(new Color(0.5f, 0.5f, 0.55f), 0.35f));
        Ramp trimR = Ramp.Of(new Color(0.78f, 0.78f, 0.76f));
        FacadeWalls.Fill(f, x0, wallTop, wallW, f.H - wallTop, material, wallR);
        FacadeRoofs.Parapet(f, x0, x1, wallTop, f.Pick(ParapetStyle.Plain, ParapetStyle.Stepped), trimR, 7);
        int rx = f.Int(x0 + 8, x1 - 40);
        FacadeRoofs.Vent(f, rx, wallTop + 2);
        FacadeRoofs.AcUnit(f, rx + 14, wallTop + 2);
        if (f.Chance(0.5f))
        {
            FacadeRoofs.Antenna(f, rx + 40, wallTop + 2, 12);
        }

        for (int i = 0; i < 6; i++)
        {
            int bx = x0 + 10 + f.Int(0, wallW - 20);
            int by = wallTop + f.Int(9, 14);
            int r = f.Int(2, 4);
            c.Ellipse(bx, by, r * 2, r * 2, new Color(0.7f, 0.85f, 0.95f, 0.6f).WithAlpha(1f).Mixed(wallR.Base, 0.5f));
            c.Set(bx + 1, by + 1, new Color(0.95f, 0.98f, 1f));
        }

        FacadeWalls.Band(c, x0, f.H - 76, wallW, 3, trimR);
        ShopFront.Paint(f, x0, x1, new ShopFrontOptions
        {
            Display = ShopDisplay.Machines,
            Decal = null,
            Frame = trimR,
            DoorRamp = Ramp.Of(f.Pick(new Color(0.3f, 0.4f, 0.55f), new Color(0.55f, 0.3f, 0.3f))),
            Awning = null,
            Sign = ShopSign.Neon,
            SignText = FacadeColors.Neon(f),
            Layout = 2,
            Dividers = 2,
            Door = DoorStyle.Glass,
            Bulkhead = WallMaterial.Tile,
            BulkheadRamp = wallR.Mixed(new Color(0.8f, 0.8f, 0.8f), 0.3f),
        });
        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 14, wallW, f.H - wallTop - 90), wallR);
        if (f.Chance(0.3f + (0.2f * f.Ruin)))
        {
            FacadeDecor.Bin(f, x1 - 18);
        }
    }
}
