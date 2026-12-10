namespace Markwardt.ZombieSurvival;

public static partial class EncounterPaint
{
    /// <summary>Paints what lies on the pavement beside a find and tells how it was left; once the find is taken the loose goods are gone and the marks remain.</summary>
    public static PixelCanvas Clue(FindCircumstance circumstance, int seed, bool taken)
        => Cached($"clue:{circumstance}:{seed % 3}:{taken}", () =>
        {
            PixelCanvas canvas = new(32, 14);
            int way = seed % 3;
            switch (circumstance)
            {
                case FindCircumstance.LeftInHaste:
                    // A bag on its side with its mouth open, and a lost shoe.
                    Color bag = way == 0 ? new Color(0.32f, 0.4f, 0.55f) : way == 1 ? new Color(0.5f, 0.28f, 0.22f) : new Color(0.34f, 0.44f, 0.28f);
                    canvas.Polygon([new Vector2I(2, 12), new Vector2I(3, 5), new Vector2I(10, 4), new Vector2I(15, 9), new Vector2I(15, 12)], bag);
                    canvas.Rect(13, 9, 3, 3, bag.Darkened(0.5f));
                    canvas.Line(5, 5, 8, 2, bag.Darkened(0.3f), 1);
                    canvas.Line(8, 2, 10, 4, bag.Darkened(0.3f), 1);
                    if (!taken)
                    {
                        canvas.Rect(18, 9, 4, 4, new Color(0.75f, 0.74f, 0.7f));
                        canvas.Rect(18, 10, 4, 2, new Color(0.7f, 0.22f, 0.18f));
                        canvas.Rect(23, 11, 5, 2, new Color(0.86f, 0.8f, 0.62f));
                    }

                    canvas.Rect(27, 6, 3, 3, new Color(0.3f, 0.22f, 0.18f));
                    canvas.Rect(25, 8, 5, 2, new Color(0.3f, 0.22f, 0.18f));
                    canvas.Outline(ink.WithAlpha(0.8f));
                    break;
                case FindCircumstance.Marked:
                    // A circle with an arrow through it, or a house and tally strokes.
                    Color chalk = new(0.92f, 0.92f, 0.86f, 0.75f);
                    if (way == 0)
                    {
                        canvas.Line(8, 3, 15, 3, chalk, 1);
                        canvas.Line(15, 3, 18, 7, chalk, 1);
                        canvas.Line(18, 7, 15, 11, chalk, 1);
                        canvas.Line(15, 11, 8, 11, chalk, 1);
                        canvas.Line(8, 11, 5, 7, chalk, 1);
                        canvas.Line(5, 7, 8, 3, chalk, 1);
                        canvas.Line(2, 7, 25, 7, chalk, 1);
                        canvas.Line(25, 7, 21, 4, chalk, 1);
                        canvas.Line(25, 7, 21, 10, chalk, 1);
                    }
                    else
                    {
                        canvas.Line(4, 7, 9, 2, chalk, 1);
                        canvas.Line(9, 2, 14, 7, chalk, 1);
                        canvas.Line(5, 7, 5, 11, chalk, 1);
                        canvas.Line(13, 7, 13, 11, chalk, 1);
                        canvas.Line(5, 11, 13, 11, chalk, 1);
                        for (int i = 0; i < way + 2; i++)
                        {
                            canvas.Line(18 + (i * 3), 4, 17 + (i * 3), 10, chalk, 1);
                        }
                    }

                    if (!taken)
                    {
                        canvas.Rect(26, 12, 5, 2, Colors.White);
                    }

                    break;
                case FindCircumstance.Struggle:
                    Color blood = new(0.42f, 0.05f, 0.05f, 0.85f);
                    canvas.Rect(4, 7, 7, 4, blood);
                    canvas.Rect(6, 6, 4, 6, blood);
                    canvas.Line(11, 9, 22, 8 + way, blood.WithAlpha(0.6f), 2);
                    canvas.Set(25, 6, blood);
                    canvas.Set(28, 10, blood);
                    canvas.Set(2, 4, blood);

                    // A glove left behind, and the bandage nobody got to use.
                    canvas.Rect(22, 2, 5, 4, new Color(0.36f, 0.26f, 0.18f));
                    canvas.Rect(27, 3, 2, 2, new Color(0.36f, 0.26f, 0.18f));
                    if (!taken)
                    {
                        canvas.Rect(13, 2, 5, 4, new Color(0.9f, 0.88f, 0.82f));
                        canvas.Rect(15, 3, 1, 2, new Color(0.75f, 0.18f, 0.16f));
                    }

                    break;
            }

            return canvas;
        });
}
