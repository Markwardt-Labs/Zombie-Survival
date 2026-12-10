namespace Markwardt.ZombieSurvival;

public static partial class ManorKeepsakeArt
{
    private static void PaintYard(PixelCanvas c, ManorKeepsakeKind kind, int amount, int look)
    {
        int w = c.Width;
        int h = c.Height;
        switch (kind)
        {
            case ManorKeepsakeKind.FlowerBox:
                // A narrow window gets a narrow box, centred in the same picture.
                int from = look == 1 ? 4 : 1;
                Plank(c, from, h - 5, w - (from * 2), 4);
                for (int x = from + 1; x < w - from - 2; x += 3)
                {
                    int tall = Math.Clamp(amount, 1, 3) + ((x * 7) % 2);
                    c.Rect(x, h - 5 - tall, 2, tall, x % 2 == 0 ? ManorPalette.Leaf : ManorPalette.LeafLight);
                    if (amount >= 3)
                    {
                        c.Rect(x, h - 7 - tall, 2, 2, ((x / 3) % 3) switch { 0 => red, 1 => gold, _ => paper });
                    }
                }

                break;
            case ManorKeepsakeKind.CampBanner:
                Color flag = look switch { 0 => ManorPalette.Hex(0x8a2e28), 1 => ManorPalette.Hex(0x3a3a44), 2 => ManorPalette.Hex(0x7a6a2c), _ => ManorPalette.Hex(0x2e5a56) };
                c.Rect(1, 1, w - 2, 2, brass);
                c.Polygon([new(2, 3), new(w - 3, 3), new(w - 3, h - 4), new(w - 6, h - 7), new(w / 2, h - 2), new(2, h - 6)], flag);
                c.Rect(5, 7, 5, 5, bone);
                c.Set(6, 9, ink);
                c.Set(8, 9, ink);
                c.Line(3, 15, 11, 5, flag.Darkened(0.4f));
                break;
            case ManorKeepsakeKind.WindowBoards:
                // Boards nailed across, with the dark of the broken glass between them.
                c.Rect(5, 3, w - 10, h - 5, ManorPalette.Hex(0x14141c));
                for (int i = 0; i < 4; i++)
                {
                    int y = 3 + (i * 7);
                    c.Polygon([new(1, y + (i % 2)), new(w - 2, y + 1 - (i % 2)), new(w - 2, y + 5 - (i % 2)), new(1, y + 4 + (i % 2))], i % 2 == 0 ? wood : woodLight);
                    c.Set(3, y + 2, ink);
                    c.Set(w - 5, y + 3, ink);
                }

                break;
            case ManorKeepsakeKind.GateHelmet:
                Color shell = look == 0 ? ManorPalette.Hex(0x6a3a2a) : ManorPalette.Hex(0x4a4a52);
                c.Ellipse(2, 2, 12, 12, shell);
                c.Rect(2, 8, 12, 4, shell);
                c.Rect(4, 8, 8, 2, ink);
                c.Rect(7, 1, 2, 5, red);
                c.Rect(1, 11, 14, 2, shell.Darkened(0.3f));
                break;
            case ManorKeepsakeKind.Woodpile:
                Color bark = ManorPalette.Hex(0x5a3a24);
                for (int row = 0; row < Math.Clamp(amount, 1, 3) + 1; row++)
                {
                    int count = 5 - (row / 2);
                    for (int i = 0; i < count; i++)
                    {
                        int x = 2 + (row * 2) + (i * 7);
                        int y = h - 8 - (row * 6);
                        c.Ellipse(x, y, 7, 7, bark);
                        c.Ellipse(x + 1, y + 1, 5, 5, ManorPalette.Hex(0xb89060));
                        c.Set(x + 3, y + 3, bark);
                    }
                }

                break;
            case ManorKeepsakeKind.Handcart:
                Color sack = ManorPalette.Hex(0x9a845c);
                for (int i = 0; i < Math.Clamp(amount, 1, 3); i++)
                {
                    c.Ellipse(6 + (i * 8), 6 - ((i % 2) * 3), 11, 12, i % 2 == 0 ? sack : sack.Darkened(0.2f));
                }

                Plank(c, 3, 14, 30, 6);
                c.Line(32, 16, w - 3, 9, woodDark, 2);
                c.Ellipse(8, 15, 12, 12, ironDark);
                c.Ellipse(11, 18, 6, 6, woodLight);
                c.Rect(13, 20, 2, 2, ink);
                c.Rect(28, 19, 2, h - 20, woodDark);
                break;
            case ManorKeepsakeKind.Signpost:
                c.Rect((w / 2) - 2, 3, 4, h - 4, woodDark);
                c.Rect((w / 2) - 2, 3, 1, h - 4, wood);
                for (int i = 0; i < Math.Clamp(amount, 1, 4); i++)
                {
                    int y = 4 + (i * 9);
                    bool east = i % 2 == 0;
                    List<Vector2I> board = east
                        ? [new(7, y), new(27, y), new(32, y + 3), new(27, y + 7), new(7, y + 7)]
                        : [new(26, y), new(6, y), new(1, y + 3), new(6, y + 7), new(26, y + 7)];
                    c.Polygon(board, east ? woodLight : wood);
                    c.Rect(11, y + 2, 11, 1, paper);
                    c.Rect(11, y + 4, 7, 1, paper);
                }

                break;
            case ManorKeepsakeKind.BootBench:
                Plank(c, 2, 7, w - 4, 3);
                c.Rect(4, 10, 2, h - 11, woodDark);
                c.Rect(w - 6, 10, 2, h - 11, woodDark);

                // One pair of boots for each person at home, under the bench, and a lantern on top.
                for (int i = 0; i < Math.Min(amount, 5); i++)
                {
                    int x = 7 + (i * 7);
                    Color hide = i % 2 == 0 ? leather : ironDark;
                    foreach (int boot in new[] { x, x + 3 })
                    {
                        c.Rect(boot, h - 9, 2, 7, hide);
                        c.Rect(boot, h - 4, 3, 3, hide);
                        c.Rect(boot, h - 9, 2, 1, woodLight);
                    }
                }

                c.Rect(8, 2, 5, 5, ManorPalette.GlowDim);
                c.Rect(9, 3, 3, 3, ManorPalette.GlowWarm);
                c.Rect(8, 1, 5, 1, ironDark);
                break;
        }

        c.Outline(ink);
    }
}
