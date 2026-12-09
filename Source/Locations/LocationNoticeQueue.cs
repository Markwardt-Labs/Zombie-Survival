namespace Markwardt.ZombieSurvival;

/// <summary>The locations the local player learned and has not been told of yet, in the order they were learned. Notes are shown one after another; after <see cref="MaxInRun"/> in a row the rest are folded into one "and N more" note, so a handful of finds in one moment never keeps the corner busy.</summary>
public sealed class LocationNoticeQueue
{
    /// <summary>How many single notes show in a row before the rest are summed up.</summary>
    public static readonly int MaxInRun = 3;

    private readonly List<(LocationId Id, string Name, LocationKind Kind)> pending = [];

    private int run;

    /// <summary>Gets how many locations wait to be shown.</summary>
    public int Pending => pending.Count;

    /// <summary>Adds a location. One that already waits is not added twice.</summary>
    public void Enqueue(LocationId id, string name, LocationKind kind)
    {
        if (pending.All(p => p.Id != id))
        {
            pending.Add((id, name, kind));
        }
    }

    /// <summary>Takes the next note, or null when nothing waits. Past the run limit, two or more waiting locations come as one note: "and N more".</summary>
    public LocationNotice? Next()
    {
        if (pending.Count == 0)
        {
            run = 0;
            return null;
        }

        if (run >= MaxInRun && pending.Count > 1)
        {
            int rest = pending.Count;
            pending.Clear();
            run = 0;
            return new LocationNotice(null, LocationNotice.Many, $"and {rest} more");
        }

        (LocationId _, string name, LocationKind kind) = pending[0];
        pending.RemoveAt(0);
        run++;
        return new LocationNotice(kind, LocationNotice.One, name);
    }

    /// <summary>Forgets everything that waits.</summary>
    public void Clear()
    {
        pending.Clear();
        run = 0;
    }
}
