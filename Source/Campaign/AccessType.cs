namespace Markwardt.ZombieSurvival;

/// <summary>The one way a district is reached and crossed. It is part of the district's identity.</summary>
public enum AccessType
{
    /// <summary>Surface streets; vehicles work.</summary>
    Street,

    /// <summary>Subway tunnels under streets that are jammed with wrecks.</summary>
    Subway,

    /// <summary>Collapsed streets crossed on foot; a demolitions specialist clears the rubble.</summary>
    Rubble,

    /// <summary>Dark, flooded sewer tunnels with nests.</summary>
    Sewer,

    /// <summary>The big flood-control sewers, crossed by sewer boat only.</summary>
    LargeSewer,

    /// <summary>Old tunnels with hidden entrances that a scout finds.</summary>
    Catacomb,
}
