namespace Markwardt.ZombieSurvival;

/// <summary>Paints the one thing each survivor keeps beside them, as it is and as it looks once their favour was done (lit, filled, mended or tied up). Every picture is 22 by 22 with its foot on the bottom row.</summary>
public static class BelongingArt
{
    /// <summary>The width and height of every picture.</summary>
    public static readonly int Size = 22;

    private static readonly Color ink = new(0.08f, 0.07f, 0.09f);

    private static readonly Color wood = new(0.52f, 0.35f, 0.2f);

    private static readonly Color steel = new(0.55f, 0.57f, 0.62f);

    private static readonly Color paper = new(0.9f, 0.86f, 0.72f);

    private static readonly Color red = new(0.74f, 0.2f, 0.16f);

    private static readonly Color green = new(0.28f, 0.58f, 0.27f);

    private static readonly Color blue = new(0.24f, 0.4f, 0.7f);

    private static readonly Color brass = new(0.83f, 0.66f, 0.25f);

    private static readonly Color leather = new(0.4f, 0.23f, 0.15f);

    private static readonly Color glow = new(1f, 0.87f, 0.45f);

    private static readonly Dictionary<(Belonging, bool), ImageTexture> cache = [];

    /// <summary>Returns the picture of a belonging, painted once.</summary>
    public static ImageTexture Texture(Belonging thing, bool done)
    {
        if (!cache.TryGetValue((thing, done), out ImageTexture? texture))
        {
            texture = Paint(thing, done).ToTexture();
            cache[(thing, done)] = texture;
        }

        return texture;
    }

