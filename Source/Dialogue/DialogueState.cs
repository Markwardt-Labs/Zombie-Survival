namespace Markwardt.ZombieSurvival;

/// <summary>What the host remembers of the talks: how often each person was talked to, how much they trust the players, the places each told of and the flags set. It is saved with the game and sent to joining players.</summary>
public sealed class DialogueState
{
    /// <summary>The most trust a person can have.</summary>
    public static readonly int MaxTrust = 5;

    private static readonly int useDay = 100;

    private readonly Dictionary<int, int> talked = [];

    private readonly Dictionary<int, int> trust = [];

    private readonly HashSet<string> flags = [];

    private readonly Dictionary<string, int> uses = [];

    private readonly Dictionary<string, HashSet<string>> told = [];

    /// <summary>Gets the flags set in talks.</summary>
    public IReadOnlySet<string> Flags => flags;

    /// <summary>Returns how many times a person was talked to.</summary>
    public int Talked(int id)
        => talked.GetValueOrDefault(id);

    /// <summary>Returns how much a person trusts the players.</summary>
    public int Trust(int id)
        => trust.GetValueOrDefault(id);

    /// <summary>Counts a talk with a person and returns how many there were before it.</summary>
    public int Talk(int id)
    {
        int before = Talked(id);
        talked[id] = before + 1;
        return before;
    }

    /// <summary>Changes the trust of a person within zero and the most. Returns whether it changed.</summary>
    public bool AddTrust(int id, int amount)
    {
        int before = Trust(id);
        int after = Math.Clamp(before + amount, 0, MaxTrust);
        trust[id] = after;
        return after != before;
    }

    /// <summary>Returns the places a person told of, as <see cref="RumorCatalog.PlaceKey"/> names them.</summary>
    public IReadOnlySet<string> Told(string person)
        => told.TryGetValue(person, out HashSet<string>? places) ? places : new HashSet<string>();

    /// <summary>Counts a place a person told of, up to <see cref="RumorCatalog.PlacesPerPerson"/> different ones. Returns whether it was new to what they told.</summary>
    public bool Tell(string person, string place)
    {
        if (person.Length == 0 || place.Length == 0)
        {
            return false;
        }

        if (!told.TryGetValue(person, out HashSet<string>? places))
        {
            places = [];
            told[person] = places;
        }

        return places.Count < RumorCatalog.PlacesPerPerson && places.Add(place);
    }

    /// <summary>Sets a flag. Returns whether it was new.</summary>
    public bool SetFlag(string flag)
        => flag.Length > 0 && flags.Add(flag);

    /// <summary>Returns how often a limited service was used on a day. Uses of other days do not count.</summary>
    public int Used(string key, int day)
        => uses.TryGetValue(key, out int packed) && packed / useDay == day ? packed % useDay : 0;

    /// <summary>Counts a use of a limited service on a day, forgetting the uses of earlier days. Returns how many there are now.</summary>
    public int Use(string key, int day)
    {
        int now = Math.Min(Used(key, day) + 1, useDay - 1);
        uses[key] = (day * useDay) + now;
        return now;
    }

    /// <summary>Gets the uses of a person's limited services on a day by service, for a dialogue to ask about.</summary>
    public IReadOnlyDictionary<string, int> UsesOn(int speaker, int day)
    {
        string prefix = $"{speaker}.";
        return uses.Keys.Where(k => k.StartsWith(prefix, StringComparison.Ordinal) && Used(k, day) > 0).ToDictionary(k => k[prefix.Length..], k => Used(k, day));
    }

    /// <summary>Returns the saved form.</summary>
    public DialogueData ToData()
        => new() { Talked = new Dictionary<int, int>(talked), Trust = trust.Where(t => t.Value > 0).ToDictionary(t => t.Key, t => t.Value), Flags = flags.Order().ToList(), Uses = new Dictionary<string, int>(uses), Told = told.ToDictionary(t => t.Key, t => t.Value.Order().ToList()) };

    /// <summary>Replaces everything with a saved state; a save from before talks existed is empty.</summary>
    public void Load(DialogueData? data)
    {
        talked.Clear();
        trust.Clear();
        flags.Clear();
        uses.Clear();
        told.Clear();
        if (data == null)
        {
            return;
        }

        foreach (KeyValuePair<int, int> pair in data.Talked.Where(t => t.Value > 0))
        {
            talked[pair.Key] = pair.Value;
        }

        foreach (KeyValuePair<int, int> pair in data.Trust)
        {
            trust[pair.Key] = Math.Clamp(pair.Value, 0, MaxTrust);
        }

        foreach (string flag in data.Flags.Where(f => f.Length > 0))
        {
            flags.Add(flag);
        }

        foreach (KeyValuePair<string, int> pair in data.Uses.Where(u => u.Key.Length > 0 && u.Value > 0))
        {
            uses[pair.Key] = pair.Value;
        }

        foreach (KeyValuePair<string, List<string>> pair in data.Told)
        {
            foreach (string place in pair.Value)
            {
                Tell(pair.Key, place);
            }
        }
    }
}

/// <summary>The saved and sent form of <see cref="DialogueState"/>.</summary>
public sealed record DialogueData
{
    /// <summary>Gets how many times each person was talked to, by id.</summary>
    public Dictionary<int, int> Talked { get; init; } = [];

    /// <summary>Gets how much each person trusts the players, by id.</summary>
    public Dictionary<int, int> Trust { get; init; } = [];

    /// <summary>Gets the flags set in talks.</summary>
    public List<string> Flags { get; init; } = [];

    /// <summary>Gets the uses of limited services, as the day times a hundred plus the uses that day, by key.</summary>
    public Dictionary<string, int> Uses { get; init; } = [];

    /// <summary>Gets the places each person told of, by <see cref="DialogueSpeaker.Teller"/>.</summary>
    public Dictionary<string, List<string>> Told { get; init; } = [];
}
