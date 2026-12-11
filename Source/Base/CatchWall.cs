namespace Markwardt.ZombieSurvival;

/// <summary>Finds free wall in a room of the base for the catch board. It depends only on the room and what the base holds, so every machine hangs it in the same place.</summary>
public static class CatchWall
{
    /// <summary>The height on the back wall at which the bottom of the board hangs.</summary>
    public static readonly float Bottom = ZoneInfo.FloorTop - 22f;

    /// <summary>Returns the rectangle of the board on the wall with its middle at an x.</summary>
    public static Rect2 Rect(float x)
        => new(x - (ForageArt.BoardWidth / 2f), Bottom - ForageArt.BoardHeight, ForageArt.BoardWidth, ForageArt.BoardHeight);

    /// <summary>Returns the x of the middle of the board on the back wall of a room, or null when nowhere is clear of its furnishing, doors, base props, contract board and radio.</summary>
    public static float? Find(ZoneInfo room, IReadOnlyList<BaseSpot> spots, float? board, float? radio)
    {
        if (!room.IsRoom)
        {
            return null;
        }

        List<Rect2> taken = RoomFittings.Taken(room, WallDecorRules.Offsets(room), [], true);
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
        for (float x = half + 20f; x <= room.Width - half - 20f; x += 12f)
        {
            Vector2 stand = new(x, room.Floor.Position.Y + 14f);
            Rect2 rect = Rect(x);
            if (room.CanStand(stand, true) && !taken.Any(t => t.Intersects(rect)) && !room.Gates.Any(g => g.Side == GateSide.North && Math.Abs(g.Position - x) < g.HalfWidth + half))
            {
                return x;
            }
        }

        return null;
    }
}
