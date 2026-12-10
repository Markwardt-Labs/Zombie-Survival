namespace Markwardt.ZombieSurvival;

public static partial class BasePropArt
{
    // The bench grows as the stations around it are built: a vise bolted to the left end once the shop has a forge, a loom or an armory, then an anvil on the right and a sheet of plans on the wall once the foundry or heavy armory stands.
    private static void BenchTierParts(PixelCanvas c, int w, int h, int tier)
    {
        if (tier >= 1)
        {
            c.Rect(0, h - 25, 8, 9, ironDark);
            c.Rect(1, h - 24, 6, 3, iron.Lightened(0.15f));
            c.Rect(3, h - 20, 2, 5, iron);
            c.Rect(8, h - 21, 3, 2, iron);
        }

        if (tier >= 2)
        {
            c.Rect(w - 22, h - 22, 9, 3, iron.Lightened(0.25f));
            c.Rect(w - 21, h - 19, 7, 3, ironDark);
            c.Rect(w - 25, h - 23, 4, 2, iron.Lightened(0.25f));
            c.Rect(w - 19, h - 16, 3, 1, ironDark);
            c.Rect(29, 5, 13, 9, new Color(0.34f, 0.5f, 0.74f));
            c.Rect(31, 7, 6, 1, new Color(0.88f, 0.93f, 1f));
            c.Rect(31, 9, 9, 1, new Color(0.88f, 0.93f, 1f));
            c.Rect(31, 11, 4, 1, new Color(0.88f, 0.93f, 1f));
            c.Rect(35, 4, 1, 2, new Color(0.7f, 0.2f, 0.18f));
        }
    }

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
            case BaseProp.Wheelbarrow:
                c.Polygon([new Vector2I(4, h - 14), new Vector2I(w - 12, h - 14), new Vector2I(w - 16, h - 5), new Vector2I(8, h - 5)], green.Darkened(0.2f));
                c.Rect(4, h - 14, w - 16, 2, green);
                c.Line(w - 12, h - 12, w - 2, h - 17, wood, 2);
                c.Line(4, h - 12, 1, h - 17, wood, 2);
                c.Rect(10, h - 6, 5, 4, soil);
                c.Ellipse(w - 15, h - 8, 7, 7, ironDark);
                c.Rect(w - 12, h - 5, 2, 2, iron);
                c.Rect(4, h - 5, 2, 5, woodDark);
                c.Rect(0, h - 1, w, 1, new Color(0f, 0f, 0f, 0.25f));
                break;
            case BaseProp.SlagBucket:
                c.Polygon([new Vector2I(3, 8), new Vector2I(w - 3, 8), new Vector2I(w - 6, h - 2), new Vector2I(6, h - 2)], ironDark.Lightened(0.1f));
                c.Rect(3, 8, w - 6, 2, iron);
                c.Line(3, 8, w / 2, 1, iron, 1);
                c.Line(w - 3, 8, w / 2, 1, iron, 1);
                c.Rect(7, 10, w - 14, 4, new Color(0.16f, 0.1f, 0.08f));
                c.Rect(9, 11, 3, 2, new Color(0.9f, 0.4f, 0.12f));
                c.Rect(6, h - 3, w - 12, 1, ironDark.Darkened(0.3f));
                break;
            case BaseProp.ChopBlock:
                c.Rect(3, 10, w - 6, h - 12, wood);
                c.Ellipse(2, 7, w - 4, 8, woodLight);
                c.Ellipse(6, 9, w - 12, 4, wood.Lightened(0.1f));
                c.Rect(3, h - 4, w - 6, 2, woodDark);
                c.Rect(w / 2, 0, 2, 12, woodDark);
                c.Polygon([new Vector2I((w / 2) - 5, 1), new Vector2I((w / 2) + 1, 1), new Vector2I((w / 2) + 1, 7), new Vector2I((w / 2) - 5, 6)], iron.Lightened(0.15f));
                break;
            case BaseProp.StrawTarget:
                c.Ellipse(2, 4, w - 4, h - 8, new Color(0.7f, 0.6f, 0.3f));
                c.Ellipse(6, 8, w - 12, h - 16, cloth);
                c.Ellipse(10, 12, w - 20, h - 24, red);
                c.Ellipse(12, 16, 4, 6, cloth.Lightened(0.1f));
                c.Rect(4, h - 7, 3, 7, woodDark);
                c.Rect(w - 7, h - 7, 3, 7, woodDark);
                c.Line(9, 17, 14, 20, ironDark, 1);
                break;
            case BaseProp.WashTub:
                c.Ellipse(1, 2, w - 2, 10, ironDark.Lightened(0.1f));
                c.Ellipse(3, 3, w - 6, 6, new Color(0.34f, 0.5f, 0.62f));
                c.Rect(1, 8, w - 2, h - 12, iron);
                c.Rect(1, 8, 2, h - 12, iron.Lightened(0.2f));
                c.Rect(w - 3, 8, 2, h - 12, iron.Darkened(0.25f));
                c.Rect(1, 14, w - 2, 1, ironDark);
                c.Rect(3, h - 4, w - 6, 3, woodDark);
                c.Rect(7, 4, 5, 1, new Color(0.8f, 0.9f, 0.95f));
                break;
            case BaseProp.GateBrazier:
                c.Rect(9, h - 12, 4, 12, ironDark);
                c.Line(9, h - 2, 3, h - 1, ironDark, 1);
                c.Line(13, h - 2, 19, h - 1, ironDark, 1);
                c.Ellipse(2, 14, w - 4, 8, iron);
                c.Ellipse(4, 15, w - 8, 5, new Color(0.14f, 0.1f, 0.1f));
                c.Polygon([new Vector2I(6, 18), new Vector2I(11, 4), new Vector2I(16, 18)], new Color(0.9f, 0.44f, 0.12f));
                c.Polygon([new Vector2I(9, 18), new Vector2I(11, 9), new Vector2I(13, 18)], new Color(1f, 0.84f, 0.3f));
                break;
            case BaseProp.WaterJugs:
                for (int i = 0; i < 3; i++)
                {
                    int x = 1 + (i * 8);
                    int top = 4 + (i % 2 * 3);
                    c.Rect(x, top, 8, h - top - 1, new Color(0.5f, 0.74f, 0.86f, 0.9f));
                    c.Rect(x + 2, top - 3, 4, 3, iron);
                    c.Rect(x + 1, top + 6, 6, h - top - 8, new Color(0.3f, 0.5f, 0.66f));
                    c.Rect(x + 1, top + 1, 1, h - top - 4, new Color(0.9f, 0.96f, 1f, 0.7f));
                }

