namespace Markwardt.ZombieSurvival;

/// <summary>Says which placed props carry lettering (signs, tags, names), which are never mirrored because their text would read backwards. The test class PropLetteringTests keeps the lists equal to what the painters draw.</summary>
public static class PropLettering
{
    private static readonly HashSet<string> streetLettered = [
        "ambulance_boxy",
        "armored_carrier",
        "barracks_sign",
        "billboard_ads",
        "box_truck",
        "boxcar",
        "bus_stop_pole",
        "city_bus",
        "coffee_cart",
        "delivery_van",
        "direction_post",
        "drive_in_sign",
        "evac_route_sign",
        "factory_gate",
        "field_kitchen",
        "garage_gate",
        "garage_sale_table",
        "glass_bus_shelter",
        "hospital_pylon",
        "lemonade_stand",
        "oil_tank",
        "parking_gate",
        "police_cruiser_suv",
        "police_van",
        "reefer_truck",
        "road_closed_sign",
        "sandwich_board",
        "school_bus",
        "shuttle_minibus",
        "street_name_sign",
        "street_sweeper",
        "subway_car",
        "subway_car_open",
        "subway_entrance",
        "supply_drop",
        "tagged_fence",
        "tram_stop_shelter",
        "triage_sign",
        "tunnel_graffiti",
        "welcome_billboard",
        "yard_signs",
    ];

    private static readonly HashSet<string> roomLettered = [
        "rates_board",
        "scoreboard",
    ];

    /// <summary>Returns whether a street prop may be drawn mirrored: false when its art draws text.</summary>
    public static bool CanFlipStreet(string id)
        => !streetLettered.Contains(id);

    /// <summary>Returns whether a furniture prop may be drawn mirrored: false when its art draws text.</summary>
    public static bool CanFlipRoom(string id)
        => !roomLettered.Contains(id);
}
