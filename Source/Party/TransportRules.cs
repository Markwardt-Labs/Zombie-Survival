namespace Markwardt.ZombieSurvival;

/// <summary>Which ride a place offers and how much faster it is than walking.</summary>
public static class TransportRules
{
    /// <summary>The speed multiplier on a handcar.</summary>
    public static readonly float HandcarFactor = 1.6f;

    /// <summary>The speed multiplier in a sewer boat.</summary>
    public static readonly float BoatFactor = 1.8f;

    /// <summary>Returns the ride a zone gives once the matching base project is built: handcars in subway tunnels, boats in the large sewers, nothing elsewhere.</summary>
    public static RideKind Ride(ZoneKind kind, AccessType access, bool handcar, bool boat)
    {
        if (kind != ZoneKind.Tunnel)
        {
            return RideKind.None;
        }

        return access switch
        {
            AccessType.Subway when handcar => RideKind.Handcar,
            AccessType.LargeSewer when boat => RideKind.Boat,
            _ => RideKind.None,
        };
    }

    /// <summary>Returns the speed multiplier of a ride.</summary>
    public static float Factor(RideKind ride)
        => ride switch
        {
            RideKind.Handcar => HandcarFactor,
            RideKind.Boat => BoatFactor,
            RideKind.Car => VehicleRules.CarFactor,
            RideKind.UpgradedCar => VehicleRules.UpgradedFactor,
            _ => 1f,
        };
}
