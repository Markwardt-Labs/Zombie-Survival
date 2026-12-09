namespace Markwardt.ZombieSurvival;

public static partial class BasePropArt
{
    private static void PaintDecor(PixelCanvas c, BaseProp prop, int w, int h)
    {
        switch (prop)
        {
            case BaseProp.PotRail:
                c.Rect(0, 2, w, 2, ironDark);
                for (int i = 0; i < 4; i++)
                {
                    int x = 4 + (i * 9);
                    c.Rect(x + 3, 4, 1, 3 + (i % 2 * 2), iron);
                    c.Rect(x, 7 + (i % 2 * 2), 8, 7 - (i % 2), i % 2 == 0 ? ironDark.Lightened(0.15f) : new Color(0.55f, 0.36f, 0.2f));
                    c.Rect(x, 7 + (i % 2 * 2), 8, 1, iron.Lightened(0.2f));
                }

                c.Rect(0, 2, 1, 6, woodDark);
                c.Rect(w - 1, 2, 1, 6, woodDark);
                break;
            case BaseProp.CoalBin:
                Block(c, 1, h - 14, w - 2, 14, woodDark, wood);
                c.Polygon([new Vector2I(3, h - 14), new Vector2I(8, h - 20), new Vector2I(16, h - 23), new Vector2I(24, h - 19), new Vector2I(w - 3, h - 14)], new Color(0.1f, 0.1f, 0.12f));
                c.Rect(10, h - 21, 3, 2, new Color(0.3f, 0.3f, 0.34f));
                c.Rect(19, h - 19, 2, 2, new Color(0.26f, 0.26f, 0.3f));
                c.Rect(1, h - 6, w - 2, 1, woodDark.Darkened(0.3f));
                break;
            case BaseProp.WoodStack:
                for (int row = 0; row < 3; row++)
                {
                    int count = 4 - row;
                    for (int i = 0; i < count; i++)
                    {
                        int x = 2 + (row * 4) + (i * 7);
                        int y = h - 8 - (row * 7);
                        c.Rect(x, y, 7, 7, (i + row) % 2 == 0 ? wood : woodLight.Darkened(0.1f));
                        c.Rect(x + 2, y + 2, 3, 3, woodLight.Lightened(0.15f));
                        c.Frame(x, y, 7, 7, woodDark);
                    }
                }

                c.Rect(0, h - 1, w, 1, new Color(0f, 0f, 0f, 0.25f));
                break;
            case BaseProp.PinMap:
                c.Rect(0, 0, w, h, woodDark);
                c.Rect(2, 2, w - 4, h - 4, new Color(0.82f, 0.78f, 0.62f));
                c.Line(4, 8, 16, 12, new Color(0.45f, 0.4f, 0.3f), 1);
                c.Line(16, 12, 28, 6, new Color(0.45f, 0.4f, 0.3f), 1);
                c.Line(10, 20, 30, 22, new Color(0.38f, 0.5f, 0.6f), 1);
                for (int i = 0; i < 4; i++)
                {
                    c.Rect(6 + (i * 8), 6 + ((i * 5) % 14), 2, 2, i % 2 == 0 ? red : new Color(0.9f, 0.8f, 0.3f));
                }

                c.Line(10, 8, 26, 22, red, 1);
                break;
            case BaseProp.MedCabinet:
                c.Rect(0, 0, w, h, cloth.Darkened(0.1f));
                c.Frame(0, 0, w, h, ironDark);
                c.Rect(2, 2, w - 4, h - 4, cloth);
                c.Rect(w / 2 - 1, 6, 3, 14, red);
                c.Rect(w / 2 - 6, 11, 13, 3, red);
                c.Rect(w - 6, h / 2, 2, 3, iron);
                c.Rect(0, h - 3, w, 3, new Color(0f, 0f, 0f, 0.2f));
                break;
            case BaseProp.Scarecrow:
                c.Rect(10, 14, 3, h - 14, woodDark);
                c.Rect(1, 18, w - 2, 3, wood);
                c.Rect(6, 20, 11, 14, new Color(0.46f, 0.38f, 0.28f));
                c.Rect(6, 20, 11, 2, new Color(0.56f, 0.48f, 0.36f));
                c.Rect(8, 6, 8, 8, new Color(0.78f, 0.7f, 0.5f));
                c.Rect(9, 9, 2, 2, ironDark);
                c.Rect(13, 9, 2, 2, ironDark);
                c.Rect(5, 4, 14, 3, new Color(0.38f, 0.3f, 0.18f));
                c.Rect(8, 1, 8, 4, new Color(0.38f, 0.3f, 0.18f));
                c.Rect(0, 20, 2, 5, new Color(0.7f, 0.62f, 0.3f));
                c.Rect(w - 2, 20, 2, 5, new Color(0.7f, 0.62f, 0.3f));
                c.Rect(7, h - 2, 9, 2, new Color(0f, 0f, 0f, 0.25f));
                break;
            case BaseProp.DogBowl:
                c.Ellipse(1, 2, w - 2, h - 3, ironDark);
                c.Ellipse(3, 3, w - 6, h - 6, new Color(0.35f, 0.5f, 0.62f));
                c.Rect(5, 4, 3, 1, new Color(0.7f, 0.82f, 0.9f));
                break;
            case BaseProp.RosterBoard:
                c.Rect(0, 0, w, h, woodDark);
                c.Rect(2, 2, w - 4, h - 4, new Color(0.14f, 0.22f, 0.18f));
                for (int i = 0; i < 4; i++)
                {
                    c.Rect(5, 6 + (i * 5), 10 + ((i * 7) % 12), 1, cloth);
                    c.Rect(w - 10, 6 + (i * 5), 4, 1, i % 2 == 0 ? new Color(0.9f, 0.8f, 0.4f) : cloth.Darkened(0.2f));
                }

                c.Rect(4, h - 5, 10, 2, cloth.Darkened(0.1f));
                break;
        }
    }
}
