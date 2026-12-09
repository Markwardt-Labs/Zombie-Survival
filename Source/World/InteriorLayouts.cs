namespace Markwardt.ZombieSurvival;

public sealed partial class InteriorGenerator
{
    /// <summary>
    /// A room layout written as three strings. Back lists the props that stand against the back wall from one side to the other (a leading question mark makes a prop optional).
    /// Floor lists props in the room as id@anchor:depth, where the anchor is a back prop, c, l, r or x and may carry a pixel offset such as sofa+30, and depth runs from 0 (behind) to 1 (in front);
    /// +chairs seats a table, grid:id:columns:rows fills a grid and pews:n makes church benches around an aisle. Wall lists wall mounted props as id@anchor.
    /// </summary>
    private sealed record Recipe(string Back, string Floor, string Wall = "");

    private sealed class Plan
    {
        public required ZoneInfo Room { get; init; }

        public required RoomSection Section { get; init; }

        public required List<Rect2> Used { get; init; }

        public required List<float> Taken { get; init; }

        public required float BackBase { get; init; }

        public required bool Mirror { get; init; }

        public Dictionary<string, float> Anchors { get; } = [];

        public float LowY => Section.Y0 + (Section.Row == 0 ? 46f : 22f);

        /// <summary>Gets how many extra pieces of every kind a room this size takes: none for a small room, up to four for a very large one.</summary>
        public int Bonus => Math.Clamp((int)MathF.Round((Section.Width * Section.Depth - 50000f) / 45000f), 0, 4);

        /// <summary>Gets how many extra pieces a wall this long takes.</summary>
        public int WidthBonus => Math.Clamp((int)((Section.Width - 260f) / 120f), 0, 4);

        public float HighY => Section.Y1 - 14f;
    }

