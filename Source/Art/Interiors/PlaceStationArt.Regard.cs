namespace Markwardt.ZombieSurvival;

public static partial class PlaceStationArt
{
    private static readonly Dictionary<string, Texture2D> regards = [];

    private static readonly Dictionary<int, Texture2D> covers = [];

    /// <summary>Returns a patched cloth thrown over a station of a width while its service is not open.</summary>
    public static Texture2D Cover(int width)
    {
        if (!covers.TryGetValue(width, out Texture2D? texture))
        {
            PixelCanvas c = new(width, 20);
            Color sheet = new(0.42f, 0.56f, 0.62f);
            for (int x = 1; x < width - 1; x++)
            {
                // Lumps where the tool and the goods push the cloth up, and a hem that hangs in folds.
                int top = 5 + (int)MathF.Round(MathF.Abs(MathF.Sin(x * 0.24f)) * -3f) + (x < 4 || x > width - 5 ? 6 : 0);
                int hem = 17 + (x % 9 < 4 ? 2 : 0);
                c.Rect(x, top, 1, hem - top, x % 9 is 4 or 5 ? sheet.Darkened(0.25f) : sheet);
                c.Rect(x, top, 1, 2, sheet.Lightened(0.3f));
            }

            c.Rect(width / 3, 9, 6, 5, new Color(0.62f, 0.46f, 0.34f));
            c.Frame(width / 3, 9, 6, 5, new Color(0.9f, 0.86f, 0.7f));
            c.Outline(outline);
            texture = c.ToTexture();
            covers[width] = texture;
        }

        return texture;
    }

    /// <summary>Returns the stool a keeper sets beside them with what is on it, standing on its bottom row.</summary>
    public static Texture2D Regard(PlaceRegard regard)
    {
        if (!regards.TryGetValue(regard.Key, out Texture2D? texture))
        {
            texture = PaintRegard(regard).ToTexture();
            regards[regard.Key] = texture;
        }

        return texture;
    }

    /// <summary>Paints the stool: the parcel and the mugs on top, the goods brought out in a basket at its foot and the named thing on a red cloth leaning beside it.</summary>
    public static PixelCanvas PaintRegard(PlaceRegard regard)
    {
        PixelCanvas c = new(64, 30);
        c.Rect(19, 17, 26, 3, wood);
        c.Rect(19, 17, 26, 1, wood.Lightened(0.25f));
        c.Rect(21, 20, 3, 10, darkWood);
        c.Rect(40, 20, 3, 10, darkWood);
        c.Rect(23, 25, 18, 2, darkWood);
        if (regard.Parcel)
        {
            Color kraft = new(0.7f, 0.52f, 0.3f);
            c.Rect(20, 7, 12, 10, kraft);
            c.Rect(20, 7, 12, 2, kraft.Lightened(0.2f));
            c.Rect(25, 7, 2, 10, red);
            c.Rect(20, 11, 12, 2, red);
            c.Rect(23, 5, 2, 2, red);
            c.Rect(27, 5, 2, 2, red);
        }

        for (int i = 0; i < regard.Mugs; i++)
        {
            int x = 33 + (i * 7);
            c.Rect(x, 11, 5, 6, i == 0 ? blue : green);
            c.Rect(x, 11, 5, 1, paper);
            c.Set(x + 5, 13, paper);
            c.Set(x + 1, 8, paper);
            c.Set(x + 2, 6, paper);
            c.Set(x + 2, 4, paper);
        }

        if (regard.Brought.Count > 0)
        {
            for (int i = 0; i < regard.Brought.Count; i++)
            {
                c.Blit(DeliverableArt.Small(regard.Brought[i]), 45 + (i % 2 * 8), 14 - (i / 2 * 8));
            }

            c.Rect(45, 23, 18, 7, new Color(0.62f, 0.46f, 0.22f));
            c.Rect(45, 23, 18, 2, new Color(0.8f, 0.64f, 0.34f));
            for (int x = 48; x < 62; x += 4)
            {
                c.Rect(x, 25, 1, 5, darkWood);
            }
        }

        if (regard.Named != null)
        {
            c.Rect(1, 15, 16, 14, red.Darkened(0.15f));
            c.Rect(1, 15, 16, 2, brass);
            c.Rect(1, 27, 16, 2, brass);
            c.Blit(DeliverableArt.Small(regard.Named), 2, 15);
        }

        c.Outline(outline);
        return c;
    }
}
