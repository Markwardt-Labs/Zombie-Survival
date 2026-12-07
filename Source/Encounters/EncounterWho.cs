namespace Markwardt.ZombieSurvival;

/// <summary>A player as the encounter rules see them: where they stand and what the bag holds.</summary>
public sealed record EncounterWho(Vector2 Position, Func<string, int> Count, string? Held = null)
{
    /// <summary>Returns whether the bag holds at least one of an item.</summary>
    public bool Has(string id)
        => Count(id) > 0;

    /// <summary>Returns the first of several items that the bag holds, or null.</summary>
    public string? FirstOf(params string[] ids)
        => ids.FirstOrDefault(Has);

    /// <summary>Returns the first of several items that the bag holds at least a number of, or null.</summary>
    public string? FirstWith(int count, params string[] ids)
        => ids.FirstOrDefault(i => Count(i) >= count);
}
