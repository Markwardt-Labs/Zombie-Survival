namespace Markwardt.ZombieSurvival;

/// <summary>What a building front shows about the dead inside.</summary>
public enum FacadeMark : byte
{
    /// <summary>Nothing: an empty building, one with hidden dead, the manor or a special place.</summary>
    None = 0,

    /// <summary>Claw scratches beside the door: a few of the dead are inside.</summary>
    Scratched,

    /// <summary>Heavy scratches and a cracked window: a horde is inside.</summary>
    Cracked,

    /// <summary>A chalk cross beside the door: the dead that lived here are all gone.</summary>
    Cleared,
}

/// <summary>Pure rules of the marks the world carries: which mark a building front shows, where it sits on the facade and how a route's risk is shown.</summary>
public static class WorldMarkRules
{
    /// <summary>Returns the mark a building front shows. Hidden dead stay hidden by design and a manor or special place never has dead to clear, so they show nothing; a cleared building shows the chalk cross whatever it held, and a front whose guardian still lives is clawed as deep as a horde's.</summary>
    public static FacadeMark FacadeMarkOf(Infestation infestation, bool cleared, bool manor, bool place, bool guarded = false)
    {
        if (manor || place)
        {
            return FacadeMark.None;
        }

        if (cleared)
        {
            return FacadeMark.Cleared;
        }

        if (guarded)
        {
            return FacadeMark.Cracked;
        }

        return infestation switch
        {
            Infestation.Few => FacadeMark.Scratched,
            Infestation.Horde => FacadeMark.Cracked,
            _ => FacadeMark.None,
        };
    }

    /// <summary>Returns the x in the facade texture where a mark of a width sits beside the door: on the side with room, preferring the wanted side.</summary>
    public static int BesideDoor(int doorLeft, int doorRight, int facadeWidth, int markWidth, bool preferRight, int gap = 3)
    {
        int right = doorRight + gap;
        int left = doorLeft - gap - markWidth;
        bool rightFits = right + markWidth <= facadeWidth - 2;
        bool leftFits = left >= 2;
        if (preferRight)
        {
            return rightFits ? right : leftFits ? left : Math.Clamp(right, 0, Math.Max(0, facadeWidth - markWidth));
        }

        return leftFits ? left : rightFits ? right : Math.Clamp(left, 0, Math.Max(0, facadeWidth - markWidth));
    }

    /// <summary>Returns where a mark hung beside the door goes so it leaves the house number readable: where it was, or just under the plate when it would cover it.</summary>
    public static Vector2 ClearOfPlate(Vector2 at, Vector2 size, Rect2I plate)
        => plate.HasArea() && new Rect2(at, size).Intersects(plate) ? new Vector2(at.X, plate.End.Y + 1) : at;

    /// <summary>Returns where a mark hung beside the door goes so it leaves sprayed words readable: on the side asked for, or on the other when only that one is clear of them.</summary>
    public static int ClearOfTags(int doorLeft, int doorRight, int facadeWidth, Vector2 size, float y, bool preferRight, IReadOnlyList<Rect2I> tags)
    {
        bool Covers(int x)
            => tags.Any(t => new Rect2(x, y, size.X, size.Y).Intersects(t));

        int first = BesideDoor(doorLeft, doorRight, facadeWidth, (int)size.X, preferRight);
        if (!Covers(first))
        {
            return first;
        }

        int second = BesideDoor(doorLeft, doorRight, facadeWidth, (int)size.X, !preferRight);
        return Covers(second) ? first : second;
    }

    /// <summary>Returns where a piece fits past what already stands beside a door: on the preferred side at its gap, else on the other side at that side's gap, or null when neither has room.</summary>
    public static int? Beyond(int doorLeft, int doorRight, int facadeWidth, int markWidth, bool preferRight, int preferredGap, int otherGap)
    {
        foreach ((bool right, int gap) in new[] { (preferRight, preferredGap), (!preferRight, otherGap) })
        {
            int at = right ? doorRight + gap : doorLeft - gap - markWidth;
            if (right ? at + markWidth <= facadeWidth - 1 : at >= 1)
            {
                return at;
            }
        }

        return null;
    }

    /// <summary>Returns the look of a route post lantern: green for low risk, amber for medium and red for high.</summary>
    public static int PostLook(RouteRating rating)
        => rating switch
        {
            RouteRating.Low => 0,
            RouteRating.Medium => 1,
            _ => 2,
        };
}
