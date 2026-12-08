namespace Markwardt.ZombieSurvival;

public sealed partial class InteriorGenerator
{
    /// <summary>
    /// The round eight room layouts (code name ninth), in the same three string format: sets for the new facade styles, keyed by the style name, and sets for kitchens, bathrooms, bedrooms and offices of the ordinary kinds, keyed by kind.
    /// <see cref="PickNinth"/> may swap the layout chosen so far for one of these from a stream of its own, so nothing drawn earlier moves.
    /// </summary>
    private static readonly Dictionary<string, Recipe[]> ninthRecipes = new()
    {
        ["House:Kitchen"] =
        [
            new("fridge stove sink_counter ?pantry", "island_counter@c:0.55 ?dish_rack@l:0.8 ?trash_can@r:0.85", "range_hood@stove copper_pot_rail@c ?spice_rack ?wall_clock"),
            new("fridge stove sink_counter", "breakfast_nook@r:0.55 ?dish_rack@l:0.8", "spice_rack@stove herb_bundles@c ?calendar"),
        ],
        ["Brownstone:Kitchen"] =
        [
            new("fridge stove counter ?pantry", "breakfast_nook@c:0.5 ?dish_rack@r:0.8", "herb_bundles@c ?spice_rack ?wall_clock"),
        ],
        ["GardenWalkup:Kitchen"] =
        [
            new("fridge stove sink_counter", "island_counter@c:0.55 ?dish_rack@r:0.8", "range_hood@stove spice_rack@c ?calendar"),
        ],
        ["TimberFrame:Kitchen"] =
        [
            new("stove sink_counter ?pantry", "island_counter@c:0.5 ?wine_barrels@r:0.7", "copper_pot_rail@stove herb_bundles@c ?wall_clock"),
        ],
        ["House:Bathroom"] =
        [
            new("double_vanity toilet walkin_shower", "bath_runner@c:0.55 ?wicker_hamper@l:0.8", "towel_rail@c bathroom_mirror_wall@double_vanity"),
        ],
        ["Apartments:Bathroom"] =
        [
            new("bathtub toilet bath_sink ?linen_cabinet", "bath_runner@c:0.5 ?wicker_hamper@r:0.8", "towel_rail@c bathroom_mirror_wall@bath_sink"),
        ],
        ["GrandHotel:Bathroom"] =
        [
            new("double_vanity clawfoot_tub toilet", "bath_runner@c:0.6 ?bath_scale@r:0.6", "towel_rail@c bathroom_mirror_wall@double_vanity"),
        ],
        ["Hotel:Bedroom"] =
        [
            new("bed nightstand_pair dresser_mirror", "chaise@r:0.6 ?pouf_pair@l:0.7 bedroom_rug@bed:0.9", "?wall_sconce ?picture ?wall_clock"),
        ],
        ["GrandHotel:Bedroom"] =
        [
            new("bed nightstand_pair vanity_table ?wardrobe", "chaise@r:0.6 ?reading_lamp@l:0.65 bedroom_rug@bed:0.9", "?wall_sconce ?picture"),
        ],
        ["House:Bedroom"] =
        [
            new("bed nightstand_pair wardrobe", "reading_lamp@l:0.6 ?pouf_pair@r:0.75 bedroom_rug@bed:0.9", "?picture ?wall_clock"),
            new("bed dresser_mirror ?nightstand", "chaise@r:0.65 bedroom_rug@bed:0.9", "?picture ?wall_mirror"),
        ],
        ["BayFront:Bedroom"] =
        [
            new("bed vanity_table nightstand_pair", "reading_lamp@r:0.6 ?pouf_pair@l:0.7 bedroom_rug@bed:0.9", "?picture ?wall_clock"),
        ],
        ["Office:Office"] =
        [
            new("standing_desk cabinet_row ?printer", "office_chair@standing_desk:0.15 ?reading_lamp@r:0.7", "planning_board@c ?wall_clock ?fluorescent_strip"),
            new("desk filing_cabinet cabinet_row", "office_chair@desk:0.15 ?pouf_pair@r:0.8", "org_chart@c ?wall_map ?wall_clock"),
        ],
        ["CurtainWall:Office"] =
        [
            new("standing_desk standing_desk ?printer", "boardroom_table@c:0.6 ?reading_lamp@r:0.8", "planning_board@c ?wall_clock ?fluorescent_strip"),
        ],
        ["Highrise:Office"] =
        [
            new("desk standing_desk cabinet_row", "boardroom_table@c:0.6", "org_chart@c ?wall_map ?fluorescent_strip"),
        ],
        ["CurtainWall:Lobby"] =
        [
            new("reception_desk mail_sorter ?water_cooler", "pouf_pair@l:0.6 woven_rug@c:0.5 ?potted_palm@r:0.85", "?wall_clock ?wall_map"),
        ],
        ["Cineplex:Lobby"] =
        [
            new("popcorn_machine counter ?vending_machine", "ticket_kiosk@l:0.5 ?rope_barrier@c:0.75 woven_rug@c:0.9", "?neon_sign ?poster ?wall_clock"),
        ],
        ["Theater:Lobby"] =
        [
            new("popcorn_machine counter ?vending_machine", "ticket_kiosk@r:0.5 pouf_pair@l:0.7", "?poster ?wall_clock"),
        ],
        ["GrandHotel:Lobby"] =
        [
            new("reception_desk ?coat_rack", "bellhop_trolley@l:0.55 ?potted_palm@r:0.8 woven_rug@c:0.9", "room_key_rack@reception_desk ?clock_gear_wall ?wall_sconce"),
        ],
        ["Hotel:Lobby"] =
        [
            new("reception_desk ?coat_rack", "bellhop_trolley@r:0.55 pouf_pair@l:0.7", "room_key_rack@reception_desk ?wall_clock"),
        ],
        ["ReadingHall:Library"] =
        [
            new("library_shelf library_shelf index_drawers", "atlas_stand@c:0.6 reading_lamp@r:0.7 ?woven_rug@c:0.9", "wall_map@c ?clock_gear_wall"),
            new("library_shelf card_catalog index_drawers", "reading_table@c:0.55+chairs ?atlas_stand@l:0.7", "?wall_map ?wall_clock"),
        ],
        ["Library:Office"] =
        [
            new("desk index_drawers ?filing_cabinet", "office_chair@desk:0.15 atlas_stand@r:0.7", "wall_map@c ?wall_clock"),
        ],
        ["StripMall:Shop"] =
        [
            new("shelf_goods shelf_goods ?counter register", "?woven_rug@c:0.9 ?shopping_bags@r:0.8", "shop_sign_wall@c ?poster ?wall_clock"),
        ],
        ["RailcarDiner:Dining"] =
        [
            new("counter ?register ?display_fridge", "stool@counter-30:0.3 stool@counter+30:0.3 round_table@r:0.6+chairs", "shop_sign_wall@c ?neon_sign ?wall_clock"),
        ],
        ["TimberFrame:Living"] =
        [
            new("fireplace ?bookcase ?armchair", "woven_rug@c:0.7 ?coffee_table@c:0.6", "antler_mount@fireplace ?picture ?wall_clock"),
        ],
        ["ShingleHouse:Living"] =
        [
            new("sofa ?bookcase ?floor_lamp", "chaise@r:0.65 woven_rug@c:0.7 ?coffee_table@c:0.6", "antler_mount@c ?picture ?wall_clock"),
        ],
        ["CorrugatedHall:Workshop"] =
        [
            new("workbench lockers ?tool_chest", "", "tool_board@workbench ?fire_extinguisher ?fluorescent_strip ?calendar"),
        ],
        ["ConcreteBunker:Office"] =
        [
            new("desk filing_cabinet cabinet_row", "office_chair@desk:0.15", "wall_map@c ?alarm_panel ?fluorescent_strip"),
        ],
        ["GlassClinic:Office"] =
        [
            new("desk cabinet_row ?printer", "office_chair@desk:0.15", "org_chart@c ?wall_clock"),
        ],
        ["Cottage:Bedroom"] =
        [
            new("bed nightstand_pair ?wardrobe", "reading_lamp@r:0.6 bedroom_rug@bed:0.9", "?picture ?wall_clock"),
        ],
        ["Bar:Bar"] =
        [
            new("bar_counter ?jukebox ?beer_taps", "stool@bar_counter-30:0.3 stool@bar_counter+30:0.3 round_table@c:0.65+chairs woven_rug@c:0.9", "net_hanging@c bottle_shelf@bar_counter ?shop_sign_wall"),
        ],
        ["Tenement:Kitchen"] =
        [
            new("stove sink_counter fridge", "dish_rack@c:0.6 ?trash_can@r:0.85", "herb_bundles@c spice_rack@stove ?wall_clock"),
        ],
    };

