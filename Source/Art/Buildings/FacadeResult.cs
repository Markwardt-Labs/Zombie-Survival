namespace Markwardt.ZombieSurvival;

/// <summary>A painted facade with the anchors the game needs.</summary>
public sealed class FacadeResult(Texture2D texture, int doorCenterX, int doorWidth, string name, int signY, IReadOnlyList<FacadeOpening> openings, int floors, Rect2I doorOpening)
{
    /// <summary>Gets the painted texture; its bottom row is the ground line.</summary>
    public Texture2D Texture { get; } = texture;

    /// <summary>Gets the texture size.</summary>
    public Vector2I Size { get; } = new(texture.GetWidth(), texture.GetHeight());

    /// <summary>Gets the x of the door center in the texture.</summary>
    public int DoorCenterX { get; } = doorCenterX;

    /// <summary>Gets the door width in pixels.</summary>
    public int DoorWidth { get; } = doorWidth;

    /// <summary>Gets the leaf of the front door in the texture, the part that is empty when the door is open.</summary>
    public Rect2I DoorOpening { get; } = doorOpening;

    /// <summary>Gets the business or family name.</summary>
    public string Name { get; } = name;

    /// <summary>Gets the y of the sign in the texture.</summary>
    public int SignY { get; } = signY;

    /// <summary>Gets the windows of the facade with the storey each is on.</summary>
    public IReadOnlyList<FacadeOpening> Openings { get; } = openings;

    /// <summary>Gets the number of storeys the facade shows.</summary>
    public int Floors { get; } = floors;
}
