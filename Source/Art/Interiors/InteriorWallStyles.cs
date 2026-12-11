namespace Markwardt.ZombieSurvival;

/// <summary>Paints the 32 x 96 back wall tile of a room from its <see cref="SurfaceLook"/>: a treatment (wallpaper, panelling, tile, brick, concrete and so on) in a palette, a crown moulding and a baseboard, then the weathering of the district.</summary>
internal static class InteriorWallStyles
{
    private enum Treatment
    {
        Plaster,
        Stripes,
        Dots,
        Diamond,
        Floral,
        Damask,
        Faded,
        WoodPanel,
        Wainscot,
        TileFull,
        TileHalf,
        Brick,
        BrickBoard,
        PaintedBrick,
        Concrete,
        Block,
        Corrugated,
        Stone,
        Plates,
        Planks,
        Plaid,
        Trellis,
        Zigzag,
        Scallop,
        Beadboard,
        Shiplap,
        RaisedPanel,
        ChairRail,
        TileBorder,
        Stucco,
        Herringbone,
        Frieze,
    }

    private static readonly int[][] walls =
    [
        [0xb5a98a, 0x9a8a6a, 0x6a4a34],
        [0x9aa7a0, 0x7e8c86, 0x5a4a3a],
        [0x8d9bb0, 0x6e7e98, 0x4a4a58],
        [0xaa8c86, 0x8a6c68, 0x5a3a34],
        [0x9bb095, 0x7a9476, 0x4a5a40],
        [0xb8a070, 0x967e50, 0x5a4430],
        [0x8f8aa6, 0x6f6a88, 0x3e3a50],
        [0xc0b4a0, 0xa89880, 0x7a6a58],
        [0x7a9ca0, 0x5a7e84, 0x34505a],
        [0xa8a8a4, 0x888884, 0x58585a],
    ];

    private static readonly int[] bricks = [0x7a4a40, 0x8a5a44, 0x6a4a3a, 0x9a8460, 0x5a4440, 0x8a6a58];

    private static readonly int[] tiles = [0xb8b4a0, 0x9ab0a4, 0xb0a090, 0xc4c8c4, 0x8aa4b8, 0xb4b4a0, 0xa4a8bc, 0x9ab4b0, 0xc8b88a, 0xa8c0a0];

    private static readonly int[] woods = [0x8a6a48, 0x6a4a34, 0x5a4030, 0x9a7a56, 0x4a3226, 0x7a5a3c];

    private static readonly int[] greys = [0x8a8a88, 0x84847f, 0x7a8088, 0x9a9a96, 0x6e7278, 0x8a8e94];

    private static readonly int[] lightTrims = [0xb4aa94, 0xd8d2c0, 0xa09680, 0xc8c0aa];

    private static readonly int[] darkTrims = [0x4a3a30, 0x5a4030, 0x3a2c26, 0x6a4a34];

    private static readonly Treatment[] homeWalls = [Treatment.Floral, Treatment.Stripes, Treatment.Damask, Treatment.Plaster, Treatment.Wainscot, Treatment.Faded, Treatment.WoodPanel, Treatment.Dots, Treatment.Diamond];

    private static readonly Treatment[] shopWalls = [Treatment.Plaster, Treatment.Stripes, Treatment.PaintedBrick, Treatment.Wainscot, Treatment.Dots, Treatment.Block];

    private static readonly Treatment[] workWalls = [Treatment.Plaster, Treatment.Wainscot, Treatment.WoodPanel, Treatment.Stripes, Treatment.Concrete, Treatment.Plaster];

    private static readonly Treatment[] industryWalls = [Treatment.PaintedBrick, Treatment.Concrete, Treatment.Block, Treatment.Plaster, Treatment.Corrugated, Treatment.Brick];

    private static readonly Treatment[] civicWalls = [Treatment.Plaster, Treatment.Wainscot, Treatment.WoodPanel, Treatment.Faded, Treatment.Stripes, Treatment.PaintedBrick];

