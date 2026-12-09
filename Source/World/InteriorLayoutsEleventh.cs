namespace Markwardt.ZombieSurvival;

public sealed partial class InteriorGenerator
{
    /// <summary>
    /// The round eleven room layouts, in the same three string format, keyed by interior kind and room: the rooms that had only one layout (halls, wards, garages, barracks, parlours and small shops).
    /// <see cref="PickEleventh"/> may swap the layout chosen so far for one of these from a stream of its own, so nothing drawn earlier moves.
    /// </summary>
    private static readonly Dictionary<string, Recipe[]> eleventhRecipes = new()
    {
        ["House:Hall"] =
        [
            new("hall_tree coat_closet ?bookcase", "boot_tray@c:0.5 ?umbrella_stand@r:0.85", "?picture ?wall_clock ?stair_notice"),
        ],
        ["Tenement:Hall"] =
        [
            new("broom_closet coat_closet ?radiator", "boot_tray@c:0.5 ?hall_tree@r:0.8", "stair_notice@c ?exit_sign"),
        ],
        ["Medical:Lobby"] =
        [
            new("reception_desk ?water_cooler ?magazine_rack", "drip_pole@r:0.85 ?wheelchair@c:0.9 ?curtain_screen@l:0.8", "?wall_chart ?wall_clock ?first_aid_box"),
        ],
        ["Medical:Office"] =
        [
            new("desk filing_cabinet ?specimen_fridge ?cryo_tank", "office_chair@desk:0.12 ?microscope_desk@r:0.7 ?curtain_screen@l:0.85", "light_table@c ?wall_chart ?eye_chart"),
        ],
        ["Medical:Storage"] =
        [
            new("supply_closet med_cabinet med_cabinet ?specimen_fridge", "gurney@c:0.6 drip_pole@r:0.85 ?curtain_screen@l:0.8", "?first_aid_box ?fire_extinguisher"),
        ],
        ["Industrial:Garage"] =
        [
            new("tire_rack pipe_rack ?workbench ?control_cabinet", "forklift@c:0.55 ?steel_stock@r:0.85 ?vat@l:0.7 ?tool_tray@l:0.88", "gauge_panel@c ?fire_extinguisher"),
        ],
        ["Industrial:Office"] =
        [
            new("desk control_cabinet filing_cabinet ?printer", "office_chair@desk:0.12 plan_table@c:0.65 ?steel_stock@r:0.88", "gauge_panel@c ?whiteboard ?wall_clock ?fuse_box"),
        ],
        ["Military:Bedroom"] =
        [
            new("barracks_bunk ?gear_locker barracks_bunk", "footlocker@c-50:0.5 footlocker@c+50:0.5 folded_cots@r:0.82 ?duffel_bag@l:0.85", "?wall_clock ?rifle_rack_wall"),
        ],
        ["Military:Hall"] =
        [
            new("gear_locker ?barracks_bunk gear_locker ?gear_locker", "folded_cots@c:0.6 ?bunker_sandbags@r:0.85", "?exit_sign ?fire_extinguisher ?wall_banner"),
        ],
        ["OldTown:Office"] =
        [
            new("archive_shelf heavy_desk ?safe ?grandfather_clock", "plan_table@c:0.6 office_chair@heavy_desk:0.12 ?ornate_chest@r:0.82", "?wall_painting_large ?heraldic_banner ?wall_sconce"),
        ],
        ["FuneralHome:Lobby"] =
        [
            new("desk hall_tree ?plant", "memorial_table@c:0.55 stanchion_rope@l:0.85 ?wreath_stand@r:0.85", "?wall_clock ?picture"),
        ],
        ["FuneralHome:Medical"] =
        [
            new("?fridge", "bier@c:0.55 steel_prep_table@l:0.2 ?drip_pole@r:0.85", "?wall_clock ?fluorescent_strip"),
        ],
        ["BarberShop:Shop"] =
        [
            new("?counter ?plant", "dryer_chair@l:0.45 dryer_chair@c:0.45 ?stool@r:0.8", "barber_mirror_wall@c ?poster ?wall_clock"),
        ],
        ["Florist:Shop"] =
        [
            new("flower_cooler counter register ?plant", "seedling_bench@c:0.55 ?flower_buckets@l:0.8 ?potted_tree@r:0.85", "?poster ?wall_clock"),
        ],
        ["Tailor:Shop"] =
        [
            new("tailor_table fabric_bolts ?register", "fitting_step@c:0.55 milliner_stand@l:0.8 ?mannequin@r:0.75", "thread_wall@c ?wall_mirror ?poster"),
        ],
        ["ThriftShop:Shop"] =
        [
            new("hat_display shelf_goods counter register", "milliner_stand@l:0.5 round_clothes_rack@c:0.5 ?fitting_step@r:0.85", "?poster ?wall_mirror ?wall_clock"),
        ],
        ["Butcher:Kitchen"] =
        [
            new("carcass_rail meat_slicer ?fridge", "butcher_block@c:0.55 ?steel_prep_table@r:0.8 ?strip_door@l:0.85", "?fluorescent_strip ?wall_clock"),
        ],
        ["Bank:Vault"] =
        [
            new("deposit_wall ?safe", "ledger_stand@l:0.8 vault_trolley@c:0.55 ?stanchion_rope@r:0.85", "?alarm_panel ?fluorescent_strip"),
        ],
        ["AutoRepair:Garage"] =
        [
            new("parts_wall workbench ?tool_chest", "car_jack_lift@c:0.5 tool_tray@r:0.8 ?dock_coil@l:0.88", "tool_pegboard@workbench ?gauge_panel ?fire_extinguisher"),
        ],
        ["Waterfront:Workshop"] =
        [
            new("workbench pipe_manifold ?pump_unit", "?big_crate@c:0.6 dock_coil@l:0.8 ?tool_tray@r:0.85", "valve_wheel ?tool_pegboard@workbench ?gauge_panel ?life_ring_rack"),
        ],
        ["Downtown:Lobby"] =
        [
            new("reception_desk ?server_rack ?potted_tree", "stanchion_rope@c:0.5 ?sofa@l:0.75 ?control_console@r:0.8", "?monitor_wall ?wall_directory ?wall_clock"),
        ],
    };

