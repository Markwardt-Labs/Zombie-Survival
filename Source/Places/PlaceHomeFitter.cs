namespace Markwardt.ZombieSurvival;

/// <summary>Finds the places for the pieces of <see cref="PlaceHomes"/> in the room of a special place, from a stream of its own, so every peer gets the same home and no earlier prop moves. A piece is only added where it covers no blocker, window, gate, doorway, the keeper or the spot of a helper, and where the floor stays connected: the way in, the stairs, the doorways and the keeper keep a way to each other. Pieces that find no spot are left out.</summary>
public static class PlaceHomeFitter
{
    private static readonly float margin = 3f;

    private static readonly float lane = 36f;

    /// <summary>Adds the home of a plan to its room and returns how many pieces were added. The room of the plan must be the ground floor of its building.</summary>
    public static int Fit(SpecialPlan plan, ZoneInfo room, int seed)
    {
        RoomSection? section = room.SectionAt(plan.Position.X, plan.Position.Y);
        if (section == null)
        {
            return 0;
        }

        Fitting fitting = new(plan, room, section, SeededRandom.From(seed, 6740, plan.Location.Id));
        int added = 0;
        foreach (HomeProp piece in PlaceHomes.Of(plan.Location.Key))
        {
            if (PropCatalog.TryGet(piece.Id, out PropDef? def) && fitting.Place(def, piece.Spot))
            {
                added++;
            }
        }

        return added;
    }

    /// <summary>Plans where the extra residents of a plan stand, after the home is in the room: beside the work of the place, at a window with a weapon, or near the keeper. Returns one plan for each resident who found a spot.</summary>
    public static List<HandPlan> PlanHands(SpecialPlan plan, ZoneInfo room, int seed)
    {
        List<HandPlan> hands = [];
        SeededRandom random = SeededRandom.From(seed, 6750, plan.Location.Id);
        List<Vector2> taken = [plan.Position];
        foreach (PlaceHand hand in PlaceHands.Of(plan.Location.Key))
        {
            Vector2? spot = HandSpot(plan, room, hand, taken, random);
            if (spot != null)
            {
                hands.Add(new HandPlan(hand, spot.Value));
                taken.Add(spot.Value);
            }
        }

        return hands;
    }

    private static Vector2? HandSpot(SpecialPlan plan, ZoneInfo room, PlaceHand hand, List<Vector2> taken, SeededRandom random)
    {
        List<Vector2> wanted = [];
        HashSet<PropDef> work = [.. PlaceHomes.WorkOf(plan.Location.Key).Select(p => PropCatalog.TryGet(p.Id, out PropDef? d) ? d : null).OfType<PropDef>()];
        if (hand.Pose == HandPose.Work)
        {
            foreach (PlacedProp prop in room.Props.Where(p => work.Contains(p.Def) && p.Def.Blocks && Math.Abs(p.X - plan.Position.X) < 330f).OrderBy(p => Math.Abs(p.X - plan.Position.X)))
            {
                float side = random.Chance(0.5f) ? 1f : -1f;
                foreach (float turn in new[] { 1f, -1f })
                {
                    wanted.Add(new Vector2(prop.X + (side * turn * ((prop.Def.Width / 2f) + 18f)), prop.FootY + 14f));
                }

                wanted.Add(new Vector2(prop.X, prop.FootY + 16f));
            }
        }
        else if (hand.Pose == HandPose.Guard)
        {
            GateInfo? door = room.Gates.FirstOrDefault(g => g.Kind == GateKind.FrontDoor);
            float from = door?.Position ?? plan.Position.X;
            foreach (WindowInfo window in room.Windows.Where(w => w.Side == GateSide.North).OrderBy(w => Math.Abs(w.Position - from)))
            {
                wanted.Add(new Vector2(window.Position, ZoneInfo.FloorTop + 22f));
                wanted.Add(new Vector2(window.Position + 24f, ZoneInfo.FloorTop + 26f));
            }

            if (door != null)
            {
                wanted.Add(new Vector2(door.Position + 64f, ZoneInfo.FloorTop + 24f));
                wanted.Add(new Vector2(door.Position - 64f, ZoneInfo.FloorTop + 24f));
            }
        }

        for (int i = 0; i < 12; i++)
        {
            float angle = random.Range(0f, MathF.Tau);
            float radius = random.Range(52f, 110f);
            wanted.Add(plan.Position + new Vector2(MathF.Cos(angle) * radius, MathF.Sin(angle) * radius * 0.4f));
        }

        foreach (Vector2 want in wanted)
        {
            Vector2 spot = new(MathF.Round(want.X), MathF.Round(want.Y));
            if (Standable(room, spot) && taken.All(t => t.DistanceTo(spot) >= 46f) && Reaches(room, spot, plan.Position))
            {
                return spot;
            }
        }

        return null;
    }

