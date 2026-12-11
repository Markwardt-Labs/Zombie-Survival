namespace Markwardt.ZombieSurvival;

/// <summary>A round compass whose needle points toward the tracked source. It shows a direction only, never a distance.</summary>
public sealed partial class CompassView : Control
{
    private static readonly Color needleColor = new(0.95f, 0.76f, 0.43f);

    private float? angle;

    private LocationKind? kind;

    private bool errand;

    private static readonly Color errandColor = new(0.87f, 0.83f, 0.72f);

    public CompassView()
    {
        CustomMinimumSize = new Vector2(40, 40);
        Size = new Vector2(40, 40);
        MouseFilter = MouseFilterEnum.Ignore;
        Visible = false;
    }

    /// <summary>Gets the angle of the needle in radians on the city plane, or null while nothing is tracked.</summary>
    public float? Angle => angle;

    /// <summary>Gets the kind of the tracked location, or null when the kind is not known.</summary>
    public LocationKind? Kind => kind;

    /// <summary>Returns the color of the needle for a kind of location, so the compass says what it points at without a name: amber for a source, blue for a specialist, green for a place, pink for a survivor, gold for the base, teal for an outpost and grey for a station.</summary>
    public static Color NeedleOf(LocationKind? kind)
        => kind switch
        {
            LocationKind.Source => new Color(0.95f, 0.76f, 0.43f),
            LocationKind.Specialist => new Color(0.5f, 0.7f, 1f),
            LocationKind.Place => new Color(0.55f, 0.9f, 0.55f),
            LocationKind.Survivor => new Color(1f, 0.6f, 0.7f),
            LocationKind.Base => new Color(1f, 0.88f, 0.4f),
            LocationKind.Outpost => new Color(0.45f, 0.85f, 0.8f),
            LocationKind.Node => new Color(0.72f, 0.74f, 0.78f),
            _ => needleColor,
        };

    /// <summary>Gets whether the needle points at a spot of a tracked errand.</summary>
    public bool Errand => errand;

    /// <summary>Points the needle with the kind of the tracked location or at an errand, or hides the compass with null.</summary>
    public void Point(float? radians, LocationKind? trackedKind = null, bool atErrand = false)
    {
        angle = radians;
        errand = radians != null && atErrand;
        kind = radians == null ? null : trackedKind;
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
        Color needle = errand ? errandColor : NeedleOf(kind);
        DrawColoredPolygon([tip, center + (side * 4f) - (dir * 4f), center - (dir * 7f), center - (side * 4f) - (dir * 4f)], needle);
        DrawCircle(center, 2f, new Color(0.1f, 0.08f, 0.06f));
        DrawGlyph(kind, new Vector2(center.X - 2f, 33f), needle);
    }

    // A five pixel sign of the kind under the dial: a diamond for a source, a plus for a specialist, a house for a place, a person for a survivor, a flag for the base, a square for an outpost, a dot for a station.
    private void DrawGlyph(LocationKind? glyph, Vector2 at, Color color)
    {
        // A nailed up paper for an errand, which is no kind of location.
        string[] rows = errand ? ["#####", "#.#.#", "#####", "..#..", "..#.."] : glyph switch
        {
            LocationKind.Source => ["..#..", ".###.", "#####", ".###.", "..#.."],
            LocationKind.Specialist => ["..#..", "..#..", "#####", "..#..", "..#.."],
            LocationKind.Place => ["..#..", ".###.", "#####", "#.#.#", "#####"],
            LocationKind.Survivor => [".###.", ".###.", "..#..", ".###.", ".#.#."],
            LocationKind.Base => ["####.", "####.", "#....", "#....", "#...."],
            LocationKind.Outpost => ["#####", "#...#", "#...#", "#...#", "#####"],
            LocationKind.Node => [".....", ".###.", ".###.", ".###.", "....."],
            _ => [],
        };
        for (int y = 0; y < rows.Length; y++)
        {
            for (int x = 0; x < rows[y].Length; x++)
            {
                if (rows[y][x] == '#')
                {
                    DrawRect(new Rect2(at + new Vector2(x, y), Vector2.One), color);
                }
            }
        }
    }
}
