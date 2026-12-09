namespace Markwardt.ZombieSurvival;

/// <summary>Where a street prop makes sense: the districts it may stand in and, for a few, the kind of building it must stand in front of.</summary>
/// <param name="Districts">The districts the prop may be placed in; empty for a prop that is never placed on a street.</param>
/// <param name="Fronts">The building kinds one of which must stand behind the prop along the street, or empty when it needs none.</param>
public sealed record StreetPropRule(IReadOnlyCollection<District> Districts, IReadOnlyCollection<BuildingType> Fronts);

/// <summary>
/// The single list of where every outdoor prop belongs. Streets are the sidewalks, the roadway and the frontage of a plausible city that has been partly destroyed and quarantined: furniture, traffic, barricades and checkpoints can stand anywhere,
/// while boats stay on the waterfront, tents of the army and the hospital in their districts, graves in front of a church, playgrounds in front of a school, farm tools and kitchen furniture nowhere. Every placement pass asks <see cref="Fits"/>,
/// so a prop that does not belong is dropped from a pool, a set piece or a swap whatever the data lists say, and tests read the same table.
/// </summary>
public static class StreetPropContext
{
    private static readonly District[] everywhere = Enum.GetValues<District>();

    private static readonly District[] none = [];

    /// <summary>Gets the ids of the decorations that read as a child's or a household's leftovers (toys, party leftovers, yard games, hoops), which may only stand in a few places and rarely.</summary>
    public static IReadOnlyList<string> Whimsical { get; } =
    [
        "kid_toys", "lemonade_stand", "party_table", "bunting_posts", "garden_gnomes", "lawn_mower", "basketball_hoop", "chess_tables", "swing_set", "slide_set", "seesaw_pair", "monkey_bars", "sandbox",
        "rose_trellis", "ice_cream_truck",
    ];

    /// <summary>Gets the most whimsical props that may stand along a kilometre of street.</summary>
    public static readonly float WhimsicalPerKilometre = 0.5f;

    /// <summary>Gets the ids that are only ever placed in tunnels and the subway, never on a street.</summary>
    public static IReadOnlyList<string> TunnelOnly { get; } = ["tunnel_pillar", "train_wreck", "sewer_nest", "bone_pile", "subway_car", "subway_car_open", "tunnel_graffiti", "pipe_bundle", "drip_decal", "emergency_locker", "ticket_machine", "subway_kiosk", .. StreetPropCatalog.UndergroundIds];

    /// <summary>Gets the ids that exist (painters, tests and saves may name them) but are no longer placed on streets because they belong in a yard, a farm, a kitchen or a park.</summary>
    public static IReadOnlyList<string> Retired { get; } = ["scarecrow", "hay_cart", "tractor", "playhouse", "birdbath", "garden_shed", "clothesline_yard", "trampoline", "picnic_table", "rail_signal_dead"];

    /// <summary>Gets the ids of objects that belong indoors and must never stand on a street. None of them exists as a street prop.</summary>
    public static IReadOnlyList<string> IndoorOnly { get; } = ["bed", "bathtub", "toilet", "fridge", "sofa", "armchair", "dining_table", "stove", "sink", "wardrobe", "tv_set", "bookshelf", "piano", "washing_machine"];

    /// <summary>Returns whether the table knows a prop, so a new prop cannot be added without deciding where it belongs.</summary>
    public static bool Has(string id)
        => rules.ContainsKey(id);

    /// <summary>Returns the rule of a prop.</summary>
    public static StreetPropRule Of(string id)
        => rules[id];

    /// <summary>Returns whether a prop may stand in a district at all.</summary>
    public static bool Allows(string id, District district)
        => rules.TryGetValue(id, out StreetPropRule? rule) && rule.Districts.Contains(district);

    /// <summary>Returns whether a prop may stand in a street at an x: its district allows it and, when it needs a kind of building behind it, one stands within a short reach of the x.</summary>
    public static bool Fits(ZoneInfo street, string id, float x)
    {
        if (!rules.TryGetValue(id, out StreetPropRule? rule) || !rule.Districts.Contains(street.District))
        {
            return false;
        }

        return rule.Fronts.Count == 0 || street.Frontage.Any(f => rule.Fronts.Contains(f.Type) && x > f.X0 - 120f && x < f.X1 + 120f);
    }

