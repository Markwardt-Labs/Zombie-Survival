namespace Markwardt.ZombieSurvival;

/// <summary>How one kind of secret looks and plays: the furniture that can hide it, the prompt, and the kind of container whose loot the stash is built from.</summary>
public sealed record SecretVariant(SecretKind Kind, string Prompt, string[] Props, ContainerKind Loot, District? District = null);

/// <summary>Chooses, from the seed, which ordinary buildings hide a stash behind a piece of furniture of their ground floor. It reuses furniture that is already there (a bookcase, a rug, a wall picture, a district machine), so no prop changes and the furnishing of every building stays identical.</summary>
public static class SecretRooms
{
    /// <summary>One building in this many hides a stash.</summary>
    public static readonly int OneIn = 14;

    /// <summary>Gets or sets whether any secrets are planned. Only tests turn it off, to compare a city with and without the pass.</summary>
    public static bool Enabled { get; set; } = true;

    /// <summary>The seconds the key is held to find a stash, before skills shorten it.</summary>
    public static readonly float SearchSeconds = 4f;

    private static readonly SecretVariant[] generic =
    [
        new(SecretKind.Bookcase, "E  Search the wall", ["bookcase", "library_shelf", "card_catalog", "archive_shelf"], ContainerKind.Cabinet),
        new(SecretKind.Rug, "E  Check under the rug", ["rug", "round_rug", "runner_rug"], ContainerKind.Trunk),
        new(SecretKind.Panel, "E  Search the wall", ["picture", "wall_painting_large", "wall_photos", "mounted_antlers", "calendar"], ContainerKind.Drawers),
    ];

    private static readonly Dictionary<District, SecretVariant> districtVariants = new()
    {
        [District.Downtown] = new(SecretKind.Server, "E  Open the server closet", ["server_rack", "monitor_wall", "control_console", "radio_rack", "mixing_desk"], ContainerKind.Desk, District.Downtown),
        [District.Medical] = new(SecretKind.Morgue, "E  Open the morgue drawer", ["specimen_fridge", "pharmacy_fridge", "deep_freezer", "cryo_tank", "freezer_chest"], ContainerKind.Lab, District.Medical),
        [District.Military] = new(SecretKind.Locker, "E  Look behind the poster", ["poster", "wanted_board", "bulletin_board", "world_map", "wall_chart", "wall_banner"], ContainerKind.Armory, District.Military),
        [District.Industrial] = new(SecretKind.Safe, "E  Open the foreman's safe panel", ["breaker_cabinet", "control_cabinet", "fuse_box", "tool_pegboard", "cabinet_heavy", "parts_cabinet"], ContainerKind.Tools, District.Industrial),
        [District.Waterfront] = new(SecretKind.Hatch, "E  Lift the dock hatch", ["doormat", "drop_cloth", "oil_stain", "rug", "runner_rug", "round_rug", "bath_mat"], ContainerKind.Crate, District.Waterfront),
        [District.OldTown] = new(SecretKind.Reliquary, "E  Search behind the altar", ["altar", "pulpit", "church_organ"], ContainerKind.Safe, District.OldTown),
    };

    /// <summary>Gets every variant, the generic ones and the one of each district.</summary>
    public static IEnumerable<SecretVariant> Variants => generic.Concat(districtVariants.Values);

    /// <summary>Returns the variant of a kind.</summary>
    public static SecretVariant VariantOf(SecretKind kind)
        => Variants.First(v => v.Kind == kind);

    /// <summary>Returns the entry of the searched set that tells a building's stash has been found.</summary>
    public static string Key(int building)
        => $"secret:{building}";

    /// <summary>Returns whether a point is in reach of the search spot of a plan.</summary>
    public static bool Reaches(SecretPlan plan, PlacedProp prop, Vector2 point)
        => Math.Abs(plan.Use.X - point.X) <= (prop.Def.Width / 2f) + 8f && Math.Abs(plan.Use.Y - point.Y) <= 16f;

