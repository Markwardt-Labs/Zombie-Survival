namespace Markwardt.ZombieSurvival;

public static partial class PropCatalog
{
    /// <summary>Gets the ids of the room scenes: composed pieces that show what somebody was doing in a room when they left it. Only <see cref="RoomScenes"/> places them, so no room recipe or older random draw sees them.</summary>
    public static IReadOnlyList<string> SceneIds { get; } =
    [
        "scene_dinner", "scene_birthday", "scene_cards", "scene_sickbed", "scene_laststand", "scene_fort", "scene_packing", "scene_radio", "scene_water", "scene_surgery",
        "scene_bench", "scene_haircut", "scene_rations", "scene_cradle", "scene_desks", "scene_toast", "scene_washline", "scene_refuge", "scene_booknest",
    ];

    /// <summary>Returns whether a prop is one of the room scenes.</summary>
    public static bool IsScene(string id)
        => SceneIds.Contains(id);

    private static IEnumerable<PropDef> Scenes()
        =>
        [
            Floor("scene_dinner", "Interrupted Dinner", 66, 34, 10, [RoomType.Kitchen, RoomType.Dining, RoomType.Living]),
            Floor("scene_birthday", "Birthday Table", 56, 48, 10, [RoomType.Living, RoomType.Dining, RoomType.Hall, RoomType.Classroom]),
            Floor("scene_cards", "Card Game", 56, 34, 10, [RoomType.Bar, RoomType.Garage, RoomType.Storage, RoomType.Cell, RoomType.Workshop, RoomType.Lobby, RoomType.Vault]),
            Floor("scene_sickbed", "Sickbed", 62, 30, 10, [RoomType.Bedroom, RoomType.Living, RoomType.Medical, RoomType.Hall, RoomType.Cell]),
            Floor("scene_laststand", "Last Stand", 66, 34, 10, [RoomType.Office, RoomType.Lobby, RoomType.Shop, RoomType.Hall, RoomType.Dining, RoomType.Vault]),
            Floor("scene_fort", "Blanket Fort", 60, 42, 10, [RoomType.Living, RoomType.Bedroom, RoomType.Classroom]),
            Floor("scene_packing", "Half Packed", 58, 28, 8, [RoomType.Bedroom, RoomType.Hall, RoomType.Living, RoomType.Lobby]),
            Floor("scene_radio", "Radio Watch", 56, 42, 10, [RoomType.Office, RoomType.Workshop, RoomType.Bedroom, RoomType.Storage, RoomType.Vault]),
            Floor("scene_water", "Water Hoard", 58, 36, 10, [RoomType.Bathroom, RoomType.Kitchen, RoomType.Laundry, RoomType.Storage]),
            Floor("scene_surgery", "Field Surgery", 64, 40, 10, [RoomType.Medical, RoomType.Kitchen, RoomType.Garage, RoomType.Hall]),
            Floor("scene_bench", "Weapon Making", 58, 40, 10, [RoomType.Workshop, RoomType.Garage, RoomType.Storage]),
            Floor("scene_haircut", "Haircut Corner", 44, 40, 8, [RoomType.Bathroom, RoomType.Bedroom, RoomType.Living, RoomType.Laundry]),
            Floor("scene_rations", "Ration Count", 58, 38, 10, [RoomType.Storage, RoomType.Kitchen, RoomType.Shop, RoomType.Office, RoomType.Vault]),
            Floor("scene_cradle", "Drawer Cradle", 48, 36, 8, [RoomType.Bedroom, RoomType.Living]),
            Floor("scene_desks", "Desk Barricade", 62, 42, 10, [RoomType.Classroom, RoomType.Office, RoomType.Library]),
            Floor("scene_toast", "Empty Chair", 52, 38, 8, [RoomType.Bar, RoomType.Dining]),
            Floor("scene_washline", "Indoor Washing", 66, 48, 6, [RoomType.Laundry, RoomType.Bathroom, RoomType.Hall, RoomType.Living, RoomType.Lobby]),
            Floor("scene_refuge", "Shared Beds", 70, 24, 10, [RoomType.Sanctuary, RoomType.Hall, RoomType.Lobby, RoomType.Classroom]),
            Floor("scene_booknest", "Book Nest", 56, 34, 10, [RoomType.Library, RoomType.Office, RoomType.Sanctuary]),
        ];
}
