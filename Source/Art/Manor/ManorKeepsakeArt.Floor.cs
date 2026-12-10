namespace Markwardt.ZombieSurvival;

public static partial class ManorKeepsakeArt
{
    // Flat things seen from above: no outline round the stains and dust, so they stay part of the floor.
    private static void PaintFlat(PixelCanvas c, ManorKeepsakeKind kind, int amount)
    {
        int w = c.Width;
        int h = c.Height;
        switch (kind)
        {
            case ManorKeepsakeKind.DoorMat:
                Color straw = ManorPalette.Hex(0x8a6e3e);
                c.Rect(1, 1, w - 2, h - 2, straw);
                c.Rect(3, 3, w - 6, h - 6, straw.Darkened(0.25f));
                for (int x = 5; x < w - 5; x += 3)
                {
                    c.Rect(x, 4, 1, h - 8, straw);
                }

                break;
            case ManorKeepsakeKind.MudPrints:
                Color mud = ManorPalette.Hex(0x2e2014).WithAlpha(0.75f);
                for (int i = 0; i < Math.Clamp(amount, 1, 3) * 2; i++)
                {
                    int x = 4 + (i % 2 * 8) + (i / 2 % 2 * 22) + (i / 4 * 11);
                    int y = h - 8 - (i * 3);
                    c.Ellipse(x, y, 4, 5, mud);
                    c.Rect(x + 1, y + 6, 2, 2, mud);
                }

                return;
            case ManorKeepsakeKind.RagRug:
                c.Ellipse(0, 0, w, h, cloths[0]);
                c.Ellipse(3, 2, w - 6, h - 4, cloths[3]);
                c.Ellipse(8, 4, w - 16, h - 8, cloths[1]);
                c.Ellipse(15, 6, w - 30, h - 12, cloths[2]);
                break;
            case ManorKeepsakeKind.FlourSpill:
                Color flour = paper.WithAlpha(0.7f);
                c.Ellipse(4, 2, 13, 8, flour);
                c.Ellipse(11, 5, 9, 5, flour);
                foreach ((int x, int y) in new[] { (2, 8), (19, 3), (22, 8), (8, 1), (17, 10) })
                {
                    c.Set(x, y, paper);
                }

                return;
            case ManorKeepsakeKind.PeelBasket:
                c.Ellipse(1, 1, 15, 11, woodLight);
                c.Ellipse(3, 3, 11, 7, woodDark);
                c.Ellipse(4, 3, 5, 4, ManorPalette.Hex(0xb89060));
                c.Ellipse(8, 5, 5, 4, ManorPalette.Hex(0x9a7448));

                // The peelings that missed.
                c.Line(17, 8, 20, 6, bone);
                c.Line(19, 10, 22, 11, bone);
                c.Set(18, 4, bone);
                break;
            case ManorKeepsakeKind.Cards:
                foreach ((int x, int y, bool red1) in new[] { (2, 3, true), (8, 6, false), (14, 2, true), (18, 7, false) })
                {
                    c.Rect(x, y, 5, 5, paper);
                    c.Set(x + 2, y + 2, red1 ? red : ink);
                }

                break;
            case ManorKeepsakeKind.Papers:
                (int X, int Y)[] sheets = [(3, 4), (14, 1), (22, 8), (9, 9), (27, 2), (1, 11)];
                for (int i = 0; i < Math.Clamp(amount, 1, 3) * 2; i++)
                {
                    (int x, int y) = sheets[i];
                    c.Rect(x, y, 8, 6, i % 2 == 0 ? paper : paperDark);
                    c.Rect(x + 1, y + 2, 5, 1, iron);
                    c.Rect(x + 1, y + 4, 4, 1, iron);
                }

                break;
            case ManorKeepsakeKind.Slippers:
                foreach (int x in new[] { 1, 9 })
                {
                    c.Ellipse(x, 1, 7, 10, cloths[4]);
                    c.Ellipse(x + 1, 5, 5, 5, cloths[4].Darkened(0.45f));
                }

                break;
            case ManorKeepsakeKind.Toys:
                c.Rect(2, 5, 6, 6, red);
                c.Rect(9, 7, 6, 6, blue);
                c.Rect(3, 6, 2, 2, paper);
                if (amount >= 2)
                {
                    c.Ellipse(17, 3, 8, 8, gold);
                    c.Rect(18, 6, 6, 1, red);
                }

                if (amount >= 3)
                {
                    // A little wooden engine.
                    c.Rect(22, 10, 8, 3, green);
                    c.Rect(27, 7, 3, 3, green);
                    c.Rect(23, 13, 2, 2, ink);
                    c.Rect(28, 13, 2, 2, ink);
                }

                break;
            case ManorKeepsakeKind.Shavings:
                Color curl = ManorPalette.Hex(0xc89c62);
                for (int i = 0; i < Math.Clamp(amount, 1, 3) * 8; i++)
                {
                    int x = 3 + ((i * 11) % (w - 8));
                    int y = 2 + ((i * 7) % (h - 5));
                    c.Line(x, y, x + 2, y + ((i % 3) - 1), i % 2 == 0 ? curl : curl.Darkened(0.2f));
                    c.Set(x + 3, y + (i % 2), curl);
                }

                c.Rect(26, 10, 8, 3, woodLight);
                return;
            case ManorKeepsakeKind.OilStain:
                Color oil = new(0.04f, 0.03f, 0.05f, 0.5f);
                c.Ellipse(2, 2, 15, 8, oil);
                c.Ellipse(12, 4, 9, 6, oil);
                c.Set(22, 3, oil);
                c.Set(1, 9, oil);
                return;
            case ManorKeepsakeKind.PetBed:
                c.Ellipse(0, 1, 24, 15, cloths[1].Darkened(0.2f));
                c.Ellipse(3, 3, 18, 10, cloths[1]);
                c.Line(6, 6, 16, 10, cloths[3], 2);
                c.Ellipse(25, 6, 10, 8, iron);
                c.Ellipse(27, 7, 6, 4, amount >= 2 ? ManorPalette.Hex(0x8a5a30) : ManorPalette.Hex(0x6a90a8));
                break;
            case ManorKeepsakeKind.Hopscotch:
                Color chalk = new(0.9f, 0.9f, 0.84f, 0.6f);
                (int X, int Y)[] squares = [(8, 49), (8, 40), (3, 31), (13, 31), (8, 22), (3, 13), (13, 13), (8, 4)];
                foreach ((int x, int y) in squares)
                {
                    c.Rect(x, y, 10, 1, chalk);
                    c.Rect(x, y + 9, 10, 1, chalk);
                    c.Rect(x, y, 1, 10, chalk);
                    c.Rect(x + 9, y, 1, 10, chalk);
                    c.Rect(x + 4, y + 3, 1, 4, chalk);
                }

                c.Set(12, 1, chalk);
                c.Set(13, 2, chalk);
                return;
            case ManorKeepsakeKind.RaidDebris:
                // Spent arrows and splinters left where the fence held.
                Color scorch = new(0.05f, 0.04f, 0.03f, 0.4f);
                c.Ellipse(8, 3, 20, 10, scorch);
                for (int i = 0; i < Math.Clamp(amount, 1, 3) * 2; i++)
                {
                    int x = 2 + ((i * 13) % 28);
                    int y = 3 + ((i * 5) % 9);
                    c.Line(x, y, x + 9, y + ((i % 3) - 1), woodLight);
                    c.Set(x + 9, y + ((i % 3) - 1), iron);
                    c.Set(x, y - 1, red);
                    c.Set(x, y + 1, red);
                }

                c.Rect(30, 11, 7, 2, wood);
                c.Rect(4, 13, 5, 1, wood);
                return;
        }

        c.Outline(ink.WithAlpha(0.7f));
    }
}
