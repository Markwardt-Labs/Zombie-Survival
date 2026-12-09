namespace Markwardt.ZombieSurvival;

/// <summary>Where in the room a home piece goes, as a hint for the fitter.</summary>
public enum HomeSpot
{
    /// <summary>Standing against the back wall of the room of the keeper.</summary>
    Back,

    /// <summary>Against the back wall at one end of the room, as far from the middle as it fits.</summary>
    Corner,

    /// <summary>Hanging on the back wall at any free place.</summary>
    Wall,

    /// <summary>Hanging on the wall over a window of the front room, as boards or shutters.</summary>
    Window,

    /// <summary>Standing on the floor near the keeper, behind the lane people walk.</summary>
    Floor,

    /// <summary>Lying flat on the floor near the keeper.</summary>
    Flat,

    /// <summary>Standing on the floor beside the inside of the front door, clear of the way in.</summary>
    Door,

    /// <summary>Hanging on the wall beside the front door.</summary>
    DoorSide,
}

/// <summary>One piece of a survivor's home or work station.</summary>
/// <param name="Id">The id in <see cref="PropCatalog"/>.</param>
/// <param name="Spot">Where it goes.</param>
public sealed record HomeProp(string Id, HomeSpot Spot);

/// <summary>What a survivor keeps in the home of each special location: a work station that matches the trade, a place to sleep, cook and keep their things, and the boards, bells and sandbags that make the front a stronghold. Data only: <see cref="PlaceHomeFitter"/> finds the spots. Every list is its own, so no two neighbours look alike.</summary>
public static class PlaceHomes
{
    /// <summary>The ids of the pieces made for homes. They are listed for no room, so the ordinary furnishing never picks them up.</summary>
    public static readonly string[] NewIds = ["seed_trays", "water_barrel", "wash_stand", "plank_barricade", "sandbag_wall", "clothes_line", "door_bell", "cross_flag", "home_mark", "field_radio", "hive_boxes", "rifle_pegs"];

