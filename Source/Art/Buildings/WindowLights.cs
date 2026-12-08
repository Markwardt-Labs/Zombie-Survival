namespace Markwardt.ZombieSurvival;

/// <summary>How the light in one lit window of a facade behaves at night.</summary>
public enum WindowLightKind : byte
{
    /// <summary>A steady warm lamp.</summary>
    Warm,

    /// <summary>A steady cool white tube, in offices, clinics and bases.</summary>
    Cool,

    /// <summary>A lamp behind a drawn curtain: warm and dim.</summary>
    Curtained,

    /// <summary>A candle: a small low flame that wavers slowly.</summary>
    Candle,

    /// <summary>A television: a cold blue light that changes a few times a second.</summary>
    Tv,
}

/// <summary>A lit window of a facade: its glass in texture pixels, how it burns and a seed for its own flicker.</summary>
/// <param name="Rect">The glass in the facade texture.</param>
/// <param name="Kind">How the light burns.</param>
/// <param name="Seed">The seed that offsets its flicker from its neighbours.</param>
public readonly record struct LitWindow(Rect2I Rect, WindowLightKind Kind, int Seed);

/// <summary>
/// The pure, seeded plan of the night windows of a facade: which of its windows are lit, in what way (steady lamp, cool tube, curtained, candle, television), by district, building kind and ruin; offices and towers light whole floors, houses a window here and there, Old Town burns candles, and a ruined building is mostly dark.
/// The paint of a layer is plain CPU work (<see cref="Paint"/>), so it can run on a worker; the node (<c>FacadeGlow</c>) only sets the strength each frame. No light changes more than three times a second.
/// </summary>
public static class WindowLights
{
    /// <summary>The most times a second a television changes its light.</summary>
    public static readonly float TvRate = 2.5f;

    private static readonly float[] tvLevels = [0.4f, 0.55f, 0.7f, 0.85f, 1f, 0.62f];

    /// <summary>Returns the lit windows of a facade. The same for every peer: it only depends on the seed, the kind, the district, the ruin and the painted windows.</summary>
    public static IReadOnlyList<LitWindow> Plan(int seed, BuildingType type, District district, int ruin, IReadOnlyList<FacadeOpening> openings)
    {
        if (openings.Count == 0)
        {
            return [];
        }

        SeededRandom random = SeededRandom.From(seed, 9101);
        (float lit, bool floors) = Profile(type, district);
        lit *= ruin switch { <= 0 => 1f, 1 => 0.75f, 2 => 0.35f, _ => 0.12f };
        int storeys = openings.Max(o => o.Floor) + 1;
        bool[] floorOn = [.. Enumerable.Range(0, storeys).Select(_ => random.Chance(Math.Clamp(lit * 1.3f, 0f, 0.9f)))];
        List<LitWindow> windows = [];
        foreach (FacadeOpening opening in openings)
        {
            if (opening.Width < 4 || opening.Height < 4 || opening.Stained)
            {
                continue;
            }

            bool on = floors && !opening.Shop ? floorOn[opening.Floor] && random.Chance(0.85f) : random.Chance(opening.Shop ? lit * 0.2f : lit);
            if (!on)
            {
                random.Float();
                continue;
            }

            Rect2I glass = new(opening.CenterX - (opening.Width / 2) + 1, opening.Top + 1, opening.Width - 2, opening.Height - 2);
            windows.Add(new LitWindow(glass, KindOf(random, type, district, opening, floors), random.Int(1, 1000000)));
        }

        return windows;
    }

    /// <summary>Returns how strongly a kind of light burns at a time, from zero to one. Steady kinds give one; a candle wavers slowly (under one turn a second); a television steps between levels at most <see cref="TvRate"/> times a second, with no step bigger than half the range.</summary>
    public static float Level(WindowLightKind kind, float time, int seed)
    {
        switch (kind)
        {
            case WindowLightKind.Candle:
                return 0.78f + (0.14f * MathF.Sin((time * 4.1f) + seed)) + (0.08f * MathF.Sin((time * 7.3f) + (seed * 0.37f)));
            case WindowLightKind.Tv:
                float step = (time * TvRate) + ((seed % 17) * 0.31f);
                int a = (int)MathF.Floor(step);
                return tvLevels[Math.Abs(InteriorSurfaces.Mix(seed, a)) % tvLevels.Length];
            default:
                return 1f;
        }
    }

    /// <summary>Returns whether a kind is animated, so it needs a layer of its own: candles and televisions.</summary>
    public static bool Animated(WindowLightKind kind)
        => kind is WindowLightKind.Candle or WindowLightKind.Tv;

    /// <summary>Paints one layer: the glow of every window of the planned kinds on a transparent image of the facade's size. Steady kinds go together on one layer, candles and televisions each on their own.</summary>
    public static Image Paint(IReadOnlyList<LitWindow> windows, Vector2I size, bool candles, bool tvs)
    {
        PixelCanvas canvas = new(Math.Max(1, size.X), Math.Max(1, size.Y));
        foreach (LitWindow window in windows)
        {
            bool match = window.Kind == WindowLightKind.Candle ? candles : window.Kind == WindowLightKind.Tv ? tvs : !candles && !tvs;
            if (match)
            {
                PaintWindow(canvas, window);
            }
        }

        return canvas.Image;
    }

