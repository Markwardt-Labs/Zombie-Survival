namespace Markwardt.ZombieSurvival;

public static partial class EncounterPaint
{
    /// <summary>Paints a stretch of wall with spray-painted arrows, a crossed circle and a tally, bright while unread and faded once read.</summary>
    public static PixelCanvas Graffiti(int seed, bool read)
    {
        PixelCanvas canvas = new(56, 34);
        Color brick = new(0.42f, 0.34f, 0.3f);
        canvas.Bevel(2, 4, 52, 28, brick, 0.1f, 0.2f);
        for (int row = 0; row < 7; row++)
        {
            canvas.Rect(2, 8 + (row * 4), 52, 1, brick.Darkened(0.25f));
        }

        Color[] paints = [new Color(0.9f, 0.3f, 0.25f), new Color(0.95f, 0.85f, 0.3f), new Color(0.4f, 0.75f, 0.95f), new Color(0.95f, 0.95f, 0.95f)];
        Color paint = paints[Math.Abs(seed) % paints.Length];
        if (read)
        {
            paint = paint.Lerp(brick, 0.6f);
        }

        int dir = seed % 2 == 0 ? 1 : -1;
        int x0 = dir > 0 ? 8 : 40;
        canvas.Line(x0, 14, x0 + (dir * 22), 14, paint, 2);
        canvas.Line(x0 + (dir * 22), 14, x0 + (dir * 16), 9, paint, 2);
        canvas.Line(x0 + (dir * 22), 14, x0 + (dir * 16), 19, paint, 2);
        canvas.Frame(26, 20, 10, 10, paint);
        canvas.Line(27, 21, 35, 29, paint);
        canvas.Line(35, 21, 27, 29, paint);
        for (int i = 0; i < 4; i++)
        {
            canvas.Rect(8 + (i * 3), 24, 1, 5, paint);
        }

        canvas.Line(7, 28, 19, 24, paint);
        return canvas;
    }
}
