namespace Markwardt.ZombieSurvival;

/// <summary>A stretch of street with one sidewalk style and one curb style.</summary>
/// <param name="X0">Left edge, a multiple of 32.</param>
/// <param name="X1">Right edge, a multiple of 32 or the end of the chunk or street.</param>
/// <param name="Sidewalk">The sidewalk style from <see cref="GroundDetail.SidewalkStyles"/>.</param>
/// <param name="Curb">The curb style from <see cref="GroundDetail.CurbStyles"/>.</param>
/// <param name="Seam">Whether the left edge is where a new run of styles begins, as opposed to a chunk edge inside a run.</param>
public readonly record struct GroundSegment(float X0, float X1, int Sidewalk, int Curb, bool Seam = false);

/// <summary>A flat mark placed on the ground, by its top left corner.</summary>
/// <param name="Mark">Which mark.</param>
/// <param name="X">Left edge.</param>
/// <param name="Y">Top edge.</param>
/// <param name="Flip">Whether it is mirrored.</param>
public readonly record struct GroundMarkAt(GroundMark Mark, float X, float Y, bool Flip);

/// <summary>A strip of grass along the edge of a sidewalk.</summary>
/// <param name="X0">Left edge.</param>
/// <param name="X1">Right edge.</param>
/// <param name="Y">Top edge.</param>
/// <param name="Height">Height of the strip.</param>
public readonly record struct GrassStrip(float X0, float X1, float Y, float Height);

/// <summary>Plans the ground detail of a street chunk from the zone seed and the district: sidewalk and curb styles, painted marks and grass edges. Pure and seeded, so every peer paints the same street, and it paints nothing itself.</summary>
public static class GroundPlan
{
    private static readonly float[][] sidewalkWeights =
    [
        [4, 1, 1, 3, 0, 0, 0, 2, 1, 0, 2, 1],
        [4, 3, 2, 1, 0, 0, 0, 3, 0, 0, 0, 2],
        [2, 3, 0, 1, 0, 0, 3, 1, 0, 3, 0, 0],
        [3, 4, 0, 2, 0, 0, 0, 1, 0, 1, 2, 2],
        [1, 0, 0, 5, 0, 0, 0, 0, 0, 3, 0, 0],
        [2, 0, 0, 5, 0, 0, 0, 0, 0, 4, 0, 0],
        [1, 0, 0, 0, 4, 0, 3, 1, 2, 0, 3, 0],
        [1, 0, 4, 0, 0, 4, 0, 3, 5, 0, 2, 1],
    ];

    private static readonly float[][] curbWeights =
    [
        [6, 0, 0, 0, 1, 1, 0, 0],
        [4, 2, 0, 1, 2, 0, 0, 0],
        [3, 2, 0, 1, 2, 0, 2, 0],
        [4, 1, 0, 2, 1, 0, 0, 0],
        [3, 3, 0, 0, 0, 0, 2, 0],
        [3, 3, 0, 0, 2, 0, 2, 0],
        [2, 0, 4, 0, 2, 0, 0, 2],
        [1, 0, 6, 0, 1, 2, 0, 1],
    ];

    /// <summary>Returns whether the district marks its lane with a solid double yellow line instead of a worn dash.</summary>
    public static bool SolidLane(District district)
        => district is District.Midtown or District.Downtown or District.Medical;

    /// <summary>Returns the styles that can be chosen in a district, for tests and for painting ahead.</summary>
    public static (IReadOnlyList<int> Sidewalks, IReadOnlyList<int> Curbs) StylesOf(District district)
        => ([.. Enumerable.Range(0, GroundDetail.SidewalkStyles).Where(i => sidewalkWeights[(int)district][i] > 0)], [.. Enumerable.Range(0, GroundDetail.CurbStyles).Where(i => curbWeights[(int)district][i] > 0)]);

    /// <summary>Gets the shortest run of one sidewalk style, except for the last run of a street.</summary>
    public static readonly float MinRun = 1792f;

    /// <summary>Gets the longest run of one sidewalk style before a short remainder is merged into it.</summary>
    public static readonly float MaxRun = 4000f;

