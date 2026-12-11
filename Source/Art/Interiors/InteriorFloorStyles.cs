namespace Markwardt.ZombieSurvival;

/// <summary>Paints the 32 x 32 floor tile of a room from its <see cref="SurfaceLook"/>: hardwood in several tones and plank widths, parquet, chevron, carpet, linoleum, checker and plain tile, mosaic, concrete, painted concrete, flagstone and marble, plus cracks, stains and the weathering of the district.</summary>
internal static class InteriorFloorStyles
{
    private enum Treatment
    {
        Boards,
        WideBoards,
        NarrowBoards,
        Parquet,
        Chevron,
        Carpet,
        Linoleum,
        Checker,
        BigChecker,
        Tile,
        Mosaic,
        Concrete,
        Painted,
        Slabs,
        Marble,
        Herringbone,
        Diamond,
        Hexagons,
        Terrazzo,
        BorderCarpet,
        PlaidCarpet,
        Pavers,
        Octagons,
        DiagonalPlanks,
        BasketWeave,
        Studs,
    }

    private static readonly int[] pavers = [0x8a5a48, 0x7a4a40, 0x9a6a50, 0x6a5a52, 0x7a6a5a];

    private static readonly int[] terrazzoChips = [0x6a5a50, 0x8a7a6a, 0x4a5a60, 0x9a4a40, 0x5a6a52, 0xb0a490];

    private static readonly int[] woods = [0x8a6a48, 0x9a7a56, 0x7a5a40, 0xa88a60, 0x5a3e2c, 0x6a4a34, 0x4a3426, 0x76503a];

    private static readonly int[] carpets = [0x7a6a5a, 0x5a6a6a, 0x6a5a70, 0x586470, 0x6a4a4a, 0x4a6a52, 0x8a7a5a, 0x5a4a58, 0x70504a, 0x3e4a5a];

    private static readonly int[] linoleums = [0xa8a08a, 0x8a9a94, 0xa89a7a, 0x9a8a8a, 0x7a8aa0, 0xb0a890, 0x8a9a7a, 0xa0907a];

    private static readonly int[][] checkers =
    [
        [0xb4b0a0, 0x6a7a8a],
        [0xa8a494, 0x4a4a50],
        [0xa0aca4, 0x7a4a44],
        [0xe0dcd0, 0x2e2e34],
        [0xc8b8a0, 0x8a4a40],
        [0xb8c4b0, 0x5a7a5a],
        [0xc0c0b8, 0x5a6a8a],
        [0xd0c8a8, 0x7a5a3a],
    ];

    private static readonly int[] tiles = [0x9aa4a8, 0xa8b4ac, 0xa89e84, 0xc0c4c0, 0x8ab0b0, 0xb8b0a0, 0x9ab0a0, 0xc8c0a8];

    private static readonly int[] concretes = [0x7e7e80, 0x6a6e74, 0x8a8a86, 0x727a78, 0x908e88, 0x5e6064];

    private static readonly int[] paints = [0x5a7a66, 0x7a5a52, 0x5a6a86, 0x8a8454, 0x6a6a6e, 0x4e6a6a];

    private static readonly int[] slabs = [0x7a7478, 0x8a8478, 0x6a7070, 0x867c72];

    private static readonly int[][] marbles =
    [
        [0xd8d4c8, 0x3a4a44],
        [0xd0ccd0, 0x4a3a3a],
        [0xe0dcd0, 0x20202a],
        [0xc8c4b8, 0x6a6460],
    ];

    private static readonly Treatment[] homeFloors = [Treatment.Boards, Treatment.WideBoards, Treatment.NarrowBoards, Treatment.Carpet, Treatment.Parquet, Treatment.Chevron, Treatment.Linoleum, Treatment.Carpet];

    private static readonly Treatment[] shopFloors = [Treatment.Linoleum, Treatment.Checker, Treatment.Tile, Treatment.Boards, Treatment.Concrete, Treatment.BigChecker];

    private static readonly Treatment[] workFloors = [Treatment.Carpet, Treatment.Tile, Treatment.Marble, Treatment.Linoleum, Treatment.Parquet, Treatment.Carpet];

    private static readonly Treatment[] industryFloors = [Treatment.Concrete, Treatment.Painted, Treatment.Concrete, Treatment.Boards, Treatment.Slabs, Treatment.Painted];

