namespace Markwardt.ZombieSurvival;

public sealed partial class InteriorGenerator
{
    /// <summary>
    /// The seventh round room layouts (code name eighth), in the same three string format: one set for each new facade style, keyed by the style name, and some for the thinnest rooms of the ordinary kinds (bathrooms, hall closets, cellars), keyed by kind.
    /// <see cref="PickEighth"/> may swap the layout chosen so far for one of these from a stream of its own, so nothing drawn earlier moves.
    /// </summary>
    private static readonly Dictionary<string, Recipe[]> eighthRecipes = new()
    {
        ["HardwareStore:Shop"] =
        [
            new("hardware_shelf nail_bins key_cutting_bench counter register", "lumber_rack@c:0.5 ?paint_cans@r:0.8 ?hand_truck@l:0.88", "?tool_pegboard ?fluorescent_strip ?wall_clock"),
            new("nail_bins nail_bins hardware_shelf ?register", "pallet_stack@l:0.55 ?paint_rack@c:0.85", "?fluorescent_strip ?poster"),
        ],
        ["ThriftShop:Shop"] =
        [
            new("hat_display shelf_goods counter register", "round_clothes_rack@l:0.45 round_clothes_rack@r:0.45 ?mannequin@c:0.8", "?poster ?wall_mirror ?wall_clock"),
        ],
        ["BarberShop:Shop"] =
        [
            new("?counter ?plant ?magazine_rack", "barber_chair@l:0.45 barber_chair@c:0.45 ?stool@r:0.8", "barber_mirror_wall@c ?poster ?wall_clock"),
        ],
        ["Florist:Shop"] =
        [
            new("flower_cooler counter register ?plant", "flower_buckets@c:0.55 ?flower_buckets@l:0.8 ?potted_tree@r:0.85", "?poster ?wall_clock"),
        ],
        ["Butcher:Shop"] =
        [
            new("meat_slicer display_fridge counter register", "?butcher_block@c:0.55 ?hand_truck@r:0.85", "?menu_board ?wall_clock"),
        ],
        ["Butcher:Kitchen"] =
        [
            new("carcass_rail meat_slicer ?fridge", "butcher_block@c:0.55 ?steel_prep_table@r:0.8", "?fluorescent_strip ?wall_clock"),
        ],
        ["Tavern:Bar"] =
        [
            new("bar_counter ?beer_taps ?jukebox", "stool@bar_counter-30:0.3 stool@bar_counter+30:0.3 cask_rack@r:0.7 ?pool_table@c:0.45 ?round_table@l:0.7+chairs", "bottle_shelf@bar_counter chalk_board_wall@r ?dartboard@l"),
            new("bar_counter ?wine_rack ?piano", "stool@bar_counter:0.3 booth@l:0.6 ?cask_rack@r:0.75", "bottle_wall@bar_counter ?chalk_board_wall ?wall_clock"),
        ],
        ["InternetCafe:Shop"] =
        [
            new("pc_row counter ?vending_machine", "round_table@c:0.6+chairs ?sofa@r:0.85", "?neon_sign ?poster ?wall_clock"),
        ],
        ["InternetCafe:Office"] =
        [
            new("pc_row router_shelf ?printer", "office_chair@pc_row:0.12 ?chair@r:0.7", "?wall_clock ?fluorescent_strip"),
        ],
        ["FuneralHome:Sanctuary"] =
        [
            new("?bookcase ?potted_tree", "lectern@l:0.2 casket_stand@c:0.55 ?wreath_stand@l:0.8 ?wreath_stand@r:0.8 ?candle_stand_hall@c:0.9", "?wall_sconce ?crucifix"),
        ],
        ["FuneralHome:Lobby"] =
        [
            new("desk coat_closet ?plant", "guest_book_stand@c:0.5 ?sofa@l:0.8 ?wreath_stand@r:0.85", "?wall_clock ?picture"),
        ],
        ["FuneralHome:Medical"] =
        [
            new("?fridge", "steel_prep_table@l:0.2 embalming_table@c:0.55 ?mop_bucket@r:0.85", "?wall_clock ?fluorescent_strip"),
        ],
        ["Gym:Hall"] =
        [
            new("weight_rack ?water_cooler ?coat_closet", "treadmill@l:0.45 treadmill@c:0.45 ?punching_bag@r:0.8", "?wall_mirror ?poster ?alarm_panel"),
            new("weight_rack weight_rack ?water_cooler", "punching_bag@l:0.5 ?locker_bench@c:0.6 ?mat_stack@r:0.85", "?scoreboard ?wall_mirror"),
        ],
        ["ChurchHall:Hall"] =
        [
            new("coffee_urn ?coat_closet ?bookcase", "potluck_table@c:0.5 ?stacking_chairs@l:0.8 ?candle_stand_hall@r:0.85", "?wall_banner ?pin_board ?exit_sign"),
        ],
        ["AutoRepair:Garage"] =
        [
            new("parts_wall workbench ?tool_chest", "car_jack_lift@c:0.5 ?tire_changer@r:0.8 ?oil_drum@l:0.88", "tool_pegboard@workbench ?fire_extinguisher"),
        ],
        ["AutoRepair:Workshop"] =
        [
            new("parts_wall workbench ?lockers", "tire_changer@c:0.55 ?toolbox@r:0.8", "?fire_extinguisher ?calendar"),
        ],
        ["Tailor:Shop"] =
        [
            new("tailor_table fabric_bolts ?register", "mannequin@c:0.55 ?mannequin@r:0.5 ?folding_screen@l:0.85", "thread_wall@c ?wall_mirror ?poster"),
        ],
        ["Tailor:Workshop"] =
        [
            new("tailor_table fabric_bolts", "?sewing_table@l:0.3 ?dress_form@c:0.55 ?stool@r:0.8", "thread_wall@c ?wall_clock"),
        ],
        ["House:Bathroom"] =
        [
            new("clawfoot_tub toilet bath_sink", "?bath_scale@c:0.5 ?bath_mat@clawfoot_tub:0.2", "bathroom_mirror_wall@bath_sink ?towel_rack"),
        ],
        ["Apartments:Bathroom"] =
        [
            new("shower_stall toilet bath_sink", "?bath_scale@c:0.55 ?laundry_hamper@l:0.85", "bathroom_mirror_wall@bath_sink ?towel_rack"),
        ],
        ["Hotel:Bathroom"] =
        [
            new("clawfoot_tub toilet bath_sink", "?bath_scale@c:0.5 ?bath_mat@clawfoot_tub:0.2 ?laundry_hamper@r:0.9", "bathroom_mirror_wall@bath_sink ?towel_rack"),
        ],
        ["House:Hall"] =
        [
            new("coat_closet ?bookcase ?umbrella_stand", "", "?picture ?wall_clock ?stair_notice"),
        ],
        ["Apartments:Hall"] =
        [
            new("broom_closet coat_closet ?radiator", "", "stair_notice@c ?wall_clock ?exit_sign"),
        ],
        ["Tenement:Hall"] =
        [
            new("coat_closet broom_closet ?radiator", "", "stair_notice@c ?exit_sign"),
        ],
        ["House:Storage"] =
        [
            new("rack_shelving ?water_heater broom_closet", "wine_barrels@c:0.55 ?sump_pump@l:0.8", "?breaker_panel ?wall_vent"),
        ],
        ["Cottage:Storage"] =
        [
            new("rack_shelving ?broom_closet ?water_heater", "wine_barrels@c:0.55 ?sump_pump@r:0.8", "?breaker_panel ?wall_vent"),
        ],
    };