    private static readonly Dictionary<string, Recipe[]> recipes = new()
    {
        ["Living"] =
        [
            new("?potted_tree sofa side_table tv_stand ?bookcase", "coffee_table@sofa:0.3 ?armchair@c:0.7 ?ottoman@sofa:0.75", "?picture@sofa ?wall_clock"),
            new("?bookcase armchair fireplace armchair ?plant ?record_player", "coffee_table@fireplace:0.32 ?ottoman@fireplace:0.75", "?picture@fireplace"),
            new("bookcase tv_stand ?fish_tank sofa ?floor_lamp", "coffee_table@sofa:0.32 ?armchair@l:0.7", "?wall_mirror"),
            new("piano ?armchair sofa side_table ?bookcase", "coffee_table@sofa:0.32 ?floor_lamp@r:0.8", "?picture@sofa"),
        ],
        ["Kitchen"] =
        [
            new("fridge counter sink_counter stove ?microwave_cart ?pantry", "?kitchen_island@c:0.5 ?trash_can@l:0.85", "?wall_cupboard@sink_counter ?wall_shelf@stove ?calendar"),
            new("pantry fridge sink_counter stove counter ?trash_can", "kitchen_table@c:0.55+chairs", "?wall_cupboard@sink_counter ?wall_clock"),
            new("sink_counter stove counter fridge ?bread_rack", "kitchen_island@c:0.55 ?stool@c-40:0.85 ?stool@c+40:0.85", "?wall_cupboard ?wall_shelf@counter"),
        ],
        ["Dining"] =
        [
            new("?china_cabinet sideboard ?potted_tree", "dining_table@c:0.5+chairs", "?picture@sideboard ?wall_mirror"),
            new("sideboard ?china_cabinet ?plant", "dining_table@l:0.5+chairs ?round_table@r:0.65+chairs", "?picture ?wall_clock"),
            new("?fireplace sideboard ?plant", "dining_table@c:0.55+chairs", "?wall_mirror@sideboard"),
        ],
        ["Diner:Dining"] =
        [
            new("diner_counter ?pie_case ?jukebox", "stool@diner_counter-34:0.3 stool@diner_counter:0.3 stool@diner_counter+34:0.3 booth@l:0.7 booth@r:0.7 ?round_table@c:0.85+chairs", "menu_board@diner_counter ?wall_clock"),
            new("?jukebox bakery_case diner_counter", "stool@diner_counter-34:0.3 stool@diner_counter+34:0.3 ?booth@c:0.75 ?round_table@r:0.85+chairs", "?menu_board ?wall_clock"),
        ],
        ["Bedroom"] =
        [
            new("?wardrobe nightstand bed nightstand ?dresser", "?bed_chest@bed:0.3 ?laundry_hamper@r:0.8", "?picture@bed ?wall_mirror@dresser ?wall_shelf"),
            new("wardrobe bunk_bed ?bookcase", "toy_box@c:0.5 ?laundry_hamper@l:0.8", "?poster ?wall_clock"),
            new("vanity ?nightstand bed nightstand ?bookcase", "?ottoman@bed:0.3 ?bed_chest@vanity:0.7", "wall_mirror@vanity ?picture@bed"),
            new("crib ?nightstand bed ?wardrobe ?plant", "?toy_box@crib:0.4 ?laundry_hamper@r:0.8", "?picture@bed ?poster"),
        ],
        ["Hotel:Bedroom"] =
        [
            new("nightstand bed nightstand ?desk ?wardrobe", "?luggage_cart@r:0.6 ?armchair@l:0.65", "?picture@bed ?wall_mirror"),
            new("?wardrobe bed nightstand ?dresser ?plant", "?bed_chest@bed:0.3 ?armchair@r:0.7", "?picture@bed ?wall_clock"),
        ],
        ["Bathroom"] =
        [
            new("bathtub toilet bath_sink ?laundry_hamper", "?bath_mat@bathtub:0.15", "wall_mirror@bath_sink ?towel_rack@bathtub ?medicine_cabinet"),
            new("shower_stall toilet bath_sink", "?mop_bucket@r:0.8 ?bath_mat@shower_stall:0.15", "wall_mirror@bath_sink ?towel_rack ?medicine_cabinet"),
            new("bath_sink toilet bathtub", "?laundry_hamper@l:0.8 ?bath_mat@bathtub:0.15", "wall_mirror@bath_sink ?medicine_cabinet ?towel_rack@bathtub"),
        ],
        ["Office"] =
        [
            new("filing_cabinet ?water_cooler ?printer ?vending_machine", "cubicle@l:0.4 cubicle@c:0.4 ?cubicle@r:0.4", "whiteboard@c ?bulletin_board ?wall_clock"),
            new("bookcase desk filing_cabinet ?safe ?plant", "office_chair@desk:0.12 ?armchair@r:0.7 ?sofa@l:0.75", "?picture@desk ?wall_clock ?calendar"),
            new("?coffee_station ?printer ?filing_cabinet ?plant", "conference_table@c:0.45+chairs ?office_chair@l:0.85", "whiteboard@c ?bulletin_board"),
            new("desk bookcase ?computer_desk ?filing_cabinet", "office_chair@desk:0.12 ?office_chair@computer_desk:0.12 ?globe@r:0.7", "?wall_clock ?poster ?calendar"),
        ],
        ["Shop"] =
        [
            new("shelf_goods shelf_goods ?display_fridge counter register ?magazine_rack", "gondola_shelf@c:0.45 ?produce_stand@r:0.75 ?shopping_cart@l:0.85", "?poster ?wall_clock ?menu_board"),
            new("display_fridge shelf_goods shelf_goods ?magazine_rack register counter", "?gondola_shelf@l:0.45 ?gondola_shelf@r:0.45 ?hand_truck@c:0.85", "?wall_clock ?poster"),
            new("shelf_goods ?clothes_rack counter register ?plant", "clothes_rack@l:0.45 ?mannequin@c:0.55 ?mannequin@r:0.5 ?clothes_rack@r:0.8", "?poster ?wall_mirror"),
        ],
        ["Supermarket:Shop"] =
        [
            new("display_fridge display_fridge shelf_goods bread_rack ?magazine_rack", "gondola_shelf@l:0.35 gondola_shelf@c:0.35 ?gondola_shelf@r:0.35 ?freezer_chest@c:0.75 ?shopping_cart@l:0.88", "?menu_board ?wall_clock"),
            new("shelf_goods shelf_goods shelf_goods ?display_fridge ?atm", "gondola_shelf@l:0.3 gondola_shelf@c:0.3 gondola_shelf@r:0.3 checkout_lane@c:0.8 ?shopping_cart@r:0.9", "?poster"),
        ],
        ["Pharmacy:Shop"] =
        [
            new("pharmacy_shelf pharmacy_shelf ?shelf_goods counter register", "?gondola_shelf@c:0.5 ?magazine_rack@r:0.85 ?medical_scale@l:0.8", "?wall_clock ?poster"),
            new("pharmacy_shelf counter register ?magazine_rack ?pharmacy_shelf", "?gondola_shelf@l:0.5 ?medical_scale@r:0.8", "?wall_clock ?eye_chart"),
        ],
        ["Bakery:Shop"] =
        [
            new("bread_rack bakery_case counter register ?display_fridge", "?round_table@r:0.65+chairs ?round_table@c:0.85+chairs", "menu_board@bakery_case ?wall_clock"),
            new("?bread_rack register counter bakery_case bread_rack", "?round_table@l:0.7+chairs", "?menu_board ?wall_clock"),
        ],
        ["Hardware:Shop"] =
        [
            new("hardware_shelf hardware_shelf paint_rack counter register ?ladder", "lumber_rack@c:0.5 ?hand_truck@r:0.8 ?sawhorse@l:0.8", "?poster ?wall_clock ?tool_pegboard@hardware_shelf"),
            new("paint_rack hardware_shelf ?ladder hardware_shelf register counter", "lumber_rack@l:0.5 ?gondola_shelf@r:0.5 ?hand_truck@c:0.88", "?tool_pegboard ?calendar"),
        ],
        ["Storage"] =
        [
            new("rack_shelving ?pantry ?water_heater", "?cardboard_stack@c:0.5 ?mop_bucket@r:0.85", "?fire_extinguisher ?calendar"),
            new("?boiler rack_shelving ?rack_shelving ?ladder", "?mop_bucket@l:0.8 ?hand_truck@r:0.7", "?fuse_box ?fire_extinguisher"),
            new("rack_shelving ?water_heater ?shelf_goods", "?pallet_stack@c:0.6 ?cardboard_stack@l:0.5", "?calendar"),
        ],
        ["Warehouse:Storage"] =
        [
            new("rack_shelving rack_shelving ?pallet_boxes", "pallet_stack@c:0.5 ?forklift@r:0.75 ?hand_truck@l:0.85 ?cardboard_stack@l:0.45", "?tool_pegboard ?fire_extinguisher"),
            new("pallet_boxes rack_shelving ?rack_shelving ?water_heater", "pallet_stack@l:0.55 pallet_stack@r:0.55 ?drum_stack@c:0.8", "?fire_extinguisher ?calendar"),
        ],
        ["Medical"] =
        [
            new("med_cabinet ?sterilizer bath_sink ?filing_cabinet", "exam_table@c:0.5 ?medical_scale@r:0.7 ?wheelchair@l:0.8 ?instrument_cart@c+55:0.5", "?eye_chart ?xray_viewer ?wall_clock"),
            new("med_cabinet med_cabinet ?bath_sink ?desk", "exam_table@l:0.5 exam_table@r:0.5 ?privacy_curtain@c:0.5", "?eye_chart ?calendar"),
            new("?med_cabinet ?filing_cabinet", "hospital_bed@l:0.45 hospital_bed@c:0.45 ?hospital_bed@r:0.45 ?iv_stand@c-45:0.7 ?privacy_curtain@l:0.8", "?wall_clock"),
        ],
        ["Classroom"] =
        [
            new("desk ?bookcase ?cubbies ?coat_rack", "grid:school_desk:5:2 ?globe@l:0.12", "chalkboard@c ?world_map ?bulletin_board ?wall_clock"),
            new("?computer_desk desk ?bookcase", "grid:school_desk:4:2 ?easel@r:0.8", "chalkboard@c ?bulletin_board ?world_map"),
        ],
        ["Sanctuary"] =
        [
            new("?church_organ pulpit altar ?piano", "pews:3 ?candle_stand@altar-70:0.15 ?candle_stand@altar+70:0.15 ?baptismal_font@r:0.85", "crucifix@altar ?hymn_board@pulpit"),
            new("altar pulpit ?confession_booth ?church_organ ?donation_box", "pews:3 ?candle_stand@altar-60:0.15 ?candle_stand@altar+60:0.15", "crucifix@altar ?wall_clock"),
        ],
        ["Cell"] =
        [
            new("cell_bars ?cot evidence_locker", "?holding_bench@r:0.7", "?wanted_board"),
            new("cot cell_bars ?gun_rack ?filing_cabinet", "?holding_bench@c:0.75", "wanted_board ?calendar"),
            new("gun_rack evidence_locker ?desk ?lockers", "?office_chair@desk:0.15", "?wanted_board ?wall_clock"),
        ],
        ["Lobby"] =
        [
            new("reception_desk ?potted_tree ?coat_rack ?waiting_chairs", "?sofa@l:0.75 ?coffee_table@l:0.95 ?rope_barrier@r:0.7", "?wall_directory ?wall_clock ?picture"),
            new("?potted_tree desk ?vending_machine ?waiting_chairs ?magazine_rack", "?sofa@r:0.75 ?ottoman@r:0.95", "?bulletin_board ?wall_clock"),
        ],
        ["Bank:Lobby"] =
        [
            new("teller_counter ?atm ?potted_tree", "rope_barrier@c:0.5 ?waiting_chairs@r:0.8 ?sofa@l:0.8", "?wall_directory ?wall_clock"),
            new("?potted_tree teller_counter teller_counter ?atm", "rope_barrier@c:0.55 ?rope_barrier@l:0.55 ?sofa@r:0.8", "?wall_clock ?bulletin_board"),
        ],
        ["Hotel:Lobby"] =
        [
            new("reception_desk ?potted_tree ?fireplace", "luggage_cart@r:0.6 sofa@l:0.7 ?coffee_table@l:0.95 ?rope_barrier@c:0.55", "key_board@reception_desk ?wall_clock ?picture"),
            new("?potted_tree reception_desk ?umbrella_stand ?coat_rack", "armchair@l:0.7 armchair@r:0.7 ?luggage_cart@c:0.85", "key_board@reception_desk ?picture"),
        ],
        ["PoliceStation:Lobby"] =
        [
            new("booking_counter ?waiting_chairs ?water_cooler", "?holding_bench@l:0.75", "wanted_board ?wall_clock"),
        ],
        ["Clinic:Lobby"] =
        [
            new("reception_desk ?coffee_station ?fish_tank ?magazine_rack", "?waiting_chairs@r:0.7 ?waiting_chairs@l:0.8 ?wheelchair@c:0.9", "?wall_clock ?bulletin_board"),
        ],
        ["Workshop"] =
        [
            new("workbench lathe ?drill_press ?parts_cabinet", "air_compressor@r:0.55 ?sawhorse@l:0.6 ?welding_cart@c:0.8", "tool_pegboard@workbench ?fire_extinguisher ?calendar"),
            new("workbench ?workbench drill_press ?paint_rack", "lumber_rack@c:0.5 sawhorse@r:0.8 ?tarp_pile@l:0.8", "?tool_pegboard ?calendar"),
        ],
        ["Garage"] =
        [
            new("workbench tire_rack ?parts_cabinet ?lockers", "car@c:0.5 ?toolbox@l:0.85 ?engine_hoist@r:0.7", "tool_pegboard@workbench ?calendar"),
            new("parts_cabinet ?workbench ?drill_press ?tire_rack", "car_lift@c:0.5 ?air_compressor@r:0.85 ?tire_stack@l:0.8", "?tool_pegboard ?fire_extinguisher"),
        ],
        ["Laundry"] =
        [
            new("washer washer dryer dryer ?detergent_machine ?water_heater", "laundry_bench@c:0.55 ?laundry_cart@r:0.75 ?folding_table@l:0.75", "?wall_clock ?calendar"),
            new("dryer dryer washer washer ?vending_machine", "folding_table@c:0.55 ?laundry_cart@l:0.8 ?laundry_hamper@r:0.8", "?calendar ?wall_clock"),
        ],
        ["Library"] =
        [
            new("library_shelf library_shelf ?card_catalog ?potted_tree", "reading_table@c:0.5+chairs ?globe@l:0.8 ?armchair@r:0.75", "?world_map ?wall_clock"),
            new("library_shelf ?periodical_rack library_shelf ?computer_desk", "study_carrel@l:0.5 study_carrel@c:0.5 ?study_carrel@r:0.5", "?bulletin_board ?wall_clock"),
        ],
        ["Bar"] =
        [
            new("?jukebox bar_counter ?keg_stack ?tv_stand", "stool@bar_counter-30:0.3 stool@bar_counter:0.3 stool@bar_counter+30:0.3 pool_table@r:0.75 ?round_table@l:0.7+chairs", "bottle_shelf@bar_counter ?dartboard@r ?menu_board@l"),
            new("?record_player bar_counter ?piano", "stool@bar_counter-30:0.3 stool@bar_counter+30:0.3 round_table@l:0.65+chairs ?round_table@c:0.85+chairs ?booth@r:0.55", "bottle_shelf@bar_counter ?wall_clock"),
        ],
        ["Hall"] =
        [
            new("?coat_rack ?umbrella_stand ?shoe_rack ?side_table ?radiator ?potted_tree", "?laundry_bench@c:0.7", "?wall_mirror ?picture ?fire_extinguisher ?wall_clock"),
            new("?radiator ?vending_machine ?water_cooler ?waiting_chairs", "", "?bulletin_board ?fire_extinguisher ?wall_clock"),
        ],
        ["School:Hall"] =
        [
            new("lockers lockers ?vending_machine ?water_cooler", "?lunch_table@c:0.65+chairs", "?bulletin_board ?fire_extinguisher"),
            new("lockers ?cubbies lockers ?coat_rack", "?laundry_bench@c:0.7", "?bulletin_board ?wall_clock"),
        ],
        ["Vault"] =
        [
            new("deposit_boxes ?safe desk", "cash_cart@c:0.5 ?office_chair@desk:0.2", ""),
            new("safe deposit_boxes ?filing_cabinet", "?cash_cart@l:0.6", ""),
        ],
    };

