namespace Markwardt.ZombieSurvival;

/// <summary>Painters for the props of a safehouse: a made up camp bed with a green cross flag and a stenciled supply crate.</summary>
internal static class SafehouseDecor
{
    /// <summary>Maps prop ids to their painters.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator>> Painters = new()
    {
        ["safe_bed"] = SafeBed,
        ["supply_cache"] = SupplyCache,
    };

    private static void SafeBed(PixelCanvas c, RandomNumberGenerator r)
    {
        Color wood = new(0.5f, 0.34f, 0.2f);
        Color blanket = new(0.22f, 0.66f, 0.56f);
        Color sheet = new(0.86f, 0.82f, 0.7f);
        c.Ellipse(1, 14, 54, 8, new Color(0f, 0f, 0f, 0.28f));
        c.Rect(3, 4, 50, 13, wood.Shadowed(0.2f));
        c.Rect(3, 4, 50, 2, wood);
        c.Rect(4, 6, 48, 9, sheet);
        c.Rect(4, 6, 48, 1, sheet.Lightened(0.15f));
        c.Rect(6, 7, 13, 6, new Color(0.93f, 0.9f, 0.8f));
        c.Rect(6, 7, 13, 1, Colors.White);
        c.Rect(21, 6, 29, 9, blanket);
        c.Rect(21, 6, 29, 2, blanket.Lightened(0.2f));
        c.Rect(21, 13, 29, 2, blanket.Shadowed(0.25f));
        for (int x = 24; x < 49; x += 6)
        {
            c.Rect(x, 8, 2, 5, blanket.Shadowed(0.12f));
        }

        c.Rect(3, 15, 2, 4, wood.Shadowed(0.35f));
        c.Rect(51, 15, 2, 4, wood.Shadowed(0.35f));
        c.Rect(30, 0, 1, 5, new Color(0.35f, 0.3f, 0.26f));
        c.Rect(31, 0, 6, 4, new Color(0.3f, 0.62f, 0.38f));
        c.Rect(33, 1, 2, 2, Colors.White);
        c.Rect(32, 1, 4, 1, Colors.White);
    }

    private static void SupplyCache(PixelCanvas c, RandomNumberGenerator r)
    {
        Color olive = new(0.34f, 0.42f, 0.28f);
        Color band = new(0.22f, 0.27f, 0.18f);
        c.Rect(1, 6, 32, 22, olive);
        c.Rect(1, 6, 32, 3, olive.Lightened(0.22f));
        c.Rect(1, 25, 32, 3, band);
        c.Rect(0, 8, 2, 18, band);
        c.Rect(32, 8, 2, 18, band);
        c.Rect(1, 12, 32, 1, band);
        c.Rect(1, 21, 32, 1, band);
        c.Rect(14, 14, 6, 6, Colors.White);
        c.Rect(16, 13, 2, 8, Colors.White);
        c.Rect(15, 16, 4, 2, new Color(0.78f, 0.16f, 0.14f));
        c.Rect(16, 15, 2, 4, new Color(0.78f, 0.16f, 0.14f));
        c.Rect(5, 10, 3, 2, new Color(0.7f, 0.62f, 0.3f));
        c.Rect(26, 10, 3, 2, new Color(0.7f, 0.62f, 0.3f));
        c.Rect(3, 2, 28, 4, new Color(0.9f, 0.85f, 0.7f));
        c.Rect(5, 0, 6, 3, new Color(0.9f, 0.85f, 0.7f).Shadowed(0.1f));
        c.Rect(22, 1, 7, 2, new Color(0.72f, 0.2f, 0.18f));
    }
}