    private int ninthCalls;

    /// <summary>Returns the keys of the round eight layouts with the number of layouts under each.</summary>
    public static IEnumerable<(string Key, int Count)> NinthRecipeKeys()
        => ninthRecipes.Select(p => (p.Key, p.Value.Length));

    /// <summary>Returns every prop id the round eight layouts refer to, with the slot it stands in ('b' back, 'f' floor, 'w' wall), so tests can check they exist and fit their place.</summary>
    public static IEnumerable<(string Id, char Slot)> NinthLayoutTokens()
    {
        foreach (Recipe recipe in ninthRecipes.Values.SelectMany(r => r))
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

    // Swaps the layout chosen so far for a round eight one now and then, from a stream of its own (the style first, then the kind); district furniture stays out of the suburbs and midtown as before.
    private Recipe PickNinth(RoomType type, Recipe chosen)
    {
        SeededRandom own = SeededRandom.From(building.Seed, 23, (int)type, ninthCalls++);
        FacadeStyle style = FacadeStyles.Of(building.Type, building.Seed, building.District);
        Recipe[] options = [.. ninthRecipes.GetValueOrDefault($"{style}:{type}") ?? [], .. ninthRecipes.GetValueOrDefault($"{BuildingTypes.InteriorOf(building.Type)}:{type}") ?? []];
        if (DistrictOfBuilding < District.Downtown)
        {
            options = [.. options.Where(r => !UsesDistrictProps(r))];
        }

        return options.Length > 0 && own.Chance(0.5f) ? own.Pick(options) : chosen;
    }
}