    /// <summary>Gets the shortest remainder at the end of a street that keeps a run of its own; a shorter one joins the run before it.</summary>
    public static readonly float MinRemainder = 1024f;

    /// <summary>Splits a whole street into long runs of 1792 to 4000 px that each keep one sidewalk and curb style, so a street holds the same pavement for a long way. Boundaries are multiples of 32, the sidewalk differs from the run before, and the curb stays or changes. It depends only on the zone seed, width and district, so every chunk and peer gets the same runs.</summary>
    public static List<GroundSegment> Runs(int zoneSeed, float zoneWidth, District district)
    {
        SeededRandom random = SeededRandom.From(zoneSeed, 46, -1);
        List<GroundSegment> runs = [];
        float x = 0f;
        int sidewalk = -1;
        int curb = -1;
        while (x < zoneWidth - 0.5f)
        {
            float end = Math.Min(zoneWidth, x + (32f * random.Int((int)(MinRun / 32f), (int)(MaxRun / 32f) + 1)));
            if (zoneWidth - end < MinRemainder)
            {
                end = zoneWidth;
            }

            float[] weights = [.. sidewalkWeights[(int)district]];
            if (sidewalk >= 0)
            {
                weights[sidewalk] = 0f;
            }

            sidewalk = random.Weighted(weights);
            if (curb < 0 || random.Chance(0.5f))
            {
                curb = random.Weighted(curbWeights[(int)district]);
            }

            runs.Add(new GroundSegment(x, end, sidewalk, curb, x > 0f));
            x = end;
        }

        return runs;
    }

    /// <summary>Returns the part of the runs of a street inside the x range of one chunk, so the segments of neighbouring chunks join without a seam.</summary>
    public static List<GroundSegment> Segments(int zoneSeed, float x0, float x1, float zoneWidth, District district)
    {
        List<GroundSegment> segments = [];
        foreach (GroundSegment run in Runs(zoneSeed, zoneWidth, district))
        {
            float left = Math.Max(x0, run.X0);
            float right = Math.Min(x1, run.X1);
            if (right > left + 0.5f)
            {
                segments.Add(run with { X0 = left, X1 = right, Seam = run.Seam && left == run.X0 });
            }
        }

        return segments;
    }

