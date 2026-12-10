namespace Markwardt.ZombieSurvival;

public static partial class RoofLayout
{
    private static readonly (string Id, float Weight)[] settled =
    [
        ("roof_solar", 1.4f), ("roof_duct", 1.6f), ("roof_garden", 1f), ("roof_coop", 0.8f), ("roof_grill", 1f),
        ("roof_lounge", 1f), ("roof_pipes", 1.8f), ("roof_lean_to", 0.8f), ("roof_tyres", 0.8f),
    ];

    /// <summary>
    /// Adds the signs of life of a roof from a random of its own after all older dressing: solar panels, ducting, planters, coops, barbecues, deck chairs, flues, lean tos and signal pyres, no kind twice on one roof.
    /// A piece that would cut a gate or a searchable piece off from the stair is taken back.
    /// </summary>
    public static void Settle(ZoneInfo roof, SeededRandom random)
    {
        Rect2 floor = roof.Floor;
        List<Rect2> keep = [];
        foreach (GateInfo gate in roof.Gates)
        {
            keep.Add(gate.Side == GateSide.North
                ? new Rect2(gate.Position - 64f, floor.Position.Y, 128f, 74f)
                : new Rect2(gate.Position - 56f, floor.End.Y - 72f, 112f, 74f));
        }

        // The flat dressing of the passes before is kept clear too, so nothing stands on a helipad or a bedroll.
        foreach (StreetProp prop in roof.StreetProps)
        {
            StreetPropDef def = StreetPropCatalog.Get(prop.Id);
            if (!def.Blocks)
            {
                keep.Add(new Rect2(prop.Position.X - (def.Width / 2f), prop.Position.Y - def.Height, def.Width, def.Height));
            }
        }

        float lane = floor.Position.Y + (floor.Size.Y * 0.5f);
        Rect2 band = new(floor.Position.X, lane - 18f, floor.Size.X, 36f);
        Placer placer = new(roof, random, keep, band);
        List<(string Id, float Weight)> left = [.. settled];
        int wanted = 2 + (int)(floor.Size.X * floor.Size.Y / 70000f) + random.Int(0, 2);
        for (int i = 0; i < wanted && left.Count > 0; i++)
        {
            int pick = random.Weighted(left.Select(s => s.Weight).ToList());
            string id = left[pick].Id;
            left.RemoveAt(pick);
            int props = roof.StreetProps.Count;
            int blockers = roof.Blockers.Count;
            placer.Place(id);
            if (roof.StreetProps.Count > props && !StillConnected(roof))
            {
                roof.StreetProps.RemoveRange(props, roof.StreetProps.Count - props);
                roof.Blockers.RemoveRange(blockers, roof.Blockers.Count - blockers);
            }
        }
    }
}
