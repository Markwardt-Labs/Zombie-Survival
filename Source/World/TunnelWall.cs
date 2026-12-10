namespace Markwardt.ZombieSurvival;

/// <summary>
/// Plans what is set into the back wall of a tunnel: station signs, maps, posters and service doors in the subway, outfalls, ladders and valves in the sewers, sluice gates and catwalks in the large culvert, and burial niches and carved tombs in the catacombs.
/// The wall is flat scenery with no colliders, planned from the seed of the zone alone once every prop pass has run, so every peer sees the same wall.
/// </summary>
public static class TunnelWall
{
    /// <summary>The number of looks of every kind of piece.</summary>
    public static readonly int Variants = 4;

    /// <summary>How far to each side of a gate in the wall the wall stays bare, for the stairs, doors and signs that stand there.</summary>
    public static readonly float GateKeep = 92f;

    // The catacomb loculi stand in three rows, each this far above the floor.
    private static readonly int[] rows = [20, 58, 96];

    private static readonly List<TunnelWallDef> defs =
    [
        new("sub_vent", AccessType.Subway, 52, 20, 118, TunnelWallBand.High),
        new("sub_junction", AccessType.Subway, 40, 26, 112, TunnelWallBand.High),
        new("sub_sign", AccessType.Subway, 104, 22, 80, TunnelWallBand.Middle),
        new("sub_map", AccessType.Subway, 64, 46, 56, TunnelWallBand.Middle),
        new("sub_posters", AccessType.Subway, 118, 46, 54, TunnelWallBand.Middle),
        new("sub_clock", AccessType.Subway, 24, 34, 84, TunnelWallBand.Middle),
        new("sub_broken", AccessType.Subway, 56, 44, 52, TunnelWallBand.Middle),
        new("sub_door", AccessType.Subway, 40, 62, 0, TunnelWallBand.Low),
        new("sub_refuge", AccessType.Subway, 40, 58, 0, TunnelWallBand.Low),
        new("sub_tag", AccessType.Subway, 92, 34, 4, TunnelWallBand.Low),
        new("sub_phone", AccessType.Subway, 24, 38, 8, TunnelWallBand.Low),

        new("sew_window", AccessType.Sewer, 44, 28, 122, TunnelWallBand.High),
        new("sew_marks", AccessType.Sewer, 48, 22, 92, TunnelWallBand.High),
        new("sew_slime", AccessType.Sewer, 40, 58, 25, TunnelWallBand.Middle),
        new("sew_valve", AccessType.Sewer, 48, 48, 22, TunnelWallBand.Middle),
        new("sew_collapse", AccessType.Sewer, 60, 50, 8, TunnelWallBand.Middle),
        new("sew_outfall", AccessType.Sewer, 58, 60, 0, TunnelWallBand.Low),
        new("sew_arch", AccessType.Sewer, 60, 80, 0, TunnelWallBand.Low),
        new("sew_ladder", AccessType.Sewer, 34, 156, 0, TunnelWallBand.Full),

        new("lsw_catwalk", AccessType.LargeSewer, 124, 34, 112, TunnelWallBand.High),
        new("lsw_hatch", AccessType.LargeSewer, 38, 38, 40, TunnelWallBand.Middle),
        new("lsw_plate", AccessType.LargeSewer, 34, 28, 52, TunnelWallBand.Middle),
        new("lsw_rust", AccessType.LargeSewer, 30, 84, 28, TunnelWallBand.Middle),
        new("lsw_gauge", AccessType.LargeSewer, 18, 82, 2, TunnelWallBand.Low),
        new("lsw_sluice", AccessType.LargeSewer, 52, 96, 0, TunnelWallBand.Full),
        new("lsw_pipes", AccessType.LargeSewer, 44, 152, 0, TunnelWallBand.Full),

        new("cat_skulls", AccessType.Catacomb, 32, 30, 0, TunnelWallBand.Middle),
        new("cat_bones", AccessType.Catacomb, 32, 30, 0, TunnelWallBand.Middle),
        new("cat_urns", AccessType.Catacomb, 32, 30, 0, TunnelWallBand.Middle),
        new("cat_sealed", AccessType.Catacomb, 32, 30, 0, TunnelWallBand.Middle),
        new("cat_empty", AccessType.Catacomb, 32, 30, 0, TunnelWallBand.Middle),
        new("cat_shroud", AccessType.Catacomb, 64, 30, 0, TunnelWallBand.Middle),
        new("cat_crypt", AccessType.Catacomb, 64, 30, 0, TunnelWallBand.Middle),
        new("cat_tomb", AccessType.Catacomb, 76, 104, 0, TunnelWallBand.Full),
        new("cat_angel", AccessType.Catacomb, 46, 96, 4, TunnelWallBand.Full),
    ];

