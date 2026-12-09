namespace Markwardt.ZombieSurvival;

public sealed partial class InteriorGenerator
{
    /// <summary>
    /// The fifth round room layouts in the usual three string format, keyed BuildingType:RoomType (or RoomType alone). They are never mixed into the older pools: <see cref="PickRecipe"/> swaps the layout it drew for one of these from a stream of its own,
    /// so the random calls of every room stay as they were. The kinds with the fewest layouts (churches, garages, libraries, warehouses, offices, clinics, towers, cottages, police stations and schools) got the most.
    /// </summary>
    private static readonly Dictionary<string, Recipe[]> sixthRecipes = new()
    {
        ["Church:Sanctuary"] =
        [
            new("altar pulpit statue_saint ?church_organ", "pews:3 ?choir_stalls@altar:0.2 ?candle_stand@altar-70:0.15", "crucifix@altar ?wall_sconce ?heraldic_banner"),
            new("?statue_saint altar ?confessional pulpit", "pews:2 ?candle_stand@altar-60:0.15 ?kneeling_bench@l:0.85 ?votive_stand@r:0.8", "crucifix@altar ?wall_banner"),
            new("church_organ altar ?piano ?statue_saint", "pews:3 ?choir_stalls@church_organ:0.3 ?prayer_kneeler@altar:0.25", "crucifix@altar ?wall_painting_large ?wall_sconce"),
            new("confession_booth altar ?donation_box ?pulpit", "pews:3 ?baptismal_font@r:0.8 ?lectern@altar+60:0.2", "crucifix@altar ?hymn_board ?heraldic_banner"),
        ],
        ["Church:Hall"] =
        [
            new("?coat_rail ?donation_box ?bookcase ?umbrella_stand", "long_bench@c:0.6 ?stack_of_chairs@r:0.8", "?bulletin_board ?wall_clock ?crucifix"),
            new("radiator ?upright_piano ?trophy_case", "round_table@c:0.6+chairs ?stack_of_chairs@l:0.85", "?wall_banner ?pin_board"),
            new("?plant ?potted_tree ?coat_rack ?snack_machine", "?lectern@c:0.5 ?long_bench@r:0.8", "?wall_pennants ?heraldic_banner"),
        ],
        ["Church:Library"] =
        [
            new("library_shelf library_shelf ?reading_table", "?book_pile@l:0.8 ?lectern@c:0.6 ?stone_bust@r:0.85", "?world_map ?wall_sconce"),
            new("heavy_bookcase ?archive_shelf library_shelf", "?globe_stand@c:0.65 ?potted_palm@r:0.8", "?wall_painting_large ?wall_clock"),
            new("archive_shelf archive_shelf ?desk", "?study_table@c:0.6 ?chair@c:0.85", "?pin_board ?wall_clock"),
        ],
        ["Garage:Garage"] =
        [
            new("workbench tire_rack ?parts_cabinet ?lockers", "car@c:0.5 ?engine_hoist@r:0.7 ?oil_drum@l:0.85", "tool_pegboard@workbench ?fire_extinguisher"),
            new("welding_booth ?steel_shelving ?workbench_empty", "car_lift@c:0.5 ?welding_cart@r:0.8 ?gas_can@l:0.85", "?breaker_panel ?wall_vent"),
            new("rack_shelving parts_cabinet ?tool_chest ?water_heater", "car@l:0.5 ?air_compressor@r:0.85 ?tire_stack@c:0.85", "tool_pegboard ?calendar ?exit_sign"),
            new("furnace_boiler workbench_empty ?paint_rack", "car@c:0.55 ?toolbox@l:0.85 ?paint_cans@r:0.85", "?valve_wheel ?fire_extinguisher"),
        ],
        ["Garage:Workshop"] =
        [
            new("workbench drill_press ?tool_chest", "air_compressor@r:0.55 ?sawhorse@l:0.65", "tool_pegboard@workbench ?fire_extinguisher"),
            new("welding_booth workbench_empty ?parts_cabinet", "welding_cart@c:0.6 ?gas_can@r:0.85 ?engine_block@l:0.75", "?breaker_panel ?wall_vent"),
            new("stamping_press ?parts_cabinet ?steel_shelving", "?toolbox@c:0.7 ?oil_drum@r:0.8", "?fuse_box ?calendar"),
        ],
        ["Garage:Office"] =
        [
            new("desk filing_cabinet ?vending_machine", "office_chair@desk:0.12 ?chair@r:0.7", "?calendar ?wall_clock ?poster"),
            new("heavy_desk ?cabinet_heavy ?soda_machine", "office_chair@heavy_desk:0.12 ?tire_stack@l:0.85", "?calendar ?pin_board"),
            new("desk ?coffee_station ?filing_cabinet", "?chair@c:0.7 ?cactus_pot@r:0.8", "?poster ?wall_clock"),
        ],
        ["Library:Library"] =
        [
            new("library_shelf library_shelf library_shelf ?card_catalog", "reading_table@c:0.5+chairs ?book_return_cart@r:0.8", "?world_map ?wall_clock"),
            new("archive_shelf library_shelf archive_shelf ?periodical_rack", "study_carrel@l:0.5 ?study_carrel@r:0.5 ?globe_stand@c:0.85", "?bulletin_board ?curtains"),
            new("heavy_bookcase library_shelf ?grandfather_clock ?armchair", "study_table@c:0.55+chairs ?book_pile@l:0.85", "?wall_painting_large ?wall_sconce"),
            new("library_shelf ?computer_desk ?printer ?library_shelf", "drafting_table@c:0.55 ?book_return_cart@l:0.8 ?chair@r:0.8", "?pin_board ?exit_sign"),
        ],
        ["Library:Lobby"] =
        [
            new("front_desk ?periodical_rack ?potted_tree", "?book_return_cart@r:0.75 ?armchair@l:0.8", "?bulletin_board ?wall_clock ?picture"),
            new("desk ?card_catalog ?coat_rail", "?long_bench@c:0.75 ?globe_stand@r:0.85", "?pin_board ?wall_directory"),
            new("front_desk ?magazine_rack ?plant", "?sofa@l:0.75 ?coffee_table@l:0.95", "?wall_clock ?poster"),
        ],
        ["Library:Office"] =
        [
            new("desk archive_shelf ?filing_cabinet", "office_chair@desk:0.12 ?book_pile@r:0.8", "?wall_clock ?calendar"),
            new("heavy_desk ?heavy_bookcase ?printer", "office_chair@heavy_desk:0.12 ?globe_stand@r:0.75", "?picture ?wall_clock"),
            new("computer_desk ?filing_cabinet ?water_cooler", "?copier_machine@c:0.7 ?chair@l:0.85", "?pin_board ?exit_sign"),
        ],
        ["Warehouse:Storage"] =
        [
            new("rack_shelving rack_shelving rack_shelving ?pallet_boxes", "pallet_stack@c:0.55 ?forklift@r:0.8", "?fire_extinguisher ?exit_sign"),
            new("steel_shelving pallet_boxes steel_shelving ?water_heater", "pallet_rack_tall@c:0.5 ?hand_truck@l:0.85 ?cardboard_stack@r:0.8", "?breaker_panel ?fire_extinguisher"),
            new("stamping_press ?rack_shelving ?pallet_boxes", "big_crate@c:0.55 ?drum_stack@r:0.8 ?pallet_stack@l:0.8", "?valve_wheel ?wall_vent"),
            new("pipe_manifold rack_shelving ?breaker_cabinet", "vat@c:0.6 ?oil_drum@l:0.85 ?barrels@r:0.8", "?valve_wheel ?fire_extinguisher"),
        ],
        ["Warehouse:Workshop"] =
        [
            new("workbench lathe ?tool_chest ?parts_cabinet", "air_compressor@r:0.55 ?welding_cart@c:0.8", "tool_pegboard@workbench ?fire_extinguisher"),
            new("welding_booth stamping_press ?workbench_empty", "?sawhorse@c:0.7 ?gas_can@l:0.85", "?breaker_panel ?wall_vent"),
            new("lab_bench drill_press ?paint_rack", "lumber_rack@c:0.5 ?toolbox@r:0.85", "?tool_pegboard ?calendar"),
        ],
        ["Warehouse:Office"] =
        [
            new("desk filing_cabinet ?server_rack", "office_chair@desk:0.12 ?paper_shredder@r:0.8", "?wall_clock ?calendar ?bulletin_board"),
            new("heavy_desk ?mailroom_sorter ?safe", "office_chair@heavy_desk:0.12 ?chair@l:0.8", "?wall_clock ?exit_sign"),
            new("computer_desk ?filing_cabinet ?coffee_station", "?conference_table@c:0.65+chairs", "?whiteboard ?wall_clock"),
        ],
        ["Office:Office"] =
        [
            new("filing_cabinet ?server_rack ?printer ?vending_machine", "cubicle@l:0.4 cubicle@c:0.4 ?cubicle@r:0.4 ?paper_shredder@r:0.85", "whiteboard@c ?bulletin_board ?wall_clock"),
            new("mailroom_sorter ?printer ?water_cooler", "drafting_table@c:0.5 ?office_chair@c:0.8 ?cactus_pot@l:0.85", "?pin_board ?wall_clock ?exit_sign"),
            new("heavy_bookcase heavy_desk ?safe ?trophy_case", "office_chair@heavy_desk:0.12 ?globe_stand@r:0.7 ?armchair@l:0.75", "?picture ?wall_clock ?map_wall"),
            new("coffee_station ?server_rack ?filing_cabinet", "conference_table@c:0.45+chairs ?houseplant_big@l:0.85", "whiteboard@c ?wall_board ?exit_sign"),
        ],
        ["Office:Lobby"] =
        [
            new("reception_desk ?potted_tree ?mailroom_sorter", "?sofa@r:0.75 ?coffee_table@r:0.95 ?cactus_pot@l:0.85", "?wall_directory ?wall_clock ?picture"),
            new("front_desk ?atm ?server_rack", "?long_bench@l:0.75 ?rope_barrier@c:0.6", "?bulletin_board ?exit_sign"),
            new("reception_desk ?brew_station ?waiting_chairs", "?hat_stand@l:0.8 ?potted_palm@r:0.8", "?wall_tv ?wall_clock"),
        ],
        ["Office:Storage"] =
        [
            new("supply_closet rack_shelving ?server_rack", "?cardboard_stack@c:0.55 ?hand_truck@r:0.85", "?fire_extinguisher ?breaker_panel"),
            new("archive_shelf archive_shelf ?mailroom_sorter", "?boxes@c:0.6 ?paper_shredder@l:0.85", "?exit_sign ?calendar"),
            new("steel_shelving ?server_rack ?water_heater", "?big_crate@l:0.6 ?mop_bucket@r:0.85", "?fuse_box ?fire_extinguisher"),
        ],
        ["Clinic:Medical"] =
        [
            new("med_cabinet ?sterilizer bath_sink ?filing_cabinet", "x_ray_machine@c:0.55 ?medical_scale@r:0.8 ?wheelchair@l:0.85", "?xray_viewer ?eye_chart ?wall_clock"),
            new("pharmacy_counter ?med_cabinet ?lab_hood", "exam_table@c:0.5 ?surgical_lamp@c+55:0.5 ?instrument_cart@l:0.8", "?wall_chart ?first_aid_box"),
            new("supply_closet ?med_cabinet ?cabinet_heavy", "hospital_bed@l:0.45 hospital_bed@r:0.45 ?iv_stand@c:0.7 ?bedside_curtain@c:0.85", "?wall_clock ?first_aid_box"),
            new("lab_bench ?specimen_fridge ?lab_hood", "science_bench@c:0.5 ?steel_prep_table@r:0.8 ?biohazard_bin@l:0.85", "?wall_chart ?fire_hose_cabinet"),
        ],
        ["Clinic:Lobby"] =
        [
            new("reception_desk ?fish_tank ?magazine_rack ?waiting_chairs", "?seat_row@c:0.8 ?wheelchair@r:0.9", "?wall_clock ?bulletin_board ?wall_tv"),
            new("front_desk ?coffee_station ?waiting_chairs", "?chair_mobile@l:0.8 ?houseplant_big@r:0.85", "?wall_chart ?wall_clock"),
            new("reception_desk ?water_cooler ?snack_machine ?waiting_chairs", "?chair_mobile@c:0.75 ?teddy_bear@l:0.9", "?poster ?wall_clock"),
        ],
        ["Clinic:Office"] =
        [
            new("desk filing_cabinet ?pharmacy_fridge", "office_chair@desk:0.12 ?chair@r:0.75", "?wall_chart ?wall_clock ?eye_chart"),
            new("heavy_desk ?cabinet_heavy ?printer", "office_chair@heavy_desk:0.12 ?medical_scale@l:0.8", "?anatomy_poster ?wall_clock"),
        ],
        ["Clinic:Bathroom"] =
        [
            new("toilet bath_sink ?shower_stall", "?biohazard_bin@r:0.8 ?wet_floor_sign@l:0.85", "wall_mirror@bath_sink ?medicine_cabinet"),
            new("shower_stall toilet bath_sink", "?cleaning_cart@l:0.8", "wall_mirror@bath_sink ?towel_rack"),
        ],
        ["Highrise:Office"] =
        [
            new("filing_cabinet ?server_rack ?printer ?coffee_station", "cubicle@l:0.4 cubicle@c:0.4 ?cubicle@r:0.4", "whiteboard@c ?wall_clock ?exit_sign"),
            new("heavy_desk safe ?trophy_case ?heavy_bookcase", "office_chair@heavy_desk:0.12 ?conference_table@c:0.7+chairs", "?map_wall ?picture ?wall_clock"),
            new("mailroom_sorter printer ?water_cooler", "drafting_table@c:0.5 ?office_chair@c:0.8", "?pin_board ?exit_sign"),
            new("computer_desk computer_desk ?server_rack", "office_chair@computer_desk:0.12 ?potted_palm@r:0.8", "?wall_board ?wall_clock"),
        ],
        ["Highrise:Lobby"] =
        [
            new("reception_desk ?potted_tree ?atm ?brew_station", "?sofa_large@l:0.75 ?rope_barrier@c:0.55", "?wall_directory ?wall_painting_large ?wall_clock"),
            new("front_desk ?server_rack ?statue_saint", "?long_bench@r:0.75 ?houseplant_big@l:0.85", "?wall_tv ?exit_sign"),
            new("teller_counter ?potted_tree ?coat_rail", "?rope_barrier@c:0.55 ?hat_stand@r:0.85", "?wall_clock ?wall_directory"),
        ],
        ["Highrise:Bathroom"] =
        [
            new("toilet_stalls bath_sink ?broom_mop", "?cleaning_cart@r:0.8", "wall_mirror@bath_sink ?towel_rack"),
            new("toilet toilet bath_sink", "?mop_bucket@l:0.85", "wall_mirror@bath_sink"),
        ],
        ["Highrise:Storage"] =
        [
            new("server_rack server_rack ?breaker_cabinet", "?cardboard_stack@c:0.6 ?hand_truck@r:0.85", "?breaker_panel ?fire_extinguisher"),
            new("supply_closet steel_shelving ?water_heater", "?boxes@c:0.6 ?mop_bucket@l:0.85", "?fuse_box ?exit_sign"),
        ],
        ["Cottage:Living"] =
        [
            new("bookcase armchair ?upright_piano ?floor_lamp", "coffee_table@armchair:0.35 ?rocking_horse@r:0.8", "?picture ?wall_photos"),
            new("sofa tv_stand ?plant", "coffee_table@sofa:0.32 ?sewing_table@r:0.8 ?dog_bed@l:0.85", "?wall_clock ?wall_mirror"),
            new("?heavy_bookcase armchair armchair ?floor_lamp", "?folding_screen@c:0.55 ?kids_table@l:0.8", "?mounted_antlers ?wall_sconce"),
        ],
        ["Cottage:Bedroom"] =
        [
            new("bed nightstand ?wardrobe ?plant", "?attic_trunk@bed:0.3 ?dress_form@r:0.8", "?picture@bed ?wall_mirror"),
            new("crib ?nightstand bed ?dresser", "?toy_box@crib:0.4 ?rocking_horse@r:0.8", "?poster ?wall_clock"),
            new("closet bed ?low_shelf", "?sewing_table@c:0.65 ?laundry_hamper@l:0.8", "?wall_photos ?wall_shelf"),
        ],
        ["Cottage:Kitchen"] =
        [
            new("stove sink_counter counter ?pantry", "kitchen_table@c:0.55+chairs ?preserves_shelf@l:0.9", "?wall_cupboard ?pot_rack"),
            new("fridge sink_counter ?cabinet_heavy ?stove", "kitchen_island@c:0.55 ?stool@c-40:0.85", "?wall_clock ?wall_hooks"),
        ],
        ["Cottage:Storage"] =
        [
            new("furnace_boiler preserves_shelf ?water_heater", "?attic_trunk@c:0.6 ?bucket@r:0.85", "?fuse_box ?calendar"),
            new("rack_shelving preserves_shelf ?wine_rack", "?boxes@c:0.55 ?tarp_pile@l:0.85", "?wall_mold ?calendar"),
        ],
        ["PoliceStation:Office"] =
        [
            new("desk gun_rack filing_cabinet ?evidence_locker", "office_chair@desk:0.12 ?interrogation_table@r:0.75", "wanted_board ?wall_clock ?evidence_shelf"),
            new("heavy_desk ?server_rack ?coffee_station", "office_chair@heavy_desk:0.12 ?copier_machine@l:0.8", "?map_wall ?wall_clock ?wanted_board"),
            new("desk computer_desk ?filing_cabinet ?lockers", "office_chair@desk:0.12 ?weight_bench@r:0.85", "?wall_board ?calendar"),
        ],
        ["PoliceStation:Cell"] =
        [
            new("cell_bars cell_bunk ?cell_toilet", "?holding_bench@c:0.75", "?wanted_board ?wall_graffiti_tag"),
            new("cell_bunk cell_bars cell_bunk", "?bucket@c:0.85", "?wall_vent ?wall_damage"),
            new("cell_bars cot ?cell_toilet ?gun_rack", "?long_bench@r:0.7", "wanted_board ?calendar"),
        ],
        ["PoliceStation:Lobby"] =
        [
            new("booking_counter ?waiting_chairs ?snack_machine", "?holding_bench@l:0.75 ?sandwich_board@r:0.9", "wanted_board ?wall_clock ?bulletin_board"),
            new("booking_counter ?water_cooler ?vending_machine", "?long_bench@c:0.75", "?wanted_board ?wall_bullet_holes"),
        ],
        ["PoliceStation:Storage"] =
        [
            new("evidence_locker evidence_locker steel_shelving", "?big_crate@c:0.6 ?ammo_crates@r:0.85", "evidence_shelf ?exit_sign"),
            new("weapon_rack rack_shelving ?lockers", "?footlocker@c:0.6 ?duffel_bag@l:0.85", "?rifle_rack_wall ?fire_extinguisher"),
        ],
        ["School:Classroom"] =
        [
            new("teacher_desk ?bookcase ?cubbies ?coat_rack", "grid:school_desk:5:2 ?globe@l:0.12", "chalkboard@c ?world_map ?wall_clock"),
            new("lab_hood supply_closet ?trophy_case", "science_bench@c:0.45 science_bench@l:0.6 ?stack_of_chairs@r:0.88", "whiteboard@c ?anatomy_poster ?wall_chart"),
            new("toy_shelf cubbies ?toy_kitchen ?coat_rack", "kids_table@c:0.45 ?rocking_horse@r:0.7 ?toy_blocks@l:0.8", "chalkboard@c ?kids_drawings ?wall_clock"),
            new("upright_piano teacher_desk ?bookcase", "grid:school_desk:4:2 ?easel@r:0.85", "chalkboard@c ?wall_banner ?bulletin_board"),
        ],
        ["School:Hall"] =
        [
            new("lockers lockers lockers ?vending_machine", "?lunch_table@c:0.65+chairs ?wet_floor_sign@r:0.9", "?bulletin_board ?fire_extinguisher ?wall_pennants"),
            new("trophy_case lockers ?water_cooler ?snack_machine", "?long_bench@c:0.6 ?backpack_floor@l:0.85", "?wall_banner ?exit_sign"),
            new("coat_rack cubbies lockers ?soda_machine", "?stack_of_chairs@r:0.8 ?mop_bucket@l:0.85", "?wall_clock ?kids_drawings"),
        ],
        ["School:Library"] =
        [
            new("library_shelf library_shelf ?card_catalog", "reading_table@c:0.5+chairs ?book_return_cart@r:0.8", "?world_map ?wall_clock"),
            new("low_shelf library_shelf ?computer_desk", "study_table@c:0.55+chairs ?bean_bag@l:0.85", "?kids_drawings ?bulletin_board"),
        ],
        ["School:Office"] =
        [
            new("desk filing_cabinet ?trophy_case ?water_cooler", "office_chair@desk:0.12 ?copier_machine@r:0.75", "?wall_clock ?bulletin_board"),
            new("heavy_desk ?cabinet_heavy ?printer", "office_chair@heavy_desk:0.12 ?chair@l:0.8", "?wall_pennants ?calendar"),
        ],
        ["House:Storage"] =
        [
            new("furnace_boiler water_heater ?preserves_shelf", "?attic_trunk@c:0.6 ?paint_cans@r:0.85", "?fuse_box ?wall_mold"),
            new("washer dryer ?rack_shelving ?closet", "laundry_bench@c:0.6 ?linen_cart@r:0.8", "?calendar ?wall_vent"),
            new("workbench_empty ?rack_shelving", "?toolbox@c:0.8 ?paint_cans@r:0.85", "?tool_pegboard@workbench_empty ?calendar"),
        ],
        ["House:Living"] =
        [
            new("bookcase sofa_large ?floor_lamp ?upright_piano", "coffee_table@sofa_large:0.3 ?dog_bed@r:0.8 ?kids_table@l:0.85", "?wall_photos ?wall_clock"),
            new("tv_stand recliner sofa ?plant", "coffee_table@sofa:0.32 ?toy_blocks@l:0.85", "?picture ?wall_tv"),
        ],
        ["House:Garage"] =
        [
            new("workbench tire_rack ?parts_cabinet", "car@c:0.5 ?toolbox@l:0.85 ?gas_can@r:0.85", "tool_pegboard@workbench ?fuse_box"),
            new("rack_shelving workbench_empty ?water_heater", "car@l:0.5 ?tire_stack@r:0.85 ?gas_can@c:0.9", "?calendar ?fire_extinguisher"),
        ],
        ["House:Bedroom"] =
        [
            new("bed nightstand ?closet ?vanity", "?dress_form@r:0.8 ?attic_trunk@bed:0.3", "?wall_photos@bed ?wall_mirror"),
            new("bunk_bed ?toy_shelf ?wardrobe", "toy_box@c:0.5 ?rocking_horse@r:0.8", "?kids_drawings ?poster"),
        ],
        ["Diner:Kitchen"] =
        [
            new("fryer_station counter sink_counter ?fridge", "steel_prep_table@c:0.55 ?trash_can@l:0.85", "?fire_extinguisher ?wall_clock ?menu_board"),
            new("kitchen_line stove ?ice_machine ?pantry", "?kitchen_island@c:0.55 ?produce_crates@r:0.85", "?pot_rack ?wall_cupboard"),
            new("pizza_oven counter ?fridge ?wine_rack", "steel_prep_table@c:0.55 ?butcher_block@r:0.85", "?wall_jars ?wall_clock"),
        ],
        ["Diner:Dining"] =
        [
            new("diner_counter ?pie_case ?soda_fountain", "stool@diner_counter-34:0.3 stool@diner_counter:0.3 stool@diner_counter+34:0.3 booth@l:0.7 ?booth@r:0.7", "menu_board@diner_counter ?wall_clock ?neon_sign"),
            new("?jukebox soda_fountain diner_counter", "stool@diner_counter-34:0.3 stool@diner_counter+34:0.3 round_table@c:0.8+chairs ?salad_bar@r:0.75", "?menu_board ?wall_pennants"),
        ],
        ["Diner:Storage"] =
        [
            new("rack_shelving pantry ?fridge", "?produce_crates@c:0.55 ?deep_freezer@r:0.8", "?fire_extinguisher ?calendar"),
            new("steel_shelving ?preserves_shelf ?water_heater", "?boxes@c:0.6 ?bucket@r:0.85", "?fire_extinguisher ?calendar"),
        ],
        ["Bar:Bar"] =
        [
            new("pinball_machine bar_counter ?beer_taps ?jukebox", "stool@bar_counter-30:0.3 stool@bar_counter+30:0.3 karaoke_stage@r:0.7 ?round_table@l:0.7+chairs", "bottle_shelf@bar_counter ?neon_sign ?dartboard@r"),
            new("?keg_stack bar_counter ?soda_fountain ?tv_stand", "stool@bar_counter-30:0.3 stool@bar_counter:0.3 stool@bar_counter+30:0.3 pool_table@c:0.8", "bottle_shelf@bar_counter ?wall_guitar ?stage_curtain"),
            new("?piano bar_counter ?wine_rack", "stool@bar_counter:0.3 booth@l:0.6 booth@r:0.6 ?round_table@c:0.85+chairs", "bottle_wall@bar_counter ?wall_clock"),
        ],
        ["Bar:Storage"] =
        [
            new("keg_stack wine_rack ?fridge", "?barrels@c:0.55 ?big_crate@r:0.85", "?fire_extinguisher ?wall_mold"),
            new("rack_shelving keg_stack ?ice_machine", "?crate_stack@c:0.6 ?trash_can@l:0.85", "?calendar ?fuse_box"),
        ],
        ["Hotel:Bedroom"] =
        [
            new("nightstand bed nightstand ?wardrobe ?desk", "?luggage_cart@r:0.6 ?suitcase@l:0.8", "?picture@bed ?wall_tv"),
            new("?closet bed nightstand ?vanity", "?suitcase@r:0.7 ?footlocker@bed:0.3", "?wall_mirror ?picture@bed"),
            new("bed nightstand ?sofa ?plant", "?bed_chest@bed:0.3 ?suitcase@l:0.8", "?picture ?wall_clock"),
        ],
        ["Hotel:Hall"] =
        [
            new("?water_cooler ?ice_machine ?vending_machine ?snack_machine", "?luggage_cart@c:0.7 ?wet_floor_sign@r:0.9", "?fire_extinguisher ?exit_sign ?wall_clock"),
            new("?coat_rack ?plant ?radiator", "?cleaning_cart@l:0.7", "?picture ?wall_mirror"),
        ],
        ["Hotel:Lobby"] =
        [
            new("reception_desk ?potted_tree ?grandfather_clock", "sofa@l:0.7 ?coffee_table@l:0.95 ?luggage_cart@r:0.7 ?hat_stand@c:0.9", "key_board@reception_desk ?wall_painting_large ?wall_clock"),
            new("front_desk ?upright_piano ?fireplace", "?luggage_cart@c:0.7 ?hat_stand@l:0.85", "?picture ?wall_sconce"),
        ],
        ["Supermarket:Shop"] =
        [
            new("display_fridge shelf_goods shelf_goods ?bakery_case ?atm", "gondola_shelf@l:0.35 gondola_shelf@c:0.35 ?gondola_shelf@r:0.35 ?deli_case@c:0.8", "?menu_board ?wall_clock"),
            new("display_fridge shelf_goods shelf_goods bread_rack", "checkout_lane@c:0.8 ?shopping_cart@r:0.9 ?sale_bin@l:0.7", "?poster ?exit_sign"),
        ],
        ["CornerShop:Shop"] =
        [
            new("shelf_goods ?snack_machine ?soda_machine counter register", "?gondola_shelf@c:0.5 ?sandwich_board@l:0.9 ?produce_stand@r:0.8", "?neon_sign ?wall_clock ?poster"),
            new("magazine_rack display_fridge counter register ?atm", "?sale_bin@c:0.7 ?hand_truck@r:0.9", "?wall_clock ?menu_board"),
        ],
        ["Pharmacy:Shop"] =
        [
            new("pharmacy_counter pharmacy_shelf ?pharmacy_fridge register", "?gondola_shelf@c:0.5 ?medical_scale@r:0.8 ?sale_bin@l:0.85", "?eye_chart ?wall_clock"),
            new("pharmacy_shelf pharmacy_shelf counter register ?magazine_rack", "?display_table@c:0.6 ?wheelchair@r:0.85", "?poster ?wall_clock"),
        ],
        ["Bakery:Shop"] =
        [
            new("bread_rack bakery_case counter register", "round_table@r:0.7+chairs ?sandwich_board@l:0.9", "menu_board@bakery_case ?wall_clock ?neon_sign"),
            new("bakery_display register counter ?bread_rack", "?round_table@c:0.8+chairs ?produce_crates@l:0.85", "?menu_board ?poster"),
        ],
        ["Bakery:Kitchen"] =
        [
            new("bakery_oven bakery_oven counter ?fridge", "steel_prep_table@c:0.55 ?produce_crates@r:0.85", "?wall_clock ?wall_jars"),
            new("pizza_oven counter ?preserves_shelf", "butcher_block@c:0.55 ?trash_can@l:0.85", "?pot_rack ?wall_cupboard"),
        ],
        ["Hardware:Shop"] =
        [
            new("hardware_shelf paint_rack hardware_shelf counter register ?ladder", "lumber_rack@c:0.5 ?sawhorse@r:0.8 ?paint_cans@l:0.85", "?tool_pegboard ?poster ?wall_clock"),
            new("hardware_shelf hardware_shelf ?welding_booth register counter", "?pallet_stack@c:0.55 ?hand_truck@r:0.88", "?tool_pegboard ?calendar"),
        ],
        ["Laundromat:Laundry"] =
        [
            new("washer washer washer dryer dryer ?vending_machine", "folding_table@c:0.55 ?laundry_cart@r:0.75 ?linen_cart@l:0.85", "?wall_clock ?calendar"),
            new("dryer dryer ?detergent_machine washer washer", "laundry_bench@c:0.55 ?ironing_board@l:0.8", "?towel_rack ?wall_vent"),
        ],
        ["Tenement:Living"] =
        [
            new("sofa tv_stand ?bookcase", "coffee_table@sofa:0.32 ?camp_stove@r:0.8 ?water_jugs@l:0.85", "?wall_clock ?poster"),
            new("armchair bookcase ?radiator ?floor_lamp", "folding_cot@c:0.65 ?kids_table@l:0.85", "?wall_photos ?wall_water_stain"),
        ],
        ["Brownstone:Living"] =
        [
            new("heavy_bookcase fireplace ?grandfather_clock ?upright_piano", "coffee_table@fireplace:0.32 ?ornate_chest@r:0.8 ?fern_stand@l:0.85", "?wall_painting_large ?wall_sconce"),
            new("bookcase armchair ?china_cabinet ?plant", "?globe_stand@c:0.6 ?potted_palm@r:0.8", "?picture ?curtains"),
        ],
        ["Theater:Lobby"] =
        [
            new("teller_counter ?snack_machine ?potted_tree ?soda_machine", "rope_barrier@c:0.55 ?sandwich_board@l:0.85", "?neon_sign ?wall_pennants ?wall_clock"),
            new("front_desk ?arcade_cabinet ?magazine_rack", "?long_bench@r:0.75 ?hat_stand@l:0.85", "?stage_curtain ?exit_sign"),
        ],
        ["Apartments:Living"] =
        [
            new("sofa tv_stand ?plant ?radiator", "coffee_table@sofa:0.32 ?toy_blocks@l:0.85 ?dog_bed@r:0.85", "?wall_tv ?wall_clock"),
            new("sofa_large ?bookcase ?floor_lamp", "coffee_table@sofa_large:0.3 ?kids_table@r:0.85", "?poster ?wall_photos"),
        ],
        ["Bank:Lobby"] =
        [
            new("teller_counter teller_counter ?atm ?potted_tree", "rope_barrier@c:0.5 ?long_bench@l:0.8 ?hat_stand@r:0.85", "?wall_clock ?wall_directory ?wall_bullet_holes"),
            new("front_desk ?server_rack teller_counter", "rope_barrier@c:0.55 ?potted_palm@r:0.8", "?wall_clock ?bulletin_board"),
        ],
        ["Bank:Office"] =
        [
            new("heavy_desk safe ?filing_cabinet ?trophy_case", "office_chair@heavy_desk:0.12 ?globe_stand@r:0.75", "?picture ?wall_clock"),
            new("desk filing_cabinet ?server_rack", "office_chair@desk:0.12 ?globe_stand@r:0.8", "?wall_clock ?calendar"),
        ],
    };