    // A spot where a person can stand and be talked to: the whole body fits, it is clear of every gate and doorway and not on the lane right behind a gate.
    private static bool Standable(ZoneInfo room, Vector2 spot)
        => spot.X > 40f && spot.X < room.Width - 40f && room.CanStandBody(spot) && room.Gates.All(g => room.Arrival(g).DistanceTo(spot) > 64f) && room.Doorways.All(d => new Vector2(d.X, d.Y).DistanceTo(spot) > 44f);

    private static bool Reaches(ZoneInfo room, Vector2 a, Vector2 b)
    {
        NavGrid grid = new(room);
        int region = grid.Region(b);
        return region >= 0 && grid.Region(a) == region;
    }

    // The state of fitting one room.
    private sealed class Fitting
    {
        private readonly SpecialPlan plan;
        private readonly ZoneInfo room;
        private readonly RoomSection section;
        private readonly SeededRandom random;
        private readonly float baseY;
        private readonly List<Rect2> reserved = [];
        private readonly List<Vector2> keyPoints = [];
        private readonly GateInfo? door;
        private readonly List<float> boarded = [];
        private NavGrid grid;
        private int mainRegion;

        public Fitting(SpecialPlan plan, ZoneInfo room, RoomSection section, SeededRandom random)
        {
            this.plan = plan;
            this.room = room;
            this.section = section;
            this.random = random;
            baseY = section.Row == 0 ? ZoneInfo.FloorTop : section.Y0 + 6f;
            door = room.Gates.FirstOrDefault(g => g.Kind == GateKind.FrontDoor && g.Side == GateSide.North);
            foreach (GateInfo gate in room.Gates)
            {
                reserved.Add(gate.Side switch
                {
                    GateSide.North => new Rect2(gate.Position - 30f, ZoneInfo.FloorTop, 60f, 44f),
                    GateSide.South => new Rect2(gate.Position - 30f, room.Floor.End.Y - 40f, 60f, 44f),
                    GateSide.West => new Rect2(room.Floor.Position.X, gate.Position - 30f, 46f, 60f),
                    _ => new Rect2(room.Floor.End.X - 46f, gate.Position - 30f, 46f, 60f),
                });
                keyPoints.Add(room.Arrival(gate));
            }

            foreach (Doorway doorway in room.Doorways)
            {
                reserved.Add(doorway.Horizontal
                    ? new Rect2(doorway.X - doorway.HalfWidth - 8f, doorway.Y - 30f, (doorway.HalfWidth * 2f) + 16f, 60f)
                    : new Rect2(doorway.X - 30f, doorway.Y - doorway.HalfWidth - 8f, 60f, (doorway.HalfWidth * 2f) + 16f));
                keyPoints.Add(doorway.Horizontal ? new Vector2(doorway.X, doorway.Y - 16f) : new Vector2(doorway.X - 16f, doorway.Y));
                keyPoints.Add(doorway.Horizontal ? new Vector2(doorway.X, doorway.Y + 16f) : new Vector2(doorway.X + 16f, doorway.Y));
            }

            keyPoints.Add(plan.Position + new Vector2(26f, 0f));
            keyPoints.Add(plan.Position + new Vector2(-26f, 0f));
            grid = new NavGrid(room);
            mainRegion = door == null ? -1 : grid.Region(room.Arrival(door));
        }

        public bool Place(PropDef def, HomeSpot spot)
        {
            if (def.Placement == PropPlacement.Wall)
            {
                return PlaceWall(def, spot);
            }

            if (def.Placement == PropPlacement.Flat)
            {
                return PlaceFlat(def);
            }

            return spot switch
            {
                HomeSpot.Back => PlaceBack(def, Along(def, false)),
                HomeSpot.Corner => PlaceBack(def, Along(def, true)),
                HomeSpot.Door => PlaceBack(def, DoorSpots(def)),
                _ => PlaceFloor(def),
            };
        }

        private bool PlaceWall(PropDef def, HomeSpot spot)
        {
            if (section.Row != 0 && spot is not (HomeSpot.DoorSide or HomeSpot.Window))
            {
                return false;
            }

            IEnumerable<float> candidates = spot switch
            {
                HomeSpot.Window => WindowSpots(def),
                HomeSpot.DoorSide => DoorSideSpots(def),
                _ => Along(def, false),
            };
            foreach (float x in candidates)
            {
                if (spot != HomeSpot.Window && spot != HomeSpot.DoorSide && !WallClear(def, x))
                {
                    continue;
                }

                if ((spot is HomeSpot.DoorSide or HomeSpot.Window) && !WallFree(def, x, spot == HomeSpot.Window))
                {
                    continue;
                }

                Add(def, x, ZoneInfo.FloorTop, null);
                if (spot == HomeSpot.Window)
                {
                    boarded.Add(x);
                }

                return true;
            }

            return false;
        }