    /// <summary>Returns whether a flat ground mark belongs in a district: the marks of one kind of place (sand, kelp, boardwalk, cobbles, shell casings, chalk games) stay in the districts that have it.</summary>
    public static bool AllowsMark(GroundMark mark, District district)
        => !markDistricts.TryGetValue(mark, out District[]? allowed) || allowed.Contains(district);

    private static readonly Dictionary<GroundMark, District[]> markDistricts = new()
    {
        [GroundMark.ChalkHopscotch] = [District.Suburbs, District.OldTown],
        [GroundMark.FeatherScatter] = [District.Suburbs, District.OldTown, District.Waterfront],
        [GroundMark.ShellScatter] = [District.Military],
        [GroundMark.GravelScatter] = [District.Military],
        [GroundMark.SandDrift] = [District.Waterfront],
        [GroundMark.KelpWrack] = [District.Waterfront],
        [GroundMark.Boardwalk] = [District.Waterfront],
        [GroundMark.CobbleRoad] = [District.OldTown],
        [GroundMark.ConcreteSlabs] = [District.Industrial],
        [GroundMark.PaintSpill] = [District.Industrial],
        [GroundMark.RustStreak] = [District.Industrial, District.Waterfront],
        [GroundMark.MudTracks] = [District.Industrial, District.Military],
        [GroundMark.TramRails] = [District.OldTown, District.Downtown, District.Midtown],
        [GroundMark.SpeedHump] = [District.Suburbs, District.Medical, District.Midtown],
        [GroundMark.TrampledGrass] = [District.Suburbs, District.Medical, District.OldTown, District.Waterfront],
        [GroundMark.ChalkArrows] = [District.Suburbs, District.Military, District.OldTown],
        [GroundMark.StallLines] = [District.Midtown, District.Downtown, District.Medical],
        [GroundMark.ChalkTally] = [District.Medical, District.Military, District.Downtown, District.Midtown],
        [GroundMark.TireTracks] = [District.Industrial, District.Military, District.Waterfront, District.Downtown],
        [GroundMark.DroppedMasks] = [District.Suburbs, District.Midtown, District.Downtown, District.Medical],
        [GroundMark.SpentFlares] = [District.Military, District.Downtown, District.Industrial, District.Waterfront],
        [GroundMark.LimeLine] = [District.Medical, District.Military, District.OldTown],
        [GroundMark.GutterLitter] = [District.Suburbs, District.Midtown, District.Downtown, District.Industrial, District.Waterfront, District.OldTown],
    };

    private static readonly Dictionary<string, StreetPropRule> rules = Build();

