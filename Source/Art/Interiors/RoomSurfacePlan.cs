namespace Markwardt.ZombieSurvival;

/// <summary>How a floor tile is laid, which says what may vary over it.</summary>
public enum FloorGrain
{
    /// <summary>Boards in rows, one board a unit high.</summary>
    Planks,

    /// <summary>Square blocks of wood a unit wide.</summary>
    Blocks,

    /// <summary>Square tiles or flags a unit wide.</summary>
    Tiles,

    /// <summary>Carpet.</summary>
    Carpet,

    /// <summary>One sheet, such as linoleum.</summary>
    Sheet,

    /// <summary>Poured stone: concrete, bare or painted.</summary>
    Stone,

    /// <summary>A pattern that is not on a square grid.</summary>
    Pattern,
}

/// <summary>What a back wall is faced with.</summary>
public enum WallGrain
{
    /// <summary>Wallpaper, hung in drops.</summary>
    Paper,

    /// <summary>Plaster or concrete.</summary>
    Plaster,

    /// <summary>Wooden panels a unit wide.</summary>
    Panel,

    /// <summary>Square tiles a unit wide.</summary>
    Tile,

    /// <summary>Courses of brick.</summary>
    Brick,

    /// <summary>Courses of building block.</summary>
    Block,

    /// <summary>Sheet or plate metal.</summary>
    Metal,

    /// <summary>Anything else, such as rough stone.</summary>
    Rough,
}

/// <summary>The floor of one room as the details see it.</summary>
/// <param name="Grain">How it is laid.</param>
/// <param name="Unit">The height of a board or the width of a tile in pixels.</param>
public readonly record struct FloorSurface(FloorGrain Grain, int Unit);

/// <summary>The back wall of one room as the details see it: one facing above <paramref name="Split"/> and another below it.</summary>
/// <param name="Upper">The facing of the upper wall.</param>
/// <param name="Lower">The facing of the lower wall, the same as the upper one for a wall of one facing.</param>
/// <param name="Split">The y where the lower facing starts.</param>
/// <param name="Unit">The width of a tile or panel.</param>
public readonly record struct WallSurface(WallGrain Upper, WallGrain Lower, int Split, int Unit);

/// <summary>The kinds of detail laid over the repeating tiles of a floor or a wall.</summary>
public enum SurfaceDetailKind
{
    /// <summary>One board of its own tone and length, with the joint at its left end.</summary>
    Plank,

    /// <summary>A board broken out, with the dark under it.</summary>
    PlankGap,

    /// <summary>One tile or block of another tone.</summary>
    Tile,

    /// <summary>A cracked tile.</summary>
    TileCrack,

    /// <summary>A tile with a corner broken off.</summary>
    TileChip,

    /// <summary>A tile that is gone.</summary>
    TileGone,

    /// <summary>A wide, faint patch of lighter or darker ground.</summary>
    Blotch,

    /// <summary>Ground walked pale in front of a door.</summary>
    Wear,

    /// <summary>Carpet worn down to its backing.</summary>
    Threadbare,

    /// <summary>Linoleum torn open.</summary>
    Torn,

    /// <summary>A joint in poured stone.</summary>
    Seam,

    /// <summary>Dirt gathered along the foot of the back wall.</summary>
    EdgeDirt,

    /// <summary>A drop of wallpaper or a board of a panelled wall of its own shade.</summary>
    Drop,

    /// <summary>The pale square where a picture hung.</summary>
    PictureGhost,

    /// <summary>Damp risen from the foot of a wall.</summary>
    TideMark,

    /// <summary>A scuff on a wall.</summary>
    Scuff,

    /// <summary>One brick or block of another shade.</summary>
    Brick,

    /// <summary>A tile gone from a wall, with the old mortar behind.</summary>
    WallTileGone,

    /// <summary>Rust run down metal.</summary>
    Rust,
}

/// <summary>One detail over a floor or a wall, in room coordinates.</summary>
/// <param name="Kind">What it is.</param>
/// <param name="Area">The rectangle it fills.</param>
/// <param name="Tone">How much lighter (above zero) or darker (below zero) it is.</param>
/// <param name="Seed">The seed of its shape.</param>
public readonly record struct SurfaceDetail(SurfaceDetailKind Kind, Rect2 Area, float Tone, int Seed);

/// <summary>The pure, seeded plan of what breaks up the repeating tiles of a room: boards of their own lengths and tones, odd and broken tiles, worn paths from the doors, faded and damp walls. More of it, and the damage, come with the ruin of the building. Only paint, from the seed of the room, so every peer sees the same.</summary>
public static class RoomSurfacePlan
{
    private static readonly float[] boardTones = [-0.17f, -0.11f, -0.06f, -0.03f, 0f, 0f, 0.04f, 0.08f];

