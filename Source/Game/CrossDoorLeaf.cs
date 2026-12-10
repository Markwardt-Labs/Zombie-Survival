namespace Markwardt.ZombieSurvival;

/// <summary>The leaf of an open or broken door in a doorway of a low partition wall running side to side. It is swung back into the room behind the wall, so it is a separate piece that sorts a pixel behind the wall pieces and the lintel and is covered by the posts and the beam of the frame it stands behind. Its origin is the left end of the gap at the front edge of the wall.</summary>
public sealed partial class CrossDoorLeaf : DoorwayPiece
{
    private readonly float width;

    private readonly int swing;

    private readonly int seed;

    /// <summary>Creates a leaf for a gap of a width, hinged on the left for a swing of one and on the right for minus one; the seed shapes the splinters of a broken door.</summary>
    public CrossDoorLeaf(DoorState door, float width, int swing, int seed)
        : base(door)
    {
        this.width = width;
        this.swing = swing;
        this.seed = seed;
    }

    /// <summary>How far to the side the free edge of an open leaf stands from its hinge.</summary>
    public static readonly float OpenReach = 13f;

    /// <summary>How far back into the room the free edge of an open leaf stands.</summary>
    public static readonly float OpenDepth = 23f;

    /// <inheritdoc/>
    public override Rect2? CoverArea => Door.Open && !Door.Broken ? OpenArea(Position, width, swing) : null;

    /// <summary>Returns the area an open leaf hides, from the origin of the piece, its gap width and the side it is hinged on.</summary>
    public static Rect2 OpenArea(Vector2 origin, float width, int swing)
    {
        float hinge = swing > 0 ? 0f : width;
        float left = swing > 0 ? hinge : hinge - OpenReach;
        float height = OpenDepth + CrossDoor.DoorHeight - 2f;
        return new Rect2(origin.X + left, origin.Y - height, OpenReach, height);
    }

    public override void _Draw()
    {
        if (Door.Broken)
        {
            DrawBroken();
        }
        else if (Door.Open)
        {
            DrawOpen();
        }
    }

    private void DrawOpen()
    {
        float hinge = swing > 0 ? 0f : width;
        float toward = swing > 0 ? 1f : -1f;
        Vector2 foot = new(hinge, 0f);
        Vector2 end = new(hinge + (toward * OpenReach), -OpenDepth);
        Vector2 up = new(0, -CrossDoor.DoorHeight + 2f);
        DrawColoredPolygon([foot, end, end + new Vector2(toward * 4f, 3f), foot + new Vector2(toward * 4f, 3f)], new Color(0f, 0f, 0f, 0.28f));
        DrawColoredPolygon([foot, end, end + up, foot + up], Leaf);
        DrawPolyline([foot, end, end + up, foot + up, foot], Outline, 1f);
        DrawLine(foot + up, end + up, LeafLight, 2f);
        DrawLine(foot + (up * 0.55f), end + (up * 0.55f), LeafDark, 1f);
        DrawLine(foot + (up * 0.2f), end + (up * 0.2f), LeafDark, 1f);
        DrawRect(new Rect2(end.X - (toward * 2f) - 1, end.Y - 26, 3, 3), Brass);
    }

    private void DrawBroken()
    {
        float hinge = swing > 0 ? 0f : width;
        float toward = swing > 0 ? 1f : -1f;
        Vector2 foot = new(hinge, 0f);
        Vector2 lean = new(toward * 12f, -4f);
        DrawColoredPolygon([foot, foot + lean, foot + lean + new Vector2(0, -22), foot + new Vector2(0, -34)], LeafDark);
        DrawPolyline([foot, foot + lean, foot + lean + new Vector2(0, -22), foot + new Vector2(0, -34), foot], Outline, 1f);
        int h = Hash(seed);
        for (int i = 0; i < 4; i++)
        {
            float x = (width * 0.2f) + (i * width * 0.17f) + (h % 5);
            float y = -2f - ((i * 3) % 5);
            DrawColoredPolygon([new Vector2(x, y), new Vector2(x + 14, y - 3), new Vector2(x + 14, y), new Vector2(x, y + 3)], i % 2 == 0 ? Leaf : LeafDark);
        }

        DrawRect(new Rect2(width * 0.4f, -12, 3, 8), new Color(0.45f, 0.3f, 0.16f));
    }
}
