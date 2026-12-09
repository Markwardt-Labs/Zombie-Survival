namespace Markwardt.ZombieSurvival;

/// <summary>The blockers of one zone: a list that counts its changes, so the index that finds the blockers near an x is rebuilt only after one.</summary>
public sealed class BlockerList : ICollection<Rect2>, IReadOnlyList<Rect2>
{
    private readonly List<Rect2> items = [];

    /// <summary>Gets a number that is different after every change.</summary>
    public int Version { get; private set; }

    /// <inheritdoc />
    public int Count => items.Count;

    /// <inheritdoc />
    bool ICollection<Rect2>.IsReadOnly => false;

    /// <inheritdoc />
    public Rect2 this[int index] => items[index];

    /// <inheritdoc />
    public void Add(Rect2 item)
    {
        items.Add(item);
        Version++;
    }

    /// <summary>Adds several blockers.</summary>
    public void AddRange(IEnumerable<Rect2> more)
    {
        items.AddRange(more);
        Version++;
    }

    /// <inheritdoc />
    public bool Remove(Rect2 item)
    {
        bool removed = items.Remove(item);
        Version++;
        return removed;
    }

    /// <summary>Removes the blocker at a position.</summary>
    public void RemoveAt(int index)
    {
        items.RemoveAt(index);
        Version++;
    }

    /// <summary>Removes a run of blockers.</summary>
    public void RemoveRange(int index, int count)
    {
        items.RemoveRange(index, count);
        Version++;
    }

    /// <summary>Removes every blocker that matches and returns how many.</summary>
    public int RemoveAll(Predicate<Rect2> match)
    {
        int removed = items.RemoveAll(match);
        Version++;
        return removed;
    }

    /// <inheritdoc />
    public void Clear()
    {
        items.Clear();
        Version++;
    }

    /// <summary>Returns the position of the first blocker that matches, or -1.</summary>
    public int FindIndex(Predicate<Rect2> match)
        => items.FindIndex(match);

    /// <summary>Returns the position of a blocker, or -1.</summary>
    public int IndexOf(Rect2 item)
        => items.IndexOf(item);

    /// <inheritdoc />
    public bool Contains(Rect2 item)
        => items.Contains(item);

    /// <inheritdoc />
    public void CopyTo(Rect2[] array, int arrayIndex)
        => items.CopyTo(array, arrayIndex);

    /// <summary>Walks the blockers in the order they were added, without allocating.</summary>
    public List<Rect2>.Enumerator GetEnumerator()
        => items.GetEnumerator();

    /// <inheritdoc />
    IEnumerator<Rect2> IEnumerable<Rect2>.GetEnumerator()
        => items.GetEnumerator();

    /// <inheritdoc />
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        => items.GetEnumerator();
}
