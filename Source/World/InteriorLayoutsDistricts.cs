namespace Markwardt.ZombieSurvival;

public sealed partial class InteriorGenerator
{
    /// <summary>The extra furniture a district's room type gets on top of its recipe: heavy pieces, wall pieces and small clutter.</summary>
    private sealed record Dress(string[] Heavy, string[] Wall, string[] Clutter);

    /// <summary>
    /// Room layouts of the planned districts, keyed by District:RoomType or District:BuildingType:RoomType in the same format as the ordinary recipes.
    /// A building of the district picks one of these 85% of the time, so a clinic ward, a factory floor or an armory looks like it belongs to its district whatever the building kind.
    /// </summary>
    private static readonly Dictionary<string, Recipe[]> districtRecipes = new()
    {
        ["Downtown:Office"] =
        [
            new("server_rack server_rack control_console ?radio_rack ?server_rack", "control_console@c:0.55 ?generator_unit@r:0.85 ?office_chair@c:0.72", "monitor_wall@control_console breaker_panel ?wall_clock"),
            new("radio_rack mixing_desk radio_rack ?filing_cabinet", "?antenna_mast@r:0.5 office_chair@mixing_desk:0.15 ?desk@l:0.75", "monitor_wall ?wall_clock ?exit_sign"),
            new("server_rack control_console server_rack ?server_rack", "?conference_table@c:0.65+chairs ?generator_unit@l:0.85", "breaker_panel ?monitor_wall ?exit_sign"),
        ],
        ["Downtown:Lobby"] =
        [
            new("reception_desk ?server_rack ?potted_tree", "?sofa@l:0.75 ?control_console@r:0.8", "?monitor_wall ?wall_directory ?wall_clock"),
        ],
        ["Downtown:Storage"] =
        [
            new("breaker_cabinet generator_unit breaker_cabinet ?server_rack", "generator_unit@c:0.6 ?oil_drum@r:0.8 ?hand_truck@l:0.8", "breaker_panel ?fire_extinguisher ?wall_vent"),
            new("generator_unit ?breaker_cabinet steel_shelving ?server_rack", "?generator_unit@r:0.65 ?big_crate@l:0.8", "breaker_panel@generator_unit ?fuse_box"),
        ],
        ["Downtown:Pharmacy:Shop"] =
        [
            new("pharmacy_fridge pharmacy_shelf pharmacy_shelf counter register ?pharmacy_fridge", "gondola_shelf@c:0.5 ?medical_scale@r:0.8", "?wall_clock ?eye_chart"),
            new("pharmacy_shelf pharmacy_fridge counter register ?pharmacy_shelf", "?gondola_shelf@l:0.5 ?gondola_shelf@r:0.5", "?wall_clock ?poster"),
        ],
        ["Downtown:Medical"] =
        [
            new("pharmacy_fridge med_cabinet ?sterilizer ?filing_cabinet", "exam_table@c:0.5 ?instrument_cart@c+55:0.5 ?wheelchair@l:0.85", "?eye_chart ?first_aid_box ?wall_clock"),
        ],

        ["Medical:Medical"] =
        [
            new("?med_cabinet ?specimen_fridge ?cryo_tank", "ward_bed@l:0.35 ward_bed@c:0.35 ?ward_bed@r:0.35 iv_stand@c-45:0.7 ?defib_cart@r:0.85 ?privacy_curtain@l:0.8", "?wall_clock ?wall_chart ?first_aid_box"),
            new("lab_bench cryo_tank specimen_fridge ?lab_bench", "microscope_desk@c:0.5 ?centrifuge@l:0.6 ?centrifuge@r:0.65 ?biohazard_bin@r:0.9", "?wall_chart ?eye_chart ?exit_sign"),
            new("?med_cabinet ?filing_cabinet bath_sink", "xray_machine@c:0.55 gurney@l:0.65 ?defib_cart@r:0.85", "xray_viewer@xray_machine ?wall_clock ?first_aid_box"),
        ],
        ["Medical:Lobby"] =
        [
            new("reception_desk ?water_cooler ?magazine_rack", "?waiting_chairs@r:0.7 ?wheelchair@c:0.9 ?gurney@l:0.8 ?defib_cart@r:0.9", "?wall_chart ?wall_clock ?first_aid_box"),
        ],
        ["Medical:Office"] =
        [
            new("desk filing_cabinet ?specimen_fridge ?cryo_tank", "office_chair@desk:0.12 ?microscope_desk@r:0.7", "?wall_chart ?wall_clock ?eye_chart"),
        ],
        ["Medical:Storage"] =
        [
            new("supply_closet med_cabinet med_cabinet ?specimen_fridge", "gurney@c:0.6 ?biohazard_bin@r:0.85 ?wheelchair@l:0.8", "?first_aid_box ?fire_extinguisher"),
        ],
        ["Medical:Shop"] =
        [
            new("pharmacy_fridge pharmacy_shelf pharmacy_shelf counter register", "?gondola_shelf@c:0.5 ?medical_scale@l:0.8", "?wall_clock ?eye_chart"),
        ],

        ["Military:Storage"] =
        [
            new("weapon_rack weapon_rack gear_locker ?steel_shelving", "ammo_crates@c:0.5 ?ammo_crates@l:0.75 ?sandbag_stack@r:0.8", "?rifle_rack_wall@weapon_rack ?fire_extinguisher ?exit_sign"),
            new("gear_locker gear_locker weapon_rack ?steel_shelving", "ammo_crates@l:0.5 footlocker@c:0.55 ?big_crate@r:0.7", "rifle_rack_wall ?exit_sign"),
        ],
        ["Military:Workshop"] =
        [
            new("workbench weapon_rack ?tool_chest ?gear_locker", "ammo_crates@c:0.55 ?sawhorse@l:0.8 ?welding_cart@r:0.8", "tool_pegboard@workbench ?rifle_rack_wall ?fire_extinguisher"),
        ],
        ["Military:Office"] =
        [
            new("heavy_desk filing_cabinet ?radio_rack ?gear_locker", "map_table@c:0.55 ?office_chair@heavy_desk:0.12", "?world_map ?rifle_rack_wall ?wall_clock"),
            new("radio_rack radio_rack heavy_desk ?filing_cabinet", "map_table@l:0.6 ?map_table@r:0.7 ?office_chair@heavy_desk:0.12", "?world_map ?wall_clock ?exit_sign"),
        ],
        ["Military:Bedroom"] =
        [
            new("barracks_bunk barracks_bunk ?gear_locker", "footlocker@c-50:0.5 footlocker@c+50:0.5 ?barracks_bunk@c:0.5 ?duffel_bag@r:0.8", "?wall_clock ?rifle_rack_wall"),
        ],
        ["Military:Hall"] =
        [
            new("gear_locker gear_locker ?barracks_bunk ?gear_locker", "?long_bench@c:0.7 ?duffel_bag@r:0.85", "?exit_sign ?fire_extinguisher ?wall_banner"),
        ],
        ["Military:Cell"] =
        [
            new("cell_bars cot gear_locker", "?long_bench@c:0.7 ?footlocker@r:0.75", "?wanted_board ?rifle_rack_wall"),
        ],
        ["Military:Garage"] =
        [
            new("tire_rack workbench ?weapon_rack ?gear_locker", "car@c:0.5 ?ammo_crates@r:0.85 ?engine_hoist@l:0.7", "tool_pegboard@workbench ?fire_extinguisher"),
        ],
        ["Military:Lobby"] =
        [
            new("reception_desk ?weapon_rack ?gear_locker", "?sandbag_stack@l:0.75 ?map_table@c:0.8", "?wall_banner ?world_map ?wall_clock"),
        ],

        ["Industrial:Storage"] =
        [
            new("pipe_rack cnc_machine ?control_cabinet", "conveyor_belt@c:0.45 ?steel_stock@l:0.8 ?forklift@r:0.8", "?fuse_box ?fire_extinguisher ?wall_vent"),
            new("steel_shelving pipe_rack ?control_cabinet", "hydraulic_press@c:0.5 ?vat@l:0.65 ?steel_stock@r:0.85", "?fuse_box ?wall_vent"),
            new("control_cabinet cnc_machine control_cabinet", "conveyor_belt@l:0.5 ?conveyor_belt@r:0.5 ?hand_truck@c:0.88", "?fire_extinguisher ?exit_sign"),
        ],
        ["Industrial:Workshop"] =
        [
            new("workbench cnc_machine drill_press ?parts_cabinet", "hydraulic_press@c:0.5 ?steel_stock@r:0.8 ?welding_cart@l:0.8", "tool_pegboard@workbench ?fire_extinguisher ?fuse_box"),
            new("workbench ?workbench pipe_rack ?control_cabinet", "vat@c:0.55 ?steel_stock@l:0.8 ?hydraulic_press@r:0.6", "?tool_pegboard ?fuse_box"),
        ],
        ["Industrial:Garage"] =
        [
            new("tire_rack pipe_rack ?workbench ?control_cabinet", "forklift@c:0.55 ?steel_stock@r:0.85 ?vat@l:0.7", "?tool_pegboard ?fire_extinguisher"),
        ],
        ["Industrial:Office"] =
        [
            new("desk control_cabinet filing_cabinet ?printer", "office_chair@desk:0.12 ?steel_stock@r:0.85", "?whiteboard ?wall_clock ?fuse_box"),
        ],

        ["Waterfront:Office"] =
        [
            new("breaker_cabinet control_console breaker_cabinet ?server_rack", "transformer@c:0.6 ?office_chair@control_console:0.12", "breaker_panel ?valve_wheel ?wall_clock"),
            new("control_console breaker_cabinet ?filing_cabinet", "?transformer@r:0.65 ?office_chair@control_console:0.12 ?big_crate@l:0.85", "?monitor_wall ?life_ring_rack ?wall_clock"),
        ],
        ["Waterfront:Storage"] =
        [
            new("pump_unit pump_unit ?breaker_cabinet pipe_manifold", "transformer@c:0.55 ?oil_drum@r:0.8 ?bucket@l:0.85", "valve_wheel@pump_unit ?life_ring_rack ?fire_extinguisher"),
            new("pipe_manifold pump_unit ?breaker_cabinet", "pump_unit@c:0.55 ?big_crate@l:0.75 ?oil_drum@r:0.85", "valve_wheel ?fuse_box ?life_ring_rack"),
        ],
        ["Waterfront:Workshop"] =
        [
            new("workbench pipe_manifold ?pump_unit", "?big_crate@c:0.6 ?sawhorse@l:0.8", "valve_wheel ?tool_pegboard@workbench ?life_ring_rack"),
        ],
        ["Waterfront:Garage"] =
        [
            new("tire_rack workbench ?pump_unit ?breaker_cabinet", "car@c:0.5 ?bucket@r:0.85", "?life_ring_rack ?tool_pegboard@workbench"),
        ],
        ["Waterfront:Lobby"] =
        [
            new("reception_desk ?breaker_cabinet ?potted_tree", "?sofa@l:0.75 ?transformer@r:0.8", "?life_ring_rack ?world_map ?wall_clock"),
        ],

        ["OldTown:Library"] =
        [
            new("archive_shelf archive_shelf siren_cabinet ?archive_shelf", "civil_map_table@c:0.55 ?candle_stand@l:0.7 ?stone_bust@r:0.8", "heraldic_banner ?world_map ?wall_sconce"),
            new("archive_shelf radio_rack siren_cabinet ?archive_shelf", "reading_table@c:0.5+chairs ?stone_bust@l:0.8", "?world_map ?wall_sconce heraldic_banner"),
            new("heavy_bookcase archive_shelf ?grandfather_clock ?siren_cabinet", "civil_map_table@c:0.6 ?ornate_chest@r:0.8", "?heraldic_banner ?wall_sconce ?world_map"),
        ],
        ["OldTown:Lobby"] =
        [
            new("stone_bust reception_desk stone_bust ?grandfather_clock", "stone_pillar@l:0.45 stone_pillar@r:0.45 ?ornate_chest@c:0.8", "heraldic_banner ?wall_sconce ?wall_painting_large"),
        ],
        ["OldTown:Office"] =
        [
            new("heavy_desk archive_shelf ?safe ?grandfather_clock", "office_chair@heavy_desk:0.12 ?ornate_chest@r:0.7 ?stone_bust@l:0.8", "?wall_painting_large ?heraldic_banner ?wall_sconce"),
        ],
        ["OldTown:Hall"] =
        [
            new("statue_saint stone_bust ?grandfather_clock ?siren_cabinet", "stone_pillar@l:0.4 stone_pillar@r:0.4 ?ornate_chest@c:0.8", "heraldic_banner ?wall_sconce"),
        ],
        ["OldTown:Sanctuary"] =
        [
            new("statue_saint pulpit altar statue_saint ?stone_bust", "pews:3 ?stone_pillar@altar-80:0.45 ?stone_pillar@altar+80:0.45", "crucifix@altar ?heraldic_banner ?wall_sconce"),
        ],
        ["OldTown:Storage"] =
        [
            new("archive_shelf cabinet_heavy ?safe ?siren_cabinet", "ornate_chest@c:0.55 ?big_crate@r:0.8 ?stone_bust@l:0.8", "?heraldic_banner ?fire_extinguisher"),
        ],
    };

