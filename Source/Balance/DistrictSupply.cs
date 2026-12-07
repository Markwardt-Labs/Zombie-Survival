namespace Markwardt.ZombieSurvival;

/// <summary>What one district offers a looter on average: how many containers and buildings it has and what a search of one of them turns up.</summary>
public sealed class DistrictSupply
{
    private IReadOnlyDictionary<string, float>? total;

    /// <summary>Gets the district.</summary>
    public required District District { get; init; }

    /// <summary>Gets the number of searchable containers in the district of one city.</summary>
    public required float Containers { get; init; }

    /// <summary>Gets the number of buildings in the district of one city.</summary>
    public required float Buildings { get; init; }

    /// <summary>Gets the number of street strips of the district.</summary>
    public required float Streets { get; init; }

    /// <summary>Gets the average width in pixels of the street strips of the district, which a looter walks along from door to door.</summary>
    public float StreetPixels { get; init; }

    /// <summary>Gets the average distance in pixels walked inside a building for each container searched.</summary>
    public float InteriorPixelsPerContainer { get; init; }

    /// <summary>Gets the average number of zombies waiting in a building of the district before group scaling.</summary>
    public float ZombiesPerBuilding { get; init; }

    /// <summary>Gets the expected count of every item in one rolled supply crate or cache of the district, per roll.</summary>
    public IReadOnlyDictionary<string, float> EventPerRoll { get; init; } = new Dictionary<string, float>();

    /// <summary>Gets the items in one search, counting the stack sizes.</summary>
    public required float ItemsPerSearch { get; init; }

    /// <summary>Gets the notes found per search, which are not counted as items.</summary>
    public required float NotesPerSearch { get; init; }

    /// <summary>Gets the expected count of every item per search.</summary>
    public required IReadOnlyDictionary<string, float> PerSearch { get; init; }

    /// <summary>Gets how many of the containers stand in the street or in a tunnel instead of in a building.</summary>
    public float StreetContainers { get; init; }

    /// <summary>Gets how many of the containers are furniture inside buildings.</summary>
    public float InteriorContainers => Containers - StreetContainers;

    /// <summary>Gets the containers of a building.</summary>
    public float ContainersPerBuilding => Buildings <= 0f ? 0f : InteriorContainers / Buildings;

    /// <summary>Gets the containers of a street strip, the ones in its buildings and the ones standing on it.</summary>
    public float ContainersPerStreet => Streets <= 0f ? 0f : Containers / Streets;

    /// <summary>Gets the buildings of a street.</summary>
    public float BuildingsPerStreet => Streets <= 0f ? 0f : Buildings / Streets;

    /// <summary>Gets the expected count of every item in the whole district of one city.</summary>
    public IReadOnlyDictionary<string, float> Total => total ??= PerSearch.ToDictionary(p => p.Key, p => p.Value * Containers);
}
