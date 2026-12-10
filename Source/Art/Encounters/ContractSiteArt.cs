namespace Markwardt.ZombieSurvival;

/// <summary>Paints what stands at the site of a contract job (<see cref="ContractSiteLook"/>), foot at the bottom middle. The kinds that wait at a spot show the wait: their picture takes a stage from 0 (just begun) to 3 (nearly done).</summary>
public static class ContractSiteArt
{
    /// <summary>The highest stage of a waiting picture.</summary>
    public static readonly int Stages = 3;

    private static readonly Color ink = new(0.1f, 0.08f, 0.1f);

    private static readonly Color wood = new(0.46f, 0.31f, 0.18f);

    private static readonly Color iron = new(0.24f, 0.24f, 0.28f);

    private static readonly Color brass = new(0.78f, 0.62f, 0.24f);

    private static readonly Color chalk = new(0.9f, 0.92f, 0.88f);

    private static readonly Color canvasCloth = new(0.42f, 0.46f, 0.3f);

    private static readonly Color flame = new(1f, 0.72f, 0.28f);

    /// <summary>Returns whether a look is painted here; a bag, a nest and a wreck are street props.</summary>
    public static bool Paints(ContractSiteLook look)
        => look is not (ContractSiteLook.Satchel or ContractSiteLook.Sandbags or ContractSiteLook.Wreck);

    /// <summary>Returns where the lantern or the candles of a look shine from, in its picture, and how far, or null for a dark one.</summary>
    public static (Vector2 At, float Radius)? LightOf(ContractSiteLook look)
        => look switch
        {
            ContractSiteLook.BeatPost => (new Vector2(16f, 17f), 100f),
            ContractSiteLook.Candles => (new Vector2(18f, 20f), 84f),
            _ => null,
        };

    /// <summary>Paints the picture of a look at a stage.</summary>
    public static PixelCanvas Paint(ContractSiteLook look, int stage = 0)
    {
        stage = Math.Clamp(stage, 0, Stages);
        PixelCanvas picture = look switch
        {
            ContractSiteLook.Flag => ContractArt.SurveyFlag(),
            ContractSiteLook.Spyglass => Spyglass(),
            ContractSiteLook.BeatPost => BeatPost(),
            ContractSiteLook.CanvassBoard => CanvassBoard(),
            ContractSiteLook.CookPot => CookPot(),
            ContractSiteLook.Stool => Stool(stage),
            ContractSiteLook.Candles => Candles(stage),
            ContractSiteLook.CrateSeat => CrateSeat(stage),
            ContractSiteLook.DigSite => DigSite(),
            ContractSiteLook.TarpBundle => TarpBundle(),
            ContractSiteLook.Pantry => Pantry(),
            _ => throw new ArgumentOutOfRangeException(nameof(look)),
        };
        if (look != ContractSiteLook.Flag)
        {
            picture.Outline(ink);
        }

        return picture;
    }

    private static PixelCanvas Spyglass()
    {
        PixelCanvas c = new(32, 36);
        c.Line(15, 15, 8, 33, wood, 2);
        c.Line(17, 15, 24, 33, wood, 2);
        c.Line(16, 15, 17, 31, wood.Darkened(0.3f), 2);
        c.Line(6, 14, 24, 8, brass, 3);
        c.Line(22, 9, 29, 6, brass.Darkened(0.25f), 5);
        c.Line(3, 15, 7, 14, iron, 3);
        c.Set(29, 5, new Color(0.7f, 0.86f, 0.96f));
        c.Rect(15, 12, 4, 3, iron);
        // A chalk arrow on the ground points down the route.
        c.Rect(2, 34, 12, 1, chalk);
        c.Line(14, 34, 11, 32, chalk, 1);
        c.Line(14, 34, 11, 35, chalk, 1);
        return c;
    }