    /// <summary>Gets the ids of furniture that no room layout lists, which the dressing of a room places on its own now and then.</summary>
    public static IReadOnlyList<string> UnlistedProps { get; } = ["cloth_pennant", "data_cabinet", "fitting_room", "shoe_wall"];

    // The furniture of the rare facade styles, which the layouts of those styles may lose to a later round: a funeral home always keeps some of its own.
    private static readonly Dictionary<FacadeStyle, string[]> styleFurniture = new()
    {
        [FacadeStyle.FuneralHome] = ["bier", "casket_stand", "memorial_table", "wreath_stand", "guest_book_stand"],
    };

    // The furniture of the district layouts, which swapping a layout would move the loot walks for, so the rooms of the district get it from the dressing instead.
    private static readonly Dictionary<District, string[]> districtFurniture = new()
    {
        [District.Medical] = ["drip_pole", "curtain_screen", "light_table"],
        [District.Military] = ["folded_cots", "bunker_sandbags", "plan_table"],
        [District.Industrial] = ["plan_table", "bunker_sandbags"],
    };

    private int eleventhCalls;

    /// <summary>Returns the keys of the round eleven layouts with the number of layouts under each.</summary>
    public static IEnumerable<(string Key, int Count)> EleventhRecipeKeys()
        => eleventhRecipes.Select(p => (p.Key, p.Value.Length));

    /// <summary>Returns every layout of round eleven as its key and its container kinds with the container kinds of every older layout under the same key, so a test can check that each can take the place of one.</summary>
    public static IEnumerable<(string Key, string[] Kinds, bool HasPartner)> EleventhPartners()
    {
        foreach ((string key, Recipe[] list) in eleventhRecipes)
        {
            foreach (Recipe recipe in list)
            {
                yield return (key, ContainerKinds(recipe), OlderRecipes(key).Any(o => ContainerKinds(o).SequenceEqual(ContainerKinds(recipe))));
            }
        }
    }