    private static readonly Dictionary<string, Dress> districtDress = new()
    {
        ["Downtown:Office"] = new(["server_rack", "radio_rack", "antenna_mast"], ["breaker_panel", "monitor_wall", "exit_sign"], ["bin", "paper_shredder", "office_chair", "trash_bag"]),
        ["Downtown:Storage"] = new(["generator_unit", "breaker_cabinet", "server_rack"], ["breaker_panel", "fuse_box", "fire_extinguisher"], ["gas_can", "toolbox", "oil_drum"]),
        ["Medical:Medical"] = new(["ward_bed", "xray_machine", "cryo_tank", "specimen_fridge"], ["wall_chart", "first_aid_box", "exit_sign"], ["biohazard_bin", "wheelchair", "defib_cart", "iv_stand"]),
        ["Medical:Storage"] = new(["specimen_fridge", "cryo_tank", "gurney"], ["first_aid_box", "fire_extinguisher"], ["biohazard_bin", "iv_stand", "bucket"]),
        ["Medical:Hall"] = new(["ward_bed", "gurney"], ["first_aid_box", "wall_chart", "exit_sign"], ["wheelchair", "defib_cart", "biohazard_bin"]),
        ["Military:Storage"] = new(["ammo_crates", "sandbag_stack", "gear_locker", "footlocker"], ["rifle_rack_wall", "exit_sign", "fire_extinguisher"], ["duffel_bag", "gas_can", "bucket"]),
        ["Military:Workshop"] = new(["ammo_crates", "weapon_rack", "sandbag_stack"], ["rifle_rack_wall", "fire_extinguisher"], ["toolbox", "gas_can", "duffel_bag"]),
        ["Military:Hall"] = new(["sandbag_stack", "gear_locker"], ["wall_banner", "exit_sign", "rifle_rack_wall"], ["duffel_bag", "bin"]),
        ["Military:Office"] = new(["map_table", "gear_locker"], ["rifle_rack_wall", "world_map"], ["duffel_bag", "bin"]),
        ["Industrial:Storage"] = new(["steel_stock", "vat", "hydraulic_press", "conveyor_belt"], ["fuse_box", "fire_extinguisher", "wall_vent"], ["oil_drum", "gas_can", "toolbox", "tire_stack", "hand_truck"]),
        ["Industrial:Workshop"] = new(["steel_stock", "vat", "hydraulic_press"], ["fuse_box", "fire_extinguisher", "wall_vent"], ["oil_drum", "toolbox", "paint_cans", "hand_truck"]),
        ["Industrial:Garage"] = new(["steel_stock", "vat", "conveyor_belt"], ["fuse_box", "wall_vent"], ["oil_drum", "tire_stack", "gas_can"]),
        ["Waterfront:Storage"] = new(["pump_unit", "transformer", "pipe_manifold"], ["valve_wheel", "life_ring_rack", "fuse_box"], ["bucket", "oil_drum", "toolbox", "ice_chest"]),
        ["Waterfront:Workshop"] = new(["pump_unit", "pipe_manifold", "steel_stock"], ["valve_wheel", "life_ring_rack"], ["bucket", "toolbox", "oil_drum"]),
        ["Waterfront:Office"] = new(["transformer", "breaker_cabinet"], ["life_ring_rack", "valve_wheel", "world_map"], ["bin", "bucket"]),
        ["OldTown:Library"] = new(["stone_pillar", "stone_bust", "ornate_chest", "siren_cabinet"], ["heraldic_banner", "wall_sconce", "wall_painting_large"], ["book_pile", "candle_stand", "lantern"]),
        ["OldTown:Lobby"] = new(["stone_pillar", "stone_bust", "ornate_chest"], ["heraldic_banner", "wall_sconce", "wall_painting_large"], ["candle_stand", "lantern"]),
        ["OldTown:Hall"] = new(["stone_pillar", "stone_bust", "ornate_chest"], ["heraldic_banner", "wall_sconce"], ["candle_stand", "lantern", "book_pile"]),
        ["OldTown:Office"] = new(["stone_bust", "ornate_chest", "siren_cabinet"], ["heraldic_banner", "wall_painting_large"], ["book_pile", "lantern"]),
        ["OldTown:Sanctuary"] = new(["stone_pillar", "stone_bust"], ["heraldic_banner", "wall_sconce"], ["candle_stand", "lantern"]),
    };

