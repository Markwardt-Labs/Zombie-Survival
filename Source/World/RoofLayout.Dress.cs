namespace Markwardt.ZombieSurvival;

public static partial class RoofLayout
{
    /// <summary>
    /// Adds the round thirteen dressing of a roof from a random of its own, after the ordinary furnishing and the searchable pieces: a helipad and a crashed helicopter on the hospital, a radar dish on military buildings, skylights on warehouses, dishes and a clothes line on apartment blocks,
    /// a blank sign frame on hotels, a flagpole on schools, and on any roof now and then a survivor's sandbag nest, a brazier, rain barrels or a wind turbine. The pass is taken back whole when it would cut a gate or a searchable piece off from the stair.
    /// </summary>
    public static void Dress(ZoneInfo roof, SeededRandom random, BuildingType type)
    {
        Rect2 floor = roof.Floor;
        List<Rect2> keep = [];
        foreach (GateInfo gate in roof.Gates)
        {
            keep.Add(gate.Side == GateSide.North
                ? new Rect2(gate.Position - 64f, floor.Position.Y, 128f, 74f)
                : new Rect2(gate.Position - 56f, floor.End.Y - 72f, 112f, 74f));
        }

        float lane = floor.Position.Y + (floor.Size.Y * 0.5f);
        Rect2 band = new(floor.Position.X, lane - 18f, floor.Size.X, 36f);
        Placer placer = new(roof, random, keep, band);
        int props = roof.StreetProps.Count;
        int blockers = roof.Blockers.Count;
        switch (type)
        {
            case BuildingType.Hospital:
                placer.Place("roof_helipad");
                placer.Place("roof_heli_wreck");
                break;
            case BuildingType.Armory or BuildingType.Barracks or BuildingType.CivilDefense:
                placer.Place("roof_radar");
                break;
            case BuildingType.Warehouse:
                placer.Place("roof_skylight_row");
                break;
            case BuildingType.Apartments or BuildingType.Tenement or BuildingType.Brownstone:
                placer.Place("roof_dish_array");
                placer.Place("roof_clothesline");
                break;
            case BuildingType.Hotel:
                placer.Place("roof_hotel_frame");
                break;
            case BuildingType.School:
                placer.Place("roof_flagpole");
                break;
        }

        float roll = random.Float();
        if (roll < 0.14f)
        {
            placer.Place("roof_sniper_nest");
        }
        else if (roll < 0.3f)
        {
            placer.Place("roof_barrels");
        }
        else if (roll < 0.4f)
        {
            placer.Place("roof_brazier");
        }
        else if (roll < 0.47f)
        {
            placer.Place("roof_turbine");
        }

        if (roof.StreetProps.Count > props && !StillConnected(roof))
        {
            roof.StreetProps.RemoveRange(props, roof.StreetProps.Count - props);
            roof.Blockers.RemoveRange(blockers, roof.Blockers.Count - blockers);
        }
    }

    // Every gate and every searchable piece must still lie in the one region that the stair reaches.
    private static bool StillConnected(ZoneInfo roof)
    {
        Vector2 anchor = roof.Gates.Count > 0 ? roof.Standing(roof.Gates[0]) + (roof.Gates[0].Side.Inward * 6f) : roof.Floor.GetCenter();
        NavGrid grid = new(roof);
        int main = grid.Region(anchor);
        return roof.Containers.All(c => grid.Region(c.UsePoint) == main) && roof.Gates.All(g => grid.Region(roof.Standing(g) + (g.Side.Inward * 6f)) == main);
    }
}
