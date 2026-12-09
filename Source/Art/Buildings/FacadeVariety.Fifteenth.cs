namespace Markwardt.ZombieSurvival;

/// <summary>
/// The round fifteen wall and roof details, from a random of their own and run after every older piece so nothing moves: two small wall details that belong to each district (a bicycle left against a house, a pried open cash machine, a drained hand sanitizer unit, camouflage netting, a chain hoist, a drying net, a street lantern bracket and so on) and a few roof pieces
/// (a weather vane, a searchlight on a stand, a window cleaning gantry, a signal mast and a survivor's tarp). Every piece is a shape, never lettering, and stands only on plain wall or a level stretch of the measured roof line.
/// </summary>
internal static partial class FacadeVariety
{
    private sealed record WallDetail(string Name, int Width, int Height, int FromAbove, int ToAbove, Action<FacadeContext, RandomNumberGenerator, int, int> Paint);

    private static readonly Dictionary<District, WallDetail[]> fifteenthWall = new()
    {
        [District.Suburbs] = [new("BikeLean", 16, 10, 0, 1, BikeLean), new("BedsheetBanner", 12, 16, 24, 50, BedsheetBanner)],
        [District.Midtown] = [new("RollGrille", 20, 12, 0, 1, RollGrille), new("TimetableFrame", 8, 13, 10, 18, TimetableFrame)],
        [District.Downtown] = [new("HoseCabinet", 9, 12, 6, 26, HoseCabinet), new("PriedAtm", 12, 16, 0, 1, PriedAtm)],
        [District.Medical] = [new("SanitizerUnit", 5, 9, 12, 20, SanitizerUnit), new("HazardBin", 10, 14, 0, 1, HazardBin)],
        [District.Military] = [new("CamoNet", 24, 14, 14, 40, CamoNet), new("FloodlightBracket", 10, 8, 30, 50, FloodlightBracket)],
        [District.Industrial] = [new("ChainHoist", 8, 22, 26, 46, ChainHoist), new("CylinderRack", 16, 20, 0, 1, CylinderRack)],
        [District.Waterfront] = [new("NetDrape", 22, 16, 14, 34, NetDrape), new("CrabTraps", 16, 12, 0, 1, CrabTraps)],
        [District.OldTown] = [new("LanternBracket", 8, 16, 20, 34, LanternBracket), new("IvyPatch", 14, 24, 0, 1, IvyPatch)],
    };

    /// <summary>Gets the names of the wall details round fifteen draws for a district, which the tests and the sheet look for.</summary>
    public static IReadOnlyList<string> FifteenthWallNames(District district) => [.. fifteenthWall[district].Select(d => d.Name)];

    /// <summary>Gets the names of the roof items round fifteen can draw.</summary>
    public static IReadOnlyList<string> FifteenthRoofNames { get; } = ["Weathervane", "SearchlightStand", "CleanerGantry", "SignalMast", "SurvivorTarp"];

    private static void FifteenthPass(FacadeContext f)
    {
        if (f.H < 50)
        {
            return;
        }

        RandomNumberGenerator r = new() { Seed = ((ulong)(uint)f.Seed * 2654435769UL) + 1515UL };
        r.Randi();
        if (f.District is { } district && fifteenthWall.TryGetValue(district, out WallDetail[]? details))
        {
            foreach (WallDetail detail in details)
            {
                if (r.Randf() > 0.4f || !Spot(f, r, detail.Width, detail.Height, detail.FromAbove, detail.ToAbove, out int x, out int y))
                {
                    continue;
                }

                detail.Paint(f, r, x, y);
                f.Use(x, y, detail.Width, detail.Height);
                f.Features.Add(detail.Name);
                f.DetailSpots[detail.Name] = new Rect2I(x, y, detail.Width, detail.Height);
            }
        }

        RoofFifteenth(f, r);
    }

