namespace Markwardt.ZombieSurvival;

/// <summary>A piece of a low partition wall running side to side between a back room and the room in front of it, drawn as a cutaway so that the back room stays in view. Its origin is the left end of its front edge, and it sorts by depth like everything else.</summary>
public sealed partial class CrossWall : Node2D
{
    /// <summary>The height of the cutaway wall on screen.</summary>
    public static readonly float Height = 26f;

    private static readonly Color body = new(0.2f, 0.17f, 0.21f);

    private static readonly Color bodyLight = new(0.34f, 0.3f, 0.34f);

    private static readonly Color baseboard = new(0.1f, 0.08f, 0.11f);

    private static readonly Color frame = new(0.45f, 0.31f, 0.18f);

    private static readonly Color frameLight = new(0.65f, 0.48f, 0.28f);

    private readonly float length;

    private readonly bool jamb;

    /// <summary>Creates a wall piece of a length; a jamb is the taller frame post beside a doorway.</summary>
    public CrossWall(float length, bool jamb)
    {
        this.length = length;
        this.jamb = jamb;
        TextureFilter = TextureFilterEnum.Nearest;
    }

    /// <summary>Gets the area of the wall piece in zone coordinates, which hides whatever stands just behind it.</summary>
    public Rect2 Area => new(Position.X, Position.Y - Height, length, Height);

    public override void _Draw()
    {
        float top = -Height;
        DrawRect(new Rect2(0, top, length, Height), body);
        DrawRect(new Rect2(0, top, length, 3), bodyLight);
        DrawRect(new Rect2(0, -4, length, 4), baseboard);
        if (length > 40f)
        {
            for (float x = 14f; x < length - 6f; x += 22f)
            {
                DrawRect(new Rect2(x, top + 6, 1, Height - 12), new Color(0f, 0f, 0f, 0.18f));
            }
        }

        if (jamb)
        {
            float postTop = -CrossDoor.DoorHeight - 7f;
            DrawRect(new Rect2(0, postTop, length, -postTop), frame);
            DrawRect(new Rect2(0, postTop, 2, -postTop), frameLight);
            DrawRect(new Rect2(0, postTop, length, 3), frameLight);
        }
    }
}
