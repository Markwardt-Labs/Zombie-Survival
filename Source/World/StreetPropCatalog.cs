namespace Markwardt.ZombieSurvival;

/// <summary>Every outdoor prop that can be placed along the streets.</summary>
public static partial class StreetPropCatalog
{
    private static readonly Dictionary<string, StreetPropDef> props = Build();

    private static readonly HashSet<string> decals =
    [
        "acid_pool", "blood_pool", "burn_mark", "drag_blood", "drip_decal", "flood_reflect", "flood_water", "glass_shards", "leaf_drift", "manhole",
        "paper_litter", "puddle", "rubble_scatter", "sewer_grate", "skid_marks", "underpass_flood",
    ];

    /// <summary>Gets how far apart two clocks of a street must stand to both be drawn as clocks.</summary>
    public static float ClockSpacing { get; } = 340f;

    /// <summary>Gets the ids of the props that lie flat on the ground.</summary>
    public static IReadOnlyCollection<string> Decals => decals;

    /// <summary>Returns whether a prop lies flat on the ground, so it is drawn beneath everyone whichever side of it they stand.</summary>
    public static bool IsDecal(string id)
        => decals.Contains(id);

    /// <summary>Gets all outdoor props.</summary>
    public static IReadOnlyCollection<StreetPropDef> All => props.Values;

    /// <summary>Looks a prop up by id without failing when it does not exist.</summary>
    public static bool TryGet(string id, [NotNullWhen(true)] out StreetPropDef? def)
        => props.TryGetValue(id, out def);

    /// <summary>Looks a prop up by id.</summary>
    public static StreetPropDef Get(string id)
        => props[id];

    /// <summary>Returns the indices of the tags and pipe runs of a tunnel wall that would be painted over an earlier one. They are left unpainted rather than taken out of the zone, since saves know props by their index.</summary>
    public static HashSet<int> Overpainted(IReadOnlyList<StreetProp> props)
    {
        HashSet<int> hidden = [];
        List<StreetProp> shown = [];
        for (int i = 0; i < props.Count; i++)
        {
            StreetProp piece = props[i];
            if (piece.Id is not ("tunnel_graffiti" or "pipe_bundle"))
            {
                continue;
            }

            if (shown.Any(other => Math.Abs(other.Position.X - piece.Position.X) < (Get(other.Id).Width + Get(piece.Id).Width) / 2f))
            {
                hidden.Add(i);
            }
            else
            {
                shown.Add(piece);
            }
        }

        return hidden;
    }

