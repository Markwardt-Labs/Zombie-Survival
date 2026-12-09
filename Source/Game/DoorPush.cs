namespace Markwardt.ZombieSurvival;

/// <summary>Where someone standing in a doorway goes when its door is shut on them. The door blocks the gap, so a person inside its footprint (grown by the width of a body, as for walking) is moved straight across the wall to the nearer face of the door, just clear of it.</summary>
public static class DoorPush
{
    /// <summary>How far past the body reach of the door the destination lies, so the feet are clear of it.</summary>
    public static readonly float Margin = 2f;

    /// <summary>How much smaller than the body reach of the door the area is that counts as inside it, so someone standing flush against a shut door is left where they are.</summary>
    public static readonly float Slack = 0.5f;

    /// <summary>How far past the first spot the search for a free one goes, in steps of <see cref="Step"/>.</summary>
    public static readonly float Reach = 48f;

    /// <summary>The distance between the spots tried on one side of the door.</summary>
    public static readonly float Step = 6f;

    /// <summary>Returns the ground a body may not stand on while the door is shut: its footprint widened by the body, as <see cref="ZoneInfo.BodyReach"/> does.</summary>
    public static Rect2 Area(Doorway doorway)
        => doorway.Block.GrowIndividual(ZoneInfo.BodyHalfWidth, ZoneInfo.BodyHalfDepth, ZoneInfo.BodyHalfWidth, ZoneInfo.BodyHalfDepth);

    /// <summary>Returns whether a foot is inside the ground the door blocks, so it must be moved when the door is shut.</summary>
    public static bool Inside(Doorway doorway, Vector2 foot)
        => Area(doorway).Grow(-Slack).HasPoint(foot);

    /// <summary>Returns which face of the wall a point is on across the wall: minus one for the left of a wall running front to back or the back of one running side to side, one for the other face, zero exactly in the middle.</summary>
    public static int SideOf(Doorway doorway, Vector2 point)
    {
        Rect2 area = Area(doorway);
        float offset = doorway.Horizontal ? point.Y - (area.Position.Y + (area.Size.Y / 2f)) : point.X - (area.Position.X + (area.Size.X / 2f));
        return Math.Abs(offset) < 0.01f ? 0 : Math.Sign(offset);
    }

    /// <summary>Returns where a foot inside the door goes: across the wall to the face it is nearer, along the gap unchanged. A foot exactly in the middle goes to <paramref name="tieSide"/>. When the spot is not free (<paramref name="free"/>), the same face is tried further out, then the other face, and when nothing is free the nearer face is used anyway.</summary>
    public static Vector2 Destination(Doorway doorway, Vector2 foot, Func<Vector2, bool> free, int tieSide = 1)
    {
        Rect2 area = Area(doorway);
        float low = doorway.Horizontal ? area.Position.Y : area.Position.X;
        float high = doorway.Horizontal ? area.End.Y : area.End.X;
        float along = doorway.Horizontal ? foot.Y : foot.X;
        float toLow = along - low;
        float toHigh = high - along;
        int nearer = Math.Abs(toLow - toHigh) < 0.01f ? (tieSide < 0 ? -1 : 1) : toLow < toHigh ? -1 : 1;
        for (float extra = 0f; extra <= Reach; extra += Step)
        {
            foreach (int side in new[] { nearer, -nearer })
            {
                Vector2 spot = At(doorway, foot, side < 0 ? low - Margin - extra : high + Margin + extra);
                if (free(spot))
                {
                    return spot;
                }
            }
        }

        return At(doorway, foot, nearer < 0 ? low - Margin : high + Margin);
    }

    private static Vector2 At(Doorway doorway, Vector2 foot, float across)
        => doorway.Horizontal ? new Vector2(foot.X, across) : new Vector2(across, foot.Y);
}