    /// <summary>Plans the flat marks of a chunk: crosswalks with stop lines, lane arrows, parking bays, drains, covers, patches, puddles, leaves, litter and weeds.</summary>
    public static List<GroundMarkAt> Marks(int zoneSeed, int chunk, float x0, float x1, float zoneWidth, District district)
    {
        SeededRandom random = SeededRandom.From(zoneSeed, 47, chunk);
        List<GroundMarkAt> marks = [];
        float baseY = CityMap.BaseY;
        float low = Math.Max(x0, 60f) + 40f;
        float high = Math.Min(x1, zoneWidth - 60f) - 70f;
        if (high <= low)
        {
            return marks;
        }

        float X()
            => random.Range(low, high);

        float BackWalk()
            => baseY + random.Range(6f, 26f);

        float FrontWalk()
            => baseY + random.Range(126f, 142f);

        float Walk()
            => random.Chance(0.5f) ? BackWalk() : FrontWalk();

        bool paved = district != District.OldTown;
        float crosswalk = district switch { District.Suburbs or District.Medical => 0.5f, District.Midtown => 0.65f, District.Downtown => 0.5f, District.Military => 0.3f, District.Industrial => 0.2f, District.Waterfront => 0.3f, _ => 0f };
        float crossX = -1000f;
        if (random.Chance(crosswalk))
        {
            crossX = X();
            marks.Add(new GroundMarkAt(GroundMark.Crosswalk, crossX, baseY + 49f, false));
            marks.Add(new GroundMarkAt(GroundMark.StopLine, crossX + 38f, baseY + 50f, false));
            marks.Add(new GroundMarkAt(GroundMark.StopLine, crossX - 10f, baseY + 82f, false));
        }

        bool Clear(float x, float width)
            => x + width < crossX - 14f || x > crossX + 48f;

        if (paved)
        {
            if (random.Chance(0.7f))
            {
                float ax = X();
                if (Clear(ax, 28f))
                {
                    marks.Add(new GroundMarkAt(GroundMark.Arrow, ax, baseY + 58f, true));
                }
            }

            if (random.Chance(0.6f))
            {
                float ax = X();
                if (Clear(ax, 28f))
                {
                    marks.Add(new GroundMarkAt(GroundMark.Arrow, ax, baseY + 90f, false));
                }
            }

            float bays = district switch { District.Suburbs or District.Midtown or District.Medical => 0.55f, District.Downtown => 0.3f, _ => 0.1f };
            if (random.Chance(bays))
            {
                float bx = X();
                if (Clear(bx, 58f))
                {
                    marks.Add(new GroundMarkAt(GroundMark.ParkingBays, bx, random.Chance(0.5f) ? baseY + 49f : baseY + 91f, false));
                }
            }

            for (int i = random.Int(0, 2); i > 0; i--)
            {
                marks.Add(new GroundMarkAt(GroundMark.DrainGrate, X(), random.Chance(0.5f) ? baseY + 49f : baseY + 105f, false));
            }

            if (random.Chance(0.6f))
            {
                marks.Add(new GroundMarkAt(random.Chance(0.7f) ? GroundMark.ManholeRound : GroundMark.ManholeUtility, X(), baseY + random.Range(56f, 98f), false));
            }

            float damage = district is District.Industrial or District.Military or District.Downtown or District.Medical ? 0.6f : 0.25f;
            if (random.Chance(damage))
            {
                marks.Add(new GroundMarkAt(random.Chance(0.5f) ? GroundMark.TarPatch : GroundMark.Pothole, X(), baseY + random.Range(54f, 98f), false));
            }

            if (random.Chance(damage))
            {
                marks.Add(new GroundMarkAt(GroundMark.LongCrack, X(), baseY + random.Range(54f, 100f), random.Chance(0.5f)));
            }
        }

        int puddles = district switch { District.Waterfront => random.Int(3, 5), District.Suburbs or District.Midtown or District.OldTown => random.Int(0, 2), _ => random.Int(0, 1) };
        for (int i = 0; i < puddles; i++)
        {
            bool wide = random.Chance(0.5f);
            marks.Add(new GroundMarkAt(wide ? GroundMark.PuddleWide : GroundMark.PuddleSmall, X(), random.Chance(0.4f) ? Walk() : baseY + random.Range(54f, 100f), false));
        }

        int leaves = district switch { District.Suburbs or District.OldTown => random.Int(2, 4), District.Midtown or District.Medical => random.Int(0, 2), _ => random.Int(0, 1) };
        for (int i = 0; i < leaves; i++)
        {
            marks.Add(new GroundMarkAt(random.Chance(0.3f) ? GroundMark.LeafPile : GroundMark.Leaves, X(), random.Chance(0.3f) ? baseY + (random.Chance(0.5f) ? 28f : 104f) : Walk(), random.Chance(0.5f)));
        }

        int litter = district switch { District.Downtown => random.Int(2, 5), District.Midtown or District.Industrial => random.Int(1, 3), District.Waterfront => random.Int(1, 2), _ => random.Int(0, 1) };
        for (int i = 0; i < litter; i++)
        {
            marks.Add(new GroundMarkAt(random.Chance(0.35f) ? GroundMark.Cup : GroundMark.Litter, X(), random.Chance(0.6f) ? Walk() : baseY + random.Range(54f, 100f), random.Chance(0.5f)));
        }

        int weeds = district switch { District.Industrial or District.OldTown => random.Int(2, 4), District.Medical or District.Waterfront or District.Suburbs => random.Int(0, 2), _ => random.Int(0, 1) };
        for (int i = 0; i < weeds; i++)
        {
            marks.Add(new GroundMarkAt(GroundMark.Weeds, X(), Walk(), random.Chance(0.5f)));
        }

        // The fifth round marks come last from the same stream, so every mark above is where it was.
        if (paved)
        {
            float wear = district is District.Industrial or District.Military or District.Downtown or District.Medical ? 0.55f : 0.25f;
            if (crossX < -900f && random.Chance(crosswalk * 0.6f))
            {
                float lx = X();
                marks.Add(new GroundMarkAt(GroundMark.LadderCrosswalk, lx, baseY + 49f, false));
                marks.Add(new GroundMarkAt(GroundMark.StopLine, lx + 38f, baseY + 50f, false));
            }

            if (random.Chance(wear))
            {
                float px = X();
                if (Clear(px, 46f))
                {
                    marks.Add(new GroundMarkAt(GroundMark.AsphaltPatch, px, baseY + random.Range(54f, 90f), random.Chance(0.5f)));
                }
            }

            if (random.Chance(district is District.Industrial or District.Downtown or District.Military ? 0.6f : 0.3f))
            {
                marks.Add(new GroundMarkAt(GroundMark.OilStain, X(), baseY + random.Range(54f, 100f), random.Chance(0.5f)));
            }

            if (random.Chance(0.3f))
            {
                float sx = X();
                if (Clear(sx, 56f))
                {
                    marks.Add(new GroundMarkAt(GroundMark.SkidMarks, sx, baseY + random.Range(54f, 96f), random.Chance(0.5f)));
                }
            }

            if (district is District.Suburbs or District.Medical or District.Midtown && random.Chance(0.3f))
            {
                float hx = X();
                if (Clear(hx, 14f))
                {
                    marks.Add(new GroundMarkAt(GroundMark.SpeedHump, hx, baseY + 52f, false));
                }
            }

            if (district is District.Downtown or District.Military or District.Industrial && random.Chance(0.5f))
            {
                marks.Add(new GroundMarkAt(GroundMark.BrokenGlass, X(), random.Chance(0.5f) ? Walk() : baseY + random.Range(54f, 100f), random.Chance(0.5f)));
            }
        }

        if (district is District.Suburbs or District.OldTown && random.Chance(0.08f))
        {
            marks.Add(new GroundMarkAt(GroundMark.ChalkHopscotch, X(), Walk(), false));
        }

        // The seventh round marks come after everything else from the same stream, so every mark above is where it was.
        PlanEighth(random, marks, district, baseY, low, high, crossX);
        PlanNinth(SeededRandom.From(zoneSeed, 49, chunk), marks, district, baseY, low, high, crossX);
        PlanEleventh(SeededRandom.From(zoneSeed, 51, chunk), marks, district, baseY, low, high, crossX);
        PlanFifteenth(SeededRandom.From(zoneSeed, 53, chunk), marks, district, baseY, low, high, crossX);
        return marks;
    }