    public static PixelCanvas Wall(RoomType room, SurfaceLook look)
    {
        PixelCanvas c = new(32, 96);
        int key = InteriorSurfaces.Mix((int)room, InteriorSurfaces.Mix(look.Wall, ((int)look.Group * 8) + (int)look.Wear));
        RandomNumberGenerator r = InteriorPalette.Random(key, 17);
        Treatment[] options = Options(room, look.Group);
        Treatment treatment = TreatmentOf(room, look.Group, look.Wall);
        int pal = ((look.Wall / options.Length) + look.Wall + (int)look.Group) % walls.Length;
        int[] colors = walls[pal];
        Color wall = InteriorPalette.Hex(colors[0]);
        Color accent = InteriorPalette.Hex(colors[1]);
        InteriorMat dado = InteriorMat.Hex(colors[2]);
        InteriorMat wood = InteriorMat.Hex(woods[pal % woods.Length]);
        Color grey = InteriorPalette.Hex(greys[pal % greys.Length]);
        Color tile = InteriorPalette.Hex(tiles[pal % tiles.Length]);
        switch (treatment)
        {
            case Treatment.Plaster:
                InteriorWalls.Plain(c, wall, r);
                break;
            case Treatment.Stripes:
                InteriorWalls.Wallpaper(c, wall, accent, r, 0);
                break;
            case Treatment.Dots:
                InteriorWalls.Wallpaper(c, wall.Shadowed(0.05f), accent.Highlighted(0.1f), r, 1);
                break;
            case Treatment.Diamond:
                InteriorWalls.Wallpaper(c, wall.Shadowed(0.05f), wall.Highlighted(0.12f), r, 2);
                break;
            case Treatment.Floral:
                Floral(c, wall, accent, r);
                break;
            case Treatment.Damask:
                Damask(c, wall.Shadowed(0.1f), wall.Highlighted(0.16f), r);
                break;
            case Treatment.Faded:
                Faded(c, wall.Mixed(InteriorPalette.Hex(0x9a9486), 0.55f), accent.Mixed(InteriorPalette.Hex(0x9a9486), 0.5f), r, pal % 2);
                break;
            case Treatment.WoodPanel:
                InteriorWalls.Panels(c, 6, wood, r);
                break;
            case Treatment.Wainscot:
                if (pal % 2 == 0)
                {
                    InteriorWalls.Plain(c, wall, r);
                }
                else
                {
                    InteriorWalls.Wallpaper(c, wall, accent, r, 0);
                }

                InteriorWalls.Panels(c, 56, pal % 3 == 0 ? InteriorMat.From(wall.Shadowed(0.25f)) : dado, r);
                break;
            case Treatment.TileFull:
                InteriorWalls.Tiles(c, 6, 90, look.Wall % 2 == 0 ? 8 : 4, tile, r, 0.06f);
                InteriorWalls.Band(c, 30, 3, tile.Shadowed(0.35f));
                break;
            case Treatment.TileHalf:
                InteriorWalls.Plain(c, wall.Highlighted(0.08f), r);
                SubwayTiles(c, 46, 90, tile, r);
                InteriorWalls.Trim(c, InteriorMat.From(tile.Shadowed(0.2f)), 44, 2);
                break;
            case Treatment.Brick:
                InteriorWalls.Brick(c, 6, 90, InteriorPalette.Hex(bricks[pal % bricks.Length]), r);
                break;
            case Treatment.BrickBoard:
                InteriorWalls.Brick(c, 6, 54, InteriorPalette.Hex(bricks[pal % bricks.Length]), r);
                InteriorWalls.Planks(c, 54, 90, wood, r);
                InteriorWalls.Trim(c, wood, 52, 3);
                break;
            case Treatment.PaintedBrick:
                InteriorWalls.Brick(c, 6, 90, wall.Highlighted(0.05f), r);
                break;
            case Treatment.Concrete:
                Concrete(c, grey, r);
                break;
            case Treatment.Block:
                InteriorWalls.Blocks(c, 6, 90, grey, r);
                break;
            case Treatment.Corrugated:
                InteriorWalls.Corrugated(c, 6, 90, grey.Mixed(accent, 0.2f), r);
                break;
            case Treatment.Stone:
                InteriorWalls.Stone(c, r);
                break;
            case Treatment.Plates:
                InteriorWalls.Plates(c, r);
                break;
            case Treatment.Plaid:
                InteriorWallExtras.Plaid(c, wall.Shadowed(0.04f), accent, r);
                break;
            case Treatment.Trellis:
                InteriorWallExtras.Trellis(c, wall, accent.Highlighted(0.08f), r);
                break;
            case Treatment.Zigzag:
                InteriorWallExtras.Zigzag(c, wall.Shadowed(0.06f), accent.Highlighted(0.12f), r);
                break;
            case Treatment.Scallop:
                InteriorWallExtras.Scallop(c, wall, accent, r);
                break;
            case Treatment.Beadboard:
                InteriorWallExtras.Beadboard(c, wall.Highlighted(0.1f), r);
                break;
            case Treatment.Shiplap:
                InteriorWallExtras.Shiplap(c, wall.Mixed(grey, 0.3f), r);
                break;
            case Treatment.RaisedPanel:
                InteriorWallExtras.RaisedPanel(c, wall, wood.Mid, r);
                break;
            case Treatment.ChairRail:
                InteriorWallExtras.ChairRail(c, wall.Highlighted(0.1f), dado.Mid.Mixed(accent, 0.4f), r);
                break;
            case Treatment.TileBorder:
                InteriorWallExtras.TileBorder(c, wall.Highlighted(0.06f), tile, accent.Shadowed(0.1f), r);
                break;
            case Treatment.Stucco:
                InteriorWallExtras.Stucco(c, wall.Mixed(grey, 0.2f), r);
                break;
            case Treatment.Herringbone:
                InteriorWallExtras.Herringbone(c, InteriorPalette.Hex(bricks[pal % bricks.Length]), r);
                break;
            case Treatment.Frieze:
                InteriorWallExtras.Frieze(c, wall, accent.Shadowed(0.15f), r);
                break;
            default:
                InteriorWalls.Planks(c, 6, 90, wood, r);
                break;
        }

        if (room is RoomType.Shop or RoomType.Medical && (treatment is Treatment.Plaster or Treatment.Stripes or Treatment.Dots))
        {
            InteriorWalls.Band(c, 40, 3, accent.Shadowed(0.1f));
        }

        Finish(c, r, TrimFor(treatment, pal, look.Wall));
        ApplyWear(c, look.Wear, r);
        return c;
    }

