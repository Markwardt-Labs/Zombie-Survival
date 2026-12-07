namespace Markwardt.ZombieSurvival;

/// <summary>Paints a dark brick bar with neon signs and a hanging sign.</summary>
internal static class BarPainter
{
    public static int Height(int w, int seed)
        => 128 + (FacadeLayout.Roll(seed, 1, 4) * 4);

    public static void Paint(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 3;
        int x1 = f.W - 4;
        int wallW = x1 - x0 + 1;
        int wallTop = f.H - 112;
        WallMaterial material = f.Pick(WallMaterial.Brick, WallMaterial.Brick, WallMaterial.Stucco, WallMaterial.Stone);
        Ramp wallR = Ramp.Of(material == WallMaterial.Brick ? FacadeColors.Brick(f).Darkened(0.2f) : FacadeColors.Wall(f).Darkened(0.3f));
        Ramp trimR = Ramp.Of(new Color(0.3f, 0.22f, 0.2f));
        Ramp doorR = Ramp.Of(f.Pick(new Color(0.55f, 0.18f, 0.18f), new Color(0.2f, 0.34f, 0.3f), new Color(0.24f, 0.2f, 0.24f)));
        FacadeWalls.Fill(f, x0, wallTop, wallW, f.H - wallTop, material, wallR);
        FacadeRoofs.Parapet(f, x0, x1, wallTop, f.Pick(ParapetStyle.Plain, ParapetStyle.Battlement, ParapetStyle.Stepped), trimR, 7);
        int rx = f.Int(x0 + 10, x1 - 30);
        if (f.Chance(0.5f))
        {
            FacadeRoofs.Chimney(f, rx, wallTop + 4, 14, Ramp.Of(FacadeColors.Brick(f)));
        }
        else
        {
            FacadeRoofs.Vent(f, rx, wallTop + 2);
            FacadeRoofs.Antenna(f, rx + 20, wallTop + 2, 12);
        }

        int n = wallW < 150 ? 2 : 3;
        int[] cx = FacadeLayout.SlotCenters(x0 + 6, x1 - 44, n);
        foreach (int x in cx)
        {
            FacadeOpenings.Window(f, x - 8, f.H - 100, 16, 20, trimR, bars: f.Chance(0.5f), shutters: false);
        }

        FacadeWalls.Band(c, x0, f.H - 78 + 2, wallW, 3, trimR);
        Color glow = FacadeColors.Neon(f);
        ShopFront.Paint(f, x0, x1, new ShopFrontOptions
        {
            Display = ShopDisplay.Bottles,
            Frame = trimR,
            DoorRamp = doorR,
            Awning = null,
            Sign = ShopSign.Neon,
            SignText = glow,
            Door = f.Pick(DoorStyle.Panel, DoorStyle.Plank),
            Layout = f.Int(0, 2),
            Dividers = 0,
            Bulkhead = WallMaterial.Brick,
            BulkheadRamp = wallR,
        });
        List<Rect2I> windows = [.. f.Used.Where(r => r.Size.Y == 45)];
        string[] words = ["BAR", "BEER", "COLD", "LIVE"];
        foreach (Rect2I r in windows)
        {
            if (r.Size.X > 22)
            {
                FacadeDecor.NeonSign(f, r.Position.X + 6, r.Position.Y + 7, 19, 9, f.Pick(words), FacadeColors.Neon(f));
            }
        }

        FacadeDecor.HangingSign(f, x1 - 36, f.H - 100, 24, 10, Ramp.Of(new Color(0.2f, 0.17f, 0.2f)), glow.Darkened(0.4f), "PUB");
        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 10, wallW, f.H - wallTop - 90), wallR);
        if (f.Chance(0.5f))
        {
            FacadeDecor.Bin(f, f.DoorX > f.W / 2 ? x0 + 8 : x1 - 18);
        }
    }
}
