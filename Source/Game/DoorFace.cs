namespace Markwardt.ZombieSurvival;

/// <summary>The door in a doorway of a wall running front to back. That wall is seen edge on, so its door is too: a narrow slab standing exactly over the footprint of the gap, from the back post to the front post and one door height up. The lower part (the footprint, where feet go) is a pale worn threshold plate, the part above it a dark jamb and lintel block, so the walkable floor and the part above head height read as two shapes. A wall seen edge on hides its own gaps, so the slab is painted over the wall column (one layer above the entities) and what stands in the doorway is lifted above it. Shut, a warm wooden leaf stands on the plate under the block, with grey boards nailed across it when barricaded; open, the bare plate is the opening; broken, ragged splinters stand on the plate. Its origin is the foot of the front end of the gap at the middle of the wall.</summary>
public sealed partial class DoorFace : DoorwayPiece
{
    /// <summary>The height of the door leaf above the floor.</summary>
    public static readonly float DoorHeight = 56f;

    /// <summary>Half the width of the door slab with its frame posts, across the wall.</summary>
    public static readonly float Half = 7f;

    /// <summary>How far in front of the back post of the gap the foot of an open leaf stands.</summary>
    public static readonly float FootOffset = 4f;

    /// <summary>The worn wood of the threshold plate lying on the floor in the footprint of the gap.</summary>
    public static readonly Color Sill = new(0.58f, 0.45f, 0.3f);

    /// <summary>The dark wood of the jamb and lintel block above the footprint, much darker than <see cref="Sill"/> so the walkable floor and the part above head height never read as one shape.</summary>
    public static readonly Color Header = new(0.33f, 0.22f, 0.13f);

    private static readonly Color frame = new(0.45f, 0.31f, 0.18f);

    private static readonly Color frameLight = new(0.65f, 0.48f, 0.28f);

    private static readonly Color sillDark = new(0.4f, 0.3f, 0.2f);

    private static readonly Color sillWorn = new(0.72f, 0.6f, 0.42f);

    private static readonly Color headerDeep = new(0.26f, 0.17f, 0.1f);

    private static readonly Color shadow = new(0f, 0f, 0f, 0.4f);

    private static readonly Color recess = new(0.03f, 0.02f, 0.04f, 0.9f);

    private readonly float depth;

    private readonly int seed;

    /// <summary>Creates a door face over a gap of a depth along the wall; the seed shapes the splinters of a broken door.</summary>
    public DoorFace(DoorState door, float depth, int seed)
        : base(door)
    {
        this.depth = depth;
        this.seed = seed;
        ZIndex = 1;
        Rect2 leaf = new(3f - Half, 3f - depth, (Half - 3f) * 2f, depth - 6f);
        AddChild(new BarricadeArms(door, count => BarricadeArmRules.SideBoards(depth, count), true, seed, false, leaf));
    }

    /// <summary>Gets the rows, from the top row to the bottom row relative to the origin, of the floor footprint of a gap of a depth: the part of the slab where feet go, painted as a threshold plate.</summary>
    public static (float Top, float Bottom) FootprintRows(float depth)
        => (-depth, 0f);

    /// <summary>Gets the rows of the part of the slab above the footprint, one door height tall: the back jamb and lintel block that nobody can walk through.</summary>
    public static (float Top, float Bottom) HeaderRows(float depth)
        => (-(depth + DoorHeight), -depth);

    public override void _Draw()
    {
        (float footTop, float footBottom) = FootprintRows(depth);
        float slab = Half - 3f;
        DrawHeader();
        DrawSill(footTop, footBottom);
        if (Door.Broken)
        {
            DrawStump(footTop, slab);
        }
        else if (Door.Open)
        {
            DrawRect(new Rect2(-slab, footTop, 2, depth), new Color(0f, 0f, 0f, 0.35f));
        }
        else
        {
            DrawLeaf(footTop, slab);
            DrawBoards(footTop);
        }

        DrawEdges(footTop);
    }

    private void DrawHeader()
    {
        (float top, float bottom) = HeaderRows(depth);
        float height = bottom - top;
        DrawRect(new Rect2(-Half, top, Half * 2f, height), Header);
        DrawRect(new Rect2(-Half + 2f, top + 5f, (Half * 2f) - 4f, height - 15f), headerDeep);
        DrawRect(new Rect2(-Half + 2f, top + 5f, (Half * 2f) - 4f, 1), Outline);
        DrawRect(new Rect2(-Half, top, 1, height), frameLight);
        DrawRect(new Rect2(Half - 2f, top, 2, height), headerDeep);

        // The block darkens toward its top, where the wall turns away.
        DrawRect(new Rect2(-Half, top, Half * 2f, 18), new Color(0f, 0f, 0f, 0.16f));
        DrawRect(new Rect2(-Half, top, Half * 2f, 8), new Color(0f, 0f, 0f, 0.12f));

        // A plinth block stands on the floor edge where the back jamb meets the threshold.
        DrawRect(new Rect2(-Half, bottom - 6f, Half * 2f, 6), frame);
        DrawRect(new Rect2(-Half, bottom - 6f, Half * 2f, 1), frameLight);
        DrawRect(new Rect2(-Half - 1f, bottom - 1f, (Half * 2f) + 2f, 1), Outline);
    }

