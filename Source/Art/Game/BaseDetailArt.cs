namespace Markwardt.ZombieSurvival;

/// <summary>The small painted pieces of the people and the produce of the base: the tools the crew hold at their stations, the produce that flies to the basket at the harvest, and the crate of the garden that fills. Painting is plain CPU work cached per key behind a <see cref="Lazy{T}"/>, so it runs on a worker; the texture is only made, on the main thread, by <see cref="Texture"/>.</summary>
public static class BaseDetailArt
{
    private static readonly int mostTextures = 80;

    private static readonly ConcurrentDictionary<string, Lazy<Image>> images = [];

    private static readonly Dictionary<string, Texture2D> textures = [];

    private static readonly Color wood = new(0.5f, 0.35f, 0.22f);

    private static readonly Color woodDark = new(0.3f, 0.2f, 0.13f);

    private static readonly Color iron = new(0.62f, 0.64f, 0.68f);

    private static readonly Color ironDark = new(0.3f, 0.31f, 0.35f);

    private static readonly Color outline = new(0.08f, 0.06f, 0.05f, 0.9f);

    /// <summary>Returns the key of the tool a survivor holds.</summary>
    public static string Tool(CrewTool tool)
        => $"tool:{(int)tool}";

    /// <summary>Returns the key of a piece of produce: 0 a carrot, 1 a cabbage, 2 a tomato.</summary>
    public static string Produce(int kind)
        => $"produce:{Math.Abs(kind) % 3}";

    /// <summary>Returns the key of the lid of a stash crate, which lifts when something is put in.</summary>
    public static string Lid()
        => "lid:0";

    /// <summary>Returns the key of a small parcel that drops into the stash: 0 a tin, 1 a rolled cloth, 2 a box.</summary>
    public static string Parcel(int kind)
        => $"parcel:{Math.Abs(kind) % 3}";

    /// <summary>Returns the key of the produce crate of the garden at a fill from 0 (empty) to 3 (heaped).</summary>
    public static string YieldCrate(int fill)
        => $"yield:{Math.Clamp(fill, 0, BaseCrewRules.YieldLooks - 1)}";

    /// <summary>Returns the point of the picture a tool is held by, which the figure's hand and the swing turn about.</summary>
    public static Vector2 Grip(CrewTool tool)
        => tool switch
        {
            CrewTool.Hoe => new Vector2(3f, 16f),
            CrewTool.Hammer or CrewTool.Wrench => new Vector2(6f, 13f),
            CrewTool.Ladle => new Vector2(5f, 13f),
            CrewTool.Clipboard => new Vector2(5f, 11f),
            CrewTool.Flask => new Vector2(5f, 12f),
            CrewTool.Plate or CrewTool.RawPlate or CrewTool.Bowl or CrewTool.EmptyBowl => new Vector2(5f, 6f),
            CrewTool.Binoculars => new Vector2(6f, 4f),
            CrewTool.Paper => new Vector2(5f, 7f),
            CrewTool.Compass => new Vector2(3f, 3f),
            CrewTool.Bottle => new Vector2(4f, 9f),
            CrewTool.Tin => new Vector2(4f, 6f),
            CrewTool.Snack => new Vector2(5f, 4f),
            CrewTool.Pills => new Vector2(3f, 3f),
            CrewTool.Syringe => new Vector2(3f, 9f),
            CrewTool.Whistle => new Vector2(1f, 3f),
            CrewTool.Flare => new Vector2(2f, 11f),
            CrewTool.Rod => new Vector2(2f, 20f),
            CrewTool.Coil => new Vector2(4f, 4f),
            CrewTool.Basket => new Vector2(5f, 2f),
            CrewTool.Bucket => new Vector2(5f, 2f),
            CrewTool.Crowbar => new Vector2(3f, 15f),
            CrewTool.Lockpick => new Vector2(1f, 5f),
            CrewTool.Hand => new Vector2(2f, 3f),
            CrewTool.Shovel => new Vector2(3f, 16f),
            CrewTool.Magazine => new Vector2(2f, 4f),
            CrewTool.Cartridge or CrewTool.Shell => new Vector2(3f, 4f),
            CrewTool.Quarrel => new Vector2(6f, 2f),
            CrewTool.Arrow => new Vector2(9f, 2f),
            CrewTool.Stone => new Vector2(3f, 3f),
            CrewTool.WateringCan => new Vector2(5f, 3f),
            CrewTool.SeedPacket => new Vector2(4f, 3f),
            CrewTool.SignalPistol => new Vector2(4f, 11f),
            CrewTool.Handful => new Vector2(4f, 3f),
            CrewTool.FillBottle => new Vector2(3f, 5f),
            _ => new Vector2(4f, 4f),
        };

