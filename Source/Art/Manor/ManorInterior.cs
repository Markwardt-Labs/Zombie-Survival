namespace Markwardt.ZombieSurvival;

/// <summary>The interior art of the manor: rich wallpapered walls, parquet floor, grand furniture and decor, all painted at run time.</summary>
public sealed class ManorInterior
{
    private ManorInterior(int seed)
    {
        RandomNumberGenerator random = ManorPalette.Random(seed + 5000);
        Canvases = new Dictionary<string, PixelCanvas>
        {
            ["WallTile"] = ManorInteriorRoom.WallTile(random),
            ["FloorTile"] = ManorInteriorRoom.FloorTile(random),
            ["DoorInside"] = ManorInteriorRoom.DoorInside(random),
            ["StairsUp"] = ManorInteriorRoom.StairsUp(random),
            ["Fireplace"] = ManorInteriorRoom.Fireplace(random),
            ["Chandelier"] = ManorInteriorRoom.Chandelier(random),
            ["Painting0"] = ManorInteriorRoom.Painting(0, random),
            ["Painting1"] = ManorInteriorRoom.Painting(1, random),
            ["Painting2"] = ManorInteriorRoom.Painting(2, random),
            ["Painting3"] = ManorInteriorRoom.Painting(3, random),
            ["Rug"] = ManorInteriorRoom.Rug(random),
            ["BanquetTable"] = ManorInteriorFurniture.BanquetTable(random),
            ["Armchair"] = ManorInteriorFurniture.Armchair(random),
            ["Bookcase"] = ManorInteriorFurniture.Bookcase(random),
            ["GrandClock"] = ManorInteriorFurniture.GrandClock(random),
            ["FourPoster"] = ManorInteriorFurniture.FourPoster(random),
            ["KitchenRange"] = ManorInteriorFurniture.KitchenRange(random),
            ["Workbench"] = ManorInteriorFurniture.Workbench(random),
            ["MapTable"] = ManorInteriorFurniture.MapTable(random),
            ["StorageChest"] = ManorInteriorFurniture.StorageChest(random),
            ["Cupboard"] = ManorInteriorFurniture.Cupboard(random),
        };
        Paintings = [Tex("Painting0"), Tex("Painting1"), Tex("Painting2"), Tex("Painting3")];
    }

    /// <summary>Gets the wall tile, 32 by 96, tiling horizontally: crown molding, red damask, chair rail and wainscoting.</summary>
    public Texture2D WallTile => Tex("WallTile");

    /// <summary>Gets the parquet floor tile, 32 by 32, tiling both ways.</summary>
    public Texture2D FloorTile => Tex("FloorTile");

    /// <summary>Gets the arched interior door, 36 by 64.</summary>
    public Texture2D DoorInside => Tex("DoorInside");

    /// <summary>Gets the grand staircase section, 96 by 96, rising to the right.</summary>
    public Texture2D StairsUp => Tex("StairsUp");

    /// <summary>Gets the stone fireplace with a lit fire, 80 by 72.</summary>
    public Texture2D Fireplace => Tex("Fireplace");

    /// <summary>Gets the chandelier, 64 by 40, hung from the top row.</summary>
    public Texture2D Chandelier => Tex("Chandelier");

    /// <summary>Gets four framed paintings: two portraits 24 by 32 and two landscapes 40 by 28.</summary>
    public Texture2D[] Paintings { get; }

    /// <summary>Gets the ornate rug, 96 by 20.</summary>
    public Texture2D Rug => Tex("Rug");

    /// <summary>Gets the set banquet table, 128 by 40.</summary>
    public Texture2D BanquetTable => Tex("BanquetTable");

    /// <summary>Gets the velvet armchair, 36 by 40.</summary>
    public Texture2D Armchair => Tex("Armchair");

    /// <summary>Gets the tall bookcase, 48 by 90.</summary>
    public Texture2D Bookcase => Tex("Bookcase");

    /// <summary>Gets the grandfather clock, 22 by 72.</summary>
    public Texture2D GrandClock => Tex("GrandClock");

    /// <summary>Gets the canopy bed, 96 by 72.</summary>
    public Texture2D FourPoster => Tex("FourPoster");

    /// <summary>Gets the cast iron kitchen range with hood, 64 by 64.</summary>
    public Texture2D KitchenRange => Tex("KitchenRange");

    /// <summary>Gets the workbench with a tool board, 80 by 48.</summary>
    public Texture2D Workbench => Tex("Workbench");

    /// <summary>Gets the map table with a candle, 72 by 40.</summary>
    public Texture2D MapTable => Tex("MapTable");

    /// <summary>Gets the iron bound chest, 32 by 24.</summary>
    public Texture2D StorageChest => Tex("StorageChest");

    /// <summary>Gets the pantry cupboard, 40 by 64.</summary>
    public Texture2D Cupboard => Tex("Cupboard");

    internal Dictionary<string, PixelCanvas> Canvases { get; }

    /// <summary>Paints everything deterministically for the given seed.</summary>
    public static ManorInterior Build(int seed)
        => new(seed);

    private readonly Dictionary<string, ImageTexture> textures = [];

    private ImageTexture Tex(string name)
    {
        if (!textures.TryGetValue(name, out ImageTexture? texture))
        {
            texture = Canvases[name].ToTexture();
            textures[name] = texture;
        }

        return texture;
    }
}
