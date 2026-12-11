namespace Markwardt.ZombieSurvival;

/// <summary>A painted facade with the anchors the game needs. The pixels are plain data, so a facade can be painted on a worker thread; its texture is made the first time it is asked for, on the main thread.</summary>
public sealed class FacadeResult(Image image, int doorCenterX, int doorWidth, string name, int signY, IReadOnlyList<FacadeOpening> openings, int floors, Rect2I doorOpening, Rect2I signArea = default)
{
    private Image? pixels = image;

    private Texture2D? texture;

    /// <summary>Gets the painted texture, made on first use; its bottom row is the ground line.</summary>
    public Texture2D Texture
    {
        get
        {
            if (texture == null)
            {
                texture = ImageTexture.CreateFromImage(pixels!);
                pixels = null;
            }

            return texture;
        }
    }

    /// <summary>Gets the texture size.</summary>
    public Vector2I Size { get; } = new(image.GetWidth(), image.GetHeight());

    /// <summary>Gets the x of the door center in the texture.</summary>
    public int DoorCenterX { get; } = doorCenterX;

    /// <summary>Gets the door width in pixels.</summary>
    public int DoorWidth { get; } = doorWidth;

    /// <summary>Gets the leaf of the front door in the texture, the part that is empty when the door is open.</summary>
    public Rect2I DoorOpening { get; } = doorOpening;

    /// <summary>Gets how the front door is made.</summary>
    internal DoorStyle FrontDoor { get; init; }

    /// <summary>Gets the business or family name.</summary>
    public string Name { get; } = name;

    /// <summary>Gets the y of the sign in the texture.</summary>
    public int SignY { get; } = signY;

    /// <summary>Gets the sign board of the name in the texture, or an empty rectangle when there is none.</summary>
    public Rect2I SignArea { get; } = signArea;

    /// <summary>Gets the house number plate in the texture, or an empty rectangle when there is none.</summary>
    public Rect2I NumberPlate { get; init; }

    /// <summary>Gets where words and tags are sprayed on the wall.</summary>
    public IReadOnlyList<Rect2I> Tags { get; init; } = [];

    /// <summary>Gets the windows of the facade with the storey each is on.</summary>
    public IReadOnlyList<FacadeOpening> Openings { get; } = openings;

    /// <summary>Gets the window pixels something hangs or stands over, each with the share of the lamp light that still gets through.</summary>
    public IReadOnlyDictionary<Vector2I, float> Veils { get; init; } = new Dictionary<Vector2I, float>();

    /// <summary>Gets the number of storeys the facade shows.</summary>
    public int Floors { get; } = floors;

    /// <summary>Gets the roof line of the finished picture: the highest solid row of every column, which birds and the animated roof sprites stand on.</summary>
    public RoofLine Roof { get; init; } = RoofLine.From([], image.GetHeight());

    /// <summary>Gets the roof line the roof items were placed against, measured before any of them was painted.</summary>
    public RoofLine BaseRoof { get; init; } = RoofLine.From([], image.GetHeight());

    /// <summary>Gets the things painted on the roof, each standing on <see cref="BaseRoof"/>.</summary>
    public IReadOnlyList<RoofItem> RoofItems { get; init; } = [];
}
