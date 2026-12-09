namespace Markwardt.ZombieSurvival;

/// <summary>What one player knows of the locations that have to be found (sources, specialists, special places and survivors in hiding), the pity of their searches and the location the compass points at. It is local to the player and saved with them. The base, outposts and stations are never stored: the campaign state is what makes them known.</summary>
public sealed class LocationBook
{
    private readonly List<LocationId> known = [];

    private readonly HashSet<LocationId> set = [];

    private readonly HashSet<LocationId> archived = [];

    /// <summary>Raised once for every location the player comes across in play with <see cref="Discover"/>, never for one that is loaded, merged or known already. It is how the interface tells the player.</summary>
    public event Action<LocationId>? Discovered;

    /// <summary>Gets a number that changes whenever something was found or tracked, so menus can redraw.</summary>
    public int Version { get; private set; }

    /// <summary>Gets the known locations in the order they were found.</summary>
    public IReadOnlyList<LocationId> Known => known;

    /// <summary>Gets or sets the pity: how many fruitless information searches in a row the player has made, weighted by how promising they were.</summary>
    public float Pity { get; set; }

    /// <summary>Gets the location the compass points at, or null.</summary>
    public LocationId? Tracked { get; private set; }

    /// <summary>Gets the locations the player archived. Only locations that have to be found can be archived (<see cref="LocationListModel.CanArchive"/>); one that is learned later is never in it.</summary>
    public IReadOnlyCollection<LocationId> Archived => archived;

    /// <summary>Returns whether a location is in the archive.</summary>
    public bool IsArchived(LocationId id)
        => archived.Contains(id);

    /// <summary>Moves a known location to the archive. The compass stops pointing at it. Returns false for a location that is unknown, cannot be archived or is archived already.</summary>
    public bool Archive(LocationId id)
    {
        if (!LocationListModel.CanArchive(id) || !set.Contains(id) || !archived.Add(id))
        {
            return false;
        }

        if (Tracked == id)
        {
            Tracked = null;
        }

        Version++;
        return true;
    }

    /// <summary>Takes a location out of the archive. Returns false when it was not in it.</summary>
    public bool Restore(LocationId id)
    {
        if (!archived.Remove(id))
        {
            return false;
        }

        Version++;
        return true;
    }

    /// <summary>Returns whether a location is known.</summary>
    public bool Has(LocationId id)
        => set.Contains(id);

    /// <summary>Learns a location. Returns false when it was known already or is a kind that is not stored.</summary>
    public bool Add(LocationId id)
    {
        if (id.Kind is LocationKind.Base or LocationKind.Outpost or LocationKind.Node || !set.Add(id))
        {
            return false;
        }

        known.Add(id);
        Version++;
        return true;
    }

    /// <summary>Learns a location the player came across in play and raises <see cref="Discovered"/> when it was new. Returns false when it was known already or is a kind that is not stored.</summary>
    public bool Discover(LocationId id)
    {
        if (!Add(id))
        {
            return false;
        }

        Discovered?.Invoke(id);
        return true;
    }

    /// <summary>Points the compass at a location, or at nothing with null. An archived location cannot be tracked until it is restored.</summary>
    public void Track(LocationId? id)
    {
        if (id is { } want && archived.Contains(want))
        {
            id = null;
        }

        if (Tracked != id)
        {
            Tracked = id;
            Version++;
        }
    }

    /// <summary>Returns the saved form.</summary>
    public LocationData ToData()
        => new() { Known = known.Select(k => k.Key).ToList(), Pity = Pity, Tracked = Tracked?.Key ?? string.Empty, Archived = archived.Select(a => a.Key).Order().ToList() };

    /// <summary>Replaces what is known with a saved form; entries that are not locations are dropped.</summary>
    public void Load(LocationData? data)
    {
        known.Clear();
        set.Clear();
        archived.Clear();
        Tracked = null;
        Pity = data == null ? 0f : Math.Clamp(data.Pity, 0f, 1000f);
        foreach (string key in data?.Known ?? [])
        {
            if (LocationId.TryParse(key, out LocationId id))
            {
                Add(id);
            }
        }

        ReadArchive(data);
        Tracked = LocationId.TryParse(data?.Tracked, out LocationId tracked) && !archived.Contains(tracked) ? tracked : null;
        Version++;
    }

    /// <summary>Adds what a data form knows to what is known now and takes the tracked location and the archive of the form, which only its own machine can change. The pity stays: the host owns it. A machine that was told of a find the other side has not seen yet loses nothing this way.</summary>
    public void Merge(LocationData? data)
    {
        if (data == null)
        {
            return;
        }

        foreach (string key in data.Known)
        {
            if (LocationId.TryParse(key, out LocationId id))
            {
                Add(id);
            }
        }

        ReadArchive(data);
        Track(LocationId.TryParse(data.Tracked, out LocationId tracked) && set.Contains(tracked) ? tracked : null);
    }

    // The archive is a choice of the player on their own machine, so the form replaces it like the tracked location, and only for what the book can archive.
    private void ReadArchive(LocationData? data)
    {
        archived.Clear();
        foreach (string key in data?.Archived ?? [])
        {
            if (LocationId.TryParse(key, out LocationId id) && LocationListModel.CanArchive(id))
            {
                archived.Add(id);
            }
        }
    }
}
