namespace Markwardt.ZombieSurvival;

/// <summary>How near a player must be to a door to act on it. The reach is generous: standing in the gap, beside the wall on either side, or in front of or behind it all count.</summary>
public static class DoorReach
{
    /// <summary>How far past the ends of a door footprint, along its wall, the reach goes.</summary>
    public static readonly float Along = 36f;

    /// <summary>How far past the faces of a door footprint, across its wall, the reach goes.</summary>
    public static readonly float Across = 40f;

    /// <summary>The extra reach across the wall of a doorway with furniture against it, so the furniture can be pulled away from beside it.</summary>
    public static readonly float BracedAcross = 48f;

    /// <summary>The extra reach across the edge of a zone for a gate door with furniture against it.</summary>
    public static readonly float BracedGateAcross = 36f;

    /// <summary>Returns the ground from which a doorway can be acted on: its footprint grown by <see cref="Along"/> along the wall and <see cref="Across"/> across it.</summary>
    public static Rect2 Area(Doorway doorway, bool braced = false)
    {
        float across = Across + (braced ? BracedAcross : 0f);
        return doorway.Horizontal
            ? doorway.Block.GrowIndividual(Along, across, Along, across)
            : doorway.Block.GrowIndividual(across, Along, across, Along);
    }

    /// <summary>Returns whether a point is within reach of a doorway.</summary>
    public static bool InReach(Doorway doorway, Vector2 point, bool braced = false)
        => Area(doorway, braced).HasPoint(point);

    /// <summary>Returns how far a point is from the footprint of a doorway, which is zero in the gap itself.</summary>
    public static float Distance(Doorway doorway, Vector2 point)
    {
        Rect2 block = doorway.Block;
        float dx = Math.Max(Math.Max(block.Position.X - point.X, 0f), point.X - block.End.X);
        float dy = Math.Max(Math.Max(block.Position.Y - point.Y, 0f), point.Y - block.End.Y);
        return new Vector2(dx, dy).Length();
    }

    /// <summary>Returns whether a point is within reach of a gate that has a door: the width of the gate grown by <see cref="Along"/> and <see cref="Across"/> from where it is used.</summary>
    public static bool InReach(ZoneInfo zone, GateInfo gate, Vector2 point, bool braced = false)
    {
        Vector2 standing = zone.Standing(gate);
        float along = gate.HalfWidth + Along;
        float across = Across + (braced ? BracedGateAcross : 0f);
        return gate.Side.IsHorizontalEdge
            ? Math.Abs(point.X - gate.Position) <= along && Math.Abs(point.Y - standing.Y) <= across
            : Math.Abs(point.Y - gate.Position) <= along && Math.Abs(point.X - standing.X) <= across;
    }
}