    private static PixelCanvas BeatPost()
    {
        PixelCanvas c = new(24, 46);
        c.Rect(7, 4, 4, 40, wood);
        c.Rect(7, 4, 1, 40, wood.Lightened(0.2f));
        c.Rect(6, 2, 6, 2, wood.Darkened(0.2f));
        c.Rect(10, 8, 9, 2, iron);
        c.Rect(16, 10, 1, 2, iron);
        c.Rect(13, 12, 7, 2, iron);
        c.Rect(14, 14, 5, 6, flame);
        c.Rect(15, 15, 3, 3, new Color(1f, 0.93f, 0.66f));
        c.Rect(13, 20, 7, 2, iron);
        c.Rect(3, 22, 12, 9, brass);
        c.Frame(3, 22, 12, 9, brass.Darkened(0.35f));
        c.Rect(5, 25, 8, 1, ink);
        c.Rect(5, 28, 6, 1, ink);
        c.Rect(4, 44, 11, 2, iron.Lightened(0.2f));
        return c;
    }

    private static PixelCanvas CanvassBoard()
    {
        PixelCanvas c = new(30, 32);
        c.Line(5, 6, 2, 30, wood, 2);
        c.Line(23, 6, 27, 30, wood, 2);
        Color slate = new(0.16f, 0.22f, 0.2f);
        c.Rect(3, 3, 24, 21, slate);
        c.Frame(3, 3, 24, 21, wood.Lightened(0.15f));
        // Three little houses, each marked: somebody home, nobody, not yet knocked.
        for (int i = 0; i < 3; i++)
        {
            int x = 6 + (i * 7);
            c.Line(x, 10, x + 2, 7, chalk, 1);
            c.Line(x + 2, 7, x + 5, 10, chalk, 1);
            c.Frame(x, 10, 6, 5, chalk);
        }

        c.Line(7, 19, 8, 20, new Color(0.5f, 0.9f, 0.5f), 1);
        c.Line(8, 20, 11, 17, new Color(0.5f, 0.9f, 0.5f), 1);
        c.Line(14, 17, 17, 20, new Color(0.95f, 0.45f, 0.4f), 1);
        c.Line(17, 17, 14, 20, new Color(0.95f, 0.45f, 0.4f), 1);
        c.Rect(22, 18, 2, 1, chalk);
        c.Set(23, 19, chalk);
        c.Set(22, 20, chalk);
        c.Rect(7, 24, 5, 1, chalk);
        return c;
    }

    private static PixelCanvas CookPot()
    {
        PixelCanvas c = new(32, 34);
        c.Line(15, 2, 3, 31, wood, 2);
        c.Line(17, 2, 28, 31, wood, 2);
        c.Rect(15, 1, 3, 3, iron);
        c.Line(16, 3, 16, 13, iron.Lightened(0.2f), 1);
        c.Line(11, 17, 16, 12, iron.Lightened(0.2f), 1);
        c.Line(21, 17, 16, 12, iron.Lightened(0.2f), 1);
        c.Ellipse(9, 15, 15, 12, iron);
        c.Rect(9, 16, 15, 2, iron.Lightened(0.25f));
        c.Rect(11, 19, 2, 4, iron.Lightened(0.15f));
        c.Line(20, 16, 26, 9, new Color(0.7f, 0.72f, 0.76f), 1);
        c.Rect(7, 31, 19, 2, new Color(0.45f, 0.44f, 0.42f));
        c.Line(10, 30, 20, 31, wood.Darkened(0.4f), 2);
        c.Line(22, 30, 13, 31, wood.Darkened(0.55f), 2);
        c.Set(15, 30, new Color(0.85f, 0.4f, 0.2f));
        return c;
    }