    private static void RoofFifteenth(FacadeContext f, RandomNumberGenerator r)
    {
        if (f.H < 60)
        {
            return;
        }

        float roll = r.Randf();
        switch (f.District)
        {
            case District.Suburbs or District.OldTown when roll < 0.28f:
                Piece(f, r, "Weathervane", 10, 16, Weathervane);
                return;
            case District.Military when roll < 0.5f:
                Piece(f, r, "SearchlightStand", 16, 22, SearchlightStand);
                return;
            case District.Midtown or District.Downtown when roll < 0.4f && f.Kind is BuildingKind.Office or BuildingKind.Highrise or BuildingKind.Hotel or BuildingKind.Bank && f.H >= 90:
                Piece(f, r, "CleanerGantry", 30, 16, CleanerGantry);
                return;
            case District.Waterfront when roll < 0.4f:
                Piece(f, r, "SignalMast", 10, 30, SignalMast);
                return;
        }

        if (roll > 0.94f)
        {
            Piece(f, r, "SurvivorTarp", 26, 12, SurvivorTarp);
        }
    }

    private static void Ring(FacadeContext f, int x, int y, int size, Color color, Color hole)
    {
        f.C.Ellipse(x, y, size, size, color);
        f.C.Ellipse(x + 1, y + 1, size - 2, size - 2, hole);
    }

    private static void BikeLean(FacadeContext f, RandomNumberGenerator r, int x, int y)
    {
        Color wall = f.C.Get(x, y);
        Color tire = new(0.14f, 0.14f, 0.16f);
        Color frame = f.Pick(new Color(0.76f, 0.2f, 0.2f), new Color(0.2f, 0.4f, 0.7f), new Color(0.84f, 0.7f, 0.2f));
        Ring(f, x, y + 3, 7, tire, wall);
        Ring(f, x + 9, y + 3, 7, tire, wall);
        f.C.Line(x + 3, y + 6, x + 7, y + 3, frame);
        f.C.Line(x + 7, y + 3, x + 12, y + 6, frame);
        f.C.Line(x + 3, y + 6, x + 12, y + 6, frame);
        f.C.Line(x + 12, y + 6, x + 11, y + 1, tire);
        f.C.Rect(x + 10, y, 3, 1, tire);
        f.C.Rect(x + 4, y + 1, 4, 1, tire);
        f.C.Line(x + 7, y + 3, x + 6, y + 2, tire);
    }

    private static void BedsheetBanner(FacadeContext f, RandomNumberGenerator r, int x, int y)
    {
        Color sheet = new(0.88f, 0.87f, 0.82f);
        Color rope = new(0.3f, 0.26f, 0.22f);
        f.C.Rect(x, y + 1, 12, 13, sheet);
        f.C.Rect(x, y + 13, 12, 1, sheet.Darkened(0.2f));
        f.C.Rect(x + 4, y + 2, 1, 11, sheet.Darkened(0.08f));
        f.C.Rect(x + 8, y + 2, 1, 11, sheet.Darkened(0.08f));
        f.C.Rect(x, y, 2, 2, rope);
        f.C.Rect(x + 10, y, 2, 2, rope);
        Color paint = new(0.72f, 0.16f, 0.14f);
        f.C.Line(x + 2, y + 5, x + 5, y + 8, paint);
        f.C.Line(x + 5, y + 8, x + 7, y + 5, paint);
        f.C.Line(x + 7, y + 5, x + 10, y + 9, paint);
        f.C.Line(x + 2, y + 5, x + 2, y + 4, paint);
    }

    private static void RollGrille(FacadeContext f, RandomNumberGenerator r, int x, int y)
    {
        Color steel = new(0.52f, 0.54f, 0.56f);
        f.C.Rect(x, y, 20, 9, steel);
        for (int row = 1; row < 9; row += 2)
        {
            f.C.Rect(x, y + row, 20, 1, steel.Darkened(0.22f));
        }

        f.C.Rect(x, y, 20, 1, steel.Lightened(0.2f));
        f.C.Rect(x, y + 8, 20, 2, steel.Darkened(0.3f));
        f.C.Rect(x + 9, y + 8, 3, 2, new Color(0.84f, 0.7f, 0.2f));
        f.C.Rect(x + 1, y + 10, 18, 2, new Color(0.08f, 0.08f, 0.1f));
    }

