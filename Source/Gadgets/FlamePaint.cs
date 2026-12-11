namespace Markwardt.ZombieSurvival;

/// <summary>Draws the pixel flames, ovals of light and smoke puffs shared by every fire on the ground.</summary>
public static class FlamePaint
{
    /// <summary>Draws one leaning tongue of flame standing on a point, of whole pixel rows: red outside, yellow within and white hot at the foot.</summary>
    public static void Tongue(CanvasItem canvas, float x, float y, float height, int width, float time)
    {
        int rows = Math.Max(2, (int)(height / 2f));
        for (int row = 0; row < rows; row++)
        {
            float up = row / (float)rows;
            float w = Math.Max(1f, width * (1f - (up * up)));
            float lean = MathF.Sin((time * 7f) - (up * 4f)) * up * 3f;
            float top = y - ((row + 1) * 2f);
            canvas.DrawRect(new Rect2((int)(x + lean - (w / 2f)), (int)top, (int)MathF.Ceiling(w), 2), new Color(0.92f, 0.26f + (up * 0.1f), 0.05f, 0.9f - (up * 0.35f)));
            if (up < 0.62f && w > 2f)
            {
                canvas.DrawRect(new Rect2((int)(x + lean - (w / 4f)), (int)top, (int)Math.Max(1f, w / 2f), 2), new Color(1f, 0.64f, 0.1f, 0.95f));
            }

            if (up < 0.3f && w > 3f)
            {
                canvas.DrawRect(new Rect2((int)(x + lean) - 1, (int)top, 2, 2), new Color(1f, 0.93f, 0.55f));
            }
        }
    }

    /// <summary>Draws a filled oval of whole pixel rows.</summary>
    public static void Oval(CanvasItem canvas, Vector2 center, float halfWidth, float halfHeight, Color color)
    {
        for (int y = (int)-halfHeight; y < halfHeight; y += 2)
        {
            float across = halfWidth * MathF.Sqrt(Math.Max(0f, 1f - ((y + 1f) * (y + 1f) / (halfHeight * halfHeight))));
            canvas.DrawRect(new Rect2((int)(center.X - across), (int)center.Y + y, (int)(across * 2f), 2), color);
        }
    }
}