    private static PixelCanvas Stool(int stage)
    {
        PixelCanvas c = new(34, 24);
        c.Line(6, 10, 18, 21, iron.Lightened(0.15f), 2);
        c.Line(18, 10, 6, 21, iron.Lightened(0.15f), 2);
        c.Rect(4, 8, 17, 3, canvasCloth);
        c.Rect(4, 8, 17, 1, canvasCloth.Lightened(0.2f));
        // Binoculars on the seat.
        c.Rect(7, 3, 4, 5, iron);
        c.Rect(13, 3, 4, 5, iron);
        c.Rect(11, 4, 2, 2, iron);
        c.Set(8, 3, new Color(0.6f, 0.8f, 0.95f));
        c.Set(14, 3, new Color(0.6f, 0.8f, 0.95f));
        c.Rect(23, 13, 5, 9, new Color(0.6f, 0.64f, 0.7f));
        c.Rect(24, 11, 3, 2, new Color(0.75f, 0.2f, 0.18f));
        c.Rect(24, 15, 1, 5, chalk);
        // One more empty tin for every third of the watch.
        for (int i = 0; i < stage; i++)
        {
            int x = i switch { 0 => 29, 1 => 2, _ => 20 };
            c.Rect(x, 18, 3, 4, new Color(0.66f, 0.68f, 0.72f));
            c.Rect(x, 19, 3, 2, new Color(0.72f, 0.32f, 0.22f));
        }

        return c;
    }

    private static PixelCanvas Candles(int stage)
    {
        PixelCanvas c = new(36, 28);
        c.Rect(12, 4, 13, 15, wood.Lightened(0.1f));
        c.Rect(14, 6, 9, 11, new Color(0.8f, 0.72f, 0.58f));
        c.Rect(17, 8, 3, 3, new Color(0.4f, 0.3f, 0.26f));
        c.Rect(15, 12, 7, 5, new Color(0.34f, 0.28f, 0.34f));
        c.Line(12, 4, 16, 8, new Color(0.12f, 0.1f, 0.12f), 2);
        int[] places = [3, 10, 23, 29];
        int[] heights = [7, 5, 6, 8];
        for (int i = 0; i < places.Length; i++)
        {
            int x = places[i];
            int top = 26 - heights[i];
            c.Rect(x, top, 4, heights[i], new Color(0.62f, 0.78f, 0.82f, 0.9f));
            c.Rect(x + 1, top + 2, 2, heights[i] - 3, new Color(0.93f, 0.89f, 0.78f));
            // The first is lit when the vigil begins and one more with every third of it.
            if (i <= stage)
            {
                c.Rect(x + 1, top - 3, 2, 3, flame);
                c.Set(x + 1, top - 4, new Color(1f, 0.95f, 0.7f));
                c.Set(x + 1, top - 1, new Color(1f, 0.95f, 0.7f));
            }
            else
            {
                c.Set(x + 1, top - 1, ink);
            }
        }

        c.Rect(14, 24, 8, 2, new Color(0.86f, 0.5f, 0.55f));
        c.Set(16, 23, new Color(0.96f, 0.68f, 0.7f));
        c.Set(20, 23, new Color(0.96f, 0.9f, 0.6f));
        return c;
    }

    private static PixelCanvas CrateSeat(int stage)
    {
        PixelCanvas c = new(30, 28);
        Color milk = new(0.24f, 0.4f, 0.58f);
        c.Rect(4, 15, 18, 11, milk);
        c.Rect(4, 15, 18, 2, milk.Lightened(0.22f));
        for (int x = 7; x < 20; x += 5)
        {
            c.Rect(x, 19, 3, 5, milk.Darkened(0.45f));
        }

        c.Rect(7, 4, 5, 11, new Color(0.36f, 0.5f, 0.34f));
        c.Rect(8, 2, 3, 2, new Color(0.7f, 0.72f, 0.74f));
        c.Rect(7, 8, 5, 2, new Color(0.7f, 0.72f, 0.74f));
        // A mug is set down for every third of the watch.
        for (int i = 0; i <= Math.Min(stage, 2); i++)
        {
            int x = i == 0 ? 15 : i == 1 ? 22 : 1;
            int y = i == 0 ? 11 : 22;
            c.Rect(x, y, 4, 4, new Color(0.8f, 0.8f, 0.76f));
            c.Rect(x, y, 4, 1, new Color(0.35f, 0.2f, 0.12f));
            c.Set(x + 4, y + 1, new Color(0.8f, 0.8f, 0.76f));
        }

        return c;
    }

