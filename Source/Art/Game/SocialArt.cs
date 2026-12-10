namespace Markwardt.ZombieSurvival;

/// <summary>The small painted pieces that show who people are and what they want in the world: the armband of a recruit, the work prop of a specialist, faction pennants, the dressing of a hostile camp, the tell of an occupied hiding place, the chalkboard and crates of a trader stall, the marks the days leave on a street, the sparks of a live fence and the light of a won beacon. Painting is plain CPU work cached per key behind a <see cref="Lazy{T}"/>, so it can run on a worker; the texture is only made, on the main thread, by <see cref="Texture"/>.</summary>
public static partial class SocialArt
{
    private static readonly int mostTextures = 160;

    private static readonly ConcurrentDictionary<string, Lazy<Image>> images = [];

    private static readonly Dictionary<string, Texture2D> textures = [];

    /// <summary>Returns the key of the cloth band a recruit wears on the arm; the look is the colour of the role.</summary>
    public static string Band(int look)
        => $"band:{Math.Clamp(look, 0, BandColors.Length - 1)}";

    /// <summary>Returns the key of the work prop that stands by a specialist: 0 scientist, 1 engineer, 2 demolitions, 3 scout.</summary>
    public static string Tool(int specialist)
        => $"tool:{Math.Clamp(specialist, 0, 3)}";

    /// <summary>Returns the key of the flag of a faction on a pole: 0 traders, 1 wardens, 2 Ashen.</summary>
    public static string Flag(int faction)
        => $"flag:{Math.Clamp(faction, 0, 2)}";

    /// <summary>Returns the key of the string of rank pennants of a faction, one for each rank from one to four.</summary>
    public static string Pennants(int faction, int rank)
        => $"pennants:{Math.Clamp(faction, 0, 2)}:{Math.Clamp(rank, 1, 4)}";

    /// <summary>Returns the key of a tent of a camp, in one of three cloths.</summary>
    public static string Tent(int look)
        => $"tent:{Math.Abs(look) % 3}";

    /// <summary>Returns the key of what a gang keeps beside its camp: fuel drums and cans for the burners, a rack of stretched hides for the poachers.</summary>
    public static string GangGear(HostileGang gang)
        => $"ganggear:{(gang == HostileGang.Burners ? 1 : 0)}";

    /// <summary>Returns the key of the fire pit of a camp, burning or cold.</summary>
    public static string Fire(bool lit)
        => $"fire:{(lit ? 1 : 0)}";

    /// <summary>Returns the key of the tell of a hiding place with someone inside, of a width and height.</summary>
    public static string Hide(HideCue cue, int width, int height)
        => $"hide:{(int)cue}:{Math.Clamp(width, 8, 120)}:{Math.Clamp(height, 8, 100)}";

    /// <summary>Returns the key of the chalkboard of a stall: -1 prices down, 0 level, 1 up.</summary>
    public static string Board(int trend)
        => $"board:{Math.Clamp(trend, -1, 1)}";

    /// <summary>Returns the key of the dressing of a stall for a standing tier from one to three, as an overlay the size of the stall.</summary>
    public static string StallDress(int tier)
        => $"stalldress:{Math.Clamp(tier, 1, 3)}";

    /// <summary>Returns the key of the crates beside a stall: how many stand (0 to 5) and whether a good is scarce (-1), plain (0) or in glut (1).</summary>
    public static string Stock(int crates, int pressure)
        => $"stock:{Math.Clamp(crates, 0, 5)}:{Math.Clamp(pressure, -1, 1)}";

    /// <summary>Returns the key of a row of chalk tally marks counting days, from one to six groups of five.</summary>
    public static string Tally(int groups)
        => $"tally:{Math.Clamp(groups, 1, 6)}";

    /// <summary>Returns the key of a poster pasted on a facade, whole or torn, in one of four looks, fresh or bleached by the sun.</summary>
    public static string Poster(int look, bool torn, bool faded = false)
        => $"poster:{Math.Abs(look) % 4}:{(torn ? 1 : 0)}:{(faded ? 1 : 0)}";

    /// <summary>Returns the key of boards nailed across a window.</summary>
    public static string Boards(int look)
        => $"boards:{Math.Abs(look) % 3}";

    /// <summary>Returns the key of a soot smear above a window.</summary>
    public static string Soot(int look)
        => $"soot:{Math.Abs(look) % 3}";

    /// <summary>Returns the key of a small spark and lit lamp that mark a live fence.</summary>
    public static string Spark(int frame)
        => $"spark:{Math.Abs(frame) % 3}";

    /// <summary>Returns the key of the warning lamp of a fence, lit or dark.</summary>
    public static string Lamp(bool lit)
        => $"lamp:{(lit ? 1 : 0)}";

    /// <summary>Returns the key of the long pennant of the victory: one of the flags that flies from the manor after the win.</summary>
    public static string Victory(int look)
        => $"victory:{Math.Abs(look) % 3}";

    /// <summary>Returns the key of a column of light that rises from the beacon.</summary>
    public static string Column(bool victory)
        => $"column:{(victory ? 1 : 0)}";

    /// <summary>Starts painting an image in the background. Safe on any thread.</summary>
    public static void Prepare(string key)
        => WorkerPool.Art.Run(() => Painted(key).Value);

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

    private static Lazy<Image> Painted(string key)
        => images.GetOrAdd(key, k => new Lazy<Image>(() => Paint(k)));

    private static int Number(string[] parts, int index)
        => int.Parse(parts[index], System.Globalization.CultureInfo.InvariantCulture);

    private static Image Paint(string key)
    {
        string[] parts = key.Split(':');
        PixelCanvas canvas = parts[0] switch
        {
            "band" => PaintBand(Number(parts, 1)),
            "tool" => PaintTool(Number(parts, 1)),
            "flag" => PaintFlag(Number(parts, 1)),
            "pennants" => PaintPennants(Number(parts, 1), Number(parts, 2)),
            "tent" => PaintTent(Number(parts, 1)),
            "ganggear" => PaintGangGear(Number(parts, 1) == 1),
            "fire" => PaintFire(Number(parts, 1) == 1),
            "hide" => PaintHide((HideCue)Number(parts, 1), Number(parts, 2), Number(parts, 3)),
            "board" => PaintBoard(Number(parts, 1)),
            "stalldress" => PaintStallDress(Number(parts, 1)),
            "stock" => PaintStock(Number(parts, 1), Number(parts, 2)),
            "tally" => PaintTally(Number(parts, 1)),
            "poster" => PaintPoster(Number(parts, 1), Number(parts, 2) == 1, Number(parts, 3) == 1),
            "boards" => PaintBoards(Number(parts, 1)),
            "soot" => PaintSoot(Number(parts, 1)),
            "spark" => PaintSpark(Number(parts, 1)),
            "lamp" => PaintLamp(Number(parts, 1) == 1),
            "victory" => PaintVictory(Number(parts, 1)),
            "column" => PaintColumn(Number(parts, 1) == 1),
            "raidbanner" => PaintRaidBanner(Number(parts, 1)),
            "raidfigure" => PaintRaidFigure((RaidFigure)Number(parts, 1)),
            "heldflag" => PaintHeldFlag(Number(parts, 1)),
            _ => PaintHome(parts),
        };
        return canvas.Image;
    }
}
