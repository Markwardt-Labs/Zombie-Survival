namespace Markwardt.ZombieSurvival;

/// <summary>What carries someone along a tunnel faster than walking.</summary>
public enum RideKind
{
    None,

    /// <summary>A rail handcar on a subway line.</summary>
    Handcar,

    /// <summary>A sewer boat in the large sewers.</summary>
    Boat,

    /// <summary>The vehicle of the vehicle bay on a street.</summary>
    Car,

    /// <summary>The upgraded, faster vehicle on a street.</summary>
    UpgradedCar,
}
