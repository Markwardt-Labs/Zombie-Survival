namespace Markwardt.ZombieSurvival;

/// <summary>Slides the figure of one who died clear of walls and furniture while it falls (<see cref="LyingRules"/>). The actor itself stays where it was.</summary>
public sealed class LyingBody
{
    private static readonly float speed = 90f;

    private float? goal;

    private float shift;

    /// <summary>Gets how far to the side of the actor the body is drawn.</summary>
    public float Shown => MathF.Round(shift);

    /// <summary>Moves the figure a step toward where it lies clear; at once for a body that was already down when it is first seen.</summary>
    public void Update(ActorSprite sprite, ZoneInfo zone, Vector2 feet, float dt, bool instant = false)
    {
        // The sheet may still be painting; the figure is asked again until it is there.
        if (goal == null && sprite.LyingSpan() is { } span)
        {
            goal = LyingRules.Shift(zone, feet, span.Left, span.Right);
        }

        if (goal is { } to)
        {
            shift = instant ? to : Mathf.MoveToward(shift, to, speed * dt);
            sprite.Position = new Vector2(Shown, 0f);
        }
    }
}