    private static readonly Dictionary<string, TunnelWallDef> byId = defs.ToDictionary(d => d.Id);

    // How often each loculus is cut, the skulls and bones that make a catacomb above the rest.
    private static readonly (string Id, float Weight)[] niches =
    [
        ("cat_skulls", 3.2f), ("cat_bones", 2.2f), ("cat_urns", 0.9f), ("cat_sealed", 1.3f), ("cat_empty", 0.8f), ("cat_shroud", 1.4f), ("cat_crypt", 1.1f),
    ];

    /// <summary>Gets every kind of wall piece.</summary>
    public static IReadOnlyList<TunnelWallDef> All => defs;

    /// <summary>Returns the kind of a wall piece by id.</summary>
    public static TunnelWallDef Get(string id)
        => byId[id];

    /// <summary>Returns the wall pieces of a tunnel, left to right; empty for a zone that is no tunnel with a wall.</summary>
    public static List<TunnelWallPiece> Plan(ZoneInfo tunnel)
    {
        List<TunnelWallPiece> pieces = [];
        if (tunnel.Kind != ZoneKind.Tunnel || defs.All(d => d.Access != tunnel.Access))
        {
            return pieces;
        }

        SeededRandom random = SeededRandom.From(tunnel.Seed, 9650);
        List<Rect2> taken = Taken(tunnel);
        foreach ((float from, float to) in Bays(tunnel.Access, tunnel.Width))
        {
            if (tunnel.Access == AccessType.Catacomb)
            {
                Niches(tunnel, random, from, to, taken, pieces);
            }
            else
            {
                Furnish(tunnel, random, from, to, taken, pieces);
            }
        }

        return [.. pieces.OrderBy(p => p.At.X).ThenBy(p => p.At.Y)];
    }

    /// <summary>Gets the stretches of wall between the pillars, pipes or ribs the wall is painted with.</summary>
    public static IEnumerable<(float From, float To)> Bays(AccessType access, float width)
    {
        switch (access)
        {
            case AccessType.Subway:
                for (float x = 0f; x + 156f < width; x += 160f)
                {
                    yield return (x + 16f, x + 156f);
                }

                break;
            case AccessType.Sewer:
                for (float x = 0f; x + 496f < width; x += 380f)
                {
                    yield return (x + 134f, x + 310f);
                    yield return (x + 318f, x + 496f);
                }

                break;
            case AccessType.LargeSewer:
                for (float x = 0f; x + 230f < width; x += 160f)
                {
                    yield return (x + 86f, x + 228f);
                }

                break;
            case AccessType.Catacomb:
                for (float x = 0f; x + 250f < width; x += 256f)
                {
                    yield return (x + 28f, x + 250f);
                }

                break;
        }
    }

    // The parts of the wall already in use: round the gates, the lamps, pipes and posters that stand against the wall, the pillars, and what the painter of the tunnel puts there itself.
    private static List<Rect2> Taken(ZoneInfo tunnel)
    {
        float top = tunnel.Floor.Position.Y;
        List<Rect2> taken = [];
        foreach (GateInfo gate in tunnel.Gates.Where(g => g.Side == GateSide.North))
        {
            taken.Add(new Rect2(gate.Position - GateKeep, 0f, GateKeep * 2f, top));
        }

        foreach (StreetProp prop in tunnel.StreetProps.Where(p => p.Id == "tunnel_pillar" || p.Position.Y <= top + 8f))
        {
            StreetPropDef def = StreetPropCatalog.Get(prop.Id);
            taken.Add(new Rect2(prop.Position.X - (def.Width / 2f), prop.Position.Y - def.Height, def.Width, def.Height));
        }

        if (tunnel.Access == AccessType.Catacomb)
        {
            for (float x = 200f; x < tunnel.Width - 100f; x += 400f)
            {
                taken.Add(new Rect2(x - 10f, top - 82f, 20f, 34f));
            }
        }

        if (tunnel.Access == AccessType.LargeSewer)
        {
            // The round culvert mouths of the wall and the water that pours from them.
            for (float x = 140f; x < tunnel.Width; x += 300f)
            {
                taken.Add(new Rect2(x - 32f, 98f, 64f, top - 98f));
            }
        }

        return taken;
    }

