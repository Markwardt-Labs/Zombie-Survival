namespace Markwardt.ZombieSurvival;

/// <summary>The frames of survivor looks pushing a handcart (one standing at the handles, then the stride), painted on a worker the first time a look takes hold of one and kept for the last few.</summary>
public static class PushArt
{
    /// <summary>How many looks keep their frames.</summary>
    public static readonly int MaxLooks = 12;

    private static readonly object gate = new();
    private static readonly Dictionary<string, Texture2D[]> done = [];
    private static readonly Queue<string> order = new();
    private static readonly Dictionary<string, Task<Image[]>> jobs = [];

    /// <summary>Returns the frames of a look, or null while they are still being painted. Call it on the main thread.</summary>
    public static Texture2D[]? Frames(SurvivorLook look)
    {
        string key = $"{look.Encode()}:{(uint)look.Kit:x}";
        lock (gate)
        {
            if (done.TryGetValue(key, out Texture2D[]? set))
            {
                return set;
            }

            if (!jobs.TryGetValue(key, out Task<Image[]>? job))
            {
                FigureLook figure = ArtLibrary.FigureOf(look);
                jobs[key] = ArtLibrary.Workers.Run(() => FigureSheet.PaintPush(figure));
                return null;
            }

            if (!job.IsCompleted)
            {
                return null;
            }

            jobs.Remove(key);
            Texture2D[] made = [.. job.Result.Select(i => (Texture2D)ImageTexture.CreateFromImage(i))];
            done[key] = made;
            order.Enqueue(key);
            while (order.Count > MaxLooks)
            {
                done.Remove(order.Dequeue());
            }

            return made;
        }
    }
}
