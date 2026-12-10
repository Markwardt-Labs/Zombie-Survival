namespace Markwardt.ZombieSurvival;

/// <summary>The leaf of an open door in a doorway of a wall running front to back. It is swung a quarter turn out of the wall into one of the rooms, so it stands across the room at the depth of the door's back post and faces the viewer like any piece of furniture: a flat panel with a slight lean back at the free end. Because it has one depth it sorts as a whole, so people in the doorway or in front of it pass in front of it and people behind it are hidden by it. A broken door leaves a hanging fragment instead. Its origin is the foot of the back post.</summary>
public sealed partial class DoorLeaf : DoorwayPiece
{
    /// <summary>The width of the leaf along the room.</summary>
    public static readonly float Width = 34f;

    private static readonly float lean = 3f;

    private readonly int side;

    private readonly int seed;

    /// <summary>Creates a leaf that swings toward one side of the wall, minus one for the left and one for the right.</summary>
    public DoorLeaf(DoorState door, int side, int seed)
        : base(door)
    {
        this.side = side;
        this.seed = seed;
    }

    /// <inheritdoc/>
    public override Rect2? CoverArea
    {
        get
        {
            if (!Door.Open || Door.Broken)
            {
                return null;
            }

            float near = Position.X + (side * (DoorFace.Half + 2f));
            float far = near + (side * Width);
            float height = DoorFace.DoorHeight - 2f + lean;
            return new Rect2(MathF.Min(near, far), Position.Y - height, Width, height);
        }
    }

    public override void _Draw()
    {
        if (Door.Broken)
        {
            DrawFragment();
            return;
        }

        if (!Door.Open)
        {
            return;
        }

        float height = DoorFace.DoorHeight - 2f;
        float start = side * (DoorFace.Half + 2f);
        Vector2 hinge = new(start, 0f);
        Vector2 end = new(start + (side * Width), -lean);
        Vector2 up = new(0, -height);
        Vector2 shade = new(side * 5f, 4f);
        DrawColoredPolygon([hinge + new Vector2(0, 1), end + new Vector2(0, 1), end + shade, hinge + shade], new Color(0f, 0f, 0f, 0.3f));
        DrawColoredPolygon([hinge, end, end + up, hinge + up], Leaf);
        DrawPolyline([hinge, end, end + up, hinge + up, hinge], Outline, 1f);
        DrawPanel(hinge, end, 8f, 25f);
        DrawPanel(hinge, end, 31f, 47f);
        DrawLine(hinge + up, end + up, LeafLight, 2f);
        DrawLine(hinge, hinge + up, LeafDark, 2f);
        Vector2 knob = Vector2.Zero.Lerp(end - hinge, 0.86f) + hinge + new Vector2(0, -28f);
        DrawRect(new Rect2(knob.X - 2, knob.Y - 2, 4, 4), Outline);
        DrawRect(new Rect2(knob.X - 1, knob.Y - 1, 2, 2), Brass);
        DrawRect(new Rect2(hinge.X - 1, hinge.Y - 12, 3, 5), Outline);
        DrawRect(new Rect2(hinge.X - 1, hinge.Y - 44, 3, 5), Outline);
    }

    private void DrawPanel(Vector2 hinge, Vector2 end, float low, float high)
    {
        Vector2 a = hinge.Lerp(end, 0.14f);
        Vector2 b = hinge.Lerp(end, 0.86f);
        DrawColoredPolygon([a + new Vector2(0, -low), b + new Vector2(0, -low), b + new Vector2(0, -high), a + new Vector2(0, -high)], LeafDark);
        DrawLine(a + new Vector2(0, -high), b + new Vector2(0, -high), Outline, 1f);
    }

    private void DrawFragment()
    {
        float start = side * (DoorFace.Half + 2f);
        Vector2 hinge = new(start, 0f);
        Vector2 lean = new(side * 9f, 3f);
        DrawColoredPolygon([hinge, hinge + lean, hinge + lean + new Vector2(0, -24), hinge + new Vector2(0, -34)], LeafDark);
        DrawPolyline([hinge, hinge + lean, hinge + lean + new Vector2(0, -24), hinge + new Vector2(0, -34), hinge], Outline, 1f);
        int h = Hash(seed);
        for (int i = 0; i < 3; i++)
        {
            float x = side * (14f + (i * 9f) + (h % 5));
            float y = 6f + (i * 2f);
            DrawColoredPolygon([new Vector2(x, y), new Vector2(x + (side * 14f), y - 3f), new Vector2(x + (side * 14f), y), new Vector2(x, y + 3f)], i % 2 == 0 ? Leaf : LeafDark);
        }
    }
}