    /// <summary>Starts painting an image in the background. Safe on any thread.</summary>
    public static void Prepare(string key)
        => WorkerPool.Art.Run(() => Painted(key).Value);

    /// <summary>Starts painting every tool, piece of produce and crate in the background, once the base is taken.</summary>
    public static void PrepareAll()
    {
        foreach (CrewTool tool in Enum.GetValues<CrewTool>().Where(t => t != CrewTool.None))
        {
            Prepare(Tool(tool));
        }

        for (int i = 0; i < 3; i++)
        {
            Prepare(Produce(i));
        }

        for (int fill = 0; fill < BaseCrewRules.YieldLooks; fill++)
        {
            Prepare(YieldCrate(fill));
        }

        Prepare(Lid());
        for (int i = 0; i < 3; i++)
        {
            Prepare(Parcel(i));
        }
    }

    /// <summary>Returns the image of a key, painting it on the spot unless a background job has it.</summary>
    public static Image ImageOf(string key)
        => Painted(key).Value;

    /// <summary>Returns the texture of a key, made on the main thread on first use.</summary>
    public static Texture2D Texture(string key)
    {
        if (!textures.TryGetValue(key, out Texture2D? texture))
        {
            if (textures.Count >= mostTextures)
            {
                textures.Clear();
            }

            texture = ImageTexture.CreateFromImage(ImageOf(key));
            textures[key] = texture;
        }

        return texture;
    }

