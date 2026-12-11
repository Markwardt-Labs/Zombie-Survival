namespace Markwardt.ZombieSurvival;

/// <summary>What kind of ground a base space is.</summary>
public enum BaseSpaceKind : byte
{
    /// <summary>A furnished floor inside the base building.</summary>
    Room,

    /// <summary>The walled yard of the manor.</summary>
    Yard,

    /// <summary>The roof of a building.</summary>
    Roof,
}

/// <summary>A piece of ground the base props can stand on, with what is already on it. Pure data.</summary>
/// <param name="Zone">The zone id.</param>
/// <param name="Kind">The kind of ground.</param>
/// <param name="Floor">Where props may stand: the whole rectangle of their blockers must lie inside it.</param>
/// <param name="Blockers">The solid rectangles already there, which props keep a gap from.</param>
/// <param name="Keep">Rectangles that stay clear: doors, stairs, paths, gates and the buildings of the yard upgrades.</param>
/// <param name="WallTaken">The x spans of the back wall that are taken by windows, doors and wall furniture (x0, x1).</param>
/// <param name="Ridge">For the yard, the feet on the ridge of the house where the roofline props stand (x, y), drawn in front of the house.</param>
/// <param name="FenceY">For the yard, the y of the fence line, or zero.</param>
/// <param name="GateX">For the yard, the x of the gate and the path, or zero.</param>
/// <param name="RidgeSort">For the yard, the y the roofline props sort by, so they draw in front of the house.</param>
/// <param name="Seen">The pictures already standing there, which a prop is stood neither behind nor in front of while there is another spot.</param>
public sealed record BaseSpace(int Zone, BaseSpaceKind Kind, Rect2 Floor, IReadOnlyList<Rect2> Blockers, IReadOnlyList<Rect2> Keep, IReadOnlyList<Vector2> WallTaken, IReadOnlyList<Vector2> Ridge, float FenceY = 0f, float GateX = 0f, float RidgeSort = 0f, IReadOnlyList<BaseSeen>? Seen = null);

/// <summary>A picture standing in a base space and how much of it may be hidden.</summary>
/// <param name="Area">What it covers on screen, in zone coordinates.</param>
/// <param name="Foot">The depth it is drawn at: what has a greater one is drawn over it.</param>
/// <param name="Limit">The share of it that anything standing in front may cover, one when it does not matter.</param>
public readonly record struct BaseSeen(Rect2 Area, float Foot, float Limit)
{
    /// <summary>Returns whether a picture can join the ones there: not much of it behind them, and none of them much behind it.</summary>
    public static bool Fits(BaseSeen added, IReadOnlyList<BaseSeen> there)
    {
        float hidden = 0f;
        foreach (BaseSeen other in there)
        {
            float over = other.Area.Intersection(added.Area).Area;
            if (over <= 0f)
            {
                continue;
            }

            if (other.Foot > added.Foot + 0.5f)
            {
                hidden += over;
            }
            else if (added.Foot > other.Foot + 0.5f && over > other.Area.Area * other.Limit)
            {
                return false;
            }
        }

        return hidden <= added.Area.Area * added.Limit;
    }
}

/// <summary>One placed prop of a base project.</summary>
/// <param name="Project">The project it belongs to, or an empty text for the stash.</param>
/// <param name="Prop">The prop.</param>
/// <param name="Variant">Which look.</param>
/// <param name="Zone">The zone it stands in.</param>
/// <param name="Foot">The foot middle, rounded.</param>
/// <param name="SortY">The y it sorts by.</param>
/// <param name="Flip">Whether it is drawn mirrored.</param>
/// <param name="Ridge">Whether it stands on the ridge of the house roof, where nobody walks.</param>
/// <param name="Standing">Whether it stands on the floor of a room because the base has no wall or roof for it.</param>
public sealed record BaseSpot(string Project, BaseProp Prop, int Variant, int Zone, Vector2 Foot, float SortY, bool Flip, bool Ridge = false, bool Standing = false)
{
    /// <summary>Gets the size and behaviour of the prop.</summary>
    public BasePropInfo Info => Standing ? BaseCatalog.Standing(Prop) : BaseCatalog.Info(Prop);

