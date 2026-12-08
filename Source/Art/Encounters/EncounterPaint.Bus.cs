namespace Markwardt.ZombieSurvival;

public static partial class EncounterPaint
{
    /// <summary>Paints a yellow school bus seen from the side with its windows taped over with children's drawings, its door folded open and its wheels in the dirt. The seed varies the drawings.</summary>
    public static PixelCanvas SchoolBus(int seed)
    {
        PixelCanvas canvas = new(112, 50);
        Color yellow = new(0.92f, 0.72f, 0.14f);
        canvas.Rect(4, 46, 104, 3, new Color(0f, 0f, 0f, 0.28f));
        canvas.Bevel(2, 10, 108, 32, yellow);
        canvas.Frame(2, 10, 108, 32, ink);
        canvas.Rect(2, 26, 108, 2, ink);
        canvas.Rect(2, 28, 108, 1, new Color(0.7f, 0.5f, 0.1f));
        canvas.Rect(2, 40, 108, 3, steel.Darkened(0.35f));
        for (int i = 0; i < 8; i++)
        {
            int x = 12 + (i * 11);
            canvas.Rect(x, 14, 9, 9, new Color(0.18f, 0.22f, 0.26f));
            canvas.Frame(x, 14, 9, 9, ink);
            Color paper = (seed + i) % 3 == 0 ? new Color(0.9f, 0.4f, 0.35f) : (seed + i) % 3 == 1 ? new Color(0.4f, 0.65f, 0.9f) : new Color(0.55f, 0.85f, 0.45f);
            if ((seed + (i * 7)) % 4 != 0)
            {
                canvas.Rect(x + 1, 15, 5, 5, paper);
                canvas.Set(x + 3, 17, ink);
            }
        }

        canvas.Rect(2, 14, 8, 22, new Color(0.15f, 0.17f, 0.2f));
        canvas.Frame(2, 14, 8, 22, ink);
        canvas.Rect(3, 16, 2, 18, yellow.Darkened(0.2f));
        canvas.Rect(100, 12, 10, 6, new Color(0.2f, 0.24f, 0.28f));
        canvas.Rect(106, 30, 4, 3, new Color(0.95f, 0.9f, 0.6f));
        canvas.Rect(40, 11, 32, 2, new Color(0.1f, 0.1f, 0.1f));
        foreach (int wheel in new[] { 22, 86 })
        {
            canvas.Ellipse(wheel - 7, 36, 14, 12, ink);
            canvas.Ellipse(wheel - 3, 40, 6, 5, steel);
        }

        return canvas;
    }
}