    private static readonly Treatment[] civicFloors = [Treatment.Linoleum, Treatment.Tile, Treatment.Carpet, Treatment.Boards, Treatment.Parquet, Treatment.Checker];

    public static PixelCanvas Floor(RoomType room, SurfaceLook look)
    {
        PixelCanvas c = new(32, 32);
        int key = InteriorSurfaces.Mix((int)room, InteriorSurfaces.Mix(look.Floor, ((int)look.Group * 8) + (int)look.Wear));
        RandomNumberGenerator r = InteriorPalette.Random(key, 53);
        Treatment[] options = Options(room, look.Group);
        Treatment treatment = TreatmentOf(room, look.Group, look.Floor);
        int pal = ((look.Floor / options.Length) + look.Floor + (int)look.Group) % 16;
        bool dark = room is RoomType.Bar or RoomType.Library or RoomType.Sanctuary;
        switch (treatment)
        {
            case Treatment.Boards:
                Boards(c, r, Wood(pal, dark), 8);
                break;
            case Treatment.WideBoards:
                Boards(c, r, Wood(pal, dark), 16);
                break;
            case Treatment.NarrowBoards:
                Boards(c, r, Wood(pal, dark), 4);
                break;
            case Treatment.Parquet:
                Parquet(c, r, Wood(pal, dark));
                break;
            case Treatment.Chevron:
                Chevron(c, r, Wood(pal, dark));
                break;
            case Treatment.Carpet:
                Carpet(c, r, InteriorPalette.Hex(carpets[pal % carpets.Length]), look.Floor % 3);
                break;
            case Treatment.Linoleum:
                Linoleum(c, r, InteriorPalette.Hex(linoleums[pal % linoleums.Length]), look.Floor % 2 == 0);
                break;
            case Treatment.Checker:
                Checker(c, r, checkers[pal % checkers.Length], 8);
                break;
            case Treatment.BigChecker:
                Checker(c, r, checkers[(pal + 3) % checkers.Length], 16);
                break;
            case Treatment.Tile:
                Tile(c, r, InteriorPalette.Hex(tiles[pal % tiles.Length]), 16);
                break;
            case Treatment.Mosaic:
                Mosaic(c, r, InteriorPalette.Hex(tiles[pal % tiles.Length]));
                break;
            case Treatment.Concrete:
                Concrete(c, r, InteriorPalette.Hex(concretes[pal % concretes.Length]), room);
                break;
            case Treatment.Painted:
                Concrete(c, r, InteriorPalette.Hex(paints[pal % paints.Length]), room);
                Worn(c, r, InteriorPalette.Hex(concretes[pal % concretes.Length]));
                break;
            case Treatment.Slabs:
                Slabs(c, r, InteriorPalette.Hex(slabs[pal % slabs.Length]));
                break;
            case Treatment.Herringbone:
                InteriorFloorExtras.Herringbone(c, r, Wood(pal, dark));
                break;
            case Treatment.Diamond:
                InteriorFloorExtras.Diamond(c, r, InteriorPalette.Hex(checkers[pal % checkers.Length][0]), InteriorPalette.Hex(checkers[pal % checkers.Length][1]));
                break;
            case Treatment.Hexagons:
                InteriorFloorExtras.Hexagons(c, r, InteriorPalette.Hex(tiles[pal % tiles.Length]));
                break;
            case Treatment.Terrazzo:
                InteriorFloorExtras.Terrazzo(c, r, InteriorPalette.Hex(tiles[pal % tiles.Length]).Highlighted(0.1f), [InteriorPalette.Hex(terrazzoChips[pal % terrazzoChips.Length]), InteriorPalette.Hex(terrazzoChips[(pal + 2) % terrazzoChips.Length]), InteriorPalette.Hex(terrazzoChips[(pal + 3) % terrazzoChips.Length])]);
                break;
            case Treatment.BorderCarpet or Treatment.PlaidCarpet:
                InteriorFloorExtras.BorderCarpet(c, r, InteriorPalette.Hex(carpets[pal % carpets.Length]), InteriorPalette.Hex(carpets[(pal + 4) % carpets.Length]).Highlighted(0.22f), treatment == Treatment.PlaidCarpet);
                break;
            case Treatment.Pavers:
                InteriorFloorExtras.Pavers(c, r, InteriorPalette.Hex(pavers[pal % pavers.Length]));
                break;
            case Treatment.Octagons:
                InteriorFloorExtras.Octagons(c, r, InteriorPalette.Hex(tiles[pal % tiles.Length]), InteriorPalette.Hex(checkers[pal % checkers.Length][1]));
                break;
            case Treatment.DiagonalPlanks:
                InteriorFloorExtras.DiagonalPlanks(c, r, Wood(pal, dark));
                break;
            case Treatment.BasketWeave:
                InteriorFloorExtras.BasketWeave(c, r, Wood(pal, dark));
                break;
            case Treatment.Studs:
                InteriorFloorExtras.Studs(c, r, InteriorPalette.Hex(0x3e4046).Mixed(InteriorPalette.Hex(paints[pal % paints.Length]), 0.25f));
                break;
            default:
                Marble(c, r, marbles[pal % marbles.Length]);
                break;
        }

        Marks(c, r, treatment);
        ApplyWear(c, look.Wear, r);
        return c;
    }

