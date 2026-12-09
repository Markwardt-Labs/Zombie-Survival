namespace Markwardt.ZombieSurvival;

internal sealed partial class FigureRenderer
{
    /// <summary>The first garment id of round eleven.</summary>
    public static readonly int FirstEleventhGarment = 41;

    // Round eleven garments: 41 fisherman's sweater, 42 denim jacket, 43 hospital gown, 44 overalls, 45 rain slicker, 46 flannel shirt, 47 monk's habit, 48 varsity jacket, 49 sundress, 50 puffer jacket, 51 tartan blanket shawl.
    private static bool EleventhSkirt(int vest)
        => vest is 43 or 45 or 47 or 49;

    private static bool EleventhSleeves(int vest)
        => vest is 41 or 42 or 45 or 46 or 47 or 48 or 50;

    private static Color EleventhColor(int vest)
        => vest switch
        {
            41 => new Color(0.88f, 0.84f, 0.74f),
            42 => new Color(0.26f, 0.38f, 0.6f),
            43 => new Color(0.66f, 0.8f, 0.86f),
            44 => new Color(0.28f, 0.4f, 0.6f),
            45 => new Color(0.92f, 0.78f, 0.14f),
            46 => new Color(0.72f, 0.2f, 0.18f),
            47 => new Color(0.42f, 0.3f, 0.2f),
            48 => new Color(0.5f, 0.14f, 0.2f),
            49 => new Color(0.9f, 0.82f, 0.5f),
            50 => new Color(0.9f, 0.48f, 0.14f),
            _ => new Color(0.2f, 0.4f, 0.3f),
        };

    private Color EleventhTorso(int g, float t, float w, Color main, Color dark, Color white)
        => g switch
        {
            // Cable knit: braided ridges and a rolled neck.
            41 => t > 0.88f ? main.Lightened(0.1f) : (((int)(w * 7f) + (int)(t * 6f)) % 3 == 0 ? main.Darkened(0.16f) : (t < 0.1f ? main.Darkened(0.2f) : main)),
            // Denim with a seam down the front and a pocket flap.
            42 => w > 0.28f && w < 0.36f ? dark : (w > -0.2f && w < 0.12f && t > 0.5f && t < 0.58f ? dark : (t > 0.9f ? main.Lightened(0.12f) : main)),
            // A gown ties at the back: pale with a darker open neck and tie.
            43 => t > 0.86f ? dark : (w < -0.55f && t > 0.3f && t < 0.4f ? white : (t < 0.1f ? main.Darkened(0.12f) : main)),
            // Bib overalls: straps over a shirt, a pocket on the bib.
            44 => w > -0.1f && w < 0.4f && t > 0.4f && t < 0.9f ? (t > 0.52f && t < 0.62f ? new Color(0.9f, 0.9f, 0.86f) : main) : (t > 0.74f && w > -0.3f ? main : (t < 0.7f ? main : look.Shirt)),
            // A slicker has a hood ring and a bright seam.
            45 => t > 0.86f ? main.Darkened(0.28f) : (w > 0.3f && w < 0.4f ? new Color(0.14f, 0.14f, 0.16f) : main),
            // Flannel checks.
            46 => (((int)((w + 1f) * 5f)) + ((int)(t * 9f))) % 2 == 0 ? main : new Color(0.12f, 0.1f, 0.1f).Mixed(main, 0.3f),
            // A habit with a rope belt and a plain cowl.
            47 => t > 0.86f ? main.Darkened(0.3f) : (t > 0.24f && t < 0.32f ? new Color(0.86f, 0.8f, 0.64f) : main),
            // Varsity: a cream stripe at the waist and a letter on the chest.
            48 => t < 0.12f ? white.Darkened(0.1f) : (w > 0.1f && w < 0.46f && t > 0.55f && t < 0.7f ? white : (t > 0.9f ? white.Darkened(0.1f) : main)),
            // A floral sundress on thin straps.
            49 => w > -0.1f && t > 0.04f && t < 0.9f ? (t > 0.82f ? main.Darkened(0.2f) : (((int)(t * 11f) * 5) + ((int)((w + 1f) * 6f) * 3)) % 7 == 0 ? new Color(0.8f, 0.3f, 0.4f) : main) : default,
            // A puffer: quilted bands.
            50 => (int)(t * 9f) % 3 == 0 ? main.Darkened(0.22f) : (t > 0.9f ? main.Lightened(0.1f) : main),
            _ => ((int)(t * 8f) + (int)((w + 1f) * 4f)) % 3 == 0 ? new Color(0.14f, 0.14f, 0.12f) : main,
        };

    // Round eleven hats, stamped rows like the older ones: 27 woolly bobble hat, 28 bucket hat, 29 sailor's cap, 30 hair net, 31 surgical cap, 32 paper crown.
    private void DrawEleventhAccessory(FigureBuffer b, Func<float, float, Vector2> w, Action<float, float, float, Color> row)
    {
        switch (look.Accessory)
        {
            case 27:
                Color wool = new(0.78f, 0.22f, 0.24f);
                row(-6.6f, -1.4f, 1.4f, new Color(0.94f, 0.92f, 0.86f));
                row(-5.6f, -3.6f, 3.6f, wool);
                row(-4.6f, -4.6f, 4.6f, wool.Shadowed(0.1f));
                row(-3.7f, -4.9f, 4.9f, new Color(0.94f, 0.92f, 0.86f));
                break;
            case 28:
                Color canvas = new(0.8f, 0.74f, 0.52f);
                row(-5.6f, -3f, 3f, canvas.Lightened(0.1f));
                row(-4.7f, -4f, 4.4f, canvas);
                row(-3.9f, -6.4f, 7.6f, canvas.Shadowed(0.2f));
                row(-3.2f, -6f, 7f, canvas.Shadowed(0.4f));
                break;
            case 29:
                Color white = new(0.92f, 0.92f, 0.88f);
                row(-5.6f, -3f, 3f, white);
                row(-4.7f, -4.6f, 4.6f, white);
                row(-3.8f, -5f, 5f, white.Shadowed(0.12f));
                row(-3.2f, -5f, 5f, new Color(0.14f, 0.2f, 0.38f));
                b.Stamp(w(0f, -3.2f), new Color(0.86f, 0.7f, 0.22f));
                break;
            case 30:
                Color net = new(0.86f, 0.86f, 0.9f);
                row(-5.4f, -3.4f, 3.4f, net.Shadowed(0.1f));
                row(-4.6f, -4.5f, 4.5f, net);
                row(-3.8f, -4.8f, 4.8f, net.Shadowed(0.15f));
                break;
            case 31:
                Color scrub = new(0.3f, 0.66f, 0.68f);
                row(-5.6f, -3.4f, 3.4f, scrub.Lightened(0.1f));
                row(-4.7f, -4.6f, 4.6f, scrub);
                row(-3.8f, -4.9f, 4.9f, scrub.Shadowed(0.15f));
                row(-3.0f, -4.4f, -2.6f, scrub.Shadowed(0.3f));
                break;
            default:
                Color gold = new(0.92f, 0.76f, 0.2f);
                row(-6.6f, -3.8f, -3f, gold);
                row(-6.6f, -0.4f, 0.4f, gold);
                row(-6.6f, 3f, 3.8f, gold);
                row(-5.4f, -4.4f, 4.4f, gold.Shadowed(0.1f));
                row(-4.6f, -4.6f, 4.6f, gold.Shadowed(0.25f));
                b.Stamp(w(0f, -5.2f), new Color(0.8f, 0.2f, 0.2f));
                break;
        }
    }
}
