namespace Markwardt.ZombieSurvival;

/// <summary>
/// The round thirteen roof dressing, picked by what the building is: a hospital helipad with a crashed helicopter, warehouse skylights, satellite dishes and clothes lines on apartment blocks, a blank hotel sign frame, a school flagpole, the radar dish of a military building,
/// and now and then the sandbag nest of a survivor, rain barrels, a home made wind turbine or a brazier on any roof. Every piece stands on a level stretch of the measured roof line and draws only shapes, never lettering.
/// </summary>
internal static partial class FacadeVariety
{
    /// <summary>Gets the names of the roof items round thirteen can draw, which the roof sheet and the tests look for.</summary>
    public static IReadOnlyList<string> ThirteenthRoofNames { get; } = ["HeliPad", "CrashedHeli", "Skylights", "SatDishes", "ClothesLine", "HotelSign", "Flagpole", "RadarDish", "SniperNest", "RainBarrels", "WindTurbine", "Brazier"];

    private static void RoofThirteenth(FacadeContext f)
    {
        RandomNumberGenerator r = new() { Seed = ((ulong)(uint)f.Seed * 2166136261UL) + 1313UL };
        r.Randi();
        if (f.H < 60)
        {
            return;
        }

        switch (f.Kind)
        {
            case BuildingKind.Hospital:
                Piece(f, r, "HeliPad", 44, 14, HeliPad);
                Piece(f, r, "CrashedHeli", 34, 15, CrashedHeli);
                return;
            case BuildingKind.Armory or BuildingKind.Barracks or BuildingKind.CivilDefense:
                if (r.Randf() < 0.85f)
                {
                    Piece(f, r, "RadarDish", 26, 26, RadarDish);
                }

                return;
            case BuildingKind.Warehouse when r.Randf() < 0.75f:
                Piece(f, r, "Skylights", 36, 8, Skylights);
                return;
            case BuildingKind.Apartments or BuildingKind.Tenement or BuildingKind.Brownstone:
                if (r.Randf() < 0.5f)
                {
                    Piece(f, r, "SatDishes", 22, 13, SatDishes);
                }

                if (r.Randf() < 0.45f)
                {
                    Piece(f, r, "ClothesLine", 32, 14, ClothesLine);
                }

                break;
            case BuildingKind.Hotel when r.Randf() < 0.85f:
                Piece(f, r, "HotelSign", 30, 20, HotelSign);
                return;
            case BuildingKind.School when r.Randf() < 0.85f:
                Piece(f, r, "Flagpole", 14, 30, Flagpole);
                return;
        }

        float roll = r.Randf();
        if (roll < 0.1f && f.H >= 80)
        {
            Piece(f, r, "SniperNest", 30, 14, SniperNest);
        }
        else if (roll < 0.2f)
        {
            Piece(f, r, "RainBarrels", 20, 11, RainBarrels);
        }
        else if (roll < 0.27f && f.H >= 90)
        {
            Piece(f, r, "WindTurbine", 16, 26, WindTurbine);
        }
        else if (roll < 0.33f)
        {
            Piece(f, r, "Brazier", 12, 16, Brazier);
        }
    }

    private static bool Piece(FacadeContext f, RandomNumberGenerator r, string name, int width, int height, Action<FacadeContext, int, int> paint)
    {
        if (!FlatSpot(f, r, width, height, out int x, out int top))
        {
            return false;
        }

        paint(f, x, top);
        f.AddRoofItem(name, x, width, top, top - height);
        f.Use(x - 1, top - height - 1, width + 2, height + 1);
        f.Features.Add(name);
        return true;
    }