    // A kind that stands within the last two bays is not picked again, so no two clocks or ladders hang side by side.
    private static TunnelWallDef Pick(SeededRandom random, List<TunnelWallDef> options, List<TunnelWallPiece> pieces, float from)
    {
        List<TunnelWallDef> fresh = [.. options.Where(d => !pieces.Any(p => p.Id == d.Id && p.At.X > from - 340f))];
        return random.Pick(fresh.Count > 0 ? fresh : options);
    }

    private static void Furnish(ZoneInfo tunnel, SeededRandom random, float from, float to, List<Rect2> taken, List<TunnelWallPiece> pieces)
    {
        List<TunnelWallDef> options = [.. defs.Where(d => d.Access == tunnel.Access)];
        List<TunnelWallDef> full = [.. options.Where(d => d.Band == TunnelWallBand.Full)];
        if (full.Count > 0 && random.Chance(0.3f) && PutFull(tunnel, full, random, from, to, taken, pieces))
        {
            return;
        }

        foreach ((TunnelWallBand band, float chance) in new[] { (TunnelWallBand.Middle, 0.92f), (TunnelWallBand.Low, 0.66f), (TunnelWallBand.High, 0.45f) })
        {
            if (random.Chance(chance))
            {
                Put(tunnel, Pick(random, [.. options.Where(d => d.Band == band)], pieces, from), random, from, to, taken, pieces);
            }
        }
    }

    private static void Niches(ZoneInfo tunnel, SeededRandom random, float from, float to, List<Rect2> taken, List<TunnelWallPiece> pieces)
    {
        List<TunnelWallDef> full = [.. defs.Where(d => d.Access == AccessType.Catacomb && d.Band == TunnelWallBand.Full)];
        if (random.Chance(0.42f))
        {
            PutFull(tunnel, full, random, from, to, taken, pieces);
        }

        float top = tunnel.Floor.Position.Y;
        List<float> weights = [.. niches.Select(n => n.Weight)];
        foreach (int row in rows)
        {
            float x = from + random.Int(0, 4);
            while (x + 32f <= to)
            {
                TunnelWallDef def = byId[niches[random.Weighted(weights)].Id];
                if (x + def.Width > to)
                {
                    def = byId["cat_skulls"];
                }

                int seed = random.Int(1, 1000000);
                TunnelWallPiece piece = new(def.Id, new Vector2(MathF.Round(x) + (def.Width / 2), top - row), seed);
                if (Free(piece.Rect, taken))
                {
                    taken.Add(piece.Rect);
                    pieces.Add(piece);
                    x += def.Width + 4f;
                }
                else
                {
                    x += 8f;
                }
            }
        }
    }

    // A wide piece may find no room between the lamps and cables, so another kind that has not just been used is tried before giving up. A tall piece is never forced back in beside its twin.
    private static bool PutFull(ZoneInfo tunnel, List<TunnelWallDef> full, SeededRandom random, float from, float to, List<Rect2> taken, List<TunnelWallPiece> pieces)
    {
        List<TunnelWallDef> fresh = [.. full.Where(d => !pieces.Any(p => p.Id == d.Id && p.At.X > from - 340f))];
        while (fresh.Count > 0)
        {
            TunnelWallDef def = random.Pick(fresh);
            if (Put(tunnel, def, random, from, to, taken, pieces))
            {
                return true;
            }

            fresh.Remove(def);
        }

        return false;
    }

    private static bool Put(ZoneInfo tunnel, TunnelWallDef def, SeededRandom random, float from, float to, List<Rect2> taken, List<TunnelWallPiece> pieces)
    {
        float room = to - from - def.Width;
        for (int attempt = 0; attempt < 16; attempt++)
        {
            float x = from + (def.Width / 2) + (room > 0f ? MathF.Round(random.Range(0f, room)) : 0f);
            TunnelWallPiece piece = new(def.Id, new Vector2(MathF.Round(x), tunnel.Floor.Position.Y - def.Bottom), random.Int(1, 1000000));
            if (piece.Rect.End.X <= tunnel.Width - 40f && Free(piece.Rect, taken))
            {
                taken.Add(piece.Rect);
                pieces.Add(piece);
                return true;
            }
        }

        return false;
    }

    private static bool Free(Rect2 rect, List<Rect2> taken)
        => !taken.Any(t => t.Intersects(rect.Grow(2f)));
}
