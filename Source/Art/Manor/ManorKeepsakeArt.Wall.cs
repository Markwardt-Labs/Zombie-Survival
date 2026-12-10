namespace Markwardt.ZombieSurvival;

public static partial class ManorKeepsakeArt
{
    private static void PaintWall(PixelCanvas c, ManorKeepsakeKind kind, int amount, int look)
    {
        int w = c.Width;
        int h = c.Height;
        switch (kind)
        {
            case ManorKeepsakeKind.PotRack:
                Plank(c, 1, 1, w - 2, 3);
                foreach (int x in new[] { 8, 22, 36 })
                {
                    c.Rect(x, 4, 1, 3, iron);
                }

                // A copper pan, a black skillet and a ladle with a strainer.
                c.Ellipse(2, 8, 13, 13, ManorPalette.Hex(0xb06a38));
                c.Ellipse(5, 11, 7, 7, ManorPalette.Hex(0x844a28));
                c.Rect(7, 6, 3, 3, ManorPalette.Hex(0x844a28));
                c.Ellipse(16, 10, 13, 13, ironDark);
                c.Ellipse(19, 13, 7, 7, ManorPalette.IronDark);
                c.Rect(21, 6, 3, 5, ironDark);
                c.Rect(32, 6, 2, 12, iron);
                c.Ellipse(29, 16, 8, 6, iron);
                c.Rect(40, 6, 2, 10, woodLight);
                c.Rect(39, 15, 5, 8, ManorPalette.Hex(0xa8a8b4));
                break;
            case ManorKeepsakeKind.JarShelf:
                Plank(c, 1, h - 4, w - 2, 3);
                Color[] preserves = [ManorPalette.Hex(0xb0452c), ManorPalette.Hex(0x8a9a3a), ManorPalette.Hex(0xd09a30), ManorPalette.Hex(0x74304e)];
                for (int i = 0; i < 5; i++)
                {
                    int x = 2 + (i * 7);
                    c.Rect(x, h - 12, 6, 8, ManorPalette.Hex(0x9ab8c0).WithAlpha(0.8f));
                    if (i < amount * 2 - (amount > 2 ? 1 : 0))
                    {
                        c.Rect(x + 1, h - 10, 4, 6, preserves[i % preserves.Length]);
                    }

                    c.Rect(x + 1, h - 13, 4, 1, paper);
                    c.Rect(x + 1, h - 11, 1, 4, Colors.White.WithAlpha(0.5f));
                }

                break;
            case ManorKeepsakeKind.Calendar:
                c.Rect(1, 2, w - 2, h - 3, paper);
                c.Rect(1, 2, w - 2, 5, red);
                c.Rect(4, 1, 2, 2, iron);
                c.Rect(w - 6, 1, 2, 2, iron);
                for (int day = 0; day < 28; day++)
                {
                    int x = 2 + ((day % 7) * 2);
                    int y = 9 + ((day / 7) * 3);
                    c.Rect(x, y, 1, 2, day < amount ? red : paperDark);
                }

                break;
            case ManorKeepsakeKind.HerbBundles:
                c.Line(1, 2, w - 2, 2, woodLight);
                for (int i = 0; i < Math.Clamp(amount, 1, 3) + 1; i++)
                {
                    int x = 3 + (i * 8);
                    Color leaf = i % 3 == 2 ? ManorPalette.Hex(0x9a7a9a) : i % 2 == 0 ? ManorPalette.LeafLight : ManorPalette.Leaf;
                    c.Rect(x + 2, 3, 1, 4, paperDark);
                    c.Polygon([new(x + 1, 6), new(x + 4, 6), new(x + 6, h - 2), new(x - 1, h - 3)], leaf);
                    c.Line(x + 1, 8, x, h - 4, leaf.Darkened(0.35f));
                    c.Line(x + 3, 8, x + 4, h - 3, leaf.Darkened(0.35f));
                }

                break;
            case ManorKeepsakeKind.CoatRack:
                Plank(c, 1, 1, w - 2, 4);
                for (int i = 0; i < 4; i++)
                {
                    int x = 3 + (i * 11);
                    c.Rect(x + 3, 4, 2, 3, brass);
                    if (i >= amount)
                    {
                        continue;
                    }

                    Color coat = cloths[(i + 1) % cloths.Length].Darkened(0.1f);
                    c.Polygon([new(x + 2, 6), new(x + 6, 6), new(x + 9, 10), new(x + 8, h - 3), new(x, h - 3), new(x, 10)], coat);
                    c.Line(x + 4, 8, x + 4, h - 4, coat.Darkened(0.4f));
                    c.Line(x + 1, 11, x + 1, 22, coat.Darkened(0.3f));
                }

                break;
            case ManorKeepsakeKind.Crest:
                c.Polygon([new(1, 2), new(w - 2, 2), new(w - 2, 14), new(w / 2, h - 2), new(1, 14)], gold);
                c.Polygon([new(3, 4), new(w - 4, 4), new(w - 4, 13), new(w / 2, h - 5), new(3, 13)], ManorPalette.Fabric);
                c.Polygon([new(w / 2, 6), new(w / 2 + 4, 11), new(w / 2, 17), new(w / 2 - 4, 11)], gold);
                c.Rect(3, 4, w - 6, 1, ManorPalette.FabricLight);
                break;
            case ManorKeepsakeKind.PlateRail:
                Plank(c, 1, h - 4, w - 2, 3);
                for (int i = 0; i < 4; i++)
                {
                    int x = 2 + (i * 11);
                    c.Ellipse(x, 2, 10, 10, paper);
                    c.Ellipse(x + 2, 4, 6, 6, i % 2 == 0 ? blue : paperDark);
                    c.Ellipse(x + 3, 5, 4, 4, paper);
                }

                break;
            case ManorKeepsakeKind.Antlers:
                c.Ellipse((w / 2) - 5, 9, 11, 8, wood);
                c.Ellipse((w / 2) - 2, 8, 5, 6, bone);
                foreach (int side in new[] { -1, 1 })
                {
                    int root = (w / 2) + (side * 2);
                    c.Line(root, 9, root + (side * 8), 6, bone, 2);
                    c.Line(root + (side * 8), 6, root + (side * 13), 2, bone, 2);
                    c.Line(root + (side * 5), 7, root + (side * 5), 1, bone);
                    c.Line(root + (side * 9), 5, root + (side * 10), 1, bone);
                    c.Line(root + (side * 11), 4, root + (side * 14), 7, bone);
                }

                break;
            case ManorKeepsakeKind.Sconce:
                c.Rect(3, 11, 4, 8, brassDark);
                c.Rect(1, 10, 8, 2, brass);
                c.Rect(4, 5, 2, 5, paper);
                c.Rect(4, 2, 2, 3, ManorPalette.GlowWarm);
                c.Rect(4, 1, 1, 2, ManorPalette.Glow);
                break;
            case ManorKeepsakeKind.Certificates:
                Frame(c, 1, 1, 14, 16, brassDark, paper);
                Frame(c, 18, 3, 15, 12, woodDark, paper);
                for (int y = 5; y < 12; y += 2)
                {
                    c.Rect(4, y, 8, 1, paperDark);
                }

                c.Ellipse(8, 11, 4, 4, red);
                c.Rect(21, 7, 9, 1, paperDark);
                c.Rect(21, 9, 7, 1, paperDark);
                break;
            case ManorKeepsakeKind.Mirror:
                c.Ellipse(0, 0, w, h, brass);
                c.Ellipse(2, 2, w - 4, h - 4, ManorPalette.Hex(0x7c93a2));
                c.Line(5, h - 8, w - 6, 5, ManorPalette.Hex(0xc4d6de));
                c.Line(6, h - 6, 10, h - 11, ManorPalette.Hex(0xc4d6de));
                break;
            case ManorKeepsakeKind.Sampler:
                Frame(c, 1, 1, w - 2, h - 2, wood, paper);

                // A stitched house with a path and a border of crosses.
                c.Polygon([new(9, 9), new(14, 4), new(19, 9)], red);
                c.Rect(10, 9, 9, 5, blue);
                c.Rect(13, 11, 3, 3, woodDark);
                for (int x = 4; x < w - 4; x += 3)
                {
                    c.Rect(x, h - 4, 1, 1, green);
                }

                break;
            case ManorKeepsakeKind.Pegboard:
                c.Rect(1, 1, w - 2, h - 2, ManorPalette.Hex(0x9a7a50));
                for (int y = 4; y < h - 3; y += 5)
                {
                    for (int x = 4; x < w - 3; x += 5)
                    {
                        c.Set(x, y, woodDark);
                    }
                }

                // A saw, a hammer, a wrench and pliers.
                c.Polygon([new(4, 6), new(20, 8), new(20, 12), new(4, 10)], iron);
                c.Rect(20, 6, 4, 8, woodDark);
                c.Rect(29, 5, 8, 4, ironDark);
                c.Rect(32, 9, 2, 13, woodLight);
                c.Rect(40, 8, 2, 14, iron);
                c.Ellipse(38, 4, 6, 6, iron);
                c.Rect(40, 4, 2, 3, woodDark);
                c.Line(8, 16, 14, 24, ironDark, 2);
                c.Line(14, 16, 8, 24, ironDark, 2);
                c.Rect(19, 17, 6, 8, red);
                break;
            case ManorKeepsakeKind.RopeCoil:
                c.Rect(7, 0, 4, 4, ironDark);
                Color rope = ManorPalette.Hex(0xb09a66);
                for (int i = 0; i < 3; i++)
                {
                    Ring(c, 1 + i, 3 + (i * 2), 16 - (i * 2), 17 - (i * 3), i % 2 == 0 ? rope : rope.Darkened(0.25f));
                }

                c.Line(12, 12, 14, 20, rope);
                break;
            case ManorKeepsakeKind.ChildDrawings:
                for (int i = 0; i < Math.Clamp(amount, 1, 4); i++)
                {
                    int x = 1 + (i * 11);
                    int y = 2 + ((i % 2) * 4);
                    c.Rect(x, y, 10, 14, paper);
                    c.Rect(x + 4, y - 1, 2, 2, red);
                    switch (i % 4)
                    {
                        case 0:
                            c.Ellipse(x + 5, y + 2, 4, 4, gold);
                            c.Rect(x + 1, y + 11, 8, 2, green);
                            break;
                        case 1:
                            c.Polygon([new(x + 2, y + 7), new(x + 5, y + 3), new(x + 8, y + 7)], red);
                            c.Rect(x + 3, y + 7, 5, 5, blue);
                            break;
                        case 2:
                            // Two figures, one tall and one small.
                            c.Ellipse(x + 1, y + 2, 4, 4, ink);
                            c.Rect(x + 2, y + 6, 1, 6, ink);
                            c.Ellipse(x + 6, y + 5, 3, 3, ink);
                            c.Rect(x + 7, y + 8, 1, 4, ink);
                            break;
                        default:
                            c.Rect(x + 2, y + 6, 6, 3, leather);
                            c.Rect(x + 7, y + 4, 2, 3, leather);
                            c.Rect(x + 2, y + 9, 1, 3, leather);
                            c.Rect(x + 6, y + 9, 1, 3, leather);
                            break;
                    }
                }

                break;
            case ManorKeepsakeKind.PatchedBoards:
                // Cracked plaster showing under three nailed boards.
                c.Polygon([new(5, 3), new(17, 1), new(27, 7), new(22, 18), new(9, 16), new(2, 9)], ManorPalette.PlasterDark);
                c.Line(6, 4, 13, 9, ink);
                c.Line(13, 9, 11, 15, ink);
                for (int i = 0; i < 3; i++)
                {
                    int y = 3 + (i * 6);
                    Plank(c, 1 + i, y, w - 4 - i, 4);
                    c.Set(3 + i, y + 1, ink);
                    c.Set(w - 6, y + 2, ink);
                }

                break;
            case ManorKeepsakeKind.Washing:
                c.Line(0, 1, w / 2, 3, paperDark);
                c.Line(w / 2, 3, w - 1, 1, paperDark);

                // A shirt, two socks and a pair of trousers pegged out to dry.
                c.Polygon([new(3, 3), new(14, 3), new(17, 7), new(14, 8), new(13, 16), new(4, 16), new(4, 8), new(1, 7)], cloths[1]);
                c.Rect(20, 4, 3, 8, cloths[0]);
                c.Rect(21, 11, 4, 2, cloths[0]);
                c.Rect(27, 4, 3, 8, cloths[3]);
                c.Rect(28, 11, 4, 2, cloths[3]);
                c.Polygon([new(35, 3), new(47, 3), new(48, 16), new(43, 16), new(41, 8), new(39, 16), new(34, 16)], cloths[2]);
                foreach (int x in new[] { 4, 12, 21, 28, 36, 45 })
                {
                    c.Rect(x, 1, 2, 4, woodLight);
                }

                break;
            case ManorKeepsakeKind.OutpostMap:
                Plank(c, 0, 0, w, h);
                c.Rect(3, 3, w - 6, h - 6, paper);

                // A river, the streets and one ringed district for each one walked.
                c.Line(4, 22, 16, 17, blue);
                c.Line(16, 17, 28, 21, blue);
                c.Line(28, 21, w - 5, 14, blue);
                for (int x = 9; x < w - 6; x += 9)
                {
                    c.Line(x, 4, x + 2, h - 5, paperDark);
                }

                c.Line(4, 10, w - 5, 9, paperDark);
                for (int i = 0; i < Math.Min(look, 8); i++)
                {
                    (int cx, int cy) = Spot(i * 5 + 2);
                    Ring(c, cx - 2, cy - 2, 6, 6, leather);
                }

                for (int i = 0; i < Math.Min(amount, 12); i++)
                {
                    (int px, int py) = Spot(i * 3 + 1);
                    if (i > 0)
                    {
                        (int bx, int by) = Spot((i - 1) * 3 + 1);
                        c.Line(bx, by, px, py, red.WithAlpha(0.7f));
                    }

                    c.Rect(px - 1, py - 1, 2, 2, red);
                    c.Set(px - 1, py - 1, ManorPalette.Hex(0xf08070));
                }

                break;
            case ManorKeepsakeKind.RaiderTrophy:
                Plank(c, 3, 2, w - 6, h - 5);
                if (amount >= 3)
                {
                    // Their banner, torn, behind the rest.
                    c.Polygon([new(7, 4), new(27, 4), new(27, 24), new(23, 20), new(20, 27), new(16, 21), new(12, 26), new(7, 20)], ManorPalette.Hex(0x6a2a26));
                    c.Line(10, 8, 24, 18, bone);
                    c.Line(24, 8, 10, 18, bone);
                }

                if (amount >= 2)
                {
                    c.Line(5, 27, 29, 4, iron, 2);
                    c.Line(29, 27, 5, 4, iron, 2);
                    c.Rect(3, 24, 6, 3, woodDark);
                    c.Rect(25, 24, 6, 3, woodDark);
                }

                // A taken mask: dark leather, two eye holes and a stripe.
                c.Polygon([new(11, 8), new(22, 8), new(24, 15), new(20, 23), new(13, 23), new(9, 15)], leather);
                c.Rect(12, 13, 4, 3, ink);
                c.Rect(18, 13, 4, 3, ink);
                c.Rect(16, 8, 2, 8, bone);
                c.Rect(14, 19, 6, 1, ink);
                break;
            case ManorKeepsakeKind.CampFlags:
                for (int i = 0; i < Math.Clamp(amount, 1, 3); i++)
                {
                    int x = 1 + (i * 13);
                    Color flag = i == 0 ? ManorPalette.Hex(0x8a2e28) : i == 1 ? ManorPalette.Hex(0x3a3a44) : ManorPalette.Hex(0x7a6a2c);
                    c.Rect(x, 1, 11, 2, woodLight);
                    c.Polygon([new(x + 1, 3), new(x + 10, 3), new(x + 10, h - 6), new(x + 7, h - 9), new(x + 5, h - 3), new(x + 1, h - 7)], flag);
                    c.Rect(x + 4, 7, 4, 4, bone);
                    c.Set(x + 5, 8, ink);
                    c.Set(x + 7, 8, ink);
                }

                break;
            case ManorKeepsakeKind.JobBoard:
                Plank(c, 0, 0, w, h - 1);
                c.Rect(3, 3, w - 6, h - 7, ManorPalette.Hex(0xa8814e));
                for (int i = 0; i < Math.Min(amount, 12); i++)
                {
                    int x = 4 + ((i % 4) * 7) + ((i / 4) % 2);
                    int y = 4 + ((i / 4) * 6);
                    c.Rect(x, y, 5, 6, i % 3 == 0 ? paperDark : paper);
                    c.Set(x + 2, y, red);
                    c.Rect(x + 1, y + 3, 3, 1, leather);
                }

                if (look > 0)
                {
                    c.Rect(w - 8, h - 12, 2, 5, blue);
                    c.Rect(w - 6, h - 12, 2, 5, red);
                    c.Ellipse(w - 10, h - 8, 7, 7, gold);
                    c.Ellipse(w - 8, h - 6, 3, 3, brassDark);
                }

                break;
            case ManorKeepsakeKind.Remembrance:
                Plank(c, 1, h - 4, w - 2, 3);
                for (int i = 0; i < Math.Clamp(amount, 1, 4); i++)
                {
                    int x = 2 + (i * 9);
                    Frame(c, x, 5 + (i % 2), 8, 12 - (i % 2), woodDark, ManorPalette.Hex(0xa89880));
                    c.Ellipse(x + 2, 8 + (i % 2), 4, 4, leather);
                    c.Rect(x + 2, 12 + (i % 2), 4, 2, ironDark);
                    c.Line(x + 5, 5 + (i % 2), x + 7, 8 + (i % 2), ink);
                }

                // A candle burning beside them.
                c.Rect(w - 5, h - 10, 3, 6, paper);
                c.Rect(w - 4, h - 13, 1, 3, ManorPalette.GlowWarm);
                c.Set(w - 4, h - 13, ManorPalette.Glow);
                break;
            case ManorKeepsakeKind.EliteTrophy:
                Plank(c, 2, 1, w - 4, h - 3);

                // A dented helmet with a cracked visor on a peg.
                c.Ellipse(5, 5, 13, 14, ManorPalette.Hex(0x3e4a5a));
                c.Rect(4, 12, 15, 5, ManorPalette.Hex(0x3e4a5a));
                c.Rect(6, 11, 11, 5, ManorPalette.Hex(0x8aa0ac));
                c.Line(9, 11, 12, 15, ink);
                c.Line(12, 13, 15, 12, ink);
                c.Rect(8, 7, 4, 2, ManorPalette.Hex(0x6a7a8a));
                c.Rect(14, 8, 2, 2, ink);
                break;
            case ManorKeepsakeKind.MountedFish:
                Plank(c, 2, 2, w - 4, h - 4);
                int length = amount >= 2 ? 24 : 17;
                int from = (w - length) / 2;
                Color scales = ManorPalette.Hex(0x7a8a5a);
                c.Ellipse(from, 5, length - 5, 8, scales);
                c.Polygon([new(from + length - 7, 9), new(from + length, 4), new(from + length - 2, 9), new(from + length, 14)], scales.Darkened(0.2f));
                c.Rect(from + 3, 10, length - 12, 2, bone);
                c.Rect(from + 3, 7, 2, 2, ink);
                c.Polygon([new(from + 7, 5), new(from + 11, 3), new(from + 12, 6)], scales.Darkened(0.2f));
                break;
            case ManorKeepsakeKind.AnatomyChart:
                c.Rect(1, 2, w - 2, h - 3, paper);
                c.Rect(0, 0, w, 3, woodLight);
                c.Ellipse(9, 5, 6, 6, leather);
                c.Rect(11, 11, 2, 10, leather);
                for (int y = 13; y < 19; y += 2)
                {
                    c.Rect(8, y, 8, 1, leather);
                }

                c.Line(10, 20, 8, 28, leather);
                c.Line(13, 20, 15, 28, leather);
                c.Line(9, 12, 5, 20, leather);
                c.Line(14, 12, 18, 20, leather);

                // The parts the lab found out about, circled in red.
                Ring(c, 7, 3, 10, 10, red);
                c.Line(16, 6, 21, 4, red);
                Ring(c, 8, 13, 5, 5, red);
                break;
            case ManorKeepsakeKind.Laurel:
                Color sprig = ManorPalette.LeafLight;
                for (int i = 0; i < 9; i++)
                {
                    double angle = (Math.PI * 0.62) + (i * Math.PI * 0.2);
                    int x = (w / 2) + (int)Math.Round(Math.Cos(angle) * 11) - 2;
                    int y = 11 - (int)Math.Round(Math.Sin(angle) * 9) - 1;
                    c.Ellipse(x, y, 5, 5, i % 2 == 0 ? sprig : ManorPalette.Leaf);
                }

                c.Rect((w / 2) - 3, 18, 6, 3, red);
                c.Rect((w / 2) - 4, 20, 2, 4, red);
                c.Rect((w / 2) + 2, 20, 2, 4, red);
                c.Ellipse((w / 2) - 4, 7, 8, 8, gold);
                c.Ellipse((w / 2) - 2, 9, 4, 4, ManorPalette.Glow);
                break;
            case ManorKeepsakeKind.KeepsakeShelf:
                Shelf(c, (Belonging)amount, 22);
                Hung(c, (SurvivorTrade)(look % 100), look >= 100);
                return;
            case ManorKeepsakeKind.KeepsakeLedge:
                Shelf(c, (Belonging)amount, 22);
                return;
        }

        c.Outline(ink);
    }