    private static void TimetableFrame(FacadeContext f, RandomNumberGenerator r, int x, int y)
    {
        Color frame = new(0.2f, 0.28f, 0.4f);
        f.C.Rect(x, y, 8, 13, frame);
        f.C.Rect(x + 1, y + 1, 6, 11, new Color(0.84f, 0.84f, 0.8f));
        for (int i = 0; i < 4; i++)
        {
            f.C.Rect(x + 2, y + 2 + (i * 3), 4 - (i % 2), 1, new Color(0.56f, 0.56f, 0.56f));
        }

        f.C.Line(x + 1, y + 1, x + 6, y + 11, new Color(0.9f, 0.9f, 0.9f, 0.7f));
    }

    private static void HoseCabinet(FacadeContext f, RandomNumberGenerator r, int x, int y)
    {
        Color red = new(0.74f, 0.16f, 0.14f);
        f.C.Rect(x, y, 9, 12, red.Darkened(0.4f));
        f.C.Rect(x + 1, y + 1, 7, 10, red);
        f.C.Rect(x + 2, y + 2, 5, 7, new Color(0.34f, 0.46f, 0.56f));
        f.C.Ellipse(x + 3, y + 3, 3, 3, new Color(0.7f, 0.2f, 0.16f));
        f.C.Line(x + 2, y + 8, x + 6, y + 3, new Color(0.8f, 0.9f, 0.95f, 0.6f));
        f.C.Rect(x + 3, y + 10, 3, 1, new Color(0.9f, 0.9f, 0.86f));
    }

    private static void PriedAtm(FacadeContext f, RandomNumberGenerator r, int x, int y)
    {
        Color steel = new(0.32f, 0.34f, 0.38f);
        f.C.Rect(x, y, 12, 16, steel.Darkened(0.4f));
        f.C.Rect(x + 1, y + 1, 10, 15, steel);
        f.C.Rect(x + 2, y + 2, 8, 5, new Color(0.08f, 0.14f, 0.16f));
        f.C.Line(x + 3, y + 2, x + 8, y + 6, new Color(0.5f, 0.6f, 0.62f));
        for (int i = 0; i < 6; i++)
        {
            f.C.Set(x + 3 + ((i % 3) * 2), y + 8 + ((i / 3) * 2), steel.Lightened(0.3f));
        }

        f.C.Rect(x + 2, y + 12, 8, 3, new Color(0.04f, 0.04f, 0.06f));
        f.C.Line(x + 5, y + 12, x + 4, y + 15, new Color(0.7f, 0.2f, 0.14f));
        f.C.Rect(x + 1, y + 11, 10, 1, steel.Lightened(0.2f));
    }

    private static void SanitizerUnit(FacadeContext f, RandomNumberGenerator r, int x, int y)
    {
        Color white = new(0.9f, 0.92f, 0.92f);
        f.C.Rect(x, y, 5, 8, white.Darkened(0.35f));
        f.C.Rect(x + 1, y + 1, 3, 6, white);
        f.C.Rect(x + 1, y + 3, 3, 1, new Color(0.3f, 0.5f, 0.8f));
        f.C.Rect(x + 2, y + 8, 1, 1, new Color(0.7f, 0.76f, 0.8f));
    }

    private static void HazardBin(FacadeContext f, RandomNumberGenerator r, int x, int y)
    {
        Color body = new(0.9f, 0.5f, 0.1f);
        f.C.Rect(x, y, 10, 14, body.Darkened(0.45f));
        f.C.Rect(x + 1, y + 1, 8, 13, body);
        f.C.Rect(x, y, 10, 2, body.Darkened(0.3f));
        f.C.Ellipse(x + 3, y + 5, 4, 4, new Color(0.08f, 0.08f, 0.1f));
        f.C.Rect(x + 4, y + 6, 2, 2, body);
        f.C.Rect(x + 1, y + 11, 8, 1, new Color(0.1f, 0.1f, 0.12f));
    }

