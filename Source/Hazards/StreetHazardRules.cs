namespace Markwardt.ZombieSurvival;

/// <summary>The pure numbers and geometry of the street hazards: cars with a live alarm, spilled fuel and broken glass.</summary>
public static class StreetHazardRules
{
    /// <summary>The seconds a car alarm wails before its battery dies.</summary>
    public static readonly float AlarmSeconds = 22f;

    /// <summary>The seconds between two calls of a wailing car.</summary>
    public static readonly float AlarmPulse = 2f;

    /// <summary>How far a wailing car calls the wandering dead, in pixels.</summary>
    public static readonly float AlarmRadius = 640f;

    /// <summary>The seconds spilled fuel burns once it is lit.</summary>
    public static readonly float BurnSeconds = 14f;

    /// <summary>The seconds between two bites of burning fuel.</summary>
    public static readonly float BurnTick = 0.6f;

    /// <summary>The damage burning fuel does to a player, or any other living person or dog, at each bite.</summary>
    public static readonly float BurnPlayerDamage = 6f;

    /// <summary>The damage burning fuel does to a zombie at each bite.</summary>
    public static readonly float BurnZombieDamage = 9f;

    /// <summary>How far the roar of fuel catching carries.</summary>
    public static readonly float IgniteRadius = 700f;

    /// <summary>The fuel left in the tipped can of a spill, in cans.</summary>
    public static readonly int CanFuel = 1;

    /// <summary>Half the depth of a puddle of fuel for each pixel of its half width.</summary>
    public static readonly float SpillSquash = 0.3f;

    /// <summary>How far a walker's step carries on broken glass.</summary>
    public static readonly float GlassRadius = 260f;

    /// <summary>How far a runner's step carries on broken glass.</summary>
    public static readonly float GlassRunRadius = 380f;

    /// <summary>The seconds between two crunches of one walker.</summary>
    public static readonly float GlassStep = 0.55f;

    /// <summary>Half the depth of a patch of glass.</summary>
    public static readonly float GlassHalfDepth = 9f;

    /// <summary>The distance at which a player has had a good look at a hazard, so its hint can be offered.</summary>
    public static readonly float SightRange = 170f;

    /// <summary>Returns the ground a parked car stands on.</summary>
    public static Rect2 CarBox(Vector2 foot, int footWidth, int footDepth)
        => new(foot.X - (footWidth / 2f), foot.Y - footDepth, footWidth, footDepth);

    /// <summary>Returns whether a swing from a spot reaches a car.</summary>
    public static bool SwingHits(Rect2 car, Vector2 from, bool facingRight, float reach)
    {
        float low = facingRight ? from.X : from.X - reach - 8f;
        float high = facingRight ? from.X + reach + 8f : from.X;
        return high >= car.Position.X && low <= car.End.X && from.Y >= car.Position.Y - 10f && from.Y <= car.End.Y + 12f;
    }

    /// <summary>Returns whether a step took a body head on into a car, from one of its ends or squarely from the road or the pavement. Running along beside a car never does.</summary>
    public static bool Bumps(Rect2 car, Vector2 from, Vector2 to)
    {
        Vector2 middle = car.GetCenter();
        float gapX = Math.Abs(to.X - middle.X) - (car.Size.X / 2f);
        float gapY = Math.Abs(to.Y - middle.Y) - (car.Size.Y / 2f);

        // A body is stopped some way short of the footprint, farther at the ends where the picture overhangs it.
        bool atEnd = gapY <= 3f && gapX <= 12f && Math.Abs(from.X - middle.X) - Math.Abs(to.X - middle.X) > 0.3f;
        bool atSide = gapX <= 0f && gapY <= 8f && Math.Abs(from.Y - middle.Y) - Math.Abs(to.Y - middle.Y) > 0.3f;
        return atEnd || atSide;
    }

    /// <summary>Returns how far ahead of a shooter a bullet meets a thing on the ground, or null when the shot misses it: it passes over a depth of lane to either side and stops at its range.</summary>
    public static float? ShotMeets(Vector2 from, bool facingRight, float range, Rect2 target)
    {
        float middle = target.Position.Y + (target.Size.Y / 2f);
        if (Math.Abs(middle - from.Y) > (target.Size.Y / 2f) + 10f)
        {
            return null;
        }

        float near = facingRight ? target.Position.X - from.X : from.X - target.End.X;
        float far = facingRight ? target.End.X - from.X : from.X - target.Position.X;
        return far < 0f || near > range ? null : Math.Max(0f, near);
    }

    /// <summary>Returns the ground a puddle of fuel covers, as the box around its ellipse.</summary>
    public static Rect2 SpillBox(Vector2 center, float radius)
        => new(center.X - radius, center.Y - (radius * SpillSquash), radius * 2f, radius * SpillSquash * 2f);

    /// <summary>Returns whether a foot stands in a puddle of fuel, grown by a margin.</summary>
    public static bool InSpill(Vector2 center, float radius, Vector2 point, float margin = 0f)
    {
        float dx = (point.X - center.X) / (radius + margin);
        float dy = (point.Y - center.Y) / ((radius * SpillSquash) + margin);
        return (dx * dx) + (dy * dy) <= 1f;
    }

    /// <summary>Returns the ways out of a puddle from a spot in it, the shortest first: past its far or near edge, or past either end, each a little clear of it.</summary>
    public static Vector2[] WaysOut(Vector2 center, float radius, Vector2 point, float clear)
    {
        float wide = radius + clear;
        float deep = (radius * SpillSquash) + clear;
        float dx = point.X - center.X;
        float dy = point.Y - center.Y;
        float halfDepth = deep * MathF.Sqrt(Math.Max(0f, 1f - (dx * dx / (wide * wide))));
        float halfWidth = wide * MathF.Sqrt(Math.Max(0f, 1f - (dy * dy / (deep * deep))));
        Vector2[] ways =
        [
            new(point.X, center.Y - halfDepth - 1f),
            new(point.X, center.Y + halfDepth + 1f),
            new(center.X - halfWidth - 1f, point.Y),
            new(center.X + halfWidth + 1f, point.Y),
        ];
        return [.. ways.OrderBy(w => w.DistanceSquaredTo(point))];
    }

    /// <summary>Returns whether a foot stands on a patch of glass.</summary>
    public static bool OnGlass(Vector2 center, float halfWidth, Vector2 point)
        => Math.Abs(point.X - center.X) <= halfWidth && Math.Abs(point.Y - center.Y) <= GlassHalfDepth;

    /// <summary>Returns how far a step on glass carries: nothing for a careful crouched step, farther at a run.</summary>
    public static float StepNoise(bool crouched, bool running)
        => crouched ? 0f : running ? GlassRunRadius : GlassRadius;

    /// <summary>Returns whether a weapon strikes a spark that lights fuel: guns do, bows and slings do not.</summary>
    public static bool Sparks(RangedSpec spec)
        => !spec.Silent;
}