    /// <summary>Returns the secrets of a city: about one building in <see cref="OneIn"/>, never the manor and never a building in <paramref name="excluded"/> (sources, safehouses, survivors, specialists). Each building uses its own random stream, so the choice never depends on any other building.</summary>
    public static List<SecretPlan> Plan(IReadOnlyList<BuildingInfo> buildings, IReadOnlyList<ZoneInfo> zones, int seed, Func<int, District> districtOfStreet, IReadOnlySet<int> excluded)
    {
        List<SecretPlan> plans = [];
        if (!Enabled)
        {
            return plans;
        }

        foreach (BuildingInfo building in buildings.Where(b => !b.IsManor && b.Rooms.Count > 0 && !excluded.Contains(b.Id)).OrderBy(b => b.Id))
        {
            SeededRandom random = SeededRandom.From(seed, 920, building.Id);
            if (!random.Chance(1f / OneIn))
            {
                continue;
            }

            if (Place(building, zones[building.Rooms[0]], districtOfStreet(building.Street), random) is { } plan)
            {
                plans.Add(plan);
            }
        }

        return plans;
    }

    private static SecretPlan? Place(BuildingInfo building, ZoneInfo room, District district, SeededRandom random)
    {
        List<SecretVariant> order = [];
        if (districtVariants.TryGetValue(district, out SecretVariant? special) && random.Chance(0.85f))
        {
            order.Add(special);
        }

        List<SecretVariant> others = [.. generic];
        random.Shuffle(others);
        order.AddRange(others);
        foreach (SecretVariant variant in order)
        {
            List<(PlacedProp Prop, Vector2 Use)> candidates = [];
            foreach (PlacedProp prop in room.Props.Where(p => variant.Props.Contains(p.Def.Id) && Eligible(room, p)))
            {
                Vector2 use = UseOf(prop);
                if (Standable(room, use))
                {
                    candidates.Add((prop, use));
                }
            }

            if (candidates.Count > 0)
            {
                (PlacedProp prop, Vector2 use) = random.Pick(candidates);
                return new SecretPlan { Building = building.Id, Zone = room.Id, PropIndex = prop.Index, Kind = variant.Kind, Use = use, District = district };
            }
        }

        // No fitting furniture: a false wall behind any plain piece of heavy furniture that blocks the wall.
        List<(PlacedProp Prop, Vector2 Use)> plain = [];
        foreach (PlacedProp prop in room.Props.Where(p => p.Def.Placement == PropPlacement.Back && p.Def.Blocks && p.Def.Width >= 28 && Eligible(room, p)))
        {
            Vector2 use = UseOf(prop);
            if (Standable(room, use))
            {
                plain.Add((prop, use));
            }
        }

        if (plain.Count == 0)
        {
            return null;
        }

        (PlacedProp host, Vector2 spot) = random.Pick(plain);
        return new SecretPlan { Building = building.Id, Zone = room.Id, PropIndex = host.Index, Kind = SecretKind.Panel, Use = spot, District = district };
    }

    private static Vector2 UseOf(PlacedProp prop)
        => prop.Def.Placement == PropPlacement.Flat ? new Vector2(prop.X, prop.FootY) : prop.UsePoint;

    private static bool Eligible(ZoneInfo room, PlacedProp prop)
        => !prop.Def.Hiding && !prop.Def.Shelter && !prop.Def.Pushable && prop.Special == 0 && prop.ContainerId < 0 && !prop.Def.Id.StartsWith("manor_", StringComparison.Ordinal) && room.Containers.All(c => c.PropIndex != prop.Index);

    private static bool Standable(ZoneInfo room, Vector2 use)
        => room.CanStand(use) && room.CanStand(use + new Vector2(4f, 0f)) && room.CanStand(use - new Vector2(4f, 0f))
            && room.Gates.All(g => room.Arrival(g).DistanceTo(use) > 70f)
            && room.Doorways.All(d => new Vector2(d.X, d.Y).DistanceTo(use) > 60f)
            && room.Containers.All(c => c.UsePoint.DistanceTo(use) > 44f);
}
