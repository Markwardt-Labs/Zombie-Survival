namespace Markwardt.ZombieSurvival;

/// <summary>The part of the contracts that is saved and sent to other players.</summary>
public sealed record ContractData
{
    /// <summary>Gets the number of the day the board was last written for, or minus one before the first.</summary>
    public int Day { get; init; } = -1;

    public List<Contract> Offers { get; init; } = [];

    public List<Contract> Active { get; init; } = [];

    public int Reputation { get; init; }

    public int Completed { get; init; }

    public int Abandoned { get; init; }

    public int Failed { get; init; }

    public int NextId { get; init; } = 1;
}
