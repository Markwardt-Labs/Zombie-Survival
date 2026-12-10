namespace Markwardt.ZombieSurvival;

/// <summary>The pure numbers and geometry of the indoor hazards: rotten floorboards and sagging ceilings.</summary>
public static class IndoorHazardRules
{
    /// <summary>Half the width of a stretch of rotten boards.</summary>
    public static readonly float FloorHalfWidth = 24f;

    /// <summary>Half the depth of a stretch of rotten boards.</summary>
    public static readonly float FloorHalfDepth = 9f;

    /// <summary>Half the width of the ground a sagging ceiling comes down on.</summary>
    public static readonly float CeilingHalfWidth = 30f;

    /// <summary>Half the depth of that ground.</summary>
    public static readonly float CeilingHalfDepth = 13f;

    /// <summary>The clear ground that must lie all round a hazard to either side, so it can always be walked around.</summary>
    public static readonly float ClearSide = 18f;

    /// <summary>The clear ground that must lie all round a hazard to the front and back.</summary>
    public static readonly float ClearDepth = 11f;

    /// <summary>The seconds someone may stay on cracked boards before they give way.</summary>
    public static readonly float CrackedSeconds = 0.55f;

    /// <summary>How far the creak of cracking boards carries.</summary>
    public static readonly float CreakRadius = 140f;

    /// <summary>How far the crash of boards giving way carries.</summary>
    public static readonly float CrashRadius = 420f;

    /// <summary>The damage of putting a leg through a floor.</summary>
    public static readonly float FloorDamage = 8f;

    /// <summary>The seconds a twisted ankle slows a player.</summary>
    public static readonly float SprainSeconds = 8f;

    /// <summary>The seconds a player stumbles for after walking into a hole that is already there.</summary>
    public static readonly float StumbleSeconds = 1.5f;

    /// <summary>The damage a zombie takes going through the boards.</summary>
    public static readonly float FloorZombieDamage = 12f;

    /// <summary>The seconds a zombie is held by the legs when the boards break under it.</summary>
    public static readonly float FloorHoldSeconds = 7f;

    /// <summary>The seconds a zombie is held by a hole that is already there.</summary>
    public static readonly float HoleHoldSeconds = 4f;

    /// <summary>The smallest noise that shakes a sagging ceiling loose.</summary>
    public static readonly float LoudNoise = 200f;

    /// <summary>The farthest from a ceiling a noise still shakes it.</summary>
    public static readonly float JarReach = 260f;

    /// <summary>The seconds between the first crack of a ceiling and its fall, time enough to step out from under.</summary>
    public static readonly float FallSeconds = 0.9f;

    /// <summary>The damage a falling ceiling does to a player.</summary>
    public static readonly float CeilingDamage = 16f;

    /// <summary>The damage a falling ceiling does to a zombie.</summary>
    public static readonly float CeilingZombieDamage = 45f;

    /// <summary>The seconds the plaster holds whoever it lands on.</summary>
    public static readonly float BuriedSeconds = 4f;

    /// <summary>How far the thud of a fallen ceiling carries.</summary>
    public static readonly float FallRadius = 340f;

    /// <summary>The distance at which a player has had a good look at a hazard, so its hint can be offered.</summary>
    public static readonly float SightRange = 130f;

    /// <summary>Returns half the size of the ground a kind of hazard covers.</summary>
    public static Vector2 Half(IndoorHazardKind kind)
        => kind == IndoorHazardKind.Floor ? new Vector2(FloorHalfWidth, FloorHalfDepth) : new Vector2(CeilingHalfWidth, CeilingHalfDepth);

    /// <summary>Returns the ground a hazard covers.</summary>
    public static Rect2 Box(IndoorHazardKind kind, Vector2 center)
    {
        Vector2 half = Half(kind);
        return new Rect2(center - half, half * 2f);
    }

    /// <summary>Returns whether a foot stands on a hazard, an ellipse inside its box, grown by a margin.</summary>
    public static bool Covers(IndoorHazard hazard, Vector2 point, float margin = 0f)
    {
        Vector2 half = Half(hazard.Kind);
        float dx = (point.X - hazard.Position.X) / (half.X + margin);
        float dy = (point.Y - hazard.Position.Y) / (half.Y + margin);
        return (dx * dx) + (dy * dy) <= 1f;
    }

    /// <summary>Returns whether a noise of some reach made at a point shakes a ceiling loose.</summary>
    public static bool Jars(Vector2 ceiling, Vector2 at, float noise)
        => noise >= LoudNoise && ceiling.DistanceTo(at) <= Math.Min(noise, JarReach);

    /// <summary>Returns whether a step breaks intact or cracked boards at once: running does, and someone creeping never does.</summary>
    public static bool Breaks(bool cracked, float dwell, bool crouched, bool running)
        => !crouched && (running || (cracked && dwell >= CrackedSeconds));
}
