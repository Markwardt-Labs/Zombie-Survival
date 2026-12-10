namespace Markwardt.ZombieSurvival;

/// <summary>The growths the dead of later campaign groups carry (<see cref="CampaignHideRules"/>), drawn as small sprites over the figure so no new figure frames are painted.</summary>
public static class HideGrowthArt
{
    /// <summary>The number of different growth textures.</summary>
    public static readonly int Variants = 4;

    private static readonly Color vein = new(0.24f, 0.02f, 0.36f);

    private static readonly Color bruise = new(0.62f, 0.2f, 0.66f);

    private static readonly Color rind = new(0.12f, 0.08f, 0.07f);

    private static readonly Color crust = new(0.36f, 0.27f, 0.2f);

    private static readonly Color horn = new(0.8f, 0.74f, 0.56f);

    /// <summary>Paints one growth: 0 and 2 are branching dark veins, 1 and 3 are gnarls of hide with horny points, 3 the larger.</summary>
    public static PixelCanvas Paint(int variant)
    {
        switch (variant % Variants)
        {
            case 0:
                {
                    PixelCanvas c = new(6, 8);
                    c.Line(3, 7, 2, 3, vein, 1);
                    c.Line(2, 3, 1, 0, vein, 1);
                    c.Line(2, 4, 5, 1, vein, 1);
                    c.Set(0, 2, bruise);
                    c.Set(4, 5, bruise);
                    c.Set(3, 6, bruise);
                    return c;
                }

            case 2:
                {
                    PixelCanvas c = new(9, 7);
                    c.Line(0, 1, 4, 3, vein, 1);
                    c.Line(4, 3, 8, 2, vein, 1);
                    c.Line(4, 3, 5, 6, vein, 1);
                    c.Line(2, 2, 2, 5, vein, 1);
                    c.Set(6, 0, bruise);
                    c.Set(6, 1, vein);
                    c.Set(3, 3, bruise);
                    return c;
                }

            default:
                {
                    bool big = variant % Variants == 3;
                    int w = big ? 9 : 7;
                    int h = big ? 9 : 7;
                    PixelCanvas c = new(w, h);
                    c.Rect(1, 2, w - 2, h - 3, rind);
                    c.Rect(2, 1, w - 4, h - 1, rind);
                    c.Rect(2, 3, w - 4, h - 5, crust);
                    c.Set(0, 1, horn);
                    c.Set(1, 2, horn);
                    c.Set(3, 0, horn);
                    c.Set(3, 1, horn);
                    c.Set(0, h - 3, horn);
                    c.Set(w - 3, 3, horn);
                    if (big)
                    {
                        c.Set(6, 0, horn);
                        c.Set(6, 1, horn);
                        c.Set(1, h - 4, horn);
                        c.Set(4, 5, horn);
                    }

                    return c;
                }
        }
    }
}
