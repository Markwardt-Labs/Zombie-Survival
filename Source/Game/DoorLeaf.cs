namespace Markwardt.ZombieSurvival;

/// <summary>The leaf of an open door in a doorway of a wall running front to back, swung out from the back post into one of the rooms so it sticks out of the wall. A broken door leaves a hanging fragment instead.</summary>
public sealed partial class DoorLeaf : DoorwayPiece
{
    private static readonly float reach = 38f;

    private static readonly float depth = 18f;

    private readonly int side;

    private readonly int seed;

    /// <summary>Creates a leaf that swings toward one side of the wall, minus one for the left and one for the right.</summary>
    public DoorLeaf(DoorState door, int side, int seed)
        : base(door)
    {
        this.side = side;
        this.seed = seed;
    }

    /// <summary>How far in front of its sorting position the leaf is drawn, so people walking out of the doorway pass in front of it.</summary>
    public static readonly float Drop = 42f;

    public override void _Draw()
    {
        DrawSetTransform(new Vector2(0, Drop));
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
        Vector2 hinge = new(side * 9f, -depth);
        Vector2 end = new(side * (9f + reach), 0f);
        DrawColoredPolygon([hinge + new Vector2(0, 1), end + new Vector2(0, 1), end + new Vector2(side * 7f, 5f), hinge + new Vector2(side * 7f, 5f)], new Color(0f, 0f, 0f, 0.3f));
        Vector2 up = new(0, -height);
        DrawColoredPolygon([hinge, end, end + up, hinge + up], Leaf);
        DrawPolyline([hinge, end, end + up, hinge + up, hinge], Outline, 1f);
        Vector2 inset = new(side * 5f, 0f);
        Vector2 insetEnd = new(side * -5f, 0f);
        DrawColoredPolygon(Panel(hinge + inset, end + insetEnd, 8f, 24f), LeafDark);
        DrawColoredPolygon(Panel(hinge + inset, end + insetEnd, 33f, 50f), LeafDark);
        DrawLine(hinge + up, end + up, LeafLight, 2f);
        Vector2 knob = end + new Vector2(side * -5f, -30f);
        DrawRect(new Rect2(knob.X - 1, knob.Y - 1, 4, 4), Outline);
        DrawRect(new Rect2(knob.X, knob.Y, 2, 2), Brass);
        DrawRect(new Rect2(hinge.X - 1, hinge.Y - 14, 3, 5), Outline);
        DrawRect(new Rect2(hinge.X - 1, hinge.Y - 46, 3, 5), Outline);
    }

    private static Vector2[] Panel(Vector2 from, Vector2 to, float low, float high)
    {
        Vector2 a = from + new Vector2(0, -low);
        Vector2 b = to + new Vector2(0, -low);
        return [a, b, b + new Vector2(0, low - high), a + new Vector2(0, low - high)];
    }

    private void DrawFragment()
    {
        Vector2 hinge = new(side * 9f, -depth);
        Vector2 lean = new(side * 12f, 8f);
        DrawColoredPolygon([hinge, hinge + lean, hinge + lean + new Vector2(0, -26), hinge + new Vector2(0, -34)], LeafDark);
        DrawPolyline([hinge, hinge + lean, hinge + lean + new Vector2(0, -26), hinge + new Vector2(0, -34), hinge], Outline, 1f);
        int h = Hash(seed);
        for (int i = 0; i < 3; i++)
        {
            float x = side * (14f + (i * 9f) + (h % 5));
            float y = -4f + (i * 2f);
            DrawColoredPolygon([new Vector2(x, y), new Vector2(x + (side * 14f), y - 3f), new Vector2(x + (side * 14f), y), new Vector2(x, y + 3f)], i % 2 == 0 ? Leaf : LeafDark);
        }
    }
}