    private static Dictionary<string, StreetPropDef> Build()
    {
        List<StreetPropDef> list =
        [
            New("lamp_post", 14, 78, 12, 6),
            New("bench", 44, 26, 42, 10),
            New("hydrant", 14, 22, 13, 8),
            New("trash_can", 16, 24, 12, 8),
            New("dumpster", 56, 40, 54, 14, any: true),
            New("mailbox", 16, 30, 12, 8),
            New("bus_stop", 80, 62, 76, 10),
            New("car_sedan", 92, 42, 92, 18, road: true),
            New("car_van", 104, 54, 104, 20, road: true),
            New("car_wreck", 92, 38, 92, 18, road: true),
            New("truck", 128, 64, 128, 22, road: true),
            New("barricade_wood", 60, 34, 58, 10, road: true),
            New("barricade_sandbags", 56, 28, 56, 12, any: true),
            New("cone", 12, 16, 11, 6, any: true),
            New("debris", 36, 14, 36, 8, any: true),
            New("stop_sign", 14, 56, 8, 6),
            New("news_box", 16, 28, 13, 8),
            New("phone_booth", 22, 56, 18, 10),
            New("planter", 28, 26, 24, 10),
            New("fence_chain", 48, 36, 48, 6),
            New("crate_pile", 40, 30, 40, 12, any: true),

            // Shelters and large structures.
            New("porta_potty", 26, 56, 24, 12),
            New("shipping_container", 150, 62, 148, 22, road: true),
            New("scaffolding", 80, 84, 80, 8),
            New("stall_abandoned", 70, 56, 64, 12),
            New("graffiti_wall", 70, 50, 68, 6),
            New("tent", 70, 48, 70, 14),
            New("concrete_barrier", 66, 30, 62, 12, road: true),
            New("burned_car", 92, 40, 90, 18, road: true),
            New("newsstand", 60, 58, 54, 12),

            // Sidewalk furniture and fittings.
            New("bench_wood", 52, 30, 52, 10),
            New("street_vending", 30, 56, 28, 10),
            New("street_sign", 16, 64, 9, 6),
            New("parking_meter", 10, 34, 6, 5),
            New("flower_pots", 30, 20, 30, 8),
            New("awning_table", 56, 50, 36, 10),
            New("utility_box", 24, 34, 24, 10),
            New("cable_spool", 30, 30, 30, 10),
            New("bollard", 10, 20, 8, 6),
            New("road_sign", 30, 56, 12, 6, road: true),
            New("ladder_st", 20, 60, 20, 4),
            New("fire_barrel", 22, 34, 17, 8, any: true),
            New("barrels_st", 34, 30, 32, 10, any: true),
            New("tire_pile", 34, 22, 34, 10, any: true),
            New("pallets_st", 48, 22, 48, 8, any: true),
            New("trash_heap", 56, 28, 54, 10),

            // Litter and clutter that never blocks the way.
            New("bike_rack", 40, 22, 40, 6),
            New("bicycle", 36, 24, 36, 4),
            New("bike_wreck", 34, 14, 34, 4, any: true),
            New("cart_street", 30, 28, 24, 6, any: true),
            New("scooter", 26, 26, 26, 4),
            New("trash_bags", 28, 18, 28, 6, any: true),
            New("boxes_st", 36, 22, 34, 8, any: true),
            New("suitcase_st", 22, 16, 20, 4, any: true),
            New("stroller", 24, 30, 22, 4, any: true),
            New("mattress_st", 52, 14, 48, 4, blocks: false, any: true),

            // Flat decals on the ground.
            New("puddle", 44, 10, 10, 0, blocks: false, any: true),
            New("manhole", 30, 12, 10, 0, blocks: false, road: true),
            New("blood_pool", 36, 10, 10, 0, blocks: false, any: true),
            New("skid_marks", 60, 8, 10, 0, blocks: false, road: true),

            // Props of the planned districts and their tunnels.
            New("rubble_heap", 150, 112, 146, 12, any: true),
            New("collapsed_front", 96, 70, 90, 10),
            New("pipe_run", 130, 44, 120, 8),
            New("razor_fence", 110, 38, 108, 6),
            New("boat_hull", 120, 46, 118, 12, road: true),
            New("statue_stone", 30, 84, 26, 8),
            New("gas_lamp", 14, 84, 9, 6),
            New("smoke_plume", 44, 110, 10, 4, blocks: false),
            New("tunnel_pillar", 22, 100, 22, 8, any: true),
            New("train_wreck", 190, 70, 182, 14, any: true),
            New("sewer_nest", 50, 36, 48, 10, any: true),
            New("bone_pile", 40, 22, 40, 6, any: true),
            New("flood_water", 80, 12, 10, 0, blocks: false, any: true),
        ];
        list.AddRange(Districts());
        list.AddRange(Containers());
        list.AddRange(Roofs());
        list.AddRange(Ends());
        list.AddRange(Variety());
        list.AddRange(Third());
        list.AddRange(Fourth());
        list.AddRange(Sixth());
        list.AddRange(Seventh());
        list.AddRange(Eighth());
        list.AddRange(Ninth());
        list.AddRange(Eleventh());
        list.AddRange(Lairs());
        list.AddRange(EleventhVehicles());
        list.AddRange(Underground());
        return list.ToDictionary(p => p.Id);
    }

    /// <summary>Returns what a placed prop is drawn as. A city street has one public clock within sight: a further one the plan put close by is painted as a direction post, which stands on the same foot. Only the picture changes; the prop and what it blocks stay.</summary>
    public static string DrawnId(IReadOnlyList<StreetProp> props, int index)
    {
        StreetProp prop = props[index];
        if (!IsClock(prop.Id))
        {
            return prop.Id;
        }

        for (int i = 0; i < index; i++)
        {
            if (IsClock(props[i].Id) && Math.Abs(props[i].Position.X - prop.Position.X) < ClockSpacing)
            {
                return "direction_post";
            }
        }

        return prop.Id;
    }

    private static bool IsClock(string id)
        => id is "street_clock" or "clock_pillar";

    private static StreetPropDef New(string id, int width, int height, int footWidth, int footDepth, bool blocks = true, bool road = false, bool any = false)
        => new() { Id = id, Width = width, Height = height, FootWidth = footWidth, FootDepth = footDepth, Blocks = blocks, Placement = any ? StreetPlacement.Any : road ? StreetPlacement.Road : StreetPlacement.Sidewalk };
}