    private static void HeliPad(FacadeContext f, int x, int top)
    {
        Color concrete = new(0.5f, 0.5f, 0.54f);
        Color dark = new(0.2f, 0.2f, 0.24f);
        f.C.Rect(x + 5, top - 6, 2, 6, dark);
        f.C.Rect(x + 37, top - 6, 2, 6, dark);
        f.C.Rect(x + 12, top - 6, 2, 6, dark);
        f.C.Rect(x + 30, top - 6, 2, 6, dark);
        f.C.Ellipse(x, top - 14, 44, 9, concrete.Darkened(0.3f));
        f.C.Ellipse(x + 1, top - 14, 42, 8, concrete);
        f.C.Ellipse(x + 4, top - 13, 36, 6, new Color(0.9f, 0.82f, 0.3f));
        f.C.Ellipse(x + 6, top - 13, 32, 5, concrete.Darkened(0.35f));
        Color white = new(0.94f, 0.94f, 0.9f);
        f.C.Rect(x + 17, top - 13, 1, 5, white);
        f.C.Rect(x + 22, top - 13, 1, 5, white);
        f.C.Rect(x + 17, top - 11, 6, 1, white);
    }

    private static void CrashedHeli(FacadeContext f, int x, int top)
    {
        Color body = new(0.36f, 0.4f, 0.32f);
        Color soot = new(0.14f, 0.13f, 0.15f);
        Color glass = new(0.3f, 0.4f, 0.5f);
        // The skids lie crooked on the roof, the cabin leans on one of them and the tail boom is snapped and bent up.
        f.C.Rect(x + 3, top - 1, 20, 1, soot);
        f.C.Line(x + 6, top - 5, x + 4, top - 1, soot);
        f.C.Line(x + 18, top - 5, x + 20, top - 1, soot);
        f.C.Ellipse(x + 3, top - 12, 19, 10, body);
        f.C.Ellipse(x + 5, top - 11, 8, 6, glass);
        f.C.Rect(x + 6, top - 9, 5, 1, glass.Lightened(0.3f));
        f.C.Line(x + 21, top - 8, x + 31, top - 11, body.Darkened(0.2f));
        f.C.Line(x + 21, top - 7, x + 31, top - 10, body.Darkened(0.2f));
        f.C.Line(x + 31, top - 11, x + 32, top - 15, body.Darkened(0.3f));
        f.C.Line(x + 6, top - 13, x - 0, top - 11, soot);
        f.C.Line(x + 14, top - 13, x + 26, top - 13, soot);
        f.C.Rect(x + 12, top - 14, 3, 2, soot);
        f.C.Rect(x + 10, top - 7, 6, 2, soot.Lightened(0.15f));
    }

    private static void RadarDish(FacadeContext f, int x, int top)
    {
        Color steel = new(0.52f, 0.54f, 0.58f);
        Color dark = new(0.22f, 0.23f, 0.27f);
        f.C.Rect(x + 6, top - 7, 14, 7, dark);
        f.C.Rect(x + 6, top - 7, 14, 1, steel);
        f.C.Rect(x + 12, top - 15, 3, 8, steel);
        f.C.Ellipse(x + 1, top - 25, 24, 12, steel.Lightened(0.12f));
        f.C.Ellipse(x + 3, top - 23, 20, 9, dark);
        f.C.Rect(x + 12, top - 25, 2, 6, steel);
        f.C.Rect(x + 11, top - 26, 4, 2, new Color(0.7f, 0.2f, 0.2f));
        f.C.Line(x + 13, top - 19, x + 13, top - 14, steel);
    }

    private static void Skylights(FacadeContext f, int x, int top)
    {
        for (int i = 0; i < 3; i++)
        {
            int sx = x + (i * 12);
            f.C.Rect(sx, top - 2, 11, 2, new Color(0.46f, 0.46f, 0.5f));
            f.C.Polygon([new Vector2I(sx + 1, top - 2), new Vector2I(sx + 3, top - 7), new Vector2I(sx + 8, top - 7), new Vector2I(sx + 10, top - 2)], new Color(0.32f, 0.44f, 0.56f));
            f.C.Line(sx + 3, top - 6, sx + 5, top - 3, new Color(0.7f, 0.82f, 0.9f));
            f.C.Rect(sx + 5, top - 7, 1, 5, new Color(0.3f, 0.3f, 0.34f));
        }
    }

