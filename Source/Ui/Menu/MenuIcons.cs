namespace Markwardt.ZombieSurvival;

/// <summary>The small icons of the menu, painted in code: one per tab and a few for statuses. Icons are 16 pixels wide, drawn light on dark so they can be tinted.</summary>
public static partial class MenuIcons
{
    private static readonly Color line = new(0.05f, 0.04f, 0.035f);

    private static readonly Color light = new(0.93f, 0.86f, 0.7f);

    private static readonly Color mid = new(0.72f, 0.62f, 0.45f);

    private static readonly Color shade = new(0.46f, 0.38f, 0.28f);

    private static readonly Color rusty = new(0.78f, 0.38f, 0.2f);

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
            canvas.Outline(line, true);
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
                c.Ellipse(5, 1, 6, 7, light);
                c.Ellipse(6, 3, 4, 4, mid);
                c.Ellipse(2, 9, 12, 12, mid);
                c.Ellipse(3, 9, 10, 8, light);
                c.Rect(7, 8, 2, 2, shade);
                break;
            case "inventory":
                c.Rect(3, 5, 10, 10, mid);
                c.Rect(3, 5, 10, 4, light);
                c.Rect(3, 9, 10, 1, shade);
                c.Rect(7, 8, 2, 3, rusty);
                c.Rect(5, 11, 6, 3, shade);
                c.Rect(6, 2, 4, 3, mid);
                c.Rect(7, 3, 2, 2, shade);
                break;
            case "crafting":
                c.Line(3, 13, 10, 6, shade, 3);
                c.Line(3, 13, 10, 6, rusty, 1);
                c.Rect(8, 1, 7, 5, light);
                c.Rect(8, 5, 7, 1, mid);
                c.Rect(13, 1, 2, 5, mid);
                break;
            case "skills" or "star":
                c.Polygon([new Vector2I(8, 1), new Vector2I(10, 6), new Vector2I(15, 6), new Vector2I(11, 9), new Vector2I(13, 14), new Vector2I(8, 11), new Vector2I(3, 14), new Vector2I(5, 9), new Vector2I(1, 6), new Vector2I(6, 6)], light);
                c.Rect(7, 6, 2, 4, mid);
                break;
            case "journal":
                c.Rect(3, 1, 10, 14, rusty.Darkened(0.2f));
                c.Rect(4, 1, 9, 14, rusty);
                c.Rect(3, 1, 2, 14, rusty.Darkened(0.35f));
                c.Rect(6, 4, 5, 1, light);
                c.Rect(6, 6, 5, 1, mid);
                c.Rect(6, 8, 4, 1, mid);
                c.Rect(10, 11, 2, 4, light);
                break;
            case "map" or "locations":
                c.Polygon([new Vector2I(1, 3), new Vector2I(5, 2), new Vector2I(5, 14), new Vector2I(1, 15)], mid);
                c.Polygon([new Vector2I(5, 2), new Vector2I(10, 4), new Vector2I(10, 15), new Vector2I(5, 14)], light);
                c.Polygon([new Vector2I(10, 4), new Vector2I(15, 2), new Vector2I(15, 13), new Vector2I(10, 15)], mid);
                c.Line(7, 6, 9, 10, rusty, 1);
                c.Line(9, 6, 7, 10, rusty, 1);
                break;
            case "people":
                c.Ellipse(1, 3, 6, 6, mid);
                c.Ellipse(0, 9, 8, 8, mid);
                c.Ellipse(8, 2, 7, 7, light);
                c.Ellipse(6, 9, 10, 10, light);
                break;
            case "base":
                c.Polygon([new Vector2I(8, 1), new Vector2I(15, 8), new Vector2I(1, 8)], rusty);
                c.Rect(3, 8, 10, 7, light);
                c.Rect(7, 10, 3, 5, shade);
                c.Rect(11, 3, 2, 3, mid);
                break;
            case "source":
                c.Rect(2, 7, 12, 8, mid);
                c.Rect(2, 7, 12, 3, light);
                c.Rect(7, 9, 2, 2, rusty);
                c.Polygon([new Vector2I(8, 0), new Vector2I(12, 4), new Vector2I(8, 7), new Vector2I(4, 4)], rusty);
                c.Rect(7, 2, 2, 2, light);
                break;
            case "specialist":
                c.Ellipse(5, 1, 6, 6, light);
                c.Rect(4, 3, 8, 2, shade);
                c.Rect(5, 3, 2, 2, rusty);
                c.Rect(9, 3, 2, 2, rusty);
                c.Ellipse(2, 8, 12, 12, mid);
                c.Rect(7, 8, 2, 7, light);
                break;
            case "place":
                c.Polygon([new Vector2I(1, 6), new Vector2I(3, 1), new Vector2I(13, 1), new Vector2I(15, 6)], rusty);
                c.Rect(1, 5, 14, 2, light);
                c.Rect(2, 7, 12, 8, mid);
                c.Rect(4, 9, 4, 6, shade);
                c.Rect(9, 9, 3, 3, light);
                break;
            case "survivor":
                c.Ellipse(5, 1, 6, 6, light);
                c.Ellipse(3, 8, 10, 10, mid);
                c.Rect(1, 14, 14, 2, shade);
                c.Rect(6, 3, 1, 1, line);
                c.Rect(9, 3, 1, 1, line);
                break;
            case "outpost":
                c.Rect(3, 1, 2, 14, shade);
                c.Polygon([new Vector2I(5, 2), new Vector2I(14, 4), new Vector2I(5, 8)], rusty);
                c.Rect(1, 13, 8, 2, mid);
                break;
            case "node":
                c.Polygon([new Vector2I(8, 1), new Vector2I(14, 8), new Vector2I(8, 15), new Vector2I(2, 8)], mid);
                c.Polygon([new Vector2I(8, 4), new Vector2I(11, 8), new Vector2I(8, 12), new Vector2I(5, 8)], light);
                c.Rect(7, 7, 2, 2, rusty);
                break;
            case "settings":
                c.Ellipse(3, 3, 10, 10, mid);
                foreach ((int x, int y) in new[] { (7, 0), (7, 13), (0, 7), (13, 7), (2, 2), (12, 2), (2, 12), (12, 12) })
                {
                    c.Rect(x, y, 3, 3, mid);
                }