    private static (int X, int Y) Spot(int number)
        => (7 + ((number * 13) % 34), 6 + ((number * 7) % 20));

    private static void Plank(PixelCanvas c, int x, int y, int w, int h)
    {
        c.Rect(x, y, w, h, wood);
        c.Rect(x, y, w, 1, woodLight);
        c.Rect(x, y + h - 1, w, 1, woodDark);
    }

    private static void Frame(PixelCanvas c, int x, int y, int w, int h, Color frame, Color ground)
    {
        c.Rect(x, y, w, h, frame);
        c.Rect(x + 1, y + 1, w - 2, h - 2, ground);
    }

    private static void Ring(PixelCanvas c, int x, int y, int w, int h, Color color)
    {
        float rx = (w - 1) / 2f;
        float ry = (h - 1) / 2f;
        for (int i = 0; i < 40; i++)
        {
            float angle = i * MathF.Tau / 40f;
            c.Set(x + (int)MathF.Round(rx + (MathF.Cos(angle) * rx)), y + (int)MathF.Round(ry + (MathF.Sin(angle) * ry)), color);
        }
    }

    // The belonging of a person on a bracketed shelf, outlined by itself so it stays as the person knows it.
    private static void Shelf(PixelCanvas c, Belonging thing, int shelfTop)
    {
        PixelCanvas keepsake = BelongingArt.Paint(thing, false);
        c.Blit(keepsake, (c.Width - keepsake.Width) / 2, shelfTop - keepsake.Height);
        keepsake.Image.Dispose();
        Plank(c, 0, shelfTop, c.Width, 3);
        c.Rect(3, shelfTop + 3, 2, 1, woodDark);
        c.Rect(c.Width - 5, shelfTop + 3, 2, 1, woodDark);
    }

