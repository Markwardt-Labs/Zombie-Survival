namespace Markwardt.ZombieSurvival;

/// <summary>One place where something big of the dead lives: the street, where along it, what guards it and the dressing prop (or rubble) it sits at.</summary>
public sealed record LairSite(int Zone, int Index, Vector2 Spot, ZombieKind Kind, string Prop);

/// <summary>The pure rules of the lairs of the street: a pen, a cage and a nest (street props placed by <see cref="StreetSetPieces"/>) each have a big zombie that stands in it, and gnawers lie buried beside the rubble of the Medical District, the Industrial Zone and the Waterfront. Sites come only from the finished street, so every machine and every run agrees on them.</summary>
public static class LairPlan
{
    /// <summary>How close a player has to be before a lair is occupied, and how far the occupant is let go again.</summary>
    public static readonly float WakeRange = 640f;

    /// <summary>How far a guard wanders from its lair.</summary>
    public static readonly float Leash = 90f;

    /// <summary>The ids of the three lair props.</summary>
    public static readonly string[] PropIds = ["lair_pen", "lair_cage", "lair_nest"];

    /// <summary>The props that count as the rubble a gnawer lies buried beside.</summary>
    private static readonly HashSet<string> rubbleProps = ["rubble_heap", "rubble_heap_large", "rubble_pile_small", "rubble_slab", "collapsed_slab", "collapsed_front"];

    /// <summary>How far past the edge of a rubble prop the buried gnawer lies, to either side.</summary>
    private static readonly float rubbleSide = 40f;

    /// <summary>The most gnawers one street buries.</summary>
    private static readonly int gnawersPerStreet = 2;

    /// <summary>The width of the body of a guard that must stay in view, in px.</summary>
    private static readonly float guardWidth = 44f;

    /// <summary>The height of the body of a guard that must stay in view, in px.</summary>
    private static readonly float guardHeight = 84f;

    /// <summary>The height up to which a prop lies low enough to hide nothing.</summary>
    private static readonly float lowHeight = 14f;

    /// <summary>How much of a lair, or of its guard, a prop in front may cover before it counts as hiding it: the share of the height and of the width.</summary>
    private static readonly float hiddenShare = 0.3f;

    /// <summary>Returns the districts a lair prop may stand in.</summary>
    public static IReadOnlyList<District> Districts(string prop)
        => prop switch
        {
            "lair_pen" => [District.Military, District.Industrial, District.Waterfront],
            "lair_cage" => [District.Industrial, District.OldTown],
            "lair_nest" => [District.Industrial],
            _ => [],
        };

    /// <summary>Returns the big zombie that guards a lair prop in a district, or null where the prop has no guard.</summary>
    public static ZombieKind? GuardOf(string prop, District district)
        => !Districts(prop).Contains(district) ? null : prop switch
        {
            "lair_pen" => district == District.Waterfront ? ZombieKind.Grinder : ZombieKind.Juggernaut,
            "lair_cage" => district == District.OldTown ? ZombieKind.Revenant : ZombieKind.Mauler,
            "lair_nest" => ZombieKind.HiveMother,
            _ => null,
        };

    /// <summary>Returns whether a prop is one of the lairs.</summary>
    public static bool IsLair(string id)
        => Array.IndexOf(PropIds, id) >= 0;

    /// <summary>Returns whether a district buries gnawers beside its rubble.</summary>
    public static bool BuriesGnawers(District district)
        => district is District.Medical or District.Industrial or District.Waterfront;

    /// <summary>Returns the sites of a street from the finished street and the heaps of the collapsed Medical streets: the guards of its lair props and the gnawers by its rubble.</summary>
    public static IReadOnlyList<LairSite> Sites(ZoneInfo street, IEnumerable<RubbleSite> heaps, int seed)
    {
        List<LairSite> sites = [];
        if (street.Kind != ZoneKind.Street)
        {
            return sites;
        }

        foreach (StreetProp prop in street.StreetProps.Where(p => IsLair(p.Id)))
        {
            if (GuardOf(prop.Id, street.District) is { } kind)
            {
                sites.Add(new LairSite(street.Id, sites.Count, GuardSpot(prop), kind, prop.Id));
            }
        }

        if (!BuriesGnawers(street.District))
        {
            return sites;
        }

        SeededRandom random = SeededRandom.From(seed, 7100, street.Id);
        List<Vector2> anchors = [.. heaps.Where(h => h.Zone == street.Id).SelectMany(h => new[] { new Vector2(h.X - 100f, 0f), new Vector2(h.X + 100f, 0f) })];
        foreach (StreetProp prop in street.StreetProps.Where(p => rubbleProps.Contains(p.Id)))
        {
            // Beside the heap, level with its foot, so the buried one is not hidden behind it.
            float side = (StreetPropCatalog.Get(prop.Id).Width / 2f) + rubbleSide;
            anchors.Add(new Vector2(prop.Position.X + (random.Chance(0.5f) ? side : -side), prop.Position.Y + 4f));
        }

        int gnawers = 0;
        foreach (Vector2 anchor in anchors.OrderBy(v => v.X))
        {
            if (gnawers >= gnawersPerStreet || !random.Chance(0.55f) || anchor.X < 120f || anchor.X > street.Width - 120f)
            {
                continue;
            }

            Vector2? spot = BuriedSpot(street, random, anchor);
            if (spot != null)
            {
                sites.Add(new LairSite(street.Id, sites.Count, spot.Value, ZombieKind.Gnawer, "rubble"));
                gnawers++;
            }
        }

        return sites;
    }