        private bool PlaceFlat(PropDef def)
        {
            for (int attempt = 0; attempt < 24; attempt++)
            {
                float x = MathF.Round(Math.Clamp(plan.Position.X + random.Range(-90f, 90f), section.X0 + 40f + (def.Width / 2f), Math.Max(section.X0 + 41f + (def.Width / 2f), section.X1 - 40f - (def.Width / 2f))));
                float y = MathF.Round(Math.Clamp(plan.Position.Y + random.Range(-22f, 26f), room.Floor.Position.Y + 20f, room.Floor.End.Y - 14f));
                Rect2 footprint = new(x - (def.Width / 2f), y - 8f, def.Width, 16f);
                if (room.Blockers.Any(b => b.Intersects(footprint)) || reserved.Any(r => r.Intersects(footprint)))
                {
                    continue;
                }

                Add(def, x, y, null);
                return true;
            }

            return false;
        }

        private bool PlaceBack(PropDef def, IEnumerable<float> candidates)
        {
            List<float> xs = [.. candidates];
            // Walls are crowded, so a piece that finds no room against the wall stands a little off it.
            foreach (float forward in new[] { 0f, 14f, 28f })
            {
                float footY = Math.Min(baseY + def.FootDepth + forward, room.Floor.End.Y - 30f);
                foreach (float x in xs)
                {
                    Rect2 rect = Colliders.Of(def, MathF.Round(x), MathF.Round(footY));
                    if (!Fits(def, rect) || !Connected(rect))
                    {
                        continue;
                    }

                    Add(def, x, footY, rect);
                    return true;
                }
            }

            return false;
        }

        private bool PlaceFloor(PropDef def)
        {
            float deepest = Math.Min(section.Y1 - lane, room.Floor.End.Y - lane);
            float top = baseY + def.FootDepth + 18f;
            if (deepest < top)
            {
                return false;
            }

            for (int attempt = 0; attempt < 60; attempt++)
            {
                float x = MathF.Round(Math.Clamp(plan.Position.X + random.Range(-170f, 170f), section.X0 + 40f + (def.Width / 2f), Math.Max(section.X0 + 41f + (def.Width / 2f), section.X1 - 40f - (def.Width / 2f))));
                float footY = MathF.Round(random.Range(top, deepest));
                Rect2 rect = Colliders.Of(def, x, footY);
                if (Fits(def, rect) && Connected(rect))
                {
                    Add(def, x, footY, rect);
                    return true;
                }
            }

            return false;
        }

        // The x of a back prop along the back wall: from a corner inward, or from a seeded start along the wall.
        private IEnumerable<float> Along(PropDef def, bool corner)
        {
            float low = section.X0 + 40f + (def.Width / 2f);
            float high = section.X1 - 40f - (def.Width / 2f);
            if (high < low)
            {
                yield break;
            }

            bool fromRight = random.Chance(0.5f);
            float start = corner ? (fromRight ? high : low) : random.Range(low, high);
            for (float step = 0f; step <= high - low + 8f; step += 8f)
            {
                float a = Math.Clamp(start + step, low, high);
                float b = Math.Clamp(start - step, low, high);
                if (corner)
                {
                    yield return MathF.Round(fromRight ? b : a);
                }
                else
                {
                    yield return MathF.Round(a);
                    yield return MathF.Round(b);
                }
            }
        }

        // Beside the inside of the front door, left or right, clear of the way in.
        private IEnumerable<float> DoorSpots(PropDef def)
        {
            if (door == null)
            {
                yield break;
            }

            float side = random.Chance(0.5f) ? 1f : -1f;
            float reach = 36f + (def.Width / 2f);
            for (float extra = 0f; extra <= 60f; extra += 10f)
            {
                yield return MathF.Round(door.Position + (side * (reach + extra)));
                yield return MathF.Round(door.Position - (side * (reach + extra)));
            }
        }

        private IEnumerable<float> DoorSideSpots(PropDef def)
        {
            if (door == null)
            {
                yield break;
            }

            float side = random.Chance(0.5f) ? 1f : -1f;
            float reach = door.HalfWidth + (def.Width / 2f) + 4f;
            for (float extra = 0f; extra <= 50f; extra += 6f)
            {
                yield return MathF.Round(door.Position + (side * (reach + extra)));
                yield return MathF.Round(door.Position - (side * (reach + extra)));
            }
        }

        // Windows of the back wall: all but the one nearest the keeper may be boarded, so there is always a peephole.
        private IEnumerable<float> WindowSpots(PropDef def)
        {
            List<WindowInfo> windows = [.. room.Windows.Where(w => w.Side == GateSide.North).OrderBy(w => Math.Abs(w.Position - plan.Position.X))];
            for (int i = windows.Count - 1; i >= 1; i--)
            {
                yield return MathF.Round(windows[i].Position);
            }
        }