    private void DrawSill(float footTop, float footBottom)
    {
        float length = footBottom - footTop;
        DrawRect(new Rect2(-Half, footTop, Half * 2f, length), Sill);
        foreach (float x in new[] { -4f, -1f, 2f, 5f })
        {
            DrawRect(new Rect2(x, footTop + 1f, 1, length - 2f), sillDark);
        }

        // Feet have worn the middle of the plate pale, more so toward the ends.
        DrawRect(new Rect2(-2, footTop + 2f, 4, length - 4f), new Color(sillWorn, 0.55f));
        DrawRect(new Rect2(-1, footTop + 4f, 2, length - 8f), sillWorn);
        DrawRect(new Rect2(-Half, footTop, 1, length), sillDark);
        DrawRect(new Rect2(Half - 1f, footTop, 1, length), sillDark);
        DrawRect(new Rect2(-Half, footBottom - 2f, Half * 2f, 2), sillDark);
        DrawRect(new Rect2(-Half, footBottom - 3f, Half * 2f, 1), frameLight);
        DrawRect(new Rect2(-Half, footTop, Half * 2f, 3), shadow);
    }

    private void DrawLeaf(float footTop, float slab)
    {
        float top = footTop + 3f;
        float length = depth - 6f;
        DrawRect(new Rect2(-slab - 1f, top - 1f, (slab * 2f) + 2f, length + 2f), Outline);
        DrawRect(new Rect2(-slab, top, slab * 2f, length), Leaf);
        DrawRect(new Rect2(-slab, top, 1, length), LeafLight);
        DrawRect(new Rect2(slab - 2f, top, 2, length), LeafDark);
        DrawRect(new Rect2(-slab, top, slab * 2f, 2), LeafLight);
        DrawRect(new Rect2(-slab, top + length - 3f, slab * 2f, 3), LeafDark);
        float panel = (length - 18f) / 2f;
        for (int i = 0; i < 2; i++)
        {
            float y = top + 6f + (i * (panel + 6f));
            DrawRect(new Rect2(-2, y, 4, panel), LeafDark);
            DrawRect(new Rect2(-2, y, 4, 1), Outline);
        }

        float knob = footTop + depth - 14f;
        DrawRect(new Rect2(slab - 1f, knob, 3, 4), Outline);
        DrawRect(new Rect2(slab, knob + 1f, 2, 2), Brass);
    }

    private void DrawEdges(float footTop)
    {
        float top = HeaderRows(depth).Top;
        float length = -top;
        DrawRect(new Rect2(-WallSlice.JambHalf, top - 5f, WallSlice.JambHalf * 2f, 6), frame);
        DrawRect(new Rect2(-WallSlice.JambHalf, top - 5f, WallSlice.JambHalf * 2f, 2), frameLight);
        DrawRect(new Rect2(-Half - 2f, top - 6f, 1, length + 6f), Outline);
        DrawRect(new Rect2(Half + 1f, top - 6f, 1, length + 6f), Outline);
        DrawRect(new Rect2(-Half - 2f, top - 6f, (Half * 2f) + 4f, 1), Outline);

        // The line between the jamb block and the threshold is the back edge of the walkable footprint.
        DrawRect(new Rect2(-Half - 1f, footTop - 1f, (Half * 2f) + 2f, 1), Outline);
    }

    private void DrawBoards(float footTop)
    {
        float reach = Half + 3f;
        float[] places = [0.2f, 0.5f, 0.8f];
        for (int i = 0; i < Math.Min(3, Door.Barricade); i++)
        {
            float y = footTop + (depth * places[i]);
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

    private void DrawStump(float footTop, float slab)
    {
        DrawRect(new Rect2(-slab, footTop + (depth * 0.4f), slab * 2f, depth * 0.5f), recess);
        int h = Hash(seed);
        for (int i = 0; i < 4; i++)
        {
            float y = footTop + 2f + (depth * (0.04f + (i * 0.22f)));
            float reach = 4f + ((h >> (i * 2)) % 6);
            float side = i % 2 == 0 ? -1f : 1f;
            DrawColoredPolygon([new Vector2(side * slab, y), new Vector2((side * slab) - (side * reach), y + 8f), new Vector2(side * slab, y + 10f)], i % 2 == 0 ? Leaf : LeafDark);
        }
    }
}