    /// <summary>Returns what the back wall of a room is faced with, for the details drawn over its tiles.</summary>
    internal static WallSurface Surface(RoomType room, SurfaceLook look)
    {
        static WallSurface One(WallGrain grain, int unit = 8)
            => new(grain, grain, 6, unit);

        return TreatmentOf(room, look.Group, look.Wall) switch
        {
            Treatment.Stripes or Treatment.Dots or Treatment.Diamond or Treatment.Floral or Treatment.Damask or Treatment.Faded or Treatment.Plaid or Treatment.Trellis or Treatment.Zigzag or Treatment.Scallop or Treatment.Frieze or Treatment.TileBorder => One(WallGrain.Paper),
            Treatment.Plaster or Treatment.Stucco or Treatment.Concrete => One(WallGrain.Plaster),
            Treatment.WoodPanel or Treatment.RaisedPanel => One(WallGrain.Panel, 16),
            Treatment.Planks or Treatment.Beadboard => One(WallGrain.Panel, 4),
            Treatment.Wainscot => new(WallGrain.Paper, WallGrain.Panel, 56, 16),
            Treatment.ChairRail => new(WallGrain.Paper, WallGrain.Plaster, 56, 8),
            Treatment.TileFull => One(WallGrain.Tile, look.Wall % 2 == 0 ? 8 : 4),
            Treatment.TileHalf => new(WallGrain.Plaster, WallGrain.Rough, 46, 8),
            Treatment.Brick or Treatment.PaintedBrick => One(WallGrain.Brick),
            Treatment.BrickBoard => new(WallGrain.Brick, WallGrain.Panel, 54, 4),
            Treatment.Block => One(WallGrain.Block),
            Treatment.Corrugated or Treatment.Plates => One(WallGrain.Metal),
            _ => One(WallGrain.Rough),
        };
    }