    /// <summary>Returns every prop id the round eleven layouts refer to, with the slot it stands in ('b' back, 'f' floor, 'w' wall) and the room type of the key, so tests can check they exist and fit their place.</summary>
    public static IEnumerable<(string Id, char Slot, string Room)> EleventhLayoutTokens()
    {
        foreach ((string key, Recipe[] list) in eleventhRecipes)
        {
            foreach (Recipe recipe in list)
            {
                foreach ((string text, char slot) in new[] { (recipe.Back, 'b'), (recipe.Floor, 'f'), (recipe.Wall, 'w') })
                {
                    foreach (string token in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                    {
                        yield return (token.TrimStart('?').Split('@', ':', '+')[0], slot, key[(key.IndexOf(':', StringComparison.Ordinal) + 1)..]);
                    }
                }
            }
        }
    }

    // Every older layout under a key of the form Kind:Room or under the room alone, from every round, for the check that a new layout has a partner it can replace.
    private static IEnumerable<Recipe> OlderRecipes(string key)
    {
        foreach (Dictionary<string, Recipe[]> group in new[] { recipes, moreRecipes, sixthRecipes, seventhRecipes, eighthRecipes, ninthRecipes, tenthRecipes, districtRecipes })
        {
            foreach (Recipe recipe in (group.GetValueOrDefault(key) ?? []).Concat(group.GetValueOrDefault(key[(key.IndexOf(':', StringComparison.Ordinal) + 1)..]) ?? []))
            {
                yield return recipe;
            }
        }
    }

    // Swaps the layout chosen so far for a round eleven one now and then, from a stream of its own, looking the layouts up by the kind of the building and its facade style; a swap keeps the same searchable furniture so the loot of a building stays what the survey measured.
    private Recipe PickEleventh(RoomType type, Recipe chosen)
    {
        SeededRandom own = SeededRandom.From(building.Seed, 25, (int)type, eleventhCalls++);
        FacadeStyle style = FacadeStyles.Of(building.Type, building.Seed, building.District);
        Recipe[] options = [.. new[] { $"{BuildingTypes.InteriorOf(building.Type)}:{type}", $"{style}:{type}" }.Distinct().SelectMany(key => eleventhRecipes.GetValueOrDefault(key) ?? [])];
        if (DistrictOfBuilding < District.Downtown)
        {
            options = [.. options.Where(r => !UsesDistrictProps(r))];
        }

        string[] kept = ContainerKinds(chosen);
        options = [.. options.Where(r => ContainerKinds(r).SequenceEqual(kept))];
        return options.Length > 0 && own.Chance(0.5f) ? own.Pick(options) : chosen;
    }

    // Marks of the days since the quarantine, from a stream of its own after every other piece of the room: a worn path, handprints, a taped or mattress covered window, a body under a sheet and an abandoned camp, more of them the more ruined the building.
    private void EleventhDress(Plan p)
    {
        if (p.Section.Row != 0)
        {
            return;
        }

        int ruin = building.Ruin;
        SeededRandom main = random;
        random = SeededRandom.From(building.Seed, 26, p.Section.Seed);
        try
        {
            if (random.Chance(0.3f))
            {
                PlaceEleventhFlat(p, "wear_path");
            }

            if (ruin >= 1 && random.Chance(0.3f))
            {
                PlaceEleventhFlat(p, "sheeted_body");
            }

            if (ruin >= 2 && random.Chance(0.3f))
            {
                PlaceEleventhFlat(p, "abandoned_camp");
            }

            if (ruin >= 2 && random.Chance(0.5f))
            {
                string wall = random.Pick(["mattress_barricade", "taped_window", "wall_handprints"]);
                if (PropCatalog.TryGet(wall, out PropDef? def) && def.Rooms.Contains(p.Section.Type))
                {
                    PlaceWallAt(p, def, AnchorX(p, "x"));
                }
            }

            // The furniture no layout lists (a server rack, a fitting booth, a cloth pennant) turns up now and then where its room allows it, so it is seen in some city.
            FacadeStyle style = FacadeStyles.Of(building.Type, building.Seed, building.District);
            string[] own = [.. styleFurniture.GetValueOrDefault(style) ?? [], .. districtFurniture.GetValueOrDefault(DistrictOfBuilding) ?? []];
            foreach (string id in own)
            {
                if (random.Chance(styleFurniture.GetValueOrDefault(style)?.Contains(id) == true ? 0.7f : 0.35f) && PropCatalog.Get(id) is { } styled && styled.Rooms.Contains(p.Section.Type))
                {
                    PlaceUnlisted(p, styled);
                }
            }

            PropDef[] fitting = [.. UnlistedProps.Select(id => PropCatalog.Get(id)).Where(d => d.Rooms.Contains(p.Section.Type))];
            if (fitting.Length > 0 && random.Chance(0.2f))
            {
                PlaceUnlisted(p, random.Pick(fitting));
            }
        }
        finally
        {
            random = main;
        }
    }

    private void PlaceUnlisted(Plan p, PropDef def)
    {
        if (def.WallHeight > 0 && !def.Blocks)
        {
            PlaceWallAt(p, def, AnchorX(p, "x"));
        }
        else
        {
            PlaceFloorAt(p, def, AnchorX(p, "x"), 0.1f, false);
        }
    }

    private void PlaceEleventhFlat(Plan p, string id)
    {
        if (!PropCatalog.TryGet(id, out PropDef? flat) || !flat.Rooms.Contains(p.Section.Type))
        {
            return;
        }

        float x = Math.Clamp(AnchorX(p, "x"), p.Section.X0 + 30f + (flat.Width / 2f), Math.Max(p.Section.X0 + 31f + (flat.Width / 2f), p.Section.X1 - 30f - (flat.Width / 2f)));
        AddProp(p.Room, flat, x, p.LowY + random.Range(6f, Math.Max(7f, p.HighY - p.LowY - 4f)), random.Chance(0.5f));
    }
}