    /// <summary>Returns where the guard of a lair prop stands.</summary>
    public static Vector2 GuardSpot(StreetProp lair)
        => lair.Position + new Vector2(0f, lair.Id == "lair_cage" ? 14f : -6f);

    /// <summary>Returns whether a body of one size standing at a foot is hidden by a sprite in front of it: the cover is drawn after it (its foot is lower), and covers a share of its height and of its width.</summary>
    public static bool Covers(Vector2 coverFoot, float coverWidth, float coverHeight, Vector2 foot, float width, float height)
    {
        if (coverHeight <= lowHeight || coverFoot.Y <= foot.Y)
        {
            return false;
        }

        float overlapY = foot.Y - Math.Max(coverFoot.Y - coverHeight, foot.Y - height);
        float overlapX = Math.Min(coverFoot.X + (coverWidth / 2f), foot.X + (width / 2f)) - Math.Max(coverFoot.X - (coverWidth / 2f), foot.X - (width / 2f));
        return overlapY > height * hiddenShare && overlapX > width * hiddenShare;
    }

    /// <summary>Returns whether standing a prop at a foot in a street breaks the view of a lair: a lair prop must not stand behind a tall prop or a vehicle that is already there, and no tall prop or vehicle may be put in front of a lair or its guard. Streets of other districts have no lairs and are never refused.</summary>
    public static bool Hides(ZoneInfo street, StreetPropDef def, Vector2 foot)
    {
        if (!PropIds.Any(id => Districts(id).Contains(street.District)))
        {
            return false;
        }

        if (IsLair(def.Id))
        {
            Vector2 spot = GuardSpot(new StreetProp { Id = def.Id, Position = foot, Seed = 0 });
            return street.StreetProps.Any(p => Covers(p.Position, StreetPropCatalog.Get(p.Id).Width, StreetPropCatalog.Get(p.Id).Height, foot, def.Width, def.Height) || Covers(p.Position, StreetPropCatalog.Get(p.Id).Width, StreetPropCatalog.Get(p.Id).Height, spot, guardWidth, guardHeight));
        }

        if (def.Height <= lowHeight)
        {
            return false;
        }

        return street.StreetProps.Any(p => IsLair(p.Id) && (Covers(foot, def.Width, def.Height, p.Position, StreetPropCatalog.Get(p.Id).Width, StreetPropCatalog.Get(p.Id).Height) || Covers(foot, def.Width, def.Height, GuardSpot(p), guardWidth, guardHeight)));
    }

    /// <summary>Returns whether a site is occupied at a campaign group: the kind has to have unlocked.</summary>
    public static bool Open(LairSite site, int group)
        => ZombieRoster.UnlockGroup(site.Kind) <= ZombieRoster.Clamp(group);

    /// <summary>Returns whether a site is close enough to a player to be occupied.</summary>
    public static bool InRange(LairSite site, Vector2 player)
        => Math.Abs(site.Spot.X - player.X) < WakeRange;

    /// <summary>Returns the way a guard of a lair walks when it wanders: its own direction while it is within <see cref="Leash"/> of its lair, and back toward the lair once it strays further, so the guard stays in view of its pen.</summary>
    public static Vector2 Pull(Vector2 position, Vector2 home, Vector2 direction)
        => position.DistanceTo(home) <= Leash ? direction : (home - position).Normalized();

    // A spot where nothing taller stands in front of the mound, so the claw and the bursting out are seen.
    private static Vector2? BuriedSpot(ZoneInfo street, SeededRandom random, Vector2 anchor)
    {
        for (int attempt = 0; attempt < 8; attempt++)
        {
            Vector2? point = attempt == 0 && anchor.Y > 0f && street.CanStandBody(anchor) ? anchor : street.FreePoint(random, anchor.X - 24f, anchor.X + 24f);
            if (point is { } spot && !Covered(street, spot))
            {
                return spot;
            }
        }

        return null;
    }

    private static bool Covered(ZoneInfo street, Vector2 spot)
        => street.StreetProps.Any(p => !rubbleProps.Contains(p.Id) && p.Position.Y > spot.Y - 2f && p.Position.Y < spot.Y + 70f && Math.Abs(p.Position.X - spot.X) < (StreetPropCatalog.Get(p.Id).Width / 2f) + 26f && StreetPropCatalog.Get(p.Id).Height > 14);
}
