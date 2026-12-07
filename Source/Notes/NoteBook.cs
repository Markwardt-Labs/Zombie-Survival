namespace Markwardt.ZombieSurvival;

/// <summary>The notes a player has read, in the order they were read.</summary>
public sealed class NoteBook
{
    private readonly List<NoteRead> read = [];

    /// <summary>Gets the notes read so far.</summary>
    public IReadOnlyList<NoteRead> Read => read;

    /// <summary>Returns whether a note was read.</summary>
    public bool Has(int index)
        => read.Any(r => r.Note == index);

    /// <summary>Returns what was read of a note, or null.</summary>
    public NoteRead? Find(int index)
        => read.FirstOrDefault(r => r.Note == index);

    /// <summary>Remembers a note. Returns false when it was read before.</summary>
    public bool Add(int index, int building = -1)
    {
        if (index < 0 || index >= NoteCatalog.Count || Has(index))
        {
            return false;
        }

        read.Add(new NoteRead { Note = index, Building = building });
        return true;
    }

    /// <summary>Returns the saved form.</summary>
    public List<NoteRead> ToData()
        => read.ToList();

    /// <summary>Replaces what was read with a saved list; bad and repeated entries are dropped.</summary>
    public void Load(IEnumerable<NoteRead>? data)
    {
        read.Clear();
        foreach (NoteRead entry in data ?? [])
        {
            Add(entry.Note, entry.Building);
        }
    }
}
