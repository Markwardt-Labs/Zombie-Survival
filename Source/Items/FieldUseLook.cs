namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of what the figure does with its hands when it uses a field item: a kit is worked with a tool, a medicine is wound on, a map or note is held up to read, binoculars and the compass are lifted. Cosmetic only.</summary>
public static class FieldUseLook
{
    /// <summary>The seconds a kit is worked on.</summary>
    public static readonly float KitSeconds = 1.2f;

    /// <summary>The seconds a map, note, compass or pair of binoculars is held up.</summary>
    public static readonly float HeldSeconds = 1.5f;

    /// <summary>Returns the tool the figure holds while it works a repair kit on a weapon.</summary>
    public static CrewTool RepairKit => CrewTool.Wrench;

    /// <summary>Returns the tool the figure holds while it stitches a patch kit onto armor: a roll of cloth.</summary>
    public static CrewTool PatchKit => CrewTool.Bandage;

    /// <summary>Returns the tool held for a medicine, which is wound on, or none for anything else.</summary>
    public static CrewTool Medicine(ItemKind kind)
        => kind == ItemKind.Medicine ? CrewTool.Bandage : CrewTool.None;

    /// <summary>Returns whether a tool is held up and kept still instead of swung: a plate at the mouth, binoculars at the eyes, a map or note to read, a compass in the palm.</summary>
    public static bool Raised(CrewTool tool)
        => tool is CrewTool.Plate or CrewTool.RawPlate or CrewTool.Binoculars or CrewTool.Paper or CrewTool.Compass;

    /// <summary>Returns how high up the body a raised tool is held, as a share of the figure's height.</summary>
    public static float Height(CrewTool tool)
        => tool switch
        {
            CrewTool.Binoculars => 0.84f,
            CrewTool.Paper => 0.6f,
            CrewTool.Compass => 0.5f,
            _ => 0.52f,
        };

    /// <summary>Returns how far in front of the body a raised tool is held, in pixels.</summary>
    public static float Reach(CrewTool tool)
        => tool switch
        {
            CrewTool.Binoculars => 5f,
            CrewTool.Paper => 8f,
            _ => 6f,
        };

    /// <summary>Returns the pose whose swing a tool that is not raised follows.</summary>
    public static CrewPose Swing(CrewTool tool)
        => tool switch
        {
            CrewTool.Hammer or CrewTool.Wrench => CrewPose.Hammer,
            CrewTool.Bandage => CrewPose.Dress,
            _ => CrewPose.Stir,
        };
}
