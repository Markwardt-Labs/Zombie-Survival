namespace Markwardt.ZombieSurvival;

/// <summary>The traps lying in the world. The host owns it and decides when they go off; every peer keeps a copy to draw them and to count how many each player has out. Traps are not saved.</summary>
public sealed class TrapRoster
{
    private readonly List<TrapState> traps = [];

    private int nextId = 1;

    /// <summary>Gets every trap.</summary>
    public IReadOnlyList<TrapState> All => traps;

    /// <summary>Counts the traps of a peer; a bedroll is not a trap and does not count.</summary>
    public int CountOf(int owner)
        => traps.Count(t => t.Owner == owner && t.Kind != TrapKind.Bedroll);

    /// <summary>Finds the bedroll a peer has rolled out, or null.</summary>
    public TrapState? BedrollOf(int owner)
        => traps.FirstOrDefault(t => t.Owner == owner && t.Kind == TrapKind.Bedroll);

    /// <summary>Sets a new trap with a fresh id (host side), or returns null when the owner has too many out. The limit grows with a Trap Shed (<paramref name="shed"/>) and the mechanics skill (<paramref name="extra"/>), the same as the check on the machine of the player.</summary>
    public TrapState? Place(TrapKind kind, int zone, Vector2 position, int owner, bool shed = false, int extra = 0)
    {
        if (kind == TrapKind.Bedroll ? BedrollOf(owner) != null : !TrapRules.CanPlace(CountOf(owner), shed, extra))
        {
            return null;
        }

        TrapState trap = new() { Id = nextId++, Kind = kind, Zone = zone, Position = position, Owner = owner, Timer = kind == TrapKind.Noise ? TrapRules.NoiseSeconds : 0f };
        traps.Add(trap);
        return trap;
    }

    /// <summary>Adds a trap the host announced (client side); an id already known is ignored.</summary>
    public void Mirror(TrapState trap)
    {
        if (traps.All(t => t.Id != trap.Id))
        {
            traps.Add(trap);
            nextId = Math.Max(nextId, trap.Id + 1);
        }
    }

    /// <summary>Finds a trap by id.</summary>
    public TrapState? Find(int id)
        => traps.FirstOrDefault(t => t.Id == id);

    /// <summary>Removes a trap; returns whether it was there.</summary>
    public bool Remove(int id)
        => traps.RemoveAll(t => t.Id == id) > 0;

    /// <summary>Lists the traps of a zone.</summary>
    public IEnumerable<TrapState> InZone(int zone)
        => traps.Where(t => t.Zone == zone);

    /// <summary>Finds the trap of a peer nearest to a point within reach that can still be picked up, or null.</summary>
    public TrapState? PickableNear(int owner, int zone, Vector2 point)
        => traps.Where(t => t.Owner == owner && t.Zone == zone && !t.Sprung && t.Position.DistanceTo(point) <= TrapRules.PickupReach).OrderBy(t => t.Position.DistanceTo(point)).FirstOrDefault();

    /// <summary>Serializes the traps for a player who has just joined.</summary>
    public string Serialize()
        => JsonSerializer.Serialize(traps.Where(t => !t.Sprung).Select(t => new[] { t.Id, (int)t.Kind, t.Zone, t.Owner, (int)MathF.Round(t.Position.X), (int)MathF.Round(t.Position.Y), (int)MathF.Round(t.Timer * 10f) }).ToList());

    /// <summary>Reads traps written by <see cref="Serialize"/>.</summary>
    public void Load(string json)
    {
        List<int[]>? entries = string.IsNullOrEmpty(json) ? null : JsonSerializer.Deserialize<List<int[]>>(json);
        if (entries == null)
        {
            return;
        }

        foreach (int[] entry in entries.Where(e => e.Length >= 7 && Enum.IsDefined((TrapKind)(byte)e[1])))
        {
            Mirror(new TrapState { Id = entry[0], Kind = (TrapKind)(byte)entry[1], Zone = entry[2], Owner = entry[3], Position = new Vector2(entry[4], entry[5]), Timer = entry[6] / 10f });
        }
    }
}