    private static void SatDishes(FacadeContext f, int x, int top)
    {
        Color metal = new(0.7f, 0.72f, 0.74f);
        Color dark = new(0.28f, 0.28f, 0.32f);
        f.C.Rect(x + 3, top - 6, 2, 6, dark);
        f.C.Ellipse(x, top - 13, 9, 8, metal);
        f.C.Ellipse(x + 2, top - 12, 6, 5, metal.Darkened(0.35f));
        f.C.Line(x + 7, top - 9, x + 10, top - 12, dark);
        f.C.Rect(x + 15, top - 5, 2, 5, dark);
        f.C.Ellipse(x + 12, top - 10, 8, 7, metal.Darkened(0.1f));
        f.C.Ellipse(x + 14, top - 9, 5, 4, metal.Darkened(0.4f));
        f.C.Line(x + 14, top - 7, x + 11, top - 10, dark);
    }

    private static void ClothesLine(FacadeContext f, int x, int top)
    {
        Color pole = new(0.3f, 0.26f, 0.24f);
        f.C.Rect(x, top - 14, 1, 14, pole);
        f.C.Rect(x + 31, top - 14, 1, 14, pole);
        f.C.Line(x, top - 13, x + 31, top - 12, new Color(0.16f, 0.16f, 0.18f));
        Color[] cloth = [new(0.86f, 0.86f, 0.82f), new(0.72f, 0.3f, 0.26f), new(0.3f, 0.46f, 0.7f), new(0.9f, 0.78f, 0.3f), new(0.5f, 0.64f, 0.46f)];
        for (int i = 0; i < 5; i++)
        {
            int cx = x + 3 + (i * 5);
            Color piece = cloth[(i + f.Seed) % cloth.Length];
            f.C.Rect(cx, top - 12, 4, 5 + (i % 2 * 3), piece);
            f.C.Rect(cx, top - 12, 4, 1, piece.Lightened(0.25f));
        }
    }

    private static void HotelSign(FacadeContext f, int x, int top)
    {
        Color iron = new(0.2f, 0.2f, 0.24f);
        Color panel = new(0.16f, 0.2f, 0.28f);
        f.C.Rect(x + 4, top - 8, 2, 8, iron);
        f.C.Rect(x + 24, top - 8, 2, 8, iron);
        f.C.Rect(x, top - 20, 30, 13, iron);
        f.C.Rect(x + 1, top - 19, 28, 11, panel);
        for (int bulb = 2; bulb < 28; bulb += 3)
        {
            f.C.Set(x + bulb, top - 19, new Color(0.78f, 0.74f, 0.5f));
            f.C.Set(x + bulb, top - 9, new Color(0.78f, 0.74f, 0.5f));
        }

        // Bars and a block stand for the letters of a name that has long faded.
        f.C.Rect(x + 4, top - 16, 22, 2, new Color(0.7f, 0.64f, 0.5f));
        f.C.Rect(x + 6, top - 13, 12, 2, new Color(0.5f, 0.46f, 0.38f));
        f.C.Rect(x + 20, top - 13, 5, 2, new Color(0.5f, 0.46f, 0.38f));
    }

    private static void Flagpole(FacadeContext f, int x, int top)
    {
        Color pole = new(0.74f, 0.74f, 0.76f);
        f.C.Rect(x + 3, top - 3, 8, 3, new Color(0.42f, 0.42f, 0.46f));
        f.C.Rect(x + 6, top - 30, 2, 28, pole);
        f.C.Set(x + 6, top - 31, new Color(0.9f, 0.8f, 0.3f));
        Color flag = new(0.7f, 0.22f, 0.24f);
        f.C.Rect(x + 8, top - 29, 6, 8, flag);
        f.C.Rect(x + 8, top - 25, 6, 1, new Color(0.9f, 0.9f, 0.86f));
        f.C.Rect(x + 12, top - 28, 2, 6, flag.Darkened(0.25f));
    }

