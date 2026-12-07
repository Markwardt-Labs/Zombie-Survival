namespace Markwardt.ZombieSurvival;

/// <summary>A district of the built city: its access type and every zone that belongs to it.</summary>
public sealed class DistrictInfo
{
    public required District District { get; init; }

    public required AccessType Access { get; init; }

    public required string Name { get; init; }

    /// <summary>Gets the surface zones (streets) of the district, where its buildings stand.</summary>
    public List<int> Streets { get; } = [];

    /// <summary>Gets the access zones (tunnels, rubble streets, large sewers) that lead through or into the district.</summary>
    public List<int> AccessZones { get; } = [];

    /// <summary>Gets the ids of the gates by which the district is entered from the previous one.</summary>
    public List<int> Entrances { get; } = [];
}
