namespace Markwardt.ZombieSurvival;

/// <summary>Paints a corrugated metal warehouse with a loading dock door, an entry door and clerestory windows.</summary>
internal static class WarehousePainter
{
    public static int Height(int w, int seed)
        => 126 + (FacadeLayout.Roll(seed, 1, 5) * 8);

    public static void Paint(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 5;
        int x1 = f.W - 6;
        int wallW = x1 - x0 + 1;
        int roof = FacadeLayout.Roll(f.Seed, 2, 3);
        int rise = roof == 0 ? 22 : 0;
        int wallTop = rise + (roof == 0 ? 8 : 10);
        Ramp metalR = Ramp.Of(f.Pick(new Color(0.5f, 0.58f, 0.62f), new Color(0.56f, 0.6f, 0.48f), new Color(0.62f, 0.56f, 0.46f), new Color(0.5f, 0.5f, 0.56f)));
        Ramp trimR = Ramp.Of(new Color(0.34f, 0.36f, 0.4f));
        Ramp stoneR = Ramp.Of(new Color(0.46f, 0.46f, 0.5f));
        Ramp rollR = Ramp.Of(f.Pick(new Color(0.6f, 0.6f, 0.62f), new Color(0.7f, 0.62f, 0.4f), new Color(0.5f, 0.58f, 0.52f)));
        FacadeWalls.Fill(f, x0, wallTop, wallW, f.H - wallTop, WallMaterial.Corrugated, metalR);
        if (roof == 0)
        {
            FacadeRoofs.Gable(f, x0 - 2, x1 + 2, wallTop + 1, 6, trimR, (x, y, w, h) => FacadeWalls.Fill(f, x, y, w, h, WallMaterial.Corrugated, metalR), 2, 3);
            for (int i = 0; i < 3; i++)
            {
                FacadeRoofs.Vent(f, ((x0 + x1) / 2) - 24 + (i * 20), wallTop + 24 - (i % 2 * 0));
            }
        }
        else
        {
            FacadeRoofs.Parapet(f, x0, x1, wallTop, roof == 1 ? ParapetStyle.Plain : ParapetStyle.Stepped, trimR, 6);
            for (int px = x0 + 14; px < x1 - 20; px += f.Int(26, 44))
            {
                if (f.Chance(0.6f))
                {
                    FacadeRoofs.Vent(f, px, wallTop + 2);
                }
                else
                {
                    FacadeRoofs.AcUnit(f, px, wallTop + 2, 16);
                }
            }
        }

        FacadeWalls.Band(c, x0, wallTop + (roof == 0 ? 4 : 8), wallW, 3, trimR);
        int boardW = Math.Min(wallW - 40, PixelFont.Measure(f.Name, 2) + 20);
        int boardX = ((x0 + x1) / 2) - (boardW / 2);
        int boardY = wallTop + (roof == 0 ? 12 : 16);
        FacadeDecor.SignBoard(f, boardX, boardY, boardW, 17, Ramp.Of(f.Pick(new Color(0.22f, 0.26f, 0.36f), new Color(0.5f, 0.2f, 0.2f), new Color(0.2f, 0.34f, 0.28f))), new Color(0.92f, 0.9f, 0.8f), f.Name, true, 2);
        int stripY = boardY + 22;
        int panes = Math.Max(3, wallW / 40);
        int[] sc = FacadeLayout.SlotCenters(x0 + 10, x1 - 10, panes);
        foreach (int cx in sc)
        {
            FacadeOpenings.Window(f, cx - 11, stripY, 22, 9, trimR, sill: false, bars: f.Chance(0.4f));
        }

        FacadeWalls.Plinth(f, x0, wallW, 5, stoneR);
        bool dockLeft = f.Chance(0.5f);
        int dockW = f.Pick(54, 62, 70);
        int dockX = dockLeft ? x0 + 14 : x1 - 14 - dockW;
        int doorX = dockLeft ? x1 - 30 : x0 + 30;
        if (wallW > 280 && f.Chance(0.5f))
        {
            int dockX2 = dockLeft ? dockX + dockW + 14 : dockX - dockW - 14;
            FacadeDecor.RollUpDoor(f, dockX2, f.H - 1, dockW, 56, rollR);
        }

        FacadeDecor.RollUpDoor(f, dockX, f.H - 1, dockW, 56, rollR);
        for (int px = dockX - 3; px < dockX + dockW + 3; px += 6)
        {
            c.Rect(px, f.H - 5, 3, 4, new Color(0.82f, 0.68f, 0.2f));
            c.Rect(px + 3, f.H - 5, 3, 4, new Color(0.14f, 0.14f, 0.16f));
        }

        int bottom = FacadeOpenings.Stoop(f, doorX, 28, 1, stoneR);
        FacadeOpenings.Door(f, doorX, bottom, 28, 46, Ramp.Of(FacadeColors.Door(f).Mixed(new Color(0.4f, 0.4f, 0.44f), 0.4f)), trimR, DoorStyle.Steel);
        f.DoorX = doorX;
        f.SignY = boardY;
        FacadeDecor.Lamp(f, doorX, bottom - 54, FacadeColors.Warm);
        FacadeWeather.Apply(f, new Rect2I(x0, stripY + 12, wallW, f.H - stripY - 12), metalR);
        int px2 = dockLeft ? dockX + dockW + 6 : x0 + 6;
        if (Math.Abs(px2 - doorX) > 28)
        {
            FacadeDecor.Tires(f, px2 + 4, f.Int(1, 3));
        }

        if (f.Chance(0.5f))
        {
            FacadeDecor.Bin(f, doorX + (dockLeft ? -26 : 26));
        }
    }
}
