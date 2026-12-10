namespace Markwardt.ZombieSurvival;

public static partial class BasePropArt
{
    private static void PaintMore(PixelCanvas c, BaseProp prop, int variant, int stage, int w, int h)
    {
        switch (prop)
        {
            case BaseProp.ToolWall:
                c.Rect(0, 0, w, h, woodDark.Darkened(0.1f));
                c.Rect(0, 0, w, 2, woodLight);
                Pegs(c, 2, 2, w - 4, h - 2);
                c.Rect(8, h - 14, 14, 8, iron);
                c.Rect(26, h - 18, 12, 4, woodLight);
                c.Rect(30, 6, 12, 5, ironDark);
                ToolWallParts(c, w, h, stage);
                break;
            case BaseProp.HerbLoft:
                c.Rect(0, 0, w, 3, woodDark);
                for (int i = 0; i < 6; i++)
                {
                    int x = 3 + (i * 7);
                    c.Rect(x + 1, 3, 1, 4, cloth.Darkened(0.3f));
                    c.Polygon([new Vector2I(x - 1, 7), new Vector2I(x + 4, 7), new Vector2I(x + 2, h - 2)], i % 2 == 0 ? green : green.Darkened(0.25f));
                }

                break;
            case BaseProp.ApothecaryShelf:
                Frame(c, 0, 0, w, h);
                for (int row = 0; row < 3; row++)
                {
                    c.Rect(2, 10 + (row * 11), w - 4, 2, wood);
                    for (int i = 0; i < 5; i++)
                    {
                        Color liquid = i % 3 == 0 ? new Color(0.8f, 0.5f, 0.2f) : i % 3 == 1 ? new Color(0.3f, 0.65f, 0.4f) : new Color(0.7f, 0.75f, 0.8f);
                        c.Rect(4 + (i * 7), 3 + (row * 11), 5, 7, liquid);
                        c.Rect(5 + (i * 7), 2 + (row * 11), 3, 2, cloth);
                    }
                }

                break;
            case BaseProp.LanternRack:
                c.Rect(0, 4, w, 3, woodDark);
                for (int i = 0; i < 3; i++)
                {
                    int x = 4 + (i * 11);
                    c.Rect(x + 3, 7, 1, 4, iron);
                    c.Rect(x, 11, 8, 12, new Color(0.9f, 0.7f, 0.3f, 0.9f));
                    c.Frame(x, 11, 8, 12, ironDark);
                    c.Rect(x + 2, 9, 4, 2, ironDark);
                }

                break;
            case BaseProp.TradeBoard:
                Frame(c, 0, 0, w, h);
                c.Rect(3, 3, w - 6, h - 6, new Color(0.62f, 0.48f, 0.32f));
                for (int i = 0; i < 6; i++)
                {
                    c.Rect(5 + ((i % 3) * 11), 5 + ((i / 3) * 13), 9, 10, i % 2 == 0 ? cloth : new Color(0.85f, 0.8f, 0.5f));
                    c.Rect(7 + ((i % 3) * 11), 7 + ((i / 3) * 13), 5, 1, ironDark);
                }

                break;
            case BaseProp.CourierLoft:
                Frame(c, 0, 0, w, h);
                for (int row = 0; row < 2; row++)
                {
                    for (int i = 0; i < 4; i++)
                    {
                        c.Rect(4 + (i * 9), 4 + (row * 13), 8, 11, woodDark.Darkened(0.2f));
                        if ((i + row) % 2 == 0)
                        {
                            c.Rect(5 + (i * 9), 11 + (row * 13), 6, 4, cloth);
                        }
                    }
                }

                break;
            case BaseProp.BunkCurtains:
                c.Rect(0, 0, w, 2, iron);
                for (int i = 0; i < 6; i++)
                {
                    c.Rect(2 + (i * 9), 2, 8, h - 4, i % 2 == 0 ? new Color(0.62f, 0.55f, 0.7f) : new Color(0.54f, 0.48f, 0.62f));
                    c.Rect(2 + (i * 9), 2, 1, h - 4, new Color(0.4f, 0.34f, 0.48f));
                }

                break;
            case BaseProp.QuietRug:
                c.Ellipse(0, 0, w, h, new Color(0.45f, 0.28f, 0.3f));
                c.Ellipse(4, 3, w - 8, h - 6, new Color(0.6f, 0.4f, 0.36f));
                c.Ellipse(10, 6, w - 20, h - 12, new Color(0.45f, 0.28f, 0.3f));
                c.Rect(w - 24, h / 2 - 2, 4, 5, new Color(0.95f, 0.92f, 0.78f));
                break;
            case BaseProp.CellarHatch:
                c.Rect(0, 4, w, h - 6, ironDark);
                c.Rect(2, 6, (w / 2) - 3, h - 10, woodDark);
                c.Rect((w / 2) + 1, 6, (w / 2) - 3, h - 10, woodDark);
                c.Rect((w / 2) - 5, 11, 3, 3, iron);
                c.Rect((w / 2) + 2, 11, 3, 3, iron);
                break;
            case BaseProp.Planters:
                Crops(c, stage % BaseStages.CropStages, 3, w, h, false, variant);
                GrownBeds(c, w, h, stage / BaseStages.CropStages, 3);
                break;
            case BaseProp.PotatoBed:
                Crops(c, stage % BaseStages.CropStages, 2, w, h, true, variant);
                GrownBeds(c, w, h, stage / BaseStages.CropStages, 2);
                break;
            case BaseProp.Greenhouse:
                c.Rect(2, h - 6, w - 4, 6, woodDark);
                c.Rect(2, 16, w - 4, h - 22, new Color(0.7f, 0.88f, 0.9f, 0.55f));
                c.Polygon([new Vector2I(0, 18), new Vector2I(w / 2, 2), new Vector2I(w, 18)], new Color(0.7f, 0.88f, 0.9f, 0.7f));
                c.Frame(2, 16, w - 4, h - 22, woodLight);
                c.Rect(w / 2 - 1, 4, 2, h - 10, woodLight);
                c.Line(0, 18, w / 2, 2, woodLight, 1);
                c.Line(w, 18, w / 2, 2, woodLight, 1);
                for (int i = 0; i < 4; i++)
                {
                    c.Rect(8 + (i * 14), h - 16, 8, 10, green);
                }

                break;
            case BaseProp.FarmField:
                for (int row = 0; row < 3; row++)
                {
                    c.Rect(2, h - 14 - (row * 12), 46, 8, soil);
                    CropRow(c, 4, h - 22 - (row * 12), 42, stage % BaseStages.CropStages);
                }
                GrownBeds(c, w, h, stage / BaseStages.CropStages, 3);

                c.Rect(w - 18, 14, 3, h - 14, woodDark);
                c.Rect(w - 26, 20, 19, 3, woodDark);
                c.Rect(w - 22, 8, 10, 10, new Color(0.72f, 0.6f, 0.3f));
                c.Rect(w - 24, 23, 14, 12, new Color(0.45f, 0.4f, 0.6f));
                c.Rect(w - 20, 4, 14, 3, wood);
                Fence(c, 50, h - 10, 12);
                break;
            case BaseProp.Apiary:
                for (int i = 0; i < 3; i++)
                {
                    int x = 2 + (i * 14);
                    c.Rect(x + 1, h - 6, 2, 6, woodDark);
                    c.Rect(x + 9, h - 6, 2, 6, woodDark);
                    Block(c, x, h - 22, 12, 16, new Color(0.9f, 0.8f, 0.5f), new Color(0.98f, 0.9f, 0.62f));
                    c.Rect(x, h - 14, 12, 1, woodDark);
                    c.Rect(x + 4, h - 10, 4, 3, ironDark);
                }

                break;
            case BaseProp.HenHouse:
                Block(c, 2, 10, 28, h - 10, woodLight, wood);
                c.Polygon([new Vector2I(0, 12), new Vector2I(16, 2), new Vector2I(32, 12)], red.Darkened(0.2f));
                c.Rect(10, h - 14, 8, 10, ironDark);
                c.Line(30, h - 4, 42, h - 2, wood, 2);
                c.Ellipse(33, h - 12, 8, 7, new Color(0.85f, 0.8f, 0.7f));
                c.Rect(38, h - 14, 3, 3, red);
                c.Rect(33, 22, 10, 1, iron);
                break;
            case BaseProp.Kennel:
                Block(c, 4, 14, 36, h - 14, woodLight, wood);
                c.Polygon([new Vector2I(2, 16), new Vector2I(22, 2), new Vector2I(42, 16)], new Color(0.4f, 0.28f, 0.22f));
                c.Ellipse(15, h - 20, 14, 18, new Color(0.08f, 0.06f, 0.05f));
                c.Rect(10, h - 3, 10, 3, new Color(0.7f, 0.7f, 0.74f));
                break;
            case BaseProp.DogRun:
                Fence(c, 0, h - 4, w);
                c.Rect(0, h - 4, w, 3, soil);
                c.Rect(w - 14, h - 8, 8, 4, new Color(0.7f, 0.7f, 0.74f));
                c.Rect(8, h - 10, 4, 6, woodLight);
                break;
            case BaseProp.Smokehouse:
                Block(c, 4, 20, w - 8, h - 20, wood, woodLight);
                c.Polygon([new Vector2I(0, 22), new Vector2I(w / 2, 8), new Vector2I(w, 22)], woodDark);
                c.Rect(w - 18, 0, 8, 16, brickDark);
                c.Rect(16, h - 20, 16, 20, ironDark);
                c.Rect(18, h - 18, 12, 14, new Color(0.15f, 0.1f, 0.08f));
                for (int i = 0; i < 4; i++)
                {
                    c.Rect(22, h - 16 + (i * 3), 4, 1, cloth);
                }

                break;
            case BaseProp.RainBarrel:
                Rain(c, w, h, stage, 1, variant);
                break;
            case BaseProp.RainNetwork:
                Rain(c, w, h, stage, 3, variant);
                break;
            case BaseProp.SalvageYard:
                c.Polygon([new Vector2I(2, h), new Vector2I(14, 10), new Vector2I(26, 18), new Vector2I(34, h)], iron.Darkened(0.2f));
                c.Rect(8, 14, 12, 3, new Color(0.55f, 0.3f, 0.2f));
                c.Rect(14, 22, 14, 3, iron.Lightened(0.2f));
                c.Rect(20, 28, 10, 4, new Color(0.6f, 0.58f, 0.3f));
                c.Rect(36, h - 14, 26, 10, woodDark);
                c.Rect(36, h - 18, 26, 4, iron);
                c.Ellipse(38, h - 8, 9, 9, ironDark);
                c.Ellipse(52, h - 8, 9, 9, ironDark);
                c.Rect(40, h - 22, 8, 4, iron.Lightened(0.25f));
                break;
            case BaseProp.TrainingPost:
                c.Rect(8, 6, 5, h - 6, woodDark);
                c.Ellipse(2, 8, 18, 18, cloth);
                c.Ellipse(5, 11, 12, 12, red);
                c.Ellipse(8, 14, 6, 6, cloth);
                c.Rect(26, h - 22, 3, 22, woodDark);
                c.Rect(40, h - 22, 3, 22, woodDark);
                c.Rect(26, h - 22, 17, 3, wood);
                c.Line(30, h - 4, 34, 8, woodLight, 2);
                c.Line(36, h - 4, 38, 10, woodLight, 2);
                break;
            case BaseProp.TrainingDummy:
                c.Rect(10, 12, 4, h - 12, woodDark);
                c.Rect(2, 14, 20, 4, woodDark);
                c.Ellipse(6, 2, 12, 12, new Color(0.78f, 0.66f, 0.38f));
                c.Rect(6, 16, 12, 16, new Color(0.72f, 0.6f, 0.32f));
                c.Rect(2, 18, 3, 3, new Color(0.78f, 0.66f, 0.38f));
                c.Rect(19, 18, 3, 3, new Color(0.78f, 0.66f, 0.38f));
                c.Rect(6, 24, 12, 2, red);
                break;
            case BaseProp.Watchtower:
                for (int i = 0; i < 2; i++)
                {
                    c.Line(4 + (i * 24), h - 2, 8 + (i * 16), 30, woodDark, 3);
                }

                for (int y = h - 12; y > 34; y -= 14)
                {
                    c.Line(7, y, w - 7, y - 6, wood, 2);
                    c.Line(w - 7, y, 7, y - 6, wood, 2);
                }

                c.Rect(2, 24, w - 4, 8, wood);
                c.Rect(4, 10, 3, 14, woodDark);
                c.Rect(w - 7, 10, 3, 14, woodDark);
                c.Polygon([new Vector2I(0, 12), new Vector2I(w / 2, 0), new Vector2I(w, 12)], woodDark);
                c.Rect(w / 2 - 3, 12, 6, 12, new Color(0.15f, 0.12f, 0.1f));
                break;
            case BaseProp.Lookout:
                c.Rect(4, 26, 4, h - 26, woodDark);
                c.Rect(w - 8, 26, 4, h - 26, woodDark);
                c.Line(6, h - 2, w - 6, 30, wood, 2);
                c.Rect(0, 22, w, 6, wood);
                c.Rect(2, 8, 3, 14, woodDark);
                c.Rect(w - 5, 8, 3, 14, woodDark);
                c.Polygon([new Vector2I(0, 10), new Vector2I(w / 2, 0), new Vector2I(w, 10)], woodDark);
                c.Rect(w - 18, 14, 8, 3, iron);
                c.Rect(w - 15, 17, 2, 5, woodDark);
                break;
            case BaseProp.WatchPost:
                c.Rect(4, 18, 3, h - 18, woodDark);
                c.Rect(w - 7, 18, 3, h - 18, woodDark);
                c.Rect(0, 16, w, 5, wood);
                c.Polygon([new Vector2I(0, 8), new Vector2I(w / 2, 0), new Vector2I(w, 8)], woodDark);
                c.Rect(2, 8, 2, 10, woodDark);
                c.Rect(w - 4, 8, 2, 10, woodDark);
                if (stage == 1)
                {
                    c.Ellipse(14, 7, 8, 8, new Color(0.78f, 0.6f, 0.46f));
                    c.Rect(12, 14, 12, 4, new Color(0.3f, 0.34f, 0.28f));
                    c.Line(26, 12, 34, 10, ironDark, 2);
                }

                break;
            case BaseProp.SentryBell:
                c.Rect(8, 6, 4, h - 6, woodDark);
                c.Rect(2, 6, 16, 3, wood);
                c.Polygon([new Vector2I(4, 24), new Vector2I(16, 24), new Vector2I(14, 12), new Vector2I(6, 12)], new Color(0.76f, 0.6f, 0.25f));
                c.Rect(8, 24, 4, stage == 1 ? 6 : 3, ironDark);
                c.Rect(4, h - 4, 12, 4, wood);
                break;
            case BaseProp.Turret:
                c.Rect(8, h - 10, 16, 10, ironDark);
                c.Rect(4, h - 18, 24, 10, iron);
                c.Rect(6, h - 16, 20, 2, iron.Lightened(0.3f));
                c.Rect(24, h - 16, 8, 4, ironDark);
                c.Rect(15, 8, 4, h - 26, ironDark);
                c.Rect(13, 3, 8, 6, iron);
                c.Rect(15, 4, 3, 3, new Color(0.3f, 0.9f, 0.4f));
                break;
            case BaseProp.Mast:
                c.Rect(8, 4, 2, h - 4, iron);
                c.Rect(12, 4, 2, h - 4, iron);
                for (int y = h - 8; y > 14; y -= 10)
                {
                    c.Line(8, y, 13, y - 8, iron, 1);
                }

                c.Rect(2, 4, 16, 2, iron);
                c.Rect(4, 16, 12, 2, iron);
                c.Rect(4, h - 4, 12, 4, ironDark);
                break;
            case BaseProp.NetworkMast:
                c.Rect(8, 8, 2, h - 8, iron);
                c.Rect(12, 8, 2, h - 8, iron);
                for (int y = h - 8; y > 20; y -= 10)
                {
                    c.Line(8, y, 13, y - 8, iron, 1);
                }

                c.Ellipse(22, 14, 18, 18, iron.Lightened(0.3f));
                c.Ellipse(25, 17, 12, 12, iron);
                c.Line(31, 23, 18, 8, ironDark, 1);
                c.Rect(2, 8, 16, 2, iron);
                c.Rect(4, h - 4, 12, 4, ironDark);
                break;
            case BaseProp.BeaconMast:
                c.Polygon([new Vector2I(2, h), new Vector2I(w - 2, h), new Vector2I(w - 7, 12), new Vector2I(7, 12)], iron.Darkened(0.1f));
                for (int y = h - 8; y > 18; y -= 10)
                {
                    c.Line(4, y, w - 4, y - 8, ironDark, 1);
                }

                c.Rect(5, 6, w - 10, 8, ironDark);
                c.Ellipse(6, 0, w - 12, 8, new Color(1f, 0.82f, 0.4f));
                break;
            case BaseProp.SirenPole:
                c.Rect(13, 12, 4, h - 12, iron);
                c.Rect(4, 14, 22, 3, ironDark);
                c.Polygon([new Vector2I(2, 8), new Vector2I(12, 12), new Vector2I(12, 22), new Vector2I(2, 26)], new Color(0.7f, 0.2f, 0.18f));
                c.Polygon([new Vector2I(28, 8), new Vector2I(18, 12), new Vector2I(18, 22), new Vector2I(28, 26)], new Color(0.7f, 0.2f, 0.18f));
                c.Rect(10, h - 4, 10, 4, ironDark);
                break;
            case BaseProp.BeaconCable:
                int y0 = h / 2;
                c.Line(0, y0, w, y0, ironDark, 3);
                c.Line(0, y0, w, y0, stage == 1 ? new Color(1f, 0.8f, 0.3f) : iron, 1);
                for (int x = 12; x < w; x += 24)
                {
                    c.Rect(x, y0 - 2, 4, 5, iron.Lightened(0.2f));
                }

                break;
            case BaseProp.Palisade when variant == 1:
                RoofBarrier(c, w, h);
                break;
            case BaseProp.Palisade:
                int[] heights = [32, 36, 30, 38, 34, 36, 31];
                for (int i = 0; i < 7; i++)
                {
                    int x = 1 + (i * 8);
                    c.Rect(x, h - heights[i], 7, heights[i], i % 2 == 0 ? wood : woodDark.Lightened(0.15f));
                    c.Polygon([new Vector2I(x, h - heights[i]), new Vector2I(x + 7, h - heights[i]), new Vector2I(x + 3, h - heights[i] - 5)], wood);
                    c.Rect(x + 1, h - heights[i], 1, heights[i], woodLight);
                }

                c.Rect(0, h - 22, w, 3, woodDark);
                c.Rect(0, h - 10, w, 3, woodDark);
                break;
            case BaseProp.ElectricFence:
                for (int i = 0; i < 3; i++)
                {
                    c.Rect(2 + (i * 26), h - 34, 3, 34, ironDark);
                    c.Rect(1 + (i * 26), h - 36, 5, 3, new Color(0.85f, 0.85f, 0.8f));
                }

                for (int y = h - 30; y < h - 8; y += 8)
                {
                    c.Line(2, y, w - 2, y, iron.Lightened(0.35f), 1);
                }

                c.Rect(w / 2 - 6, h - 40, 12, 6, new Color(0.9f, 0.8f, 0.2f));
                break;
            case BaseProp.FloodPole:
                c.Rect(8, 12, 4, h - 12, ironDark);
                c.Rect(2, 4, 16, 8, iron);
                c.Rect(4, 10, 12, 3, new Color(0.95f, 0.92f, 0.7f));
                c.Rect(4, h - 4, 12, 4, ironDark);
                break;
            case BaseProp.Gatehouse:
                Block(c, 2, 20, w - 4, h - 20, woodLight, wood);
                c.Polygon([new Vector2I(0, 22), new Vector2I(w / 2, 4), new Vector2I(w, 22)], new Color(0.38f, 0.26f, 0.22f));
                c.Rect(8, h - 22, 14, 22, new Color(0.14f, 0.1f, 0.08f));
                c.Rect(28, 28, 12, 10, new Color(0.9f, 0.76f, 0.4f));
                c.Frame(28, 28, 12, 10, woodDark);
                c.Rect(w - 10, 10, 3, 3, iron);
                break;
            case BaseProp.MarketStall:
                c.Rect(2, 18, 3, h - 18, woodDark);
                c.Rect(w - 5, 18, 3, h - 18, woodDark);
                for (int i = 0; i < 7; i++)
                {
                    c.Rect(i * 8, 4, 8, 14, i % 2 == 0 ? red : cloth);
                    c.Rect(i * 8, 18, 8, 3, i % 2 == 0 ? red.Darkened(0.2f) : cloth.Darkened(0.2f));
                }

                Block(c, 4, h - 18, w - 8, 18, wood, woodLight);
                c.Rect(8, h - 24, 8, 6, new Color(0.7f, 0.3f, 0.2f));
                c.Rect(22, h - 22, 10, 4, green);
                c.Rect(38, h - 24, 8, 6, new Color(0.8f, 0.7f, 0.3f));
                break;
            case BaseProp.Bunting:
                c.Line(0, 3, w, 3, woodDark, 1);
                for (int i = 0; i < 9; i++)
                {
                    int x = 3 + (i * 10);
                    Color flag = i % 3 == 0 ? red : i % 3 == 1 ? new Color(0.9f, 0.85f, 0.5f) : new Color(0.9f, 0.9f, 0.88f);
                    c.Polygon([new Vector2I(x, 3), new Vector2I(x + 7, 3), new Vector2I(x + 3, 14 + (i % 2 * 4))], flag);
                }

                break;
            case BaseProp.Vehicle:
                c.Rect(0, h - 2, w, 2, new Color(0f, 0f, 0f, 0.3f));
                c.Blit(TransportArt.Paint((stage & 1) == 1 ? RideKind.UpgradedCar : RideKind.Car, RideLookRules.CarOf(stage)), 1, h - 26);
                if ((stage & 1) == 1)
                {
                    c.Rect(57, h - 15, 2, 8, ironDark);
                    c.Rect(55, h - 13, 4, 1, iron);
                    c.Rect(55, h - 10, 4, 1, iron);
                }

                if ((stage & 2) == 2)
                {
                    Block(c, w - 16, h - 14, 6, 12, red, red.Lightened(0.15f));
                    Block(c, w - 9, h - 12, 6, 10, red.Darkened(0.1f), red.Lightened(0.1f));
                    c.Rect(w - 15, h - 16, 3, 3, ironDark);
                }
                else
                {
                    c.Rect(w - 16, h - 3, 12, 2, new Color(0.12f, 0.09f, 0.07f, 0.7f));
                }

                break;
            case BaseProp.BoatStand:
                c.Blit(TransportArt.Paint(RideKind.Boat, RideLookRules.CraftOf(stage)), 4, 2);
                c.Rect(10, h - 9, 3, 9, woodDark);
                c.Rect(w - 16, h - 9, 3, 9, woodDark);
                c.Rect(6, h - 10, w - 12, 2, wood);
                break;
            case BaseProp.HandcarCradle:
                c.Blit(TransportArt.Paint(RideKind.Handcar, RideLookRules.CraftOf(stage)), 4, 2);
                c.Rect(0, h - 3, w, 2, iron);
                for (int x = 3; x < w; x += 9)
                {
                    c.Rect(x, h - 1, 3, 1, woodDark);
                }

                break;
            case BaseProp.Bedroll:
                c.Ellipse(0, h - 9, w, 9, new Color(0f, 0f, 0f, 0.25f));
                c.Rect(2, 2, w - 4, 7, variant == 1 ? new Color(0.38f, 0.5f, 0.7f) : new Color(0.55f, 0.4f, 0.28f));
                c.Rect(2, 2, w - 4, 2, new Color(0.7f, 0.58f, 0.42f));
                c.Rect(2, 1, 8, 5, cloth);
                break;
            case BaseProp.QuietLanterns:
                c.Line(0, 3, w, 8, woodDark, 1);
                for (int i = 0; i < 5; i++)
                {
                    int x = 4 + (i * 13);
                    int y = 4 + ((x * 5) / w);
                    c.Rect(x + 2, y, 1, 3, iron);
                    c.Rect(x, y + 3, 6, 8, new Color(0.95f, 0.78f, 0.38f, 0.95f));
                    c.Frame(x, y + 3, 6, 8, ironDark);
                }

                break;
            case BaseProp.Laundry:
                c.Rect(2, 4, 2, h - 4, woodDark);
                c.Rect(w - 4, 4, 2, h - 4, woodDark);
                c.Line(2, 6, w - 3, 8, woodLight, 1);
                for (int i = 0; i < 4; i++)
                {
                    int x = 7 + (i * 12);
                    Color shirt = i % 2 == 0 ? new Color(0.78f, 0.78f, 0.74f) : new Color(0.42f, 0.5f, 0.66f);
                    c.Rect(x, 8, 8, 14 + (i % 2 * 4), shirt);
                    c.Rect(x, 8, 8, 2, shirt.Lightened(0.15f));
                }

                c.Rect(0, h - 3, w, 3, new Color(0f, 0f, 0f, 0.2f));
                break;
            case BaseProp.GarrisonBanner:
                c.Rect(12, 2, 3, h - 2, woodDark);
                c.Rect(10, 0, 7, 3, new Color(0.8f, 0.7f, 0.25f));
                c.Rect(2, 6, 22, 30, red);
                c.Rect(2, 6, 22, 2, red.Lightened(0.2f));
                c.Polygon([new Vector2I(2, 36), new Vector2I(13, 30), new Vector2I(24, 36), new Vector2I(24, 42), new Vector2I(13, 36), new Vector2I(2, 42)], red);
                for (int i = 0; i < stage; i++)
                {
                    c.Rect(6, 12 + (i * 5), 14, 2, new Color(0.95f, 0.85f, 0.4f));
                }

                c.Rect(8, h - 4, 10, 4, wood);
                break;
            default:
                PaintDecor(c, prop, w, h);
                break;
        }
    }

