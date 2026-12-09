namespace Markwardt.ZombieSurvival;

public static partial class StreetPropCatalog
{
    /// <summary>Gets the ids of the six vehicles round eleven added: a station wagon, a hearse, a shuttle minibus, a refrigerated truck, a street sweeper and a pickup with a camper shell.</summary>
    public static IReadOnlyList<string> EleventhVehicleIds { get; } = ["station_wagon", "hearse", "shuttle_minibus", "reefer_truck", "street_sweeper", "camper_pickup"];

    private static IEnumerable<StreetPropDef> EleventhVehicles()
        =>
        [
            New("station_wagon", 92, 42, 92, 18, road: true),
            New("hearse", 92, 42, 92, 18, road: true),
            New("shuttle_minibus", 104, 54, 104, 20, road: true),
            New("reefer_truck", 104, 54, 104, 20, road: true),
            New("street_sweeper", 104, 54, 104, 20, road: true),
            New("camper_pickup", 100, 52, 100, 18, road: true),
        ];
}