    private static PixelCanvas DigSite()
    {
        PixelCanvas c = new(38, 34);
        Color stone = new(0.58f, 0.57f, 0.55f);
        Color soil = new(0.34f, 0.23f, 0.15f);
        c.Ellipse(14, 25, 20, 8, soil);
        c.Speckle(17, 27, 14, 4, soil, 31, 0.5f, 0.2f);
        c.Polygon([new(2, 30), new(13, 22), new(18, 25), new(8, 33)], stone);
        c.Line(2, 30, 8, 32, stone.Darkened(0.3f), 1);
        c.Line(7, 26, 12, 29, chalk, 1);
        c.Line(12, 26, 7, 29, chalk, 1);
        // A spade stood in the loose earth.
        c.Line(27, 8, 24, 24, wood, 2);
        c.Rect(24, 5, 8, 2, wood.Darkened(0.2f));
        c.Polygon([new(20, 22), new(28, 24), new(26, 29), new(21, 28)], iron.Lightened(0.25f));
        c.Rect(31, 28, 4, 3, stone.Darkened(0.15f));
        c.Rect(15, 30, 3, 2, stone);
        return c;
    }

    private static PixelCanvas TarpBundle()
    {
        PixelCanvas c = new(36, 26);
        Color tarp = new(0.22f, 0.36f, 0.5f);
        Color rope = new(0.78f, 0.68f, 0.42f);
        c.Polygon([new(2, 24), new(5, 13), new(13, 8), new(24, 10), new(31, 15), new(33, 24)], tarp);
        c.Line(5, 13, 13, 8, tarp.Lightened(0.28f), 1);
        c.Line(13, 8, 24, 10, tarp.Lightened(0.2f), 1);
        c.Line(9, 11, 12, 24, rope, 1);
        c.Line(22, 10, 20, 24, rope, 1);
        c.Line(3, 18, 32, 18, rope, 1);
        // Loot poking out and the looter's tag sprayed on a stick.
        c.Rect(25, 20, 6, 4, new Color(0.7f, 0.6f, 0.3f));
        c.Rect(27, 19, 2, 1, iron);
        c.Rect(32, 4, 1, 20, wood);
        c.Rect(27, 3, 8, 6, new Color(0.8f, 0.76f, 0.66f));
        c.Line(28, 4, 33, 7, new Color(0.8f, 0.14f, 0.12f), 1);
        c.Line(33, 4, 28, 7, new Color(0.8f, 0.14f, 0.12f), 1);
        return c;
    }

    private static PixelCanvas Pantry()
    {
        PixelCanvas c = new(36, 28);
        c.Rect(3, 13, 28, 13, wood);
        c.Rect(3, 13, 28, 2, wood.Lightened(0.22f));
        c.Rect(3, 19, 28, 1, wood.Darkened(0.35f));
        c.Rect(5, 15, 2, 11, wood.Darkened(0.2f));
        c.Rect(27, 15, 2, 11, wood.Darkened(0.2f));
        Color[] jars = [new(0.8f, 0.24f, 0.2f), new(0.9f, 0.6f, 0.16f), new(0.4f, 0.62f, 0.24f), new(0.52f, 0.2f, 0.42f)];
        for (int i = 0; i < jars.Length; i++)
        {
            int x = 5 + (i * 6);
            c.Rect(x, 6, 5, 7, jars[i]);
            c.Rect(x, 5, 5, 1, new Color(0.84f, 0.82f, 0.74f));
            c.Rect(x + 1, 4, 3, 1, new Color(0.7f, 0.68f, 0.6f));
            c.Rect(x + 1, 7, 1, 4, jars[i].Lightened(0.4f));
        }

        Color sack = new(0.64f, 0.54f, 0.36f);
        c.Polygon([new(20, 9), new(31, 7), new(35, 25), new(27, 26), new(25, 17), new(19, 14)], sack);
        c.Line(24, 10, 28, 24, sack.Darkened(0.25f), 1);
        c.Line(20, 9, 31, 7, sack.Lightened(0.2f), 1);
        c.Rect(10, 21, 10, 4, new Color(0.88f, 0.84f, 0.7f));
        c.Rect(11, 22, 8, 1, ink);
        return c;
    }
}