    /// <summary>Paints a belonging.</summary>
    public static PixelCanvas Paint(Belonging thing, bool done)
    {
        PixelCanvas c = new(Size, Size);
        switch (thing)
        {
            case Belonging.Radio:
                c.Bevel(3, 12, 16, 9, wood);
                c.Ellipse(5, 14, 6, 6, ink);
                c.Rect(12, 14, 5, 3, done ? glow : ink);
                c.Rect(13, 18, 1, 1, brass);
                c.Rect(16, 18, 1, 1, brass);
                c.Line(15, 12, 19, 3, steel);
                break;
            case Belonging.Photograph:
                c.Bevel(5, 8, 12, 13, brass);
                c.Rect(7, 10, 8, 9, paper);
                c.Rect(8, 13, 2, 6, blue);
                c.Rect(11, 12, 3, 7, red);
                c.Rect(8, 11, 2, 2, leather);
                c.Rect(12, 10, 2, 2, leather);
                if (done)
                {
                    c.Line(7, 10, 14, 18, steel.WithAlpha(0.7f));
                }
                else
                {
                    c.Line(8, 10, 11, 14, Colors.White);
                    c.Line(11, 14, 9, 18, Colors.White);
                }

                break;
            case Belonging.CookingPot:
                c.Rect(5, 19, 12, 2, leather);
                c.Bevel(4, 11, 14, 8, steel.Darkened(0.35f));
                c.Rect(3, 10, 16, 2, steel);
                c.Rect(1, 12, 3, 2, ink);
                c.Rect(18, 12, 3, 2, ink);
                if (done)
                {
                    c.Rect(5, 9, 12, 1, new Color(0.7f, 0.42f, 0.18f));
                    c.Line(8, 7, 9, 3, Colors.White.WithAlpha(0.6f));
                    c.Line(13, 6, 12, 2, Colors.White.WithAlpha(0.6f));
                }
                else
                {
                    c.Rect(9, 8, 4, 2, steel.Darkened(0.2f));
                }

                break;
            case Belonging.Toolbox:
                c.Bevel(3, 13, 16, 8, red);
                c.Rect(3, 15, 16, 1, red.Darkened(0.4f));
                c.Rect(10, 15, 2, 2, brass);
                c.Frame(7, 9, 8, 5, steel);
                if (done)
                {
                    c.Line(5, 12, 3, 5, wood, 2);
                    c.Rect(1, 4, 6, 3, steel);
                }

                break;
            case Belonging.Drawing:
                c.Bevel(4, 15, 14, 6, wood);
                c.Rect(5, 4, 12, 11, paper);
                c.Ellipse(13, 5, 4, 4, brass);
                c.Frame(7, 9, 3, 3, ink);
                c.Line(8, 12, 8, 14, ink);
                c.Rect(12, 11, 2, 2, red);
                c.Line(12, 14, 12, 13, red);
                c.Rect(5, 14, 12, 1, green);
                if (done)
                {
                    c.Bevel(7, 16, 8, 3, brass);
                    c.Rect(9, 17, 4, 1, red);
                }

                break;
            case Belonging.Boots:
                foreach (int x in (int[])[3, 12])
                {
                    c.Bevel(x + 1, 10, 5, 8, leather);
                    c.Bevel(x + 1, 17, 8, 3, leather);
                    c.Rect(x + 1, 20, 8, 1, ink);
                    c.Rect(x + 3, 12, 2, 1, paper);
                    c.Rect(x + 3, 14, 2, 1, paper);
                    if (done)
                    {
                        c.Rect(x + 1, 18, 8, 1, steel);
                    }
                }

                if (!done)
                {
                    c.Line(17, 19, 21, 21, leather.Lightened(0.2f));
                }

                break;
            case Belonging.Guitar:
                c.Ellipse(5, 11, 11, 10, wood.Lightened(0.12f));
                c.Ellipse(7, 8, 7, 7, wood.Lightened(0.12f));
                c.Ellipse(9, 14, 3, 3, ink);
                c.Line(11, 10, 17, 1, leather, 2);
                c.Rect(16, 0, 4, 3, leather.Darkened(0.2f));
                c.Line(8, 19, 16, 3, paper.WithAlpha(0.75f));
                if (done)
                {
                    c.Line(10, 19, 17, 4, brass);
                }

                break;
            case Belonging.Birdcage:
                c.Rect(4, 19, 14, 2, brass.Darkened(0.2f));
                for (int x = 5; x <= 17; x += 3)
                {
                    c.Line(x, 8, x, 19, brass);
                }

                c.Line(5, 8, 11, 3, brass);
                c.Line(11, 3, 17, 8, brass);
                c.Rect(10, 1, 3, 2, brass);
                c.Rect(5, 13, 13, 1, brass.Darkened(0.3f));
                c.Ellipse(8, done ? 9 : 15, 6, 4, glow);
                c.Rect(13, done ? 10 : 16, 2, 1, red);
                c.Rect(11, done ? 10 : 16, 1, 1, ink);
                if (done)
                {
                    c.Ellipse(13, 17, 3, 2, green);
                }

                break;
            case Belonging.Suitcase:
                c.Bevel(3, 10, 16, 11, leather.Lightened(0.15f));
                c.Rect(6, 10, 2, 11, leather.Darkened(0.2f));
                c.Rect(14, 10, 2, 11, leather.Darkened(0.2f));
                c.Rect(10, 13, 3, 3, blue);
                if (done)
                {
                    c.Frame(8, 6, 7, 5, paper);
                    c.Line(3, 17, 18, 17, paper);
                }
                else
                {
                    c.Line(8, 9, 12, 7, ink);
                }

                break;
            case Belonging.Knitting:
                c.Bevel(4, 14, 14, 7, wood.Darkened(0.1f));
                c.Ellipse(5, 9, 7, 7, red);
                c.Ellipse(11, 10, 6, 6, blue);
                c.Line(9, 14, 18, 3, steel);
                c.Line(12, 14, 20, 7, steel);
                if (done)
                {
                    c.Rect(1, 15, 3, 6, red);
                    c.Rect(1, 17, 3, 2, paper);
                    c.Rect(4, 14, 5, 2, green);
                }

                break;
            case Belonging.Chessboard:
                c.Bevel(3, 17, 16, 4, wood);
                for (int x = 4; x < 18; x += 4)
                {
                    c.Rect(x, 16, 2, 1, paper);
                    c.Rect(x + 2, 16, 2, 1, ink);
                }

                c.Rect(6, 11, 2, 5, paper);
                c.Ellipse(5, 9, 4, 3, paper);
                c.Rect(13, 12, 2, 4, ink);
                c.Rect(12, 10, 4, 2, ink);
                if (done)
                {
                    c.Rect(18, 12, 3, 4, blue);
                    c.Line(19, 10, 20, 8, Colors.White.WithAlpha(0.6f));
                }

                break;
            case Belonging.ViolinCase:
                c.Ellipse(2, 13, 11, 8, ink.Lightened(0.14f));
                c.Rect(11, 15, 8, 4, ink.Lightened(0.14f));
                c.Rect(18, 16, 3, 2, ink.Lightened(0.14f));
                c.Line(3, 17, 19, 17, leather);
                if (done)
                {
                    c.Rect(9, 13, 2, 8, brass);
                }
                else
                {
                    c.Rect(8, 12, 3, 2, brass);
                    c.Line(8, 11, 14, 9, ink.Lightened(0.3f));
                }

                break;
            case Belonging.BikeWheel:
                c.Ellipse(2, 3, 18, 18, ink);
                for (int y = 5; y < 19; y++)
                {
                    for (int x = 4; x < 18; x++)
                    {
                        if (((x - 11f) * (x - 11f)) + ((y - 12f) * (y - 12f)) < 46f)
                        {
                            c.Put(x, y, new Color(0f, 0f, 0f, 0f));
                        }
                    }
                }

                c.Line(5, 6, 17, 18, steel);
                c.Line(17, 6, 5, 18, steel);
                c.Line(11, 5, 11, 19, steel);
                c.Line(4, 12, 18, 12, steel);
                c.Ellipse(9, 10, 5, 5, brass);
                if (done)
                {
                    c.Line(13, 12, 19, 18, red);
                    c.Ellipse(17, 17, 5, 5, glow);
                }

                break;
            case Belonging.SeedTray:
                c.Bevel(2, 16, 18, 5, wood.Darkened(0.2f));
                c.Rect(3, 15, 16, 2, leather.Darkened(0.2f));
                foreach (int x in (int[])[5, 9, 13, 17])
                {
                    c.Line(x, 14, x, done ? 9 : 13, done ? green : green.Mixed(brass, 0.6f));
                    if (done)
                    {
                        c.Rect(x - 2, 9, 2, 2, green.Lightened(0.15f));
                        c.Rect(x + 1, 10, 2, 2, green);
                    }
                }

                break;
            case Belonging.RecipeTin:
                c.Bevel(4, 12, 14, 9, blue.Lightened(0.15f));
                c.Rect(4, 15, 14, 3, paper);
                c.Rect(6, 16, 9, 1, red);
                c.Rect(3, 10, 16, 2, steel);
                if (done)
                {
                    c.Rect(7, 4, 7, 6, paper);
                    c.Rect(8, 5, 5, 1, ink);
                    c.Rect(8, 7, 4, 1, ink);
                }

                break;
            case Belonging.DoctorBag:
                c.Bevel(3, 12, 16, 9, leather.Darkened(0.15f));
                c.Frame(7, 8, 8, 5, leather);
                c.Rect(3, 13, 16, 1, brass);
                c.Rect(9, 15, 4, 4, paper);
                c.Rect(10, 15, 2, 4, red);
                c.Rect(9, 16, 4, 2, red);
                if (done)
                {
                    c.Bevel(18, 15, 3, 6, paper);
                    c.Rect(18, 14, 3, 1, blue);
                }

                break;
            case Belonging.Typewriter:
                c.Bevel(3, 15, 16, 6, ink.Lightened(0.22f));
                for (int x = 5; x < 18; x += 2)
                {
                    c.Rect(x, 17, 1, 1, paper);
                    c.Rect(x + 1, 19, 1, 1, paper);
                }

                c.Rect(4, 12, 14, 3, ink.Lightened(0.1f));
                c.Rect(7, done ? 4 : 8, 8, done ? 8 : 4, paper);
                if (done)
                {
                    c.Rect(8, 6, 6, 1, leather);
                    c.Rect(8, 8, 5, 1, leather);
                    c.Rect(8, 10, 6, 1, leather);
                }

                break;
            case Belonging.Camera:
                c.Bevel(4, 17, 14, 4, wood);
                c.Bevel(5, 9, 12, 8, ink.Lightened(0.2f));
                c.Rect(7, 7, 4, 2, steel);
                c.Ellipse(8, 10, 7, 7, steel);
                c.Ellipse(10, 12, 3, 3, blue.Darkened(0.4f));
                c.Rect(15, 10, 1, 1, done ? glow : ink);
                if (done)
                {
                    c.Rect(1, 15, 4, 5, paper);
                    c.Rect(2, 16, 2, 2, blue);
                }

                break;
            case Belonging.Teapot:
                c.Ellipse(5, 11, 11, 10, blue);
                c.Rect(8, 9, 5, 2, blue.Lightened(0.2f));
                c.Rect(10, 8, 1, 1, paper);
                c.Line(15, 14, 19, 11, blue, 2);
                c.Frame(2, 13, 4, 5, blue);
                c.Rect(7, 15, 7, 1, paper);
                c.Bevel(17, 17, 4, 4, paper);
                if (done)
                {
                    c.Bevel(0, 18, 4, 3, paper);
                    c.Line(10, 6, 11, 2, Colors.White.WithAlpha(0.6f));
                }

                break;
            case Belonging.FishingRod:
                c.Bevel(3, 16, 8, 5, steel.Darkened(0.1f));
                c.Line(6, 20, 19, 2, wood, 2);
                c.Ellipse(7, 14, 4, 4, brass);
                if (done)
                {
                    c.Line(19, 2, 19, 15, paper.WithAlpha(0.8f));
                    c.Rect(18, 15, 3, 2, red);
                }
                else
                {
                    c.Line(19, 2, 20, 5, paper.WithAlpha(0.8f));
                }

                break;
            case Belonging.ButtonJar:
                c.Bevel(6, 9, 10, 12, new Color(0.7f, 0.84f, 0.86f, 0.8f));
                c.Rect(8, 18, 2, 2, red);
                c.Rect(11, 17, 2, 2, blue);
                c.Rect(13, 19, 2, 1, brass);
                c.Rect(9, 15, 2, 2, green);
                c.Rect(12, 13, 2, 2, paper);
                c.Rect(8, 12, 2, 2, leather);
                c.Rect(7, 7, 8, 2, done ? brass : steel);
                if (done)
                {
                    c.Rect(6, 8, 10, 1, steel.Lightened(0.2f));
                }
                else
                {
                    c.Line(8, 7, 11, 9, ink);
                    c.Rect(17, 20, 2, 1, red);
                    c.Rect(3, 20, 2, 1, blue);
                }

                break;
            case Belonging.SewingMachine:
                c.Rect(3, 17, 16, 2, wood);
                c.Line(5, 19, 5, 21, ink);
                c.Line(17, 19, 17, 21, ink);
                c.Bevel(13, 8, 4, 9, ink.Lightened(0.2f));
                c.Bevel(5, 8, 10, 3, ink.Lightened(0.2f));
                c.Rect(6, 11, 2, 4, ink.Lightened(0.2f));
                c.Ellipse(16, 8, 4, 4, brass);
                if (done)
                {
                    c.Rect(2, 15, 9, 2, red);
                    c.Rect(1, 16, 3, 4, red);
                }

                break;
            case Belonging.Telescope:
                c.Line(11, 12, 5, 21, wood);
                c.Line(11, 12, 16, 21, wood);
                c.Line(11, 12, 11, 21, wood.Darkened(0.2f));
                c.Line(3, 14, 19, 5, brass, 3);
                c.Rect(18, 3, 3, 4, brass.Darkened(0.3f));
                c.Rect(2, 13, 2, 3, ink);
                if (done)
                {
                    c.Rect(7, 16, 9, 2, paper.Darkened(0.2f));
                }

                break;
            case Belonging.Globe:
                c.Rect(7, 19, 8, 2, wood);
                c.Line(11, 16, 11, 19, brass, 2);
                c.Ellipse(5, 5, 12, 12, blue);
                c.Rect(8, 7, 4, 3, green);
                c.Rect(10, 10, 3, 4, green);
                c.Rect(13, 8, 2, 2, green);
                c.Line(done ? 11 : 15, 3, done ? 11 : 7, 18, brass.WithAlpha(0.8f));
                break;
            case Belonging.RecordPlayer:
                c.Bevel(2, 15, 15, 6, wood);
                c.Ellipse(3, 12, 12, 5, ink);
                c.Ellipse(7, 13, 4, 2, red);
                c.Line(13, 11, 15, 8, steel);
                c.Polygon([new Vector2I(14, 9), new Vector2I(21, 2), new Vector2I(21, 11)], brass);
                if (done)
                {
                    c.Rect(19, 3, 3, 8, paper.Darkened(0.1f));
                    c.Rect(3, 6, 2, 2, ink);
                    c.Line(5, 7, 5, 3, ink);
                }

                break;
            case Belonging.PottedPlant:
                c.Polygon([new Vector2I(6, 14), new Vector2I(16, 14), new Vector2I(14, 21), new Vector2I(8, 21)], new Color(0.7f, 0.36f, 0.22f));
                c.Rect(5, 13, 12, 2, new Color(0.8f, 0.44f, 0.27f));
                if (done)
                {
                    c.Line(11, 13, 11, 4, green);
                    c.Ellipse(4, 5, 7, 4, green.Lightened(0.15f));
                    c.Ellipse(11, 3, 7, 4, green);
                    c.Ellipse(11, 9, 7, 4, green.Lightened(0.1f));
                    c.Ellipse(5, 10, 6, 3, green);
                }
                else
                {
                    Color dry = green.Mixed(leather, 0.55f);
                    c.Line(11, 13, 12, 7, dry);
                    c.Ellipse(4, 11, 7, 3, dry);
                    c.Ellipse(12, 8, 6, 3, dry);
                    c.Ellipse(14, 12, 6, 3, dry);
                }

                break;
            case Belonging.Books:
                c.Bevel(4, 18, 14, 3, red);
                c.Bevel(5, 15, 13, 3, blue);
                c.Bevel(3, 12, 14, 3, green);
                c.Bevel(6, 9, 11, 3, leather);
                c.Rect(8, 10, 1, 4, paper);
                if (done)
                {
                    c.Rect(18, 17, 3, 4, steel);
                    c.Ellipse(17, 12, 5, 5, glow);
                }

                break;
            case Belonging.MantelClock:
                c.Bevel(3, 18, 16, 3, wood.Darkened(0.2f));
                c.Ellipse(5, 6, 12, 12, wood);
                c.Rect(5, 12, 12, 6, wood);
                c.Ellipse(7, 8, 8, 8, paper);
                c.Line(11, 12, 11, 9, ink);
                c.Line(11, 12, done ? 14 : 8, done ? 12 : 14, ink);
                c.Rect(10, 4, 2, 2, brass);
                if (!done)
                {
                    c.Line(18, 20, 20, 17, steel);
                }

                break;
            case Belonging.DogBowl:
                c.Polygon([new Vector2I(5, 15), new Vector2I(17, 15), new Vector2I(19, 21), new Vector2I(3, 21)], red);
                c.Rect(5, 15, 12, 2, steel.Darkened(0.2f));
                c.Line(2, 8, 6, 14, leather);
                c.Ellipse(0, 5, 5, 5, leather);
                c.Ellipse(1, 6, 3, 3, new Color(0f, 0f, 0f, 0.4f));
                if (done)
                {
                    c.Ellipse(7, 12, 8, 4, leather.Lightened(0.15f));
                    c.Rect(9, 13, 4, 1, paper);
                }

                break;
            case Belonging.ToyBear:
                c.Ellipse(7, 12, 9, 9, brass.Darkened(0.15f));
                c.Ellipse(7, 5, 9, 8, brass);
                c.Ellipse(6, 4, 4, 4, brass);
                c.Ellipse(13, 4, 4, 4, brass);
                c.Ellipse(9, 9, 5, 3, paper);
                c.Rect(9, 7, 1, 1, ink);
                c.Rect(13, 7, 1, 1, ink);
                c.Ellipse(5, 18, 5, 3, brass);
                c.Ellipse(13, 18, 5, 3, brass);
                c.Ellipse(15, 12, 4, 6, brass);
                if (done)
                {
                    c.Ellipse(4, 12, 4, 6, brass);
                    c.Rect(8, 12, 7, 2, red);
                }
                else
                {
                    c.Ellipse(2, 18, 5, 3, brass);
                    c.Rect(6, 13, 2, 1, paper);
                }

                break;
            case Belonging.LunchPail:
                c.Bevel(4, 12, 14, 9, steel);
                c.Ellipse(4, 8, 14, 8, steel.Lightened(0.1f));
                c.Rect(4, 12, 14, 1, ink);
                c.Frame(8, 5, 6, 4, ink.Lightened(0.25f));
                c.Rect(10, 14, 2, 2, brass);
                if (done)
                {
                    c.Ellipse(17, 15, 5, 6, brass);
                    c.Rect(17, 15, 4, 2, steel.Lightened(0.2f));
                }

                break;
            case Belonging.Easel:
                c.Line(5, 21, 10, 1, wood);
                c.Line(17, 21, 12, 1, wood);
                c.Bevel(4, 4, 14, 11, paper);
                c.Rect(5, 11, 12, 3, steel.Darkened(0.3f));
                c.Rect(6, 7, 4, 4, brass.Darkened(0.2f));
                c.Rect(11, 6, 5, 5, blue.Darkened(0.1f));
                c.Rect(3, 15, 16, 1, wood.Darkened(0.2f));
                if (done)
                {
                    c.Rect(6, 7, 4, 1, red);
                    c.Rect(11, 8, 5, 1, red);
                    c.Rect(13, 12, 1, 2, red);
                }

                break;
            case Belonging.MapRolls:
                c.Bevel(3, 15, 16, 6, leather);
                foreach (int x in (int[])[5, 9, 13])
                {
                    c.Bevel(x, 5 + (x % 4), 3, 11 - (x % 4), paper);
                    c.Rect(x, 5 + (x % 4), 3, 1, brass);
                    if (done)
                    {
                        c.Rect(x, 11, 3, 1, red);
                    }
                }

                if (!done)
                {
                    c.Rect(17, 19, 4, 2, paper.Darkened(0.15f));
                }

                break;
            case Belonging.Trophy:
                Color metal = done ? brass.Lightened(0.15f) : brass.Mixed(steel.Darkened(0.4f), 0.65f);
                c.Bevel(6, 17, 10, 4, wood.Darkened(0.2f));
                c.Rect(10, 13, 2, 4, metal);
                c.Polygon([new Vector2I(6, 5), new Vector2I(16, 5), new Vector2I(13, 13), new Vector2I(9, 13)], metal);
                c.Frame(3, 6, 4, 5, metal);
                c.Frame(15, 6, 4, 5, metal);
                if (done)
                {
                    c.Rect(8, 6, 1, 4, Colors.White);
                }

                break;
            case Belonging.Lantern:
                c.Frame(7, 3, 8, 6, steel.Darkened(0.2f));
                c.Rect(6, 8, 10, 2, ink.Lightened(0.2f));
                c.Rect(7, 10, 8, 8, done ? glow : blue.Darkened(0.5f));
                c.Line(7, 10, 7, 18, ink.Lightened(0.25f));
                c.Line(14, 10, 14, 18, ink.Lightened(0.25f));
                c.Rect(10, 12, 2, 4, done ? red : ink);
                c.Bevel(5, 18, 12, 3, ink.Lightened(0.2f));
                break;
            default:
                c.Ellipse(3, 10, 16, 11, leather.Lightened(0.2f));
                c.Rect(4, 12, 14, 4, leather);
                c.Line(5, 12, 11, 4, leather.Darkened(0.2f));
                c.Line(11, 4, 17, 12, leather.Darkened(0.2f));
                c.Rect(9, 14, 4, 3, brass);
                c.Rect(6, 8, 5, 4, paper);
                c.Rect(12, 9, 5, 3, paper.Darkened(0.1f));
                if (done)
                {
                    c.Line(4, 18, 17, 18, paper);
                    c.Line(7, 16, 9, 20, paper);
                    c.Line(12, 16, 14, 20, paper);
                }
                else
                {
                    c.Line(15, 17, 19, 20, paper);
                }

                break;
        }

        c.Outline(ink);
        return c;
    }
}