                c.Ellipse(5, 5, 6, 6, light);
                c.Ellipse(6, 6, 4, 4, shade);
                break;
            case "heart":
                c.Ellipse(1, 2, 7, 7, rusty);
                c.Ellipse(8, 2, 7, 7, rusty);
                c.Polygon([new Vector2I(1, 6), new Vector2I(15, 6), new Vector2I(8, 15)], rusty);
                c.Rect(3, 4, 2, 2, light);
                break;
            case "bolt":
                c.Polygon([new Vector2I(9, 0), new Vector2I(3, 9), new Vector2I(7, 9), new Vector2I(5, 15), new Vector2I(13, 6), new Vector2I(9, 6)], light);
                break;
            case "shield":
                c.Polygon([new Vector2I(2, 2), new Vector2I(14, 2), new Vector2I(14, 8), new Vector2I(8, 15), new Vector2I(2, 8)], mid);
                c.Polygon([new Vector2I(8, 2), new Vector2I(14, 2), new Vector2I(14, 8), new Vector2I(8, 15)], light);
                break;
            case "clock":
                c.Ellipse(1, 1, 14, 14, mid);
                c.Ellipse(3, 3, 10, 10, light);
                c.Rect(8, 4, 1, 5, line);
                c.Rect(8, 8, 3, 1, line);
                break;
            case "skull":
                c.Ellipse(2, 1, 12, 11, light);
                c.Rect(4, 9, 8, 5, light);
                c.Rect(4, 5, 3, 3, line);
                c.Rect(9, 5, 3, 3, line);
                c.Rect(6, 11, 1, 3, shade);
                c.Rect(9, 11, 1, 3, shade);
                break;
            case "drop":
                c.Polygon([new Vector2I(8, 0), new Vector2I(13, 8), new Vector2I(3, 8)], light);
                c.Ellipse(3, 6, 10, 9, light);
                c.Rect(5, 9, 2, 3, mid);
                break;
            case "sun":
                c.Ellipse(4, 4, 8, 8, light);
                foreach ((int x, int y) in new[] { (7, 0), (7, 14), (0, 7), (14, 7), (2, 2), (12, 2), (2, 12), (12, 12) })
                {
                    c.Rect(x, y, 2, 2, mid);
                }

                break;
            case "moon":
                c.Ellipse(2, 2, 12, 12, light);
                c.Ellipse(6, 1, 9, 10, shade);
                c.Ellipse(7, 3, 6, 6, mid);
                break;
            default:
                if (!PaintCondition(c, name))
                {
                    c.Ellipse(1, 5, 14, 8, mid);
                    c.Ellipse(3, 2, 8, 8, light);
                    c.Ellipse(8, 4, 7, 7, light);
                }

                break;
        }
    }
}