    private static readonly Dictionary<RoomType, string[]> wallPools = new()
    {
        [RoomType.Living] = ["picture", "picture", "wall_clock", "wall_mirror", "wall_shelf", "poster"],
        [RoomType.Kitchen] = ["wall_clock", "calendar", "wall_shelf", "picture"],
        [RoomType.Dining] = ["picture", "wall_mirror", "wall_clock"],
        [RoomType.Bedroom] = ["picture", "wall_mirror", "poster", "wall_shelf"],
        [RoomType.Bathroom] = ["wall_mirror", "towel_rack"],
        [RoomType.Office] = ["wall_clock", "calendar", "bulletin_board", "poster", "fire_extinguisher"],
        [RoomType.Shop] = ["poster", "wall_clock", "calendar", "menu_board"],
        [RoomType.Storage] = ["fire_extinguisher", "calendar", "fuse_box"],
        [RoomType.Workshop] = ["calendar", "fire_extinguisher", "fuse_box"],
        [RoomType.Garage] = ["calendar", "fire_extinguisher", "fuse_box"],
        [RoomType.Hall] = ["picture", "wall_mirror", "fire_extinguisher", "bulletin_board"],
        [RoomType.Lobby] = ["picture", "wall_clock", "bulletin_board", "wall_directory"],
        [RoomType.Medical] = ["wall_clock", "eye_chart", "fire_extinguisher"],
        [RoomType.Classroom] = ["wall_clock", "bulletin_board", "poster"],
        [RoomType.Library] = ["wall_clock", "world_map", "bulletin_board", "wall_shelf"],
        [RoomType.Bar] = ["poster", "wall_clock", "dartboard", "menu_board"],
        [RoomType.Cell] = ["wanted_board", "calendar", "wall_clock"],
        [RoomType.Laundry] = ["wall_clock", "calendar", "towel_rack"],
        [RoomType.Sanctuary] = ["hymn_board", "wall_clock"],
        [RoomType.Vault] = [],
    };

