namespace Markwardt.ZombieSurvival;

public sealed partial class InteriorGenerator
{
    /// <summary>More room layouts in the same format, mixed in with the main ones. They bring in the closets, big crates and heavy furniture.</summary>
    private static readonly Dictionary<string, Recipe[]> moreRecipes = new()
    {
        ["Living"] =
        [
            new("heavy_bookcase sofa_large ?grandfather_clock ?upright_piano", "coffee_table@sofa_large:0.3 ?fern_stand@l:0.7 ?armchair@r:0.7", "?wall_painting_large ?wall_tv ?wall_sconce"),
            new("?upright_piano sofa heavy_bookcase ?floor_lamp", "coffee_table@sofa:0.32 ?heavy_table@r:0.8", "?wall_photos ?mounted_antlers"),
        ],
        ["Kitchen"] =
        [
            new("fridge counter sink_counter stove ?cabinet_heavy", "heavy_table@c:0.55+chairs ?deep_freezer@l:0.88", "?pot_rack@stove ?wall_hooks ?wall_cupboard"),
        ],
        ["Dining"] =
        [
            new("dining_hutch heavy_dresser ?grandfather_clock", "heavy_table@c:0.5+chairs", "?wall_painting_large ?pot_rack ?wall_sconce"),
        ],
        ["Bedroom"] =
        [
            new("closet nightstand bed nightstand ?heavy_dresser", "?bed_chest@bed:0.3 ?dog_bed@r:0.8", "?wall_photos@bed ?wall_guitar ?wall_sconce"),
            new("armoire_empty bed ?nightstand ?heavy_bookcase ?closet", "?toy_box@bed:0.35 ?laundry_hamper@r:0.8", "?wall_tv ?wall_photos"),
        ],
        ["Office"] =
        [
            new("supply_closet heavy_desk ?cabinet_heavy ?snack_machine", "office_chair@heavy_desk:0.12 ?heavy_table@c:0.65 ?paper_shredder@r:0.8", "exit_sign@heavy_desk ?wall_clock ?first_aid_box"),
            new("heavy_bookcase heavy_desk filing_cabinet ?soda_machine ?trophy_case", "office_chair@heavy_desk:0.12 ?armchair@r:0.7", "?exit_sign ?wall_painting_large"),
        ],
        ["Shop"] =
        [
            new("shelf_goods ?snack_machine ?soda_machine counter register", "display_table@c:0.5 ?sale_bin@r:0.8 ?sandwich_board@l:0.9", "?neon_sign ?exit_sign ?poster"),
        ],
        ["Storage"] =
        [
            new("closet supply_closet rack_shelving", "big_crate@c:0.5 ?oil_drum@r:0.8", "?exit_sign ?first_aid_box"),
            new("steel_shelving ?closet cabinet_heavy ?water_heater", "big_crate@l:0.55 ?big_crate@r:0.6 ?bucket@c:0.85", "?wall_vent ?fire_extinguisher"),
        ],
        ["Medical"] =
        [
            new("supply_closet med_cabinet ?cabinet_heavy ?sterilizer", "gurney@c:0.5 ?medical_scale@r:0.7 ?biohazard_bin@l:0.85", "?wall_chart ?first_aid_box ?wall_clock"),
        ],
        ["Classroom"] =
        [
            new("supply_closet trophy_case ?heavy_bookcase ?coat_rack", "grid:school_desk:4:2 ?long_bench@r:0.9", "chalkboard@c ?wall_banner ?wall_chart"),
        ],
        ["Sanctuary"] =
        [
            new("statue_saint pulpit altar statue_saint ?upright_piano", "pews:3 ?prayer_kneeler@altar:0.25 ?candle_stand@altar+70:0.15", "crucifix@altar ?wall_banner ?wall_sconce"),
        ],
        ["Cell"] =
        [
            new("cabinet_heavy cot cell_bars ?heavy_desk", "long_bench@c:0.7 ?bucket@l:0.85", "?wall_damage ?wanted_board ?wall_vent"),
        ],
        ["Lobby"] =
        [
            new("trophy_case reception_desk snack_machine ?soda_machine", "long_bench@l:0.75 ?fern_stand@r:0.8 ?suitcase@c:0.9", "?exit_sign ?wall_banner ?wall_painting_large"),
            new("sofa_large ?arcade_cabinet statue_saint ?potted_tree", "heavy_table@r:0.75 ?wet_floor_sign@c:0.85", "?wall_tv ?exit_sign ?wall_sconce"),
        ],
        ["Workshop"] =
        [
            new("workbench_empty supply_closet ?tool_chest ?cabinet_heavy", "big_crate@c:0.55 ?engine_block@l:0.75 ?oil_drum@r:0.85", "tool_pegboard@workbench_empty ?wall_vent ?first_aid_box"),
        ],
        ["Garage"] =
        [
            new("workbench_empty steel_shelving ?tool_chest ?supply_closet", "car@c:0.5 ?big_crate@r:0.85 ?gas_can@l:0.9", "tool_pegboard@workbench_empty ?exit_sign"),
        ],
        ["Laundry"] =
        [
            new("closet washer dryer ?soda_machine", "ironing_board@c:0.6 ?laundry_cart@r:0.75 ?clothes_pile@l:0.85", "?wall_hooks ?wall_vent ?exit_sign"),
        ],
        ["Library"] =
        [
            new("heavy_bookcase library_shelf heavy_bookcase ?grandfather_clock", "heavy_table@c:0.5+chairs ?book_pile@l:0.85", "?wall_painting_large ?wall_sconce"),
        ],
        ["Bar"] =
        [
            new("arcade_cabinet bar_counter ?upright_piano ?soda_machine", "stool@bar_counter-30:0.3 stool@bar_counter+30:0.3 ping_pong_table@r:0.75 ?heavy_table@l:0.7+chairs", "neon_sign@bar_counter ?wall_tv ?wall_guitar"),
        ],
        ["Hall"] =
        [
            new("closet ?grandfather_clock ?snack_machine ?soda_machine ?statue_saint", "long_bench@c:0.7 ?suitcase@l:0.85", "?exit_sign ?wall_painting_large ?wall_sconce ?wall_banner"),
            new("armoire_empty ?trophy_case ?low_shelf ?heavy_dresser", "?stack_of_chairs@r:0.8 ?wet_floor_sign@c:0.85", "?exit_sign ?wall_photos ?wall_hooks"),
        ],
        ["Vault"] =
        [
            new("deposit_boxes ?cabinet_heavy ?heavy_desk", "bullion_stack@c:0.5 ?cash_cart@l:0.6", "?wall_vent"),
        ],
    };

