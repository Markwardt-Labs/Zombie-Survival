namespace Markwardt.ZombieSurvival;

/// <summary>Finds where in the room of a special place the keeper's trade display can stand: against the back wall, covering no piece, window, door or person, or else on a bare patch of floor near the keeper. It adds no prop and blocks nothing, so nothing a save counts moves.</summary>
public static class PlaceDisplay
{
    private static readonly float sideMargin = 40f;

    private static readonly float reach = 400f;

    // A piece hung this far up the wall clears the top of the display.
    private static readonly int clearAbove = 28;

    // Room left round the keeper, where a visitor stands to talk and a trestle may carry the work.
    private static readonly float keeperRoom = 56f;

    /// <summary>Returns the foot of a free place for a display of a size, against the back wall for preference and nearest the keeper, or null when the room has none. <paramref name="fixtures"/> are the areas of what else is fixed to the back wall, which the display does not stand in front of.</summary>
    public static Vector2? Spot(ZoneInfo room, SpecialPlan plan, float width, float height, IReadOnlyList<Rect2>? fixtures = null)
    {
        if (room.SectionAt(plan.Position.X, plan.Position.Y) is not { Row: 0 } section)
        {
            return null;
        }

        float half = width / 2f;
        float low = section.X0 + sideMargin + half;
        float high = section.X1 - sideMargin - half;
        float wallY = ZoneInfo.FloorTop + 6f;
        for (float step = 0f; step <= reach; step += 4f)
        {
            foreach (float x in new[] { plan.Position.X - step, plan.Position.X + step })
            {
                if (x >= low && x <= high && FreeAtWall(room, plan, x, half) && !(fixtures?.Any(f => f.End.Y > wallY - height && f.End.X > x - half - 2f && f.Position.X < x + half + 2f) ?? false))
                {
                    return new Vector2(MathF.Round(x), wallY);
                }
            }
        }

        Vector2? best = null;
        float bottom = Math.Min(room.Floor.End.Y - 10f, plan.Position.Y + 60f);
        for (float y = ZoneInfo.FloorTop + height + 2f; y <= bottom; y += 6f)
        {
            for (float x = low; x <= high; x += 6f)
            {
                Vector2 spot = new(MathF.Round(x), MathF.Round(y));
                if ((best is not { } held || spot.DistanceSquaredTo(plan.Position) < held.DistanceSquaredTo(plan.Position)) && FreeOnFloor(room, plan, spot, width, height))
                {
                    best = spot;
                }
            }
        }

        return best;
    }

    /// <summary>Returns whether a piece near the back wall can be covered by the display: not a flat mat, and not a piece hung high above it.</summary>
    public static bool Covers(PropDef def)
        => def.Placement != PropPlacement.Flat && !(def.Placement == PropPlacement.Wall && def.WallHeight >= clearAbove);

    private static bool FreeAtWall(ZoneInfo room, SpecialPlan plan, float x, float half)
    {
        // Only what stands or hangs near the back wall can be covered by a display there.
        float depth = ZoneInfo.FloorTop + 30f;
        bool Near(float otherX, float otherHalf)
            => Math.Abs(otherX - x) < half + otherHalf + 3f;

        return !room.Windows.Any(w => w.Side == GateSide.North && Near(w.Position, w.Width / 2f))
            && !room.Gates.Any(g => g.Side == GateSide.North && Near(g.Position, g.HalfWidth + 12f))
            && !room.Props.Any(p => p.FootY <= depth && Covers(p.Def) && Near(p.X, p.Def.Width / 2f))
            && !(plan.Position.Y <= depth && Near(plan.Position.X, 16f))
            && !plan.Hands.Any(h => h.Position.Y <= depth && Near(h.Position.X, 16f));
    }

    private static bool FreeOnFloor(ZoneInfo room, SpecialPlan plan, Vector2 spot, float width, float height)
    {
        Rect2 drawn = new(spot.X - (width / 2f), spot.Y - height, width, height);
        Rect2 ground = new(drawn.Position.X, spot.Y - 8f, width, 10f);
        return spot.DistanceTo(plan.Position) >= keeperRoom
            && !plan.Hands.Any(h => drawn.Grow(18f).HasPoint(h.Position))
            && !room.Blockers.Any(b => b.Intersects(ground))
            && !room.Containers.Any(c => ground.Grow(12f).HasPoint(c.UsePoint))
            && !room.Props.Any(p => Covers(p.Def) && p.Def.Placement != PropPlacement.Wall && drawn.Grow(2f).Intersects(new Rect2(p.X - (p.Def.Width / 2f), p.FootY - p.Def.Height, p.Def.Width, p.Def.Height)));
    }
}