    /// <summary>Returns how the floor of a room is laid, for the details drawn over its tiles.</summary>
    internal static FloorSurface Surface(RoomType room, SurfaceLook look)
        => TreatmentOf(room, look.Group, look.Floor) switch
        {
            Treatment.Boards => new(FloorGrain.Planks, 8),
            Treatment.WideBoards => new(FloorGrain.Planks, 16),
            Treatment.NarrowBoards => new(FloorGrain.Planks, 4),
            Treatment.Parquet or Treatment.BasketWeave => new(FloorGrain.Blocks, 8),
            Treatment.Carpet or Treatment.BorderCarpet or Treatment.PlaidCarpet => new(FloorGrain.Carpet, 32),
            Treatment.Linoleum => new(FloorGrain.Sheet, 32),
            Treatment.Checker => new(FloorGrain.Tiles, 8),
            Treatment.BigChecker or Treatment.Tile or Treatment.Slabs or Treatment.Marble => new(FloorGrain.Tiles, 16),
            Treatment.Mosaic => new(FloorGrain.Tiles, 4),
            Treatment.Concrete or Treatment.Painted => new(FloorGrain.Stone, 32),
            Treatment.Herringbone => new(FloorGrain.Pattern, 32, FloorPattern.Herringbone),
            Treatment.Chevron => new(FloorGrain.Pattern, 32, FloorPattern.Chevron),
            Treatment.DiagonalPlanks => new(FloorGrain.Pattern, 32, FloorPattern.Diagonal),
            Treatment.Hexagons => new(FloorGrain.Pattern, 32, FloorPattern.Hexagon),
            Treatment.Diamond => new(FloorGrain.Pattern, 32, FloorPattern.Diamond),
            Treatment.Octagons => new(FloorGrain.Pattern, 32, FloorPattern.Octagon),
            Treatment.Pavers => new(FloorGrain.Pattern, 32, FloorPattern.Paver),
            _ => new(FloorGrain.Pattern, 32),
        };

    /// <summary>Returns the treatment of a variant, for tests and the gallery.</summary>
    internal static string Describe(RoomType room, SurfaceGroup group, int variant)
    {
        Treatment[] options = Options(room, group);
        return $"{TreatmentOf(room, group, variant)}:{((variant / options.Length) + variant + (int)group) % 16}";
    }

    private static Treatment TreatmentOf(RoomType room, SurfaceGroup group, int variant)
    {
        if (variant < InteriorSurfaces.BaseVariants)
        {
            Treatment[] options = Options(room, group);
            return options[variant % options.Length];
        }

        Treatment[] extra = ExtraOptions(room, group);
        return extra[(variant - InteriorSurfaces.BaseVariants) % extra.Length];
    }

