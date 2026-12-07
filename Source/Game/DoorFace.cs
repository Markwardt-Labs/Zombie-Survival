namespace Markwardt.ZombieSurvival;

/// <summary>The door in a doorway of a wall running front to back, drawn face on over the wall column. A wall seen edge on hides its own gaps, so the door and its frame are painted on top of it: a shut leaf with panels and a handle, boards nailed across it in a grey X, a dark opening when it stands open and a splintered one when it is broken. Its origin is the foot of the door at the middle of the wall.</summary>
public sealed partial class DoorFace : DoorwayPiece
{
    /// <summary>The height of the door leaf above the floor.</summary>
    public static readonly float DoorHeight = 56f;

    /// <summary>Half the width of the door leaf.</summary>
    public static readonly float Half = 10f;

    /// <summary>How far in front of the back post of the gap the foot of the door stands.</summary>
    public static readonly float FootOffset = 8f;

    private static readonly Color frame = new(0.45f, 0.31f, 0.18f);

    private static readonly Color frameLight = new(0.65f, 0.48f, 0.28f);

    private readonly int seed;

    /// <summary>Creates a door face; the seed shapes the splinters of a broken door.</summary>
    public DoorFace(DoorState door, int seed)
        : base(door)
    {
        this.seed = seed;
        ZIndex = 1;
    }

    public override void _Draw()
    {
        float top = -DoorHeight;
        if (Door.Open || Door.Broken)
        {
            DrawRect(new Rect2(-Half, top, Half * 2f, DoorHeight), new Color(0.03f, 0.02f, 0.04f, 0.88f));
            DrawRect(new Rect2(-Half, -3, Half * 2f, 3), new Color(0.42f, 0.3f, 0.18f, 0.9f));
            DrawRect(new Rect2(-Half, top, 4, DoorHeight), new Color(0f, 0f, 0f, 0.5f));
            DrawRect(new Rect2(-Half, top, Half * 2f, 4), new Color(0f, 0f, 0f, 0.45f));
        }
        else
        {
            DrawLeaf(top);
        }

        DrawRect(new Rect2(-Half - 3, top - 5, (Half * 2f) + 6, 6), frame);
        DrawRect(new Rect2(-Half - 3, top - 5, (Half * 2f) + 6, 2), frameLight);
        DrawRect(new Rect2(-Half - 3, top, 3, DoorHeight), frame);
        DrawRect(new Rect2(Half, top, 3, DoorHeight), frame);
        DrawRect(new Rect2(-Half - 3, top, 1, DoorHeight), frameLight);
        DrawRect(new Rect2(-Half - 4, top - 6, 1, DoorHeight + 6), Outline);
        DrawRect(new Rect2(Half + 3, top - 6, 1, DoorHeight + 6), Outline);
        DrawRect(new Rect2(-Half - 4, top - 6, (Half * 2f) + 8, 1), Outline);
        if (Door.Broken)
        {
            DrawSplinters(top);
        }
        else if (!Door.Open)
        {
            DrawBoards(top);
        }
    }

    private void DrawLeaf(float top)
    {
        DrawRect(new Rect2(-Half, top, Half * 2f, DoorHeight), Leaf);
        DrawRect(new Rect2(-Half, top, Half * 2f, 2), LeafLight);
        DrawRect(new Rect2(-Half, top + 2, 2, DoorHeight - 2), new Color(0f, 0f, 0f, 0.22f));
        DrawRect(new Rect2(-Half, top + 2, Half * 2f, 2), new Color(0f, 0f, 0f, 0.22f));
        DrawRect(new Rect2(-Half, -6, Half * 2f, 6), LeafDark);
        DrawRect(new Rect2(-Half + 3, top + 5, (Half * 2f) - 6, 17), LeafDark);
        DrawRect(new Rect2(-Half + 3, top + 5, (Half * 2f) - 6, 1), Outline);
        DrawRect(new Rect2(-Half + 3, top + 27, (Half * 2f) - 6, 15), LeafDark);
        DrawRect(new Rect2(-Half + 3, top + 27, (Half * 2f) - 6, 1), Outline);
        DrawRect(new Rect2(Half - 6, top + 25, 4, 4), Outline);
        DrawRect(new Rect2(Half - 5, top + 26, 2, 2), Brass);
    }

    private void DrawBoards(float top)
    {
        float reach = Half + 5f;
        float low = -9f;
        float high = top + 9f;
        if (Door.Barricade >= 1)
        {
            Brace(new Vector2(-reach, low), new Vector2(reach, high));
        }

        if (Door.Barricade >= 2)
        {
            Brace(new Vector2(-reach, high), new Vector2(reach, low));
        }

        if (Door.Barricade >= 3)
        {
            Brace(new Vector2(-reach - 1f, top + (DoorHeight / 2f)), new Vector2(reach + 1f, top + (DoorHeight / 2f)));
        }
    }

    private void Brace(Vector2 from, Vector2 to)
    {
        DrawLine(from, to, BoardDark, 8f);
        DrawLine(from, to, Board, 6f);
        DrawLine(from + new Vector2(0, -2), to + new Vector2(0, -2), BoardLight, 1f);
        DrawRect(new Rect2(from.X + 1, from.Y - 1, 2, 2), Nail);
        DrawRect(new Rect2(to.X - 3, to.Y - 1, 2, 2), Nail);
    }

    private void DrawSplinters(float top)
    {
        int h = Hash(seed);
        for (int i = 0; i < 4; i++)
        {
            float length = 9f + ((h >> (i * 2)) % 12);
            DrawColoredPolygon([new Vector2(-Half, top + (i * 3)), new Vector2(-Half + 4f, top + (i * 3) + length), new Vector2(-Half + 6f, top + (i * 3))], i % 2 == 0 ? Leaf : LeafDark);
            DrawColoredPolygon([new Vector2(Half, top + 6 + (i * 4)), new Vector2(Half - 5f, top + 6 + (i * 4) + length), new Vector2(Half - 7f, top + 6 + (i * 4))], i % 2 == 0 ? LeafDark : Leaf);
        }

        DrawColoredPolygon([new Vector2(-Half, -2), new Vector2(Half, -6), new Vector2(Half, -2), new Vector2(-Half, 1)], Leaf);
    }
}
