namespace Markwardt.ZombieSurvival;

/// <summary>The calm idle pose frames of survivor looks (see <see cref="NpcIdlePose"/>), painted on a worker the first time a person with that look asks, and kept for the last few looks.</summary>
public static class IdleArt
{
    /// <summary>How many looks keep their poses.</summary>
    public static readonly int MaxLooks = 48;

    private static readonly object gate = new();
    private static readonly Dictionary<string, Texture2D[][]> done = [];
    private static readonly Queue<string> order = new();
    private static readonly Dictionary<string, Task<Image[][]>> jobs = [];

    /// <summary>Returns the frames of a pose, or null while they are still being painted (the painting starts at the first ask). Call it on the main thread.</summary>
    public static Texture2D[]? Frames(SurvivorLook look, NpcIdlePose pose)
    {
        string key = look.Encode();
        lock (gate)
        {
            if (done.TryGetValue(key, out Texture2D[][]? set))
            {
                return set[(int)pose];
            }

            if (!jobs.TryGetValue(key, out Task<Image[][]>? job))
            {
                FigureLook figure = ArtLibrary.FigureOf(look);
                jobs[key] = ArtLibrary.Workers.Run(() => FigureSheet.PaintIdles(figure));
                return null;
            }

            if (!job.IsCompleted)
            {
                return null;
            }

            jobs.Remove(key);
            Texture2D[][] made = [.. job.Result.Select(images => images.Select(i => (Texture2D)ImageTexture.CreateFromImage(i)).ToArray())];
            done[key] = made;
            order.Enqueue(key);
            while (order.Count > MaxLooks)
            {
                done.Remove(order.Dequeue());
            }

            return made[(int)pose];
        }
    }

    /// <summary>Paints the poses of a look at once on the calling thread, which must be the main one; for tools and tests.</summary>
    public static Texture2D[][] Build(SurvivorLook look)
        => [.. FigureSheet.PaintIdles(ArtLibrary.FigureOf(look)).Select(images => images.Select(i => (Texture2D)ImageTexture.CreateFromImage(i)).ToArray())];
}