    private static Treatment[] ExtraOptions(RoomType room, SurfaceGroup group)
        => room switch
        {
            RoomType.Kitchen => [Treatment.Hexagons, Treatment.Diamond, Treatment.Pavers, Treatment.Terrazzo, Treatment.Octagons, Treatment.Herringbone],
            RoomType.Laundry => [Treatment.Hexagons, Treatment.Studs, Treatment.Terrazzo, Treatment.Diamond],
            RoomType.Bathroom => [Treatment.Hexagons, Treatment.Octagons, Treatment.Diamond, Treatment.Terrazzo],
            RoomType.Medical => [Treatment.Terrazzo, Treatment.Diamond, Treatment.Hexagons, Treatment.Studs],
            RoomType.Classroom => [Treatment.Herringbone, Treatment.Terrazzo, Treatment.DiagonalPlanks, Treatment.BasketWeave],
            RoomType.Sanctuary or RoomType.Manor => [Treatment.Diamond, Treatment.Herringbone, Treatment.Octagons, Treatment.Terrazzo, Treatment.BasketWeave],
            RoomType.Storage or RoomType.Garage or RoomType.Cell or RoomType.Vault => [Treatment.Studs, Treatment.Pavers, Treatment.Terrazzo, Treatment.DiagonalPlanks],
            RoomType.Workshop => [Treatment.Studs, Treatment.DiagonalPlanks, Treatment.Pavers, Treatment.BasketWeave],
            RoomType.Bar => [Treatment.Herringbone, Treatment.DiagonalPlanks, Treatment.Pavers, Treatment.BasketWeave, Treatment.Diamond],
            RoomType.Library => [Treatment.Herringbone, Treatment.BorderCarpet, Treatment.BasketWeave, Treatment.DiagonalPlanks],
            RoomType.Lobby => [Treatment.Diamond, Treatment.Terrazzo, Treatment.Octagons, Treatment.BorderCarpet, Treatment.Herringbone],
            RoomType.Office => [Treatment.BorderCarpet, Treatment.PlaidCarpet, Treatment.Terrazzo, Treatment.Diamond],
            RoomType.Shop => [Treatment.Diamond, Treatment.Terrazzo, Treatment.Pavers, Treatment.Hexagons, Treatment.DiagonalPlanks],
            RoomType.Dining => [Treatment.Herringbone, Treatment.BasketWeave, Treatment.DiagonalPlanks, Treatment.BorderCarpet, Treatment.Diamond],
            _ => group switch
            {
                SurfaceGroup.Shop => [Treatment.Diamond, Treatment.Terrazzo, Treatment.Pavers, Treatment.Hexagons],
                SurfaceGroup.Work => [Treatment.BorderCarpet, Treatment.PlaidCarpet, Treatment.Terrazzo, Treatment.Diamond, Treatment.Herringbone],
                SurfaceGroup.Industry => [Treatment.Studs, Treatment.Pavers, Treatment.Terrazzo, Treatment.DiagonalPlanks],
                SurfaceGroup.Civic => [Treatment.Terrazzo, Treatment.Hexagons, Treatment.Diamond, Treatment.Herringbone, Treatment.BorderCarpet],
                _ => [Treatment.Herringbone, Treatment.DiagonalPlanks, Treatment.BorderCarpet, Treatment.PlaidCarpet, Treatment.BasketWeave, Treatment.Terrazzo, Treatment.Pavers],
            },
        };

    private static Color Wood(int pal, bool dark)
        => InteriorPalette.Hex(woods[(dark ? 4 + (pal % 4) : pal % 5) % woods.Length]);

