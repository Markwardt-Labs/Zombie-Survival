namespace Markwardt.ZombieSurvival;

/// <summary>Finds the wall in a room of the base for the catch board. It depends only on the room and what the base holds, so every machine hangs it in the same place.</summary>
public static class CatchWall
{
    /// <summary>The height on the back wall at which the bottom of the board hangs where the wall is free.</summary>
    public static readonly float Bottom = ZoneInfo.FloorTop - 22f;

    // Furnished rooms often leave no bare stretch, and higher up the board clears more of what stands against the wall.
    private static readonly float[] bottoms = [Bottom, Bottom - 12f, Bottom - 22f, Bottom - 28f];

    // A picture behind the board is simply covered by it, while furniture in front hides part of the board.
    private static readonly float pictureWeight = 0.15f;

    /// <summary>Returns the rectangle of the board on the wall, from its middle and the height of its bottom.</summary>
    public static Rect2 Rect(Vector2 at)
        => new(at.X - (ForageArt.BoardWidth / 2f), at.Y - ForageArt.BoardHeight, ForageArt.BoardWidth, ForageArt.BoardHeight);

    /// <summary>Returns where the board hangs in a room, as the x of its middle and the height of its bottom: a bare stretch of wall, else the one with the least furniture and pictures in the way. It never covers a window, a door, stairs, a prop of the base, the contract board, the radio or anything that is searched, and null means there is no such place.</summary>
    public static Vector2? Find(ZoneInfo room, IReadOnlyList<BaseSpot> spots, float? board, float? radio)
        => Find(room, spots, board, radio, out _);

    /// <summary>As <see cref="Find(ZoneInfo, IReadOnlyList{BaseSpot}, float?, float?)"/>, also giving how much of the board is in the way of something, in square pixels with pictures counted lightly, so the barest room can be chosen.</summary>
    public static Vector2? Find(ZoneInfo room, IReadOnlyList<BaseSpot> spots, float? board, float? radio, out float covered)
    {
        covered = float.MaxValue;
        if (!room.IsRoom)
        {
            return null;
        }

        IReadOnlyDictionary<int, Vector2> hung = WallDecorRules.Offsets(room);
        HashSet<int> searched = [.. room.Containers.Select(c => c.PropIndex)];
        List<Rect2> pictures = [];
        List<Rect2> furniture = [];
        List<Rect2> taken = RoomFittings.Taken(room, hung, [], false);
        foreach (PlacedProp prop in room.Props)
        {
            if (prop.Def.Placement == PropPlacement.Wall)
            {
                Rect2 rect = WallDecorRules.HungRect(prop);
                rect = new Rect2(rect.Position + hung.GetValueOrDefault(prop.Index), rect.Size);
                if (prop.Special == 0 && !searched.Contains(prop.Index))
                {
                    taken.Remove(rect);
                    pictures.Add(rect);
                }
            }
            else if (prop.Def.Placement != PropPlacement.Flat)
            {
                furniture.Add(WallDecorRules.StandingRect(prop));
            }
        }

        taken.AddRange(room.Doorways.Select(d => new Rect2(d.X - 20f, 0f, 40f, ZoneInfo.FloorTop)));
        taken.AddRange(spots.Where(s => s.Zone == room.Id).Select(ManorHomeSpaces.BaseRect));
        if (board is { } b)
        {
            taken.Add(new Rect2(b - 34f, 0f, 68f, ZoneInfo.FloorTop));
        }

        if (radio is { } r)
        {
            taken.Add(new Rect2(r - 22f, 0f, 44f, ZoneInfo.FloorTop));
        }

        float half = ForageArt.BoardWidth / 2f;
        Vector2? best = null;
        foreach (float bottom in bottoms)
        {
            for (float x = half + 20f; x <= room.Width - half - 20f; x += 12f)
            {
                Vector2 at = new(x, bottom);
                Rect2 rect = Rect(at);
                if (!room.CanStand(new Vector2(x, room.Floor.Position.Y + 14f), true) || taken.Any(t => t.Intersects(rect)) || room.Gates.Any(g => g.Side == GateSide.North && Math.Abs(g.Position - x) < g.HalfWidth + half))
                {
                    continue;
                }

                float over = furniture.Sum(f => f.Intersection(rect).Area) + (pictures.Sum(p => p.Intersection(rect).Area) * pictureWeight);
                if (over < covered)
                {
                    (best, covered) = (at, over);
                }

                if (over <= 0f)
                {
                    return best;
                }
            }
        }

        return best;
    }
}
