namespace Markwardt.ZombieSurvival;

/// <summary>Paints a narrow, tall brick walk-up with fire escapes, a rooftop fixture and either a small shop or a stoop at street level.</summary>
internal static class TenementPainter
{
    private static readonly int pitch = 26;

    private static int Floors(int seed)
        => 4 + FacadeLayout.Roll(seed, 1, 2);

    private static bool Shop(int seed)
        => FacadeLayout.Roll(seed, 2, 10) < 4;

    public static int Height(int w, int seed)
        => (Shop(seed) ? 80 : 58) + (pitch * (Floors(seed) - 1)) + 28;

    public static void Paint(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int floors = Floors(f.Seed);
        bool shop = Shop(f.Seed);
        int x0 = 3;
        int x1 = f.W - 4;
        int wallW = x1 - x0 + 1;
        int g0 = f.H - (shop ? 80 : 58);
        int wallTop = g0 - (pitch * (floors - 1)) - 8;
        WallMaterial material = f.Pick(WallMaterial.Brick, WallMaterial.Brick, WallMaterial.Brick, WallMaterial.Stucco, WallMaterial.Stone);
        Ramp wallR = Ramp.Of(material == WallMaterial.Brick ? FacadeColors.Brick(f) : FacadeColors.Wall(f));
        Ramp trimR = Ramp.Of(FacadeColors.Trim(f));
        Ramp doorR = Ramp.Of(FacadeColors.Door(f));
        Ramp stoneR = Ramp.Of(new Color(0.5f, 0.5f, 0.54f));
        FacadeWalls.Fill(f, x0, wallTop, wallW, f.H - wallTop, material, wallR);

        int rx = f.Int(x0 + 8, Math.Max(x0 + 9, x1 - 30));
        switch (f.Int(0, 5))
        {
            case 0:
                FacadeRoofs.WaterTank(f, rx, wallTop + 3);
                break;
            case 1:
                FacadeRoofs.Chimney(f, rx, wallTop + 4, 14, Ramp.Of(FacadeColors.Brick(f)));
                FacadeRoofs.Antenna(f, rx + 20, wallTop + 2, 14);
                break;
            case 2:
                FacadeRoofs.Vent(f, rx, wallTop + 2);
                break;
            case 3:
                FacadeRoofs.Dish(f, rx, wallTop + 2);
                FacadeRoofs.AcUnit(f, rx + 14, wallTop + 2, 14);
                break;
            default:
                FacadeRoofs.Antenna(f, rx, wallTop + 2, 18);
                break;
        }

        FacadeRoofs.Parapet(f, x0, x1, wallTop, f.Pick(ParapetStyle.Plain, ParapetStyle.Stepped, ParapetStyle.Curved), trimR, 8);
        FacadeWalls.Cornice(f, x0 + 1, wallTop + 8, wallW - 2, trimR, f.Chance(0.6f));

        int n = wallW < 120 ? 2 : 3;
        int[] cx = FacadeLayout.SlotCenters(x0 + 8, x1 - 8, n);
        int escapeSlot = f.Chance(0.65f) ? f.Int(0, n) : -1;
        bool arch = f.Chance(0.3f);
        bool shutters = f.Chance(0.25f);
        Ramp shutterR = Ramp.Of(FacadeColors.Door(f));
        int[] winY = new int[floors];
        for (int i = 1; i < floors; i++)
        {
            int wy = g0 - (pitch * i) + 4;
            winY[i] = wy;
            FacadeWalls.Band(c, x0, g0 - (pitch * i) + pitch - 1, wallW, 2, trimR);
            for (int k = 0; k < n; k++)
            {
                bool escape = k == escapeSlot;
                FacadeOpenings.Window(f, cx[k] - 7, wy, 14, 18, trimR, arch: arch && i == floors - 1, shutters: shutters && !escape, shutterRamp: shutterR);
                if (!escape && f.Chance(0.12f))
                {
                    FacadeRoofs.AcUnit(f, cx[k] - 7, wy + 30, 14);
                }
            }

            if (n > 2 && f.Chance(0.25f))
            {
                FacadeDecor.LaundryLine(f, cx[0] + 9, cx[1] - 9, wy + 4);
            }
        }

        if (escapeSlot >= 0)
        {
            FacadeDecor.FireEscape(f, cx[escapeSlot] - 13, winY[1] + 20, 26, floors - 1, pitch);
        }

        FacadeWalls.Band(c, x0, g0 - 1, wallW, 3, trimR);
        if (shop)
        {
            (Color a, Color b) = FacadeColors.Awning(f);
            ShopFront.Paint(f, x0, x1, new ShopFrontOptions
            {
                Display = f.Pick(ShopDisplay.Goods, ShopDisplay.Bottles, ShopDisplay.Bread),
                Decal = FacadeParts.StockWord(f),
                Frame = trimR,
                DoorRamp = doorR,
                Awning = (a, b),
                Sign = ShopSign.Board,
                SignRamp = Ramp.Of(f.Pick(new Color(0.2f, 0.26f, 0.4f), new Color(0.38f, 0.2f, 0.22f), new Color(0.2f, 0.32f, 0.26f))),
                SignText = new Color(0.88f, 0.82f, 0.62f),
                Layout = f.Int(0, 2),
                Dividers = f.Int(0, 3),
                Bulkhead = WallMaterial.Tile,
                BulkheadRamp = wallR.Mixed(new Color(0.3f, 0.3f, 0.34f), 0.2f),
            });
        }
        else
        {
            FacadeWalls.Plinth(f, x0, wallW, 7, stoneR);
            int doorX = (x0 + x1) / 2;
            for (int k = -1; k <= 1; k += 2)
            {
                int wx = doorX + (k * Math.Min(wallW / 3, 40));
                FacadeOpenings.Window(f, wx - 8, f.H - 36, 16, 22, trimR, bars: f.Chance(0.6f));
            }

            int bottom = FacadeOpenings.Stoop(f, doorX, 28, f.Int(1, 4), stoneR);
            FacadeOpenings.Door(f, doorX, bottom, 28, 46, doorR, trimR, f.Pick(DoorStyle.Glass, DoorStyle.Steel, DoorStyle.Panel));
            f.DoorX = doorX;
            FacadeWalls.Band(c, doorX - 20, bottom - 52, 40, 4, trimR);
            f.Use(doorX - 20, bottom - 52, 40, 4);
            FacadeParts.HouseNumber(f, doorX + 21, bottom - 36);
        }

        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 30, wallW, g0 - wallTop - 30), wallR);
        if (f.Chance(0.4f))
        {
            FacadeDecor.Bin(f, f.DoorX > f.W / 2 ? x0 + 8 : x1 - 18);
        }
    }
}