    private static readonly Dictionary<RoomType, string[]> fillers = new()
    {
        [RoomType.Living] = ["floor_lamp", "plant", "bin"],
        [RoomType.Kitchen] = ["trash_can", "stool"],
        [RoomType.Dining] = ["plant", "bin"],
        [RoomType.Bedroom] = ["laundry_hamper", "floor_lamp"],
        [RoomType.Bathroom] = ["laundry_hamper"],
        [RoomType.Office] = ["bin", "plant", "water_cooler", "office_chair"],
        [RoomType.Shop] = ["bin", "shopping_cart", "hand_truck"],
        [RoomType.Storage] = ["mop_bucket", "hand_truck", "tarp_pile"],
        [RoomType.Workshop] = ["tarp_pile", "toolbox", "bin"],
        [RoomType.Garage] = ["tire_stack", "toolbox", "bin"],
        [RoomType.Hall] = ["bin", "plant", "umbrella_stand"],
        [RoomType.Lobby] = ["plant", "bin", "umbrella_stand"],
        [RoomType.Medical] = ["bin", "wheelchair", "mop_bucket"],
        [RoomType.Classroom] = ["bin", "chair"],
        [RoomType.Library] = ["bin", "chair", "plant"],
        [RoomType.Bar] = ["bin", "stool"],
        [RoomType.Cell] = ["bin"],
        [RoomType.Laundry] = ["laundry_cart", "bin", "laundry_hamper"],
        [RoomType.Sanctuary] = ["candle_stand", "plant"],
        [RoomType.Vault] = [],
    };