        private bool WallClear(PropDef def, float x)
        {
            float half = def.Width / 2f;
            bool onWindow = room.Windows.Any(w => w.Side == GateSide.North && Math.Abs(w.Position - x) < half + (w.Width / 2f) + 10f);
            bool onGate = room.Gates.Any(g => g.Side == GateSide.North && Math.Abs(g.Position - x) < half + g.HalfWidth + 10f);
            return !onWindow && !onGate && WallFree(def, x, false);
        }

        private bool WallFree(PropDef def, float x, bool onWindow)
        {
            float half = def.Width / 2f;
            if ((x - half < section.X0 + 18f && section.X0 > 0f) || (x + half > section.X1 - 18f && section.X1 < room.Width))
            {
                return false;
            }

            if (onWindow)
            {
                return !boarded.Any(b => Math.Abs(b - x) < half + 8f);
            }

            bool onWall = room.Props.Any(p => p.Def.Placement == PropPlacement.Wall && p.Def.Id != "barricaded_window" && Math.Abs(p.X - x) < half + (p.Def.Width / 2f) + 6f);
            bool onTall = room.Props.Any(p => p.Def.Placement == PropPlacement.Back && p.Def.Blocks && p.Def.Height > 56 && Math.Abs(p.X - x) < half + (p.Def.Width / 2f));
            bool onBoard = boarded.Any(b => Math.Abs(b - x) < half + 17f);
            return !onWall && !onTall && !onBoard && room.Floor.Position.X + 8f < x - half && x + half < room.Floor.End.X - 8f;
        }

        // Whether a blocking piece may stand in a rect: clear of every blocker, gate, doorway, the keeper and the windows it would hide, and inside the floor.
        private bool Fits(PropDef def, Rect2 rect)
        {
            Rect2 wide = rect.GrowIndividual(margin, 4f, margin, 2f);
            if (wide.Position.X < room.Floor.Position.X + 4f || wide.End.X > room.Floor.End.X - 4f || rect.End.Y > room.Floor.End.Y - 8f)
            {
                return false;
            }

            if (room.Blockers.Any(b => b.Intersects(wide)) || reserved.Any(r => r.Intersects(wide)))
            {
                return false;
            }

            Vector2 keeper = plan.Position;
            Rect2 around = new(keeper.X - 30f, keeper.Y - 14f, 60f, 44f);
            if (rect.Intersects(around) || HidesKeeper(def, rect))
            {
                return false;
            }

            if (def.Height > 30 && room.Windows.Any(w => w.Side == GateSide.North && rect.Position.Y < ZoneInfo.FloorTop + 30f && Math.Abs(w.Position - ((rect.Position.X + rect.End.X) / 2f)) < (w.Width / 2f) + (def.Width / 2f) - 6f))
            {
                return false;
            }

            return room.Props.All(p => !p.Def.Blocks || !Colliders.Of(p.Def, p.X, p.FootY).Intersects(wide));
        }

        // A piece in front of the keeper would be drawn over them.
        private bool HidesKeeper(PropDef def, Rect2 rect)
        {
            Vector2 keeper = plan.Position;
            bool overlapsX = keeper.X > rect.Position.X - 30f && keeper.X < rect.End.X + 30f;
            return overlapsX && rect.End.Y > keeper.Y - 2f && rect.Position.Y < keeper.Y + 60f;
        }

        // The floor stays one piece: the way in, the stairs, the doorways and the keeper are still joined.
        private bool Connected(Rect2 rect)
        {
            NavGrid next = grid.WithBlockers([rect]);
            if (mainRegion >= 0)
            {
                int region = next.Region(room.Arrival(door!));
                foreach (Vector2 point in keyPoints)
                {
                    if (grid.Region(point) == mainRegion && next.Region(point) != region)
                    {
                        return false;
                    }
                }

                if (!(next.Region(plan.Position + new Vector2(26f, 0f)) == region || next.Region(plan.Position + new Vector2(-26f, 0f)) == region || next.Region(plan.Position + new Vector2(0f, 18f)) == region))
                {
                    return false;
                }
            }

            grid = next;
            mainRegion = door == null ? -1 : grid.Region(room.Arrival(door));
            return true;
        }

        private void Add(PropDef def, float x, float footY, Rect2? blocker)
        {
            int index = room.Props.Count;
            x = MathF.Round(x);
            footY = MathF.Round(footY);
            room.Props.Add(new PlacedProp { Def = def, Index = index, X = x, FootY = footY, Seed = random.Int(1, 1000000), Flip = random.Chance(0.5f), UsePoint = new Vector2(x, Math.Min(footY + 12f, room.Floor.End.Y - 2f)) });
            if (blocker != null && def.Blocks)
            {
                room.Blockers.Add(blocker.Value);
            }
        }
    }
}