    private static void Fence(PixelCanvas c, int x, int baseY, int width)
    {
        c.Rect(x, baseY - 12, width, 2, woodLight);
        c.Rect(x, baseY - 6, width, 2, woodLight);
        for (int i = 0; i <= width; i += 10)
        {
            c.Rect(x + Math.Min(i, width - 2), baseY - 14, 2, 14, woodDark);
        }
    }

    // Each plant stands apart from the next, so a grown row reads as plants and not as a green rail.
    private static void CropRow(PixelCanvas c, int x, int baseY, int width, int stage)
    {
        int count = Math.Max(1, (width + 2) / 7);
        int first = x + ((width - ((count * 7) - 2)) / 2) + 2;
        for (int i = 0; i < count; i++)
        {
            int px = first + (i * 7);
            int low = i % 2;
            switch (stage)
            {
                case 1:
                    c.Rect(px, baseY - 2, 1, 2, green);
                    c.Set(px - 1, baseY - 3, green.Lightened(0.2f));
                    c.Set(px + 1, baseY - 3 + low, green.Lightened(0.2f));
                    break;
                case 2:
                    c.Rect(px, baseY - 4, 1, 4, green.Darkened(0.2f));
                    Bush(c, px, baseY - 8 + low, [1, 3, 5, 3]);
                    break;
                case 3:
                    c.Rect(px, baseY - 5, 1, 5, green.Darkened(0.2f));
                    Bush(c, px, baseY - 11 + low, [1, 3, 5, 3, 5, 3]);
                    Color fruit = i % 2 == 0 ? new Color(0.85f, 0.25f, 0.2f) : new Color(0.9f, 0.8f, 0.3f);
                    c.Rect(px - 2, baseY - 9 + low, 2, 2, fruit);
                    c.Rect(px + 1, baseY - 7 + low, 2, 2, fruit);
                    break;
            }
        }
    }