    private static readonly float[] tileTones = [-0.14f, -0.09f, -0.05f, 0.06f, 0.09f];

    /// <summary>The area of the floor of a room that is drawn, which for a front room runs under the front wall.</summary>
    public static Rect2 FloorArea(RoomSection section, float floorEnd)
        => new(section.X0, section.Y0, section.Width, section.Depth + (section.Y1 >= floorEnd - 0.5f ? 4f : 0f));

    /// <summary>Returns whether a detail is damage or an odd shape that must stay clear of the marks already on the floor.</summary>
    public static bool IsConspicuous(SurfaceDetailKind kind)
        => kind is SurfaceDetailKind.PlankGap or SurfaceDetailKind.TileCrack or SurfaceDetailKind.TileChip or SurfaceDetailKind.TileGone or SurfaceDetailKind.Torn or SurfaceDetailKind.Threadbare or SurfaceDetailKind.PictureGhost or SurfaceDetailKind.WallTileGone;

    /// <summary>Returns the details of the floor of a room, from the back to the front in the order they are painted.</summary>
    /// <param name="area">The drawn floor, from <see cref="FloorArea"/>; the grid of the tiles starts at its corner.</param>
    /// <param name="surface">How the floor is laid.</param>
    /// <param name="seed">The seed of the room.</param>
    /// <param name="ruin">The ruin of the building, from 0 to 3.</param>
    /// <param name="doors">The middle of every door into the floor.</param>
    /// <param name="taken">What already lies on the floor, which damage keeps clear of.</param>
    public static IReadOnlyList<SurfaceDetail> Floor(Rect2 area, FloorSurface surface, int seed, int ruin, IReadOnlyList<Vector2> doors, IReadOnlyList<Rect2> taken)
    {
        List<SurfaceDetail> details = [];
        if (area.Size.X < 40f || area.Size.Y < 24f)
        {
            return details;
        }

        SeededRandom random = SeededRandom.From(seed, 9811);

        // How big the room is, in screens of floor, so the same density suits a closet and a hall.
        float size = area.Size.X * area.Size.Y / (320f * 180f);
        int Count(float perScreen)
            => (int)MathF.Floor((perScreen * size) + random.Float());

        void Add(SurfaceDetailKind kind, Rect2 rect, float tone)
        {
            Rect2 clipped = rect.Intersection(area);
            if (clipped.Size.X >= 1f && clipped.Size.Y >= 1f && !(IsConspicuous(kind) && taken.Any(t => t.Grow(3f).Intersects(clipped))))
            {
                details.Add(new SurfaceDetail(kind, clipped, tone, random.Int(1, 1000000)));
            }
        }

        // A spot on the grid of the tiles, with the whole tile on the floor.
        Rect2 Cell(int unit)
        {
            int columns = Math.Max(1, (int)(area.Size.X / unit));
            int rows = Math.Max(1, (int)(area.Size.Y / unit));
            return new Rect2(area.Position.X + (random.Int(0, columns) * unit), area.Position.Y + (random.Int(0, rows) * unit), unit, unit);
        }

        Rect2 Spot(float width, float height)
            => new(MathF.Floor(area.Position.X + (random.Float() * Math.Max(0f, area.Size.X - width))), MathF.Floor(area.Position.Y + (random.Float() * Math.Max(0f, area.Size.Y - height))), width, height);

        if (surface.Grain == FloorGrain.Planks)
        {
            int unit = Math.Max(4, surface.Unit);
            float stretch = unit >= 16 ? 1.4f : (unit <= 4 ? 1.8f : 1f);
            for (float y = area.Position.Y; y < area.End.Y; y += unit)
            {
                for (float x = area.Position.X - MathF.Floor(random.Range(0f, 60f)); x < area.End.X;)
                {
                    float length = MathF.Floor(random.Range(24f, 92f) * stretch);

                    // The bottom row of a board is its seam, which the tile paints.
                    Add(SurfaceDetailKind.Plank, new Rect2(x, y, length, unit - 1f), random.Pick(boardTones));
                    x += length;
                }
            }

            for (int i = Count(ruin >= 2 ? ruin - 1f : 0f); i > 0; i--)
            {
                Rect2 spot = Spot(random.Int(14, 34), unit - 1f);
                float row = area.Position.Y + (MathF.Floor((spot.Position.Y - area.Position.Y) / unit) * unit);
                Add(SurfaceDetailKind.PlankGap, new Rect2(spot.Position.X, row, spot.Size.X, unit - 1f), 0f);
            }
        }
        else if (surface.Grain is FloorGrain.Blocks or FloorGrain.Tiles)
        {
            // Mosaic is already mixed tile by tile, so its shades fall on blocks of four.
            int unit = Math.Max(8, surface.Unit);
            float cells = area.Size.X * area.Size.Y / (unit * unit);
            for (int i = (int)(cells * (surface.Grain == FloorGrain.Blocks ? 0.22f : 0.11f)); i > 0; i--)
            {
                Add(SurfaceDetailKind.Tile, Cell(unit), random.Pick(tileTones));
            }

            if (surface.Grain == FloorGrain.Tiles)
            {
                for (int i = Count(ruin * 1.6f); i > 0; i--)
                {
                    Add(SurfaceDetailKind.TileCrack, Cell(unit), 0f);
                }

                for (int i = Count(ruin * 1.2f); i > 0; i--)
                {
                    Add(SurfaceDetailKind.TileChip, Cell(unit), 0f);
                }

                for (int i = Count(ruin >= 2 ? (ruin - 1) * 1.3f : 0f); i > 0; i--)
                {
                    Add(SurfaceDetailKind.TileGone, Cell(unit), 0f);
                }
            }
        }
        else if (surface.Grain == FloorGrain.Carpet)
        {
            for (int i = Count(ruin * 0.9f); i > 0; i--)
            {
                Add(SurfaceDetailKind.Threadbare, Spot(random.Int(22, 40), random.Int(10, 18)), 0f);
            }
        }
        else if (surface.Grain == FloorGrain.Sheet)
        {
            for (int i = Count(ruin * 0.8f); i > 0; i--)
            {
                Add(SurfaceDetailKind.Torn, Spot(random.Int(16, 32), random.Int(8, 15)), 0f);
            }
        }
        else if (surface.Grain == FloorGrain.Stone)
        {
            for (float x = area.Position.X + MathF.Floor(random.Range(40f, 130f)); x < area.End.X - 20f; x += MathF.Floor(random.Range(96f, 160f)))
            {
                Add(SurfaceDetailKind.Seam, new Rect2(x, area.Position.Y, 2f, area.Size.Y), 0f);
            }
        }

        for (int i = Math.Max(2, Count(4f + ruin)); i > 0; i--)
        {
            Add(SurfaceDetailKind.Blotch, Spot(random.Int(40, 120), random.Int(18, 52)), random.Chance(0.7f) ? -random.Range(0.07f, 0.12f) : random.Range(0.03f, 0.055f));
        }

        foreach (Vector2 door in doors.Where(d => area.Grow(10f).HasPoint(d)))
        {
            Add(SurfaceDetailKind.Wear, new Rect2(door.X - 34f, door.Y - 20f, 68f, 40f), 0.09f);
        }

        // Dirt along the foot of the back wall, only where the floor meets one.
        if (area.Position.Y <= ZoneInfo.FloorTop + 0.5f)
        {
            for (float x = area.Position.X + random.Range(0f, 30f); x < area.End.X;)
            {
                float length = MathF.Floor(random.Range(30f, 90f));
                if (random.Chance(0.35f + (0.2f * ruin)))
                {
                    Add(SurfaceDetailKind.EdgeDirt, new Rect2(MathF.Floor(x), area.Position.Y, length, random.Int(5, 8 + (ruin * 2))), -0.22f);
                }

                x += length + random.Range(0f, 36f);
            }
        }

        return details;
    }

