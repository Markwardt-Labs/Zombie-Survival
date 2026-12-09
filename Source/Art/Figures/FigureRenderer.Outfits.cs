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
            7 or 8 or 9 or 10 or 11 or 14 => (2.1f, 2.1f, 2.1f, 2.1f, false),
            12 => (0.5f, 0.5f, 1.1f, 1.1f, false),
            13 => (0.1f, 0.1f, 1.0f, 1.0f, false),
            23 => (0.1f, 0.1f, 1.0f, 1.0f, true),
            24 => (0.0f, 0.0f, 0.9f, 0.9f, true),
            25 => (0.6f, 0.6f, 1.4f, 1.4f, false),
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
            7 => new Color(0.05f, 0.05f, 0.06f),
            8 => new Color(0.9f, 0.9f, 0.88f),
            9 => new Color(0.26f, 0.2f, 0.14f),
            10 => new Color(0.12f, 0.12f, 0.12f),
            11 => new Color(0.18f, 0.18f, 0.2f),
            12 => new Color(0.82f, 0.74f, 0.56f),
            13 => new Color(0.92f, 0.92f, 0.94f),
            14 => new Color(0.92f, 0.92f, 0.9f),
            _ => shoes,
        };
}
