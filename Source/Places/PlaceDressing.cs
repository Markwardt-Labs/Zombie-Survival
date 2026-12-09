namespace Markwardt.ZombieSurvival;

/// <summary>Gives each special place a few pieces of set dressing of its own on the back wall and floor of the room the character stands in: banners, maps, bundles of herbs, tools, a rug. Then <see cref="PlaceHomeFitter"/> adds the home of the survivors, so the place looks lived in and fortified, and plans where the extra residents stand. Nothing here covers a door or a gate, cuts the floor in two, or moves any other prop.</summary>
public static class PlaceDressing
{
    private static readonly Dictionary<string, string[]> walls = new()
    {
        ["kitchen"] = ["copper_pot_rail", "spice_rack", "herb_bundles"],
        ["seeds"] = ["herb_bundles", "shop_sign_wall", "tool_board"],
        ["round"] = ["cloth_pennant", "shop_sign_wall"],
        ["arms"] = ["cloth_pennant", "wall_map", "antler_mount"],
        ["clinic"] = ["planning_board", "org_chart"],
        ["seams"] = ["cloth_pennant", "shop_sign_wall"],
        ["reading"] = ["wall_map", "clock_gear_wall"],
        ["sparks"] = ["tool_board", "clock_gear_wall"],
        ["charts"] = ["wall_map", "planning_board"],
        ["backroom"] = ["shop_sign_wall", "cloth_pennant"],
        ["surplus"] = ["cloth_pennant", "wall_map", "tool_board"],
        ["chandlery"] = ["net_hanging", "wall_map", "shop_sign_wall"],
        ["locksmith"] = ["room_key_rack", "tool_board"],
        ["lamps"] = ["clock_gear_wall", "shop_sign_wall"],
        ["fletcher"] = ["antler_mount", "tool_board"],
        ["bitterleaf"] = ["herb_bundles", "shop_sign_wall"],
        ["cutlery"] = ["copper_pot_rail", "tool_board"],
        ["teahouse"] = ["herb_bundles", "cloth_pennant"],
        ["netloft"] = ["net_hanging", "net_hanging"],
        ["paws"] = ["shop_sign_wall", "cloth_pennant"],
        ["post"] = ["room_key_rack", "wall_map"],
        ["hall"] = ["cloth_pennant", "planning_board", "wall_map"],
        ["salvage"] = ["tool_board", "clock_gear_wall"],
        ["ferry"] = ["net_hanging", "wall_map"],
        ["sanctuary"] = ["cloth_pennant", "herb_bundles", "cloth_pennant"],
        ["hollow"] = ["antler_mount", "herb_bundles"],
        ["weaver"] = ["cloth_pennant", "shop_sign_wall"],
        ["smokehouse"] = ["herb_bundles", "antler_mount"],
        ["cidery"] = ["shop_sign_wall", "copper_pot_rail"],
        ["apothecary"] = ["herb_bundles", "spice_rack"],
        ["armorer"] = ["tool_board", "cloth_pennant"],
        ["farrier"] = ["tool_board", "antler_mount"],
        ["greengrocer"] = ["herb_bundles", "shop_sign_wall"],
        ["butcher"] = ["tool_board", "copper_pot_rail"],
        ["outfitter"] = ["wall_map", "cloth_pennant"],
        ["healer"] = ["herb_bundles", "spice_rack"],
        ["cookhouse"] = ["copper_pot_rail", "spice_rack"],
        ["rider"] = ["tool_board", "shop_sign_wall"],
        ["apiary"] = ["herb_bundles", "wall_map"],
        ["cobbler"] = ["tool_board", "shop_sign_wall"],
        ["mill"] = ["clock_gear_wall", "tool_board"],
        ["tinsmith"] = ["copper_pot_rail", "tool_board"],
    };

    private static readonly HashSet<string> rugs = ["kitchen", "teahouse", "weaver", "hall", "sanctuary", "hollow", "reading", "charts", "post", "clinic", "arms", "round"];

    /// <summary>Gets the keys of the places that have set dressing of their own.</summary>
    public static IEnumerable<string> Keys
        => walls.Keys;

    /// <summary>Gets the ids of the wall pieces a place has, or none for a place without any.</summary>
    public static IReadOnlyList<string> WallsOf(string key)
        => walls.GetValueOrDefault(key) ?? [];