    /// <summary>Returns the treatment of a variant, for tests and the gallery.</summary>
    internal static string Describe(RoomType room, SurfaceGroup group, int variant)
    {
        Treatment[] options = Options(room, group);
        return $"{TreatmentOf(room, group, variant)}:{((variant / options.Length) + variant + (int)group) % walls.Length}";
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
            RoomType.Kitchen => [Treatment.TileBorder, Treatment.Beadboard, Treatment.Shiplap, Treatment.Herringbone, Treatment.ChairRail, Treatment.Frieze],
            RoomType.Laundry => [Treatment.TileBorder, Treatment.Shiplap, Treatment.Stucco, Treatment.Beadboard],
            RoomType.Bathroom => [Treatment.TileBorder, Treatment.Beadboard, Treatment.Scallop, Treatment.ChairRail],
            RoomType.Medical => [Treatment.TileBorder, Treatment.ChairRail, Treatment.Stucco, Treatment.Frieze],
            RoomType.Classroom => [Treatment.ChairRail, Treatment.Frieze, Treatment.Beadboard, Treatment.RaisedPanel],
            RoomType.Sanctuary or RoomType.Manor => [Treatment.RaisedPanel, Treatment.Trellis, Treatment.Stucco, Treatment.Zigzag, Treatment.ChairRail],
            RoomType.Storage or RoomType.Garage or RoomType.Workshop or RoomType.Cell or RoomType.Vault => [Treatment.Shiplap, Treatment.Stucco, Treatment.Herringbone, Treatment.Beadboard],
            RoomType.Bar => [Treatment.Herringbone, Treatment.RaisedPanel, Treatment.Zigzag, Treatment.Plaid, Treatment.Shiplap],
            RoomType.Library => [Treatment.RaisedPanel, Treatment.Trellis, Treatment.Plaid, Treatment.ChairRail, Treatment.Scallop],
            RoomType.Dining => [Treatment.RaisedPanel, Treatment.Trellis, Treatment.Scallop, Treatment.ChairRail, Treatment.Zigzag],
            _ => group switch
            {
                SurfaceGroup.Shop => [Treatment.Zigzag, Treatment.Stucco, Treatment.Herringbone, Treatment.Frieze, Treatment.Beadboard, Treatment.ChairRail],
                SurfaceGroup.Work => [Treatment.RaisedPanel, Treatment.Zigzag, Treatment.ChairRail, Treatment.Frieze, Treatment.Stucco],
                SurfaceGroup.Industry => [Treatment.Shiplap, Treatment.Stucco, Treatment.Herringbone, Treatment.Frieze],
                SurfaceGroup.Civic => [Treatment.ChairRail, Treatment.Beadboard, Treatment.Frieze, Treatment.RaisedPanel, Treatment.Stucco],
                _ => [Treatment.Plaid, Treatment.Trellis, Treatment.Scallop, Treatment.Beadboard, Treatment.ChairRail, Treatment.RaisedPanel, Treatment.Zigzag, Treatment.Shiplap],
            },
        };

    private static Treatment[] Options(RoomType room, SurfaceGroup group)
        => room switch
        {
            RoomType.Kitchen => [Treatment.TileHalf, Treatment.Wainscot, Treatment.TileFull, Treatment.PaintedBrick, Treatment.TileHalf, Treatment.Plaster],
            RoomType.Laundry => [Treatment.TileHalf, Treatment.TileFull, Treatment.Block, Treatment.PaintedBrick],
            RoomType.Bathroom => [Treatment.TileFull, Treatment.TileHalf, Treatment.TileHalf, Treatment.Wainscot],
            RoomType.Medical => [Treatment.TileHalf, Treatment.Plaster, Treatment.TileFull, Treatment.Wainscot],
            RoomType.Classroom => [Treatment.Wainscot, Treatment.Plaster, Treatment.WoodPanel, Treatment.Block],
            RoomType.Sanctuary or RoomType.Manor => [Treatment.Stone, Treatment.Plaster, Treatment.Wainscot, Treatment.WoodPanel],
            RoomType.Storage => [Treatment.Block, Treatment.Concrete, Treatment.Corrugated, Treatment.PaintedBrick, Treatment.Planks, Treatment.Plaster],
            RoomType.Garage => [Treatment.Block, Treatment.Corrugated, Treatment.Concrete, Treatment.PaintedBrick],
            RoomType.Workshop => [Treatment.Corrugated, Treatment.Planks, Treatment.PaintedBrick, Treatment.Block, Treatment.Concrete],
            RoomType.Cell => [Treatment.Block, Treatment.Concrete, Treatment.PaintedBrick],
            RoomType.Vault => [Treatment.Plates, Treatment.Concrete, Treatment.Block],
            RoomType.Bar => [Treatment.BrickBoard, Treatment.WoodPanel, Treatment.Wainscot, Treatment.Brick, Treatment.Damask, Treatment.Planks],
            RoomType.Library => [Treatment.Damask, Treatment.WoodPanel, Treatment.Stripes, Treatment.Floral, Treatment.Wainscot],
            RoomType.Dining => [Treatment.Damask, Treatment.Stripes, Treatment.Wainscot, Treatment.Floral, Treatment.WoodPanel],
            _ => group switch
            {
                SurfaceGroup.Shop => shopWalls,
                SurfaceGroup.Work => workWalls,
                SurfaceGroup.Industry => industryWalls,
                SurfaceGroup.Civic => civicWalls,
                _ => homeWalls,
            },
        };

