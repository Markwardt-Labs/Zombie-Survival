namespace Markwardt.ZombieSurvival;

/// <summary>How far an indoor hazard has gone. The numbers go over the network, so new values are only appended.</summary>
public enum IndoorHazardStage : byte
{
    /// <summary>Sagging, but whole.</summary>
    Whole = 0,

    /// <summary>Boards that have creaked and split.</summary>
    Cracked = 1,

    /// <summary>A ceiling that has begun to give and is about to come down.</summary>
    Falling = 2,

    /// <summary>A hole in the floor, or a ceiling lying on it.</summary>
    Sprung = 3,
}

/// <summary>What has happened to the indoor hazards, as it is saved and sent to a joining player.</summary>
public sealed record IndoorHazardData
{
    /// <summary>Gets the boards that have creaked and split but still hold.</summary>
    public List<int> Cracked { get; init; } = [];

    /// <summary>Gets the floors that gave way and the ceilings that came down.</summary>
    public List<int> Sprung { get; init; } = [];

    /// <summary>Gets the seconds left of the ceilings falling now, sent to a joining player only.</summary>
    public Dictionary<int, float> Falling { get; init; } = [];
}

/// <summary>Which indoor hazards have cracked, are falling or have gone. The host changes it and every machine mirrors it.</summary>
public sealed class IndoorHazardState
{
    private readonly HashSet<int> cracked = [];

    private readonly HashSet<int> sprung = [];

    private readonly Dictionary<int, float> falling = [];

    /// <summary>Gets the ceilings on their way down with the seconds each has left.</summary>
    public IReadOnlyDictionary<int, float> Falling => falling;

    /// <summary>Returns how far a hazard has gone.</summary>
    public IndoorHazardStage Stage(int id)
        => sprung.Contains(id) ? IndoorHazardStage.Sprung : falling.ContainsKey(id) ? IndoorHazardStage.Falling : cracked.Contains(id) ? IndoorHazardStage.Cracked : IndoorHazardStage.Whole;

    /// <summary>Moves a hazard to a stage; one that has gone stays gone.</summary>
    public void Set(int id, IndoorHazardStage stage, float seconds = 0f)
    {
        if (sprung.Contains(id))
        {
            return;
        }

        switch (stage)
        {
            case IndoorHazardStage.Cracked:
                cracked.Add(id);
                break;
            case IndoorHazardStage.Falling:
                falling[id] = seconds > 0f ? seconds : IndoorHazardRules.FallSeconds;
                break;
            case IndoorHazardStage.Sprung:
                cracked.Remove(id);
                falling.Remove(id);
                sprung.Add(id);
                break;
        }
    }

    /// <summary>Counts the falls down and returns the ceilings that land now; only the host acts on them.</summary>
    public IReadOnlyList<int> Advance(float dt)
    {
        List<int> landed = [];
        foreach (int id in falling.Keys.ToList())
        {
            falling[id] = Math.Max(0f, falling[id] - dt);
            if (falling[id] <= 0f)
            {
                landed.Add(id);
            }
        }

        return landed;
    }

    /// <summary>Returns what the save keeps: a ceiling that is falling counts as fallen.</summary>
    public IndoorHazardData ToSave()
        => new() { Cracked = [.. cracked.Order()], Sprung = [.. sprung.Concat(falling.Keys).Distinct().Order()] };

    /// <summary>Returns what a joining player is told, with the time left of what is falling.</summary>
    public IndoorHazardData ToSync()
        => new() { Cracked = [.. cracked.Order()], Sprung = [.. sprung.Order()], Falling = new Dictionary<int, float>(falling) };

    /// <summary>Replaces everything with a saved or sent form.</summary>
    public void Load(IndoorHazardData? data)
    {
        cracked.Clear();
        sprung.Clear();
        falling.Clear();
        if (data == null)
        {
            return;
        }

        cracked.UnionWith(data.Cracked);
        sprung.UnionWith(data.Sprung);
        foreach ((int id, float left) in data.Falling)
        {
            Set(id, IndoorHazardStage.Falling, left);
        }
    }
}
