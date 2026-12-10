namespace Markwardt.ZombieSurvival;

/// <summary>What the staged street encounters do to what stands where they are laid out. An encounter is kept clear of the foot of a prop only, so a wide piece such as a bus can be drawn straight over a bush, and a small one such as a box can vanish behind a dumpster. Small clutter gives way: it is not drawn and does not block. A searchable piece that would be swallowed, and a small encounter piece behind a prop that stays, are drawn in front instead. Worked out from the seed alone, so every machine agrees, and nothing of the city is renumbered.</summary>
public sealed class StagedGround
{
    /// <summary>The most two feet may differ in depth for one thing to be drawn through the other rather than clearly in front of it.</summary>
    public static readonly float Depth = 12f;

    /// <summary>The share of the narrower of two things that has to lie inside the other.</summary>
    public static readonly float Share = 0.5f;

    // Wider or taller than this is scenery of its own, not clutter that makes way.
    private static readonly int clutterWidth = 66;

    private static readonly int clutterHeight = 56;

    // A middling piece that a wider one covers all but whole goes too: left standing it reads as run through it.
    private static readonly int coveredWidth = 96;

    private static readonly int coveredHeight = 64;

    private static readonly float coveredShare = 0.9f;

    // Props something else stands on, lights, burns or hangs from, which must stay where they are.
    private static readonly HashSet<string> fixtures =
    [
        "lamp_post", "gas_lamp", "utility_pole", "trash_can", "fire_barrel", "barrel_camp", "manhole", "subway_sign", "car_sedan", "car_van", "car_wreck", "truck",
    ];

    private readonly Dictionary<int, HashSet<int>> cleared = [];

    private readonly Dictionary<(int Zone, int Prop), float> fronted = [];

    private readonly Dictionary<(string Key, string Piece), float> piecesFronted = [];

    private StagedGround()
    {
    }

    /// <summary>Gets nothing cleared and nothing moved forward.</summary>
    public static StagedGround None { get; } = new();

    /// <summary>Returns the indices of the street props of a zone that made way.</summary>
    public IReadOnlySet<int> Cleared(int zone)
        => cleared.TryGetValue(zone, out HashSet<int>? set) ? set : [];

    /// <summary>Returns the depth a searchable prop is sorted at so it is seen in front of the piece that would swallow it, or null to sort it at its own foot.</summary>
    public float? FrontOf(int zone, int prop)
        => fronted.TryGetValue((zone, prop), out float y) ? y : null;

    /// <summary>Returns the depth a piece of an encounter is sorted at so a prop that stays does not hide it, or null to sort it at its own foot.</summary>
    public float? PieceFrontOf(string key, string piece)
        => piecesFronted.TryGetValue((key, piece), out float y) ? y : null;

    /// <summary>Works out the staged ground of a finished city.</summary>
    public static StagedGround Of(CityMap city)
    {
        StagedGround staged = new();
        foreach (ZoneInfo zone in city.Zones.Where(z => z.Kind == ZoneKind.Street))
        {
            List<EncounterPlan> plans = [.. city.PlannedEncounters.Where(p => p.Zone == zone.Id)];
            List<(float Left, float Right, float Foot, float Height)> pieces = [.. plans.SelectMany(Pieces)];
            if (pieces.Count == 0)
            {
                continue;
            }

            HashSet<int> kept = [.. zone.Containers.Select(c => c.PropIndex), .. city.StreetHazards.Cars.Where(c => c.Zone == zone.Id).Select(c => c.PropIndex)];
            IReadOnlyList<AmbientLoop> loops = AmbientLoops.Plan(city, zone);
            for (int i = 0; i < zone.StreetProps.Count; i++)
            {
                StreetProp prop = zone.StreetProps[i];
                StreetPropDef def = StreetPropCatalog.Get(prop.Id);
                if (StreetPropCatalog.IsDecal(prop.Id))
                {
                    continue;
                }

                foreach ((float left, float right, float foot, float height) in pieces)
                {
                    if (!Swallowed(prop.Position, def.Width, def.Height, left, right, foot, height))
                    {
                        continue;
                    }

                    if (zone.Containers.Any(c => c.PropIndex == i))
                    {
                        // Only a piece drawn over it hides it; one behind it is hidden by it, which is how things stand.
                        if (foot >= prop.Position.Y)
                        {
                            staged.fronted[(zone.Id, i)] = Math.Max(foot + 0.5f, staged.FrontOf(zone.Id, i) ?? 0f);
                        }
                    }
                    else if (!kept.Contains(i) && MayGo(def, prop, loops, Math.Min(right, prop.Position.X + (def.Width / 2f)) - Math.Max(left, prop.Position.X - (def.Width / 2f)), right - left))
                    {
                        if (!staged.cleared.TryGetValue(zone.Id, out HashSet<int>? set))
                        {
                            staged.cleared[zone.Id] = set = [];
                        }

                        set.Add(i);
                    }
                }
            }

            // After the clutter has made way, a small piece behind what stays is brought forward of it.
            foreach (EncounterPlan plan in plans)
            {
                foreach ((string name, float left, float right, float foot, float height) in Named(plan))
                {
                    for (int i = 0; i < zone.StreetProps.Count; i++)
                    {
                        StreetProp prop = zone.StreetProps[i];
                        StreetPropDef def = StreetPropCatalog.Get(prop.Id);
                        if (foot < prop.Position.Y && right - left <= def.Width && !StreetPropCatalog.IsDecal(prop.Id) && !staged.Cleared(zone.Id).Contains(i)
                            && Swallowed(prop.Position, def.Width, def.Height, left, right, foot, height))
                        {
                            staged.piecesFronted[(plan.Key, name)] = Math.Max(prop.Position.Y + 0.5f, staged.PieceFrontOf(plan.Key, name) ?? 0f);
                        }
                    }
                }
            }
        }

        return staged;
    }

