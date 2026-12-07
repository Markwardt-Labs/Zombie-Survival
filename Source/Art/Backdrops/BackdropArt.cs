namespace Markwardt.ZombieSurvival;

/// <summary>Painters for the belt scroll backdrop: the wall behind the street, alleys, the foreground fence, room front walls and doors, and the dead ends of the street.</summary>
public static class BackdropArt
{
    /// <summary>The 128 x 220 weathered brick wall behind and between the building facades. Opaque, tiles horizontally and different seeds also join each other. The bottom row meets the ground.</summary>
    public static PixelCanvas AlleyWall(int seed)
        => BackdropWalls.Wall(seed);

    /// <summary>The 72 x 170 alley opening leading north, away from the street. Transparent around the brick pillars. The bottom row is ground contact.</summary>
    public static PixelCanvas AlleyNorth(int seed)
        => BackdropAlleys.North(seed);

    /// <summary>The 32 x 44 see-through chain link fence tile that tiles horizontally. Tiles whose seed modulo 4 is zero also carry a post. The bottom row is ground contact.</summary>
    public static PixelCanvas FenceTile(int seed)
        => BackdropFences.Tile(seed);

    /// <summary>The 80 x 44 gap in the fence where an alley leads south toward the viewer, with a painted chevron on the floor.</summary>
    public static PixelCanvas FenceGapAlley(int seed)
        => BackdropFences.GapAlley(seed);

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

    /// <summary>The 64 x 230 impassable dead end for the left end of a street strip, made of wrecked cars, barriers and debris. Mirror it for the right end. The bottom row is ground contact and the top is partly transparent.</summary>
    public static PixelCanvas StreetEnd(int seed)
        => BackdropEnds.End(seed);
}
