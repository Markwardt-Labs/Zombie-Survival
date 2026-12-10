namespace Markwardt.ZombieSurvival;

/// <summary>Decides whether the unreliable snapshot of a list of figures still goes out: always while the list holds any, and a few more times after it empties, so every client drops its last figures even when a packet is lost.</summary>
public sealed class SnapshotTail
{
    /// <summary>How many empty snapshots follow the last figure.</summary>
    public static readonly int Repeats = 10;

    private int left;

    /// <summary>Returns whether a snapshot of a list with this many figures is to be sent now.</summary>
    public bool Due(int count)
    {
        if (count > 0)
        {
            left = Repeats;
            return true;
        }

        if (left <= 0)
        {
            return false;
        }

        left--;
        return true;
    }
}
