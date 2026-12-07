namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of the base vehicles: where they work, how much faster they are and how long a can of fuel lasts.</summary>
public static class VehicleRules
{
    /// <summary>The speed multiplier of the vehicle of the vehicle bay.</summary>
    public static readonly float CarFactor = 1.5f;

    /// <summary>The speed multiplier once the vehicle upgrade is built.</summary>
    public static readonly float UpgradedFactor = 1.8f;

    /// <summary>The seconds of driving one fuel can lasts.</summary>
    public static readonly float FuelSeconds = 400f;

    /// <summary>Returns the vehicle a zone allows: only street zones of districts reached over streets (the suburbs and midtown), never rooms, tunnels, rubble streets or a street still blocked by rubble.</summary>
    public static RideKind Ride(ZoneKind kind, AccessType access, bool bay, bool upgrade, bool rubbleBlocked)
    {
        if (!bay || kind != ZoneKind.Street || access != AccessType.Street || rubbleBlocked)
        {
            return RideKind.None;
        }

        return upgrade ? RideKind.UpgradedCar : RideKind.Car;
    }

    /// <summary>Returns whether a ride is a street vehicle that burns fuel.</summary>
    public static bool BurnsFuel(RideKind ride)
        => ride is RideKind.Car or RideKind.UpgradedCar;
}