    // A leafy head drawn row by row from its tip, each row centred on the stem.
    private static void Bush(PixelCanvas c, int x, int top, int[] widths)
    {
        for (int row = 0; row < widths.Length; row++)
        {
            int half = widths[row] / 2;
            c.Rect(x - half, top + row, widths[row], 1, row < widths.Length - 2 ? green.Lightened(0.15f) : green.Darkened(0.12f));
        }

        c.Set(x - 1, top + 2, green.Lightened(0.35f));
    }

    private static void Crops(PixelCanvas c, int stage, int beds, int w, int h, bool potato = false, int variant = 0)
    {
        int bw = (w - 2) / beds;
        for (int i = 0; i < beds; i++)
        {
            int x = 1 + (i * bw);
            if (variant == 1)
            {
                RoofBed(c, x, h, bw - 2);
            }
            else
            {
                Block(c, x, h - 10, bw - 2, 10, wood, woodLight);
            }

            c.Rect(x + 1, h - 12, bw - 4, 4, potato ? soil.Darkened(0.1f) : soil);
            CropRow(c, x + 1, h - 12, bw - 4, stage);
            if (potato && stage > 0)
            {
                c.Rect(x + 3, h - 14, bw - 8, 2, soil.Lightened(0.12f));
            }
        }
    }

    private static void Rain(PixelCanvas c, int w, int h, int stage, int count, int variant = 0)
    {
        c.Rect(0, 0, 3, h - 2, iron);
        for (int i = 0; i < count; i++)
        {
            int x = count == 1 ? (w - 22) / 2 : 6 + (i * 26);
            if (variant == 1)
            {
                Drum(c, x, h - 26, 22, 26);
            }
            else
            {
                Barrel(c, x, h - 26, 22, 26);
            }

            int fill = stage * 5;
            if (fill > 0)
            {
                c.Rect(x + 3, h - 6 - fill, 16, fill, new Color(0.3f, 0.55f, 0.8f, 0.9f));
                c.Rect(x + 3, h - 6 - fill, 16, 1, new Color(0.7f, 0.85f, 1f));
            }
        }

        if (count > 1)
        {
            c.Line(20, h - 8, 32, h - 8, ironDark, 2);
            c.Line(46, h - 8, 58, h - 8, ironDark, 2);
        }

        c.Rect(0, 0, w > 30 ? 20 : 12, 3, iron);
    }
}