    /// <summary>Returns the ids of every prop the room layouts refer to, so tests can check they exist.</summary>
    public static IEnumerable<string> LayoutIds()
    {
        List<string> ids = [];
        foreach (Recipe recipe in recipes.Values.SelectMany(r => r))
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

        ids.AddRange(wallPools.Values.SelectMany(v => v));
        ids.AddRange(fillers.Values.SelectMany(v => v));
        ids.AddRange(MoreLayoutIds());
        ids.AddRange(DistrictLayoutIds());
        return ids.Distinct();
    }

    private Recipe PickBaseRecipe(RoomType type)
    {
        if (PickDistrictRecipe(type) is { } district)
        {
            return district;
        }

        Recipe[] specific = RecipesFor($"{building.Type}:{type}");
        if (specific.Length > 0 && random.Chance(0.85f))
        {
            return random.Pick(specific);
        }

        Recipe[] general = RecipesFor(type.ToString());
        if (general.Length > 0)
        {
            return random.Pick(general);
        }

        return specific.Length > 0 ? random.Pick(specific) : new Recipe(string.Empty, string.Empty);
    }

    private void Furnish(ZoneInfo room, RoomSection section)
    {
        List<Rect2> reserved = Reserved(room);
        List<float> taken = room.Gates.Where(g => g.Side == GateSide.North).Select(g => g.Position)
            .Concat(room.Windows.Where(w => w.Side == GateSide.North).Select(w => w.Position))
            .Concat(room.Doorways.Where(d => !d.Horizontal).Select(d => d.X)).ToList();
        Plan plan = new()
        {
            Room = room,
            Section = section,
            Used = [.. reserved],
            Taken = taken,
            BackBase = section.Row == 0 ? ZoneInfo.FloorTop : section.Y0 + 6f,
            Mirror = random.Chance(0.5f),
        };
        if (section.Type == RoomType.Manor)
        {
            return;
        }

        Recipe recipe = PickRecipe(section.Type);
        RunBack(plan, WithBackExtras(section.Type, recipe.Back, plan.WidthBonus), reserved);
        foreach (string token in recipe.Floor.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            FloorToken(plan, token);
        }

        if (section.Row == 0)
        {
            foreach (string token in recipe.Wall.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                WallToken(plan, token);
            }

            ExtraWalls(plan);
        }

        HeavyFloor(plan);
        DistrictDress(plan);
        Scatter(plan);
        Clutter(plan);
        Rug(plan);
        Decals(plan);
        VarietyDress(plan);
        FourthDress(plan);
        SixthDress(plan);
        EleventhDress(plan);
        FifteenthDress(plan);
    }

    private float AnchorX(Plan p, string anchor)
    {
        float dx = 0f;
        string name = anchor;
        int sign = Math.Max(anchor.LastIndexOf('+'), anchor.LastIndexOf('-'));
        if (sign > 0)
        {
            dx = float.Parse(anchor[sign..], System.Globalization.CultureInfo.InvariantCulture);
            name = anchor[..sign];
        }

        float width = p.Section.Width;
        float x = name switch
        {
            "c" => p.Section.X0 + (width * 0.5f),
            "l" => p.Mirror ? p.Section.X0 + (width * 0.78f) : p.Section.X0 + (width * 0.22f),
            "r" => p.Mirror ? p.Section.X0 + (width * 0.22f) : p.Section.X0 + (width * 0.78f),
            "x" => random.Range(p.Section.X0 + (width * 0.2f), p.Section.X0 + (width * 0.8f)),
            _ => p.Anchors.TryGetValue(name, out float found) ? found : random.Range(p.Section.X0 + (width * 0.25f), p.Section.X0 + (width * 0.75f)),
        };
        return x + dx;
    }

