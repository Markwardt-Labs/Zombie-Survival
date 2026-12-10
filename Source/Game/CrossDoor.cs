namespace Markwardt.ZombieSurvival;

/// <summary>The door in a doorway of a low partition wall running side to side. Shut it fills the gap face on; open or broken it leaves only the lintel, and <see cref="CrossDoorLeaf"/> draws the leaf behind the wall. Its origin is the left end of the gap at the front edge of the wall, like the wall pieces beside it.</summary>
public sealed partial class CrossDoor : DoorwayPiece
{
    /// <summary>The height of the door leaf and of the posts around it.</summary>
    public static readonly float DoorHeight = 50f;

    private readonly float width;

    private readonly int swing;

    /// <summary>Creates a door for a gap of a width, hinged on the left for a swing of one and on the right for minus one.</summary>
    public CrossDoor(DoorState door, float width, int swing)
        : base(door)
    {
        this.width = width;
        this.swing = swing;
        AddChild(new BarricadeArms(door, count => BarricadeArmRules.CrossBoards(width, count), false, (int)width, false, new Rect2(0f, -DoorHeight, width, DoorHeight - 1f), _ => (BoardDark, Board, 8f)));
    }

    /// <inheritdoc/>
    public override Rect2? CoverArea => Shut ? new Rect2(Position.X, Position.Y - DoorHeight - 7f, width, DoorHeight + 7f) : null;

    public override void _Draw()
    {
        DrawRect(new Rect2(-8, -DoorHeight - 7, width + 16, 7), new Color(0.45f, 0.31f, 0.18f));
        DrawRect(new Rect2(-8, -DoorHeight - 7, width + 16, 2), new Color(0.65f, 0.48f, 0.28f));
        DrawRect(new Rect2(-8, -DoorHeight - 1, width + 16, 1), Outline);
        if (Shut)
        {
            DrawShut();
            DrawBoards();
        }
    }

    private void DrawShut()
    {
        DrawRect(new Rect2(-1, -DoorHeight, width + 2, DoorHeight), Outline);
        DrawRect(new Rect2(0, -DoorHeight, width, DoorHeight - 1), Leaf);
        DrawRect(new Rect2(0, -DoorHeight, width, 2), LeafLight);
        DrawRect(new Rect2(0, -6, width, 6), LeafDark);
        float half = (width - 12f) / 2f;
        foreach (float x in new[] { 4f, 8f + half })
        {
            DrawRect(new Rect2(x, -DoorHeight + 5, half, 17), LeafDark);
            DrawRect(new Rect2(x, -DoorHeight + 5, half, 1), Outline);
            DrawRect(new Rect2(x, -DoorHeight + 27, half, 12), LeafDark);
            DrawRect(new Rect2(x, -DoorHeight + 27, half, 1), Outline);
        }

        float knob = swing > 0 ? width - 8f : 5f;
        DrawRect(new Rect2(knob - 1, -26, 5, 5), Outline);
        DrawRect(new Rect2(knob, -25, 3, 3), Brass);
    }

    private void DrawBoards()
    {
        float low = -9f;
        float high = -DoorHeight + 9f;
        if (Door.Barricade >= 1)
        {
            Brace(new Vector2(-4, low), new Vector2(width + 4, high));
        }

        if (Door.Barricade >= 2)
        {
            Brace(new Vector2(-4, high), new Vector2(width + 4, low));
        }

        if (Door.Barricade >= 3)
        {
            Brace(new Vector2(-6, -(DoorHeight / 2f)), new Vector2(width + 6, -(DoorHeight / 2f)));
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
}
