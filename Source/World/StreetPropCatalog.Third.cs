namespace Markwardt.ZombieSurvival;

public static partial class StreetPropCatalog
{
    /// <summary>Gets the ids of the props the third round added: parts of the street set pieces, vehicles with liveries and gap fillers.</summary>
    public static IReadOnlyList<string> ThirdIds { get; } =
    [
        "sheet_bodies", "burned_food_truck", "garbage_truck_over", "heli_wreck", "collapsed_slab", "barge_moored", "gravestones", "grave_cross", "crypt_small", "iron_fence_gate",
        "factory_gate", "gurney_row", "garage_sale_table", "lemonade_stand", "swing_set", "slide_set", "party_table", "bunting_posts", "roadside_cross", "checkpoint_booth",
        "army_tent_big", "checkpoint_arm", "city_bus", "delivery_van", "motorboat", "utility_pole", "sandwich_board", "shopping_carts", "vending_pair", "scrap_heap", "water_fountain",
    ];

    private static IEnumerable<StreetPropDef> Third()
        =>
        [
            New("sheet_bodies", 48, 16, 48, 8, any: true),
            New("burned_food_truck", 112, 58, 112, 18, road: true),
            New("garbage_truck_over", 120, 50, 120, 16, road: true),
            New("heli_wreck", 120, 72, 120, 18, road: true),
            New("collapsed_slab", 100, 56, 100, 12, any: true),
            New("barge_moored", 150, 50, 150, 12, road: true),
            New("gravestones", 52, 24, 52, 8),
            New("grave_cross", 18, 30, 18, 6),
            New("crypt_small", 44, 52, 44, 10),
            New("iron_fence_gate", 60, 34, 60, 6),
            New("factory_gate", 96, 52, 96, 8),
            New("gurney_row", 64, 32, 64, 10, any: true),
            New("garage_sale_table", 56, 36, 56, 10),
            New("lemonade_stand", 40, 46, 40, 10),
            New("swing_set", 64, 48, 64, 8),
            New("slide_set", 40, 42, 40, 8),
            New("party_table", 60, 34, 60, 10),
            New("bunting_posts", 80, 46, 80, 6),
            New("roadside_cross", 18, 30, 18, 6, any: true),
            New("checkpoint_booth", 40, 52, 40, 10),
            New("army_tent_big", 104, 58, 104, 14, any: true),
            New("checkpoint_arm", 70, 40, 70, 6, road: true),
            New("city_bus", 136, 62, 136, 22, road: true),
            New("delivery_van", 104, 54, 104, 20, road: true),
            New("motorboat", 88, 48, 88, 12, road: true),
            New("utility_pole", 24, 112, 10, 6),
            New("sandwich_board", 18, 30, 18, 5),
            New("shopping_carts", 54, 34, 54, 8, any: true),
            New("vending_pair", 52, 58, 52, 10),
            New("scrap_heap", 64, 36, 64, 10),
            New("water_fountain", 16, 34, 16, 6),
        ];
}