    private static (int Crown, int Base, Color CrownColor, Color BaseColor) TrimFor(Treatment treatment, int pal, int variant)
    {
        bool industrial = treatment is Treatment.Concrete or Treatment.Block or Treatment.Corrugated or Treatment.Plates or Treatment.Stone;
        bool dark = treatment is Treatment.WoodPanel or Treatment.BrickBoard or Treatment.Damask or Treatment.Planks or Treatment.RaisedPanel;
        bool tiled = treatment is Treatment.TileFull or Treatment.TileHalf or Treatment.TileBorder;
        if (industrial)
        {
            return (3, 3, InteriorPalette.Hex(0x4a4e56), InteriorPalette.Hex(0x5a5e62));
        }

        Color crown = InteriorPalette.Hex(dark ? darkTrims[pal % darkTrims.Length] : lightTrims[pal % lightTrims.Length]);
        Color baseColor = InteriorPalette.Hex(dark ? darkTrims[(pal + 1) % darkTrims.Length] : lightTrims[(pal + variant) % lightTrims.Length]).Shadowed(0.04f);
        int crownStyle = treatment is Treatment.Damask or Treatment.Wainscot or Treatment.WoodPanel ? 1 : (variant % 3 == 2 ? 2 : 0);
        return (crownStyle, tiled ? 4 : variant % 4 == 3 ? 1 : (variant % 4 == 2 ? 2 : 0), crown, baseColor);
    }

    private static void Floral(PixelCanvas c, Color wall, Color accent, RandomNumberGenerator r)
    {
        Color ground = wall.Shadowed(0.04f);
        c.Rect(0, 6, 32, 84, ground);
        Color petal = accent.Highlighted(0.3f);
        Color leaf = accent.Mixed(InteriorPalette.Hex(0x4f7140), 0.55f);
        for (int row = 0; row * 14 + 8 < 90; row++)
        {
            for (int col = 0; col < 2; col++)
            {
                int cx = (col * 16) + ((row % 2) * 8) + 4;
                int cy = 12 + (row * 14);
                c.Set(cx % 32, cy, petal.Highlighted(0.3f));
                c.Set((cx + 1) % 32, cy, petal);
                c.Set((cx + 31) % 32, cy, petal);
                c.Set(cx % 32, cy - 1, petal);
                c.Set(cx % 32, cy + 1, petal);
                c.Set((cx + 2) % 32, cy + 3, leaf);
                c.Set((cx + 3) % 32, cy + 4, leaf.Shadowed(0.15f));
                c.Set((cx + 30) % 32, cy + 3, leaf);
                c.Set((cx + 29) % 32, cy + 4, leaf.Shadowed(0.15f));
                c.Set(cx % 32, cy + 2, leaf.Shadowed(0.2f));
            }
        }

        for (int i = 0; i < 70; i++)
        {
            c.Set(r.RandiRange(0, 31), r.RandiRange(7, 89), ground.Shadowed(0.08f));
        }
    }

    private static void Damask(PixelCanvas c, Color dark, Color light, RandomNumberGenerator r)
    {
        c.Rect(0, 6, 32, 84, dark);
        for (int row = 0; row * 16 + 14 < 92; row++)
        {
            for (int col = 0; col < 2; col++)
            {
                int cx = (col * 16) + 8;
                int cy = 14 + (row * 16);
                for (int d = -4; d <= 4; d++)
                {
                    int w = 4 - Math.Abs(d);
                    c.Set((cx - w + 32) % 32, cy + d, light);
                    c.Set((cx + w) % 32, cy + d, light);
                }

                c.Rect(cx - 1, cy - 1, 3, 3, light);
                c.Set(cx, cy, dark);
                c.Set(cx, cy - 6, light);
                c.Set(cx, cy + 6, light);
                c.Set((cx + 8) % 32, cy + 8, light.Mixed(dark, 0.4f));
                c.Set((cx + 8) % 32, cy + 7, light.Mixed(dark, 0.4f));
            }
        }

        for (int i = 0; i < 50; i++)
        {
            c.Set(r.RandiRange(0, 31), r.RandiRange(7, 89), dark.Shadowed(0.1f));
        }
    }