    private static void CamoNet(FacadeContext f, RandomNumberGenerator r, int x, int y)
    {
        Color olive = new(0.3f, 0.36f, 0.22f);
        Color[] tones = [olive, olive.Darkened(0.3f), olive.Lightened(0.15f), new Color(0.4f, 0.34f, 0.22f)];
        for (int py = 0; py < 14; py++)
        {
            int inset = py > 10 ? (py - 10) * 2 : 0;
            for (int px = inset; px < 24 - inset; px++)
            {
                f.C.Set(x + px, y + py, tones[(FacadeCanvas.Hash(px / 3, py / 3, f.Seed) & 3)]);
            }
        }

        f.C.Rect(x, y, 24, 1, new Color(0.18f, 0.16f, 0.12f));
        f.C.Rect(x, y, 2, 3, new Color(0.18f, 0.16f, 0.12f));
        f.C.Rect(x + 22, y, 2, 3, new Color(0.18f, 0.16f, 0.12f));
    }

    private static void FloodlightBracket(FacadeContext f, RandomNumberGenerator r, int x, int y)
    {
        Color steel = new(0.36f, 0.38f, 0.42f);
        f.C.Rect(x, y + 4, 5, 2, steel.Darkened(0.3f));
        f.C.Rect(x, y + 2, 2, 6, steel.Darkened(0.4f));
        f.C.Rect(x + 4, y, 6, 6, steel);
        f.C.Rect(x + 4, y, 6, 1, steel.Lightened(0.25f));
        f.C.Rect(x + 8, y + 1, 2, 4, new Color(0.84f, 0.82f, 0.66f));
    }

    private static void ChainHoist(FacadeContext f, RandomNumberGenerator r, int x, int y)
    {
        Color steel = new(0.34f, 0.36f, 0.4f);
        f.C.Rect(x, y, 8, 3, steel);
        f.C.Rect(x, y, 8, 1, steel.Lightened(0.2f));
        f.C.Rect(x + 2, y + 3, 4, 4, new Color(0.78f, 0.6f, 0.16f));
        for (int py = y + 7; py < y + 18; py += 2)
        {
            f.C.Rect(x + 3, py, 2, 1, steel.Darkened(0.2f));
        }

        f.C.Rect(x + 3, y + 18, 2, 2, steel);
        f.C.Rect(x + 2, y + 20, 3, 1, steel);
        f.C.Rect(x + 5, y + 19, 1, 2, steel);
    }

    private static void CylinderRack(FacadeContext f, RandomNumberGenerator r, int x, int y)
    {
        Color[] paints = [new Color(0.2f, 0.4f, 0.72f), new Color(0.74f, 0.18f, 0.16f), new Color(0.3f, 0.6f, 0.3f)];
        for (int i = 0; i < 3; i++)
        {
            int cx = x + 1 + (i * 5);
            Color paint = paints[(i + r.RandiRange(0, 2)) % 3];
            f.C.Rect(cx, y + 4, 4, 16, paint);
            f.C.Rect(cx, y + 4, 1, 16, paint.Lightened(0.25f));
            f.C.Rect(cx + 3, y + 4, 1, 16, paint.Darkened(0.3f));
            f.C.Ellipse(cx, y + 2, 4, 4, paint);
            f.C.Rect(cx + 1, y, 2, 2, new Color(0.7f, 0.66f, 0.3f));
        }

        f.C.Rect(x, y + 12, 15, 1, new Color(0.16f, 0.16f, 0.18f));
    }