    private void RunBack(Plan p, string spec, List<Rect2> reserved)
    {
        List<PropDef> defs = [];
        foreach (string token in spec.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            bool optional = token.StartsWith('?');
            string id = token.TrimStart('?');
            if (optional && !random.Chance(0.6f))
            {
                continue;
            }

            if (PropCatalog.TryGet(id, out PropDef? def))
            {
                defs.Add(def);
            }
        }

        float available = p.Section.Width - 28f;
        while (defs.Count > 1 && defs.Sum(d => d.Width) + ((defs.Count - 1) * 6f) > available)
        {
            defs.RemoveAt(defs.Count - 1);
        }

        if (p.Mirror)
        {
            defs.Reverse();
        }

        float free = Math.Max(0f, available - defs.Sum(d => d.Width));
        float gap = defs.Count > 1 ? random.Range(0.35f, 1f) * free / (defs.Count + 1) : 0f;
        float cursor = p.Section.X0 + 14f + (free > 0f ? random.Range(0f, Math.Max(0f, free - (gap * (defs.Count - 1))) * 0.8f) : 0f);
        float limit = p.Section.X1 - 14f;
        Dictionary<string, int> seen = [];
        foreach (PropDef def in defs)
        {
            bool placed = false;
            for (int attempt = 0; attempt < 8 && !placed; attempt++)
            {
                float left = cursor;
                if (left + def.Width > limit)
                {
                    break;
                }

                Rect2 rect = new(left, p.BackBase, def.Width, def.FootDepth + 4);
                Rect2? hit = reserved.Where(r => r.Intersects(rect)).Cast<Rect2?>().FirstOrDefault();
                if (hit != null)
                {
                    cursor = hit.Value.End.X + 2;
                    continue;
                }

                float cx = left + (def.Width / 2f);
                PlaceBack(p.Room, def, cx, p.Used, p.BackBase);
                int count = seen.GetValueOrDefault(def.Id) + 1;
                seen[def.Id] = count;
                p.Anchors.TryAdd(count == 1 ? def.Id : $"{def.Id}{count}", cx);
                cursor = left + def.Width + gap;
                placed = true;
            }
        }
    }

    private void FloorToken(Plan p, string token)
    {
        string t = token;
        if (t.StartsWith('?'))
        {
            if (!random.Chance(0.6f))
            {
                return;
            }

            t = t[1..];
        }

        if (t.StartsWith("pews:", StringComparison.Ordinal))
        {
            Pews(p, int.Parse(t[5..], System.Globalization.CultureInfo.InvariantCulture));
            return;
        }

        if (t.StartsWith("grid:", StringComparison.Ordinal))
        {
            string[] parts = t.Split(':');
            Grid(p, PropCatalog.Get(parts[1]), int.Parse(parts[2], System.Globalization.CultureInfo.InvariantCulture), int.Parse(parts[3], System.Globalization.CultureInfo.InvariantCulture));
            return;
        }

        bool chairs = t.EndsWith("+chairs", StringComparison.Ordinal);
        if (chairs)
        {
            t = t[..^7];
        }

        int colon = t.LastIndexOf(':');
        float depth = float.Parse(t[(colon + 1)..], System.Globalization.CultureInfo.InvariantCulture);
        string head = t[..colon];
        int at = head.IndexOf('@', StringComparison.Ordinal);
        string id = at < 0 ? head : head[..at];
        string anchor = at < 0 ? "x" : head[(at + 1)..];
        if (PropCatalog.TryGet(id, out PropDef? def))
        {
            PlaceFloorAt(p, def, AnchorX(p, anchor), depth, chairs);
        }
    }

    private static readonly float useClearance = 8f;

    private bool PlaceFloorAt(Plan p, PropDef def, float cx, float depth, bool chairs, float clearance = 6f)
    {
        float lowY = p.LowY;
        float footBase = lowY + (Math.Clamp(depth, 0f, 1f) * Math.Max(1f, p.HighY - lowY));
        float minX = p.Section.X0 + 46f + (def.Width / 2f);
        float maxX = p.Section.X1 - 46f - (def.Width / 2f);
        (float Dx, float Dy)[] offsets = [(0, 0), (-14, 0), (14, 0), (0, -10), (0, 10), (-28, 0), (28, 0), (-14, 10), (14, 10), (-14, -10), (14, -10), (0, 22), (-42, 0), (42, 0), (0, -22)];
        foreach ((float dx, float dy) in offsets)
        {
            float x = Math.Clamp(cx + dx, minX, Math.Max(minX, maxX));
            float footY = Math.Clamp(footBase + dy, lowY, Math.Max(lowY, p.HighY));
            Rect2 rect = Colliders.Of(def, x, footY);
            Rect2 grown = rect.Grow(def.Blocks ? clearance : 1);
            if (p.Used.Any(u => u.Intersects(grown)) || p.Room.Blockers.Any(b => b.Intersects(grown)) || CoversUsePoint(p.Room, def, rect, x, footY))
            {
                continue;
            }

            if (chairs && !SeatsFit(p, def, x, footY))
            {
                continue;
            }

            AddProp(p.Room, def, x, footY, random.Chance(0.5f));
            if (def.Blocks)
            {
                p.Room.Blockers.Add(rect);
                p.Used.Add(rect);
            }

            if (chairs)
            {
                PropDef chair = PropCatalog.Get("chair");
                foreach (float seat in new[] { x - (def.Width / 2f) - 8, x + (def.Width / 2f) + 8 })
                {
                    Rect2 seatRect = Colliders.Of(chair, seat, footY + 4);
                    if (p.Used.Any(u => u != rect && u.Intersects(seatRect)) || p.Room.Blockers.Any(b => b != rect && b.Intersects(seatRect)))
                    {
                        continue;
                    }

                    AddProp(p.Room, chair, seat, footY + 4, seat > x);
                    p.Room.Blockers.Add(seatRect);
                    p.Used.Add(seatRect);
                }
            }

            p.Anchors.TryAdd(def.Id, x);
            return true;
        }

        return false;
    }