    /// <summary>Gets the rectangle the prop blocks, or null for a prop that is walked over.</summary>
    public Rect2? Blocker => Info.Solid && !Ridge ? Colliders.Foot(Foot.X, SortY, Info.Width, Info.Depth) : null;
}

/// <summary>The result of laying out the base props.</summary>
/// <param name="Spots">Where every prop that found a place stands.</param>
/// <param name="Skipped">The props that found no place.</param>
public sealed record BaseLayout(IReadOnlyList<BaseSpot> Spots, IReadOnlyList<(string Project, BaseProp Prop)> Skipped)
{
    /// <summary>Returns the spots in a zone.</summary>
    public IEnumerable<BaseSpot> In(int zone)
        => Spots.Where(s => s.Zone == zone);

    /// <summary>Returns the solid rectangles the props of a zone make.</summary>
    public List<Rect2> BlockersIn(int zone)
        => In(zone).Select(s => s.Blocker).OfType<Rect2>().ToList();
}

/// <summary>The pure plan of where the props of the built base projects stand in the base: the same on every peer, from the city, the project list and the seed. Each prop goes to the room or the yard of its kind, on the first free spot that keeps a gap from the furniture and keeps doors, stairs and gates clear.</summary>
public static class BaseLayoutPlan
{
    private static readonly float roomGap = 8f;

    private static readonly float tightGap = 3f;

    // How far out from the back wall nothing is stood below a readout.
    private static readonly float readoutClearDepth = 20f;

    // The shares of a picture that may be hidden: what is searched or read stays in plain view.
    private static readonly float furnitureShown = 0.4f;

    private static readonly float searchedShown = 0.3f;

    private static readonly float stashShown = 0.2f;

    private static readonly float boardShown = 0.15f;

    // A board no wall shows more of than this stands in a room instead.
    private static readonly float boardLost = 0.6f;

    private static readonly float openingShown = 0.08f;

    private static readonly float doorwayShown = 0.3f;

    /// <summary>Lays out the stash and the props of the projects over the rooms and the outdoor space.</summary>
    public static BaseLayout Build(IReadOnlyList<BaseSpace> rooms, BaseSpace? outdoor, IEnumerable<string> projects, int seed, bool stash, BaseDayLook day = BaseDayLook.None, int capacity = 0, IReadOnlyCollection<Specialist>? specialists = null)
    {
        List<string> list = [.. projects];

        // Props are stood where nothing hides them; a base too small for that stands them as they fit.
        BaseLayout tidy = Lay(true);
        if (tidy.Skipped.Count == 0)
        {
            return tidy;
        }

        BaseLayout crowded = Lay(false);
        return crowded.Skipped.Count < tidy.Skipped.Count ? crowded : tidy;

        BaseLayout Lay(bool careful)
            => Best(rooms, outdoor, list, seed, stash, day, capacity, specialists, careful);
    }

    private static BaseLayout Best(IReadOnlyList<BaseSpace> rooms, BaseSpace? outdoor, List<string> list, int seed, bool stash, BaseDayLook day, int capacity, IReadOnlyCollection<Specialist>? specialists, bool careful)
    {
        // The readouts of a taken base are hung before the project props, which then leave the floor below them free: hung last, a built up base had no clear wall left for them. In a base too small for both, what was built comes first.
        BaseLayout early = Lay(rooms, outdoor, list, seed, stash, day, capacity, specialists, true, careful);
        if (early.Skipped.Count == 0)
        {
            return early;
        }

        BaseLayout late = Lay(rooms, outdoor, list, seed, stash, day, capacity, specialists, false, careful);
        return late.Skipped.Count < early.Skipped.Count ? late : early;
    }

