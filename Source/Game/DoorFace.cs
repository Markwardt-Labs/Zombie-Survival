namespace Markwardt.ZombieSurvival;

/// <summary>The door in a doorway of a wall running front to back. That wall is seen edge on, so its door is too: a narrow slab of wood standing exactly over the footprint of the gap, from the back post to the front post and one door height up, with a frame post on both sides. A wall seen edge on hides its own gaps, so the slab is painted over the wall column (one layer above the entities) and what stands in the doorway is lifted above it. Shut it is warm wood with panel joints and a brass knob at the free end, with grey boards nailed across it when barricaded; open the same footprint is a dark recess, so the opening lines up with the door that fills it; broken it is a ragged stump. Its origin is the foot of the front end of the gap at the middle of the wall.</summary>
public sealed partial class DoorFace : DoorwayPiece
{
    /// <summary>The height of the door leaf above the floor.</summary>
    public static readonly float DoorHeight = 56f;

    /// <summary>Half the width of the door slab with its frame posts, across the wall.</summary>
    public static readonly float Half = 7f;

    /// <summary>How far in front of the back post of the gap the foot of an open leaf stands.</summary>
    public static readonly float FootOffset = 4f;

    private static readonly Color frame = new(0.45f, 0.31f, 0.18f);

    private static readonly Color frameLight = new(0.65f, 0.48f, 0.28f);

    private readonly float depth;

    private readonly int seed;

    /// <summary>Creates a door face over a gap of a depth along the wall; the seed shapes the splinters of a broken door.</summary>
    public DoorFace(DoorState door, float depth, int seed)
        : base(door)
    {
        this.depth = depth;
        this.seed = seed;
        ZIndex = 1;
    }

    public override void _Draw()
    {
        float top = -(DoorHeight + depth);
        float length = DoorHeight + depth;
        float slab = Half - 3f;
        if (Door.Broken)
        {
            DrawStump(top, length, slab);
        }
        else if (Door.Open)
        {
            DrawRect(new Rect2(-slab, top, slab * 2f, length), new Color(0.03f, 0.02f, 0.04f, 0.9f));
            DrawRect(new Rect2(-slab, top, 2, length), new Color(0f, 0f, 0f, 0.5f));
            DrawRect(new Rect2(-slab, -3, slab * 2f, 3), new Color(0.42f, 0.3f, 0.18f, 0.9f));
        }
        else
        {
            DrawSlab(top, length, slab);
        }

        DrawFrame(top, length, slab);
        if (!Door.Open && !Door.Broken)
        {
            DrawBoards(top, length);
        }
    }

    private void DrawSlab(float top, float length, float slab)
    {
        DrawRect(new Rect2(-slab, top, slab * 2f, length), Leaf);
        DrawRect(new Rect2(-slab, top, 1, length), LeafLight);
        DrawRect(new Rect2(slab - 2f, top, 2, length), LeafDark);
        DrawRect(new Rect2(-slab, top, slab * 2f, 2), LeafLight);
        for (float y = top + 14f; y < -8f; y += 14f)
        {
            DrawRect(new Rect2(-slab, y, slab * 2f, 1), LeafDark);
        }

        DrawRect(new Rect2(-slab, -4, slab * 2f, 4), LeafDark);
        DrawRect(new Rect2(slab - 1f, -DoorHeight / 2f, 3, 4), Outline);
        DrawRect(new Rect2(slab, (-DoorHeight / 2f) + 1f, 2, 2), Brass);
    }

    private void DrawFrame(float top, float length, float slab)
    {
        DrawRect(new Rect2(-WallSlice.JambHalf, top - 5f, WallSlice.JambHalf * 2f, 6), frame);
        DrawRect(new Rect2(-WallSlice.JambHalf, top - 5f, WallSlice.JambHalf * 2f, 2), frameLight);
        DrawRect(new Rect2(-Half, top, Half - slab, length), frame);
        DrawRect(new Rect2(slab, top, Half - slab, length), frame);
        DrawRect(new Rect2(-Half, top, 1, length), frameLight);
        DrawRect(new Rect2(-Half - 2f, top - 6f, 1, length + 6f), Outline);
        DrawRect(new Rect2(Half + 1f, top - 6f, 1, length + 6f), Outline);
        DrawRect(new Rect2(-Half - 2f, top - 6f, (Half * 2f) + 4f, 1), Outline);
    }

    private void DrawBoards(float top, float length)
    {
        float reach = Half + 3f;
        float[] places = [0.2f, 0.5f, 0.8f];
        for (int i = 0; i < Math.Min(3, Door.Barricade); i++)
        {
            float y = top + (length * places[i]);
            int lean = i % 2 == 0 ? -1 : 1;
            Vector2 from = new(-reach, y + (4f * lean));
            Vector2 to = new(reach, y - (4f * lean));
            DrawLine(from, to, BoardDark, 7f);
            DrawLine(from, to, Board, 5f);
            DrawLine(from + new Vector2(0, -2), to + new Vector2(0, -2), BoardLight, 1f);
            DrawRect(new Rect2(from.X + 1, from.Y - 1, 2, 2), Nail);
            DrawRect(new Rect2(to.X - 3, to.Y - 1, 2, 2), Nail);
        }
    }

    private void DrawStump(float top, float length, float slab)
    {
        DrawRect(new Rect2(-slab, top + (length * 0.55f), slab * 2f, length * 0.45f), new Color(0.03f, 0.02f, 0.04f, 0.9f));
        int h = Hash(seed);
        for (int i = 0; i < 5; i++)
        {
            float y = top + (length * (0.1f + (i * 0.17f)));
            float reach = 4f + ((h >> (i * 2)) % 6);
            float side = i % 2 == 0 ? -1f : 1f;
            DrawColoredPolygon([new Vector2(side * slab, y), new Vector2((side * slab) - (side * reach), y + 8f), new Vector2(side * slab, y + 10f)], i % 2 == 0 ? Leaf : LeafDark);
        }

        DrawColoredPolygon([new Vector2(-slab, -3), new Vector2(slab, -7), new Vector2(slab, -2), new Vector2(-slab, 1)], Leaf);
    }
}
