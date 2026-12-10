namespace Markwardt.ZombieSurvival;

/// <summary>Where the loops hung flat on a building front (washing, bunting, shop signs, lanterns, hanging plants) are drawn, so none of them hangs across the name of a building. Only the picture moves: the plan stays as it was.</summary>
public static class LoopHang
{
    /// <summary>How far above the foot of the front the bottom of a hung loop stays, so it never trails on the pavement.</summary>
    public static readonly float Clearance = 18f;

    /// <summary>Returns true for the loops that are hung on a front.</summary>
    public static bool OnFront(AmbientLoopKind kind)
        => kind is AmbientLoopKind.Clothesline or AmbientLoopKind.Bunting or AmbientLoopKind.HangingSign or AmbientLoopKind.HangingLantern or AmbientLoopKind.HangingPlant;

    /// <summary>Returns where a hung picture of a size goes so it covers none of the name boards: where it was planned, else under the board, else beside it, else over it, or null when there is no clear place.</summary>
    /// <param name="spot">The planned top left corner.</param>
    /// <param name="size">The size of the picture.</param>
    /// <param name="boards">The name boards near it, in street coordinates.</param>
    /// <param name="front">The wall it hangs on, from its highest to its lowest row.</param>
    public static Vector2? Clear(Vector2 spot, Vector2 size, IReadOnlyList<Rect2> boards, Rect2 front)
    {
        bool Covers(Vector2 at) => boards.Any(b => b.Intersects(new Rect2(at, size)));
        if (!Covers(spot))
        {
            return spot;
        }

        Rect2 board = boards.First(b => b.Intersects(new Rect2(spot, size)));
        float lowest = front.End.Y - Clearance - size.Y;
        float left = front.Position.X;
        float right = front.End.X - size.X;
        Vector2[] tries =
        [
            new(spot.X, board.End.Y + 1f),
            new(board.End.X + 2f, spot.Y),
            new(board.Position.X - size.X - 2f, spot.Y),
            new(spot.X, board.Position.Y - size.Y - 1f),
        ];
        foreach (Vector2 at in tries)
        {
            if (at.X >= left && at.X <= right && at.Y >= front.Position.Y && at.Y <= lowest && !Covers(at))
            {
                return at;
            }
        }

        return null;
    }
}