    /// <summary>Returns the ids of every prop the district layouts refer to, so tests can check they exist.</summary>
    public static IEnumerable<string> DistrictLayoutIds()
    {
        List<string> ids = [];
        foreach (Recipe recipe in districtRecipes.Values.SelectMany(r => r))
        {
            foreach (string token in $"{recipe.Back} {recipe.Floor} {recipe.Wall}".Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                string t = token.TrimStart('?');
                ids.Add(t.StartsWith("pews:", StringComparison.Ordinal) ? "pew" : t.Split('@', ':', '+')[0]);
            }
        }

        foreach (Dress dress in districtDress.Values)
        {
            ids.AddRange(dress.Heavy);
            ids.AddRange(dress.Wall);
            ids.AddRange(dress.Clutter);
        }

        return ids.Distinct();
    }

    /// <summary>Returns the keys of the district layouts, so tests can check them against real districts and room types.</summary>
    public static IEnumerable<string> DistrictLayoutKeys()
        => districtRecipes.Keys.Concat(districtDress.Keys);

    private District DistrictOfBuilding => city.Zones[building.Street].District;

    // A building of a planned district uses the layouts of its district most of the time. Suburbs and midtown never reach the random calls, so their layouts do not change.
    private Recipe? PickDistrictRecipe(RoomType type)
    {
        if (DistrictOfBuilding < District.Downtown)
        {
            return null;
        }

        Recipe[] options = [.. districtRecipes.GetValueOrDefault($"{DistrictOfBuilding}:{building.Type}:{type}") ?? [], .. districtRecipes.GetValueOrDefault($"{DistrictOfBuilding}:{type}") ?? []];
        return options.Length > 0 && random.Chance(0.85f) ? random.Pick(options) : null;
    }

