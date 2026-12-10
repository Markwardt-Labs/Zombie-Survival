namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of the world signs that grow or shrink with a number: the candle a survivor burns while a request waits, the still that fills with research, the sandbags piled up over a watch job, the chalk tally of a counting job and the damage on furniture that braces a door.</summary>
public static class AmountShowRules
{
    /// <summary>The number of looks of the request candle, from a guttering stub to a whole one.</summary>
    public static readonly int CandleStages = 5;

    /// <summary>The number of filled marks of the research still, not counting the empty one.</summary>
    public static readonly int StillLevels = 5;

    /// <summary>The number of piles a watch job grows through, not counting the bare nest.</summary>
    public static readonly int WatchPiles = 3;

    /// <summary>The most chalk strokes of one tally row.</summary>
    public static readonly int TallyStrokes = 10;

    /// <summary>Returns the look of the candle for the share of a request's time that is left.</summary>
    public static int CandleStage(float timeLeft)
        => timeLeft switch
        {
            > 0.75f => 4,
            > 0.5f => 3,
            > 0.25f => 2,
            > 0.1f => 1,
            _ => 0,
        };

    /// <summary>Returns how far the still has filled: zero with nothing done, then a mark for each fifth of the work.</summary>
    public static int StillLevel(float done, float needed)
        => needed <= 0f || done <= 0f ? 0 : Math.Clamp((int)MathF.Ceiling(done / needed * StillLevels), 0, StillLevels);

    /// <summary>Returns how many piles of sandbags a watch job has raised: none at the start, one for each third held.</summary>
    public static int WatchPile(int held, int goal)
        => goal <= 0 || held <= 0 ? 0 : Math.Clamp(1 + (held * WatchPiles / goal), 1, WatchPiles);

    /// <summary>Returns the chalk strokes of a counting job: its progress as a share of ten, with a first stroke as soon as anything is done.</summary>
    public static int Strokes(int done, int goal)
        => goal <= 0 || done <= 0 ? 0 : Math.Clamp((int)Math.Ceiling(done * (double)TallyStrokes / goal), 1, TallyStrokes);

    /// <summary>Returns the points of one crack across a braced piece of furniture of a size, in its picture, the same for the same seed.</summary>
    public static Vector2I[] Crack(int width, int height, int seed, int index)
    {
        uint hash = (uint)((seed * 31) + (index * 977) + 13) * 2654435761u;
        int x = (width / 8) + (int)((hash >> 4) % (uint)Math.Max(1, width * 3 / 4));
        int y = (height / 10) + (index * height / 7 % Math.Max(1, height / 2)) + (int)((hash >> 17) % (uint)Math.Max(1, height / 5));
        int step = Math.Max(3, height / 7);
        int sway = Math.Max(2, width / 10);
        Vector2I[] points = new Vector2I[4];
        for (int i = 0; i < points.Length; i++)
        {
            points[i] = new Vector2I(Math.Clamp(x + (i % 2 == 0 ? -sway : sway), 0, width - 1), Math.Clamp(y + (i * step), 0, height - 1));
        }

        return points;
    }
}