    /// <summary>Returns the details of the back wall of a room.</summary>
    /// <param name="left">Left edge of the room, where the tiles of the wall start.</param>
    /// <param name="right">Right edge of the room.</param>
    /// <param name="surface">What the wall is faced with.</param>
    /// <param name="seed">The seed of the room.</param>
    /// <param name="ruin">The ruin of the building, from 0 to 3.</param>
    /// <param name="damp">Whether the place is damp.</param>
    /// <param name="taken">Windows, doors and what hangs on the wall.</param>
    public static IReadOnlyList<SurfaceDetail> Wall(float left, float right, WallSurface surface, int seed, int ruin, bool damp, IReadOnlyList<Rect2> taken)
    {
        List<SurfaceDetail> details = [];
        float width = right - left;
        if (width < 40f)
        {
            return details;
        }

        SeededRandom random = SeededRandom.From(seed, 9812);
        float size = width / 320f;
        int Count(float perScreen)
            => (int)MathF.Floor((perScreen * size) + random.Float());

        // Between the crown moulding and the baseboard.
        Rect2 wall = new(left, 7f, width, ZoneInfo.WallHeight - 13f);

        void Add(SurfaceDetailKind kind, Rect2 rect, float tone)
        {
            Rect2 clipped = rect.Intersection(wall);
            if (clipped.Size.X >= 1f && clipped.Size.Y >= 1f && !(IsConspicuous(kind) && taken.Any(t => t.Grow(3f).Intersects(clipped))))
            {
                details.Add(new SurfaceDetail(kind, clipped, tone, random.Int(1, 1000000)));
            }
        }

        void Facing(WallGrain grain, float top, float bottom)
        {
            if (bottom - top < 8f)
            {
                return;
            }

            int unit = Math.Max(4, surface.Unit);
            switch (grain)
            {
                case WallGrain.Paper:
                    for (float x = left; x < right;)
                    {
                        float drop = random.Int(3, 7) * 8f;
                        Add(SurfaceDetailKind.Drop, new Rect2(x, top, drop, bottom - top), random.Chance(0.5f) ? 0f : random.Range(-0.09f, 0.06f));
                        x += drop;
                    }

                    for (int i = Count(bottom >= 40f ? 1.3f : 0f); i > 0; i--)
                    {
                        float w = random.Int(14, 26);
                        Add(SurfaceDetailKind.PictureGhost, new Rect2(MathF.Floor(left + 16f + (random.Float() * Math.Max(0f, width - 32f - w))), random.Int(20, 34), w, random.Int(14, 22)), 0.13f);
                    }

                    break;
                case WallGrain.Panel:
                    for (float x = left; x < right; x += unit)
                    {
                        if (random.Chance(0.4f))
                        {
                            Add(SurfaceDetailKind.Drop, new Rect2(x, top, unit, bottom - top), random.Pick(boardTones));
                        }
                    }

                    break;
                case WallGrain.Tile:
                    for (int i = (int)(width * (bottom - top) / (unit * unit) * 0.07f); i > 0; i--)
                    {
                        Add(SurfaceDetailKind.Tile, new Rect2(left + (random.Int(0, (int)(width / unit)) * unit), top + (random.Int(0, (int)((bottom - top) / unit)) * unit), unit, unit), random.Pick(tileTones));
                    }

                    for (int i = Count(ruin * 2f); i > 0; i--)
                    {
                        Add(SurfaceDetailKind.WallTileGone, new Rect2(left + (random.Int(0, (int)(width / unit)) * unit), top + (random.Int(0, (int)((bottom - top) / unit)) * unit), unit, unit), 0f);
                    }

                    break;
                case WallGrain.Brick or WallGrain.Block:
                    int course = grain == WallGrain.Brick ? 4 : 8;
                    int brick = course * 2;
                    int courses = (int)((bottom - top) / course);
                    for (int i = (int)(width * (bottom - top) / (course * brick) * 0.07f); i > 0; i--)
                    {
                        // Courses are counted from the top of the painted wall, and every other one is set half a brick along.
                        int row = random.Int(0, courses);
                        float shift = row % 2 * course;
                        Add(SurfaceDetailKind.Brick, new Rect2(left + shift + (random.Int(0, (int)(width / brick)) * brick), top + (row * course), brick, course), random.Pick(tileTones));
                    }

                    break;
                case WallGrain.Metal:
                    for (int i = Count(2f + (ruin * 1.5f)); i > 0; i--)
                    {
                        Add(SurfaceDetailKind.Rust, new Rect2(MathF.Floor(left + (random.Float() * width)), top + random.Int(0, 24), random.Int(2, 6), random.Int(16, 52)), 0f);
                    }

                    break;
            }
        }

        float split = Math.Clamp(surface.Split, 6, ZoneInfo.WallHeight - 6);
        if (surface.Upper == surface.Lower)
        {
            Facing(surface.Upper, 6f, ZoneInfo.WallHeight - 6f);
        }
        else
        {
            Facing(surface.Upper, 6f, split);
            Facing(surface.Lower, split, ZoneInfo.WallHeight - 6f);
        }

        for (int i = Math.Max(1, Count(2f + ruin)); i > 0; i--)
        {
            float w = random.Int(36, 110);
            Add(SurfaceDetailKind.Blotch, new Rect2(MathF.Floor(left + (random.Float() * Math.Max(0f, width - w))), random.Int(8, 56), w, random.Int(20, 52)), random.Chance(0.65f) ? -random.Range(0.045f, 0.085f) : random.Range(0.03f, 0.06f));
        }

        for (int i = Count(1f + ruin); i > 0; i--)
        {
            Add(SurfaceDetailKind.Scuff, new Rect2(MathF.Floor(left + (random.Float() * width)), random.Int(66, 86), random.Int(5, 14), 2f), -0.18f);
        }

        if (ruin >= 2 || damp)
        {
            for (float x = left + random.Range(0f, 80f); x < right;)
            {
                float length = MathF.Floor(random.Range(36f, 100f));
                if (random.Chance(damp ? 0.7f : 0.4f))
                {
                    float height = random.Int(9, 20);
                    Add(SurfaceDetailKind.TideMark, new Rect2(MathF.Floor(x), ZoneInfo.WallHeight - 6f - height, length, height), -0.2f);
                }

                x += length + random.Range(10f, 70f);
            }
        }

        return details;
    }
}
