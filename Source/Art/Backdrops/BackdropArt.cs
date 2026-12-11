namespace Markwardt.ZombieSurvival;

/// <summary>Painters for the belt scroll backdrop: the wall behind the street, alleys, the foreground fence, room front walls and doors.</summary>
public static class BackdropArt
{
    /// <summary>The 128 x 220 weathered brick wall behind and between the building facades. Opaque, tiles horizontally and different seeds also join each other. The bottom row meets the ground.</summary>
    public static PixelCanvas AlleyWall(int seed)
        => BackdropWalls.Wall(seed);

    /// <summary>The 72 x 170 alley opening leading north, away from the street. Transparent around the brick pillars. The bottom row is ground contact.</summary>
    public static PixelCanvas AlleyNorth(int seed)
        => BackdropAlleys.North(seed);

    /// <summary>A 32 x 44 see-through piece of the barrier along the front of a street, which joins its neighbours of the same style. The bottom row is ground contact.</summary>
    public static PixelCanvas FenceTile(BarrierStyle style, int variant, bool post)
        => BackdropFences.Tile(style, variant, post);

    /// <summary>The 80 x 44 gap in the barrier where an alley leads south toward the viewer, with a painted chevron on the floor.</summary>
    public static PixelCanvas FenceGapAlley(int seed, BarrierStyle barrier = BarrierStyle.ChainLink)
        => BackdropFences.GapAlley(seed, barrier);

    /// <summary>The 64 x 44 low brick wall section holding a wooden service gate, with the same height and ground contact as the fence.</summary>
    public static PixelCanvas FenceGapService(int seed)
        => BackdropFences.GapService(seed);

    /// <summary>The 32 x 14 cutaway cap and face of a room's front wall seen from slightly above. Tiles horizontally.</summary>
    public static PixelCanvas FrontWallStrip(int seed)
        => BackdropDoors.Strip(seed);

    /// <summary>The 48 x 28 door in the front wall seen from inside the room. Its bottom 14 rows line up with the front wall strip.</summary>
    public static PixelCanvas FrontDoor(bool open)
        => BackdropDoors.Front(open);

    /// <summary>The 22 x 76 door of a room's left wall seen edge-on and foreshortened. Mirror it for the right wall. The bottom row is ground contact.</summary>
    public static PixelCanvas SideDoor(bool open)
        => BackdropDoors.Side(open);
}
