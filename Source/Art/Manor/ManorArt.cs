namespace Markwardt.ZombieSurvival;

/// <summary>The exterior art of the manor estate: the mansion facade, its grounds, fences, gates and upgrade overlays, all painted at run time.</summary>
public sealed class ManorArt
{
    private readonly Dictionary<string, Texture2D> made = [];

    private readonly Dictionary<string, Texture2D[]> madeArrays = [];

    private readonly PixelCanvas[] trees;

    private readonly PixelCanvas[] segments;

    private readonly PixelCanvas[] gatesClosed;

    private readonly PixelCanvas[] gatesOpen;

    private readonly PixelCanvas[] hedges;

    private readonly PixelCanvas[][] dressed;

    private readonly PixelCanvas[][] sides;

    private readonly PixelCanvas[] posts;

    private readonly Dictionary<string, PixelCanvas> scenery;

    private ManorArt(PixelCanvas houseCanvas, PixelCanvas[] treeCanvases, PixelCanvas[] segmentCanvases, PixelCanvas[] closed, PixelCanvas[] open, int seed)
    {
        RandomNumberGenerator random = ManorPalette.Random(seed + 1000);
        HouseCanvas = houseCanvas;
        trees = treeCanvases;
        segments = segmentCanvases;
        gatesClosed = closed;
        gatesOpen = open;
        // The dressings draw from a stream of their own, so nothing painted before them changes.
        RandomNumberGenerator worn = ManorPalette.Random(seed + 4040);
        dressed = [.. Enumerable.Range(0, 3).Select(level => Enumerable.Range(1, ManorFencePlan.Variants - 1).Select(v => ManorFences.Dressed(level, v, worn)).ToArray())];
        sides = [.. Enumerable.Range(0, 3).Select(level => Enumerable.Range(0, ManorFencePlan.SideVariants).Select(v => ManorFences.Side(level, v, worn)).ToArray())];
        posts = [.. Enumerable.Range(1, ManorFencePlan.PostLooks - 1).Select(look => ManorScenery.FencePost(worn, look))];
        RandomNumberGenerator clippings = ManorPalette.Random(seed + 1100);
        hedges = [.. Enumerable.Range(1, ManorScenery.HedgeLooks - 1).Select(look => ManorScenery.Hedge(clippings, look))];
        scenery = new()
        {
            [nameof(Fountain)] = ManorScenery.Fountain(random),
            [nameof(Statue)] = ManorScenery.Statue(random),
            [nameof(Hedge)] = ManorScenery.Hedge(random),
            [nameof(LampPost)] = ManorScenery.LampPost(random),
            [nameof(FencePost)] = ManorScenery.FencePost(random),
            [nameof(Yard)] = ManorScenery.Yard(random),
            [nameof(Path)] = ManorScenery.Path(random),
            [nameof(GateBroken)] = ManorFences.GateBroken(random),
            [nameof(WatchtowerOverlay)] = ManorOverlays.Watchtower(random),
            [nameof(WorkshopOverlay)] = ManorOverlays.Workshop(random),
            [nameof(GardenOverlay)] = ManorOverlays.Garden(random),
        };
    }

    /// <summary>Gets the size of <see cref="House"/>, known without making its texture so the city can be planned on a worker thread.</summary>
    public Vector2I HouseSize => new(HouseCanvas.Width, HouseCanvas.Height);

    /// <summary>Gets the main mansion facade, 520 by 280, ground line on the bottom row.</summary>
    public Texture2D House => Tex(nameof(House), HouseCanvas);

    /// <summary>Gets the x of the door center in <see cref="House"/>.</summary>
    public int HouseDoorCenterX => ManorHouse.DoorCenterX;

    /// <summary>Gets the width of the double door in <see cref="House"/>.</summary>
    public int HouseDoorWidth => ManorHouse.DoorWidth;

    /// <summary>Gets the gravel forecourt, 560 by 80, with transparent ragged edges.</summary>
    public Texture2D Yard => Tex(nameof(Yard), scenery[nameof(Yard)]);

    /// <summary>Gets the gravel path, 64 wide by 120 tall, whose top end meets the porch steps.</summary>
    public Texture2D Path => Tex(nameof(Path), scenery[nameof(Path)]);

    /// <summary>Gets three tall dark trees (oak 128x160, cypress 56x160, elm 104x150), ground line at the bottom.</summary>
    public Texture2D[] Trees => Tex(nameof(Trees), trees);

    /// <summary>Gets the stone fountain, 72 by 64.</summary>
    public Texture2D Fountain => Tex(nameof(Fountain), scenery[nameof(Fountain)]);

    /// <summary>Gets the winged stone statue on a pedestal, 36 by 76.</summary>
    public Texture2D Statue => Tex(nameof(Statue), scenery[nameof(Statue)]);