    // What the trade of a person leaves on the peg under their shelf, or only the peg while they are out with a player.
    private static void Hung(PixelCanvas c, SurvivorTrade trade, bool away)
    {
        PixelCanvas g = new(c.Width, 22);
        int mid = c.Width / 2;
        if (!away)
        {
            switch (trade)
            {
                case SurvivorTrade.Cook:
                    // An apron with a pocket.
                    g.Rect(mid - 3, 2, 1, 6, paperDark);
                    g.Rect(mid + 2, 2, 1, 6, paperDark);
                    g.Polygon([new(mid - 4, 7), new(mid + 4, 7), new(mid + 6, 19), new(mid - 6, 19)], paper);
                    g.Rect(mid - 3, 12, 6, 4, paperDark);
                    break;
                case SurvivorTrade.Nurse:
                    // A white coat with a cross.
                    g.Polygon([new(mid - 4, 3), new(mid + 4, 3), new(mid + 7, 9), new(mid + 6, 20), new(mid - 6, 20), new(mid - 7, 9)], ManorPalette.Hex(0xe8e8e4));
                    g.Line(mid, 5, mid, 19, paperDark);
                    g.Rect(mid + 2, 9, 3, 1, red);
                    g.Rect(mid + 3, 8, 1, 3, red);
                    break;
                case SurvivorTrade.Mechanic:
                    // Overalls and a wrench.
                    g.Polygon([new(mid - 5, 3), new(mid + 3, 3), new(mid + 4, 20), new(mid, 20), new(mid - 1, 12), new(mid - 2, 20), new(mid - 6, 20)], blue.Darkened(0.2f));
                    g.Rect(mid - 3, 7, 4, 3, blue);
                    g.Rect(mid + 7, 5, 2, 13, iron);
                    g.Ellipse(mid + 5, 3, 6, 5, iron);
                    g.Rect(mid + 7, 3, 2, 2, ironDark);
                    break;
                case SurvivorTrade.Carpenter:
                    // A saw and a folding rule.
                    g.Polygon([new(mid - 9, 6), new(mid + 5, 10), new(mid + 5, 15), new(mid - 9, 9)], iron);
                    g.Rect(mid + 4, 6, 5, 12, woodLight);
                    g.Rect(mid + 6, 9, 2, 5, woodDark);
                    g.Line(mid - 8, 16, mid - 1, 20, gold);
                    break;
                case SurvivorTrade.Scout:
                    // A pack and a pair of binoculars on a strap.
                    g.Rect(mid - 9, 6, 9, 14, green.Darkened(0.2f));
                    g.Rect(mid - 8, 13, 7, 6, green.Darkened(0.4f));
                    g.Line(mid + 3, 2, mid + 6, 10, leather);
                    g.Line(mid + 9, 2, mid + 6, 10, leather);
                    g.Ellipse(mid + 1, 9, 5, 8, ironDark);
                    g.Ellipse(mid + 6, 9, 5, 8, ironDark);
                    break;
                case SurvivorTrade.Soldier:
                    // A helmet and a belt of pouches.
                    g.Ellipse(mid - 7, 2, 14, 12, green.Darkened(0.35f));
                    g.Rect(mid - 8, 8, 16, 3, green.Darkened(0.45f));
                    g.Rect(mid - 8, 14, 16, 2, leather);
                    g.Rect(mid - 6, 15, 4, 5, leather);
                    g.Rect(mid + 2, 15, 4, 5, leather);
                    break;
                default:
                    // A straw hat and a trowel.
                    g.Ellipse(mid - 9, 5, 16, 7, gold.Darkened(0.15f));
                    g.Ellipse(mid - 5, 2, 8, 8, gold);
                    g.Rect(mid - 5, 6, 8, 2, red);
                    g.Rect(mid + 8, 8, 2, 6, woodLight);
                    g.Polygon([new(mid + 6, 14), new(mid + 12, 14), new(mid + 9, 21)], iron);
                    break;
            }

            g.Outline(ink);
        }

        c.Outline(ink);
        Plank(c, mid - 10, 26, 20, 3);
        c.Rect(mid - 1, 28, 2, 3, brass);
        c.Blit(g, 0, 28);
        g.Image.Dispose();
    }
}
