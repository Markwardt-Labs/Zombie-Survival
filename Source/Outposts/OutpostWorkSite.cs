namespace Markwardt.ZombieSurvival;

/// <summary>Where the work of an outpost stands: on the pavement along its own front, at the spot the least scenery covers or crowds. Found from the plan of the city alone, so every machine agrees, and within the front, so two outposts never share ground.</summary>
public static class OutpostWorkSite
{
    /// <summary>The width of ground a work takes.</summary>
    public static readonly float Width = 36f;

    /// <summary>The depth of ground a work takes.</summary>
    public static readonly float Depth = 8f;

    /// <summary>Returns the zone and foot of the work of an outpost, or null when the outpost has no place for one.</summary>
    public static (int Zone, Vector2 Foot)? Of(CityMap city, int outpost)
    {
        if (outpost < 0 || (city.NodeOf(outpost) == null && (outpost >= city.Buildings.Count || city.Buildings[outpost].IsManor)) || MarkerGround.Of(city, outpost) is not { } ground)
        {
            return null;
        }

        ZoneInfo zone = city.Zones[ground.Zone];
        float half = Width / 2f;
        float side = (ground.DoorWidth / 2f) + half + 8f;
        // Underground the ground under a station's own lantern is platform; much below it run the rails.
        bool tunnel = zone.Kind == ZoneKind.Tunnel;
        float top = ground.GroundY + (tunnel ? -12f : ground.Node ? 4f : 20f);
        float bottom = tunnel ? ground.GroundY + 4f : Math.Min(zone.Floor.End.Y - 6f, StreetPlacements.RoadTop - 4f);
        Vector2 flag = ground.Node ? new Vector2(ground.DoorX + 16f, ground.GroundY + 2f) : new Vector2(ground.DoorX + (ground.DoorWidth / 2f) + 14f, ground.GroundY + 24f);
        List<(Vector2 Foot, float Width, float Height)> fronts = Scenery(city, zone);

        // A narrow front with no free ground on it spills a little way past its own walls.
        foreach (float spill in new[] { 0f, 50f, 110f, 220f, 400f })
        {
            float left = Math.Max(zone.Floor.Position.X + half + 8f, ground.Node ? ground.DoorX - 150f - spill : ground.Left + half - spill);
            float right = Math.Min(zone.Floor.End.X - half - 8f, ground.Node ? ground.DoorX + 150f + spill : ground.Right - half + spill);
            Vector2? best = null;
            float least = float.MaxValue;
            for (float x = MathF.Round(left); x <= right; x += 6f)
            {
                if (Math.Abs(x - ground.DoorX) < side)
                {
                    continue;
                }

                for (float y = MathF.Round(top); y <= bottom; y += 6f)
                {
                    Vector2 foot = new(x, y);
                    if (Crowds(foot, flag) || Crowds(foot, ground.KeeperSpot) || !Free(zone, foot))
                    {
                        continue;
                    }

                    // A near spot wins between two that are about as clear.
                    float cost = Covered(fronts, foot) + (Math.Abs(x - ground.DoorX) * 0.5f);
                    if (cost < least)
                    {
                        least = cost;
                        best = foot;
                    }
                }
            }

            if (best is { } found)
            {
                return (ground.Zone, found);
            }
        }

        return null;
    }

    private static bool Crowds(Vector2 foot, Vector2 other)
        => Math.Abs(foot.X - other.X) < (Width / 2f) + 10f && Math.Abs(foot.Y - other.Y) < 20f;

    // What is drawn in the street: its props, less the ones that are not, and the pieces of its vignettes.
    private static List<(Vector2 Foot, float Width, float Height)> Scenery(CityMap city, ZoneInfo zone)
    {
        List<(Vector2 Foot, float Width, float Height)> fronts = ForagePlan.Fronts(zone, city.PlannedEncounters.Where(e => e.Zone == zone.Id));
        HashSet<int> gone = city.HiddenProps(zone);
        List<Vector2> unseen = gone.Select(i => zone.StreetProps[i].Position).ToList();
        fronts.RemoveAll(f => unseen.Contains(f.Foot));
        return fronts;
    }

    // How many pixels of the work other things lie over, counting full what stands in front and less what only stands behind.
    private static float Covered(List<(Vector2 Foot, float Width, float Height)> fronts, Vector2 foot)
    {
        Rect2 work = new(foot.X - (Width / 2f) - 2f, foot.Y - OutpostWorkArt.Height, Width + 4f, OutpostWorkArt.Height);
        float covered = 0f;
        foreach ((Vector2 at, float width, float height) in fronts)
        {
            if (height < 8f)
            {
                continue;
            }

            float share = at.Y >= foot.Y - 2f ? 2f : at.Y >= foot.Y - 26f ? 0.4f : 0.1f;
            // The height of a prop leaves out its depth, which what stands in front also lies over with.
            float tall = at.Y >= foot.Y - 2f ? height + 16f : height;
            covered += work.Intersection(new Rect2(at.X - (width / 2f), at.Y - tall, width, tall)).Area * share;
        }

        return covered;
    }

    private static bool Free(ZoneInfo zone, Vector2 foot)
    {
        float half = Width / 2f;
        for (int i = 0; i < zone.StreetProps.Count; i++)
        {
            StreetProp prop = zone.StreetProps[i];
            if (StreetPropCatalog.TryGet(prop.Id, out StreetPropDef? def) && ColliderRule.MustBlock(def) && Math.Abs(prop.Position.X - foot.X) < (def.FootWidth / 2f) + half && Math.Abs(prop.Position.Y - foot.Y) < (def.FootDepth / 2f) + Depth + 2f)
            {
                return false;
            }
        }

        return zone.Containers.All(c => Math.Abs(c.UsePoint.X - foot.X) >= half + 14f || Math.Abs(c.UsePoint.Y - foot.Y) >= 20f)
            && zone.Gates.All(g => !zone.NearGate(g, foot, half) && !(g.Side.IsHorizontalEdge && Math.Abs(g.Position - foot.X) < g.HalfWidth + half + 4f && Math.Abs(foot.Y - zone.Standing(g).Y) < 32f));
    }
}