    /// <summary>Wall decoration that rooms may pick in addition to the ones in <see cref="wallPools"/>.</summary>
    private static readonly Dictionary<RoomType, string[]> wallExtras = new()
    {
        [RoomType.Living] = ["wall_painting_large", "wall_photos", "wall_sconce", "mounted_antlers", "wall_guitar", "wall_tv", "wall_damage"],
        [RoomType.Kitchen] = ["pot_rack", "wall_photos", "wall_hooks", "wall_vent", "first_aid_box"],
        [RoomType.Dining] = ["wall_painting_large", "wall_sconce", "mounted_antlers", "neon_sign", "pot_rack", "wall_photos"],
        [RoomType.Bedroom] = ["wall_photos", "wall_guitar", "wall_hooks", "wall_tv", "wall_sconce"],
        [RoomType.Bathroom] = ["wall_vent", "wall_hooks", "first_aid_box", "wall_damage"],
        [RoomType.Office] = ["exit_sign", "first_aid_box", "wall_vent", "wall_damage"],
        [RoomType.Shop] = ["neon_sign", "exit_sign", "wall_vent", "first_aid_box", "wall_damage"],
        [RoomType.Storage] = ["wall_vent", "exit_sign", "wall_hooks", "first_aid_box", "wall_damage"],
        [RoomType.Workshop] = ["wall_vent", "wall_hooks", "first_aid_box", "exit_sign", "wall_damage"],
        [RoomType.Garage] = ["wall_vent", "wall_hooks", "first_aid_box", "exit_sign", "wall_damage"],
        [RoomType.Hall] = ["exit_sign", "wall_sconce", "wall_hooks", "wall_banner", "wall_painting_large", "wall_photos", "wall_vent", "first_aid_box", "wall_damage"],
        [RoomType.Lobby] = ["exit_sign", "wall_sconce", "wall_painting_large", "wall_banner", "wall_tv", "first_aid_box", "wall_damage"],
        [RoomType.Medical] = ["wall_chart", "first_aid_box", "wall_tv", "exit_sign", "wall_vent", "wall_hooks"],
        [RoomType.Classroom] = ["wall_chart", "wall_banner", "exit_sign", "wall_hooks", "wall_vent"],
        [RoomType.Library] = ["wall_painting_large", "wall_sconce", "wall_photos", "exit_sign"],
        [RoomType.Bar] = ["neon_sign", "wall_tv", "wall_guitar", "mounted_antlers", "wall_painting_large", "wall_sconce", "wall_banner"],
        [RoomType.Cell] = ["wall_vent", "wall_damage", "exit_sign", "wall_hooks"],
        [RoomType.Laundry] = ["wall_vent", "wall_hooks", "first_aid_box", "exit_sign"],
        [RoomType.Sanctuary] = ["wall_painting_large", "wall_sconce", "wall_banner"],
        [RoomType.Vault] = ["wall_vent", "wall_damage"],
    };

