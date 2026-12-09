namespace Markwardt.ZombieSurvival;

/// <summary>Remembers the order cache keys were first used in and names the oldest ones to drop once more than a limit are held, so a cache keyed by city content (facades, building ends, manor exteriors) holds the last few cities instead of every city a session has ever started.</summary>
public sealed class RecentKeys<T>(int limit) where T : notnull
{
    private readonly Queue<T> order = new();

    private readonly HashSet<T> held = [];

    private readonly object gate = new();

    /// <summary>Gets how many keys are held.</summary>
    public int Count
    {
        get
        {
            lock (gate)
            {
                return held.Count;
            }
        }
    }

    /// <summary>Notes a key as used and returns the keys that must now be dropped, the oldest first. A key already held costs nothing and keeps its place.</summary>
    public List<T> Add(T key)
    {
        List<T> dropped = [];
        lock (gate)
        {
            if (!held.Add(key))
            {
                return dropped;
            }

            order.Enqueue(key);
            while (held.Count > limit)
            {
                T oldest = order.Dequeue();
                held.Remove(oldest);
                dropped.Add(oldest);
            }
        }

        return dropped;
    }
}