                c.Rect(0, h - 1, w, 1, new Color(0f, 0f, 0f, 0.25f));
                break;
            case BaseProp.MopBucket:
                c.Polygon([new Vector2I(2, 12), new Vector2I(w - 2, 12), new Vector2I(w - 4, h - 1), new Vector2I(4, h - 1)], new Color(0.62f, 0.6f, 0.2f));
                c.Rect(2, 12, w - 4, 2, new Color(0.8f, 0.78f, 0.3f));
                c.Rect(4, 14, w - 8, 3, new Color(0.34f, 0.5f, 0.62f));
                c.Rect(w - 8, 0, 2, 14, woodLight);
                c.Rect(w - 11, 0, 8, 3, cloth);
                c.Rect(w - 11, 3, 8, 2, cloth.Darkened(0.2f));
                break;
            case BaseProp.AmmoTins:
                for (int i = 0; i < 2; i++)
                {
                    int x = 1 + (i * 13);
                    Block(c, x, 4 + (i * 2), 12, h - 5 - (i * 2), new Color(0.32f, 0.4f, 0.26f), new Color(0.44f, 0.52f, 0.34f));
                    c.Rect(x + 4, 7 + (i * 2), 4, 1, new Color(0.9f, 0.8f, 0.3f));
                    c.Rect(x + 5, 3 + (i * 2), 2, 2, ironDark);
                }

                c.Rect(0, h - 1, w, 1, new Color(0f, 0f, 0f, 0.25f));
                break;
            case BaseProp.BootRow:
                for (int i = 0; i < 3; i++)
                {
                    int x = 2 + (i * 9);
                    Color leather = i % 2 == 0 ? new Color(0.3f, 0.2f, 0.14f) : new Color(0.2f, 0.2f, 0.24f);
                    c.Rect(x, 2, 4, 6, leather);
                    c.Rect(x, 6, 8, 4, leather.Lightened(0.1f));
                    c.Rect(x, 9, 8, 1, ironDark);
                }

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
            case BaseProp.TallyWall:
                // A slate in a plank frame with a dividing scratch; the chalk marks are drawn over it from the world.
                c.Rect(0, 0, w, h, woodDark);
                c.Rect(2, 2, w - 4, h - 4, new Color(0.17f, 0.2f, 0.19f));
                c.Rect(2, 2, w - 4, 1, new Color(0.24f, 0.27f, 0.26f));
                c.Rect(4, (h / 2) - 1, w - 8, 1, new Color(0.3f, 0.32f, 0.3f, 0.7f));
                c.Rect(w - 12, h - 4, 8, 2, cloth.Darkened(0.25f));
                break;
            case BaseProp.PinBoard:
                // Cork in a plank frame; the pinned papers are drawn over it from the world.
                c.Rect(0, 0, w, h, woodDark);
                c.Rect(2, 2, w - 4, h - 4, new Color(0.55f, 0.4f, 0.25f));
                for (int i = 0; i < 26; i++)
                {
                    int x = 3 + ((i * 17) % (w - 7));
                    int y = 3 + ((i * 11) % (h - 7));
                    c.Rect(x, y, 2, 1, i % 3 == 0 ? new Color(0.42f, 0.29f, 0.17f) : new Color(0.64f, 0.48f, 0.3f));
                }

                c.Rect(2, 2, w - 4, 1, new Color(0.4f, 0.28f, 0.18f));
                break;
            case BaseProp.MedalCase:
                // A dark wood case with a felt back and brass corners; the medals are drawn over it from the world.
                c.Rect(0, 0, w, h, woodDark);
                c.Rect(1, 1, w - 2, 1, woodDark.Lightened(0.3f));
                c.Rect(3, 3, w - 6, h - 6, new Color(0.2f, 0.08f, 0.12f));
                c.Rect(3, 3, w - 6, 1, new Color(0.11f, 0.04f, 0.07f));
                foreach (int cx in new[] { 0, w - 3 })
                {
                    foreach (int cy in new[] { 0, h - 3 })
                    {
                        c.Rect(cx, cy, 3, 3, new Color(0.78f, 0.62f, 0.26f));
                    }
                }

                c.Rect((w / 2) - 2, h - 3, 4, 2, new Color(0.78f, 0.62f, 0.26f));
                break;
        }
    }
}
