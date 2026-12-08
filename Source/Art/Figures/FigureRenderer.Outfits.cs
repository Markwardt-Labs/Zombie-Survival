namespace Markwardt.ZombieSurvival;

internal sealed partial class FigureRenderer
{
    // District outfits change how far sleeves and trouser legs reach and which shoes a zombie wears; the colors and worn pieces come from the look.
    private static (float SleeveN, float SleeveF, float LegN, float LegF, bool Barefoot) OutfitCut(int outfit, float sleeveN, float sleeveF, float legN, float legF, bool barefoot)
        => outfit switch
        {
            1 => (0.4f, 0.4f, 2.1f, 2.1f, false),
            2 or 4 or 5 or 6 => (2.1f, 2.1f, 2.1f, 2.1f, false),
            3 => (1.0f, 1.0f, 2.1f, 2.1f, false),
            _ => (sleeveN, sleeveF, legN, legF, barefoot),
        };

    private static Color OutfitShoes(int outfit, Color shoes)
        => outfit switch
        {
            1 => new Color(0.74f, 0.74f, 0.7f),
            2 => new Color(0.09f, 0.09f, 0.1f),
            3 => new Color(0.3f, 0.2f, 0.12f),
            4 => new Color(0.1f, 0.1f, 0.14f),
            5 => new Color(0.2f, 0.14f, 0.1f),
            6 => new Color(0.07f, 0.07f, 0.08f),
            _ => shoes,
        };
}
