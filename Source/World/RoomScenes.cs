namespace Markwardt.ZombieSurvival;

/// <summary>A room scene planned for a floor: which piece stands where.</summary>
/// <param name="Zone">The floor.</param>
/// <param name="Prop">The id of the scene (<see cref="PropCatalog.SceneIds"/>).</param>
/// <param name="X">The x of its middle.</param>
/// <param name="FootY">The y it stands on.</param>
/// <param name="Seed">The seed of its colours.</param>
/// <param name="Flip">Whether it is drawn mirrored.</param>
public sealed record RoomScene(int Zone, string Prop, float X, float FootY, int Seed, bool Flip);

/// <summary>
/// The pure, seeded plan of the scenes of the rooms: here and there a floor holds one thing that tells what happened in it, a dinner nobody finished, a card game, a sickbed, a desk where somebody listened to the radio.
/// A floor gets at most one (two on a very wide one), from a stream of its own after everything else is furnished, so no older piece moves and no saved index changes. A scene only goes where it stands clear of every blocker, gate, doorway and use point with room to walk all round it, so it never cuts a route.
/// </summary>
public static class RoomScenes
{
    /// <summary>The share of floors that get a scene.</summary>
    public static readonly float Chance = 0.6f;

    /// <summary>The width from which a floor may get a second scene.</summary>
    public static readonly float WideFloor = 1500f;

    private static readonly float sideLane = 24f;

    private static readonly float depthLane = 14f;

    private static readonly float backClear = 58f;

    /// <summary>Plans the scenes of every floor of the buildings that are not left out (homes, safehouses and the like keep their own look). Pure: the zones are not changed.</summary>
    public static IReadOnlyList<RoomScene> Plan(IReadOnlyList<BuildingInfo> buildings, IReadOnlyList<ZoneInfo> zones, int seed, IReadOnlySet<int> excluded)
    {
        List<RoomScene> plans = [];
        Dictionary<string, int> used = PropCatalog.SceneIds.ToDictionary(id => id, _ => 0);
        foreach (BuildingInfo building in buildings.Where(b => !b.IsManor && !excluded.Contains(b.Id)).OrderBy(b => b.Id))
        {
            foreach (int id in building.Rooms)
            {
                ZoneInfo floor = zones[id];
                SeededRandom random = SeededRandom.From(seed, 9840, floor.Id);
                if (!floor.IsRoom || !random.Chance(Chance))
                {
                    continue;
                }

                int wanted = floor.Width >= WideFloor && random.Chance(0.4f) ? 2 : 1;
                List<Rect2> taken = [];
                for (int i = 0; i < wanted; i++)
                {
                    if (PlanOne(floor, random, used, taken) is { } plan)
                    {
                        plans.Add(plan);
                    }
                }
            }
        }

        return plans;
    }

    /// <summary>Puts the planned scenes into their floors, each after every other piece, and makes them stop people.</summary>
    public static void Apply(IReadOnlyList<ZoneInfo> zones, IReadOnlyList<RoomScene> plans)
    {
        foreach (RoomScene plan in plans)
        {
            ZoneInfo floor = zones[plan.Zone];
            PropDef def = PropCatalog.Get(plan.Prop);
            floor.Props.Add(new PlacedProp { Def = def, Index = floor.Props.Count, X = plan.X, FootY = plan.FootY, Seed = plan.Seed, Flip = plan.Flip, UsePoint = new Vector2(plan.X, Math.Min(plan.FootY + 12f, floor.Floor.End.Y - 2f)) });
            floor.Blockers.Add(Colliders.Of(def, plan.X, plan.FootY));
        }
    }

    /// <summary>Takes the scenes of one building out of the way, so they stop nobody, or puts them back. The pieces stay in their floors, since saves count props by index. Call it only when the state changes.</summary>
    public static void SetStowed(IReadOnlyList<ZoneInfo> zones, IReadOnlyList<RoomScene> plans, int building, bool stowed)
    {
        foreach (RoomScene plan in plans.Where(p => zones[p.Zone].BuildingId == building))
        {
            Rect2 body = Colliders.Of(PropCatalog.Get(plan.Prop), plan.X, plan.FootY);
            if (stowed)
            {
                zones[plan.Zone].Blockers.Remove(body);
            }
            else
            {
                zones[plan.Zone].Blockers.Add(body);
            }
        }
    }