    private static BaseLayout Lay(IReadOnlyList<BaseSpace> rooms, BaseSpace? outdoor, IReadOnlyList<string> projects, int seed, bool stash, BaseDayLook day, int capacity, IReadOnlyCollection<Specialist>? specialists, bool readoutsFirst, bool careful)
    {
        List<BaseSpot> spots = [];
        List<(string, BaseProp)> skipped = [];
        Dictionary<int, List<Rect2>> placed = [];
        Dictionary<int, List<Vector2>> walls = [];
        Dictionary<int, List<BaseSeen>> shown = [];
        HashSet<string> built = [.. projects];
        int index = 0;
        if (stash && rooms.Count > 0)
        {
            Place(string.Empty, new BaseSite(BaseProp.Stash, BaseArea.Mess), 0);
        }

        if (readoutsFirst)
        {
            HangReadouts();
        }

        List<(string Project, BaseSite Site, int Copy)> homeless = [];
        foreach (BaseProject project in BaseProjects.All.Where(p => built.Contains(p.Id)))
        {
            foreach (BaseSite site in BaseCatalog.SitesOf(project.Id))
            {
                for (int i = 0; i < site.Count; i++)
                {
                    if (!BaseCatalog.MayStand(site.Prop))
                    {
                        Place(project.Id, site, i);
                    }
                    else if (!Place(project.Id, site, i, false, false, careful))
                    {
                        homeless.Add((project.Id, site, i));
                    }
                }
            }
        }

        // What was built and found no wall or roof stands in a room. These draw from their own place in the sequence, like the readouts.
        int next = index;
        index = 20000;
        foreach ((string project, BaseSite site, int copy) in homeless)
        {
            if (!Place(project, site with { Area = BaseArea.Store }, copy, !careful, true) && careful)
            {
                // Better half hidden on a wall than not there at all.
                Place(project, site, copy);
            }
        }

        index = next;

        // The bedrolls of the people the base can hold beyond its beds, in the barracks.
        int extra = BaseCrewRules.ExtraBeds(capacity, BaseStages.BedCount(spots));
        for (int i = 0; i < extra; i++)
        {
            Place("capacity", new BaseSite(BaseProp.Bedroll, BaseArea.Barracks, i % 2), i);
        }

        // Small decoration of the built projects goes after every project prop and before the day dressing, so it never moves either and is dropped quietly when the room is full.
        foreach (BaseProject project in BaseProjects.All.Where(p => built.Contains(p.Id)))
        {
            foreach (BaseSite site in BaseCatalog.DecorOf(project.Id))
            {
                Place($"decor:{project.Id}", site, 0, false);
            }
        }

        // Round thirteen dressing goes after the decor for the same reason.
        foreach (BaseProject project in BaseProjects.All.Where(p => built.Contains(p.Id)))
        {
            foreach (BaseSite site in BaseCatalog.DressingOf(project.Id))
            {
                Place($"dress:{project.Id}", site, 0, false);
            }
        }

        // Hung after everything built where that costs a project its place.
        if (!readoutsFirst)
        {
            HangReadouts();
        }

        // What each specialist keeps at the base, in a fixed order so every machine places them alike.
        foreach (Specialist specialist in (specialists ?? []).Distinct().Order())
        {
            Place($"specialist:{specialist}", BaseCatalog.RigOf(specialist), 0, false);
        }

        // The dressing of the day goes last, so it never moves a project prop: a laid table, a grave marker with candles, bunting.
        switch (day)
        {
            case BaseDayLook.Feast when !built.Contains(BaseProjects.FeastTable):
                Place("day:feast", new BaseSite(BaseProp.FeastTable, BaseArea.Mess), 0);
                break;
            case BaseDayLook.Funeral when !built.Contains(BaseProjects.Memorial):
                Place("day:funeral", new BaseSite(BaseProp.Memorial, BaseArea.Outdoor), 0);
                break;
            case BaseDayLook.Wedding:
                Place("day:wedding", new BaseSite(BaseProp.Bunting, BaseArea.Mess), 0);
                break;
            case BaseDayLook.Quiet:
                Place("day:quiet", new BaseSite(BaseProp.QuietLanterns, BaseArea.Mess), 0);
                Place("day:quiet", new BaseSite(BaseProp.Laundry, BaseArea.Outdoor), 0);
                break;
        }

        return new BaseLayout(spots, skipped);

        // The chalk tally of the days and the kills, the cork board of the notes read and the medal case. They draw from their own place in the sequence, so the props after them keep theirs.
        void HangReadouts()
        {
            if (!stash || rooms.Count == 0)
            {
                return;
            }

            int kept = index;
            index = 10000;
            Place("tally", new BaseSite(BaseProp.TallyWall, BaseArea.Barracks), 0, false);
            Place("pins", new BaseSite(BaseProp.PinBoard, BaseArea.Mess), 0, false);
            Place("medals", new BaseSite(BaseProp.MedalCase, BaseArea.Mess), 0, false);
            index = kept;
        }

        bool Place(string project, BaseSite site, int copy, bool report = true, bool standing = false, bool shownOnly = false)
        {
            index++;

            // The share of itself a picture may lose: first its own, then, for a board that must be seen, most of it, and last anything.
            float?[] passes = !careful ? [null] : shownOnly ? [0f, boardLost] : [0f, boardLost, null];
            foreach (float? lost in passes)
            {
                SeededRandom random = SeededRandom.From(seed, 4417, index);
                foreach (BaseSpace space in Order(rooms, outdoor, site.Area))
                {
                    if (TryPlace(space, project, site, copy, random, spots, placed, walls, shown, standing, lost))
                    {
                        return true;
                    }
                }
            }

            if (report)
            {
                skipped.Add((project, site.Prop));
            }

            return false;
        }
    }