    private int eighthCalls;

    /// <summary>Returns the keys of the seventh round layouts with the number of layouts under each.</summary>
    public static IEnumerable<(string Key, int Count)> EighthRecipeKeys()
        => eighthRecipes.Select(p => (p.Key, p.Value.Length));

    /// <summary>Returns every prop id the seventh round layouts refer to, with the slot it stands in ('b' back, 'f' floor, 'w' wall), so tests can check they exist and fit their place.</summary>
    public static IEnumerable<(string Id, char Slot)> EighthLayoutTokens()
    {
        foreach (Recipe recipe in eighthRecipes.Values.SelectMany(r => r))
        {
            foreach ((string text, char slot) in new[] { (recipe.Back, 'b'), (recipe.Floor, 'f'), (recipe.Wall, 'w') })
            {
                foreach (string token in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                {
                    yield return (token.TrimStart('?').Split('@', ':', '+')[0], slot);
                }
            }
        }
    }

    // Swaps the layout chosen so far for a seventh round one now and then, from a stream of its own (the style first, then the kind); district furniture stays out of the suburbs and midtown as before.
    private Recipe PickEighth(RoomType type, Recipe chosen)
    {
        SeededRandom own = SeededRandom.From(building.Seed, 22, (int)type, eighthCalls++);
        FacadeStyle style = FacadeStyles.Of(building.Type, building.Seed, building.District);
        Recipe[] options = [.. eighthRecipes.GetValueOrDefault($"{style}:{type}") ?? [], .. eighthRecipes.GetValueOrDefault($"{BuildingTypes.InteriorOf(building.Type)}:{type}") ?? []];
        if (DistrictOfBuilding < District.Downtown)
        {
            options = [.. options.Where(r => !UsesDistrictProps(r))];
        }

        return options.Length > 0 && own.Chance(0.5f) ? own.Pick(options) : chosen;
    }
}
