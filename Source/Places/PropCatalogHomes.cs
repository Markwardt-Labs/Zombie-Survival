namespace Markwardt.ZombieSurvival;

/// <summary>The pieces made for the homes of the special places (<see cref="PlaceHomes"/>). They are listed for the manor room type only, so the ordinary furnishing never picks them up: <see cref="PlaceHomeFitter"/> places them.</summary>
public static partial class PropCatalog
{
    private static IEnumerable<PropDef> Homes()
    {
        RoomType[] none = [RoomType.Manor];
        return
        [
            Floor("seed_trays", "Seed Trays", 40, 22, 10, none),
            Floor("water_barrel", "Rain Barrel", 22, 30, 10, none),
            Floor("wash_stand", "Wash Stand", 20, 34, 8, none),
            Floor("plank_barricade", "Planks and Crate", 46, 30, 10, none),
            Floor("sandbag_wall", "Sandbag Wall", 44, 22, 10, none),
            Back("clothes_line", "Clothes Line", 56, 24, 0, none, blocks: false, wallHeight: 56),
            Back("door_bell", "Door Bell", 14, 22, 0, none, blocks: false, wallHeight: 50),
            Back("cross_flag", "Cross Flag", 22, 30, 0, none, blocks: false, wallHeight: 46),
            Back("home_mark", "Painted Mark", 22, 22, 0, none, blocks: false, wallHeight: 48),
            Floor("field_radio", "Field Radio", 26, 22, 8, none),
            Floor("hive_boxes", "Beehives", 38, 38, 12, none),
            Back("rifle_pegs", "Rifle on Pegs", 30, 34, 0, none, blocks: false, wallHeight: 40),
        ];
    }
}