    /// <summary>Returns the spaces to try for an area, the best first.</summary>
    private static IEnumerable<BaseSpace> Order(IReadOnlyList<BaseSpace> rooms, BaseSpace? outdoor, BaseArea area)
    {
        bool outside = area is BaseArea.Outdoor or BaseArea.Gate or BaseArea.Roofline or BaseArea.Fence;
        if ((outside && outdoor != null) || (area == BaseArea.Garage && outdoor?.Kind == BaseSpaceKind.Yard))
        {
            yield return outdoor;
        }

        if (rooms.Count == 0)
        {
            yield break;
        }

        int first = area switch
        {
            BaseArea.Mess => 0,
            BaseArea.Workshop => 1,
            BaseArea.SickBay => 2,
            BaseArea.Store => 3,
            BaseArea.Barracks => rooms.Count - 1,
            BaseArea.Garage => 0,
            _ => rooms.Count - 1,
        } % rooms.Count;
        for (int i = 0; i < rooms.Count; i++)
        {
            yield return rooms[(first + i) % rooms.Count];
        }
    }

    private static bool TryPlace(BaseSpace space, string project, BaseSite site, int copy, SeededRandom random, List<BaseSpot> spots, Dictionary<int, List<Rect2>> placed, Dictionary<int, List<Vector2>> walls, Dictionary<int, List<BaseSeen>> shown, bool standing, float? lost)
    {
        BasePropInfo info = standing ? BaseCatalog.Standing(site.Prop) : BaseCatalog.Info(site.Prop);
        if (!placed.TryGetValue(space.Zone, out List<Rect2>? mine))
        {
            mine = [];
            placed[space.Zone] = mine;
            walls[space.Zone] = [];
        }

        if (!shown.TryGetValue(space.Zone, out List<BaseSeen>? seen))
        {
            seen = [.. space.Seen ?? []];
            shown[space.Zone] = seen;
        }

        bool flip = random.Chance(0.5f);
        if (space.Kind != BaseSpaceKind.Room && info.Stand == BaseStand.Wall)
        {
            return false;
        }

        if (space.Kind == BaseSpaceKind.Room && site.Area is BaseArea.Roofline or BaseArea.Fence)
        {
            return false;
        }

        float start = random.Float();
        // A readout is left out rather than hidden; decor takes a clear stretch of the wall when its room has one.
        bool readout = project is "tally" or "pins" or "medals";
        bool decor = info.Stand == BaseStand.Wall && project.StartsWith("decor:", StringComparison.Ordinal);
        foreach (bool clear in decor ? new[] { true, false } : [readout])
        {
            // The fence line is tried slot by slot, which leaves odd lengths between the pieces: a piece with no slot left is fitted into one of those, last of all so nothing else moves.
            bool alongFence = space.Kind == BaseSpaceKind.Yard && site.Area == BaseArea.Fence;
            foreach ((float gap, bool fine) in alongFence ? new[] { (roomGap, false), (tightGap, false), (tightGap, true) } : [(roomGap, false), (tightGap, false)])
            {
                foreach ((Vector2 foot, float sortY) in Candidates(space, site, info, copy, start, fine))
                {
                    bool ridge = space.Ridge.Count > 0 && space.Kind == BaseSpaceKind.Yard && site.Area == BaseArea.Roofline;
                    if (clear && WallCovered(space, mine, foot, info))
                    {
                        continue;
                    }

                    if (ridge ? !RidgeFits(space, info, foot, walls[space.Zone]) : !Fits(space, info, foot, sortY, gap, mine, walls[space.Zone], space.Kind == BaseSpaceKind.Yard && site.Area == BaseArea.Fence))
                    {
                        continue;
                    }

                    BaseSeen? picture = Picture(site.Prop, info, foot, sortY, ridge);
                    if (lost is { } share && picture is { } added && !BaseSeen.Fits(added with { Limit = Math.Max(added.Limit, share) }, seen))
                    {
                        continue;
                    }

                    BaseSpot spot = new(project, site.Prop, space.Kind == BaseSpaceKind.Roof && BasePropArt.HasRoofLook(site.Prop) ? site.Variant + 1 : site.Variant, space.Zone, new Vector2(MathF.Round(foot.X), MathF.Round(foot.Y)), MathF.Round(sortY), flip && !standing, ridge, standing);
                    spots.Add(spot);
                    if (picture is { } drawn)
                    {
                        seen.Add(drawn);
                    }

                    if (spot.Blocker is { } blocker)
                    {
                        mine.Add(blocker);
                    }
                    else if (info.Stand == BaseStand.Flat && info.Depth > 0)
                    {
                        mine.Add(Colliders.Foot(foot.X, sortY, info.Width, info.Depth));
                    }

                    if (info.Stand == BaseStand.Wall || ridge)
                    {
                        walls[space.Zone].Add(new Vector2(foot.X - (info.Width / 2f) - 4f, foot.X + (info.Width / 2f) + 4f));
                    }

                    if (readout)
                    {
                        mine.Add(new Rect2(foot.X - (info.Width / 2f), ZoneInfo.FloorTop, info.Width, readoutClearDepth));
                    }

                    return true;
                }
            }
        }

        return false;
    }

