namespace Markwardt.ZombieSurvival;

public static partial class BasePropArt
{
    // What the specialists keep at the base, each small and standing on its own legs so a crowded base still has room for it.
    private static void PaintRig(PixelCanvas c, BaseProp prop, int w, int h)
    {
        Color amber = new(0.82f, 0.52f, 0.16f);
        Color tag = new(0.94f, 0.92f, 0.84f);
        switch (prop)
        {
            case BaseProp.DoseRack:
                // Two shelves of amber bottles, every one with a written paper label, and a clipboard of dates.
                c.Rect(2, h - 9, 3, 9, woodDark);
                c.Rect(w - 5, h - 9, 3, 9, woodDark);
                c.Rect(0, 0, w, h - 8, woodDark.Darkened(0.15f));
                c.Frame(0, 0, w, h - 8, wood);
                for (int shelf = 0; shelf < 2; shelf++)
                {
                    int y = 13 + (shelf * 15);
                    c.Rect(1, y, w - 2, 2, woodLight);
                    for (int i = 0; i < 4; i++)
                    {
                        int x = 3 + (i * 6);
                        c.Rect(x, y - 8, 4, 8, amber);
                        c.Rect(x + 1, y - 10, 2, 2, ironDark);
                        c.Rect(x, y - 5, 4, 3, tag);
                        c.Set(x + 1, y - 4, ironDark);
                    }
                }

                c.Rect(w - 8, 3, 6, 9, tag);
                c.Rect(w - 7, 2, 4, 2, iron);
                c.Rect(w - 7, 6, 4, 1, ironDark);
                c.Rect(w - 7, 8, 4, 1, ironDark);
                c.Rect(w - 7, 10, 3, 1, ironDark);
                break;
            case BaseProp.ColdRig:
                // A crate lined with foil, a fan wired to a coil and frost round the lid.
                c.Rect(2, 10, w - 4, h - 10, wood);
                c.Frame(2, 10, w - 4, h - 10, woodDark);
                c.Rect(2, 8, w - 4, 4, new Color(0.78f, 0.84f, 0.9f));
                for (int x = 4; x < w - 4; x += 4)
                {
                    c.Rect(x, 12, 2, 2 + (x % 3), new Color(0.86f, 0.95f, 1f));
                }

                c.Ellipse(6, 18, 13, 13, ironDark);
                c.Line(12, 20, 12, 29, iron, 2);
                c.Line(8, 24, 17, 24, iron, 2);
                c.Rect(22, 18, 6, 12, new Color(0.62f, 0.36f, 0.16f));
                for (int y = 19; y < 30; y += 3)
                {
                    c.Rect(21, y, 8, 1, new Color(0.9f, 0.6f, 0.3f));
                }

                c.Line(25, 18, 20, 2, red, 1);
                c.Line(20, 2, 30, 0, red, 1);
                break;
            case BaseProp.ChargeShelf:
                // Taped sticks on a shelf, a reel of fuse cord and a plunger box.
                int top = h - 8;
                c.Rect(0, top - 5, w, 3, woodLight);
                c.Rect(3, top - 2, 3, h - top + 2, woodDark);
                c.Rect(w - 6, top - 2, 3, h - top + 2, woodDark);
                for (int i = 0; i < 4; i++)
                {
                    c.Rect(2 + (i * 4), top - 18, 3, 13, red);
                    c.Rect(3 + (i * 4), top - 21, 1, 3, tag);
                }

                c.Rect(2, top - 13, 15, 2, ironDark);
                c.Ellipse(19, top - 17, 12, 12, new Color(0.75f, 0.62f, 0.2f));
                c.Ellipse(23, top - 13, 4, 4, woodDark);
                c.Rect(32, top - 13, 8, 8, ironDark);
                c.Rect(35, top - 20, 2, 7, iron);
                c.Rect(32, top - 22, 8, 2, red);
                c.Line(25, top - 17, 14, 2, new Color(0.75f, 0.62f, 0.2f), 1);
                c.Line(14, 2, 4, top - 21, new Color(0.75f, 0.62f, 0.2f), 1);
                break;
            default:
                // A street map with chalk arrows, pins and red thread between them.
                int board = h - 12;
                c.Line(8, board - 2, 3, h - 1, woodDark, 2);
                c.Line(w - 9, board - 2, w - 4, h - 1, woodDark, 2);
                c.Rect(0, 0, w, board, woodDark);
                c.Rect(2, 2, w - 4, board - 4, new Color(0.8f, 0.74f, 0.56f));
                for (int x = 9; x < w - 4; x += 10)
                {
                    c.Rect(x, 3, 1, board - 6, new Color(0.6f, 0.54f, 0.4f));
                }

                for (int y = 9; y < board - 4; y += 8)
                {
                    c.Rect(3, y, w - 6, 1, new Color(0.6f, 0.54f, 0.4f));
                }

                c.Line(7, board - 7, 17, 17, red, 1);
                c.Line(17, 17, 29, 20, red, 1);
                c.Line(29, 20, 35, 6, red, 1);
                foreach ((int x, int y) in new[] { (7, board - 7), (17, 17), (29, 20), (35, 6) })
                {
                    c.Rect(x - 1, y - 1, 3, 3, red.Darkened(0.2f));
                    c.Set(x, y - 1, tag);
                }

                foreach ((int x, int y) in new[] { (12, 7), (24, 12), (33, 26) })
                {
                    c.Line(x - 3, y, x + 2, y, ironDark, 1);
                    c.Line(x + 2, y, x, y - 2, ironDark, 1);
                    c.Line(x + 2, y, x, y + 2, ironDark, 1);
                }

                break;
        }
    }
}