    /// <summary>Returns whether a place gets a rug.</summary>
    public static bool HasRug(string key)
        => rugs.Contains(key);

    /// <summary>Adds the dressing of every plan to the room its character stands in, at the end of the room's props, from a stream of its own so the same world gets the same pieces on every peer.</summary>
    public static void Apply(IEnumerable<SpecialPlan> plans, IReadOnlyList<ZoneInfo> zones, int seed)
    {
        foreach (SpecialPlan plan in plans)
        {
            if (plan.Zone < 0 || plan.Zone >= zones.Count)
            {
                continue;
            }

            ZoneInfo room = zones[plan.Zone];
            RoomSection? section = room.SectionAt(plan.Position.X, plan.Position.Y);
            if (section == null)
            {
                continue;
            }

            if (section.Row == 0 && walls.TryGetValue(plan.Location.Key, out string[]? ids))
            {
                SeededRandom random = SeededRandom.From(seed, 6720, plan.Location.Id);
                foreach (string id in ids)
                {
                    if (PropCatalog.TryGet(id, out PropDef? def))
                    {
                        AddWall(room, section, def, random);
                    }
                }

                if (rugs.Contains(plan.Location.Key) && PropCatalog.TryGet("woven_rug", out PropDef? rug))
                {
                    AddRug(room, section, rug, plan.Position, random);
                }
            }

            // The home comes last, so no piece of the older dressing or the furnishing moves.
            PlaceHomeFitter.Fit(plan, room, seed);
            plan.Hands.Clear();
            plan.Hands.AddRange(PlaceHomeFitter.PlanHands(plan, room, seed));
        }
    }

    private static void AddWall(ZoneInfo room, RoomSection section, PropDef def, SeededRandom random)
    {
        float low = section.X0 + 38f + (def.Width / 2f);
        float high = section.X1 - 38f - (def.Width / 2f);
        if (high < low)
        {
            return;
        }

        for (int attempt = 0; attempt < 16; attempt++)
        {
            float x = MathF.Round(random.Range(low, high));
            if (Clear(room, def, x))
            {
                room.Props.Add(new PlacedProp { Def = def, Index = room.Props.Count, X = x, FootY = ZoneInfo.FloorTop, Seed = random.Int(1, 1000000), Flip = random.Chance(0.5f), UsePoint = new Vector2(x, ZoneInfo.FloorTop + 12f) });
                return;
            }
        }
    }

    private static bool Clear(ZoneInfo room, PropDef def, float x)
    {
        float half = def.Width / 2f;
        bool onWindow = room.Windows.Any(w => w.Side == GateSide.North && Math.Abs(w.Position - x) < half + (w.Width / 2f) + 10f);
        bool onGate = room.Gates.Any(g => g.Side == GateSide.North && Math.Abs(g.Position - x) < half + g.HalfWidth + 10f);
        bool onWall = room.Props.Any(p => p.Def.Placement == PropPlacement.Wall && Math.Abs(p.X - x) < half + (p.Def.Width / 2f) + 10f);
        bool onTall = room.Props.Any(p => p.Def.Placement == PropPlacement.Back && p.Def.Blocks && p.Def.Height > 56 && Math.Abs(p.X - x) < half + (p.Def.Width / 2f));
        return !onWindow && !onGate && !onWall && !onTall;
    }

    private static void AddRug(ZoneInfo room, RoomSection section, PropDef rug, Vector2 spot, SeededRandom random)
    {
        float y = Math.Clamp(spot.Y - 16f, room.Floor.Position.Y + 20f, room.Floor.End.Y - 14f);
        foreach (float dx in new[] { 0f, -40f, 40f, -80f, 80f })
        {
            float x = MathF.Round(Math.Clamp(spot.X + dx, section.X0 + 46f + (rug.Width / 2f), Math.Max(section.X0 + 47f + (rug.Width / 2f), section.X1 - 46f - (rug.Width / 2f))));
            Rect2 footprint = new(x - (rug.Width / 2f), y - 8f, rug.Width, 16f);
            if (room.Blockers.Any(b => b.Intersects(footprint)))
            {
                continue;
            }

            room.Props.Add(new PlacedProp { Def = rug, Index = room.Props.Count, X = x, FootY = MathF.Round(y), Seed = random.Int(1, 1000000), Flip = random.Chance(0.5f), UsePoint = new Vector2(x, y) });
            return;
        }
    }
}