    // Where a prop is drawn, or nothing for what lies flat or stands up on the house.
    private static BaseSeen? Picture(BaseProp prop, BasePropInfo info, Vector2 foot, float sortY, bool ridge)
    {
        if (info.Stand == BaseStand.Flat || ridge)
        {
            return null;
        }

        bool wall = info.Stand == BaseStand.Wall;
        float bottom = wall ? ZoneInfo.FloorTop - info.Hang : MathF.Round(foot.Y);
        Rect2 area = new(MathF.Round(foot.X) - (info.Width / 2f), bottom - info.Height, info.Width, info.Height);
        return new BaseSeen(area, wall ? ZoneInfo.FloorTop : MathF.Round(sortY), wall ? boardShown : prop == BaseProp.Stash ? stashShown : furnitureShown);
    }

    // The trees, statues and upgrade buildings of the manor yard as they are drawn. Anything may stand in front of a tree or a building, so only what would be lost behind them counts.
    private static List<BaseSeen> SeenInYard(ManorGrounds manor, float width)
    {
        List<BaseSeen> seen = [];
        foreach (YardDecor decor in manor.Scenery)
        {
            if (YardScenery.Picture(decor.Kind, decor.Variant, decor.Foot) is { } area)
            {
                seen.Add(new BaseSeen(area, decor.Foot.Y, decor.Kind is "statue" or "fountain" ? furnitureShown : 1f));
            }
        }

        Vector2 tower = YardScenery.Tower(width, manor);
        seen.Add(new BaseSeen(new Rect2(tower.X - 28f, tower.Y - 150f, 56f, 150f), tower.Y, 1f));
        Vector2 workshop = YardScenery.Workshop(manor);
        seen.Add(new BaseSeen(new Rect2(workshop.X - 58f, workshop.Y - 84f, 116f, 84f), workshop.Y, 1f));
        return seen;
    }

