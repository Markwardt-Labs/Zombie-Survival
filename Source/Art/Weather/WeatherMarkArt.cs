namespace Markwardt.ZombieSurvival;

/// <summary>Paints the small patches that weather leaves on the road: sand ripples, leaf and paper litter, ice pellets and ash.</summary>
public static class WeatherMarkArt
{
    /// <summary>How many shapes each mark comes in.</summary>
    public static readonly int Looks = 4;

    private static readonly Dictionary<(WeatherMark Mark, int Look), ImageTexture> textures = [];

    /// <summary>Returns the sprite of a patch, painted the first time.</summary>
    public static ImageTexture Of(WeatherMark mark, int look)
    {
        if (!textures.TryGetValue((mark, look), out ImageTexture? texture))
        {
            texture = Paint(mark, look).ToTexture();
            textures[(mark, look)] = texture;
        }

        return texture;
    }

    /// <summary>Returns the canvas of a patch.</summary>
    public static PixelCanvas Paint(WeatherMark mark, int look)
    {
        SeededRandom random = SeededRandom.From(7700, (int)mark, look);
        switch (mark)
        {
            case WeatherMark.Dust:
                {
                    // Ragged ripples, not a solid patch, so the paving still shows through the sand.
                    PixelCanvas canvas = new(34, 7);
                    Color sand = new(0.74f, 0.6f, 0.4f);
                    for (int row = 1; row < 6; row++)
                    {
                        int x = random.Int(0, 8) + Math.Abs(3 - row) * 2;
                        while (x < 30 - (Math.Abs(3 - row) * 2))
                        {
                            int length = random.Int(2, 8);
                            canvas.Rect(x, row, length, 1, (row % 2 == 0 ? sand.Lightened(0.18f) : sand) with { A = random.Range(0.55f, 0.9f) });
                            x += length + random.Int(1, 4);
                        }
                    }

                    return canvas;
                }

            case WeatherMark.Leaves:
                {
                    PixelCanvas canvas = new(22, 9);
                    Color[] tones = [new(0.72f, 0.46f, 0.14f), new(0.56f, 0.26f, 0.1f), new(0.5f, 0.52f, 0.18f), new(0.8f, 0.62f, 0.2f)];
                    int leaves = random.Int(6, 10);
                    for (int i = 0; i < leaves; i++)
                    {
                        int x = random.Int(0, 19);
                        int y = random.Int(1, 7);
                        Color tone = tones[random.Int(0, tones.Length)];
                        canvas.Rect(x, y, 3, 1, tone);
                        canvas.Put(x + 1, y - 1, tone.Lightened(0.2f));
                        canvas.Put(x + 1, y + 1, tone.Darkened(0.35f));
                    }

                    if (look % 2 == 0)
                    {
                        int x = random.Int(2, 14);
                        canvas.Rect(x, 3, 5, 3, new Color(0.86f, 0.85f, 0.78f));
                        canvas.Rect(x + 1, 4, 3, 1, new Color(0.45f, 0.45f, 0.45f));
                    }

                    return canvas;
                }

            case WeatherMark.Hail:
                {
                    PixelCanvas canvas = new(24, 9);
                    int pellets = random.Int(7, 12);
                    for (int i = 0; i < pellets; i++)
                    {
                        int x = random.Int(0, 22);
                        int y = random.Int(0, 7);
                        canvas.Rect(x, y, 2, 1, new Color(0.96f, 0.98f, 1f));
                        canvas.Rect(x, y + 1, 2, 1, new Color(0.58f, 0.68f, 0.82f));
                    }

                    return canvas;
                }

            default:
                {
                    PixelCanvas canvas = new(24, 9);
                    int flakes = random.Int(9, 15);
                    for (int i = 0; i < flakes; i++)
                    {
                        Color ash = random.Chance(0.5f) ? new Color(0.7f, 0.69f, 0.68f) : new Color(0.14f, 0.13f, 0.13f);
                        canvas.Rect(random.Int(0, 22), random.Int(0, 8), random.Int(1, 3), 1, ash);
                    }

                    return canvas;
                }
        }
    }
}