    private static void NetDrape(FacadeContext f, RandomNumberGenerator r, int x, int y)
    {
        Color rope = new(0.46f, 0.36f, 0.2f);
        int[] hang = new int[22];
        for (int px = 0; px < 22; px++)
        {
            hang[px] = 6 + Math.Min(9, (Math.Min(px, 21 - px) / 2) + 3);
        }

        for (int px = 0; px < 22; px += 3)
        {
            f.C.Rect(x + px, y + 1, 1, hang[px], rope);
        }

        for (int py = 4; py < 15; py += 3)
        {
            for (int px = 0; px < 22; px++)
            {
                if (py < hang[px])
                {
                    f.C.Set(x + px, y + py, rope);
                }
            }
        }

        f.C.Rect(x, y, 22, 1, new Color(0.2f, 0.16f, 0.12f));
        for (int px = 3; px < 22; px += 6)
        {
            f.C.Rect(x + px, y + hang[px], 2, 2, new Color(0.9f, 0.5f, 0.14f));
        }
    }

    private static void CrabTraps(FacadeContext f, RandomNumberGenerator r, int x, int y)
    {
        Color wire = new(0.74f, 0.68f, 0.5f);
        for (int level = 0; level < 2; level++)
        {
            int ty = y + 1 + (level * 5);
            int tx = x + (level * 2);
            f.C.Rect(tx, ty, 12, 6, new Color(0.12f, 0.1f, 0.08f));
            f.C.Frame(tx, ty, 12, 6, wire);
            f.C.Line(tx, ty, tx + 11, ty + 5, wire.Darkened(0.25f));
            f.C.Line(tx + 11, ty, tx, ty + 5, wire.Darkened(0.25f));
        }

        f.C.Rect(x + 13, y + 3, 3, 9, new Color(0.34f, 0.28f, 0.2f));
        f.C.Rect(x + 12, y + 8, 4, 2, new Color(0.9f, 0.5f, 0.14f));
    }

    private static void LanternBracket(FacadeContext f, RandomNumberGenerator r, int x, int y)
    {
        Color iron = new(0.12f, 0.12f, 0.14f);
        f.C.Rect(x, y + 2, 1, 13, iron);
        f.C.Rect(x, y + 2, 5, 1, iron);
        f.C.Line(x, y + 8, x + 4, y + 3, iron);
        f.C.Rect(x + 3, y + 4, 5, 8, iron);
        f.C.Rect(x + 4, y + 5, 3, 5, new Color(0.62f, 0.58f, 0.4f));
        f.C.Rect(x + 3, y + 3, 5, 1, iron);
        f.C.Rect(x + 5, y + 2, 1, 1, iron);
    }

    private static void IvyPatch(FacadeContext f, RandomNumberGenerator r, int x, int y)
    {
        Color[] leaves = [new(0.2f, 0.4f, 0.18f), new(0.28f, 0.5f, 0.22f), new(0.16f, 0.32f, 0.16f)];
        for (int py = 23; py >= 0; py--)
        {
            int spread = 2 + ((23 - py) * 5 / 23);
            int centre = 7 + (int)(MathF.Sin(py * 0.5f) * 2f);
            for (int dx = -spread; dx <= spread; dx++)
            {
                if (r.Randf() < 0.45f - (Math.Abs(dx) * 0.04f))
                {
                    int px = Math.Clamp(centre + dx, 0, 13);
                    f.C.Rect(x + px, y + py, 2, 2, leaves[r.RandiRange(0, 2)]);
                }
            }
        }

        f.C.Rect(x + 7, y + 8, 1, 16, new Color(0.22f, 0.18f, 0.12f));
    }

    private static void Weathervane(FacadeContext f, int x, int top)
    {
        Color iron = new(0.14f, 0.14f, 0.16f);
        f.C.Rect(x + 4, top - 12, 2, 12, iron);
        f.C.Rect(x + 1, top - 8, 8, 1, iron);
        f.C.Rect(x + 4, top - 10, 2, 1, new Color(0.8f, 0.66f, 0.26f));
        f.C.Ellipse(x + 2, top - 16, 5, 3, new Color(0.7f, 0.5f, 0.2f));
        f.C.Rect(x, top - 15, 2, 3, iron);
        f.C.Set(x + 7, top - 16, iron);
        f.C.Rect(x + 8, top - 11, 2, 2, iron);
    }

