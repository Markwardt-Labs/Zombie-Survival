namespace Markwardt.ZombieSurvival;

/// <summary>The small icons of the menu, painted in code: one per tab and a few for statuses. Icons are 16 pixels wide, drawn light on dark so they can be tinted.</summary>
public static class MenuIcons
{
    private static readonly Color Line = new(0.05f, 0.04f, 0.035f);

    private static readonly Color Light = new(0.93f, 0.86f, 0.7f);

    private static readonly Color Mid = new(0.72f, 0.62f, 0.45f);

    private static readonly Color Shade = new(0.46f, 0.38f, 0.28f);

    private static readonly Color Rusty = new(0.78f, 0.38f, 0.2f);

    private static readonly Dictionary<string, Texture2D> cache = [];

    /// <summary>Returns the icon of a tab.</summary>
    public static Texture2D Of(MenuTab tab)
        => Named(tab.ToString().ToLowerInvariant());

    /// <summary>Returns an icon by name: a tab name in lowercase, or heart, bolt, shield, clock, skull, drop, star, sun, moon, cloud.</summary>
    public static Texture2D Named(string name)
    {
        if (!cache.TryGetValue(name, out Texture2D? texture))
        {
            PixelCanvas canvas = new(16, 16);
            Paint(canvas, name);
            canvas.Outline(Line, true);
            texture = canvas.ToTexture();
            cache[name] = texture;
        }

        return texture;
    }

