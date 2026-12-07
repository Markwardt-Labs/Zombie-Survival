namespace Markwardt.ZombieSurvival;

/// <summary>Why a band of hostile survivors is in the city.</summary>
public enum HostileBandKind
{
    /// <summary>Scouts sent to take a claimed outpost.</summary>
    Scouts,

    /// <summary>An ambush of a party walking the street.</summary>
    Caravan,

    /// <summary>The guards of a source building, who never leave their post for long.</summary>
    Camp,
}