    /// <summary>Returns whether a blocker would cover the place a searchable piece is used from, or the piece's own use point would land in a blocker, so nothing ever walls a container off.</summary>
    private static bool CoversUsePoint(ZoneInfo room, PropDef def, Rect2 rect, float x, float footY)
    {
        if (def.Container != ContainerKind.None && room.Blockers.Any(b => b.Grow(useClearance).HasPoint(new Vector2(x, footY + 12f))))
        {
            return true;
        }

        return def.Blocks && room.Props.Any(q => q.Def.Container != ContainerKind.None && rect.Grow(useClearance).HasPoint(q.UsePoint));
    }

    private static bool SeatsFit(Plan p, PropDef table, float x, float footY)
        => x - (table.Width / 2f) - 20f > p.Section.X0 + 16f && x + (table.Width / 2f) + 20f < p.Section.X1 - 16f && footY + 6f < p.Section.Y1 - 6f;

    private void Grid(Plan p, PropDef def, int maxColumns, int rowCount)
    {
        float pitch = def.Width + 14f;
        int columns = Math.Clamp((int)((p.Section.Width - 90f) / pitch), 1, maxColumns);
        float start = p.Section.X0 + ((p.Section.Width - (columns * pitch) + 14f) / 2f) + (def.Width / 2f);
        rowCount += p.Section.Depth > 260f ? 1 : 0;
        for (int row = 0; row < rowCount; row++)
        {
            float depth = rowCount == 1 ? 0.45f : 0.2f + (row * 0.6f / (rowCount - 1));
            for (int column = 0; column < columns; column++)
            {
                if (random.Chance(0.08f))
                {
                    continue;
                }

                PlaceFloorAt(p, def, start + (column * pitch), depth, false);
            }
        }
    }

    private void Pews(Plan p, int rowCount)
    {
        PropDef pew = PropCatalog.Get("pew");
        float aisle = 22f;
        float half = (p.Section.Width - 90f) / 2f - aisle;
        int perSide = Math.Clamp((int)(half / (pew.Width + 6f)), 1, 3);
        rowCount += p.Section.Depth > 260f ? 1 : 0;
        for (int row = 0; row < rowCount; row++)
        {
            float depth = 0.3f + (row * 0.6f / Math.Max(1, rowCount - 1));
            for (int side = -1; side <= 1; side += 2)
            {
                for (int i = 0; i < perSide; i++)
                {
                    float x = p.Section.X0 + (p.Section.Width / 2f) + (side * (aisle + (pew.Width / 2f) + (i * (pew.Width + 6f))));
                    PlaceFloorAt(p, pew, x, depth, false);
                }
            }
        }
    }

    private void WallToken(Plan p, string token)
    {
        string t = token;
        if (t.StartsWith('?'))
        {
            if (!random.Chance(0.6f))
            {
                return;
            }

            t = t[1..];
        }

        int at = t.IndexOf('@', StringComparison.Ordinal);
        string id = at < 0 ? t : t[..at];
        if (!PropCatalog.TryGet(id, out PropDef? def))
        {
            return;
        }

        float preferred = at < 0 ? AnchorX(p, "x") : AnchorX(p, t[(at + 1)..]);
        PlaceWallAt(p, def, preferred);
    }

    private bool PlaceWallAt(Plan p, PropDef def, float preferred)
    {
        float low = p.Section.X0 + 38f + (def.Width / 2f);
        float high = Math.Max(low + 1f, p.Section.X1 - 38f - (def.Width / 2f));
        for (int attempt = 0; attempt < 12; attempt++)
        {
            float x = attempt == 0 ? Math.Clamp(preferred, low, high) : random.Range(low, high);
            if (p.Taken.Any(t => Math.Abs(t - x) < (def.Width / 2f) + 30f))
            {
                continue;
            }

            p.Taken.Add(x);
            AddProp(p.Room, def, x, ZoneInfo.FloorTop, false);
            return true;
        }

        return false;
    }