    private static readonly Dictionary<string, string> work = new()
    {
        ["kitchen"] = "stove>Back copper_pot_rail>Wall preserves_shelf>Back kitchen_table>Floor",
        ["seeds"] = "seed_trays>Floor flower_buckets>Floor tool_board>Wall produce_crates>Floor",
        ["round"] = "bottle_wall>Wall keg_stack>Back round_table>Floor beer_taps>Back",
        ["arms"] = "workbench>Back rifle_pegs>Wall boxes>Floor dartboard>Wall",
        ["clinic"] = "exam_table>Floor med_cabinet>Back sterilizer>Back iv_stand>Floor",
        ["seams"] = "sewing_table>Floor dress_form>Floor thread_wall>Wall wall_mirror>Wall",
        ["reading"] = "library_shelf>Back reading_table>Back book_pile>Floor candle_stand_hall>Floor",
        ["sparks"] = "radio_rack>Back antenna_mast>Floor field_radio>Floor wall_map>Wall",
        ["charts"] = "drafting_table>Floor world_map>Wall atlas_stand>Floor reading_table>Back",
        ["backroom"] = "heavy_desk>Back safe>Back filing_cabinet>Back pin_board>Wall",
        ["surplus"] = "weapon_rack>Back footlocker>Floor ammo_crates>Floor tarp_pile>Floor",
        ["chandlery"] = "net_hanging>Wall life_ring_rack>Wall rack_shelving>Back tarp_pile>Floor",
        ["locksmith"] = "key_cutting_bench>Back room_key_rack>Wall toolbox>Floor parts_cabinet>Back",
        ["lamps"] = "pendant_lamps>Wall candle_stand_hall>Floor oil_drum>Floor wall_sconce>Wall",
        ["fletcher"] = "workbench_empty>Back lumber_rack>Floor sawhorse>Floor tool_pegboard>Wall",
        ["bitterleaf"] = "herb_bundles>Wall wall_jars>Wall lab_bench>Back preserves_shelf>Back",
        ["cutlery"] = "workbench>Back tool_board>Wall welding_cart>Floor parts_cabinet>Back",
        ["teahouse"] = "coffee_urn>Back round_table>Floor dish_rack>Floor spice_rack>Wall",
        ["netloft"] = "net_hanging>Wall barrels>Floor crate_stack>Floor life_ring_rack>Wall",
        ["paws"] = "dog_bed>Floor clinic_table>Floor med_cabinet>Back first_aid_box>Wall",
        ["post"] = "gun_rack>Back wanted_board>Wall heavy_desk>Back evidence_shelf>Wall",
        ["hall"] = "mat_stack>Floor weight_rack>Back punching_bag>Floor scoreboard>Wall",
        ["salvage"] = "tool_chest>Back engine_hoist>Floor tire_stack>Floor pegboard>Wall",
        ["ferry"] = "life_ring_rack>Wall net_hanging>Wall crate_stack>Floor cask_rack>Floor",
        ["sanctuary"] = "altar>Back pew>Floor crucifix>Wall votive_stand>Floor",
        ["hollow"] = "bookcase>Back candle_stand>Floor herb_bundles>Wall round_table>Floor",
        ["weaver"] = "tailor_table>Back fabric_bolts>Back folding_table>Floor clothes_line>Wall",
        ["smokehouse"] = "carcass_rail>Back meat_hooks>Wall butcher_block>Floor barrels>Floor",
        ["cidery"] = "cask_rack>Floor wine_barrels>Floor bottle_wall>Wall produce_crates>Floor",
        ["apothecary"] = "pharmacy_shelf>Back wall_jars>Wall steel_prep_table>Floor medical_scale>Floor",
        ["armorer"] = "stamping_press>Back welding_cart>Floor tool_board>Wall drum_stack>Floor",
        ["farrier"] = "workbench>Back sawhorse>Floor oil_drum>Floor tool_pegboard>Wall",
        ["greengrocer"] = "produce_stand>Floor flower_buckets>Floor hanging_plant>Wall wall_shelf>Wall",
        ["butcher"] = "butcher_block>Floor meat_slicer>Back meat_hooks>Wall deep_freezer>Floor",
        ["outfitter"] = "rack_shelving>Back tarp_pile>Floor duffel_bag>Floor wall_map>Wall",
        ["healer"] = "herb_bundles>Wall kitchen_table>Floor preserves_shelf>Back wicker_hamper>Floor",
        ["cookhouse"] = "kitchen_line>Back steel_prep_table>Floor pot_rack>Wall dish_rack>Floor",
        ["rider"] = "tire_rack>Back tire_changer>Floor gas_can>Floor pegboard>Wall",
        ["apiary"] = "hive_boxes>Floor wall_jars>Wall kitchen_table>Floor hanging_plant>Wall",
        ["cobbler"] = "shoe_wall>Back workbench_empty>Back shoe_rack>Back wall_hooks>Wall",
        ["mill"] = "barrels>Floor pallet_stack>Floor rack_shelving>Back hand_truck>Floor",
        ["tinsmith"] = "workbench>Back drum_stack>Floor tool_pegboard>Wall toolbox>Floor",
    };

    private static readonly Dictionary<string, string> kits = new()
    {
        ["cot"] = "cot>Corner camp_stove>Floor lantern>Floor wall_photos>Wall water_barrel>Floor",
        ["bedroll"] = "bedroll>Flat camp_stove>Floor floor_lamp>Corner wall_clock>Wall water_jugs>Floor",
        ["bunk"] = "folding_cot>Corner side_table>Corner lantern>Floor picture>Wall wash_stand>Floor",
        ["mat"] = "bedroll>Flat attic_trunk>Corner lantern>Floor kids_drawings>Wall water_barrel>Floor",
        ["nest"] = "cot>Corner nightstand>Corner reading_lamp>Floor wall_photos>Wall wash_stand>Floor",
    };

