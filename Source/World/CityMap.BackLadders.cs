namespace Markwardt.ZombieSurvival;

public sealed partial class CityMap
{
    /// <summary>The share of roofs with a street behind their building that try for a ladder down the back wall; many find no clear spot.</summary>
    public static readonly float BackLadderChance = 0.65f;

    private static readonly float backLadderSpacing = 110f;

    private static readonly float backLadderHutSpacing = 96f;

    // The places tried along the back wall, as shares of its width.
    private static readonly float[] backLadderPlaces = [0.5f, 0.46f, 0.54f, 0.42f, 0.58f, 0.38f, 0.62f, 0.34f, 0.66f, 0.3f, 0.7f, 0.26f, 0.74f, 0.22f, 0.78f, 0.18f, 0.82f, 0.14f, 0.86f, 0.1f, 0.9f];

    /// <summary>Hangs a ladder on the back of some buildings, from the roof down to the bottom edge of the street above. It runs after every other pass, from a random of its own, and only takes spots that are already clear, so nothing else in the city moves and the ids of the other gates (which saved doors are kept by) stay as they were.</summary>
    private void AddBackLadders()
    {
        foreach (BuildingInfo building in Buildings.Where(b => b.HasRoof && !b.IsManor && b.Street > 0 && b.Street < StreetCount))
        {
            SeededRandom random = SeededRandom.From(building.Seed, 29);
            if (!random.Chance(BackLadderChance))
            {
                continue;
            }

            ZoneInfo street = Zones[building.Street - 1];
            ZoneInfo roof = Zones[building.Roof];
            NavGrid grid = new(roof);
            float left = building.CenterX - (building.WallWidth / 2f);
            int first = random.Int(0, backLadderPlaces.Length);
            for (int i = 0; i < backLadderPlaces.Length; i++)
            {
                float place = backLadderPlaces[(i + first) % backLadderPlaces.Length];
                float streetX = MathF.Round(left + (place * building.WallWidth));
                float roofX = MathF.Round(Math.Clamp(place * roof.Width, 90f, roof.Width - 90f));
                if (FitsBackLadderFoot(street, streetX) && FitsBackLadderTop(roof, grid, roofX))
                {
                    Connect(street, GateSide.South, streetX, roof, roofX, GateKind.BackLadder, InteriorGenerator.LadderHalfWidth, false, building.Id);
                    break;
                }
            }
        }

        routes.Clear();
    }

    // The foot stands at the bottom edge of the street above: away from the other openings of that edge, with a straight way from the walking lane, and keeping what every gate keeps clear of itself.
    private static bool FitsBackLadderFoot(ZoneInfo street, float x)
    {
        if (x < 260f || x > street.Width - 260f || street.Gates.Any(g => g.Side == GateSide.South && Math.Abs(g.Position - x) <= backLadderSpacing))
        {
            return false;
        }

        float edge = street.Floor.End.Y;
        return street.CanStandBody(new Vector2(x, edge - 3f), true)
            && street.CanStandBody(new Vector2(x, edge - 17f), true)
            && street.LineClear(new Vector2(x, edge - 17f), new Vector2(x, LaneY), true)
            && !street.StreetProps.Any(p => CrowdsGate(p, x))
            && !street.StreetProps.Any(p => p.Position.Y > edge - 18f && StreetPropCatalog.Get(p.Id).FootDepth > 0 && Math.Abs(p.Position.X - x) < (StreetPropCatalog.Get(p.Id).Width / 2f) + 16f);
    }

    // A container of its own keeps well off to the side of a gate, and nothing solid along the back of the street stands across one.
    private static bool CrowdsGate(StreetProp prop, float x)
    {
        StreetPropDef def = StreetPropCatalog.Get(prop.Id);
        if (!def.Blocks)
        {
            return false;
        }

        if (StreetContainers.DedicatedIds.Contains(prop.Id) && Math.Abs(prop.Position.X - x) < (def.FootWidth / 2f) + 38f)
        {
            return true;
        }

        Rect2 solid = Colliders.Of(def, prop.Position);
        return prop.Position.Y < LaneY && x > solid.Position.X - 12f && x < solid.End.X + 12f;
    }

    // The top is in the back parapet of the roof: clear of the stair hut and of what stands along the back, and in the part of the roof one can walk to.
    private static bool FitsBackLadderTop(ZoneInfo roof, NavGrid grid, float x)
    {
        if (roof.Gates.Any(g => g.Side == GateSide.North && Math.Abs(g.Position - x) < backLadderHutSpacing))
        {
            return false;
        }

        float back = roof.Floor.Position.Y;
        Vector2 arrival = new(x, back + 17f);
        if (!roof.CanStandBody(new Vector2(x, back + 3f), true) || !roof.CanStandBody(arrival, true)
            || roof.StreetProps.Any(p => p.Position.Y < back + 64f && StreetPropCatalog.Get(p.Id).FootDepth > 0 && Math.Abs(p.Position.X - x) < (StreetPropCatalog.Get(p.Id).Width / 2f) + 16f))
        {
            return false;
        }

        return roof.Gates.All(g => grid.Region(roof.Arrival(g)) == grid.Region(arrival));
    }
}