    private static void Faded(PixelCanvas c, Color a, Color b, RandomNumberGenerator r, int style)
    {
        if (style == 0)
        {
            InteriorWalls.Wallpaper(c, a, b, r, 0);
        }
        else
        {
            InteriorWalls.Plain(c, a, r);
        }

        Color stain = InteriorPalette.Hex(0x7a6a48);
        for (int i = 0; i < 2; i++)
        {
            int cx = r.RandiRange(4, 27);
            int cy = r.RandiRange(14, 70);
            int rx = r.RandiRange(4, 8);
            int ry = r.RandiRange(6, 14);
            c.Ellipse(cx - rx, cy - ry, rx * 2, ry * 2, stain.WithAlpha(0.18f));
            c.Ellipse(cx - rx + 2, cy - ry + 3, (rx - 2) * 2, (ry - 3) * 2, stain.WithAlpha(0.14f));
            for (int x = cx - rx; x <= cx + rx; x++)
            {
                c.Set(((x % 32) + 32) % 32, cy + ry, stain.Shadowed(0.2f).WithAlpha(0.4f));
            }
        }

        int px = r.RandiRange(2, 22);
        int py = r.RandiRange(10, 60);
        c.Rect(px, py, 6, 8, InteriorPalette.Hex(0xb4ac98));
        c.Rect(px + 1, py + 1, 4, 5, InteriorPalette.Hex(0x8a8070));
        c.Rect(px, py + 7, 6, 1, InteriorPalette.Hex(0x6a6054));
    }

    private static void Concrete(PixelCanvas c, Color color, RandomNumberGenerator r)
    {
        c.Rect(0, 6, 32, 84, color);
        for (int i = 0; i < 200; i++)
        {
            c.Set(r.RandiRange(0, 31), r.RandiRange(7, 89), r.Randf() < 0.5f ? color.Shadowed(0.08f) : color.Highlighted(0.07f));
        }

        for (int y = 6; y < 90; y += 28)
        {
            c.Rect(0, y, 32, 1, color.Shadowed(0.3f));
        }

        for (int x = 0; x < 32; x += 16)
        {
            c.Rect(x, 6, 1, 84, color.Shadowed(0.3f));
            c.Rect(x + 1, 6, 1, 84, color.Highlighted(0.1f));
        }

        for (int i = 0; i < 6; i++)
        {
            int x = r.RandiRange(2, 29);
            int y = r.RandiRange(10, 80);
            c.Set(x, y, color.Shadowed(0.4f));
            c.Set(x + 1, y + 1, color.Shadowed(0.25f));
        }
    }

    private static void SubwayTiles(PixelCanvas c, int top, int bottom, Color color, RandomNumberGenerator r)
    {
        Color grout = color.Shadowed(0.3f);
        c.Rect(0, top, 32, bottom - top, grout);
        for (int y = top; y < bottom; y += 4)
        {
            int offset = ((y - top) / 4 % 2) * 4;
            for (int x = -4; x < 32; x += 8)
            {
                Color tone = r.Randf() < 0.3f ? color.Shadowed(0.05f) : color;
                for (int px = 1; px < 8; px++)
                {
                    int wx = (((x + offset + px) % 32) + 32) % 32;
                    c.Set(wx, y, tone.Highlighted(0.16f));
                    c.Set(wx, y + 1, tone);
                    c.Set(wx, y + 2, tone.Shadowed(0.06f));
                }
            }
        }
    }