    private static readonly Dictionary<string, string> entrances = new()
    {
        ["planks"] = "door_bell>DoorSide plank_barricade>Door barricaded_window>Window barricaded_window>Window",
        ["sandbags"] = "door_bell>DoorSide sandbag_wall>Door rifle_pegs>DoorSide barricaded_window>Window",
        ["mark"] = "home_mark>DoorSide sandbag_wall>Door barricaded_window>Window barricaded_window>Window",
        ["cross"] = "cross_flag>DoorSide plank_barricade>Door barricaded_window>Window barricaded_window>Window",
    };

    // Which kit and which entrance each place has, so neighbours differ.
    private static readonly Dictionary<string, (string Kit, string Entrance)> styles = new()
    {
        ["kitchen"] = ("cot", "sandbags"),
        ["seeds"] = ("mat", "planks"),
        ["round"] = ("bunk", "sandbags"),
        ["arms"] = ("cot", "planks"),
        ["clinic"] = ("nest", "cross"),
        ["seams"] = ("bedroll", "mark"),
        ["reading"] = ("nest", "mark"),
        ["sparks"] = ("cot", "planks"),
        ["charts"] = ("bunk", "mark"),
        ["backroom"] = ("bedroll", "sandbags"),
        ["surplus"] = ("mat", "sandbags"),
        ["chandlery"] = ("bunk", "planks"),
        ["locksmith"] = ("bedroll", "mark"),
        ["lamps"] = ("mat", "planks"),
        ["fletcher"] = ("mat", "sandbags"),
        ["bitterleaf"] = ("nest", "cross"),
        ["cutlery"] = ("cot", "sandbags"),
        ["teahouse"] = ("nest", "planks"),
        ["netloft"] = ("bunk", "sandbags"),
        ["paws"] = ("mat", "cross"),
        ["post"] = ("cot", "sandbags"),
        ["hall"] = ("bedroll", "sandbags"),
        ["salvage"] = ("cot", "planks"),
        ["ferry"] = ("bunk", "planks"),
        ["sanctuary"] = ("bedroll", "mark"),
        ["hollow"] = ("nest", "mark"),
        ["weaver"] = ("mat", "planks"),
        ["smokehouse"] = ("bunk", "sandbags"),
        ["cidery"] = ("bedroll", "planks"),
        ["apothecary"] = ("nest", "cross"),
        ["armorer"] = ("cot", "planks"),
        ["farrier"] = ("bedroll", "sandbags"),
        ["greengrocer"] = ("mat", "mark"),
        ["butcher"] = ("bunk", "planks"),
        ["outfitter"] = ("bedroll", "sandbags"),
        ["healer"] = ("nest", "cross"),
        ["cookhouse"] = ("cot", "mark"),
        ["rider"] = ("bunk", "sandbags"),
        ["apiary"] = ("mat", "mark"),
        ["cobbler"] = ("nest", "planks"),
        ["mill"] = ("mat", "sandbags"),
        ["tinsmith"] = ("bunk", "planks"),
    };

    /// <summary>Gets the keys of the places that have a home.</summary>
    public static IEnumerable<string> Keys => styles.Keys;

    /// <summary>Returns every piece of the home of a place, work station first, then the bed, the stove and the keepsakes, then the front door: between eight and fourteen pieces. A place without a home has none.</summary>
    public static IReadOnlyList<HomeProp> Of(string key)
        => styles.TryGetValue(key, out (string Kit, string Entrance) style) ? [.. Parse(work[key]), .. Parse(kits[style.Kit]), .. Parse(entrances[style.Entrance])] : [];

    /// <summary>Returns the pieces of the work station of a place.</summary>
    public static IReadOnlyList<HomeProp> WorkOf(string key)
        => work.TryGetValue(key, out string? text) ? Parse(text) : [];

    /// <summary>Returns the name of the entrance a place has: planks, sandbags, a mark or a cross.</summary>
    public static string EntranceOf(string key)
        => styles.TryGetValue(key, out (string Kit, string Entrance) style) ? style.Entrance : string.Empty;

    private static List<HomeProp> Parse(string text)
        => [.. text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(token => token.Split('>')).Select(parts => new HomeProp(parts[0], Enum.Parse<HomeSpot>(parts[1])))];
}
