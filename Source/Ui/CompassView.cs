namespace Markwardt.ZombieSurvival;

/// <summary>A round compass whose needle points toward the tracked source. It shows a direction only, never a distance.</summary>
public sealed partial class CompassView : Control
{
    private static readonly Color needleColor = new(0.95f, 0.76f, 0.43f);

    private float? angle;

    public CompassView()
    {
        CustomMinimumSize = new Vector2(40, 40);
        Size = new Vector2(40, 40);
        MouseFilter = MouseFilterEnum.Ignore;
        Visible = false;
    }

    /// <summary>Gets the angle of the needle in radians on the city plane, or null while nothing is tracked.</summary>
    public float? Angle => angle;

    /// <summary>Points the needle, or hides the compass with null.</summary>
    public void Point(float? radians)
    {
        angle = radians;
        Visible = radians != null;
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (angle is not { } theta)
        {
            return;
        }

        Vector2 center = Size / 2f;
        DrawCircle(center, 19f, new Color(0.06f, 0.05f, 0.07f, 0.85f));
        DrawArc(center, 19f, 0f, Mathf.Tau, 28, UiKit.Border, 2f);
        Vector2 dir = Vector2.FromAngle(theta);
        Vector2 side = dir.Orthogonal();
        Vector2 tip = center + (dir * 14f);
        DrawColoredPolygon([tip, center + (side * 4f) - (dir * 4f), center - (dir * 7f), center - (side * 4f) - (dir * 4f)], needleColor);
        DrawCircle(center, 2f, new Color(0.1f, 0.08f, 0.06f));
    }
}