    // The furniture, doors and stairs of a floor as they are drawn.
    private static List<BaseSeen> SeenIn(ZoneInfo zone)
    {
        List<BaseSeen> seen = [];
        foreach (PlacedProp prop in zone.Props.Where(p => p.Def.Placement is PropPlacement.Back or PropPlacement.Floor))
        {
            seen.Add(new BaseSeen(WallDecorRules.StandingRect(prop), prop.FootY, prop.ContainerId >= 0 ? searchedShown : furnitureShown));
        }

        foreach (GateInfo gate in zone.Gates.Where(g => g.Side == GateSide.North))
        {
            Rect2 opening = gate.IsStairs ? new Rect2(gate.Position - 29f, ZoneInfo.FloorTop - 60f, 58f, 62f) : new Rect2(gate.Position - 14f, ZoneInfo.FloorTop - 44f, 28f, 46f);
            seen.Add(new BaseSeen(opening, ZoneInfo.FloorTop + 2f, openingShown));
        }

        foreach (Doorway doorway in zone.Doorways.Where(d => d.Horizontal))
        {
            seen.Add(new BaseSeen(OcclusionRules.DoorwayArea(doorway), doorway.Y + 5f, doorwayShown));
        }

        return seen;
    }

    // A readout on the wall must not hide behind tall furniture standing against the wall below it.
    private static bool WallCovered(BaseSpace space, List<Rect2> placed, Vector2 foot, BasePropInfo info)
    {
        float x0 = foot.X - (info.Width / 2f) - 2f;
        float x1 = foot.X + (info.Width / 2f) + 2f;
        float near = ZoneInfo.FloorTop + 30f;
        return space.Blockers.Concat(placed).Any(b => b.Position.Y <= near && b.End.X > x0 && b.Position.X < x1);
    }

    private static bool RidgeFits(BaseSpace space, BasePropInfo info, Vector2 foot, List<Vector2> taken)
        => taken.All(span => foot.X + (info.Width / 2f) <= span.X || foot.X - (info.Width / 2f) >= span.Y);

    private static bool Fits(BaseSpace space, BasePropInfo info, Vector2 foot, float sortY, float gap, List<Rect2> mine, List<Vector2> wallsTaken, bool fenceLine)
    {
        float half = info.Width / 2f;
        if (foot.X - half < space.Floor.Position.X || foot.X + half > space.Floor.End.X)
        {
            return false;
        }

        if (info.Stand == BaseStand.Wall)
        {
            float x0 = foot.X - half;
            float x1 = foot.X + half;
            return space.WallTaken.Concat(wallsTaken).All(span => x1 <= span.X || x0 >= span.Y);
        }

        Rect2 box = Colliders.Foot(foot.X, sortY, info.Width, Math.Max(info.Depth, 4));
        if (!fenceLine && (box.Position.Y < space.Floor.Position.Y || box.End.Y > space.Floor.End.Y))
        {
            return false;
        }

        if (space.Keep.Any(k => k.Intersects(box)))
        {
            return false;
        }

        if (info.Stand == BaseStand.Flat && info.Depth == 0)
        {
            return true;
        }

        Rect2 grown = box.Grow(gap);
        return !space.Blockers.Any(b => b.Intersects(grown)) && !mine.Any(b => b.Intersects(grown));
    }

    private static IEnumerable<(Vector2 Foot, float SortY)> Candidates(BaseSpace space, BaseSite site, BasePropInfo info, int copy, float start, bool fine = false)
    {
        Rect2 floor = space.Floor;
        if (info.Stand == BaseStand.Wall)
        {
            float width = floor.Size.X - info.Width;
            for (int i = 0; i < 200; i++)
            {
                float x = floor.Position.X + (info.Width / 2f) + (((start * width) + (i * 8f)) % Math.Max(1f, width));
                yield return (new Vector2(x, ZoneInfo.FloorTop), ZoneInfo.FloorTop);
            }

            yield break;
        }

        if (space.Ridge.Count > 0 && space.Kind == BaseSpaceKind.Yard && site.Area == BaseArea.Roofline)
        {
            for (int i = 0; i < space.Ridge.Count; i++)
            {
                Vector2 ridge = space.Ridge[(i + copy + (int)(start * space.Ridge.Count)) % space.Ridge.Count];
                yield return (ridge, space.RidgeSort);
            }

            yield break;
        }

        if (space.Kind == BaseSpaceKind.Yard && site.Area == BaseArea.Fence)
        {
            float y = space.FenceY + 3f;
            float step = fine ? 4f : info.Width + 2f;
            float first = fine ? info.Width / 2f : 10f + (step / 2f);
            int slots = (int)((fine ? floor.Size.X - info.Width : floor.Size.X - 20f) / step);
            int offset = (int)(start * slots);
            for (int i = 0; i < slots; i++)
            {
                float x = floor.Position.X + first + (((i + offset) % slots) * step);
                if (Math.Abs(x - space.GateX) > 70f)
                {
                    yield return (new Vector2(x, y), y);
                }
            }

            yield break;
        }

        float top = floor.Position.Y + Math.Max(info.Depth, 4);
        float bottom = floor.End.Y - Colliders.FrontMargin - 2f;
        bool back = space.Kind == BaseSpaceKind.Room && info.Stand == BaseStand.Floor && site.Prop is not (BaseProp.Cot or BaseProp.FeastTable or BaseProp.Bunk or BaseProp.Stash);
        float rowStep = space.Kind == BaseSpaceKind.Room ? 14f : 16f;
        float xs = floor.Size.X - info.Width;
        for (int row = 0; (top + (row * rowStep)) <= bottom; row++)
        {
            float y = back ? top + (row * rowStep) : (row % 2 == 0 ? top + ((row / 2) * rowStep * 2f) : bottom - ((row / 2) * rowStep * 2f));
            if (y < top || y > bottom)
            {
                continue;
            }

            int columns = Math.Max(1, (int)(xs / 8f));
            int offset = (int)(start * columns);
            for (int i = 0; i < columns; i++)
            {
                float x = floor.Position.X + (info.Width / 2f) + (((i + offset) % columns) * 8f);
                yield return (new Vector2(x, y), y);
            }
        }
    }

