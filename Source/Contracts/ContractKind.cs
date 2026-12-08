namespace Markwardt.ZombieSurvival;

/// <summary>The kinds of job the contract board offers.</summary>
public enum ContractKind : byte
{
    /// <summary>Put down a number of zombies in one district.</summary>
    Clear = 0,

    /// <summary>Bring a number of one item to the board.</summary>
    Fetch = 1,

    /// <summary>Carry a parcel to a claimed outpost.</summary>
    Deliver = 2,

    /// <summary>Walk a survivor to a source building.</summary>
    Escort = 3,

    /// <summary>Kill a marked brute in a district.</summary>
    Hunt = 4,

    /// <summary>Visit three spots of a district.</summary>
    Survey = 5,

    /// <summary>See the next raid on the base through without a breach.</summary>
    Defend = 6,

    /// <summary>Strip a vehicle wreck for parts.</summary>
    Salvage = 7,

    /// <summary>Find a lost satchel on a street of a district.</summary>
    Recover = 8,

    /// <summary>Stay at a flagged spot of a street for a while.</summary>
    Hold = 9,

    /// <summary>Put down zombies inside the buildings of a district.</summary>
    Sweep = 10,

    /// <summary>Bring medicine or food to a board before a short deadline.</summary>
    Rush = 11,
}