    /// <summary>Plans the grass edges of a chunk: flat green along the curb side of the sidewalks of the Suburbs and the Medical District, a few in Midtown.</summary>
    public static List<GrassStrip> Grass(int zoneSeed, int chunk, float x0, float x1, District district)
    {
        SeededRandom random = SeededRandom.From(zoneSeed, 48, chunk);
        List<GrassStrip> strips = [];
        int count = district switch { District.Suburbs => random.Int(2, 4), District.Medical => random.Int(1, 2), District.Midtown => random.Int(0, 1), _ => 0 };
        float baseY = CityMap.BaseY;
        for (int i = 0; i < count; i++)
        {
            float length = random.Range(48f, 190f);
            float start = random.Range(x0, Math.Max(x0, x1 - length));
            bool back = random.Chance(0.5f);
            strips.Add(new GrassStrip(start, Math.Min(x1, start + length), back ? baseY + 29f : baseY + 124f, back ? 7f : 6f));
        }

        return strips;
    }

    // Road surfaces, repairs, rails, drains, puddle shapes and decals of the seventh round.
    private static void PlanEighth(SeededRandom random, List<GroundMarkAt> marks, District district, float baseY, float low, float high, float crossX)
    {
        float X()
            => random.Range(low, high);

        float Road()
            => baseY + random.Range(54f, 92f);

        bool Free(float x, float width)
            => x + width < crossX - 14f || x > crossX + 48f;

        void Add(GroundMark mark, float x, float y, float width, bool flip = false)
        {
            if (Free(x, width) || mark is GroundMark.Boardwalk or GroundMark.GutterDrain)
            {
                marks.Add(new GroundMarkAt(mark, x, y, flip));
            }
        }

        switch (district)
        {
            case District.OldTown:
                if (random.Chance(0.7f))
                {
                    Add(GroundMark.CobbleRoad, X(), baseY + random.Range(52f, 66f), 84f);
                }

                if (random.Chance(0.6f))
                {
                    Add(GroundMark.CobbleRoad, X(), baseY + random.Range(74f, 90f), 84f, random.Chance(0.5f));
                }

                if (random.Chance(0.35f))
                {
                    Add(GroundMark.TramRails, X(), baseY + random.Range(66f, 80f), 128f);
                }

                break;
            case District.Industrial:
                if (random.Chance(0.65f))
                {
                    Add(GroundMark.ConcreteSlabs, X(), baseY + random.Range(52f, 70f), 96f);
                }

                if (random.Chance(0.5f))
                {
                    Add(GroundMark.ConcreteSlabs, X(), baseY + random.Range(72f, 88f), 96f, random.Chance(0.5f));
                }

                if (random.Chance(0.35f))
                {
                    Add(GroundMark.PaintSpill, X(), Road(), 34f, random.Chance(0.5f));
                }

                break;
            case District.Military:
                if (random.Chance(0.7f))
                {
                    Add(GroundMark.GravelScatter, X(), Road(), 70f, random.Chance(0.5f));
                }

                if (random.Chance(0.45f))
                {
                    Add(GroundMark.ShellScatter, X(), Road(), 36f, random.Chance(0.5f));
                }

                break;
            case District.Waterfront:
                if (random.Chance(0.6f))
                {
                    marks.Add(new GroundMarkAt(GroundMark.Boardwalk, X(), baseY + random.Range(8f, 20f), random.Chance(0.5f)));
                }

                if (random.Chance(0.45f))
                {
                    Add(GroundMark.SandDrift, X(), Road(), 60f, random.Chance(0.5f));
                }

                break;
            case District.Downtown or District.Midtown:
                if (random.Chance(district == District.Downtown ? 0.15f : 0.1f))
                {
                    Add(GroundMark.TramRails, X(), baseY + random.Range(66f, 80f), 128f);
                }

                break;
        }

        if (district != District.OldTown && random.Chance(0.3f))
        {
            Add(GroundMark.RoadRepair, X(), baseY + random.Range(54f, 96f), 100f, random.Chance(0.5f));
        }

        if (random.Chance(0.4f))
        {
            marks.Add(new GroundMarkAt(GroundMark.GutterDrain, X(), baseY + (random.Chance(0.5f) ? 44f : 108f), random.Chance(0.5f)));
        }

        float rain = district switch { District.Waterfront => 0.8f, District.Suburbs or District.OldTown => 0.35f, _ => 0.25f };
        if (random.Chance(rain))
        {
            GroundMark puddle = random.Pick([GroundMark.PuddleLong, GroundMark.PuddleRing, GroundMark.PuddleChain]);
            Add(puddle, X(), random.Chance(0.4f) ? baseY + (random.Chance(0.5f) ? 14f : 132f) : Road(), 70f, random.Chance(0.5f));
        }

        if (district is District.Suburbs or District.OldTown or District.Waterfront && random.Chance(0.08f))
        {
            Add(GroundMark.FeatherScatter, X(), baseY + random.Range(10f, 130f), 30f, random.Chance(0.5f));
        }

        if (district is District.Suburbs or District.Medical or District.OldTown or District.Waterfront && random.Chance(0.3f))
        {
            marks.Add(new GroundMarkAt(GroundMark.TrampledGrass, X(), baseY + random.Range(10f, 24f), random.Chance(0.5f)));
        }
    }