    private static void Finish(PixelCanvas c, RandomNumberGenerator r, (int Crown, int Base, Color CrownColor, Color BaseColor) trim)
    {
        for (int i = 0; i < 3; i++)
        {
            int x = r.RandiRange(2, 29);
            int len = r.RandiRange(10, 40);
            int top = r.RandiRange(6, 40);
            for (int y = top; y < Math.Min(88, top + len); y++)
            {
                c.Put(x, y, c.Get(x, y).Shadowed(y < top + 4 ? 0.1f : 0.06f));
            }
        }

        if (r.Randf() < 0.35f)
        {
            int cx = r.RandiRange(4, 26);
            int cy = r.RandiRange(20, 70);
            for (int i = 0; i < 7; i++)
            {
                c.Set(cx, cy, c.Get(cx, cy).Shadowed(0.4f));
                cx += r.RandiRange(-1, 1);
                cy += 1;
            }
        }

        for (int y = 7; y < 14; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                if (((x + y) & 1) == 0 || y < 9)
                {
                    c.Put(x, y, c.Get(x, y).Shadowed(0.14f - ((y - 7) * 0.015f)));
                }
            }
        }

        for (int y = 76; y < 90; y += 2)
        {
            for (int x = 0; x < 32; x++)
            {
                c.Put(x, y, c.Get(x, y).Shadowed(0.09f));
            }
        }