    /// <summary>Furniture that may be added to the back wall of a room beyond its layout. These are listed last so they are the first dropped when the wall is full.</summary>
    private static readonly Dictionary<RoomType, string[]> backExtras = new()
    {
        [RoomType.Living] = ["heavy_bookcase", "grandfather_clock", "upright_piano", "low_shelf", "sofa_large", "dining_hutch"],
        [RoomType.Kitchen] = ["dining_hutch", "cabinet_heavy", "low_shelf", "broom_mop"],
        [RoomType.Dining] = ["dining_hutch", "heavy_dresser", "grandfather_clock", "armoire_empty", "heavy_bookcase"],
        [RoomType.Bedroom] = ["closet", "heavy_dresser", "armoire_empty", "heavy_bookcase", "low_shelf"],
        [RoomType.Office] = ["supply_closet", "cabinet_heavy", "heavy_bookcase", "snack_machine", "soda_machine", "low_shelf", "trophy_case"],
        [RoomType.Shop] = ["armoire_empty", "snack_machine", "soda_machine"],
        [RoomType.Storage] = ["closet", "supply_closet", "steel_shelving", "cabinet_heavy", "workbench_empty"],
        [RoomType.Medical] = ["supply_closet", "cabinet_heavy", "snack_machine", "soda_machine"],
        [RoomType.Classroom] = ["heavy_bookcase", "supply_closet", "trophy_case", "upright_piano", "low_shelf", "snack_machine"],
        [RoomType.Sanctuary] = ["statue_saint", "upright_piano"],
        [RoomType.Cell] = ["cabinet_heavy", "heavy_dresser", "heavy_desk"],
        [RoomType.Lobby] = ["trophy_case", "snack_machine", "soda_machine", "arcade_cabinet", "grandfather_clock", "sofa_large", "statue_saint", "heavy_desk"],
        [RoomType.Workshop] = ["workbench_empty", "supply_closet", "steel_shelving", "cabinet_heavy", "tool_chest"],
        [RoomType.Laundry] = ["closet", "armoire_empty", "snack_machine", "soda_machine"],
        [RoomType.Library] = ["heavy_bookcase", "grandfather_clock", "trophy_case", "low_shelf", "heavy_desk"],
        [RoomType.Bar] = ["arcade_cabinet", "soda_machine", "upright_piano", "sofa_large"],
        [RoomType.Garage] = ["steel_shelving", "tool_chest", "workbench_empty", "snack_machine", "soda_machine"],
        [RoomType.Hall] = ["closet", "grandfather_clock", "heavy_dresser", "trophy_case", "snack_machine", "soda_machine", "armoire_empty", "statue_saint", "low_shelf", "arcade_cabinet"],
        [RoomType.Vault] = ["cabinet_heavy", "heavy_desk"],
    };

    /// <summary>Heavy furniture that may stand free in the middle of a room. They are placed with generous space around them so every route stays open.</summary>
    private static readonly Dictionary<RoomType, string[]> heavyFloor = new()
    {
        [RoomType.Living] = ["fern_stand", "heavy_table"],
        [RoomType.Kitchen] = ["heavy_table", "deep_freezer"],
        [RoomType.Dining] = ["heavy_table", "stack_of_chairs", "fern_stand"],
        [RoomType.Bedroom] = ["suitcase", "fern_stand"],
        [RoomType.Office] = ["fern_stand"],
        [RoomType.Shop] = ["display_table", "sale_bin", "deep_freezer"],
        [RoomType.Storage] = ["big_crate", "oil_drum", "stack_of_chairs", "deep_freezer"],
        [RoomType.Medical] = ["gurney", "fern_stand"],
        [RoomType.Classroom] = ["heavy_table", "long_bench", "stack_of_chairs", "ping_pong_table"],
        [RoomType.Sanctuary] = ["long_bench", "stack_of_chairs"],
        [RoomType.Cell] = ["long_bench", "heavy_table"],
        [RoomType.Lobby] = ["long_bench", "ping_pong_table", "fern_stand", "suitcase", "heavy_table"],
        [RoomType.Workshop] = ["big_crate", "oil_drum", "engine_block", "long_bench"],
        [RoomType.Laundry] = ["long_bench", "ironing_board"],
        [RoomType.Library] = ["heavy_table", "fern_stand"],
        [RoomType.Bar] = ["ping_pong_table", "heavy_table", "stack_of_chairs"],
        [RoomType.Garage] = ["big_crate", "oil_drum", "engine_block", "long_bench"],
        [RoomType.Hall] = ["long_bench", "fern_stand", "suitcase", "stack_of_chairs"],
        [RoomType.Vault] = ["bullion_stack"],
    };