    private static Treatment[] Options(RoomType room, SurfaceGroup group)
        => room switch
        {
            RoomType.Kitchen => [Treatment.Checker, Treatment.Linoleum, Treatment.Tile, Treatment.BigChecker, Treatment.Boards, Treatment.Linoleum],
            RoomType.Laundry => [Treatment.Linoleum, Treatment.Tile, Treatment.Concrete, Treatment.Checker],
            RoomType.Bathroom => [Treatment.Mosaic, Treatment.Tile, Treatment.Checker, Treatment.Linoleum, Treatment.Mosaic],
            RoomType.Medical => [Treatment.Linoleum, Treatment.Tile, Treatment.Checker, Treatment.BigChecker],
            RoomType.Classroom => [Treatment.Tile, Treatment.Linoleum, Treatment.Boards, Treatment.Parquet],
            RoomType.Sanctuary or RoomType.Manor => [Treatment.Slabs, Treatment.Marble, Treatment.Parquet, Treatment.Boards, Treatment.Slabs],
            RoomType.Storage => [Treatment.Concrete, Treatment.Painted, Treatment.Boards, Treatment.Slabs],
            RoomType.Garage => [Treatment.Concrete, Treatment.Painted, Treatment.Concrete],
            RoomType.Workshop => [Treatment.Concrete, Treatment.Boards, Treatment.Painted, Treatment.Concrete],
            RoomType.Cell => [Treatment.Concrete, Treatment.Painted, Treatment.Slabs],
            RoomType.Vault => [Treatment.Concrete, Treatment.Painted, Treatment.Tile],
            RoomType.Bar => [Treatment.NarrowBoards, Treatment.Boards, Treatment.Checker, Treatment.Parquet, Treatment.Linoleum],
            RoomType.Library => [Treatment.Parquet, Treatment.Boards, Treatment.Carpet, Treatment.Chevron, Treatment.NarrowBoards],
            RoomType.Lobby => [Treatment.Marble, Treatment.Carpet, Treatment.Tile, Treatment.Parquet, Treatment.Boards, Treatment.BigChecker],
            RoomType.Office => [Treatment.Carpet, Treatment.Tile, Treatment.Linoleum, Treatment.Parquet, Treatment.Carpet],
            RoomType.Shop => [Treatment.Checker, Treatment.Linoleum, Treatment.Tile, Treatment.Concrete, Treatment.Boards],
            RoomType.Dining => [Treatment.Parquet, Treatment.Boards, Treatment.Chevron, Treatment.WideBoards, Treatment.Carpet],
            _ => group switch
            {
                SurfaceGroup.Shop => shopFloors,
                SurfaceGroup.Work => workFloors,
                SurfaceGroup.Industry => industryFloors,
                SurfaceGroup.Civic => civicFloors,
                _ => homeFloors,
            },
        };

    private static void Put(PixelCanvas c, int x, int y, Color color)
        => c.Put(((x % 32) + 32) % 32, ((y % 32) + 32) % 32, color);

    private static Color Get(PixelCanvas c, int x, int y)
        => c.Get(((x % 32) + 32) % 32, ((y % 32) + 32) % 32);

    private static void Boards(PixelCanvas c, RandomNumberGenerator r, Color baseColor, int height)
    {
        // Only the rows: where one board ends and what tone it has is laid for each room over the tile, so no joint repeats.
        for (int row = 0; row < 32 / height; row++)
        {
            int y = row * height;
            Color tone = baseColor.Shadowed(r.RandfRange(-0.02f, 0.05f));
            for (int x = 0; x < 32; x++)
            {
                for (int py = 0; py < height; py++)
                {
                    c.Put(x, y + py, tone);
                }

                c.Put(x, y, tone.Highlighted(0.14f));
                c.Put(x, y + height - 1, tone.Shadowed(0.35f));
                if (((x * 7) + (row * 5)) % 11 == 0 && height > 4)
                {
                    c.Put(x, y + r.RandiRange(2, height - 3), tone.Shadowed(0.1f));
                }
            }

            for (int g = 0; g < height; g++)
            {
                Put(c, r.RandiRange(0, 31), y + r.RandiRange(1, height - 2), baseColor.Shadowed(0.12f));
                Put(c, r.RandiRange(0, 31), y + r.RandiRange(1, height - 2), baseColor.Highlighted(0.08f));
            }
        }
    }

    private static void Parquet(PixelCanvas c, RandomNumberGenerator r, Color baseColor)
    {
        for (int by = 0; by < 4; by++)
        {
            for (int bx = 0; bx < 4; bx++)
            {
                bool horizontal = (bx + by) % 2 == 0;
                for (int s = 0; s < 4; s++)
                {
                    Color tone = baseColor.Shadowed(r.RandfRange(-0.04f, 0.1f));
                    for (int i = 0; i < 8; i++)
                    {
                        for (int j = 0; j < 2; j++)
                        {
                            int x = (bx * 8) + (horizontal ? i : (s * 2) + j);
                            int y = (by * 8) + (horizontal ? (s * 2) + j : i);
                            Color px = tone;
                            if (j == 1)
                            {
                                px = tone.Shadowed(0.3f);
                            }
                            else if (i == 0)
                            {
                                px = tone.Shadowed(0.2f);
                            }
                            else if (s == 0 && horizontal)
                            {
                                px = tone.Highlighted(0.1f);
                            }

                            c.Put(x, y, px);
                        }
                    }
                }
            }
        }
    }