    // Adds a few more pieces that suit the district's room, after the recipe, so the rooms of one district read alike.
    private void DistrictDress(Plan p)
    {
        if (DistrictOfBuilding < District.Downtown || !districtDress.TryGetValue($"{DistrictOfBuilding}:{p.Section.Type}", out Dress? dress))
        {
            return;
        }

        int heavy = random.Int(1, 3) + (p.Bonus / 2);
        for (int i = 0; i < heavy; i++)
        {
            if (PropCatalog.TryGet(random.Pick(dress.Heavy), out PropDef? def))
            {
                PlaceFloorAt(p, def, AnchorX(p, "x"), random.Range(0.15f, 0.9f), false, 22f);
            }
        }

        if (p.Section.Row == 0)
        {
            int walls = random.Int(1, 3);
            for (int i = 0; i < walls; i++)
            {
                if (PropCatalog.TryGet(random.Pick(dress.Wall), out PropDef? def))
                {
                    PlaceWallAt(p, def, AnchorX(p, "x"));
                }
            }
        }

        int clutterCount = random.Int(1, 4) + (p.Bonus / 2);
        for (int i = 0; i < clutterCount; i++)
        {
            if (PropCatalog.TryGet(random.Pick(dress.Clutter), out PropDef? def))
            {
                PlaceFloorAt(p, def, AnchorX(p, "x"), random.Range(0.1f, 0.97f), false);
            }
        }
    }
}