    /// <summary>Small litter and clutter that never blocks the way.</summary>
    private static readonly Dictionary<RoomType, string[]> clutter = new()
    {
        [RoomType.Living] = ["bottles_floor", "toy_blocks", "book_pile", "lantern", "dog_bed", "teddy_bear", "cactus_pot", "backpack_floor", "ice_chest", "overturned_chair"],
        [RoomType.Kitchen] = ["trash_bag", "bucket", "bottles_floor", "shopping_bags", "dog_bed", "overturned_chair", "broom_mop", "ice_chest", "cactus_pot"],
        [RoomType.Dining] = ["bottles_floor", "overturned_chair", "trash_bag", "cactus_pot", "shopping_bags"],
        [RoomType.Bedroom] = ["teddy_bear", "toy_blocks", "book_pile", "backpack_floor", "duffel_bag", "dog_bed", "laundry_hamper"],
        [RoomType.Bathroom] = ["bucket", "wet_floor_sign", "biohazard_bin", "trash_bag", "medical_scale"],
        [RoomType.Office] = ["book_pile", "paper_shredder", "trash_bag", "overturned_chair", "cactus_pot", "backpack_floor", "wet_floor_sign", "bin"],
        [RoomType.Shop] = ["shopping_bags", "trash_bag", "sandwich_board", "overturned_chair", "paint_cans", "wet_floor_sign", "backpack_floor", "bottles_floor"],
        [RoomType.Storage] = ["bucket", "gas_can", "paint_cans", "trash_bag", "duffel_bag", "lantern", "ice_chest", "tarp_pile"],
        [RoomType.Medical] = ["biohazard_bin", "wet_floor_sign", "bucket", "teddy_bear", "trash_bag", "duffel_bag"],
        [RoomType.Classroom] = ["backpack_floor", "book_pile", "toy_blocks", "teddy_bear", "overturned_chair", "wet_floor_sign", "trash_bag", "cactus_pot"],
        [RoomType.Sanctuary] = ["prayer_kneeler", "lantern", "book_pile", "bucket", "trash_bag"],
        [RoomType.Cell] = ["bucket", "trash_bag", "bottles_floor", "duffel_bag", "paper_shredder", "book_pile", "lantern"],
        [RoomType.Lobby] = ["wet_floor_sign", "shopping_bags", "sandwich_board", "backpack_floor", "paper_shredder", "trash_bag", "cactus_pot", "duffel_bag"],
        [RoomType.Workshop] = ["gas_can", "paint_cans", "bucket", "lantern", "trash_bag", "duffel_bag"],
        [RoomType.Laundry] = ["bucket", "wet_floor_sign", "trash_bag", "laundry_hamper"],
        [RoomType.Library] = ["book_pile", "cactus_pot", "backpack_floor", "overturned_chair", "lantern"],
        [RoomType.Bar] = ["bottles_floor", "overturned_chair", "trash_bag", "ice_chest", "lantern", "sandwich_board", "backpack_floor"],
        [RoomType.Garage] = ["gas_can", "paint_cans", "bucket", "duffel_bag", "trash_bag", "ice_chest", "lantern"],
        [RoomType.Hall] = ["shopping_bags", "wet_floor_sign", "trash_bag", "backpack_floor", "duffel_bag", "bucket", "broom_mop", "cactus_pot"],
        [RoomType.Vault] = ["duffel_bag", "paper_shredder"],
    };

    /// <summary>The flat decals that are floor coverings rather than dirt.</summary>
    private static readonly HashSet<string> rugIds = ["rug", "runner_rug", "round_rug", "bath_mat", "doormat", "drop_cloth", "bedroll"];