    private static void Chevron(PixelCanvas c, RandomNumberGenerator r, Color baseColor)
    {
        Color[] tones = [.. Enumerable.Range(0, 8).Select(_ => baseColor.Shadowed(r.RandfRange(-0.05f, 0.1f)))];
        for (int y = 0; y < 32; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                int v = y + Math.Abs((x % 16) - 8);
                int band = (v / 4) % 8;
                Color tone = tones[band];
                if (v % 4 == 0)
                {
                    tone = tone.Highlighted(0.12f);
                }
                else if (v % 4 == 3)
                {
                    tone = tone.Shadowed(0.35f);
                }

                c.Put(x, y, tone);
            }
        }
    }

    private static void Carpet(PixelCanvas c, RandomNumberGenerator r, Color color, int style)
    {
        for (int y = 0; y < 32; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                c.Put(x, y, ((x + y) & 1) == 0 ? color : color.Shadowed(0.04f));
            }
        }

        if (style == 1)
        {
            Color accent = color.Highlighted(0.18f);
            for (int cy = 0; cy < 32; cy += 16)
            {
                for (int cx = 0; cx < 32; cx += 16)
                {
                    for (int d = -6; d <= 6; d++)
                    {
                        int w = 6 - Math.Abs(d);
                        Put(c, cx + 8 - w, cy + 8 + d, accent);
                        Put(c, cx + 8 + w, cy + 8 + d, accent);
                    }
                }
            }
        }
        else if (style == 2)
        {
            for (int x = 0; x < 32; x += 8)
            {
                for (int y = 0; y < 32; y++)
                {
                    c.Put(x + 3, y, color.Highlighted(0.12f));
                    c.Put(x + 4, y, color.Shadowed(0.1f));
                }
            }
        }

        for (int i = 0; i < 260; i++)
        {
            int x = r.RandiRange(0, 31);
            int y = r.RandiRange(0, 31);
            c.Put(x, y, r.Randf() < 0.5f ? color.Shadowed(0.13f) : color.Highlighted(0.1f));
        }

        if (style == 0)
        {
            for (int x = 0; x < 32; x++)
            {
                if (x % 4 != 0)
                {
                    c.Put(x, 0, color.Shadowed(0.18f));
                    c.Put(x, 16, color.Shadowed(0.18f));
                }
            }
        }

        if (r.Randf() < 0.6f)
        {
            int sx = r.RandiRange(4, 22);
            int sy = r.RandiRange(4, 22);
            c.Ellipse(sx, sy, 6, 4, color.Shadowed(0.2f));
            c.Ellipse(sx + 1, sy + 1, 3, 2, color.Shadowed(0.28f));
        }
    }

    private static void Linoleum(PixelCanvas c, RandomNumberGenerator r, Color color, bool flecked)
    {
        for (int y = 0; y < 32; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                bool stripe = flecked ? false : ((x + y) / 5) % 2 == 0;
                c.Put(x, y, stripe ? color.Shadowed(0.05f) : color);
            }
        }

        for (int i = 0; i < (flecked ? 150 : 40); i++)
        {
            int x = r.RandiRange(0, 31);
            int y = r.RandiRange(0, 31);
            c.Put(x, y, r.Randf() < 0.5f ? color.Shadowed(0.14f) : color.Highlighted(0.16f));
        }

        for (int x = 0; x < 32; x++)
        {
            c.Put(x, 0, color.Shadowed(0.22f));
            c.Put(x, 1, color.Highlighted(0.08f));
        }
    }

    private static void Checker(PixelCanvas c, RandomNumberGenerator r, int[] pair, int size)
    {
        Color a = InteriorPalette.Hex(pair[0]);
        Color b = InteriorPalette.Hex(pair[1]);
        for (int y = 0; y < 32; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                bool light = ((x / size) + (y / size)) % 2 == 0;
                Color tone = light ? a : b;
                if (x % size == 0 || y % size == 0)
                {
                    tone = tone.Highlighted(0.08f);
                }

                if (x % size == size - 1 || y % size == size - 1)
                {
                    tone = tone.Shadowed(0.14f);
                }

                c.Put(x, y, tone);
            }
        }
    }

    private static void Tile(PixelCanvas c, RandomNumberGenerator r, Color color, int size)
    {
        for (int ty = 0; ty < 32 / size; ty++)
        {
            for (int tx = 0; tx < 32 / size; tx++)
            {
                Color tone = color.Shadowed(r.RandfRange(0f, 0.1f));
                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        Color px = tone;
                        if (x == 0 || y == 0)
                        {
                            px = color.Shadowed(0.38f);
                        }
                        else if (x == 1 || y == 1)
                        {
                            px = tone.Highlighted(0.14f);
                        }
                        else if (x == size - 1 || y == size - 1)
                        {
                            px = tone.Shadowed(0.1f);
                        }

                        c.Put((tx * size) + x, (ty * size) + y, px);
                    }
                }

                c.Put((tx * size) + 4, (ty * size) + 4, tone.Highlighted(0.2f));
            }
        }
    }

    private static void Mosaic(PixelCanvas c, RandomNumberGenerator r, Color color)
    {
        Color[] tones = [color, color.Shadowed(0.08f), color.Highlighted(0.1f), color.Mixed(InteriorPalette.Hex(0x4a6a7a), 0.3f)];
        for (int ty = 0; ty < 8; ty++)
        {
            for (int tx = 0; tx < 8; tx++)
            {
                Color tone = tones[r.RandiRange(0, tones.Length - 1)];
                for (int y = 0; y < 4; y++)
                {
                    for (int x = 0; x < 4; x++)
                    {
                        Color px = x == 0 || y == 0 ? color.Shadowed(0.34f) : tone;
                        if (x == 1 && y == 1)
                        {
                            px = tone.Highlighted(0.18f);
                        }

                        c.Put((tx * 4) + x, (ty * 4) + y, px);
                    }
                }
            }
        }
    }

    private static void Concrete(PixelCanvas c, RandomNumberGenerator r, Color color, RoomType room)
    {
        c.Rect(0, 0, 32, 32, color);
        for (int i = 0; i < 220; i++)
        {
            c.Put(r.RandiRange(0, 31), r.RandiRange(0, 31), r.Randf() < 0.55f ? color.Shadowed(0.1f) : color.Highlighted(0.08f));
        }

        for (int x = 0; x < 32; x++)
        {
            c.Put(x, 0, color.Shadowed(0.2f));
        }

        for (int y = 0; y < 32; y++)
        {
            c.Put(0, y, color.Shadowed(0.2f));
        }

        if (room is RoomType.Garage or RoomType.Workshop)
        {
            int ox = r.RandiRange(6, 20);
            int oy = r.RandiRange(6, 20);
            c.Ellipse(ox, oy, 8, 5, InteriorPalette.Hex(0x34303a));
            c.Ellipse(ox + 2, oy + 1, 3, 2, InteriorPalette.Hex(0x4a4650));
        }
    }

    private static void Worn(PixelCanvas c, RandomNumberGenerator r, Color under)
    {
        for (int i = 0; i < 3; i++)
        {
            int cx = r.RandiRange(3, 28);
            int cy = r.RandiRange(3, 28);
            for (int k = 0; k < 14; k++)
            {
                Put(c, cx + r.RandiRange(-3, 3), cy + r.RandiRange(-2, 2), under.Mixed(c.Get(cx % 32, cy % 32), 0.2f));
            }
        }
    }

    private static void Slabs(PixelCanvas c, RandomNumberGenerator r, Color color)
    {
        for (int ty = 0; ty < 2; ty++)
        {
            for (int tx = 0; tx < 2; tx++)
            {
                Color tone = ((tx + ty) % 2 == 0 ? color : color.Shadowed(0.1f)).Shadowed(r.RandfRange(0f, 0.06f));
                for (int y = 0; y < 16; y++)
                {
                    for (int x = 0; x < 16; x++)
                    {
                        Color px = tone;
                        if (x == 0 || y == 0)
                        {
                            px = color.Shadowed(0.45f);
                        }
                        else if (x == 1 || y == 1)
                        {
                            px = tone.Highlighted(0.12f);
                        }

                        c.Put((tx * 16) + x, (ty * 16) + y, px);
                    }
                }
            }
        }

        for (int i = 0; i < 90; i++)
        {
            int x = r.RandiRange(0, 31);
            int y = r.RandiRange(0, 31);
            c.Put(x, y, c.Get(x, y).Shadowed(0.09f));
        }
    }

    private static void Marble(PixelCanvas c, RandomNumberGenerator r, int[] pair)
    {
        Color a = InteriorPalette.Hex(pair[0]);
        Color b = InteriorPalette.Hex(pair[1]);
        for (int y = 0; y < 32; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                bool light = ((x / 16) + (y / 16)) % 2 == 0;
                Color tone = light ? a : b;
                if (x % 16 == 0 || y % 16 == 0)
                {
                    tone = tone.Shadowed(0.3f);
                }
                else if (x % 16 == 1 || y % 16 == 1)
                {
                    tone = tone.Highlighted(0.12f);
                }

                c.Put(x, y, tone);
            }
        }

        for (int v = 0; v < 4; v++)
        {
            int x = r.RandiRange(0, 31);
            int y = r.RandiRange(0, 31);
            for (int k = 0; k < 9; k++)
            {
                if (x % 16 != 0 && y % 16 != 0)
                {
                    Put(c, x, y, Get(c, x, y).Mixed(a, 0.35f));
                }

                x += r.RandiRange(0, 1);
                y += r.RandiRange(0, 1);
            }
        }
    }

    private static void Marks(PixelCanvas c, RandomNumberGenerator r, Treatment treatment)
    {
        if (treatment is Treatment.Concrete or Treatment.Painted or Treatment.Slabs)
        {
            int cx = r.RandiRange(4, 26);
            int cy = r.RandiRange(4, 26);
            for (int i = 0; i < 12; i++)
            {
                Put(c, cx, cy, Get(c, cx, cy).Shadowed(0.4f));
                cx += 1;
                cy += r.RandiRange(0, 1);
            }

            return;
        }

        if (r.Randf() < 0.45f)
        {
            int sx = r.RandiRange(2, 26);
            int sy = r.RandiRange(2, 26);
            for (int k = 0; k < 5; k++)
            {
                Put(c, sx + k, sy + (k / 3), Get(c, sx + k, sy + (k / 3)).Shadowed(0.2f));
            }
        }
    }

    private static void ApplyWear(PixelCanvas c, SurfaceWear wear, RandomNumberGenerator r)
    {
        switch (wear)
        {
            case SurfaceWear.Grime:
                for (int i = 0; i < 90; i++)
                {
                    int x = r.RandiRange(0, 31);
                    int y = r.RandiRange(0, 31);
                    Put(c, x, y, Get(c, x, y).Mixed(InteriorPalette.Hex(0x1e1c20), 0.45f));
                }

                c.Ellipse(r.RandiRange(6, 24), r.RandiRange(6, 24), 5, 3, InteriorPalette.Hex(0x1e1c20).WithAlpha(0.35f));
                break;
            case SurfaceWear.Blood:
                Color blood = InteriorPalette.Blood;
                for (int i = 0; i < 2; i++)
                {
                    int x = r.RandiRange(4, 26);
                    int y = r.RandiRange(4, 26);
                    c.Ellipse(x, y, 3, 2, blood.WithAlpha(0.35f));
                    Put(c, x + 4, y + 1, blood.WithAlpha(0.5f));
                    Put(c, x - 4, y, blood.WithAlpha(0.5f));
                }

                break;
            case SurfaceWear.Mould:
                Color mould = InteriorPalette.Hex(0x3e5a38);
                for (int i = 0; i < 3; i++)
                {
                    int x = r.RandiRange(3, 28);
                    int y = r.RandiRange(3, 28);
                    for (int k = 0; k < 14; k++)
                    {
                        Put(c, x + r.RandiRange(-3, 3), y + r.RandiRange(-2, 2), Get(c, x, y).Mixed(mould, 0.6f));
                    }
                }

                break;
            case SurfaceWear.Cobweb:
                for (int i = 0; i < 70; i++)
                {
                    int x = r.RandiRange(0, 31);
                    int y = r.RandiRange(0, 31);
                    Put(c, x, y, Get(c, x, y).Mixed(InteriorPalette.Hex(0xc8c0b0), 0.3f));
                }

                break;
            case SurfaceWear.Soot:
                for (int i = 0; i < 60; i++)
                {
                    int x = r.RandiRange(0, 31);
                    int y = r.RandiRange(0, 31);
                    Put(c, x, y, Get(c, x, y).Shadowed(0.25f));
                }

                break;
            default:
                break;
        }
    }
}
