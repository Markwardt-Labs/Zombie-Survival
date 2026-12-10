namespace Markwardt.ZombieSurvival;

/// <summary>Finds open ground for somebody who turns up while the game runs (a trader's stall, a stranger, a zombie of a pack), so nobody is put inside a wreck, behind one or on top of another person. The seeded plans of the city do not use it.</summary>
public static class StandingRoom
{
    /// <summary>The height of a person's picture, in pixels.</summary>
    public static readonly float FigureHeight = 34f;

    /// <summary>The share of a person that a piece standing in front may hide.</summary>
    public static readonly float MostCovered = 0.25f;

    /// <summary>How near another person's foot may be side by side.</summary>
    public static readonly float PersonGap = 20f;

    private static readonly float[] lanes = [0f, 10f, -10f, 20f, -20f, 30f, -30f, -40f];

    private static readonly float step = 6f;

    /// <summary>Returns whether a person, or a stall <paramref name="half"/> wide to each side, can stand with its foot at a point: on open ground, mostly in view, not in a way through and not on somebody.</summary>
    public static bool Clear(ZoneInfo zone, Vector2 foot, float half = 7f, IReadOnlyList<Vector2>? taken = null)
    {
        if (!zone.CanStandBody(foot, true) || !zone.CanStandBody(foot - new Vector2(half, 0f), true) || !zone.CanStandBody(foot + new Vector2(half, 0f), true))
        {
            return false;
        }

        Rect2 ground = new(foot.X - half, foot.Y - 6f, half * 2f, 9f);
        foreach (Rect2 blocker in zone.Blockers)
        {
            if (blocker.Intersects(ground))
            {
                return false;
            }
        }

        if (zone.Gates.Any(g => zone.Arrival(g).DistanceTo(foot) < half + 20f) || zone.Doorways.Any(d => Math.Abs(d.X - foot.X) < d.HalfWidth + half && Math.Abs(d.Y - foot.Y) < 14f))
        {
            return false;
        }

        if (taken != null && taken.Any(t => Math.Abs(t.X - foot.X) < half + (PersonGap / 2f) && Math.Abs(t.Y - foot.Y) < 12f))
        {
            return false;
        }

        return Covered(zone, foot, half) <= MostCovered;
    }

    /// <summary>Returns the open point nearest to a wanted one along the street or room, or null when none lies within <paramref name="reach"/> pixels. <paramref name="allowed"/> rules out stretches by their x.</summary>
    public static Vector2? Near(ZoneInfo zone, Vector2 wanted, float half = 7f, float reach = 360f, IReadOnlyList<Vector2>? taken = null, Func<float, bool>? allowed = null)
    {
        for (float away = 0f; away <= reach; away += step)
        {
            foreach (float side in away == 0f ? [1f] : new[] { 1f, -1f })
            {
                float x = MathF.Round(wanted.X + (side * away));
                if (allowed != null && !allowed(x))
                {
                    continue;
                }

                foreach (float lane in lanes)
                {
                    Vector2 point = new(x, wanted.Y + lane);
                    if (Clear(zone, point, half, taken))
                    {
                        return point;
                    }
                }
            }
        }

        return null;
    }

    /// <summary>Returns where a trader's cart goes, near the wanted point: with room for its whole width where there is any, else for its counter, else anywhere along the street that has that much. <paramref name="allowed"/> keeps it off stretches such as the front of a stairwell while it can.</summary>
    public static Vector2 Stall(ZoneInfo zone, Vector2 wanted, float wide, float narrow, Func<float, bool> allowed)
        => Near(zone, wanted, wide, 600f, null, allowed)
            ?? Near(zone, wanted, narrow, 600f, null, allowed)
            ?? Near(zone, wanted, narrow, zone.Width, null, allowed)
            ?? Near(zone, wanted, narrow, zone.Width)
            ?? wanted;

    /// <summary>Returns the share of a figure, or of a stall of that half width, that pieces standing in front of it hide.</summary>
    public static float Covered(ZoneInfo zone, Vector2 foot, float half = 7f)
    {
        Rect2 box = new(foot.X - half, foot.Y - FigureHeight, half * 2f, FigureHeight);
        float hidden = 0f;
        if (zone.HasStreetProps)
        {
            foreach (StreetProp prop in zone.StreetProps)
            {
                if (OcclusionRules.InFront(prop.Position.Y, foot.Y) && StreetPropCatalog.TryGet(prop.Id, out StreetPropDef? def) && def.FootDepth > 0)
                {
                    hidden += new Rect2(prop.Position.X - (def.Width / 2f), prop.Position.Y - def.Height, def.Width, def.Height).Intersection(box).Area;
                }
            }
        }
        else
        {
            foreach (PlacedProp prop in zone.Props)
            {
                if (OcclusionRules.InFront(prop.FootY, foot.Y) && prop.Def.Blocks)
                {
                    hidden += new Rect2(prop.X - (prop.Def.Width / 2f), prop.FootY - prop.Def.Height, prop.Def.Width, prop.Def.Height).Intersection(box).Area;
                }
            }
        }

        return Math.Min(1f, hidden / box.Area);
    }
}