    private static IEnumerable<string> MoreLayoutIds()
    {
        List<string> ids = [];
        foreach (Recipe recipe in moreRecipes.Values.SelectMany(r => r))
        {
            foreach (string token in $"{recipe.Back} {recipe.Floor} {recipe.Wall}".Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                string t = token.TrimStart('?');
                if (t.StartsWith("pews:", StringComparison.Ordinal))
                {
                    ids.Add("pew");
                    continue;
                }

                if (t.StartsWith("grid:", StringComparison.Ordinal))
                {
                    ids.Add(t.Split(':')[1]);
                    continue;
                }

                ids.Add(t.Split('@', ':', '+')[0]);
            }
        }

        ids.AddRange(wallExtras.Values.SelectMany(v => v));
        ids.AddRange(backExtras.Values.SelectMany(v => v));
        ids.AddRange(heavyFloor.Values.SelectMany(v => v));
        ids.AddRange(clutter.Values.SelectMany(v => v));
        return ids;
    }

    private static Recipe[] RecipesFor(string key)
    {
        recipes.TryGetValue(key, out Recipe[]? main);
        moreRecipes.TryGetValue(key, out Recipe[]? more);
        return [.. main ?? [], .. more ?? []];
    }

    /// <summary>Adds a few optional pieces from the room's extra furniture to the end of its back wall list.</summary>
    private string WithBackExtras(RoomType type, string back, int widthBonus)
    {
        if (!backExtras.TryGetValue(type, out string[]? pool) || pool.Length == 0)
        {
            return back;
        }

        List<string> tokens = [.. back.Split(' ', StringSplitOptions.RemoveEmptyEntries)];
        int add = random.Int(1, 4) + widthBonus;
        for (int i = 0; i < add; i++)
        {
            string id = random.Pick(pool);
            if (!tokens.Any(t => t.TrimStart('?') == id))
            {
                tokens.Add("?" + id);
            }
        }

        return string.Join(' ', tokens);
    }

    private void HeavyFloor(Plan p)
    {
        if (!heavyFloor.TryGetValue(p.Section.Type, out string[]? pool) || pool.Length == 0)
        {
            return;
        }

        int count = random.Int(1, 3) + (p.Section.Width > 330f ? 1 : 0) + (p.Bonus / 2);
        for (int i = 0; i < count; i++)
        {
            if (PropCatalog.TryGet(random.Pick(pool), out PropDef? def))
            {
                PlaceFloorAt(p, def, AnchorX(p, "x"), random.Range(0.15f, 0.9f), false, 22f);
            }
        }
    }

    private void Clutter(Plan p)
    {
        if (!clutter.TryGetValue(p.Section.Type, out string[]? pool) || pool.Length == 0)
        {
            return;
        }

        int count = (int)(p.Section.Width * p.Section.Depth / 18000f) + random.Int(1, 4);
        for (int i = 0; i < count; i++)
        {
            if (!PropCatalog.TryGet(random.Pick(pool), out PropDef? def))
            {
                continue;
            }

            if (def.Placement == PropPlacement.Back)
            {
                PlaceFloorAt(p, def, random.Chance(0.5f) ? p.Section.X0 + 40f : p.Section.X1 - 40f, random.Range(0f, 0.25f), false);
            }
            else
            {
                PlaceFloorAt(p, def, AnchorX(p, "x"), random.Range(0.1f, 0.97f), false);
            }
        }
    }

    private void Decals(Plan p)
    {
        PropDef[] flats = PropCatalog.All.Where(d => d.Placement == PropPlacement.Flat && !rugIds.Contains(d.Id) && !PropCatalog.VarietyIds.Contains(d.Id) && !PropCatalog.NinthIds.Contains(d.Id) && d.Rooms.Contains(p.Section.Type)).OrderBy(d => d.Id, StringComparer.Ordinal).ToArray();
        if (flats.Length == 0)
        {
            return;
        }

        int count = random.Int(1, 4) + (p.Section.Width > 330f ? 1 : 0) + (p.Bonus / 2);
        for (int i = 0; i < count; i++)
        {
            PropDef flat = random.Pick(flats);
            float x = Math.Clamp(AnchorX(p, "x"), p.Section.X0 + 30f + (flat.Width / 2f), Math.Max(p.Section.X0 + 31f + (flat.Width / 2f), p.Section.X1 - 30f - (flat.Width / 2f)));
            AddProp(p.Room, flat, x, p.LowY + random.Range(6f, Math.Max(7f, p.HighY - p.LowY - 4f)), random.Chance(0.5f));
        }
    }
}
