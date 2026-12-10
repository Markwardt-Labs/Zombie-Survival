namespace Markwardt.ZombieSurvival;

/// <summary>An umbrella held up in the leading hand: a ribbed canopy over the head with the drops running off its points. Drawn over a figure whose feet are at the origin.</summary>
public static class UmbrellaArt
{
    private static readonly (Color Cloth, Color Rib)[] cloths =
    [
        (new(0.62f, 0.2f, 0.34f), new(0.34f, 0.08f, 0.16f)),
        (new(0.22f, 0.36f, 0.62f), new(0.1f, 0.18f, 0.36f)),
        (new(0.86f, 0.66f, 0.18f), new(0.5f, 0.34f, 0.06f)),
        (new(0.2f, 0.2f, 0.24f), new(0.06f, 0.06f, 0.08f)),
    ];

    /// <summary>Draws the umbrella over a figure of a height facing a way (1 right, -1 left), in one of the cloths.</summary>
    public static void Draw(CanvasItem canvas, float height, float flip, float clock, int cloth)
    {
        (Color fabric, Color rib) = cloths[Math.Abs(cloth) % cloths.Length];
        float cx = MathF.Round(flip * 3f);
        float top = MathF.Round(-height - 12f);
        Vector2 hand = new(MathF.Round(flip * 7f), MathF.Round(-height * 0.55f));
        canvas.DrawLine(hand, new Vector2(cx, top + 4f), new Color(0.12f, 0.1f, 0.1f), 2f);
        canvas.DrawRect(new Rect2(hand + new Vector2(flip > 0f ? -1f : -2f, 1f), new Vector2(3f, 3f)), new Color(0.46f, 0.3f, 0.16f));
        canvas.DrawColoredPolygon([new(cx - 17f, top + 8f), new(cx - 12f, top + 2f), new(cx - 5f, top - 2f), new(cx + 5f, top - 2f), new(cx + 12f, top + 2f), new(cx + 17f, top + 8f)], fabric);
        canvas.DrawRect(new Rect2(cx - 1f, top - 4f, 2f, 2f), rib);
        for (int i = -1; i <= 1; i++)
        {
            canvas.DrawLine(new Vector2(cx, top - 2f), new Vector2(cx + (i * 9f), top + 8f), rib, 1f);
        }

        float fall = MathF.Round((clock * 22f) % 9f);
        for (int side = -1; side <= 1; side += 2)
        {
            canvas.DrawRect(new Rect2(cx + (side * 17f) - 1f, top + 8f, 2f, 1f), rib);
            canvas.DrawRect(new Rect2(cx + (side * 17f) - 1f, top + 9f + fall, 1f, 3f), new Color(0.72f, 0.86f, 1f, 0.8f));
        }
    }
}