    private static Dictionary<string, StreetPropRule> Build()
    {
        Dictionary<string, StreetPropRule> map = [];

        void Add(District[] districts, BuildingType[] fronts, string ids)
        {
            foreach (string id in ids.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                map[id] = new StreetPropRule(districts, fronts);
            }
        }

        District sub = District.Suburbs;
        District mid = District.Midtown;
        District dwn = District.Downtown;
        District med = District.Medical;
        District mil = District.Military;
        District ind = District.Industrial;
        District wat = District.Waterfront;
        District old = District.OldTown;

        // Street furniture, traffic, litter, barricades, wrecks and signs of any street of a city in an outbreak.
        Add(everywhere, [], "lamp_post bench hydrant trash_can dumpster mailbox stop_sign news_box phone_booth fence_chain crate_pile cone debris barricade_sandbags barricade_wood concrete_barrier car_sedan car_van car_wreck truck burned_car "
            + "utility_box bollard street_sign parking_meter road_sign trash_bags boxes_st suitcase_st bike_wreck bicycle cart_street puddle manhole blood_pool skid_marks rubble_heap rubble_heap_large rubble_pile_small rubble_slab rubble_scatter "
            + "collapsed_front collapsed_slab crashed_bus jersey_wall_row sewer_grate utility_pole sandwich_board tire_pile fire_barrel pallets_st cable_spool bike_rack scooter sandbag_wall army_crate stroller motorcycle duffel_st toolbox_st ladder_st trash_heap "
            + "taxi police_car police_barrier police_line arrow_board road_closed_sign direction_post street_name_sign evac_route_sign memorial_shrine roadside_cross sheet_bodies luggage_heap ambulance ambulance_boxy paramedic_suv "
            + "police_cruiser_suv police_van delivery_van box_truck mail_truck tow_truck flatbed_tow overturned_car stake_pickup pickup garbage_truck_over fallen_cables glass_shards burn_mark drag_blood paper_litter leaf_drift supply_crate "
            + "planter flower_pots flower_box bench_wood bus_stop bus_stop_pole bus_bench city_bus school_bus fire_engine utility_trailer scaffolding construction_hoarding graffiti_wall mural_wall tent tent_dome water_fountain "
            + "street_vending newsstand news_rack stall_abandoned market_stall market_row food_cart food_drive bulletin_board shopping_carts");
        Add([sub, mid, dwn, med, wat, old], [], "awning_table");
        Add([sub, mid, dwn, med, mil, ind, wat], [], "porta_potty");
        Add([dwn, mid, mil, ind, wat], [], "shipping_container container_stack");
        Add([sub, mid, med, old, mil], [], "mattress_st");
        Add([mid, dwn, med, mil, ind, wat, old], [], "barrels_st");

        // Yards and homes, never a farm or a kitchen: a few leftovers of a household that left in a hurry.
        Add([sub], [], "kid_toys lemonade_stand party_table bunting_posts garden_gnomes lawn_mower basketball_hoop picket_fence hedge_row mailbox_row yard_signs plastic_tub rv_camper lawn_chairs bbq_grill");
        Add([sub, mid], [], "wheelie_bins for_sale_sign moving_pile welcome_billboard garage_sale_table ice_cream_truck bus_locker");
        Add([sub, mid, dwn, med, mil, wat], [], "golf_cart");
        Add([sub, old, mid, med], [], "rose_trellis flowering_bush maple_tree");
        Add([sub, old, med], [], "birch_clump");
        Add([sub, old, mil], [], "pine_pair");
        Add([sub, old, wat], [], "willow_tree");
        Add([sub, old, mid], [], "bench_pair");
        Add([old, mid], [], "chess_tables");

        // Play and park pieces stand only in front of the building that explains them.
        Add([sub], [BuildingType.School], "swing_set slide_set seesaw_pair monkey_bars sandbox");
        Add([sub, old], [BuildingType.Library, BuildingType.School, BuildingType.Church, BuildingType.Cathedral], "gazebo");
        Add([old], [BuildingType.Church, BuildingType.Cathedral], "gravestones grave_cross crypt_small obelisk_grave angel_grave open_grave iron_fence_gate");
        Add([old], [], "reliquary_chest");

        // Shops, plazas and offices.
        Add([mid, dwn], [], "bus_shelter glass_bus_shelter atm_kiosk hotdog_cart billboard_ads cafe_rail patio_heater vendor_umbrella bike_share_dock coffee_cart bike_rack_full art_sculpture steel_sculpture parking_gate garage_gate "
            + "transit_map_board planter_trees planter_wall stock_ticker steam_stack subway_entrance subway_sign signal_pole traffic_light_pile banner_poles limo_wreck burned_food_truck");
        Add([mid, dwn, old], [], "cafe_set");
        Add([sub, mid, dwn], [], "traffic_light");
        Add([old, dwn, mid], [], "ornate_lamp");
        Add([mid, old], [], "street_clock notice_post flower_cart plaza_fountain");
        Add([mid], [], "drive_in_sign");
        Add([mid, dwn, med, ind], [], "vending_pair");
        Add([mid, dwn, mil, ind], [], "tagged_fence");
        Add([dwn, mil], [], "flag_row");
        Add([mid, dwn, med, sub], [], "recycling_bins");

        // The hospital, the army and the factories.
        Add([med], [], "gurney_st gurney_row wheelchair_st wheelchair_row oxygen_tanks oxygen_cart defib_post triage_board triage_sign biohazard_bins hazmat_bins decon_shower ambulance_canopy hospital_sign hospital_pylon crash_cart_st hazmat_tent ambulance_wreck");
        Add([med, mil], [], "medical_tent");
        Add([med, mil], [], "checkpoint_arm checkpoint_booth barbed_wire barbed_coil razor_wire razor_fence");
        Add([med, mil, ind, wat], [], "hazard_barrel hazard_drums");
        Add([mil], [], "sandbag_nest tank_trap mg_nest hesco_wall hesco_gate watch_tower searchlight_tower sentry_booth army_truck army_jeep armored_carrier scout_car army_tent_big field_tent_small field_kitchen ammo_crates "
            + "ammo_pallet ammo_stack landing_marker supply_drop barracks_sign radio_mast heli_wreck barrel_camp");
        Add([mil, ind], [], "generator_trailer generator_st");
        Add([mil, ind, wat], [], "jerry_cans antenna_post");
        Add([mil, ind, dwn], [], "crushed_cars");
        Add([ind], [], "pipe_run pipe_stack pipe_pile oil_tank tank_row boiler_tank gantry_leg coil_rack torch_cart hopper_bin conveyor_belt steel_beams chemical_totes valve_manifold welding_cart gas_cylinder_rack portal_crane crane_base big_spool "
            + "factory_gate scrap_heap wrapped_pallets drum_rack smoke_plume construction_pit boxcar flare_plume maint_box");
        Add([ind, wat], [], "storage_tank forklift forklift_st cargo_crate");
        Add([ind, dwn], [], "cement_mixer dump_truck");
        Add([ind, med], [], "acid_pool");
        Add([ind, dwn, mid], [], "collapsed_scaffold");

        // The waterfront keeps its boats, nets, traps and moorings.
        Add([wat], [], "barge_moored motorboat boat_hull boat_trailer trailered_boat tarped_boat sailboat_dry trawler_hull lifeboat rowboat_hull swamped_dinghy jet_skis kayak_rack fishing_net net_pile lobster_traps buoy_cluster buoy_pile "
            + "crab_pot_tower fish_crates fish_rack oyster_barrels mooring_post cleat_pile harbor_beacon harbor_bell harbor_crane anchor_display boil_pot fuel_pump_dock piling_gulls flood_water underpass_flood");

        // Old Town: stone, gas lamps, a tram and a smithy.
        Add([old], [], "statue_stone statue_bust stone_fountain stone_well wellhead cannon_display clock_pillar monument_obelisk broken_column iron_arch hitching_post water_trough anvil_forge lantern_stand gas_lamp stone_wall_low "
            + "stone_bench_row tram_car tram_stop_shelter");

        // Round eleven: quarantine and relief gear of any street, then each district's own fittings.
        Add(everywhere, [], "quarantine_board water_station");
        Add([mid, dwn, med, mil], [], "queue_stanchions");
        Add([med, mil], [], "quarantine_fence");
        Add([med], [], "decon_tunnel triage_cots specimen_cooler");
        Add([mil, ind], [], "fuel_bladder");
        Add([mil], [], "airdrop_chute ration_pallet");
        Add([ind, wat], [], "jib_crane");
        Add([ind], [], "pallet_wall");
        Add([ind, dwn, mid], [], "skip_bin");
        Add([wat], [], "rod_rack fish_drying_line life_ring_post");
        Add([wat, ind], [], "rope_coil");
        Add([old, mid], [], "shuttered_stall");
        Add([old], [], "produce_rack");
        Add([mil, ind, wat], [], "lair_pen");
        Add([ind, old], [], "lair_cage");
        Add([ind], [], "lair_nest");
        Add([sub, mid], [], "family_minivan station_wagon");
        Add([sub, wat], [], "camper_pickup");
        Add([mid, dwn, old], [], "hearse");
        Add([mid, dwn, med], [], "shuttle_minibus");
        Add([wat, ind], [], "reefer_truck");
        Add([mid, dwn, ind], [], "street_sweeper");
        Add([sub, old, mid, med, dwn], [], "flag_halfmast");
        Add([mid, dwn], [], "kiosk_shuttered charging_post info_kiosk");

        // Tunnel pieces and retired props are known to the table but placed nowhere on a street.
        Add(none, [], string.Join(' ', TunnelOnly) + " " + string.Join(' ', Retired));
        return map;
    }
}