        // dim the whole tile toward a dusk indoor look
        for (int y = 6; y < 90; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                Color color = c.Get(x, y);
                float grey = (color.R + color.G + color.B) / 3f;
                c.Put(x, y, new Color(color.R + ((grey - color.R) * 0.12f), color.G + ((grey - color.G) * 0.12f), color.B + ((grey - color.B) * 0.1f), 1f).Shadowed(0.1f));
            }
        }

        Crown(c, trim.Crown, trim.CrownColor);
        Baseboard(c, r, trim.Base, trim.BaseColor);
    }

    private static void Crown(PixelCanvas c, int style, Color color)
    {
        InteriorMat m = InteriorMat.From(color);
        if (style == 3)
        {
            c.Rect(0, 0, 32, 6, m.Dark);
            c.Rect(0, 0, 32, 1, m.Mid);
            c.Rect(0, 4, 32, 1, m.Deep);
            c.Rect(0, 5, 32, 1, m.Deep.Shadowed(0.3f));
            for (int x = 3; x < 32; x += 16)
            {
                c.Set(x, 2, m.Hi);
                c.Set(x + 1, 3, m.Deep);
            }

            return;
        }

        if (style == 2)
        {
            c.Rect(0, 0, 32, 6, m.Light);
            c.Rect(0, 0, 32, 2, m.Mid);
            c.Rect(0, 2, 32, 1, m.Light);
            c.Rect(0, 4, 32, 1, m.Dark);
            c.Rect(0, 5, 32, 1, m.Deep);
            return;
        }

        c.Rect(0, 0, 32, 6, m.Mid);
        c.Rect(0, 0, 32, 1, m.Hi);
        c.Rect(0, 1, 32, 1, m.Light);
        c.Rect(0, 3, 32, 1, m.Dark);
        c.Rect(0, 4, 32, 1, m.Deep);
        for (int x = 0; x < 32; x += style == 1 ? 2 : 4)
        {
            c.Set(x, 2, m.Dark);
            c.Set(x + 1, 2, style == 1 ? m.Light : m.Dark.Shadowed(0.1f));
        }

        c.Rect(0, 5, 32, 1, m.Deep.Shadowed(0.2f));
    }

    private static void Baseboard(PixelCanvas c, RandomNumberGenerator r, int style, Color color)
    {
        InteriorMat m = InteriorMat.From(color);
        switch (style)
        {
            case 1:
                c.Rect(0, 90, 32, 6, m.Mid);
                c.Rect(0, 90, 32, 1, m.Hi);
                c.Rect(0, 92, 32, 1, m.Dark);
                c.Rect(0, 93, 32, 1, m.Light);
                c.Rect(0, 95, 32, 1, m.Deep);
                break;
            case 2:
                c.Rect(0, 90, 32, 6, m.Mid);
                c.Rect(0, 90, 32, 1, m.Light);
                c.Rect(0, 94, 32, 1, m.Dark);
                c.Rect(0, 95, 32, 1, m.Deep);
                break;
            case 3:
                c.Rect(0, 90, 32, 6, m.Mid);
                c.Rect(0, 90, 32, 1, m.Dark);
                for (int i = 0; i < 24; i++)
                {
                    c.Set(r.RandiRange(0, 31), r.RandiRange(91, 94), r.Randf() < 0.5f ? m.Dark : m.Light);
                }

                c.Rect(0, 95, 32, 1, m.Deep);
                break;
            case 4:
                c.Rect(0, 90, 32, 6, m.Light);
                c.Rect(0, 90, 32, 2, m.Hi);
                c.Rect(0, 93, 32, 1, m.Mid);
                c.Rect(0, 94, 32, 1, m.Dark);
                c.Rect(0, 95, 32, 1, m.Deep);
                for (int x = 7; x < 32; x += 8)
                {
                    c.Rect(x, 90, 1, 6, m.Dark);
                }

                break;
            default:
                c.Rect(0, 90, 32, 6, m.Mid);
                c.Rect(0, 90, 32, 1, m.Hi);
                c.Rect(0, 91, 32, 1, m.Light);
                c.Rect(0, 94, 32, 1, m.Dark);
                c.Rect(0, 95, 32, 1, m.Deep);
                break;
        }

        for (int i = 0; i < 10; i++)
        {
            c.Set(r.RandiRange(0, 31), r.RandiRange(91, 94), m.Dark);
        }
    }

    private static void ApplyWear(PixelCanvas c, SurfaceWear wear, RandomNumberGenerator r)
    {
        switch (wear)
        {
            case SurfaceWear.Grime:
                for (int y = 60; y < 96; y++)
                {
                    float chance = (y - 58) / 50f;
                    for (int x = 0; x < 32; x++)
                    {
                        if (r.Randf() < chance)
                        {
                            c.Put(x, y, c.Get(x, y).Shadowed(0.2f));
                        }
                    }
                }

                for (int i = 0; i < 4; i++)
                {
                    int x = r.RandiRange(1, 30);
                    int top = r.RandiRange(6, 40);
                    for (int y = top; y < top + r.RandiRange(14, 40); y++)
                    {
                        c.Put(x, y, c.Get(x, y).Shadowed(0.22f));
                    }
                }

                break;
            case SurfaceWear.Blood:
                for (int i = 0; i < 3; i++)
                {
                    int x = r.RandiRange(3, 28);
                    int y = r.RandiRange(18, 60);
                    Color blood = InteriorPalette.Blood.Mixed(c.Get(x, y), 0.45f);
                    c.Ellipse(x, y, 2, 2, blood);
                    c.Set(x + 3, y - 1, blood);
                    c.Set(x - 3, y + 1, blood);
                    c.Set(x + 1, y - 3, blood);
                    int drip = r.RandiRange(4, 14);
                    for (int d = 0; d < drip; d++)
                    {
                        c.Set(x, y + 2 + d, blood.Mixed(c.Get(x, y + 2 + d), d / (float)drip * 0.6f));
                    }
                }

                break;
            case SurfaceWear.Mould:
                Color mould = InteriorPalette.Hex(0x3e5a38);
                for (int y = 48; y < 96; y++)
                {
                    float chance = (y - 46) / 90f;
                    for (int x = 0; x < 32; x++)
                    {
                        if (r.Randf() < chance * 0.5f)
                        {
                            c.Put(x, y, c.Get(x, y).Mixed(mould, 0.55f));
                        }
                    }
                }

                for (int i = 0; i < 3; i++)
                {
                    c.Ellipse(r.RandiRange(2, 29), r.RandiRange(10, 40), 3, 2, mould.WithAlpha(0.45f));
                }

                break;
            case SurfaceWear.Cobweb:
                Color web = new(0.82f, 0.82f, 0.8f, 0.55f);
                for (int i = 0; i < 9; i++)
                {
                    c.Set(i, 6 + (i / 2), web);
                    c.Set(i / 2, 6 + i, web);
                    c.Set(31 - i, 6 + (i / 2), web);
                }

                for (int a = 0; a < 7; a += 3)
                {
                    c.Set(a, 12 - a, web);
                    c.Set(a + 1, 12 - a, web);
                }

                for (int i = 0; i < 40; i++)
                {
                    c.Set(r.RandiRange(0, 31), r.RandiRange(7, 89), new Color(0.78f, 0.76f, 0.7f, 0.35f));
                }

                break;
            case SurfaceWear.Soot:
                for (int y = 6; y < 70; y++)
                {
                    float chance = 0.7f * (1f - ((y - 6) / 64f));
                    for (int x = 0; x < 32; x++)
                    {
                        if (r.Randf() < chance)
                        {
                            c.Put(x, y, c.Get(x, y).Shadowed(0.18f));
                        }
                    }
                }

                break;
            default:
                break;
        }
    }
}