    private static void SearchlightStand(FacadeContext f, int x, int top)
    {
        Color steel = new(0.32f, 0.36f, 0.3f);
        f.C.Line(x + 3, top - 8, x + 1, top - 1, steel.Darkened(0.2f));
        f.C.Line(x + 12, top - 8, x + 14, top - 1, steel.Darkened(0.2f));
        f.C.Rect(x + 2, top - 9, 12, 2, steel.Darkened(0.3f));
        f.C.Rect(x + 6, top - 12, 4, 3, steel);
        f.C.Ellipse(x + 2, top - 21, 12, 10, steel.Lightened(0.1f));
        f.C.Ellipse(x + 3, top - 20, 10, 8, steel.Darkened(0.3f));
        f.C.Ellipse(x + 8, top - 19, 5, 6, new Color(0.84f, 0.84f, 0.74f));
        f.C.Rect(x + 6, top - 22, 3, 1, new Color(0.14f, 0.14f, 0.16f));
    }

    private static void CleanerGantry(FacadeContext f, int x, int top)
    {
        Color steel = new(0.4f, 0.42f, 0.46f);
        Color dark = new(0.18f, 0.18f, 0.22f);
        f.C.Rect(x + 6, top - 14, 3, 14, steel);
        f.C.Rect(x + 5, top - 1, 5, 1, dark);
        f.C.Rect(x + 4, top - 14, 24, 2, steel.Lightened(0.1f));
        f.C.Rect(x, top - 13, 7, 6, dark.Lightened(0.15f));
        f.C.Line(x + 7, top - 14, x + 27, top - 13, dark);
        f.C.Rect(x + 25, top - 12, 1, 6, dark);
        f.C.Rect(x + 20, top - 6, 8, 5, new Color(0.7f, 0.56f, 0.16f));
        f.C.Rect(x + 20, top - 6, 8, 1, new Color(0.9f, 0.76f, 0.3f));
        f.C.Rect(x + 21, top - 4, 6, 2, dark);
    }

    private static void SignalMast(FacadeContext f, int x, int top)
    {
        Color wood = new(0.4f, 0.32f, 0.24f);
        f.C.Rect(x + 4, top - 30, 2, 30, wood);
        f.C.Rect(x + 1, top - 24, 8, 1, wood);
        f.C.Rect(x + 6, top - 30, 4, 2, new Color(0.76f, 0.2f, 0.16f));
        f.C.Line(x + 5, top - 28, x, top - 1, new Color(0.2f, 0.2f, 0.22f));
        f.C.Line(x + 5, top - 28, x + 9, top - 1, new Color(0.2f, 0.2f, 0.22f));
        f.C.Rect(x + 2, top - 23, 3, 3, new Color(0.9f, 0.88f, 0.8f));
    }

    private static void SurvivorTarp(FacadeContext f, int x, int top)
    {
        Color tarp = new(0.3f, 0.46f, 0.56f);
        f.C.Polygon([new Vector2I(x, top - 1), new Vector2I(x + 4, top - 11), new Vector2I(x + 22, top - 11), new Vector2I(x + 25, top - 1)], tarp);
        f.C.Rect(x + 4, top - 11, 18, 1, tarp.Lightened(0.25f));
        f.C.Rect(x + 3, top - 8, 20, 7, new Color(0.1f, 0.1f, 0.12f));
        f.C.Rect(x + 6, top - 4, 11, 3, new Color(0.6f, 0.3f, 0.26f));
        f.C.Rect(x + 6, top - 4, 11, 1, new Color(0.76f, 0.44f, 0.36f));
        f.C.Rect(x + 19, top - 3, 3, 3, new Color(0.7f, 0.68f, 0.6f));
        f.C.Rect(x + 3, top - 11, 1, 10, new Color(0.34f, 0.28f, 0.2f));
        f.C.Rect(x + 22, top - 11, 1, 10, new Color(0.34f, 0.28f, 0.2f));
    }
}
