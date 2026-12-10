namespace Markwardt.ZombieSurvival;

/// <summary>What gives light in a tunnel besides fires and flashlights.</summary>
public enum TunnelLightKind
{
    /// <summary>A red lamp on the emergency battery circuit, at an emergency light prop.</summary>
    Emergency,

    /// <summary>A caged bulkhead lamp on the wall that still burns.</summary>
    Bulkhead,

    /// <summary>A bulkhead lamp whose bulb or battery has given out.</summary>
    DeadBulkhead,

    /// <summary>Daylight, or a little moonlight, falling in where a way leads up to the street.</summary>
    Shaft,

    /// <summary>Pale fungus glowing at the foot of a damp wall.</summary>
    Fungus,
}

/// <summary>One light of a tunnel and where its source is.</summary>
public readonly record struct TunnelLight(TunnelLightKind Kind, Vector2 At);

/// <summary>
/// Where a tunnel is lit and where its painted tags hang. It is only drawing: nothing here touches what the city generates, and every peer works it out alike from the zone.
/// </summary>
public static class TunnelDecor
{
    private static readonly float lampSpacing = 320f;

    private static readonly float lampHeight = 106f;

    private static readonly float fungusSpacing = 430f;

    // Half the width of what a way up takes of the wall.
    private static readonly float gateHalf = 76f;

    /// <summary>Returns the lights of a tunnel; empty for any other zone.</summary>
    public static List<TunnelLight> Lights(ZoneInfo tunnel, IReadOnlyList<TunnelWallPiece> wall)
    {
        List<TunnelLight> lights = [];
        if (tunnel.Kind != ZoneKind.Tunnel)
        {
            return lights;
        }

        float top = tunnel.Floor.Position.Y;
        foreach (GateInfo gate in tunnel.Gates.Where(g => g.Kind != GateKind.RubbleEdge))
        {
            lights.Add(new TunnelLight(TunnelLightKind.Shaft, new Vector2(gate.Position, gate.Side == GateSide.North ? top : tunnel.Floor.End.Y)));
        }

        List<StreetProp> emergency = [.. tunnel.StreetProps.Where(p => p.Id == "emergency_light")];
        foreach (StreetProp prop in emergency)
        {
            lights.Add(new TunnelLight(TunnelLightKind.Emergency, prop.Position + new Vector2(0f, -36f)));
        }

        // The catacombs have their own torches.
        if (tunnel.Access != AccessType.Catacomb)
        {
            for (float slot = 150f; slot < tunnel.Width - 100f; slot += lampSpacing)
            {
                foreach (float shift in new[] { 0f, 36f, -36f, 72f, -72f, 108f })
                {
                    float x = slot + shift;
                    Rect2 fixture = new(x - 8f, top - lampHeight - 7f, 16f, 14f);
                    bool free = !wall.Any(p => p.Rect.Intersects(fixture))
                        && !tunnel.Gates.Any(g => g.Side == GateSide.North && Math.Abs(g.Position - x) < gateHalf + 8f)
                        && !emergency.Any(p => Math.Abs(p.Position.X - x) < 90f)
                        && !Columns(tunnel).Any(c => c.From < x + 8f && c.To > x - 8f);
                    if (free)
                    {
                        bool dead = SeededRandom.From(tunnel.Seed, 9670, (int)slot).Chance(0.22f);
                        lights.Add(new TunnelLight(dead ? TunnelLightKind.DeadBulkhead : TunnelLightKind.Bulkhead, new Vector2(x, top - lampHeight)));
                        break;
                    }
                }
            }
        }

        if (tunnel.Access != AccessType.Subway)
        {
            SeededRandom random = SeededRandom.From(tunnel.Seed, 9671);
            for (float x = 260f; x < tunnel.Width - 100f; x += fungusSpacing)
            {
                float at = x + random.Range(-90f, 90f);
                if (!tunnel.Gates.Any(g => g.Side == GateSide.North && Math.Abs(g.Position - at) < gateHalf))
                {
                    lights.Add(new TunnelLight(TunnelLightKind.Fungus, new Vector2(MathF.Round(at), top - 3f)));
                }
            }
        }

        return lights;
    }