    private void ExtraWalls(Plan p)
    {
        wallPools.TryGetValue(p.Section.Type, out string[]? basic);
        wallExtras.TryGetValue(p.Section.Type, out string[]? more);
        string[] pool = [.. basic ?? [], .. more ?? []];
        if (pool.Length == 0)
        {
            return;
        }

        int count = random.Int(2, 6) + p.WidthBonus;
        for (int i = 0; i < count; i++)
        {
            string id = random.Pick(pool);
            if (PropCatalog.TryGet(id, out PropDef? def))
            {
                PlaceWallAt(p, def, AnchorX(p, "x"));
            }
        }
    }

    private void Scatter(Plan p)
    {
        if (!fillers.TryGetValue(p.Section.Type, out string[]? pool) || pool.Length == 0)
        {
            return;
        }

        int count = random.Int(1, 4) + (p.Bonus / 2);
        for (int i = 0; i < count; i++)
        {
            if (PropCatalog.TryGet(random.Pick(pool), out PropDef? def))
            {
                bool edge = random.Chance(0.6f);
                float x = edge ? (random.Chance(0.5f) ? p.Section.X0 + 40f : p.Section.X1 - 40f) : AnchorX(p, "x");
                if (def.Placement == PropPlacement.Back)
                {
                    PlaceFloorAt(p, def, x, random.Range(0f, 0.2f), false);
                }
                else
                {
                    PlaceFloorAt(p, def, x, random.Range(0.1f, 0.95f), false);
                }
            }
        }
    }

    private void Rug(Plan p)
    {
        if (!random.Chance(0.65f))
        {
            return;
        }

        PropDef[] flats = PropCatalog.All.Where(d => d.Placement == PropPlacement.Flat && rugIds.Contains(d.Id) && d.Rooms.Contains(p.Section.Type)).OrderBy(d => d.Id, StringComparer.Ordinal).ToArray();
        if (flats.Length == 0)
        {
            return;
        }

        PropDef flat = random.Pick(flats);
        float x = Math.Clamp(AnchorX(p, "x"), p.Section.X0 + 30f + (flat.Width / 2f), Math.Max(p.Section.X0 + 31f + (flat.Width / 2f), p.Section.X1 - 30f - (flat.Width / 2f)));
        AddProp(p.Room, flat, x, p.LowY + random.Range(8f, 30f), false);
    }

    /// <summary>Marks a few of the furniture that could hold something as searchable; everything else is scenery. Every searchable gives something.</summary>
    private void ChooseSearchables()
    {
        int total = 0;
        foreach (ZoneInfo floor in floorZones)
        {
            List<RoomSection> sections = floor.Sections.ToList();
            random.Shuffle(sections);
            int target = Math.Clamp((int)MathF.Round(sections.Count * 0.25f) + random.Int(0, 2), 1, 4);
            int made = 0;
            foreach (RoomSection section in sections)
            {
                if (made >= target)
                {
                    break;
                }

                if (MakeSearchable(floor, section))
                {
                    made++;
                    total++;
                }
            }
        }

        for (int guard = 0; guard < 30 && total < 3; guard++)
        {
            ZoneInfo floor = random.Pick(floorZones);
            if (MakeSearchable(floor, random.Pick(floor.Sections)))
            {
                total++;
            }
        }

        for (int guard = 0; guard < 12 && total < 3; guard++)
        {
            // Not enough furniture that can be searched: add a piece that suits one of the rooms.
            ZoneInfo floor = random.Pick(floorZones);
            RoomSection section = random.Pick(floor.Sections);
            PropDef[] suitable = PropCatalog.All.Where(d => d.Container != ContainerKind.None && d.Rooms.Contains(section.Type) && d.Placement == PropPlacement.Floor && !d.Id.StartsWith("manor_", StringComparison.Ordinal) && !PropCatalog.IsDistrict(d.Id)).ToArray();
            PropDef def = suitable.Length > 0 ? random.Pick(suitable) : PropCatalog.Get("bed_chest");
            Plan extra = new() { Room = floor, Section = section, Used = [.. Reserved(floor)], Taken = [], BackBase = section.Row == 0 ? ZoneInfo.FloorTop : section.Y0 + 6f, Mirror = false };
            if (PlaceFloorAt(extra, def, AnchorX(extra, "x"), random.Range(0.1f, 0.9f), false) && MakeSearchable(floor, section))
            {
                total++;
            }
        }
    }

    private bool MakeSearchable(ZoneInfo floor, RoomSection section)
    {
        List<PlacedProp> candidates = floor.Props
            .Where(p => p.Def.Container != ContainerKind.None && p.ContainerId < 0 && p.X >= section.X0 && p.X < section.X1 && p.FootY >= section.Y0 && p.FootY <= section.Y1 + 2f)
            .ToList();
        if (candidates.Count == 0)
        {
            return false;
        }

        PlacedProp chosen = random.Pick(candidates);
        int containerId = floor.Containers.Count;
        floor.Containers.Add(new ContainerInfo { Id = containerId, PropIndex = chosen.Index, Kind = chosen.Def.Container, Name = chosen.Def.Name, UsePoint = chosen.UsePoint });
        floor.Props[chosen.Index] = chosen with { ContainerId = containerId };
        return true;
    }
}
