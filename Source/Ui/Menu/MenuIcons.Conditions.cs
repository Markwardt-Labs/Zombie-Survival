namespace Markwardt.ZombieSurvival;

public static partial class MenuIcons
{
    /// <summary>The names of the condition icons: how the body is (healthy, sick, wounded, badlyhurt) and the short effects of food, drink and medicine (bleeding, mending, rested, warm, steady, clotted, numb, jittery, drowsy). Every one has its own shape and color.</summary>
    public static readonly IReadOnlyList<string> ConditionNames = ["healthy", "sick", "wounded", "badlyhurt", "bleeding", "mending", "rested", "warm", "steady", "clotted", "numb", "jittery", "drowsy", "hungry", "thirsty", "tired", "cold", "hot", "wet", "fever", "festering"];

    private static bool PaintCondition(PixelCanvas c, string name)
    {
        Color green = new(0.55f, 0.8f, 0.4f);
        Color deepGreen = new(0.3f, 0.5f, 0.24f);
        Color blood = new(0.85f, 0.2f, 0.18f);
        Color deepBlood = new(0.5f, 0.1f, 0.1f);
        Color flame = new(0.96f, 0.6f, 0.18f);
        Color blue = new(0.55f, 0.72f, 0.92f);
        switch (name)
        {
            case "healthy":
                c.Line(2, 8, 6, 12, green, 3);
                c.Line(6, 12, 13, 3, green, 3);
                c.Line(2, 7, 6, 11, light, 1);
                c.Line(6, 11, 13, 2, light, 1);
                return true;
            case "sick":
                c.Ellipse(1, 1, 14, 14, green);
                c.Ellipse(2, 2, 12, 12, deepGreen);
                c.Rect(4, 5, 3, 3, light);
                c.Rect(9, 5, 3, 3, light);
                c.Put(5, 6, line);
                c.Put(10, 6, line);
                foreach ((int x, int y) in new[] { (4, 11), (5, 10), (6, 11), (7, 10), (8, 11), (9, 10), (10, 11), (11, 10) })
                {
                    c.Put(x, y, light);
                }

                c.Rect(12, 10, 2, 4, green);
                return true;
            case "wounded":
                c.Polygon([new Vector2I(1, 11), new Vector2I(11, 1), new Vector2I(15, 5), new Vector2I(5, 15)], mid);
                c.Polygon([new Vector2I(1, 11), new Vector2I(3, 9), new Vector2I(7, 13), new Vector2I(5, 15)], shade);
                c.Rect(6, 6, 4, 4, light);
                c.Put(7, 7, shade);
                c.Put(8, 8, shade);
                c.Put(8, 7, shade);
                c.Put(7, 8, shade);
                return true;
            case "badlyhurt":
                c.Ellipse(1, 2, 7, 7, blood);
                c.Ellipse(8, 2, 7, 7, blood);
                c.Polygon([new Vector2I(1, 6), new Vector2I(15, 6), new Vector2I(8, 15)], blood);
                foreach ((int x, int y) in new[] { (8, 3), (7, 5), (9, 7), (7, 9), (8, 11) })
                {
                    c.Rect(x, y, 1, 2, line);
                }

                return true;
            case "bleeding":
                c.Polygon([new Vector2I(8, 0), new Vector2I(12, 7), new Vector2I(4, 7)], blood);
                c.Ellipse(3, 5, 10, 10, blood);
                c.Ellipse(4, 8, 5, 5, deepBlood);
                c.Rect(5, 6, 2, 3, light);
                return true;
            case "mending":
                c.Rect(6, 1, 4, 14, green);
                c.Rect(1, 6, 14, 4, green);
                c.Rect(7, 2, 2, 12, light);
                c.Rect(2, 7, 12, 2, light);
                return true;
            case "rested":
                c.Rect(1, 9, 14, 4, mid);
                c.Rect(1, 6, 1, 8, shade);
                c.Rect(14, 6, 1, 8, shade);
                c.Ellipse(2, 5, 6, 5, light);
                c.Rect(8, 8, 6, 1, blue);
                return true;
            case "warm":
                c.Polygon([new Vector2I(8, 0), new Vector2I(12, 6), new Vector2I(13, 11), new Vector2I(8, 15), new Vector2I(3, 11), new Vector2I(4, 6), new Vector2I(6, 8)], flame);
                c.Polygon([new Vector2I(8, 7), new Vector2I(11, 11), new Vector2I(8, 14), new Vector2I(5, 11)], light);
                return true;
            case "steady":
                c.Ellipse(1, 1, 14, 14, blue);
                c.Ellipse(3, 3, 10, 10, shade);
                c.Rect(7, 0, 2, 16, blue);
                c.Rect(0, 7, 16, 2, blue);
                c.Rect(7, 7, 2, 2, light);
                return true;
            case "clotted":
                c.Ellipse(1, 4, 14, 9, deepBlood);
                c.Ellipse(3, 5, 10, 6, new Color(0.38f, 0.07f, 0.07f));
                c.Line(4, 7, 11, 9, blood, 1);
                c.Line(4, 9, 11, 7, blood, 1);
                return true;
            case "numb":
                c.Polygon([new Vector2I(2, 11), new Vector2I(11, 2), new Vector2I(14, 5), new Vector2I(5, 14)], light);
                c.Polygon([new Vector2I(2, 11), new Vector2I(6, 7), new Vector2I(9, 10), new Vector2I(5, 14)], blue);
                c.Line(6, 7, 9, 10, line, 1);
                return true;
            case "jittery":
                foreach (int x in new[] { 2, 7, 12 })
                {
                    c.Line(x, 1, x + 2, 5, flame, 2);
                    c.Line(x + 2, 5, x, 10, flame, 2);
                    c.Line(x, 10, x + 2, 14, flame, 2);
                }

                return true;
            case "drowsy":
                c.Rect(2, 2, 7, 2, blue);
                c.Line(8, 3, 2, 9, blue, 2);
                c.Rect(2, 9, 7, 2, blue);
                c.Rect(9, 8, 5, 1, mid);
                c.Line(13, 9, 10, 13, mid, 1);
                c.Rect(10, 13, 5, 1, mid);
                return true;
            case "hungry":
                c.Polygon([new Vector2I(1, 8), new Vector2I(15, 8), new Vector2I(12, 14), new Vector2I(4, 14)], mid);
                c.Rect(1, 7, 14, 2, light);
                c.Rect(5, 14, 6, 1, shade);
                c.Line(9, 1, 12, 6, shade, 2);
                c.Ellipse(8, 0, 4, 3, light);
                return true;
            case "thirsty":
                c.Polygon([new Vector2I(3, 2), new Vector2I(13, 2), new Vector2I(12, 15), new Vector2I(4, 15)], shade);
                c.Polygon([new Vector2I(4, 3), new Vector2I(12, 3), new Vector2I(11, 14), new Vector2I(5, 14)], line);
                c.Rect(3, 2, 10, 1, light);
                c.Rect(5, 12, 6, 2, blue);
                return true;
            case "tired":
                c.Ellipse(1, 1, 13, 13, light);
                c.Ellipse(5, -1, 12, 12, line);
                c.Rect(10, 11, 5, 1, blue);
                c.Line(14, 11, 10, 15, blue, 1);
                c.Rect(10, 15, 5, 1, blue);
                return true;
            case "cold":
                c.Line(8, 0, 8, 15, blue, 2);
                c.Line(1, 4, 14, 12, blue, 1);
                c.Line(1, 12, 14, 4, blue, 1);
                c.Line(5, 1, 8, 4, light, 1);
                c.Line(11, 1, 8, 4, light, 1);
                c.Line(5, 14, 8, 11, light, 1);
                c.Line(11, 14, 8, 11, light, 1);
                return true;
            case "hot":
                c.Ellipse(4, 4, 8, 8, flame);
                c.Ellipse(6, 6, 4, 4, light);
                foreach ((int x, int y, int w, int h) in new[] { (7, 0, 2, 3), (7, 13, 2, 3), (0, 7, 3, 2), (13, 7, 3, 2), (2, 2, 2, 2), (12, 2, 2, 2), (2, 12, 2, 2), (12, 12, 2, 2) })
                {
                    c.Rect(x, y, w, h, flame);
                }

                return true;
            case "wet":
                foreach ((int x, int y) in new[] { (3, 1), (10, 3), (6, 9) })
                {
                    c.Polygon([new Vector2I(x + 2, y), new Vector2I(x + 4, y + 4), new Vector2I(x, y + 4)], blue);
                    c.Ellipse(x, y + 2, 5, 5, blue);
                    c.Put(x + 1, y + 4, light);
                }

                return true;
            case "fever":
                c.Rect(6, 1, 4, 10, light);
                c.Ellipse(4, 8, 8, 8, light);
                c.Rect(7, 4, 2, 8, blood);
                c.Ellipse(6, 10, 4, 4, blood);
                foreach (int y in new[] { 2, 5, 8 })
                {
                    c.Rect(11, y, 3, 1, flame);
                }

                return true;
            case "festering":
                c.Ellipse(1, 5, 12, 9, new Color(0.45f, 0.48f, 0.16f));
                c.Ellipse(3, 7, 8, 5, deepBlood);
                c.Rect(5, 9, 3, 1, new Color(0.75f, 0.72f, 0.3f));
                c.Ellipse(10, 1, 4, 3, shade);
                c.Rect(9, 0, 2, 1, light);
                c.Rect(13, 0, 2, 1, light);
                return true;
            case "paw":
                c.Ellipse(4, 8, 8, 7, mid);
                c.Ellipse(5, 9, 6, 4, light);
                foreach ((int x, int y) in new[] { (1, 6), (4, 2), (9, 2), (12, 6) })
                {
                    c.Ellipse(x, y, 3, 4, light);
                }

                return true;
            case "radio":
                c.Line(10, 1, 6, 6, shade, 1);
                c.Rect(1, 6, 14, 9, mid);
                c.Rect(1, 6, 14, 2, light);
                c.Ellipse(9, 8, 5, 5, shade);
                c.Ellipse(10, 9, 3, 3, light);
                c.Rect(3, 9, 4, 1, shade);
                c.Rect(3, 11, 4, 1, shade);
                c.Rect(3, 13, 4, 1, shade);
                return true;
            default:
                return false;
        }
    }
}
