namespace Markwardt.ZombieSurvival;

/// <summary>Where the camera wants to be: it follows the player on an axis wherever the zone is larger than the view, never shows anything outside the zone, and centres a zone that is smaller than the view.</summary>
public static class CameraRules
{
    /// <summary>The size of the game view in pixels.</summary>
    public static readonly Vector2 ViewSize = new(640f, 360f);

    /// <summary>The widest view taken from another machine, past which a number is not believed.</summary>
    public static readonly float WidestView = 2560f;

    /// <summary>Returns the width of the world a window shows for the width of its viewport: never less than the standard view.</summary>
    public static float WidthShown(float viewport)
        => Math.Clamp(viewport, ViewSize.X, WidestView);

    /// <summary>How far above the player the camera looks in a room, so the player stands a little below the middle of the screen.</summary>
    public static readonly float RoomLift = 30f;

    /// <summary>How far above the player the camera looks in the manor yard.</summary>
    public static readonly float YardLift = 26f;

    /// <summary>Returns the camera centre on one axis: the middle of a zone no larger than the view, otherwise the player's position kept at least half a view from both edges.</summary>
    public static float Axis(float zoneSize, float player, float viewSize)
        => zoneSize <= viewSize ? zoneSize / 2f : Math.Clamp(player, viewSize / 2f, zoneSize - (viewSize / 2f));

    /// <summary>Returns the camera centre for a player in a zone, following on both axes. The lift moves the centre above the player before the edges are applied.</summary>
    public static Vector2 Target(float zoneWidth, float zoneHeight, Vector2 player, Vector2 viewSize, float lift = 0f)
        => new(Axis(zoneWidth, player.X, viewSize.X), Axis(zoneHeight, player.Y - lift, viewSize.Y));

    /// <summary>Returns the shake offset limited so the view never moves past the edge of the zone: an axis with no slack (a zone no larger than the view) does not shake, and one near an edge only shakes inward.</summary>
    public static Vector2 ClampShake(Vector2 center, Vector2 shake, Vector2 zone, Vector2 viewSize)
        => new(ClampShakeAxis(center.X, shake.X, zone.X, viewSize.X), ClampShakeAxis(center.Y, shake.Y, zone.Y, viewSize.Y));

    private static float ClampShakeAxis(float center, float shake, float zoneSize, float viewSize)
        => zoneSize <= viewSize ? 0f : Math.Clamp(center + shake, viewSize / 2f, zoneSize - (viewSize / 2f)) - center;

    /// <summary>Returns the top left corner of the picture in zone coordinates for a camera at a position with a shake offset, which the weather is drawn relative to so it stays in the world and moves with the view, shake included.</summary>
    public static Vector2 TopLeft(Vector2 position, Vector2 offset)
        => position + offset - (ViewSize / 2f);

    /// <summary>Returns the next camera centre: it jumps to a target farther than 400 pixels away and otherwise eases toward it, settling on it once it is within a quarter pixel. The centre is kept as a float and only the shown position is rounded, so a slow follow never stalls a few pixels short of its target.</summary>
    public static Vector2 Step(Vector2 current, Vector2 target, float dt)
    {
        float distance = current.DistanceTo(target);
        if (distance > 400f || distance < 0.25f)
        {
            return target;
        }

        return current.Lerp(target, Math.Min(1f, dt * 9f));
    }
}
