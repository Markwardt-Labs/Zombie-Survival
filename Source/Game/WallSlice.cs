namespace Markwardt.ZombieSurvival;

/// <summary>A thin slice of a partition wall between two rooms of a floor, seen edge on. A wall is a row of slices, each sorted by its own depth so people walking through the doorway pass behind and in front of the right parts of it. The slices next to a doorway carry the door frame.</summary>
public sealed partial class WallSlice : Node2D
{
    /// <summary>The depth in pixels one slice stands for.</summary>
    public static readonly float Step = 8f;

    /// <summary>Half the drawn thickness of a wall slice.</summary>
    public static readonly float HalfWidth = 6f;

    /// <summary>Half the width of the frame a jamb slice draws: the frame of a doorway sticks out of the wall by the same amount on both sides, and <see cref="DoorFace"/> draws its frame this wide so the two meet without a step.</summary>
    public static readonly float JambHalf = 8f;

    private static readonly float height = ZoneInfo.WallHeight - 4f;

    private static readonly Color body = new(0.17f, 0.14f, 0.18f);

    private static readonly Color bodyLight = new(0.3f, 0.26f, 0.3f);

    private static readonly Color frame = new(0.45f, 0.31f, 0.18f);

    private static readonly Color frameLight = new(0.65f, 0.48f, 0.28f);

    private readonly bool jamb;

    /// <summary>Creates a slice; a jamb slice is part of the frame of a doorway.</summary>
    public WallSlice(bool jamb)
    {
        this.jamb = jamb;
        TextureFilter = TextureFilterEnum.Nearest;
    }

    public override void _Draw()
    {
        float top = -Step - height;
        DrawRect(new Rect2(-HalfWidth, top, HalfWidth * 2f, height + Step), body);
        DrawRect(new Rect2(-HalfWidth, top, 1, height + Step), bodyLight);
        DrawRect(new Rect2(-HalfWidth, top, HalfWidth * 2f, 2), bodyLight);
        if (jamb)
        {
            DrawRect(new Rect2(-JambHalf, top + 6, JambHalf * 2f, height + Step - 6), frame);
            DrawRect(new Rect2(-JambHalf, top + 6, 2, height + Step - 6), frameLight);
            DrawRect(new Rect2(-JambHalf, top + 6, JambHalf * 2f, 3), frameLight);
        }
    }
}
