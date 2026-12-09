namespace Markwardt.ZombieSurvival;

/// <summary>The prop styles of the streets of the planned districts.</summary>
public static class DistrictStyles
{
    private static readonly StreetPropPlacer.Row back = StreetPropPlacer.Row.Back;

    private static readonly StreetPropPlacer.Row front = StreetPropPlacer.Row.Front;

    private static readonly StreetPropPlacer.Row upper = StreetPropPlacer.Row.RoadUpper;

    private static readonly StreetPropPlacer.Row lower = StreetPropPlacer.Row.RoadLower;

    private static readonly Dictionary<District, StreetStyle> styles = new()
    {
        [District.Suburbs] = new()
        {
            Back = ["street_sign", "stop_sign", "mailbox", "mailbox", "news_box", "phone_booth", "bus_stop", "utility_box", "fence_chain", "bench", "bench_wood", "flower_pots", "planter", "trash_can", "trash_can", "hydrant", "hydrant", "bicycle", "bike_rack", "trash_bags", "boxes_st", "graffiti_wall", "stall_abandoned", "awning_table", "newsstand", "fire_barrel", "trash_heap"],
            Front = ["hydrant", "trash_can", "trash_can", "bicycle", "bicycle", "scooter", "cart_street", "trash_bags", "trash_bags", "boxes_st", "suitcase_st", "stroller", "fire_barrel", "flower_pots", "cone", "cone", "debris", "debris", "bike_wreck", "planter", "bench_wood", "mailbox", "news_box", "bike_rack", "bollard"],
            Road = ["car_sedan", "car_sedan", "car_sedan", "car_van", "car_van", "car_wreck", "car_wreck", "car_wreck", "burned_car", "truck", "truck", "concrete_barrier", "barricade_wood", "barricade_sandbags", "dumpster", "dumpster", "debris", "debris", "cone", "cone", "road_sign", "bike_wreck", "tire_pile", "trash_bags", "boxes_st", "cart_street", "suitcase_st"],
            Decals = ["puddle", "puddle", "manhole", "manhole", "blood_pool", "skid_marks", "skid_marks"],
            Clusters = StreetPropPlacer.Named("crash", "camp", "bus", "bikes", "junk", "roadblock", "evacuation", "breakdown", "utility"),
        },
        [District.Downtown] = new()
        {
            Back = ["news_box", "phone_booth", "bus_stop", "newsstand", "utility_box", "bench", "bench_wood", "planter", "planter", "trash_can", "hydrant", "mailbox", "bollard", "parking_meter", "bicycle", "trash_bags", "fire_barrel"],
            Front = ["hydrant", "trash_can", "parking_meter", "bollard", "bike_rack", "bicycle", "trash_bags", "boxes_st", "suitcase_st", "stroller", "cart_street", "debris", "debris", "cone", "bike_wreck"],
            Road = ["dumpster", "debris", "debris", "concrete_barrier", "cone", "tire_pile", "trash_bags", "boxes_st"],
            Decals = ["puddle", "manhole", "blood_pool", "skid_marks", "blood_pool"],
            Clusters = StreetPropPlacer.Named("bus", "shops", "bikes", "rubbish"),
            FreeBand = (CityMap.FloorTop, 250f),
        },
        [District.Medical] = new()
        {
            Back = ["collapsed_front", "collapsed_front", "fence_chain", "tent", "trash_heap", "trash_heap", "fire_barrel", "crate_pile", "utility_box", "bench", "trash_bags", "boxes_st", "scaffolding"],
            Front = ["debris", "debris", "trash_bags", "boxes_st", "mattress_st", "cone", "tire_pile", "stroller", "suitcase_st", "fire_barrel", "cart_street", "bike_wreck"],
            Road = ["car_wreck", "burned_car", "burned_car", "debris", "debris", "concrete_barrier", "barricade_wood", "truck", "tire_pile", "dumpster", "car_van"],
            Decals = ["blood_pool", "blood_pool", "skid_marks", "puddle", "manhole", "blood_pool"],
            Clusters = [.. StreetPropPlacer.Named("crash", "camp", "junk", "evacuation", "roadblock"), new("triage", [new("tent", 0, back), new("tent", 84, back), new("fire_barrel", 40, front), new("mattress_st", -50, front), new("blood_pool", 20, lower), new("suitcase_st", 90, front)])],
        },
        [District.Military] = new()
        {
            Back = ["fence_chain", "razor_fence", "razor_fence", "barricade_sandbags", "tent", "crate_pile", "utility_box", "fire_barrel", "bollard", "scaffolding", "barrels_st"],
            Front = ["bollard", "cone", "barrels_st", "crate_pile", "pallets_st", "boxes_st", "trash_bags", "debris", "cable_spool", "tire_pile"],
            Road = ["truck", "truck", "car_van", "concrete_barrier", "concrete_barrier", "barricade_sandbags", "barricade_sandbags", "car_wreck", "burned_car", "shipping_container", "cone"],
            Decals = ["skid_marks", "puddle", "blood_pool", "manhole"],
            Clusters = [.. StreetPropPlacer.Named("roadblock", "construction", "camp", "yard"), new("checkpoint", [new("barricade_sandbags", -70, upper), new("concrete_barrier", 20, upper), new("cone", 100, upper), new("razor_fence", 0, back), new("truck", 40, lower), new("road_sign", -110, upper)]), new("compound", [new("razor_fence", 0, back), new("razor_fence", 116, back), new("tent", -90, back), new("crate_pile", 30, front), new("barrels_st", -40, front)])],
        },
        [District.Industrial] = new()
        {
            Back = ["pipe_run", "pipe_run", "crate_pile", "barrels_st", "barrels_st", "pallets_st", "cable_spool", "utility_box", "smoke_plume", "smoke_plume", "scaffolding", "fire_barrel", "trash_heap", "ladder_st"],
            Front = ["barrels_st", "pallets_st", "cable_spool", "tire_pile", "crate_pile", "boxes_st", "debris", "cone", "fire_barrel", "trash_bags"],
            Road = ["shipping_container", "shipping_container", "truck", "truck", "dumpster", "dumpster", "car_van", "burned_car", "concrete_barrier", "pallets_st", "barrels_st", "debris"],
            Decals = ["puddle", "puddle", "skid_marks", "blood_pool", "manhole"],
            Clusters = [.. StreetPropPlacer.Named("yard", "construction", "utility", "rubbish"), new("pipeworks", [new("pipe_run", 0, back), new("pipe_run", 138, back), new("smoke_plume", -80, back), new("barrels_st", 40, front)]), new("smokestack", [new("smoke_plume", 0, back), new("utility_box", 34, back), new("barrels_st", -50, front), new("fire_barrel", 70, front)])],
        },
        [District.Waterfront] = new()
        {
            Back = ["bollard", "bench", "bench_wood", "crate_pile", "barrels_st", "fence_chain", "utility_box", "trash_bags", "newsstand", "street_vending", "fire_barrel", "cable_spool"],
            Front = ["bollard", "bollard", "barrels_st", "crate_pile", "boxes_st", "debris", "trash_bags", "bicycle", "cart_street", "suitcase_st", "tire_pile"],
            Road = ["boat_hull", "boat_hull", "car_wreck", "truck", "shipping_container", "dumpster", "concrete_barrier", "debris", "pallets_st"],
            Decals = ["flood_water", "flood_water", "flood_water", "puddle", "puddle", "skid_marks"],
            Clusters = [.. StreetPropPlacer.Named("yard", "rubbish", "breakdown"), new("docks", [new("boat_hull", 0, lower), new("bollard", 90, front), new("barrels_st", -80, front), new("crate_pile", 70, front), new("flood_water", -20, lower)]), new("wharf", [new("crate_pile", 0, front), new("barrels_st", 44, front), new("cable_spool", -44, front), new("pallets_st", 96, front), new("fire_barrel", -90, front)])],
        },
        [District.OldTown] = new()
        {
            Lamp = "gas_lamp",
            Back = ["statue_stone", "bench_wood", "bench_wood", "planter", "planter", "flower_pots", "fence_chain", "newsstand", "trash_can", "trash_can", "utility_box", "stall_abandoned", "hydrant", "bollard", "mailbox"],
            Front = ["bollard", "bench_wood", "flower_pots", "mailbox", "planter", "bicycle", "debris", "trash_bags", "cart_street", "hydrant"],
            Road = ["car_sedan", "car_wreck", "burned_car", "car_van", "debris", "barricade_wood", "cone", "dumpster"],
            Decals = ["puddle", "blood_pool", "manhole", "skid_marks"],
            Clusters = [.. StreetPropPlacer.Named("market", "bus", "shops"), new("square", [new("statue_stone", 0, back), new("bench_wood", -76, front), new("bench_wood", 76, front), new("planter", 44, back), new("flower_pots", -50, back)])],
        },
    };

    /// <summary>Returns the style of a planned district's street, or null for midtown, which uses the standard one.</summary>
    public static StreetStyle? Of(District district)
        => styles.GetValueOrDefault(district);

    /// <summary>Returns every prop id any style uses.</summary>
    public static IEnumerable<string> Ids()
        => styles.Values.SelectMany(s => s.Ids());
}
