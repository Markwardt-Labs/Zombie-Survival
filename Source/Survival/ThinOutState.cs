namespace Markwardt.ZombieSurvival;

/// <summary>How a look at a player's hiding changes the thinning of the crowd that lost them.</summary>
public enum ThinOutEdge
{
    /// <summary>Nothing new.</summary>
    None,

    /// <summary>The player has just hidden and there is no crowd yet: the host counts one.</summary>
    NeedsCrowd,

    /// <summary>The player has hidden again within the reset time and the same crowd carries on.</summary>
    Resumed,
}

/// <summary>What the host keeps for one player about the zombies that lost them: who chased them lately, the crowd counted when they hid, the seconds hidden, which zombies are walking off, how many are gone and which note was shown. It is transient and never saved.</summary>
public sealed class ThinOutState
{
    private readonly Dictionary<int, float> chased = [];

    private readonly HashSet<int> members = [];

    private readonly Dictionary<int, float> leaving = [];

    private readonly HashSet<int> kept = [];

    private bool wasHidden;

    /// <summary>Gets how many zombies the crowd had when the player hid, or 0 while there is none.</summary>
    public int CrowdSize { get; private set; }

    /// <summary>Gets how many zombies of the crowd have been removed.</summary>
    public int Removed { get; private set; }

    /// <summary>Gets the note stage shown: 0 none, 1 the quieter note, 2 the very quiet note.</summary>
    public int Stage { get; private set; }

    /// <summary>Gets the seconds the player has hidden since the crowd was counted.</summary>
    public float HiddenSeconds { get; private set; }

    /// <summary>Gets the seconds since the player left their hiding place.</summary>
    public float AwaySeconds { get; private set; }

    /// <summary>Gets the seed that orders who leaves first.</summary>
    public int Seed { get; private set; }

    /// <summary>Gets whether a crowd is being thinned.</summary>
    public bool Active => CrowdSize > 0;

    /// <summary>Gets the ids of the crowd.</summary>
    public IReadOnlyCollection<int> Members => members;

    /// <summary>Gets the zombies walking off, with the time they were sent.</summary>
    public IReadOnlyDictionary<int, float> Leaving => leaving;

    /// <summary>Notes that a zombie is chasing the player at a time.</summary>
    public void NoteChasing(int id, float now)
        => chased[id] = now;

    /// <summary>Returns the ids of the zombies that chased the player within <see cref="ThinOutRules.ChaseMemory"/> seconds of a time, and forgets the older ones.</summary>
    public List<int> Chasers(float now)
    {
        foreach (int id in chased.Where(c => now - c.Value > ThinOutRules.ChaseMemory).Select(c => c.Key).ToList())
        {
            chased.Remove(id);
        }

        return [.. chased.Keys];
    }

    /// <summary>Moves on by some seconds with whether the player is hidden: counts the hidden seconds while the crowd is active, pauses them out of hiding and forgets the crowd after <see cref="ThinOutRules.ResetAfter"/> seconds away. Returns what the host should do about a hide that just began.</summary>
    public ThinOutEdge Update(bool hidden, float seconds)
    {
        ThinOutEdge edge = ThinOutEdge.None;
        if (hidden)
        {
            if (!wasHidden)
            {
                edge = Active ? ThinOutEdge.Resumed : ThinOutEdge.NeedsCrowd;
            }

            AwaySeconds = 0f;
            if (Active)
            {
                HiddenSeconds += seconds;
            }
        }
        else
        {
            AwaySeconds += seconds;
            if (Active && AwaySeconds > ThinOutRules.ResetAfter)
            {
                Reset();
            }
        }

        wasHidden = hidden;
        return edge;
    }

    /// <summary>Starts a crowd of the given zombies. An empty one starts nothing.</summary>
    public void Begin(IEnumerable<int> ids, int seed)
    {
        Reset();
        members.UnionWith(ids);
        CrowdSize = members.Count;
        Seed = seed;
    }

    /// <summary>Forgets the crowd and everything counted for it; who chased the player lately stays.</summary>
    public void Reset()
    {
        members.Clear();
        leaving.Clear();
        kept.Clear();
        CrowdSize = 0;
        Removed = 0;
        Stage = 0;
        HiddenSeconds = 0f;
    }

    /// <summary>Returns whether a zombie is part of the crowd.</summary>
    public bool IsMember(int id)
        => members.Contains(id);

    /// <summary>Returns whether a zombie was given up on and is left alone.</summary>
    public bool IsKept(int id)
        => kept.Contains(id);

    /// <summary>Notes that a zombie was sent away at a time.</summary>
    public void Send(int id, float now)
        => leaving[id] = now;

    /// <summary>Forgets a zombie that walked off and is gone for another reason than the thinning, such as a kill.</summary>
    public void Drop(int id)
        => leaving.Remove(id);

    /// <summary>Notes that a zombie that was walking off is gone for good.</summary>
    public void Finish(int id)
    {
        if (leaving.Remove(id))
        {
            Removed++;
        }
    }

    /// <summary>Gives up on a zombie that was sent away: it is left alone from now on.</summary>
    public void Keep(int id)
    {
        leaving.Remove(id);
        kept.Add(id);
    }

    /// <summary>Takes the stage a number of zombies left in the crowd reaches, if it is higher than the one shown: returns it once, and 0 after.</summary>
    public int Reach(int left)
    {
        int stage = ThinOutRules.Stage(CrowdSize, left);
        if (stage <= Stage)
        {
            return 0;
        }

        Stage = stage;
        return stage;
    }
}