    /// <summary>Returns a canvas painted for a key, for tests and galleries.</summary>
    public static PixelCanvas Paint(string key)
    {
        string[] parts = key.Split(':');
        int number = int.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture);
        return parts[0] switch
        {
            "tool" => PaintTool((CrewTool)number),
            "produce" => PaintProduce(number),
            "lid" => PaintLid(),
            "parcel" => PaintParcel(number),
            _ => PaintCrate(number),
        };
    }

    private static Lazy<Image> Painted(string key)
        => images.GetOrAdd(key, k => new Lazy<Image>(() => Paint(k).Image));

    private static PixelCanvas PaintTool(CrewTool tool)
    {
        PixelCanvas c;
        switch (tool)
        {
            case CrewTool.Hoe:
                c = new PixelCanvas(18, 20);
                c.Line(3, 16, 12, 3, wood, 2);
                c.Rect(10, 2, 6, 3, iron);
                c.Rect(10, 4, 3, 2, ironDark);
                break;
            case CrewTool.Hammer:
                c = new PixelCanvas(12, 16);
                c.Rect(5, 4, 2, 10, wood);
                c.Rect(2, 1, 8, 4, iron);
                c.Rect(2, 4, 8, 1, ironDark);
                break;
            case CrewTool.Wrench:
                c = new PixelCanvas(12, 16);
                c.Rect(5, 4, 2, 10, iron);
                c.Rect(3, 1, 6, 4, iron);
                c.Rect(5, 1, 2, 2, new Color(0f, 0f, 0f, 0f));
                c.Rect(3, 4, 6, 1, ironDark);
                break;
            case CrewTool.Ladle:
                c = new PixelCanvas(12, 16);
                c.Rect(5, 4, 1, 10, wood);
                c.Rect(3, 1, 5, 4, ironDark);
                c.Rect(4, 2, 3, 2, iron);
                break;
            case CrewTool.Bandage:
                c = new PixelCanvas(10, 8);
                c.Rect(1, 2, 8, 5, new Color(0.93f, 0.92f, 0.86f));
                c.Rect(1, 4, 8, 1, new Color(0.78f, 0.76f, 0.7f));
                c.Rect(4, 3, 2, 3, new Color(0.75f, 0.18f, 0.16f));
                c.Rect(3, 4, 4, 1, new Color(0.75f, 0.18f, 0.16f));
                break;
            case CrewTool.Bowl:
                c = new PixelCanvas(11, 8);
                c.Rect(1, 4, 9, 3, wood);
                c.Rect(2, 7, 7, 1, woodDark);
                c.Rect(2, 3, 7, 2, new Color(0.78f, 0.52f, 0.22f));
                c.Rect(3, 2, 2, 1, new Color(0.86f, 0.7f, 0.3f));
                break;
            case CrewTool.Clipboard:
                c = new PixelCanvas(12, 16);
                c.Rect(1, 1, 9, 13, woodDark);
                c.Rect(2, 3, 7, 10, new Color(0.9f, 0.88f, 0.8f));
                c.Rect(3, 0, 5, 3, iron);
                for (int y = 5; y < 12; y += 2)
                {
                    c.Rect(3, y, 5, 1, new Color(0.45f, 0.5f, 0.6f));
                }

                break;
            case CrewTool.Flask:
                c = new PixelCanvas(10, 14);
                c.Rect(3, 1, 4, 4, new Color(0.7f, 0.78f, 0.8f, 0.9f));
                c.Rect(1, 5, 8, 8, new Color(0.7f, 0.78f, 0.8f, 0.9f));
                c.Rect(2, 8, 6, 5, new Color(0.35f, 0.85f, 0.45f));
                c.Rect(3, 8, 2, 1, new Color(0.7f, 0.98f, 0.75f));
                c.Rect(3, 0, 4, 1, woodDark);
                break;
            case CrewTool.Plate:
                c = new PixelCanvas(11, 10);
                c.Rect(1, 6, 9, 3, wood);
                c.Rect(2, 9, 7, 1, woodDark);
                c.Rect(2, 4, 7, 3, new Color(0.78f, 0.5f, 0.2f));
                c.Rect(3, 3, 3, 1, new Color(0.9f, 0.7f, 0.3f));
                c.Rect(6, 3, 2, 1, new Color(0.62f, 0.34f, 0.14f));
                c.Rect(4, 0, 1, 2, new Color(0.9f, 0.92f, 0.94f, 0.7f));
                c.Rect(6, 1, 1, 2, new Color(0.9f, 0.92f, 0.94f, 0.55f));
                break;
            case CrewTool.RawPlate:
                c = new PixelCanvas(11, 8);
                c.Rect(1, 4, 9, 3, wood);
                c.Rect(2, 7, 7, 1, woodDark);
                c.Rect(2, 3, 7, 2, new Color(0.84f, 0.62f, 0.6f));
                c.Rect(3, 2, 2, 2, new Color(0.94f, 0.93f, 0.88f));
                c.Rect(6, 2, 2, 2, new Color(0.94f, 0.93f, 0.88f));
                c.Rect(3, 4, 5, 1, new Color(0.7f, 0.42f, 0.42f));
                break;
            case CrewTool.EmptyBowl:
                c = new PixelCanvas(11, 8);
                c.Rect(1, 4, 9, 3, wood);
                c.Rect(2, 7, 7, 1, woodDark);
                c.Rect(2, 3, 7, 2, woodDark.Darkened(0.2f));
                break;
            case CrewTool.Binoculars:
                c = new PixelCanvas(12, 8);
                c.Rect(1, 1, 4, 6, ironDark);
                c.Rect(7, 1, 4, 6, ironDark);
                c.Rect(5, 3, 2, 2, iron);
                c.Rect(1, 1, 4, 1, iron);
                c.Rect(7, 1, 4, 1, iron);
                c.Rect(2, 6, 2, 1, new Color(0.5f, 0.7f, 0.85f));
                c.Rect(8, 6, 2, 1, new Color(0.5f, 0.7f, 0.85f));
                break;
            case CrewTool.Paper:
                c = new PixelCanvas(11, 14);
                c.Rect(1, 1, 9, 12, new Color(0.88f, 0.84f, 0.7f));
                c.Rect(1, 6, 9, 1, new Color(0.7f, 0.64f, 0.5f));
                c.Rect(3, 3, 4, 1, new Color(0.45f, 0.4f, 0.3f));
                c.Rect(3, 9, 5, 1, new Color(0.45f, 0.4f, 0.3f));
                c.Rect(6, 8, 2, 2, new Color(0.7f, 0.2f, 0.16f));
                break;
            case CrewTool.Compass:
                c = new PixelCanvas(8, 8);
                c.Ellipse(0, 0, 8, 8, new Color(0.78f, 0.62f, 0.24f));
                c.Ellipse(1, 1, 6, 6, new Color(0.9f, 0.9f, 0.84f));
                c.Rect(3, 1, 1, 3, new Color(0.78f, 0.16f, 0.12f));
                c.Rect(3, 4, 1, 3, ironDark);
                break;
            case CrewTool.Bottle:
                c = new PixelCanvas(8, 14);
                c.Rect(3, 0, 2, 2, new Color(0.72f, 0.2f, 0.16f));
                c.Rect(3, 2, 2, 3, new Color(0.62f, 0.78f, 0.84f, 0.95f));
                c.Rect(1, 5, 6, 8, new Color(0.62f, 0.78f, 0.84f, 0.95f));
                c.Rect(2, 8, 4, 5, new Color(0.4f, 0.66f, 0.9f));
                c.Rect(2, 6, 1, 4, new Color(0.92f, 0.97f, 1f));
                break;
            case CrewTool.Tin:
                c = new PixelCanvas(9, 9);
                c.Rect(1, 1, 7, 7, iron);
                c.Rect(1, 3, 7, 3, new Color(0.78f, 0.22f, 0.16f));
                c.Rect(3, 4, 3, 1, new Color(0.95f, 0.85f, 0.4f));
                c.Rect(1, 1, 7, 1, ironDark);
                c.Rect(1, 7, 7, 1, ironDark);
                c.Rect(5, 0, 3, 1, iron);
                break;
            case CrewTool.Snack:
                c = new PixelCanvas(9, 7);
                c.Rect(1, 1, 7, 5, new Color(0.86f, 0.62f, 0.2f));
                c.Rect(0, 2, 1, 3, new Color(0.7f, 0.46f, 0.14f));
                c.Rect(8, 2, 1, 3, new Color(0.7f, 0.46f, 0.14f));
                c.Rect(2, 2, 5, 1, new Color(0.78f, 0.2f, 0.16f));
                c.Rect(3, 4, 3, 1, new Color(0.96f, 0.9f, 0.7f));
                break;
            case CrewTool.Pills:
                c = new PixelCanvas(8, 6);
                c.Rect(0, 1, 8, 4, new Color(0.78f, 0.8f, 0.82f));
                c.Rect(1, 2, 2, 2, new Color(0.96f, 0.96f, 0.92f));
                c.Rect(3, 2, 2, 2, new Color(0.9f, 0.5f, 0.2f));
                c.Rect(5, 2, 2, 2, new Color(0.96f, 0.96f, 0.92f));
                break;
            case CrewTool.Syringe:
                c = new PixelCanvas(5, 14);
                c.Rect(2, 0, 1, 3, iron);
                c.Rect(1, 3, 3, 7, new Color(0.88f, 0.92f, 0.94f, 0.95f));
                c.Rect(2, 5, 1, 5, new Color(0.9f, 0.7f, 0.3f));
                c.Rect(0, 3, 5, 1, ironDark);
                c.Rect(2, 10, 1, 3, ironDark);
                c.Rect(1, 12, 3, 1, ironDark);
                break;
            case CrewTool.Whistle:
                c = new PixelCanvas(8, 5);
                c.Rect(0, 1, 6, 3, iron);
                c.Rect(1, 1, 4, 1, new Color(0.88f, 0.9f, 0.92f));
                c.Rect(6, 0, 2, 3, ironDark);
                c.Rect(3, 3, 2, 1, ironDark);
                break;
            case CrewTool.Flare:
                c = new PixelCanvas(5, 14);
                c.Rect(1, 4, 3, 10, new Color(0.78f, 0.16f, 0.12f));
                c.Rect(1, 6, 3, 1, new Color(0.95f, 0.9f, 0.8f));
                c.Rect(1, 3, 3, 1, ironDark);
                c.Rect(1, 1, 3, 2, new Color(1f, 0.82f, 0.3f));
                c.Rect(2, 0, 1, 2, new Color(1f, 0.95f, 0.7f));
                break;
            case CrewTool.WateringCan:
                c = new PixelCanvas(18, 13);
                c.Rect(2, 4, 9, 8, ironDark);
                c.Rect(3, 4, 3, 8, iron);
                c.Rect(2, 4, 9, 1, new Color(0.82f, 0.85f, 0.9f));
                c.Rect(2, 10, 9, 1, iron);
                c.Line(3, 4, 5, 1, ironDark, 1);
                c.Line(5, 1, 8, 1, ironDark, 1);
                c.Line(8, 1, 10, 4, ironDark, 1);
                c.Line(10, 9, 15, 5, ironDark, 2);
                c.Line(10, 8, 15, 4, iron, 1);
                c.Rect(15, 3, 2, 4, iron);
                c.Rect(16, 3, 1, 4, new Color(0.82f, 0.85f, 0.9f));
                break;
            case CrewTool.Handful:
                // Water heaped in two hands, with drops running off.
                c = new PixelCanvas(10, 10);
                c.Rect(1, 3, 7, 3, new Color(0.86f, 0.66f, 0.52f));
                c.Rect(2, 6, 5, 1, new Color(0.7f, 0.5f, 0.4f));
                c.Rect(2, 2, 5, 2, new Color(0.42f, 0.7f, 0.9f));
                c.Rect(3, 2, 2, 1, new Color(0.85f, 0.95f, 1f));
                c.Rect(2, 8, 1, 1, new Color(0.62f, 0.82f, 0.95f));
                c.Rect(5, 7, 1, 2, new Color(0.62f, 0.82f, 0.95f));
                break;
            case CrewTool.FillBottle:
                // Upright, the stream running into its neck.
                c = new PixelCanvas(8, 13);
                c.Rect(3, 0, 1, 4, new Color(0.62f, 0.82f, 0.95f));
                c.Rect(2, 3, 3, 2, new Color(0.7f, 0.8f, 0.82f));
                c.Rect(1, 5, 5, 7, new Color(0.74f, 0.84f, 0.86f));
                c.Rect(2, 8, 3, 3, new Color(0.35f, 0.62f, 0.86f));
                c.Rect(2, 8, 3, 1, new Color(0.7f, 0.88f, 1f));
                c.Rect(1, 5, 1, 6, new Color(0.9f, 0.96f, 0.98f));
                c.Rect(0, 10, 2, 3, new Color(0.86f, 0.66f, 0.52f));
                break;
            case CrewTool.SeedPacket:
                c = new PixelCanvas(10, 10);
                c.Rect(1, 1, 6, 7, new Color(0.86f, 0.77f, 0.56f));
                c.Rect(1, 1, 6, 2, new Color(0.66f, 0.55f, 0.36f));
                c.Rect(2, 4, 4, 2, new Color(0.42f, 0.62f, 0.28f));
                c.Rect(7, 7, 1, 1, new Color(0.9f, 0.84f, 0.6f));
                c.Rect(8, 8, 1, 1, new Color(0.9f, 0.84f, 0.6f));
                c.Rect(6, 9, 1, 1, new Color(0.9f, 0.84f, 0.6f));
                break;
            case CrewTool.SignalPistol:
                // Pointed at the sky, the arm below it.
                c = new PixelCanvas(9, 15);
                c.Rect(3, 1, 4, 9, new Color(0.88f, 0.42f, 0.12f));
                c.Rect(3, 1, 1, 9, new Color(1f, 0.62f, 0.28f));
                c.Rect(3, 0, 4, 2, iron);
                c.Rect(2, 8, 5, 3, ironDark);
                c.Rect(3, 10, 3, 3, new Color(0.86f, 0.66f, 0.52f));
                c.Rect(2, 13, 3, 2, new Color(0.86f, 0.66f, 0.52f));
                break;
            case CrewTool.Rod:
                c = new PixelCanvas(16, 24);
                c.Line(2, 21, 12, 3, woodDark, 1);
                c.Line(3, 21, 13, 3, wood, 1);
                c.Rect(2, 19, 3, 3, ironDark);
                c.Line(13, 3, 14, 12, new Color(0.85f, 0.88f, 0.9f, 0.8f), 1);
                break;
            case CrewTool.Coil:
                c = new PixelCanvas(9, 8);
                c.Ellipse(0, 0, 9, 8, new Color(0.7f, 0.58f, 0.36f));
                c.Rect(3, 3, 3, 2, woodDark);
                c.Rect(1, 2, 7, 1, new Color(0.56f, 0.44f, 0.26f));
                break;
            case CrewTool.Basket:
                c = new PixelCanvas(12, 8);
                c.Rect(1, 2, 10, 5, new Color(0.72f, 0.54f, 0.28f));
                c.Rect(1, 4, 10, 1, new Color(0.52f, 0.38f, 0.2f));
                c.Rect(2, 6, 8, 1, woodDark);
                c.Line(2, 2, 5, 0, woodDark, 1);
                c.Line(9, 2, 6, 0, woodDark, 1);
                c.Rect(3, 1, 2, 1, new Color(0.7f, 0.12f, 0.2f));
                c.Rect(6, 1, 2, 1, new Color(0.35f, 0.6f, 0.25f));
                break;
            case CrewTool.Bucket:
                c = new PixelCanvas(12, 12);
                c.Rect(2, 3, 8, 8, ironDark);
                c.Rect(2, 3, 2, 8, iron);
                c.Rect(3, 5, 6, 1, iron);
                c.Rect(3, 8, 6, 1, iron);
                c.Rect(3, 3, 6, 2, new Color(0.25f, 0.5f, 0.68f));
                c.Line(2, 3, 5, 0, ironDark, 1);
                c.Line(9, 3, 6, 0, ironDark, 1);
                break;
            case CrewTool.Crowbar:
                c = new PixelCanvas(12, 18);
                c.Line(3, 15, 7, 4, iron, 2);
                c.Line(7, 4, 10, 1, iron, 2);
                c.Line(4, 15, 8, 4, ironDark, 1);
                c.Rect(2, 15, 3, 2, ironDark);
                break;
            case CrewTool.Lockpick:
                c = new PixelCanvas(10, 8);
                c.Line(1, 6, 8, 3, iron, 1);
                c.Line(1, 5, 8, 2, ironDark, 1);
                c.Rect(8, 1, 1, 3, iron);
                c.Rect(0, 5, 3, 3, woodDark);
                break;
            case CrewTool.Hand:
                c = new PixelCanvas(8, 6);
                c.Rect(0, 2, 7, 3, new Color(0.86f, 0.66f, 0.52f));
                c.Rect(5, 1, 3, 1, new Color(0.86f, 0.66f, 0.52f));
                c.Rect(0, 2, 7, 1, new Color(0.94f, 0.76f, 0.62f));
                c.Rect(0, 4, 3, 1, new Color(0.6f, 0.34f, 0.28f));
                break;
            case CrewTool.Shovel:
                c = new PixelCanvas(14, 20);
                c.Line(3, 16, 9, 4, wood, 2);
                c.Rect(8, 1, 5, 5, iron);
                c.Rect(9, 5, 3, 1, ironDark);
                c.Rect(8, 1, 5, 1, new Color(0.8f, 0.82f, 0.86f));
                c.Rect(2, 15, 3, 1, woodDark);
                break;
            case CrewTool.Magazine:
                c = new PixelCanvas(5, 8);
                c.Rect(1, 1, 3, 6, ironDark);
                c.Rect(2, 1, 1, 6, iron);
                c.Rect(1, 6, 3, 1, ironDark);
                c.Rect(2, 0, 1, 1, new Color(0.86f, 0.68f, 0.3f));
                break;
            case CrewTool.Cartridge:
                c = new PixelCanvas(7, 7);
                for (int i = 0; i < 3; i++)
                {
                    c.Rect(1 + (i * 2), 3, 1, 3, new Color(0.86f, 0.68f, 0.3f));
                    c.Rect(1 + (i * 2), 2, 1, 1, new Color(0.72f, 0.45f, 0.25f));
                }

                break;
            case CrewTool.Shell:
                c = new PixelCanvas(7, 7);
                for (int i = 0; i < 2; i++)
                {
                    c.Rect(1 + (i * 3), 1, 2, 3, new Color(0.8f, 0.18f, 0.14f));
                    c.Rect(1 + (i * 3), 4, 2, 1, new Color(0.86f, 0.68f, 0.3f));
                }

                break;
            case CrewTool.Quarrel:
                c = new PixelCanvas(13, 5);
                c.Rect(1, 2, 9, 1, wood);
                c.Rect(10, 1, 2, 3, iron);
                c.Rect(0, 1, 2, 3, new Color(0.75f, 0.2f, 0.16f));
                break;
            case CrewTool.Arrow:
                c = new PixelCanvas(19, 5);
                c.Rect(1, 2, 15, 1, wood);
                c.Rect(16, 1, 2, 3, iron);
                c.Rect(18, 2, 1, 1, iron);
                c.Rect(0, 1, 3, 1, new Color(0.9f, 0.9f, 0.84f));
                c.Rect(0, 3, 3, 1, new Color(0.9f, 0.9f, 0.84f));
                break;
            case CrewTool.Stone:
                c = new PixelCanvas(6, 6);
                c.Ellipse(0, 0, 6, 5, new Color(0.6f, 0.58f, 0.54f));
                c.Rect(1, 1, 2, 1, new Color(0.78f, 0.76f, 0.72f));
                break;
            default:
                c = new PixelCanvas(2, 2);
                break;
        }

        c.Outline(outline);
        return c;
    }

    private static PixelCanvas PaintLid()
    {
        PixelCanvas c = new(18, 4);
        c.Rect(0, 0, 18, 3, wood);
        c.Rect(0, 0, 18, 1, new Color(0.62f, 0.45f, 0.28f));
        c.Rect(5, 0, 1, 3, woodDark);
        c.Rect(12, 0, 1, 3, woodDark);
        c.Rect(0, 3, 18, 1, woodDark);
        return c;
    }

    private static PixelCanvas PaintParcel(int kind)
    {
        PixelCanvas c = new(7, 7);
        switch (kind)
        {
            case 0:
                c.Rect(1, 1, 5, 5, new Color(0.72f, 0.72f, 0.74f));
                c.Rect(1, 3, 5, 1, new Color(0.7f, 0.2f, 0.16f));
                break;
            case 1:
                c.Ellipse(0, 1, 7, 5, new Color(0.78f, 0.74f, 0.66f));
                c.Rect(3, 1, 1, 5, new Color(0.6f, 0.56f, 0.48f));
                break;
            default:
                c.Rect(0, 1, 7, 5, new Color(0.62f, 0.46f, 0.28f));
                c.Rect(3, 1, 1, 5, new Color(0.45f, 0.32f, 0.2f));
                break;
        }

        c.Outline(outline);
        return c;
    }

    private static PixelCanvas PaintProduce(int kind)
    {
        PixelCanvas c = new(8, 8);
        switch (kind)
        {
            case 0:
                c.Polygon([new Vector2I(1, 2), new Vector2I(6, 2), new Vector2I(4, 7)], new Color(0.92f, 0.5f, 0.14f));
                c.Rect(2, 0, 4, 2, new Color(0.3f, 0.6f, 0.25f));
                break;
            case 1:
                c.Ellipse(1, 1, 6, 6, new Color(0.46f, 0.7f, 0.34f));
                c.Rect(3, 2, 2, 4, new Color(0.62f, 0.82f, 0.48f));
                break;
            default:
                c.Ellipse(1, 2, 6, 5, new Color(0.82f, 0.18f, 0.14f));
                c.Rect(3, 1, 2, 1, new Color(0.3f, 0.6f, 0.25f));
                break;
        }

        c.Outline(outline);
        return c;
    }

    private static PixelCanvas PaintCrate(int fill)
    {
        PixelCanvas c = new(18, 16);
        c.Rect(1, 8, 16, 8, wood);
        c.Rect(1, 8, 16, 2, new Color(0.62f, 0.45f, 0.28f));
        c.Rect(1, 12, 16, 1, woodDark);
        c.Rect(1, 8, 1, 8, woodDark);
        c.Rect(16, 8, 1, 8, woodDark);
        Color[] colors = [new Color(0.92f, 0.5f, 0.14f), new Color(0.46f, 0.7f, 0.34f), new Color(0.82f, 0.18f, 0.14f)];
        int heap = Math.Clamp(fill, 0, 3);
        for (int i = 0; i < heap * 2; i++)
        {
            int x = 2 + ((i * 5) % 12);
            int y = 8 - (i / 3 * 2) - 2;
            c.Ellipse(x, Math.Max(0, y), 4, 4, colors[i % 3]);
        }

        c.Outline(outline);
        return c;
    }
}