    // Round eight marks come from a stream of their own, so every mark of the older rounds is where it was.
    private static void PlanNinth(SeededRandom random, List<GroundMarkAt> marks, District district, float baseY, float low, float high, float crossX)
    {
        float X()
            => random.Range(low, high);

        void Add(GroundMark mark, float chance, float y, float width)
        {
            if (!random.Chance(chance))
            {
                return;
            }

            float x = X();
            if (x + width < crossX - 14f || x > crossX + 48f)
            {
                marks.Add(new GroundMarkAt(mark, x, y, random.Chance(0.5f)));
            }
        }

        float road = baseY + random.Range(54f, 92f);
        float walk = baseY + (random.Chance(0.5f) ? random.Range(8f, 20f) : random.Range(128f, 138f));
        switch (district)
        {
            case District.Suburbs:
                Add(GroundMark.LeafDrift, 0.5f, walk, 48f);
                Add(GroundMark.ChalkArrows, 0.2f, walk, 64f);
                Add(GroundMark.FootprintTrail, 0.2f, walk, 80f);
                break;
            case District.Midtown:
                Add(GroundMark.PaperLitter, 0.4f, road, 52f);
                Add(GroundMark.StallLines, 0.3f, baseY + random.Range(54f, 60f), 88f);
                Add(GroundMark.LeafDrift, 0.25f, walk, 48f);
                break;
            case District.Downtown:
                Add(GroundMark.PaperLitter, 0.55f, road, 52f);
                Add(GroundMark.ScorchMark, 0.35f, road, 44f);
                Add(GroundMark.StallLines, 0.2f, baseY + random.Range(54f, 60f), 88f);
                break;
            case District.Medical:
                Add(GroundMark.StallLines, 0.45f, baseY + random.Range(54f, 60f), 88f);
                Add(GroundMark.LeafDrift, 0.3f, walk, 48f);
                Add(GroundMark.FootprintTrail, 0.2f, walk, 80f);
                break;
            case District.Industrial:
                Add(GroundMark.RustStreak, 0.5f, baseY + random.Range(40f, 70f), 30f);
                Add(GroundMark.MudTracks, 0.45f, road, 104f);
                Add(GroundMark.ScorchMark, 0.3f, road, 44f);
                Add(GroundMark.TarSeam, 0.4f, road, 96f);
                break;
            case District.Military:
                Add(GroundMark.MudTracks, 0.6f, road, 104f);
                Add(GroundMark.ChalkArrows, 0.3f, walk, 64f);
                Add(GroundMark.ScorchMark, 0.3f, road, 44f);
                Add(GroundMark.FootprintTrail, 0.35f, walk, 80f);
                break;
            case District.Waterfront:
                Add(GroundMark.KelpWrack, 0.6f, road, 60f);
                Add(GroundMark.RustStreak, 0.3f, baseY + random.Range(40f, 70f), 30f);
                Add(GroundMark.FootprintTrail, 0.25f, walk, 80f);
                break;
            case District.OldTown:
                Add(GroundMark.LeafDrift, 0.45f, walk, 48f);
                Add(GroundMark.TarSeam, 0.3f, road, 96f);
                Add(GroundMark.ChalkArrows, 0.2f, walk, 64f);
                Add(GroundMark.PaperLitter, 0.2f, road, 52f);
                break;
        }
    }