    /// <summary>Gets the trimmed hedge, 48 by 34, tiling horizontally.</summary>
    public Texture2D Hedge => Tex(nameof(Hedge), scenery[nameof(Hedge)]);

    /// <summary>Returns a hedge block in one of its shapes, so a row is not one block copied.</summary>
    public Texture2D HedgeLook(int look)
        => look % ManorScenery.HedgeLooks == 0 ? Hedge : Tex(nameof(hedges), hedges)[(look % ManorScenery.HedgeLooks) - 1];

    /// <summary>Gets the dead iron lamp post, 48 by 100, post centered at x 24.</summary>
    public Texture2D LampPost => Tex(nameof(LampPost), scenery[nameof(LampPost)]);

    /// <summary>Gets the stone pillar with a finial, 16 by 64.</summary>
    public Texture2D FencePost => Tex(nameof(FencePost), scenery[nameof(FencePost)]);

    /// <summary>Gets the three fence levels, each 32 by 52 and tiling horizontally: railings, spikes with barbed wire, stone with sandbags.</summary>
    public Texture2D[] FenceSegments => Tex(nameof(FenceSegments), segments);

    /// <summary>Returns a front segment of a fence level in one of the dressings of <see cref="ManorFencePlan.Segments"/>.</summary>
    public Texture2D FenceSegment(int level, int variant)
        => variant == 0 ? FenceSegments[level] : Tex($"dressed{level}_{variant}", dressed[level][variant - 1]);

    /// <summary>Returns a piece of a side run of a fence level, 16 wide, anchored at its foot.</summary>
    public Texture2D FenceSide(int level, int variant)
        => Tex($"side{level}_{variant}", sides[level][variant]);

    /// <summary>Returns a pillar in one of the looks of <see cref="ManorFencePlan.PostLook"/>.</summary>
    public Texture2D FencePostLook(int look)
        => look == 0 ? FencePost : Tex($"post{look}", posts[look - 1]);

    /// <summary>Gets the three closed gate levels (iron, reinforced, fortified), 96 by 64.</summary>
    public Texture2D[] GateClosed => Tex(nameof(GateClosed), gatesClosed);

    /// <summary>Gets the three open gate levels, 96 by 64, leaves swung to the sides.</summary>
    public Texture2D[] GateOpen => Tex(nameof(GateOpen), gatesOpen);

    /// <summary>Gets the smashed gate, 96 by 64.</summary>
    public Texture2D GateBroken => Tex(nameof(GateBroken), scenery[nameof(GateBroken)]);

    /// <summary>Gets the watchtower with a dead searchlight, 64 by 150, ground line at the bottom.</summary>
    public Texture2D WatchtowerOverlay => Tex(nameof(WatchtowerOverlay), scenery[nameof(WatchtowerOverlay)]);

    /// <summary>Gets the lean to workshop with forge, 116 by 84.</summary>
    public Texture2D WorkshopOverlay => Tex(nameof(WorkshopOverlay), scenery[nameof(WorkshopOverlay)]);

    /// <summary>Gets the vegetable garden with a scarecrow, 128 by 56.</summary>
    public Texture2D GardenOverlay => Tex(nameof(GardenOverlay), scenery[nameof(GardenOverlay)]);

    internal PixelCanvas HouseCanvas { get; }

    private Texture2D Tex(string name, PixelCanvas canvas)
    {
        if (!made.TryGetValue(name, out Texture2D? texture))
        {
            texture = canvas.ToTexture();
            made[name] = texture;
        }

        return texture;
    }

    private Texture2D[] Tex(string name, PixelCanvas[] canvases)
    {
        if (!madeArrays.TryGetValue(name, out Texture2D[]? textures))
        {
            textures = [.. canvases.Select((c, i) => Tex($"{name}{i}", c))];
            madeArrays[name] = textures;
        }

        return textures;
    }

    /// <summary>Paints everything deterministically for the given seed. It touches no texture, so it can run on a worker thread; each texture is made the first time it is asked for, on the main thread.</summary>
    public static ManorArt Build(int seed)
    {
        RandomNumberGenerator random = ManorPalette.Random(seed);
        ManorHouse house = ManorHouse.Paint(seed);
        PixelCanvas[] trees = [ManorScenery.Tree(0, random), ManorScenery.Tree(1, random), ManorScenery.Tree(2, random)];
        PixelCanvas[] segments = [ManorFences.Segment(0, random), ManorFences.Segment(1, random), ManorFences.Segment(2, random)];
        PixelCanvas[] closed = [ManorFences.GateClosed(0, random), ManorFences.GateClosed(1, random), ManorFences.GateClosed(2, random)];
        PixelCanvas[] open = [ManorFences.GateOpen(0, random), ManorFences.GateOpen(1, random), ManorFences.GateOpen(2, random)];
        return new ManorArt(house.Canvas, trees, segments, closed, open, seed);
    }
}
