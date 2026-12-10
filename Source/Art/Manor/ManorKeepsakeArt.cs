namespace Markwardt.ZombieSurvival;

/// <summary>Paints the keepsakes of the manor at exactly their planned size, and keeps one picture of each.</summary>
public static partial class ManorKeepsakeArt
{
    private static readonly Dictionary<(ManorKeepsakeKind Kind, int Amount, int Look), Texture2D> textures = [];

    private static readonly Color ink = ManorPalette.Outline;

    private static readonly Color wood = ManorPalette.Wood;

    private static readonly Color woodLight = ManorPalette.WoodLight;

    private static readonly Color woodDark = ManorPalette.WoodDark;

    private static readonly Color brass = ManorPalette.Brass;

    private static readonly Color brassDark = ManorPalette.BrassDark;

    private static readonly Color iron = ManorPalette.IronLight;

    private static readonly Color ironDark = ManorPalette.Iron;

    private static readonly Color paper = ManorPalette.Hex(0xe2d8bc);

    private static readonly Color paperDark = ManorPalette.Hex(0xb8ac8e);

    private static readonly Color red = ManorPalette.Hex(0xb0352c);

    private static readonly Color blue = ManorPalette.Hex(0x3e66a0);

    private static readonly Color green = ManorPalette.Hex(0x5a8a42);

    private static readonly Color gold = ManorPalette.Hex(0xe0b848);

    private static readonly Color bone = ManorPalette.Hex(0xcdbf9e);

    private static readonly Color leather = ManorPalette.Hex(0x6a3e26);

    private static readonly Color[] cloths = [ManorPalette.Hex(0x8a4a40), ManorPalette.Hex(0x4a5e80), ManorPalette.Hex(0x66784a), ManorPalette.Hex(0xa08a5a), ManorPalette.Hex(0x74527a)];

    /// <summary>Returns the picture of a keepsake.</summary>
    public static Texture2D Get(ManorKeepsakeKind kind, int amount, int look)
    {
        if (!textures.TryGetValue((kind, amount, look), out Texture2D? texture))
        {
            PixelCanvas canvas = Paint(kind, amount, look);
            texture = canvas.ToTexture();
            canvas.Image.Dispose();
            textures[(kind, amount, look)] = texture;
        }

        return texture;
    }

    /// <summary>Paints a keepsake.</summary>
    public static PixelCanvas Paint(ManorKeepsakeKind kind, int amount, int look)
    {
        Vector2I size = ManorHomePlan.Size(kind);
        PixelCanvas c = new(size.X, size.Y);
        if (kind < ManorKeepsakeKind.DoorMat)
        {
            PaintWall(c, kind, amount, look);
        }
        else if (kind <= ManorKeepsakeKind.PetBed || kind >= ManorKeepsakeKind.Hopscotch)
        {
            PaintFlat(c, kind, amount);
        }
        else
        {
            PaintYard(c, kind, amount, look);
        }

        return c;
    }
}