    // Round eleven marks come from a stream of their own after every older mark: chalked quarantine lines where the cordons were, tracks of heavy vehicles and the debris of collapses.
    private static void PlanEleventh(SeededRandom random, List<GroundMarkAt> marks, District district, float baseY, float low, float high, float crossX)
    {
        void Add(GroundMark mark, float chance, float y, float width)
        {
            if (!random.Chance(chance))
            {
                return;
            }

            float x = random.Range(low, high);
            if (x + width < crossX - 14f || x > crossX + 48f)
            {
                marks.Add(new GroundMarkAt(mark, x, y, random.Chance(0.5f)));
            }
        }

        float road = baseY + random.Range(54f, 92f);
        float walk = baseY + (random.Chance(0.5f) ? random.Range(8f, 20f) : random.Range(128f, 138f));
        switch (district)
        {
            case District.Medical:
                Add(GroundMark.ChalkTally, 0.45f, walk, 64f);
                Add(GroundMark.DebrisScatter, 0.15f, road, 56f);
                break;
            case District.Military:
                Add(GroundMark.ChalkTally, 0.3f, walk, 64f);
                Add(GroundMark.TireTracks, 0.45f, road, 112f);
                Add(GroundMark.DebrisScatter, 0.25f, road, 56f);
                break;
            case District.Downtown:
                Add(GroundMark.ChalkTally, 0.25f, walk, 64f);
                Add(GroundMark.TireTracks, 0.25f, road, 112f);
                Add(GroundMark.DebrisScatter, 0.5f, road, 56f);
                break;
            case District.Midtown:
                Add(GroundMark.ChalkTally, 0.2f, walk, 64f);
                Add(GroundMark.DebrisScatter, 0.3f, road, 56f);
                break;
            case District.Industrial:
                Add(GroundMark.TireTracks, 0.5f, road, 112f);
                Add(GroundMark.DebrisScatter, 0.35f, road, 56f);
                break;
            case District.Waterfront:
                Add(GroundMark.TireTracks, 0.3f, road, 112f);
                Add(GroundMark.DebrisScatter, 0.2f, walk, 56f);
                break;
            case District.OldTown:
                Add(GroundMark.DebrisScatter, 0.35f, road, 56f);
                break;
            default:
                Add(GroundMark.DebrisScatter, 0.2f, road, 56f);
                break;
        }
    }

