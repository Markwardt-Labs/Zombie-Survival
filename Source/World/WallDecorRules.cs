namespace Markwardt.ZombieSurvival;

/// <summary>Where the things hung on the back wall of a room are drawn. Their placed position stays what the generator gave them, since saves and containers go by it, but one that tall furniture would partly hide is drawn a little higher or to the side, into free wall. One that would lie on another decoration is moved off it the same way, and one that would reach above the top of the wall is drawn lower.</summary>
public static class WallDecorRules
{
    /// <summary>The furthest a decoration is drawn to the side of where it was placed.</summary>
    public static readonly int MostAside = 28;

    // A pixel or two behind the edge of a shelf reads as depth and needs no moving.
    private static readonly float tolerance = 2f;

    // Every place a decoration may be drawn at, nearest first: moving up costs less than moving along, which also takes it away from where it is used.
    private static readonly Vector2I[] steps = [.. Enumerable.Range(0, ZoneInfo.FloorTop)
        .SelectMany(up => Enumerable.Range(-MostAside, (MostAside * 2) + 1).Select(aside => new Vector2I(aside, -up)))
        .OrderBy(s => (Math.Abs(s.X) * 1.5f) - s.Y)
        .ThenBy(s => s.X)];

    /// <summary>Returns the drawn offset of every wall decoration of a floor that needs one, by prop index.</summary>
    public static IReadOnlyDictionary<int, Vector2> Offsets(ZoneInfo room)
    {
        Dictionary<int, Vector2> offsets = [];
        if (!room.IsRoom)
        {
            return offsets;
        }

        List<PlacedProp> decor = [.. room.Props.Where(p => p.Def.Placement == PropPlacement.Wall)];
        List<Rect2> furniture = [.. room.Props.Where(p => p.Def.Placement is PropPlacement.Back or PropPlacement.Floor).Select(StandingRect)];
        List<Rect2> openings = [.. Openings(room)];
        Dictionary<int, Rect2> hung = decor.ToDictionary(p => p.Index, p => Lowered(HungRect(p)));
        foreach (PlacedProp prop in decor)
        {
            Rect2 rect = hung[prop.Index];
            Vector2 lowered = rect.Position - HungRect(prop).Position;
            if (lowered != Vector2.Zero)
            {
                offsets[prop.Index] = lowered;
            }

            // Of two decorations on one another the later one moves, however far the furniture lets it.
            bool onAnother = decor.Any(o => o.Index < prop.Index && hung[o.Index].Intersects(rect));
            float bestCover = Covered(rect, furniture) + (onAnother ? rect.Area + 1f : 0f);
            if (bestCover <= 0f)
            {
                continue;
            }

            RoomSection? section = room.Sections.FirstOrDefault(s => s.Row == 0 && prop.X >= s.X0 && prop.X <= s.X1);
            float left = (section?.X0 ?? 0f) + ZoneInfo.SideWall;
            float right = (section?.X1 ?? room.Width) - ZoneInfo.SideWall;
            Rect2 reach = new(rect.Position.X - MostAside, 0f, rect.Size.X + (MostAside * 2), rect.End.Y);
            List<Rect2> near = [.. furniture.Where(f => reach.Intersects(f))];
            List<Rect2> others = [.. hung.Where(h => h.Key != prop.Index && reach.Intersects(h.Value)).Select(h => h.Value), .. openings.Where(o => reach.Intersects(o))];
            Vector2 best = Vector2.Zero;
            int mostUp = Math.Max(0, (int)rect.Position.Y - 4);

            // The places are tried nearest first, so the first clear one is the one to take.
            foreach (Vector2I step in steps)
            {
                if (-step.Y > mostUp)
                {
                    continue;
                }

                Rect2 moved = new(rect.Position + step, rect.Size);
                if (moved.Position.X < left || moved.End.X > right || others.Any(o => o.Intersects(moved)))
                {
                    continue;
                }

                float cover = Covered(moved, near);
                if (cover < bestCover)
                {
                    (best, bestCover) = (step, cover);
                    if (cover <= 0f)
                    {
                        break;
                    }
                }
            }

            if (best != Vector2.Zero)
            {
                offsets[prop.Index] = lowered + best;
                hung[prop.Index] = new Rect2(rect.Position + best, rect.Size);
            }
        }

        return offsets;
    }

    // The top of the floor is the edge of everything drawn of it, so a tall decoration hung high is drawn lower rather than cut off.
    private static Rect2 Lowered(Rect2 decor)
        => decor.Position.Y < 0f ? new Rect2(decor.Position.X, 0f, decor.Size.X, decor.Size.Y) : decor;

    /// <summary>Returns how much of a rectangle on the wall the furniture in front of it hides, in square pixels beyond the slight overlap that reads as depth.</summary>
    public static float Covered(Rect2 decor, IReadOnlyList<Rect2> furniture)
    {
        float covered = 0f;
        foreach (Rect2 piece in furniture)
        {
            float across = Math.Min(decor.End.X, piece.End.X) - Math.Max(decor.Position.X, piece.Position.X);
            float down = Math.Min(decor.End.Y, piece.End.Y) - Math.Max(decor.Position.Y, piece.Position.Y);
            if (across > tolerance && down > tolerance)
            {
                covered += across * down;
            }
        }

        return covered;
    }

    /// <summary>Returns the rectangle a wall decoration is placed in, in room coordinates.</summary>
    public static Rect2 HungRect(PlacedProp prop)
        => new(prop.X - (prop.Def.Width / 2f), ZoneInfo.FloorTop - prop.Def.WallHeight - prop.Def.Height, prop.Def.Width, prop.Def.Height);

    /// <summary>Returns the rectangle the picture of a standing piece of furniture fills, in room coordinates.</summary>
    public static Rect2 StandingRect(PlacedProp prop)
        => new(prop.X - (prop.Def.Width / 2f), prop.FootY - prop.Def.Height, prop.Def.Width, prop.Def.Height);

    // Windows, doorways to the street and stairs of the back wall, which a decoration must not be moved over.
    private static IEnumerable<Rect2> Openings(ZoneInfo room)
    {
        foreach (WindowInfo window in room.Windows.Where(w => w.Side == GateSide.North))
        {
            yield return new Rect2(window.Position - (window.Width / 2f), ZoneInfo.FloorTop - window.Sill - window.Height, window.Width, window.Height);
        }

        foreach (GateInfo gate in room.Gates.Where(g => g.Side == GateSide.North))
        {
            float half = gate.IsStairs ? Math.Max(24f, gate.HalfWidth) : 18f;
            yield return new Rect2(gate.Position - half, ZoneInfo.FloorTop - 62f, half * 2f, 62f);
        }
    }
}
