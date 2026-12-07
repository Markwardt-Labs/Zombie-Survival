namespace Markwardt.ZombieSurvival;

/// <summary>The counters of the whole game that no other system keeps: kills by kind, distance, districts, nights and the like. The host counts them, saves them and shares them with the other players.</summary>
public sealed class ProgressStats
{
    private readonly Dictionary<ZombieKind, int> kinds = [];

    private readonly HashSet<int> districts = [];

    private readonly HashSet<string> hints = [];

    /// <summary>Gets or sets the metres walked by all players.</summary>
    public float Distance { get; set; }

    /// <summary>Gets or sets the hostile survivors put down.</summary>
    public int HostileKills { get; set; }

    /// <summary>Gets or sets the route blockages cleared.</summary>
    public int Blockages { get; set; }

    /// <summary>Gets or sets the ambushes that struck a route.</summary>
    public int Ambushes { get; set; }

    /// <summary>Gets or sets the raids repelled.</summary>
    public int Raids { get; set; }

    /// <summary>Gets or sets the hordes survived with nobody hurt.</summary>
    public int NoHitHordes { get; set; }

    /// <summary>Gets or sets the nights lived through.</summary>
    public int Nights { get; set; }

    /// <summary>Gets or sets the tunnels crossed.</summary>
    public int Tunnels { get; set; }

    /// <summary>Gets or sets the deaths of players.</summary>
    public int Deaths { get; set; }

    /// <summary>Gets or sets the drinks of safe water.</summary>
    public int SafeDrinks { get; set; }

    /// <summary>Gets or sets the largest party that has gone out with a player.</summary>
    public int BestParty { get; set; }

    /// <summary>Gets or sets the seconds played as last told by the host.</summary>
    public double PlaySeconds { get; set; }

    /// <summary>Gets the zombies put down by kind.</summary>
    public IReadOnlyDictionary<ZombieKind, int> KindKills => kinds;

    /// <summary>Gets the zombies put down in all.</summary>
    public int TotalKills => kinds.Values.Sum();

    /// <summary>Gets the number of different kinds put down.</summary>
    public int KindsKilled => kinds.Count;

    /// <summary>Gets the districts entered.</summary>
    public IReadOnlySet<int> Districts => districts;

    /// <summary>Gets the hints already shown.</summary>
    public IReadOnlySet<string> HintsShown => hints;

    /// <summary>Counts a zombie put down.</summary>
    public void AddKill(ZombieKind kind)
        => kinds[kind] = kinds.GetValueOrDefault(kind) + 1;

    /// <summary>Notes that a district was entered; returns true the first time.</summary>
    public bool Visit(District district)
        => districts.Add((int)district);

    /// <summary>Notes that a hint was shown; returns true the first time.</summary>
    public bool ShowHint(string id)
        => hints.Add(id);

    /// <summary>Returns the saved form.</summary>
    public ProgressData ToData()
        => new()
        {
            Distance = Distance,
            Kinds = kinds.ToDictionary(k => k.Key.ToString(), k => k.Value),
            Districts = districts.Order().ToList(),
            HostileKills = HostileKills,
            Blockages = Blockages,
            Ambushes = Ambushes,
            Raids = Raids,
            NoHitHordes = NoHitHordes,
            Nights = Nights,
            Tunnels = Tunnels,
            Deaths = Deaths,
            SafeDrinks = SafeDrinks,
            BestParty = BestParty,
            PlaySeconds = PlaySeconds,
            Hints = hints.Order().ToList(),
        };

    /// <summary>Takes over saved or synced counters. Hints already shown here stay shown.</summary>
    public void Load(ProgressData data)
    {
        Distance = data.Distance;
        kinds.Clear();
        foreach (KeyValuePair<string, int> pair in data.Kinds)
        {
            if (Enum.TryParse(pair.Key, out ZombieKind kind) && pair.Value > 0)
            {
                kinds[kind] = pair.Value;
            }
        }

        districts.Clear();
        districts.UnionWith(data.Districts.Where(d => Enum.IsDefined((District)d)));
        HostileKills = data.HostileKills;
        Blockages = data.Blockages;
        Ambushes = data.Ambushes;
        Raids = data.Raids;
        NoHitHordes = data.NoHitHordes;
        Nights = data.Nights;
        Tunnels = data.Tunnels;
        Deaths = data.Deaths;
        SafeDrinks = data.SafeDrinks;
        BestParty = data.BestParty;
        PlaySeconds = data.PlaySeconds;
        hints.UnionWith(data.Hints);
    }
}
