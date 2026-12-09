namespace Markwardt.ZombieSurvival;

/// <summary>
/// A bounded cache of painted sheets that drops the one used longest ago. Dropping only lets go of the cache's own hold:
/// nothing is freed, so a sheet that somebody still shows stays whole, and asking for it again takes that same sheet back
/// instead of painting a second one. A dropped sheet nobody holds goes with the next garbage collection. Main thread only.
/// </summary>
public sealed class SheetCache<T>(int capacity)
    where T : class
{
    private readonly Dictionary<string, LinkedListNode<(string Key, T Sheet)>> held = [];

    private readonly LinkedList<(string Key, T Sheet)> order = new();

    private readonly Dictionary<string, WeakReference<T>> dropped = [];

    /// <summary>Gets how many sheets the cache holds at most.</summary>
    public int Capacity { get; } = capacity;

    /// <summary>Gets how many sheets the cache holds now.</summary>
    public int Count => held.Count;

    /// <summary>Gets how many sheets were dropped since the start.</summary>
    public int Dropped { get; private set; }

    /// <summary>Returns whether a sheet can be had without painting it.</summary>
    public bool Contains(string key)
        => held.ContainsKey(key) || (dropped.TryGetValue(key, out WeakReference<T>? old) && old.TryGetTarget(out _));

    /// <summary>Gets a sheet and counts it as just used.</summary>
    public bool TryGet(string key, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T? sheet)
    {
        if (held.TryGetValue(key, out LinkedListNode<(string Key, T Sheet)>? node))
        {
            order.Remove(node);
            order.AddFirst(node);
            sheet = node.Value.Sheet;
            return true;
        }

        if (dropped.TryGetValue(key, out WeakReference<T>? old) && old.TryGetTarget(out sheet))
        {
            Add(key, sheet);
            return true;
        }

        sheet = null;
        return false;
    }

    /// <summary>Keeps a sheet as the one used last, dropping the oldest when there is no room.</summary>
    public void Add(string key, T sheet)
    {
        if (held.TryGetValue(key, out LinkedListNode<(string Key, T Sheet)>? node))
        {
            order.Remove(node);
        }

        held[key] = order.AddFirst((key, sheet));
        dropped.Remove(key);
        while (held.Count > Capacity)
        {
            (string oldest, T gone) = order.Last!.Value;
            order.RemoveLast();
            held.Remove(oldest);
            dropped[oldest] = new WeakReference<T>(gone);
            Dropped++;
        }
    }
}
