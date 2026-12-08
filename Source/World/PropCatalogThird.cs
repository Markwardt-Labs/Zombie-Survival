namespace Markwardt.ZombieSurvival;

public static partial class PropCatalog
{
    /// <summary>Gets the ids of the interior props the third round added: theater seats and curtain, bank vault boxes, warehouse racks, a restaurant kitchen line, police furniture, bar stools and a study table.</summary>
    public static IReadOnlyList<string> ThirdIds { get; } =
    [
        "theater_seats", "stage_curtain", "vault_boxes", "vault_trolley", "pallet_rack_tall", "kitchen_line", "interrogation_table", "evidence_shelf", "bar_stools", "study_table",
    ];

    private static IEnumerable<PropDef> Third()
        =>
        [
            Floor("theater_seats", "Theater Seats", 72, 34, 12, [RoomType.Hall]),
            Back("stage_curtain", "Stage Curtain", 70, 64, 0, [RoomType.Hall, RoomType.Bar], blocks: false, wallHeight: 32),
            Back("vault_boxes", "Safe Deposit Boxes", 64, 46, 0, [RoomType.Vault, RoomType.Lobby], blocks: false, wallHeight: 40),
            Floor("vault_trolley", "Cash Cart", 36, 32, 8, [RoomType.Vault]),
            Floor("pallet_rack_tall", "Pallet Rack", 68, 62, 12, [RoomType.Storage, RoomType.Workshop]),
            Back("kitchen_line", "Kitchen Line", 78, 46, 14, [RoomType.Kitchen]),
            Floor("interrogation_table", "Interrogation Table", 50, 30, 10, [RoomType.Office, RoomType.Cell]),
            Back("evidence_shelf", "Evidence Shelf", 54, 52, 0, [RoomType.Storage, RoomType.Office], blocks: false, wallHeight: 40),
            Floor("bar_stools", "Bar Stools", 54, 30, 8, [RoomType.Bar]),
            Floor("study_table", "Reading Table", 66, 34, 12, [RoomType.Library]),
        ];
}