    // The scene used least so far in the city goes first, so every kind turns up.
    private static RoomScene? PlanOne(ZoneInfo floor, SeededRandom random, Dictionary<string, int> used, List<Rect2> taken)
    {
        List<(string Id, RoomSection Section, float Order)> choices = [];
        foreach (RoomSection section in floor.Sections)
        {
            foreach (string id in PropCatalog.SceneIds)
            {
                if (PropCatalog.Get(id).Rooms.Contains(section.Type))
                {
                    choices.Add((id, section, used[id] + (random.Float() * 1.5f)));
                }
            }
        }

        int tried = 0;
        foreach ((string id, RoomSection section, _) in choices.OrderBy(c => c.Order))
        {
            if (++tried > 12)
            {
                return null;
            }

            PropDef def = PropCatalog.Get(id);
            float left = section.X0 + ZoneInfo.SideWall + sideLane + (def.Width / 2f);
            float right = section.X1 - ZoneInfo.SideWall - sideLane - (def.Width / 2f);
            float top = Math.Max(section.Y0, ZoneInfo.FloorTop) + backClear;
            float bottom = Math.Min(section.Y1 - ZoneInfo.FrontWall, floor.Floor.End.Y) - depthLane - Colliders.FrontMargin;
            if (right < left || bottom < top)
            {
                continue;
            }

            for (int attempt = 0; attempt < 8; attempt++)
            {
                float x = MathF.Round(random.Range(left, right));
                float footY = MathF.Round(random.Range(top, bottom));
                if (!Fits(floor, def, x, footY, taken))
                {
                    continue;
                }

                used[id]++;
                taken.Add(Colliders.Of(def, x, footY));
                return new RoomScene(floor.Id, id, x, footY, random.Int(1, 1000000), random.Chance(0.5f) && PropLettering.CanFlipRoom(id));
            }
        }

        return null;
    }

    // A piece that stands in front and reaches up over the picture, even from the room in front, would hide the scene; one just behind would be hidden by it.
    private static bool Hides(PlacedProp prop, float footY, Rect2 drawn)
    {
        Rect2 other = new(prop.X - (prop.Def.Width / 2f), prop.FootY - prop.Def.Height, prop.Def.Width, prop.Def.Height);
        return (prop.FootY > footY || footY - prop.FootY < 30f) && other.Intersects(drawn);
    }

    private static bool Fits(ZoneInfo floor, PropDef def, float x, float footY, List<Rect2> taken)
    {
        Rect2 body = Colliders.Of(def, x, footY);
        Rect2 clear = body.GrowIndividual(sideLane, depthLane, sideLane, depthLane);
        Rect2 drawn = new(x - (def.Width / 2f), footY - def.Height, def.Width, def.Height);
        return !floor.Blockers.Any(b => clear.Intersects(b))
            && !taken.Any(t => clear.Intersects(t))
            && !floor.Gates.Any(g => floor.Arrival(g).DistanceTo(new Vector2(x, footY)) < (def.Width / 2f) + 56f)
            && !floor.Doorways.Any(d => clear.Grow(18f).Intersects(d.Block))
            && !floor.Containers.Any(c => clear.HasPoint(floor.Props[c.PropIndex].UsePoint))
            && !floor.Props.Any(p => p.Def.Placement == PropPlacement.Flat && new Rect2(p.X - (p.Def.Width / 2f), p.FootY - (p.Def.Height / 2f), p.Def.Width, p.Def.Height).Intersects(drawn.Grow(-4f)))
            && !floor.Props.Any(p => p.Def.Placement is PropPlacement.Back or PropPlacement.Floor && Hides(p, footY, drawn));
    }
}