    private static readonly Dictionary<BuildingType, RoomType[][]> sixthPrograms = new()
    {
        [BuildingType.House] = [[RoomType.Living, RoomType.Kitchen, RoomType.Garage, RoomType.Bedroom], [RoomType.Hall, RoomType.Kitchen, RoomType.Living, RoomType.Storage, RoomType.Bedroom, RoomType.Bathroom], [RoomType.Living, RoomType.Dining, RoomType.Kitchen, RoomType.Bedroom, RoomType.Storage]],
        [BuildingType.Cottage] = [[RoomType.Living, RoomType.Kitchen, RoomType.Storage], [RoomType.Bedroom, RoomType.Living, RoomType.Kitchen, RoomType.Bathroom], [RoomType.Living, RoomType.Bedroom, RoomType.Workshop]],
        [BuildingType.Apartments] = [[RoomType.Hall, RoomType.Living, RoomType.Kitchen, RoomType.Bathroom, RoomType.Storage], [RoomType.Hall, RoomType.Living, RoomType.Bedroom, RoomType.Laundry, RoomType.Bathroom]],
        [BuildingType.CornerShop] = [[RoomType.Shop, RoomType.Storage, RoomType.Kitchen], [RoomType.Shop, RoomType.Shop, RoomType.Office]],
        [BuildingType.Supermarket] = [[RoomType.Shop, RoomType.Shop, RoomType.Kitchen, RoomType.Storage], [RoomType.Shop, RoomType.Shop, RoomType.Storage, RoomType.Office]],
        [BuildingType.Diner] = [[RoomType.Dining, RoomType.Kitchen, RoomType.Bathroom, RoomType.Storage], [RoomType.Dining, RoomType.Dining, RoomType.Kitchen, RoomType.Storage]],
        [BuildingType.Bar] = [[RoomType.Bar, RoomType.Dining, RoomType.Kitchen], [RoomType.Bar, RoomType.Storage, RoomType.Bar, RoomType.Bathroom]],
        [BuildingType.Office] = [[RoomType.Lobby, RoomType.Office, RoomType.Office, RoomType.Library], [RoomType.Lobby, RoomType.Office, RoomType.Storage, RoomType.Bathroom], [RoomType.Lobby, RoomType.Hall, RoomType.Office, RoomType.Office]],
        [BuildingType.Clinic] = [[RoomType.Lobby, RoomType.Medical, RoomType.Storage, RoomType.Medical], [RoomType.Lobby, RoomType.Medical, RoomType.Laundry, RoomType.Bathroom]],
        [BuildingType.Pharmacy] = [[RoomType.Shop, RoomType.Shop, RoomType.Storage], [RoomType.Shop, RoomType.Medical, RoomType.Storage]],
        [BuildingType.Warehouse] = [[RoomType.Storage, RoomType.Storage, RoomType.Storage, RoomType.Office], [RoomType.Workshop, RoomType.Storage, RoomType.Garage], [RoomType.Storage, RoomType.Garage, RoomType.Workshop, RoomType.Office]],
        [BuildingType.Garage] = [[RoomType.Garage, RoomType.Workshop, RoomType.Storage], [RoomType.Garage, RoomType.Garage, RoomType.Office, RoomType.Storage], [RoomType.Garage, RoomType.Workshop, RoomType.Workshop]],
        [BuildingType.Church] = [[RoomType.Sanctuary, RoomType.Hall, RoomType.Kitchen], [RoomType.Hall, RoomType.Sanctuary, RoomType.Dining, RoomType.Library], [RoomType.Sanctuary, RoomType.Sanctuary, RoomType.Office]],
        [BuildingType.School] = [[RoomType.Hall, RoomType.Classroom, RoomType.Classroom, RoomType.Library], [RoomType.Hall, RoomType.Classroom, RoomType.Dining, RoomType.Kitchen], [RoomType.Classroom, RoomType.Classroom, RoomType.Hall, RoomType.Storage, RoomType.Medical]],
        [BuildingType.Hotel] = [[RoomType.Lobby, RoomType.Hall, RoomType.Bedroom, RoomType.Bedroom, RoomType.Dining], [RoomType.Lobby, RoomType.Bedroom, RoomType.Hall, RoomType.Laundry, RoomType.Bedroom]],
        [BuildingType.PoliceStation] = [[RoomType.Lobby, RoomType.Office, RoomType.Cell, RoomType.Garage], [RoomType.Lobby, RoomType.Cell, RoomType.Cell, RoomType.Storage]],
        [BuildingType.Bank] = [[RoomType.Lobby, RoomType.Office, RoomType.Vault, RoomType.Hall], [RoomType.Lobby, RoomType.Office, RoomType.Office, RoomType.Vault]],
        [BuildingType.Bakery] = [[RoomType.Shop, RoomType.Kitchen, RoomType.Kitchen, RoomType.Storage]],
        [BuildingType.Laundromat] = [[RoomType.Laundry, RoomType.Laundry, RoomType.Office], [RoomType.Laundry, RoomType.Shop, RoomType.Storage]],
        [BuildingType.Library] = [[RoomType.Library, RoomType.Library, RoomType.Lobby, RoomType.Office], [RoomType.Library, RoomType.Classroom, RoomType.Library]],
        [BuildingType.Tenement] = [[RoomType.Hall, RoomType.Living, RoomType.Kitchen, RoomType.Bedroom, RoomType.Bathroom, RoomType.Storage]],
        [BuildingType.Brownstone] = [[RoomType.Hall, RoomType.Living, RoomType.Library, RoomType.Dining, RoomType.Kitchen]],
        [BuildingType.Highrise] = [[RoomType.Lobby, RoomType.Office, RoomType.Library, RoomType.Office], [RoomType.Lobby, RoomType.Office, RoomType.Hall, RoomType.Bathroom]],
        [BuildingType.Theater] = [[RoomType.Lobby, RoomType.Hall, RoomType.Bar, RoomType.Storage]],
        [BuildingType.Hardware] = [[RoomType.Shop, RoomType.Workshop, RoomType.Garage], [RoomType.Shop, RoomType.Storage, RoomType.Office]],
    };