    /// <summary>Returns the stretches of a tunnel that its columns stand in front of: those painted with the wall and the pillar props.</summary>
    public static IEnumerable<(float From, float To)> Columns(ZoneInfo tunnel)
    {
        (float first, float spacing, float from, float to) = tunnel.Access switch
        {
            AccessType.Subway => (0f, 160f, -4f, 16f),
            AccessType.LargeSewer => (70f, 160f, 0f, 14f),
            AccessType.Catacomb => (0f, 256f, -5f, 25f),
            _ => (120f, 380f, 0f, 9f),
        };
        for (float x = first; x < tunnel.Width; x += spacing)
        {
            yield return (x + from, x + to);
        }

        float half = StreetPropCatalog.Get("tunnel_pillar").Width / 2f;
        foreach (StreetProp prop in tunnel.StreetProps.Where(p => p.Id == "tunnel_pillar"))
        {
            yield return (prop.Position.X - half, prop.Position.X + half);
        }
    }

    /// <summary>Returns the stretches that things standing in front of a tag at this foot cover: pillars and anything else tall enough to hide its letters.</summary>
    public static IEnumerable<(float From, float To)> Covers(ZoneInfo tunnel, float tagFoot)
        => tunnel.StreetProps
            .Where(p => p.Id != "tunnel_graffiti")
            .Select(p => (Prop: p, Def: StreetPropCatalog.Get(p.Id)))
            .Where(p => p.Prop.Position.Y > tagFoot && p.Prop.Position.Y - p.Def.Height < tagFoot - 12f)
            .Select(p => (p.Prop.Position.X - (p.Def.Width / 2f), p.Prop.Position.X + (p.Def.Width / 2f)));

    /// <summary>
    /// Returns, for each painted tag of a tunnel that is shown, the x to draw it at, keyed by its index into the props of the zone. It is the nearest to where it was planned that nothing standing in front covers
    /// and no earlier tag takes, and where there is room also off the columns, ways up, wall pieces and other things on the wall.
    /// </summary>
    public static Dictionary<int, float> TagPlaces(ZoneInfo tunnel, IReadOnlyList<TunnelWallPiece> wall)
    {
        float top = tunnel.Floor.Position.Y;
        List<(float From, float To)> wallTaken = [.. Columns(tunnel)];
        wallTaken.AddRange(tunnel.Gates.Where(g => g.Side == GateSide.North).Select(g => (g.Position - gateHalf, g.Position + gateHalf)));
        wallTaken.AddRange(tunnel.StreetProps
            .Where(p => p.Id != "tunnel_graffiti" && p.Position.Y <= top + 8f)
            .Select(p => (Prop: p, Half: StreetPropCatalog.Get(p.Id).Width / 2f))
            .Select(p => (p.Prop.Position.X - p.Half, p.Prop.Position.X + p.Half)));
        HashSet<int> overpainted = StreetPropCatalog.Overpainted(tunnel.StreetProps);
        Dictionary<int, float> places = [];
        List<(float From, float To)> tags = [];
        for (int i = 0; i < tunnel.StreetProps.Count; i++)
        {
            StreetProp tag = tunnel.StreetProps[i];
            if (tag.Id != "tunnel_graffiti" || overpainted.Contains(i))
            {
                continue;
            }

            StreetPropDef def = StreetPropCatalog.Get(tag.Id);

            // The paint does not reach the edges of its picture.
            float half = (def.Width / 2f) - 8f;
            List<(float From, float To)> hiding = [.. Covers(tunnel, tag.Position.Y), .. tags];
            List<(float From, float To)> busy = [.. hiding, .. wallTaken, .. wall.Where(p => p.Rect.Position.Y < tag.Position.Y && p.Rect.End.Y > tag.Position.Y - def.Height).Select(p => (p.Rect.Position.X, p.Rect.End.X))];
            float at = Nearest(tag.Position.X, half, tunnel.Width, busy) ?? Nearest(tag.Position.X, half, tunnel.Width, hiding) ?? tag.Position.X;
            places[i] = at;
            tags.Add((at - half, at + half));
        }

        return places;
    }

    private static float? Nearest(float planned, float half, float width, List<(float From, float To)> taken)
    {
        bool Free(float x)
            => x - half >= 8f && x + half <= width - 8f && !taken.Any(t => t.From < x + half && t.To > x - half);
        for (float distance = 0f; distance <= 480f; distance += 4f)
        {
            if (Free(planned - distance))
            {
                return planned - distance;
            }

            if (Free(planned + distance))
            {
                return planned + distance;
            }
        }

        return null;
    }
}
