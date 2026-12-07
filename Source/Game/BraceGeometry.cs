namespace Markwardt.ZombieSurvival;

/// <summary>The shapes involved in pushing furniture against doors.</summary>
public static class BraceGeometry
{
    /// <summary>The farthest the furniture can start from its door and still be pushed there.</summary>
    public static readonly float PushReach = 170f;

    /// <summary>Returns the ground a blocking prop covers when its foot middle is at a point.</summary>
    public static Rect2 Block(PropDef def, float x, float footY)
        => new(x - (def.Width * 0.46f), footY - def.FootDepth, def.Width * 0.92f, def.FootDepth);

    /// <summary>Returns where the foot of a prop goes to stand against a doorway, on one side of its door.</summary>
    public static Vector2 AtDoorway(PropDef def, Doorway doorway, int side)
    {
        if (doorway.Horizontal)
        {
            return side > 0 ? new Vector2(doorway.X, doorway.Y + 6f + def.FootDepth) : new Vector2(doorway.X, doorway.Y - 6f);
        }

        return new Vector2(doorway.X + (side * (6f + (def.Width * 0.46f))), doorway.Y + (def.FootDepth / 2f));
    }

    /// <summary>Returns where the foot of a prop goes to stand against a door to the street, inside its room.</summary>
    public static Vector2 AtGate(PropDef def, ZoneInfo room, GateInfo gate)
        => gate.Side == GateSide.North
            ? new Vector2(gate.Position, room.Floor.Position.Y + 6f + def.FootDepth)
            : new Vector2(gate.Position, room.Floor.End.Y - 4f);
}
