namespace Markwardt.ZombieSurvival;

/// <summary>Where one encounter stands and what it is made of. It is worked out from the seed alone, so every machine has the same plan, and it never changes: what has happened is kept in <see cref="EncounterState"/>.</summary>
public sealed class EncounterPlan
{
    /// <summary>Gets the key of the encounter, such as <c>enc:3:1</c>; it is the entry that marks the encounter done in the searched set of the world.</summary>
    public required string Key { get; init; }

    public required EncounterKind Kind { get; init; }

    public required int Zone { get; init; }

    /// <summary>Gets the number of the encounter within its street.</summary>
    public required int Index { get; init; }

    public required District District { get; init; }

    /// <summary>Gets the middle of the encounter, on the ground.</summary>
    public required Vector2 Anchor { get; init; }

    public required int Seed { get; init; }

    /// <summary>Gets the named places the pieces of the encounter stand on (their feet).</summary>
    public Dictionary<string, Vector2> Points { get; } = [];

    /// <summary>Gets the places a player acts from.</summary>
    public List<EncounterSpot> Spots { get; } = [];

    /// <summary>Returns a named point.</summary>
    public Vector2 Point(string name)
        => Points[name];

    /// <summary>Adds a piece standing at an offset from the anchor and returns where it stands.</summary>
    public Vector2 Put(string name, float dx, float dy)
    {
        Vector2 foot = new(MathF.Round(Anchor.X + dx), MathF.Round(Anchor.Y + dy));
        Points[name] = foot;
        return foot;
    }

    /// <summary>Adds a spot in front of a named piece.</summary>
    public void Spot(string name, float dy = 9f, float reachX = 34f, float reachY = 18f)
    {
        Vector2 foot = Points[name];
        Spots.Add(new EncounterSpot(name, new Vector2(foot.X, foot.Y + dy), reachX, reachY));
    }

    /// <summary>Returns the spot a position is in, or null.</summary>
    public EncounterSpot? SpotAt(Vector2 position)
        => Spots.FirstOrDefault(s => s.Reaches(position));
}
