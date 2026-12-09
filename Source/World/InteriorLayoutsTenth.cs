namespace Markwardt.ZombieSurvival;

public sealed partial class InteriorGenerator
{
    /// <summary>
    /// The round ten room layouts, in the same three string format, keyed by interior kind and room: clinics, schools, offices, apartment halls, warehouses, churches and bars.
    /// <see cref="PickTenth"/> may swap the layout chosen so far for one of these from a stream of its own, so nothing drawn earlier moves.
    /// </summary>
    private static readonly Dictionary<string, Recipe[]> tenthRecipes = new()
    {
        ["Clinic:Medical"] =
        [
            new("med_cabinet ?sterilizer bath_sink", "exam_table@c:0.5 crutch_rack@r:0.85 ?wheelchair@l:0.85", "sanitizer_station@bath_sink ?eye_chart ?wall_clock"),
            new("supply_closet ?med_cabinet", "hospital_bed@l:0.45 hospital_bed@r:0.45 crutch_rack@c:0.75", "sanitizer_station@c ?wall_clock ?first_aid_box"),
        ],
        ["Clinic:Lobby"] =
        [
            new("reception_desk ?waiting_chairs ?magazine_rack", "crutch_rack@r:0.85 ?chair_mobile@l:0.8", "sanitizer_station@reception_desk+40 ?wall_clock ?wall_chart"),
        ],
        ["School:Classroom"] =
        [
            new("teacher_desk ?bookcase ?cubbies", "grid:school_desk:5:2 lost_and_found_bin@l:0.12", "chalkboard@c periodic_chart@r ?wall_clock"),
            new("toy_shelf cubbies ?toy_kitchen", "kids_table@c:0.45 art_drying_rack@r:0.8 ?toy_blocks@l:0.8", "chalkboard@c ?kids_drawings ?wall_clock"),
            new("lab_hood supply_closet ?trophy_case", "science_bench@c:0.45 ?lost_and_found_bin@r:0.88", "whiteboard@c periodic_chart@lab_hood sanitizer_station@r"),
        ],
        ["School:Hall"] =
        [
            new("lockers lockers ?water_cooler", "lost_and_found_bin@r:0.85 ?lunch_table@c:0.65+chairs", "sanitizer_station@c ?bulletin_board ?exit_sign"),
        ],
        ["Office:Office"] =
        [
            new("filing_cabinet ?printer ?vending_machine", "cubicle@l:0.4 cubicle@c:0.4 fax_table@r:0.8", "sticky_note_wall@c ?wall_clock"),
            new("heavy_bookcase heavy_desk ?safe", "office_chair@heavy_desk:0.12 fax_table@l:0.8", "sticky_note_wall@c ?picture"),
        ],
        ["Apartments:Hall"] =
        [
            new("radiator ?plant", "?doormat@c:0.5 ?umbrella_stand@r:0.85", "mailbox_bank@c intercom_panel@r ?wall_clock"),
        ],
        ["Apartments:Lobby"] =
        [
            new("mail_sorter ?water_cooler", "?umbrella_stand@r:0.85 ?potted_palm@l:0.85", "mailbox_bank@c intercom_panel@l ?wall_clock"),
        ],
        ["Warehouse:Storage"] =
        [
            new("rack_shelving rack_shelving ?pallet_boxes", "wrap_roll_stand@r:0.8 pallet_stack@c:0.55 ?hand_truck@l:0.85", "manifest_board@c ?fire_extinguisher ?exit_sign"),
        ],
        ["Warehouse:Workshop"] =
        [
            new("workbench lockers ?tool_chest", "wrap_roll_stand@r:0.85 ?toolbox@l:0.8", "manifest_board@workbench ?fire_extinguisher ?fluorescent_strip"),
        ],
        ["Church:Sanctuary"] =
        [
            new("altar pulpit ?statue_saint ?church_organ", "pews:3 hymnal_cart@r:0.9 ?candle_stand@altar-70:0.15", "crucifix@altar stained_glass_wall@l ?wall_sconce"),
            new("?statue_saint altar ?confessional", "pews:2 hymnal_cart@l:0.88 ?kneeling_bench@r:0.85", "crucifix@altar stained_glass_wall@r ?wall_banner"),
        ],
        ["Church:Hall"] =
        [
            new("?coat_rack ?cubbies", "hymnal_cart@c:0.7 ?stack_of_chairs@r:0.85", "?wall_banner ?bulletin_board"),
        ],
        ["Bar:Bar"] =
        [
            new("bar_counter ?beer_taps ?jukebox", "stool@bar_counter-30:0.3 stool@bar_counter+30:0.3 shuffleboard_table@c:0.7", "bottle_shelf@bar_counter tap_list_board@beer_taps ?neon_sign"),
            new("?keg_stack bar_counter ?tv_stand", "stool@bar_counter:0.3 shuffleboard_table@r:0.7 ?round_table@l:0.85+chairs", "bottle_shelf@bar_counter tap_list_board@c ?wall_clock"),
        ],
    };

    private int tenthCalls;

    /// <summary>Returns the keys of the round ten layouts with the number of layouts under each.</summary>
    public static IEnumerable<(string Key, int Count)> TenthRecipeKeys()
        => tenthRecipes.Select(p => (p.Key, p.Value.Length));

    /// <summary>Returns every prop id the round ten layouts refer to, with the slot it stands in ('b' back, 'f' floor, 'w' wall), so tests can check they exist and fit their place.</summary>
    public static IEnumerable<(string Id, char Slot)> TenthLayoutTokens()
    {
        foreach (Recipe recipe in tenthRecipes.Values.SelectMany(r => r))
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

    // Swaps the layout chosen so far for a round ten one now and then, from a stream of its own; district furniture stays out of the suburbs and midtown as before.
    private Recipe PickTenth(RoomType type, Recipe chosen)
    {
        SeededRandom own = SeededRandom.From(building.Seed, 24, (int)type, tenthCalls++);
        Recipe[] options = tenthRecipes.GetValueOrDefault($"{BuildingTypes.InteriorOf(building.Type)}:{type}") ?? [];
        if (DistrictOfBuilding < District.Downtown)
        {
            options = [.. options.Where(r => !UsesDistrictProps(r))];
        }

        // A swap must keep the same searchable furniture, so the loot of a building stays what the survey measured.
        string[] kept = ContainerKinds(chosen);
        options = [.. options.Where(r => ContainerKinds(r).SequenceEqual(kept))];
        return options.Length > 0 && own.Chance(0.5f) ? own.Pick(options) : chosen;
    }

    private static string[] ContainerKinds(Recipe recipe)
        => [.. Regex.Matches($"{recipe.Back} {recipe.Floor} {recipe.Wall}", "[a-z][a-z_]*[a-z]").Select(m => m.Value).Where(id => PropCatalog.TryGet(id, out PropDef? def) && def.Container != ContainerKind.None).Order()];
}
