namespace Markwardt.ZombieSurvival;

/// <summary>The furniture of the planned districts: control rooms, hospital wards and labs, armories and barracks, factory floors, pumping stations and the civil defense center.</summary>
public static partial class PropCatalog
{
    private static HashSet<string>? districtIds;

    /// <summary>Returns whether a prop belongs to the planned districts, so the ordinary city never picks it up.</summary>
    public static bool IsDistrict(string id)
        => (districtIds ??= [.. Districts().Select(d => d.Id)]).Contains(id);

    private static IEnumerable<PropDef> Districts()
    {
        RoomType[] control = [RoomType.Office, RoomType.Storage, RoomType.Lobby];
        RoomType[] plant = [RoomType.Storage, RoomType.Workshop, RoomType.Garage];
        return
        [
            // Downtown: control rooms, power halls, radio rooms and pharmacies.
            Back("server_rack", "Server Rack", 30, 70, 12, [RoomType.Office, RoomType.Storage, RoomType.Lobby, RoomType.Workshop]),
            Back("control_console", "Control Console", 66, 42, 14, control, ContainerKind.Desk),
            Back("generator_unit", "Generator", 56, 40, 16, plant, ContainerKind.Tools),
            Back("breaker_panel", "Breaker Panel", 30, 40, 0, [RoomType.Office, RoomType.Storage, RoomType.Workshop, RoomType.Garage, RoomType.Lobby, RoomType.Hall], blocks: false, wallHeight: 50),
            Back("monitor_wall", "Monitor Wall", 58, 30, 0, control, blocks: false, wallHeight: 56),
            Back("mixing_desk", "Mixing Desk", 72, 34, 14, [RoomType.Office, RoomType.Lobby], ContainerKind.Desk),
            Back("radio_rack", "Radio Rack", 30, 66, 12, [RoomType.Office, RoomType.Library, RoomType.Lobby, RoomType.Storage], ContainerKind.Drawers),
            Floor("antenna_mast", "Antenna Mast", 16, 80, 6, [RoomType.Office, RoomType.Storage, RoomType.Library]),
            Back("pharmacy_fridge", "Medicine Fridge", 36, 64, 14, [RoomType.Shop, RoomType.Medical, RoomType.Storage], ContainerKind.Medical),

            // The Medical District: wards and laboratories.
            Back("lab_bench", "Lab Bench", 76, 42, 14, [RoomType.Medical, RoomType.Workshop, RoomType.Storage], ContainerKind.Lab),
            Floor("microscope_desk", "Microscope Desk", 40, 32, 12, [RoomType.Medical, RoomType.Office]),
            Floor("centrifuge", "Centrifuge", 28, 30, 10, [RoomType.Medical]),
            Back("specimen_fridge", "Specimen Fridge", 36, 66, 14, [RoomType.Medical, RoomType.Storage], ContainerKind.Lab),
            Floor("xray_machine", "X-ray Machine", 48, 60, 16, [RoomType.Medical]),
            Floor("ward_bed", "Ward Bed", 68, 38, 16, [RoomType.Medical, RoomType.Hall], hiding: true),
            Back("cryo_tank", "Cryo Tank", 32, 68, 12, [RoomType.Medical, RoomType.Storage]),
            Floor("defib_cart", "Crash Cart", 26, 40, 8, [RoomType.Medical, RoomType.Lobby, RoomType.Hall]),

            // The Military Reserve: armories and barracks.
            Back("weapon_rack", "Weapon Rack", 66, 58, 12, [RoomType.Storage, RoomType.Workshop, RoomType.Cell, RoomType.Lobby], ContainerKind.Armory),
            Back("barracks_bunk", "Bunk", 74, 58, 16, [RoomType.Bedroom, RoomType.Hall, RoomType.Cell, RoomType.Storage], hiding: true),
            Floor("footlocker", "Footlocker", 36, 20, 8, [RoomType.Bedroom, RoomType.Storage, RoomType.Cell, RoomType.Hall, RoomType.Office], ContainerKind.Locker),
            Floor("ammo_crates", "Ammo Crates", 38, 30, 12, [RoomType.Storage, RoomType.Workshop, RoomType.Garage, RoomType.Cell], ContainerKind.Armory),
            Floor("map_table", "Map Table", 78, 32, 14, [RoomType.Office, RoomType.Library, RoomType.Lobby, RoomType.Hall]),
            Back("gear_locker", "Gear Locker", 42, 66, 12, [RoomType.Storage, RoomType.Hall, RoomType.Cell, RoomType.Bedroom, RoomType.Garage], ContainerKind.Locker, hiding: true),
            Floor("sandbag_stack", "Sandbags", 46, 26, 10, [RoomType.Storage, RoomType.Lobby, RoomType.Hall, RoomType.Garage, RoomType.Workshop, RoomType.Cell]),
            Back("rifle_rack_wall", "Rifle Rack", 54, 24, 0, [RoomType.Storage, RoomType.Workshop, RoomType.Office, RoomType.Cell, RoomType.Lobby], blocks: false, wallHeight: 52),

            // The Industrial Zone: factory floors.
            Floor("conveyor_belt", "Conveyor Belt", 100, 26, 12, plant),
            Floor("hydraulic_press", "Hydraulic Press", 58, 66, 18, plant),
            Floor("steel_stock", "Steel Stock", 72, 32, 12, plant, ContainerKind.Crate),
            Back("pipe_rack", "Pipe Rack", 82, 58, 14, plant, ContainerKind.Shelf),
            Floor("vat", "Vat", 46, 60, 20, [RoomType.Storage, RoomType.Workshop]),
            Back("cnc_machine", "Machining Center", 84, 64, 16, plant, ContainerKind.Tools),
            Back("control_cabinet", "Control Cabinet", 36, 66, 12, [RoomType.Storage, RoomType.Workshop, RoomType.Office, RoomType.Garage], ContainerKind.Drawers),

            // The Waterfront Basin: pumping stations and the grid hub.
            Back("pump_unit", "Pump", 52, 42, 14, plant),
            Floor("transformer", "Transformer", 56, 60, 18, [RoomType.Storage, RoomType.Office, RoomType.Workshop]),
            Back("valve_wheel", "Valve", 28, 28, 0, [RoomType.Storage, RoomType.Workshop, RoomType.Garage, RoomType.Office], blocks: false, wallHeight: 56),
            Back("breaker_cabinet", "Breaker Cabinet", 46, 68, 12, [RoomType.Storage, RoomType.Office, RoomType.Workshop, RoomType.Lobby], ContainerKind.Tools),
            Back("life_ring_rack", "Life Ring", 30, 30, 0, [RoomType.Storage, RoomType.Lobby, RoomType.Office, RoomType.Hall, RoomType.Garage], blocks: false, wallHeight: 52),
            Back("pipe_manifold", "Pipe Manifold", 78, 58, 12, [RoomType.Storage, RoomType.Workshop]),

            // Old Town: the civil defense center.
            Back("siren_cabinet", "Siren Cabinet", 42, 66, 12, [RoomType.Library, RoomType.Hall, RoomType.Office, RoomType.Storage, RoomType.Lobby], ContainerKind.Locker),
            Back("archive_shelf", "Archive Shelf", 66, 74, 12, [RoomType.Library, RoomType.Office, RoomType.Storage, RoomType.Hall], ContainerKind.Bookcase),
            Floor("civil_map_table", "Plan Table", 80, 34, 14, [RoomType.Library, RoomType.Hall, RoomType.Office, RoomType.Lobby]),
            Floor("stone_pillar", "Stone Pillar", 26, 84, 10, [RoomType.Lobby, RoomType.Hall, RoomType.Sanctuary, RoomType.Library]),
            Floor("stone_bust", "Stone Bust", 24, 52, 8, [RoomType.Lobby, RoomType.Hall, RoomType.Library, RoomType.Sanctuary, RoomType.Office]),
            Floor("ornate_chest", "Ornate Chest", 42, 28, 12, [RoomType.Library, RoomType.Lobby, RoomType.Hall, RoomType.Office, RoomType.Storage, RoomType.Sanctuary], ContainerKind.Trunk),
            Back("heraldic_banner", "Heraldic Banner", 30, 58, 0, [RoomType.Library, RoomType.Lobby, RoomType.Hall, RoomType.Sanctuary, RoomType.Office, RoomType.Storage], blocks: false, wallHeight: 38),
        ];
    }
}
