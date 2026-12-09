namespace Markwardt.ZombieSurvival;

/// <summary>Which props a player can climb into to hide: tall or large pieces with room to crouch inside or behind.</summary>
public static class Shelters
{
    /// <summary>The distance in pixels within which an awake zombie stops a player from hiding, so hiding only works after getting far away.</summary>
    public static readonly float SafeDistance = 320f;

    /// <summary>The distance in pixels at which a zombie that walks up to a hiding spot finds the player in it.</summary>
    public static readonly float FindDistance = 38f;

    private static readonly HashSet<string> street =
    [
        "dumpster", "porta_potty", "shipping_container", "container_stack", "phone_booth", "sentry_booth", "checkpoint_booth", "garden_shed", "newsstand", "subway_kiosk", "crypt_small", "decon_shower",
        "tent", "tent_dome", "field_tent_small", "army_tent_big",
        "car_wreck", "car_van", "truck", "car_sedan", "burned_car", "taxi", "police_car", "police_cruiser_suv", "paramedic_suv", "scout_car", "limo_wreck", "overturned_car", "armored_carrier",
        "delivery_van", "police_van", "ambulance", "ambulance_boxy", "ambulance_wreck", "mail_truck", "ice_cream_truck", "box_truck", "fire_engine", "school_bus", "city_bus", "crashed_bus", "army_truck", "rv_camper", "burned_food_truck",
        "boxcar", "subway_car", "subway_car_open", "tram_car",
        "lifeboat", "sailboat_dry", "tarped_boat", "boat_hull", "trawler_hull",
    ];

    /// <summary>Gets the ids of the outdoor props a person can hide in.</summary>
    public static IReadOnlyCollection<string> StreetIds => street;

    /// <summary>Returns whether an interior prop can be hidden in: the <see cref="PropDef.Hiding"/> flag of the catalog is the only source.</summary>
    public static bool IsInterior(string id)
        => PropCatalog.TryGet(id, out PropDef? def) && def.Hiding;

    /// <summary>Returns whether a placed piece of a room is a hiding place right now: a hiding prop standing on the floor or against the back wall that the generator did not choose to be searched.</summary>
    public static bool CanHideIn(ZoneInfo room, PlacedProp prop)
        => prop.Def.Hiding && prop.Def.Placement is PropPlacement.Back or PropPlacement.Floor && room.Containers.All(c => c.PropIndex != prop.Index);

    /// <summary>Returns whether an outdoor prop can be hidden in: only things a person fits inside (a dumpster, a vehicle, a boat, a booth, a shed, a tent, a container), never behind.</summary>
    public static bool IsStreet(string id)
        => street.Contains(id);
}
