namespace Markwardt.ZombieSurvival;

/// <summary>What has changed at the foraging sites: plants picked, wrecks stripped, water in the barrels and the snares out. The host changes it and tells everyone; it is saved with the game.</summary>
public sealed class ForageState
{
    private readonly Dictionary<int, double> picked = [];

    private readonly HashSet<int> stripped = [];

    private readonly Dictionary<int, int> barrels = [];

    private readonly List<Snare> snares = [];

    private readonly Dictionary<CatchLook, CatchRecord> records = [];

    private readonly Dictionary<int, ChumSave> chum = [];

    private int nextSnare = 1;

    /// <summary>Gets or sets the fish caught in all.</summary>
    public int Fish { get; set; }

    /// <summary>Gets or sets the times something was gathered.</summary>
    public int Gathered { get; set; }

    /// <summary>Gets the heaviest fish of each kind landed.</summary>
    public IReadOnlyDictionary<CatchLook, CatchRecord> Records => records;

    /// <summary>Notes a fish landed and returns whether it is the heaviest of its kind yet.</summary>
    public bool Record(CatchLook look, int grams, string angler)
    {
        if (!AnglingRules.IsFish(look))
        {
            return false;
        }

        CatchRecord? before = records.GetValueOrDefault(look);
        bool best = before == null || grams > before.Grams;
        records[look] = new CatchRecord { Look = (int)look, Grams = best ? grams : before!.Grams, Angler = best ? angler : before!.Angler, Count = (before?.Count ?? 0) + 1 };
        return best;
    }

    /// <summary>Returns the groundbait floating on a pond at a game second, or an empty text.</summary>
    public string Chum(int site, double now)
        => chum.TryGetValue(site, out ChumSave? thrown) && now < thrown.Until ? thrown.Item : string.Empty;

    /// <summary>Throws groundbait on a pond; returns false when it is no bait or some is still floating there.</summary>
    public bool ThrowChum(int site, string item, double now)
    {
        if (!AnglingRules.Baits.Contains(item) || Chum(site, now).Length > 0)
        {
            return false;
        }

        chum[site] = new ChumSave { Item = item, Until = now + AnglingRules.ChumSeconds };
        return true;
    }

    /// <summary>Gets the snares out.</summary>
    public IReadOnlyList<Snare> Snares => snares;

    /// <summary>Returns whether a plant site has something to pick at a game second.</summary>
    public bool PlantReady(int site, double now)
        => !picked.TryGetValue(site, out double readyAt) || ForageRules.IsReady(readyAt, now);

    /// <summary>Returns the seconds until a plant site is ready, or zero.</summary>
    public double PlantWait(int site, double now)
        => picked.TryGetValue(site, out double readyAt) ? Math.Max(0.0, readyAt - now) : 0.0;

    /// <summary>Picks a plant site; returns false when it was not ready.</summary>
    public bool Pick(int site, double now)
    {
        if (!PlantReady(site, now))
        {
            return false;
        }

        picked[site] = ForageRules.NextReady(now);
        Gathered++;
        return true;
    }

    /// <summary>Returns whether a wreck was stripped.</summary>
    public bool IsStripped(int site)
        => stripped.Contains(site);

    /// <summary>Strips a wreck; returns false when it was stripped already.</summary>
    public bool Strip(int site)
    {
        if (!stripped.Add(site))
        {
            return false;
        }

        Gathered++;
        return true;
    }

    /// <summary>Returns the units of water in a barrel.</summary>
    public int Water(int site)
        => barrels.GetValueOrDefault(site);

    /// <summary>Sets the water of a barrel.</summary>
    public void SetWater(int site, int units)
        => barrels[site] = Math.Clamp(units, 0, ForageRules.BarrelCapacity);

    /// <summary>Empties a barrel and returns what it held.</summary>
    public int Draw(int site)
    {
        int units = Water(site);
        if (units > 0)
        {
            barrels[site] = 0;
            Gathered++;
        }

        return units;
    }

    /// <summary>Lets a storm fill every barrel by some units; returns whether any gained water.</summary>
    public bool Rain(IEnumerable<int> sites, int units)
    {
        bool changed = false;
        foreach (int site in sites)
        {
            int before = Water(site);
            SetWater(site, before + units);
            changed |= Water(site) != before;
        }

        return changed;
    }

    /// <summary>Returns how many snares a player has out.</summary>
    public int SnaresOf(string owner)
        => snares.Count(s => s.Owner == owner);

    /// <summary>Sets a snare, or returns null when the player has all out already.</summary>
    public Snare? SetSnare(int zone, Vector2 position, string owner, double now)
    {
        if (SnaresOf(owner) >= ForageRules.MaxSnares)
        {
            return null;
        }

        Snare snare = new() { Id = nextSnare++, Zone = zone, Position = position, Owner = owner, SetAt = now };
        snares.Add(snare);
        return snare;
    }

    /// <summary>Takes a snare away; returns whether it was there.</summary>
    public bool RemoveSnare(int id)
        => snares.RemoveAll(s => s.Id == id) > 0;

    /// <summary>Returns the snare with an id, or null.</summary>
    public Snare? FindSnare(int id)
        => snares.FirstOrDefault(s => s.Id == id);

    /// <summary>Returns the saved form.</summary>
    public ForageData ToData()
        => new()
        {
            Picked = new Dictionary<int, double>(picked),
            Stripped = stripped.Order().ToList(),
            Barrels = barrels.Where(b => b.Value > 0).ToDictionary(b => b.Key, b => b.Value),
            Snares = snares.Select(s => new SnareSave { Id = s.Id, Zone = s.Zone, X = s.Position.X, Y = s.Position.Y, Owner = s.Owner, SetAt = s.SetAt, Checks = s.Checks }).ToList(),
            Fish = Fish,
            Gathered = Gathered,
            NextSnare = nextSnare,
            Records = records.Values.OrderBy(r => r.Look).ToList(),
            Chum = new Dictionary<int, ChumSave>(chum),
        };

    /// <summary>Takes over saved or synced state.</summary>
    public void Load(ForageData data)
    {
        picked.Clear();
        foreach (KeyValuePair<int, double> pair in data.Picked)
        {
            picked[pair.Key] = pair.Value;
        }

        stripped.Clear();
        stripped.UnionWith(data.Stripped);
        barrels.Clear();
        foreach (KeyValuePair<int, int> pair in data.Barrels)
        {
            barrels[pair.Key] = Math.Clamp(pair.Value, 0, ForageRules.BarrelCapacity);
        }

        snares.Clear();
        foreach (SnareSave save in data.Snares)
        {
            snares.Add(new Snare { Id = save.Id, Zone = save.Zone, Position = new Vector2(save.X, save.Y), Owner = save.Owner, SetAt = save.SetAt, Checks = save.Checks });
        }

        records.Clear();
        foreach (CatchRecord record in data.Records.Where(r => r.Look >= 0 && r.Look <= (int)CatchLook.Eel))
        {
            records[(CatchLook)record.Look] = record;
        }

        chum.Clear();
        foreach (KeyValuePair<int, ChumSave> pair in data.Chum.Where(c => AnglingRules.Baits.Contains(c.Value.Item)))
        {
            chum[pair.Key] = pair.Value;
        }

        Fish = data.Fish;
        Gathered = data.Gathered;
        nextSnare = Math.Max(data.NextSnare, (snares.Count == 0 ? 0 : snares.Max(s => s.Id)) + 1);
    }
}