    private static void SniperNest(FacadeContext f, int x, int top)
    {
        Color bag = new(0.58f, 0.52f, 0.4f);
        Color tarp = new(0.34f, 0.42f, 0.3f);
        for (int row = 0; row < 3; row++)
        {
            for (int i = 0; i < 4; i++)
            {
                int bx = x + 1 + (i * 7) + (row % 2 * 3);
                if (row == 1 && i == 1)
                {
                    continue;
                }

                if (bx + 7 > x + 30)
                {
                    continue;
                }

                f.C.Rect(bx, top - 3 - (row * 3), 7, 3, bag.Darkened(row * 0.08f));
                f.C.Rect(bx, top - 3 - (row * 3), 7, 1, bag.Lightened(0.2f));
            }
        }

        // A tarp on two poles shades the slit, and a rifle barrel rests on the top row.
        f.C.Rect(x + 2, top - 14, 1, 6, new Color(0.3f, 0.24f, 0.2f));
        f.C.Rect(x + 26, top - 14, 1, 6, new Color(0.3f, 0.24f, 0.2f));
        f.C.Polygon([new Vector2I(x, top - 10), new Vector2I(x + 28, top - 10), new Vector2I(x + 26, top - 14), new Vector2I(x + 3, top - 14)], tarp);
        f.C.Line(x + 12, top - 9, x + 22, top - 8, new Color(0.14f, 0.14f, 0.16f));
    }

    private static void RainBarrels(FacadeContext f, int x, int top)
    {
        Color blue = new(0.24f, 0.4f, 0.54f);
        for (int i = 0; i < 2; i++)
        {
            int bx = x + (i * 10);
            f.C.Rect(bx, top - 9, 9, 9, i == 0 ? blue : new Color(0.5f, 0.3f, 0.24f));
            f.C.Rect(bx, top - 9, 9, 1, new Color(0.7f, 0.74f, 0.78f));
            f.C.Rect(bx, top - 5, 9, 1, new Color(0.14f, 0.14f, 0.18f));
            f.C.Rect(bx + 1, top - 9, 2, 8, new Color(1f, 1f, 1f, 0.15f));
        }

        f.C.Polygon([new Vector2I(x + 1, top - 11), new Vector2I(x + 8, top - 11), new Vector2I(x + 6, top - 9), new Vector2I(x + 3, top - 9)], new Color(0.5f, 0.52f, 0.56f));
    }

    private static void WindTurbine(FacadeContext f, int x, int top)
    {
        Color mast = new(0.36f, 0.36f, 0.4f);
        f.C.Rect(x + 7, top - 20, 2, 20, mast);
        f.C.Rect(x + 4, top - 2, 8, 2, mast.Darkened(0.2f));
        f.C.Rect(x + 6, top - 22, 4, 3, new Color(0.7f, 0.7f, 0.72f));
        Color blade = new(0.82f, 0.82f, 0.8f);
        f.C.Line(x + 8, top - 21, x + 1, top - 25, blade);
        f.C.Line(x + 8, top - 21, x + 14, top - 17, blade);
        f.C.Line(x + 8, top - 21, x + 9, top - 26, blade);
        f.C.Line(x + 8, top - 18, x + 8, top - 6, new Color(0.14f, 0.14f, 0.16f));
    }

    private static void Brazier(FacadeContext f, int x, int top)
    {
        Color drum = new(0.42f, 0.28f, 0.2f);
        f.C.Rect(x + 2, top - 8, 8, 8, drum);
        f.C.Rect(x + 2, top - 8, 8, 1, new Color(0.62f, 0.5f, 0.4f));
        f.C.Rect(x + 3, top - 5, 6, 1, new Color(0.14f, 0.1f, 0.1f));
        f.C.Polygon([new Vector2I(x + 3, top - 8), new Vector2I(x + 6, top - 15), new Vector2I(x + 9, top - 8)], new Color(0.92f, 0.44f, 0.12f));
        f.C.Polygon([new Vector2I(x + 5, top - 8), new Vector2I(x + 6, top - 12), new Vector2I(x + 7, top - 8)], new Color(1f, 0.84f, 0.3f));
    }
}
