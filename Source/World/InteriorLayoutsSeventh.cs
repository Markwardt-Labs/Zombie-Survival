namespace Markwardt.ZombieSurvival;

public sealed partial class InteriorGenerator
{
    /// <summary>
    /// The sixth round room layouts, in the same three string format, for the kinds that had the fewest: pawn and tattoo shops (corner shops), bakeries, laundromats, banks, post office counters (offices), fire station bays (garages) and school gyms (halls).
    /// <see cref="PickRecipe"/> may swap the layout it chose for one of these from a stream of its own, so nothing drawn earlier moves.
    /// </summary>
    private static readonly Dictionary<string, Recipe[]> seventhRecipes = new()
    {
        ["CornerShop:Shop"] =
        [
            new("pawn_cage_counter ?shelf_goods ?safe", "pawn_case@c:0.55 ?pawn_case@r:0.8 ?hand_truck@l:0.9", "?wall_guitar ?neon_sign ?wall_clock"),
            new("tattoo_station ?display_fridge ?magazine_rack", "tattoo_chair@c:0.5 ?stool@l:0.85", "flash_art_wall@c ?neon_sign ?wall_clock"),
        ],
        ["Bakery:Shop"] =
        [
            new("bread_slicer bakery_case register", "cake_tower@c:0.55 ?round_table@r:0.8+chairs", "?menu_board ?pendant_lamps ?wall_clock"),
            new("bread_rack counter register ?bread_slicer", "cake_tower@l:0.55 ?cake_tower@r:0.55 ?floor_flour@c:0.8", "?pendant_lamps ?poster"),
        ],
        ["Bakery:Kitchen"] =
        [
            new("proofing_rack bakery_oven ?counter", "dough_mixer@c:0.55 ?steel_prep_table@r:0.8 ?floor_flour@l:0.9", "?fluorescent_strip ?wall_clock"),
            new("bakery_oven proofing_rack proofing_rack ?fridge", "dough_mixer@c:0.5 ?butcher_block@r:0.85", "?pot_rack ?fluorescent_strip"),
        ],
        ["Laundromat:Laundry"] =
        [
            new("front_loader_bank dryer ?coin_change_machine", "folding_rack@c:0.55 ?laundry_cart@r:0.8 ?floor_lint@l:0.9", "?fluorescent_strip ?wall_clock"),
            new("coin_change_machine front_loader_bank ?vending_machine", "folding_rack@l:0.5 ?folding_rack@r:0.5 ?linen_cart@c:0.85", "?fluorescent_strip ?calendar"),
        ],
        ["Bank:Lobby"] =
        [
            new("teller_counter night_deposit ?atm ?potted_tree", "rope_barrier@c:0.5 ?long_bench@l:0.8", "rates_board@c ?wall_clock ?pendant_lamps"),
        ],
        ["Bank:Vault"] =
        [
            new("deposit_wall ?safe", "vault_trolley@c:0.55 ?bullion_stack@r:0.85", "?alarm_panel ?fluorescent_strip"),
        ],
        ["Office:Lobby"] =
        [
            new("parcel_counter pigeonhole_boxes ?mailroom_sorter", "mail_cart@c:0.6 ?long_bench@r:0.8", "?wall_clock ?bulletin_board ?rates_board"),
        ],
        ["Office:Storage"] =
        [
            new("pigeonhole_boxes mailroom_sorter ?rack_shelving", "mail_cart@c:0.55 ?boxes@r:0.85", "?fire_extinguisher ?alarm_panel"),
        ],
        ["Garage:Garage"] =
        [
            new("turnout_rack hose_reel ?workbench", "car@c:0.5 ?hand_truck@l:0.85 ?gas_can@r:0.85", "?alarm_panel ?fire_extinguisher"),
            new("hose_reel turnout_rack turnout_rack", "car@l:0.5 ?tire_stack@r:0.85", "?alarm_panel ?exit_sign"),
        ],
        ["Hardware:Shop"] =
        [
            new("hardware_shelf ?paint_rack counter register", "lumber_rack@c:0.5 ?pallet_stack@r:0.8 ?paint_cans@l:0.85", "?fluorescent_strip ?tool_pegboard"),
        ],
        ["Hotel:Lobby"] =
        [
            new("reception_desk pigeonhole_boxes ?potted_tree", "sofa@l:0.7 ?luggage_cart@r:0.7 ?mail_cart@c:0.9", "?pendant_lamps ?wall_clock ?rates_board"),
        ],
        ["School:Hall"] =
        [
            new("bleachers ?water_cooler", "ball_rack@l:0.8 mat_stack@c:0.6 ?vault_horse@r:0.8", "scoreboard@c ?wall_banner ?exit_sign"),
            new("bleachers ?trophy_case ?lockers", "vault_horse@c:0.55 ?mat_stack@l:0.8 ?ball_rack@r:0.88", "scoreboard@c ?wall_pennants ?alarm_panel"),
        ],
    };

    private int seventhCalls;

    /// <summary>Returns the keys of the sixth round layouts with the number of layouts under each.</summary>
    public static IEnumerable<(string Key, int Count)> SeventhRecipeKeys()
        => seventhRecipes.Select(p => (p.Key, p.Value.Length));

    /// <summary>Returns every prop id the sixth round layouts refer to, with the slot it stands in ('b' back, 'f' floor, 'w' wall), so tests can check they exist and fit their place.</summary>
    public static IEnumerable<(string Id, char Slot)> SeventhLayoutTokens()
    {
        foreach (Recipe recipe in seventhRecipes.Values.SelectMany(r => r))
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

    /// <summary>Returns the number of room layouts a kind of building can draw, with every round counted.</summary>
    public static int LayoutVariantsAll(BuildingType type)
    {
        BuildingType kind = BuildingTypes.InteriorOf(type);
        HashSet<RoomType> rooms = [.. Programs(kind).SelectMany(p => p), .. UpperRooms(kind), .. SixthPrograms(kind).SelectMany(p => p)];
        return rooms.Sum(room => RecipesFor($"{kind}:{room}").Length + RecipesFor(room.ToString()).Length + (sixthRecipes.GetValueOrDefault($"{kind}:{room}")?.Length ?? 0) + (seventhRecipes.GetValueOrDefault($"{kind}:{room}")?.Length ?? 0) + (eighthRecipes.GetValueOrDefault($"{kind}:{room}")?.Length ?? 0));
    }

    // Swaps the layout chosen so far for a sixth round one now and then, from a stream of its own; district furniture stays out of the suburbs and midtown as before.
    private Recipe PickSeventh(RoomType type, Recipe chosen)
    {
        SeededRandom own = SeededRandom.From(building.Seed, 20, (int)type, seventhCalls++);
        Recipe[] options = seventhRecipes.GetValueOrDefault($"{BuildingTypes.InteriorOf(building.Type)}:{type}") ?? [];
        if (DistrictOfBuilding < District.Downtown)
        {
            options = [.. options.Where(r => !UsesDistrictProps(r))];
        }

        return options.Length > 0 && own.Chance(0.4f) ? own.Pick(options) : chosen;
    }
}