    /// <summary>Returns whether a thing standing at a foot and a piece are drawn through each other: close in depth, much of the narrower one inside the other, and the one in front tall enough to hide the one behind.</summary>
    public static bool Swallowed(Vector2 foot, float width, float height, float left, float right, float pieceFoot, float pieceHeight)
    {
        if (Math.Abs(pieceFoot - foot.Y) > Depth)
        {
            return false;
        }

        float shared = Math.Min(right, foot.X + (width / 2f)) - Math.Max(left, foot.X - (width / 2f));
        if (shared < Math.Min(width, right - left) * Share)
        {
            return false;
        }

        return pieceFoot >= foot.Y ? pieceHeight >= height * Share : height >= pieceHeight * Share;
    }

    /// <summary>Returns the painted pieces of an encounter as the span, foot and height of what is opaque in them, both as it is found and once it has been dealt with.</summary>
    public static IEnumerable<(float Left, float Right, float Foot, float Height)> Pieces(EncounterPlan plan)
        => Named(plan).Select(p => (p.Left, p.Right, p.Foot, p.Height));

    private static IEnumerable<(string Name, float Left, float Right, float Foot, float Height)> Named(EncounterPlan plan)
    {
        IEncounter rules = EncounterRegistry.Of(plan.Kind);
        foreach (EncounterState state in new[] { new EncounterState(plan, []), new EncounterState(plan, [$"{plan.Key}:open", $"{plan.Key}:switch", plan.Key]) })
        {
            foreach (EncounterSprite sprite in rules.Draw(plan, state).Sprites)
            {
                if (sprite.Canvas is { } canvas)
                {
                    Rect2I used = Opaque(canvas);
                    if (used.Size.X > 0)
                    {
                        float x = sprite.Foot.X - (canvas.Width / 2);
                        float from = sprite.Flip ? x + canvas.Width - used.End.X : x + used.Position.X;
                        yield return (sprite.Name, from, from + used.Size.X, sprite.Foot.Y, canvas.Height - used.Position.Y);
                    }
                }
                else if (StreetPropCatalog.TryGet(sprite.Prop, out StreetPropDef? def))
                {
                    yield return (sprite.Name, sprite.Foot.X - (def.Width / 2f), sprite.Foot.X + (def.Width / 2f), sprite.Foot.Y, def.Height);
                }
            }
        }
    }

    private static bool MayGo(StreetPropDef def, StreetProp prop, IReadOnlyList<AmbientLoop> loops, float shared, float pieceWidth)
        => ((def.Width <= clutterWidth && def.Height <= clutterHeight) || (def.Width <= coveredWidth && def.Height <= coveredHeight && pieceWidth >= def.Width && shared >= def.Width * coveredShare))
            && !fixtures.Contains(prop.Id) && !LairPlan.IsLair(prop.Id) && !Shelters.IsStreet(prop.Id) && PropFires.Of(prop.Id) == null
            && !loops.Any(l => Math.Abs(l.Position.X - prop.Position.X) <= def.Width / 2f && l.Position.Y <= prop.Position.Y + 2f && l.Position.Y >= prop.Position.Y - def.Height - 24f);

    private static Rect2I Opaque(PixelCanvas canvas)
    {
        int left = canvas.Width;
        int right = -1;
        int top = canvas.Height;
        for (int y = 0; y < canvas.Height; y++)
        {
            for (int x = 0; x < canvas.Width; x++)
            {
                if (canvas.Get(x, y).A > 0.5f)
                {
                    left = Math.Min(left, x);
                    right = Math.Max(right, x);
                    top = Math.Min(top, y);
                }
            }
        }

        return right < 0 ? new Rect2I() : new Rect2I(left, top, right - left + 1, canvas.Height - top);
    }
}