    /// <summary>Returns the layers a plan needs: steady (always), candles and televisions when it has any.</summary>
    public static (bool Steady, bool Candles, bool Tvs) LayersOf(IReadOnlyList<LitWindow> windows)
        => (windows.Any(w => !Animated(w.Kind)), windows.Any(w => w.Kind == WindowLightKind.Candle), windows.Any(w => w.Kind == WindowLightKind.Tv));

    private static (float Lit, bool Floors) Profile(BuildingType type, District district)
    {
        bool tower = type is BuildingType.Office or BuildingType.Highrise or BuildingType.Bank or BuildingType.Hotel or BuildingType.Tenement or BuildingType.Apartments;
        float share = district switch
        {
            District.Downtown => 0.4f,
            District.Midtown => 0.34f,
            District.Suburbs => 0.28f,
            District.Medical => 0.5f,
            District.Military => 0.42f,
            District.Industrial => 0.14f,
            District.Waterfront => 0.3f,
            _ => 0.3f,
        };
        return (share, tower && district is District.Downtown or District.Midtown or District.Medical or District.Military);
    }

    private static WindowLightKind KindOf(SeededRandom random, BuildingType type, District district, FacadeOpening opening, bool floors)
    {
        float roll = random.Float();
        if (opening.Shop)
        {
            return roll < 0.5f ? WindowLightKind.Cool : WindowLightKind.Warm;
        }

        if (floors || district is District.Medical or District.Military || type is BuildingType.Office or BuildingType.Clinic or BuildingType.Hospital or BuildingType.PoliceStation)
        {
            return roll < 0.85f ? WindowLightKind.Cool : WindowLightKind.Warm;
        }

        return district switch
        {
            District.OldTown => roll < 0.45f ? WindowLightKind.Candle : roll < 0.8f ? WindowLightKind.Warm : WindowLightKind.Curtained,
            District.Suburbs => roll < 0.2f ? WindowLightKind.Tv : roll < 0.4f ? WindowLightKind.Curtained : roll < 0.9f ? WindowLightKind.Warm : WindowLightKind.Candle,
            District.Waterfront => roll < 0.15f ? WindowLightKind.Tv : roll < 0.35f ? WindowLightKind.Candle : roll < 0.7f ? WindowLightKind.Warm : WindowLightKind.Curtained,
            District.Industrial => roll < 0.5f ? WindowLightKind.Cool : roll < 0.8f ? WindowLightKind.Candle : WindowLightKind.Warm,
            _ => roll < 0.14f ? WindowLightKind.Tv : roll < 0.28f ? WindowLightKind.Candle : roll < 0.48f ? WindowLightKind.Curtained : WindowLightKind.Warm,
        };
    }

    private static void PaintWindow(PixelCanvas c, LitWindow window)
    {
        Rect2I g = window.Rect;
        (Color top, Color bottom) = window.Kind switch
        {
            WindowLightKind.Cool => (StreetPalette.Hex(0xcfe4f0), StreetPalette.Hex(0xe8f2f4)),
            WindowLightKind.Curtained => (StreetPalette.Hex(0xb06a38), StreetPalette.Hex(0xd89a58)),
            WindowLightKind.Candle => (StreetPalette.Hex(0x9a4a20), StreetPalette.Hex(0xffb050)),
            WindowLightKind.Tv => (StreetPalette.Hex(0x4a6ad8), StreetPalette.Hex(0x9ac0ff)),
            _ => (StreetPalette.Hex(0xe0a048), StreetPalette.Hex(0xffd88a)),
        };
        for (int y = 0; y < g.Size.Y; y++)
        {
            float t = (y + 0.5f) / g.Size.Y;
            for (int x = 0; x < g.Size.X; x++)
            {
                float ax = (x + 0.5f) / g.Size.X;
                Color tone = top.Lerp(bottom, t);
                float alpha = 0.9f;
                if (window.Kind == WindowLightKind.Candle)
                {
                    // A small flame low in the glass: bright at the centre of the bottom third, dark elsewhere.
                    float d = MathF.Sqrt(((ax - 0.5f) * (ax - 0.5f) * 2.2f) + ((t - 0.78f) * (t - 0.78f)));
                    alpha = Math.Clamp(1.05f - (d * 2.2f), 0.05f, 0.95f);
                }
                else if (window.Kind == WindowLightKind.Curtained)
                {
                    // Curtains drawn: darker strips at both sides.
                    alpha = ax < 0.25f || ax > 0.75f ? 0.5f : 0.78f;
                }
                else if (window.Kind == WindowLightKind.Tv)
                {
                    alpha = 0.55f + (0.4f * (1f - Math.Abs((ax * 2f) - 1f)));
                }

                c.Set(g.Position.X + x, g.Position.Y + y, tone with { A = alpha });
            }
        }

        // A gap for the mullion across the middle of tall windows (the layer is additive, so a gap is dark), and a faint bleed onto the wall under the sill.
        if (g.Size.Y >= 12 && window.Kind != WindowLightKind.Candle)
        {
            for (int x = 0; x < g.Size.X; x++)
            {
                c.Put(g.Position.X + x, g.Position.Y + (g.Size.Y / 2), new Color(0f, 0f, 0f, 0f));
            }
        }

        c.Rect(g.Position.X, g.Position.Y + g.Size.Y, g.Size.X, 1, bottom with { A = 0.18f });
    }
}
