namespace Markwardt.ZombieSurvival;

/// <summary>Slides the figure of one who died clear of walls, furniture and other bodies while it falls (<see cref="LyingRules"/>). The actor itself stays where it was.</summary>
public sealed class LyingBody
{
    private static readonly float speed = 90f;

    private Vector2? goal;

    private Vector2 shift;

    /// <summary>Gets how far from the actor the body is drawn.</summary>
    public Vector2 Shown => shift.Round();

    /// <summary>Gets the ground the body covers, or null until it is known where it lies.</summary>
    public Rect2? Spot { get; private set; }

    /// <summary>Moves the figure a step toward where it lies clear; at once for a body that was already down when it is first seen. The others are the ground covered by the bodies already down in the zone.</summary>
    public void Update(ActorSprite sprite, ZoneInfo zone, Vector2 feet, float dt, bool instant = false, Func<IReadOnlyList<Rect2>>? others = null)
    {
        // The sheet may still be painting; the figure is asked again until it is there.
        if (goal == null && sprite.LyingSpan() is { } span)
        {
            goal = LyingRules.Spread(zone, feet, span.Left, span.Right, others?.Invoke() ?? []);
            Spot = LyingRules.Resting(feet + goal.Value, span.Left, span.Right);
        }

        if (goal is { } to)
        {
            shift = instant ? to : shift.MoveToward(to, speed * dt);
            sprite.Position = Shown;
        }
    }
}