    /// <summary>Returns the ground a zone gives the base props: where they may stand and what is already there.</summary>
    public static BaseSpace SpaceOf(CityMap city, ZoneInfo zone, IReadOnlyList<Rect2>? blockers = null)
    {
        List<Rect2> keep = [];
        List<Vector2> wallTaken = [];
        Rect2 floor = zone.Floor;
        if (zone.Kind == ZoneKind.Yard)
        {
            ManorGrounds manor = city.Manor;
            floor = new Rect2(34f, manor.HouseBaseY + 60f, zone.Width - 68f, manor.FenceY - manor.HouseBaseY - 76f);
            keep.Add(new Rect2(manor.YardGateX - 52f, manor.HouseBaseY, 104f, manor.FenceY - manor.HouseBaseY + 40f));
            keep.AddRange(YardScenery.UpgradeBlockers(manor, zone.Width, Enum.GetValues<ManorUpgrade>()).Select(r => r.Grow(10f)));
            foreach (Vector2 foot in new[] { YardScenery.Tower(zone.Width, manor), YardScenery.Workshop(manor), YardScenery.Garden(zone.Width, manor) })
            {
                keep.Add(new Rect2(foot.X - 70f, foot.Y - 14f, 140f, 34f));
            }

            return new BaseSpace(zone.Id, BaseSpaceKind.Yard, floor, blockers ?? zone.Blockers, keep, wallTaken, [], manor.FenceY, manor.YardGateX, manor.HouseBaseY + 1f, SeenInYard(manor, zone.Width));
        }

        if (zone.Kind == ZoneKind.Roof)
        {
            foreach (GateInfo gate in zone.Gates)
            {
                Vector2 at = zone.Arrival(gate);
                keep.Add(new Rect2(at.X - 44f, at.Y - 34f, 88f, 68f));
            }

            // The message painted for passing aircraft stays readable.
            keep.AddRange(RoofDecals.Plan(zone).Where(d => d.Id == "decal_message").Select(d => d.Rect));
            floor = new Rect2(floor.Position.X + 18f, floor.Position.Y + 8f, floor.Size.X - 36f, floor.Size.Y - 14f);
            List<BaseSeen> standing = [.. zone.StreetProps.Select(p => (Prop: p, Def: StreetPropCatalog.Get(p.Id))).Where(p => p.Def.FootDepth > 0)
                .Select(p => new BaseSeen(new Rect2(p.Prop.Position.X - (p.Def.Width / 2f), p.Prop.Position.Y - p.Def.Height, p.Def.Width, p.Def.Height), p.Prop.Position.Y, zone.Containers.Any(c => zone.StreetProps[c.PropIndex] == p.Prop) ? searchedShown : furnitureShown))];
            return new BaseSpace(zone.Id, BaseSpaceKind.Roof, floor, blockers ?? zone.Blockers, keep, wallTaken, [], floor.Position.Y, 0f, Seen: standing);
        }

        foreach (GateInfo gate in zone.Gates)
        {
            Vector2 at = zone.Arrival(gate);
            keep.Add(new Rect2(at.X - 40f, at.Y - 28f, 80f, 56f));
            if (gate.Side == GateSide.North)
            {
                wallTaken.Add(new Vector2(gate.Position - 30f, gate.Position + 30f));
            }
        }

        foreach (Doorway doorway in zone.Doorways)
        {
            keep.Add(doorway.Horizontal
                ? new Rect2(doorway.X - doorway.HalfWidth - 6f, doorway.Y - 30f, (doorway.HalfWidth * 2f) + 12f, 60f)
                : new Rect2(doorway.X - 34f, doorway.Y - doorway.HalfWidth - 6f, 68f, (doorway.HalfWidth * 2f) + 12f));
            if (!doorway.Horizontal)
            {
                wallTaken.Add(new Vector2(doorway.X - 20f, doorway.X + 20f));
            }
        }

        foreach (PlacedProp prop in zone.Props.Where(p => p.Def.Placement is PropPlacement.Wall or PropPlacement.Ceiling))
        {
            wallTaken.Add(new Vector2(prop.X - (prop.Def.Width / 2f) - 4f, prop.X + (prop.Def.Width / 2f) + 4f));
        }

        foreach (WindowInfo window in zone.Windows.Where(w => w.Side == GateSide.North))
        {
            wallTaken.Add(new Vector2(window.Position - 26f, window.Position + 26f));
        }

        // The lamps and candles that burn on the floor of a lived in room.
        BuildingInfo? building = zone.BuildingId >= 0 ? city.Buildings[zone.BuildingId] : null;
        keep.AddRange(RoomLights.Plan(zone, building?.District ?? zone.District, true, building?.Ruin ?? 0).Where(f => !f.Wall && f.PropIndex < 0).Select(f => new Rect2(f.X - 7f, f.Y - 5f, 14f, 8f)));

        Rect2 inner = new(ZoneInfo.SideWall + 4f, floor.Position.Y, zone.Width - (2f * (ZoneInfo.SideWall + 4f)), floor.Size.Y - 6f);
        return new BaseSpace(zone.Id, BaseSpaceKind.Room, inner, blockers ?? zone.Blockers, keep, wallTaken, [], Seen: SeenIn(zone));
    }

