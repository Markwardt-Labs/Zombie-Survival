namespace Markwardt.ZombieSurvival;

/// <summary>The piece a calm person hammers or stirs at, put before their hands so the work is not done on the air. It is only a sight: it blocks nothing.</summary>
public sealed partial class WorkStand : Node2D
{
    /// <summary>Creates the work piece of a pose on one side of the one who works at it.</summary>
    public WorkStand(NpcIdlePose pose, bool right)
    {
        Pose = pose;
        Right = right;
        Name = "WorkStand";
        Texture2D texture = WorkStandArt.Texture(pose);
        Position = new Vector2(right ? Offset(pose) : -Offset(pose), 1f);
        AddChild(new Sprite2D { Texture = texture, Centered = false, Position = new Vector2(-(texture.GetWidth() / 2), -texture.GetHeight()), FlipH = !right });
    }

    /// <summary>Gets the pose the piece belongs to.</summary>
    public NpcIdlePose Pose { get; }

    /// <summary>Gets whether it stands to the right of its worker.</summary>
    public bool Right { get; }

    /// <summary>Returns whether a pose is done on something that has to stand there.</summary>
    public static bool Needs(NpcIdlePose pose)
        => pose is NpcIdlePose.Hammer or NpcIdlePose.Stir;

    /// <summary>Returns how far from the feet of the worker the middle of the piece stands, where the tool of the pose comes down.</summary>
    public static int Offset(NpcIdlePose pose)
        => pose == NpcIdlePose.Stir ? 15 : 17;
}
