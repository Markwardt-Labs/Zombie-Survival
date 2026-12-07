namespace Markwardt.ZombieSurvival;

/// <summary>What the street of a planned district is built from: the kinds of building and how likely each is, the kinds that must appear, and the names its signs show.</summary>
public sealed class DistrictProfile
{
    public required District District { get; init; }

    public required Dictionary<BuildingType, float> Weights { get; init; }

    /// <summary>Gets the kinds that should appear, once for each time they are listed; they are favoured until they do.</summary>
    public BuildingType[] Required { get; init; } = [];

    /// <summary>Gets the names a kind of building can have in this district.</summary>
    public Dictionary<BuildingType, string[]> Names { get; init; } = [];

    /// <summary>Returns the weight of a kind given the kinds already placed on the street.</summary>
    public float WeightOf(BuildingType type, IEnumerable<BuildingType> placed)
    {
        float weight = Weights[type];
        int need = Required.Count(t => t == type);
        return need > 0 && placed.Count(t => t == type) < need ? weight * 8f : weight;
    }

    /// <summary>Returns the sign name for the next building of a kind, or null to use the made up one once the names of the kind are used up.</summary>
    public string? NameFor(BuildingType type, int sameKindBefore, int rotation)
        => Names.TryGetValue(type, out string[]? list) && sameKindBefore < list.Length ? list[(sameKindBefore + rotation) % list.Length] : null;
}