    /// <summary>Returns the blockers a zone was made with: those it has now, less the ones added while the game runs, with moved furniture back where it stood.</summary>
    public static IReadOnlyList<Rect2> MadeBlockers(IEnumerable<Rect2> blockers, IEnumerable<Rect2> added, IEnumerable<(Rect2 From, Rect2 To)> moved)
    {
        List<Rect2> made = [.. blockers];
        foreach (Rect2 body in added)
        {
            made.Remove(body);
        }

        foreach ((Rect2 from, Rect2 to) in moved)
        {
            if (to.Size != Vector2.Zero)
            {
                made.Remove(to);
            }

            if (from.Size != Vector2.Zero)
            {
                made.Add(from);
            }
        }

        return made;
    }

    /// <summary>Lays out the props of a base on a city: the rooms of the base building in order, and the yard of the manor or the roof of a building.</summary>
    public static BaseLayout ForCity(CityMap city, int baseBuilding, IEnumerable<string> projects, int seed, Func<ZoneInfo, IReadOnlyList<Rect2>?>? blockers = null, BaseDayLook day = BaseDayLook.None, int capacity = 0, IReadOnlyCollection<Specialist>? specialists = null)
    {
        BuildingInfo building = city.Buildings[baseBuilding];
        List<BaseSpace> rooms = [.. building.Rooms.OrderBy(r => r).Select(r => SpaceOf(city, city.Zones[r], blockers?.Invoke(city.Zones[r])))];
        BaseSpace? outdoor = building.IsManor ? SpaceOf(city, city.Zones[city.Manor.YardZone], blockers?.Invoke(city.Zones[city.Manor.YardZone])) : building.HasRoof ? SpaceOf(city, city.Zones[building.Roof], blockers?.Invoke(city.Zones[building.Roof])) : null;
        return Build(rooms, outdoor, projects, seed, true, day, capacity, specialists);
    }
}