    private int sixthCalls;

    /// <summary>Returns the number of room layouts a kind of building can draw for the rooms of its floors, counting the older pools and, when asked, the fifth round layouts, so tests can check the kinds stay close.</summary>
    public static int LayoutVariants(BuildingType type, bool withSixth)
    {
        BuildingType kind = BuildingTypes.InteriorOf(type);
        HashSet<RoomType> rooms = [.. Programs(kind).SelectMany(p => p), .. UpperRooms(kind)];
        if (withSixth)
        {
            rooms.UnionWith(SixthPrograms(kind).SelectMany(p => p));
        }

        int count = 0;
        foreach (RoomType room in rooms)
        {
            count += RecipesFor($"{kind}:{room}").Length + RecipesFor(room.ToString()).Length;
            if (withSixth)
            {
                count += sixthRecipes.GetValueOrDefault($"{kind}:{room}")?.Length ?? 0;
            }
        }

        return count;
    }

    /// <summary>Returns the alternative room programs of a kind of building (garages in houses, canteens in schools, a vestry in a church and so on), which are drawn from a stream of their own.</summary>
    public static RoomType[][] SixthPrograms(BuildingType type)
        => sixthPrograms.GetValueOrDefault(BuildingTypes.InteriorOf(type)) ?? [];

    /// <summary>Returns every prop id the fifth round layouts refer to, so tests can check they exist and fit their place.</summary>
    public static IEnumerable<(string Id, char Slot)> SixthLayoutTokens()
    {
        foreach (Recipe recipe in sixthRecipes.Values.SelectMany(r => r))
        {
            foreach ((string text, char slot) in new[] { (recipe.Back, 'b'), (recipe.Floor, 'f'), (recipe.Wall, 'w') })
            {
                foreach (string token in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                {
                    string t = token.TrimStart('?');
                    if (t.StartsWith("pews:", StringComparison.Ordinal))
                    {
                        yield return ("pew", slot);
                    }
                    else if (t.StartsWith("grid:", StringComparison.Ordinal))
                    {
                        yield return (t.Split(':')[1], slot);
                    }
                    else
                    {
                        yield return (t.Split('@', ':', '+')[0], slot);
                    }
                }
            }
        }
    }

    /// <summary>Returns the keys of the fifth round layouts with the number of layouts under each.</summary>
    public static IEnumerable<(string Key, int Count)> SixthRecipeKeys()
        => sixthRecipes.Select(p => (p.Key, p.Value.Length));

    // Swaps the layout the older code drew for a fifth round one from a stream of its own, so the random calls of the room are the ones it always made. Planned districts keep their own layouts more often, so a district still reads alike.
    private Recipe PickRecipe(RoomType type)
    {
        Recipe picked = PickBaseRecipe(type);
        SeededRandom own = SeededRandom.From(building.Seed, 17, (int)type, sixthCalls++);
        Recipe[] options = [.. sixthRecipes.GetValueOrDefault($"{BuildingTypes.InteriorOf(building.Type)}:{type}") ?? [], .. sixthRecipes.GetValueOrDefault(type.ToString()) ?? []];
        if (DistrictOfBuilding < District.Downtown)
        {
            options = [.. options.Where(r => !UsesDistrictProps(r))];
        }

        float chance = DistrictOfBuilding < District.Downtown ? 0.55f : 0.25f;
        return PickEleventh(type, PickTenth(type, PickNinth(type, PickEighth(type, PickSeventh(type, options.Length > 0 && own.Chance(chance) ? own.Pick(options) : picked)))));
    }

    // The planned district furniture stays out of suburbs and midtown, so a layout that names any of it is only drawn in the districts.
    private static bool UsesDistrictProps(Recipe recipe)
        => new[] { recipe.Back, recipe.Floor, recipe.Wall }
            .SelectMany(text => text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            .Any(token => token.TrimStart('?').Split('@', ':', '+')[0] is { } id && PropCatalog.IsDistrict(id == "grid" ? string.Empty : id));

    // Draws from the alternative programs of the kind (a garage in a house, a canteen in a school) with a stream of its own, after the older code picked its program.
    private RoomType[] SixthProgram(RoomType[] program)
    {
        RoomType[][] options = SixthPrograms(building.Type);
        SeededRandom own = SeededRandom.From(building.Seed, 18);
        return options.Length > 0 && own.Chance(0.4f) ? own.Pick(options) : program;
    }

    // Turns the top floor of a house or a walk up into an attic of storage rooms now and then, from a stream of its own.
    private void SixthAttic(RoomType[][] types)
    {
        if (types.Length < 2 || BuildingTypes.InteriorOf(building.Type) is not (BuildingType.House or BuildingType.Cottage or BuildingType.Brownstone or BuildingType.Tenement))
        {
            return;
        }

        SeededRandom own = SeededRandom.From(building.Seed, 19);
        if (!own.Chance(0.3f))
        {
            return;
        }

        RoomType[] top = types[^1];
        for (int cell = 0; cell < top.Length; cell++)
        {
            if (top[cell] is RoomType.Bedroom or RoomType.Living or RoomType.Bathroom && own.Chance(0.7f))
            {
                top[cell] = RoomType.Storage;
            }
        }
    }

    // Adds ruin driven debris from a random of its own after every other piece of the room: glass, papers, leaves and scorch on the floor, soot and claw marks on the wall, rubble in the worst buildings.
    private void SixthDress(Plan p)
    {
        int ruin = building.Ruin;
        if (ruin < 1 || p.Section.Row != 0)
        {
            return;
        }

        SeededRandom main = random;
        random = SeededRandom.From(building.Seed, 21, p.Section.Seed);
        try
        {
            string[] floors = ruin >= 2 ? ["floor_glass", "floor_papers", "burn_scorch", "floor_leaves"] : ["floor_papers", "floor_leaves", "floor_glass"];
            int flats = random.Int(0, ruin >= 2 ? 2 : 1);
            for (int i = 0; i < flats; i++)
            {
                if (PropCatalog.TryGet(random.Pick(floors), out PropDef? flat) && flat.Rooms.Contains(p.Section.Type))
                {
                    float x = Math.Clamp(AnchorX(p, "x"), p.Section.X0 + 30f + (flat.Width / 2f), Math.Max(p.Section.X0 + 31f + (flat.Width / 2f), p.Section.X1 - 30f - (flat.Width / 2f)));
                    AddProp(p.Room, flat, x, p.LowY + random.Range(6f, Math.Max(7f, p.HighY - p.LowY - 4f)), random.Chance(0.5f));
                }
            }

            if (ruin >= 2 && random.Chance(0.5f))
            {
                PlaceSixthWall(p, random.Chance(0.5f) ? "wall_scorch" : "wall_claw_marks");
            }

            if (ruin >= 3 && random.Chance(0.5f))
            {
                PlaceVariety(p, "rubble_floor");
            }
        }
        finally
        {
            random = main;
        }
    }

    private void PlaceSixthWall(Plan p, string id)
    {
        if (PropCatalog.TryGet(id, out PropDef? def) && def.Placement == PropPlacement.Wall)
        {
            PlaceWallAt(p, def, AnchorX(p, "x"));
        }
    }
}