    private static void Paint(PixelCanvas c, string name)
    {
        switch (name)
        {
            case "character":
                c.Ellipse(5, 1, 6, 7, Light);
                c.Ellipse(6, 3, 4, 4, Mid);
                c.Ellipse(2, 9, 12, 12, Mid);
                c.Ellipse(3, 9, 10, 8, Light);
                c.Rect(7, 8, 2, 2, Shade);
                break;
            case "inventory":
                c.Rect(3, 5, 10, 10, Mid);
                c.Rect(3, 5, 10, 4, Light);
                c.Rect(3, 9, 10, 1, Shade);
                c.Rect(7, 8, 2, 3, Rusty);
                c.Rect(5, 11, 6, 3, Shade);
                c.Rect(6, 2, 4, 3, Mid);
                c.Rect(7, 3, 2, 2, Shade);
                break;
            case "crafting":
                c.Line(3, 13, 10, 6, Shade, 3);
                c.Line(3, 13, 10, 6, Rusty, 1);
                c.Rect(8, 1, 7, 5, Light);
                c.Rect(8, 5, 7, 1, Mid);
                c.Rect(13, 1, 2, 5, Mid);
                break;
            case "skills" or "star":
                c.Polygon([new Vector2I(8, 1), new Vector2I(10, 6), new Vector2I(15, 6), new Vector2I(11, 9), new Vector2I(13, 14), new Vector2I(8, 11), new Vector2I(3, 14), new Vector2I(5, 9), new Vector2I(1, 6), new Vector2I(6, 6)], Light);
                c.Rect(7, 6, 2, 4, Mid);
                break;
            case "journal":
                c.Rect(3, 1, 10, 14, Rusty.Darkened(0.2f));
                c.Rect(4, 1, 9, 14, Rusty);
                c.Rect(3, 1, 2, 14, Rusty.Darkened(0.35f));
                c.Rect(6, 4, 5, 1, Light);
                c.Rect(6, 6, 5, 1, Mid);
                c.Rect(6, 8, 4, 1, Mid);
                c.Rect(10, 11, 2, 4, Light);
                break;
            case "map":
                c.Polygon([new Vector2I(1, 3), new Vector2I(5, 2), new Vector2I(5, 14), new Vector2I(1, 15)], Mid);
                c.Polygon([new Vector2I(5, 2), new Vector2I(10, 4), new Vector2I(10, 15), new Vector2I(5, 14)], Light);
                c.Polygon([new Vector2I(10, 4), new Vector2I(15, 2), new Vector2I(15, 13), new Vector2I(10, 15)], Mid);
                c.Line(7, 6, 9, 10, Rusty, 1);
                c.Line(9, 6, 7, 10, Rusty, 1);
                break;
            case "people":
                c.Ellipse(1, 3, 6, 6, Mid);
                c.Ellipse(0, 9, 8, 8, Mid);
                c.Ellipse(8, 2, 7, 7, Light);
                c.Ellipse(6, 9, 10, 10, Light);
                break;
            case "base":
                c.Polygon([new Vector2I(8, 1), new Vector2I(15, 8), new Vector2I(1, 8)], Rusty);
                c.Rect(3, 8, 10, 7, Light);
                c.Rect(7, 10, 3, 5, Shade);
                c.Rect(11, 3, 2, 3, Mid);
                break;
            case "settings":
                c.Ellipse(3, 3, 10, 10, Mid);
                foreach ((int x, int y) in new[] { (7, 0), (7, 13), (0, 7), (13, 7), (2, 2), (12, 2), (2, 12), (12, 12) })
                {
                    c.Rect(x, y, 3, 3, Mid);
                }

                c.Ellipse(5, 5, 6, 6, Light);
                c.Ellipse(6, 6, 4, 4, Shade);
                break;
            case "heart":
                c.Ellipse(1, 2, 7, 7, Rusty);
                c.Ellipse(8, 2, 7, 7, Rusty);
                c.Polygon([new Vector2I(1, 6), new Vector2I(15, 6), new Vector2I(8, 15)], Rusty);
                c.Rect(3, 4, 2, 2, Light);
                break;
            case "bolt":
                c.Polygon([new Vector2I(9, 0), new Vector2I(3, 9), new Vector2I(7, 9), new Vector2I(5, 15), new Vector2I(13, 6), new Vector2I(9, 6)], Light);
                break;
            case "shield":
                c.Polygon([new Vector2I(2, 2), new Vector2I(14, 2), new Vector2I(14, 8), new Vector2I(8, 15), new Vector2I(2, 8)], Mid);
                c.Polygon([new Vector2I(8, 2), new Vector2I(14, 2), new Vector2I(14, 8), new Vector2I(8, 15)], Light);
                break;
            case "clock":
                c.Ellipse(1, 1, 14, 14, Mid);
                c.Ellipse(3, 3, 10, 10, Light);
                c.Rect(8, 4, 1, 5, Line);
                c.Rect(8, 8, 3, 1, Line);
                break;
            case "skull":
                c.Ellipse(2, 1, 12, 11, Light);
                c.Rect(4, 9, 8, 5, Light);
                c.Rect(4, 5, 3, 3, Line);
                c.Rect(9, 5, 3, 3, Line);
                c.Rect(6, 11, 1, 3, Shade);
                c.Rect(9, 11, 1, 3, Shade);
                break;
            case "drop":
                c.Polygon([new Vector2I(8, 0), new Vector2I(13, 8), new Vector2I(3, 8)], Light);
                c.Ellipse(3, 6, 10, 9, Light);
                c.Rect(5, 9, 2, 3, Mid);
                break;
            case "sun":
                c.Ellipse(4, 4, 8, 8, Light);
                foreach ((int x, int y) in new[] { (7, 0), (7, 14), (0, 7), (14, 7), (2, 2), (12, 2), (2, 12), (12, 12) })
                {
                    c.Rect(x, y, 2, 2, Mid);
                }

                break;
            case "moon":
                c.Ellipse(2, 2, 12, 12, Light);
                c.Ellipse(6, 1, 9, 10, Shade);
                c.Ellipse(7, 3, 6, 6, Mid);
                break;
            default:
                c.Ellipse(1, 5, 14, 8, Mid);
                c.Ellipse(3, 2, 8, 8, Light);
                c.Ellipse(8, 4, 7, 7, Light);
                break;
        }
    }
}
