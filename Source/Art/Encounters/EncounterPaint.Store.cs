namespace Markwardt.ZombieSurvival;

public static partial class EncounterPaint
{
    /// <summary>Paints a shop front on the pavement: an awning, a window and a roller shutter that hangs crooked and stuck, rolled up into its box once forced, with bare shelves once it is looted. The colors follow the district.</summary>
    public static PixelCanvas Storefront(District district, int seed, bool opened, bool looted)
    {
        (Color wall, Color awning) = district switch
        {
            District.Midtown or District.Downtown => (new Color(0.5f, 0.46f, 0.5f), new Color(0.3f, 0.4f, 0.6f)),
            District.Industrial or District.Waterfront => (new Color(0.5f, 0.42f, 0.34f), new Color(0.65f, 0.5f, 0.2f)),
            District.Medical => (new Color(0.62f, 0.65f, 0.66f), new Color(0.3f, 0.6f, 0.5f)),
            District.OldTown => (new Color(0.46f, 0.4f, 0.36f), new Color(0.55f, 0.25f, 0.25f)),
            _ => (new Color(0.56f, 0.5f, 0.42f), new Color(0.65f, 0.3f, 0.25f)),
        };
        PixelCanvas canvas = new(80, 60);
        canvas.Bevel(2, 12, 76, 46, wall);
        canvas.Frame(2, 12, 76, 46, ink);
        for (int i = 0; i < 76; i += 8)
        {
            canvas.Rect(2 + i, 4, 4, 9, awning);
            canvas.Rect(6 + i, 4, 4, 9, awning.Lightened(0.55f));
        }

        canvas.Rect(2, 12, 76, 1, awning.Darkened(0.4f));
        canvas.Rect(12, 16, 56, 5, awning.Darkened(0.25f));
        for (int i = 0; i < 5; i++)
        {
            canvas.Rect(16 + (i * 10), 17, 6, 3, new Color(0.85f, 0.8f, 0.6f, 0.8f));
        }

        int top = opened ? 20 : 25;
        canvas.Rect(8, top, 64, 56 - top, new Color(0.06f, 0.06f, 0.08f));
        if (opened)
        {
            for (int shelf = 0; shelf < 3; shelf++)
            {
                int y = 28 + (shelf * 9);
                canvas.Rect(10, y, 60, 2, new Color(0.35f, 0.26f, 0.18f));
                if (!looted)
                {
                    for (int i = 0; i < 9; i++)
                    {
                        Color[] goods = [new Color(0.7f, 0.3f, 0.25f), new Color(0.3f, 0.5f, 0.7f), new Color(0.8f, 0.7f, 0.3f), new Color(0.4f, 0.65f, 0.4f)];
                        canvas.Rect(12 + (i * 6), y - 5, 4, 5, goods[(Math.Abs(seed) + i + shelf) % goods.Length]);
                    }
                }
            }

            canvas.Rect(6, 17, 68, 5, steel);
            canvas.Rect(6, 17, 68, 1, steel.Lightened(0.3f));
            canvas.Rect(6, 21, 68, 1, steel.Darkened(0.4f));
        }
        else
        {
            int slant = 4 + (Math.Abs(seed) % 3);
            for (int y = 22; y < 56; y += 3)
            {
                canvas.Rect(8, y, 64, 2, steel.Darkened(y % 6 == 0 ? 0.1f : 0.25f));
            }

            canvas.Polygon([new Vector2I(46, 22), new Vector2I(72, 22), new Vector2I(72, 22 + slant), new Vector2I(50, 40)], new Color(0.04f, 0.04f, 0.05f));
            canvas.Line(46, 22, 52, 40, steel.Lightened(0.15f));
            canvas.Rect(6, 52, 68, 2, steel.Darkened(0.35f));
            canvas.Rect(35, 48, 10, 3, new Color(0.7f, 0.65f, 0.2f));
        }

        canvas.Rect(0, 59, 80, 1, new Color(0f, 0f, 0f, 0.3f));
        return canvas;
    }
}
