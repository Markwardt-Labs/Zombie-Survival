namespace Markwardt.ZombieSurvival;

/// <summary>What the world offers a board when it is written: the seed and day, how far the campaign has come and the places jobs can use.</summary>
public sealed record ContractContext
{
    public required int Seed { get; init; }

    public required int Day { get; init; }

    /// <summary>Gets how many groups of the campaign are revealed.</summary>
    public required int Group { get; init; }

    public required DifficultyLevel Difficulty { get; init; }

    /// <summary>Gets the districts that have streets.</summary>
    public required IReadOnlyList<District> Districts { get; init; }

    /// <summary>Gets the street spots survey and salvage jobs can use, by district.</summary>
    public required IReadOnlyDictionary<District, IReadOnlyList<ContractSpot>> Sites { get; init; }

    /// <summary>Gets the claimed outposts that are buildings, which a delivery can go to.</summary>
    public IReadOnlyList<int> Outposts { get; init; } = [];

    /// <summary>Gets the buildings an escort can walk to.</summary>
    public IReadOnlyList<int> Destinations { get; init; } = [];

    /// <summary>Gets whether a raid on the base can come, so a defend job makes sense.</summary>
    public bool CanDefend { get; init; }

    /// <summary>Gets the days the long jobs last longer, one with a courier post.</summary>
    public float ExtraDays { get; init; }
}
