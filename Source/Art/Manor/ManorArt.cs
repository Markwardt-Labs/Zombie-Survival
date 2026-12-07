namespace Markwardt.ZombieSurvival;

/// <summary>The exterior art of the manor estate: the mansion facade, its grounds, fences, gates and upgrade overlays, all painted at run time.</summary>
public sealed class ManorArt
{
    private ManorArt(PixelCanvas houseCanvas, PixelCanvas[] treeCanvases, PixelCanvas[] segments, PixelCanvas[] gatesClosed, PixelCanvas[] gatesOpen, ManorHouse house, int seed)
    {
        RandomNumberGenerator random = ManorPalette.Random(seed + 1000);
        HouseCanvas = houseCanvas;
        House = houseCanvas.ToTexture();
        Trees = [.. treeCanvases.Select(t => t.ToTexture())];
        FenceSegments = [.. segments.Select(t => t.ToTexture())];
        GateClosed = [.. gatesClosed.Select(t => t.ToTexture())];
        GateOpen = [.. gatesOpen.Select(t => t.ToTexture())];
        Fountain = ManorScenery.Fountain(random).ToTexture();
        Statue = ManorScenery.Statue(random).ToTexture();
        Hedge = ManorScenery.Hedge(random).ToTexture();
        LampPost = ManorScenery.LampPost(random).ToTexture();
        FencePost = ManorScenery.FencePost(random).ToTexture();
        Yard = ManorScenery.Yard(random).ToTexture();
        Path = ManorScenery.Path(random).ToTexture();
        GateBroken = ManorFences.GateBroken(random).ToTexture();
        WatchtowerOverlay = ManorOverlays.Watchtower(random).ToTexture();
        WorkshopOverlay = ManorOverlays.Workshop(random).ToTexture();
        GardenOverlay = ManorOverlays.Garden(random).ToTexture();
        FloodlightGlow = ManorOverlays.Glow(house).ToTexture();
    }

    /// <summary>Gets the main mansion facade, 520 by 280, ground line on the bottom row.</summary>
    public Texture2D House { get; }

    /// <summary>Gets the x of the door center in <see cref="House"/>.</summary>
    public int HouseDoorCenterX => ManorHouse.DoorCenterX;

    /// <summary>Gets the width of the double door in <see cref="House"/>.</summary>
    public int HouseDoorWidth => ManorHouse.DoorWidth;

    /// <summary>Gets the gravel forecourt, 560 by 80, with transparent ragged edges.</summary>
    public Texture2D Yard { get; }

    /// <summary>Gets the gravel path, 64 wide by 120 tall, whose top end meets the porch steps.</summary>
    public Texture2D Path { get; }

    /// <summary>Gets three tall dark trees (oak 128x160, cypress 56x160, elm 104x150), ground line at the bottom.</summary>
    public Texture2D[] Trees { get; }

    /// <summary>Gets the stone fountain, 72 by 64.</summary>
    public Texture2D Fountain { get; }

    /// <summary>Gets the winged stone statue on a pedestal, 36 by 76.</summary>
    public Texture2D Statue { get; }

    /// <summary>Gets the trimmed hedge, 48 by 34, tiling horizontally.</summary>
    public Texture2D Hedge { get; }

    /// <summary>Gets the iron lamp post with a warm glow, 48 by 100, post centered at x 24.</summary>
    public Texture2D LampPost { get; }

    /// <summary>Gets the stone pillar with a finial, 16 by 64.</summary>
    public Texture2D FencePost { get; }

    /// <summary>Gets the three fence levels, each 32 by 52 and tiling horizontally: railings, spikes with barbed wire, stone with sandbags.</summary>
    public Texture2D[] FenceSegments { get; }

    /// <summary>Gets the three closed gate levels (iron, reinforced, fortified), 96 by 64.</summary>
    public Texture2D[] GateClosed { get; }

    /// <summary>Gets the three open gate levels, 96 by 64, leaves swung to the sides.</summary>
    public Texture2D[] GateOpen { get; }

    /// <summary>Gets the smashed gate, 96 by 64.</summary>
    public Texture2D GateBroken { get; }

    /// <summary>Gets the watchtower with a searchlight, 64 by 150, ground line at the bottom.</summary>
    public Texture2D WatchtowerOverlay { get; }

    /// <summary>Gets the lean to workshop with forge, 116 by 84.</summary>
    public Texture2D WorkshopOverlay { get; }

    /// <summary>Gets the vegetable garden with a scarecrow, 128 by 56.</summary>
    public Texture2D GardenOverlay { get; }

    /// <summary>Gets a translucent dithered warm glow, 520 by 280, to lay over <see cref="House"/>.</summary>
    public Texture2D FloodlightGlow { get; }

    /// <summary>Gets optional pickups (none).</summary>
    public Texture2D[] Pickups { get; } = [];

    internal PixelCanvas HouseCanvas { get; }

    /// <summary>Paints everything deterministically for the given seed.</summary>
    public static ManorArt Build(int seed)
    {
        RandomNumberGenerator random = ManorPalette.Random(seed);
        ManorHouse house = ManorHouse.Paint(seed);
        PixelCanvas[] trees = [ManorScenery.Tree(0, random), ManorScenery.Tree(1, random), ManorScenery.Tree(2, random)];
        PixelCanvas[] segments = [ManorFences.Segment(0, random), ManorFences.Segment(1, random), ManorFences.Segment(2, random)];
        PixelCanvas[] closed = [ManorFences.GateClosed(0, random), ManorFences.GateClosed(1, random), ManorFences.GateClosed(2, random)];
        PixelCanvas[] open = [ManorFences.GateOpen(0, random), ManorFences.GateOpen(1, random), ManorFences.GateOpen(2, random)];
        return new ManorArt(house.Canvas, trees, segments, closed, open, house, seed);
    }
}