    // Round fifteen marks come from a stream of their own after every older mark: dropped masks and lime lines where a cordon stood, spent flares where the army held a road, and the gutter litter of an ordinary street.
    private static void PlanFifteenth(SeededRandom random, List<GroundMarkAt> marks, District district, float baseY, float low, float high, float crossX)
    {
        void Add(GroundMark mark, float chance, float y, float width)
        {
            if (!random.Chance(chance))
            {
                return;
            }

            float x = random.Range(low, high);
            if (x + width < crossX - 14f || x > crossX + 48f)
            {
                marks.Add(new GroundMarkAt(mark, x, y, random.Chance(0.5f)));
            }
        }

        float road = baseY + random.Range(54f, 92f);
        float walk = baseY + (random.Chance(0.5f) ? random.Range(8f, 20f) : random.Range(128f, 138f));
        float gutter = baseY + random.Range(120f, 130f);
        switch (district)
        {
            case District.Medical:
                Add(GroundMark.DroppedMasks, 0.5f, gutter, 56f);
                Add(GroundMark.LimeLine, 0.3f, road, 112f);
                break;
            case District.Military:
                Add(GroundMark.SpentFlares, 0.45f, road, 48f);
                Add(GroundMark.LimeLine, 0.25f, road, 112f);
                break;
            case District.Downtown:
                Add(GroundMark.DroppedMasks, 0.3f, gutter, 56f);
                Add(GroundMark.SpentFlares, 0.2f, road, 48f);
                Add(GroundMark.GutterLitter, 0.4f, gutter, 64f);
                break;
            case District.Midtown:
                Add(GroundMark.DroppedMasks, 0.25f, gutter, 56f);
                Add(GroundMark.GutterLitter, 0.5f, gutter, 64f);
                break;
            case District.Industrial:
                Add(GroundMark.SpentFlares, 0.2f, road, 48f);
                Add(GroundMark.GutterLitter, 0.45f, gutter, 64f);
                break;
            case District.Waterfront:
                Add(GroundMark.GutterLitter, 0.45f, gutter, 64f);
                Add(GroundMark.SpentFlares, 0.15f, road, 48f);
                break;
            case District.OldTown:
                Add(GroundMark.LimeLine, 0.3f, road, 112f);
                Add(GroundMark.GutterLitter, 0.3f, gutter, 64f);
                break;
            default:
                Add(GroundMark.GutterLitter, 0.5f, gutter, 64f);
                Add(GroundMark.DroppedMasks, 0.2f, gutter, 56f);
                break;
        }
    }
}
