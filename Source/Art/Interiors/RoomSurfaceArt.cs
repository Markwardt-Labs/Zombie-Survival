namespace Markwardt.ZombieSurvival;

/// <summary>Draws the details of <see cref="RoomSurfacePlan"/> over the tiled floor and back wall of a room. Everything is translucent over the tile, so it suits every palette, and the only textures are a few small dithered patches shared by all rooms.</summary>
internal static class RoomSurfaceArt
{
    private static readonly int shapes = 4;

    private static readonly Dictionary<int, Texture2D> patches = [];

    private static readonly Color screed = InteriorPalette.Hex(0x6e665c);

    private enum PieceLook
    {
        Face,
        Joint,
        Gone,
        Crack,
        Chip,
        Loose,
    }

    private static readonly Dictionary<(FloorPattern Pattern, int Shape, PieceLook Look, int Variant), Texture2D> pieces = [];

    /// <summary>Makes the shared patch textures, so painting a room costs no frame later.</summary>
    public static void Prepare()
    {
        for (int shape = 0; shape < shapes; shape++)
        {
            Patch(shape);
        }
    }

    public static void Paint(CanvasItem layer, SurfaceDetail detail)
    {
        Rect2 a = detail.Area;
        Vector2 at = a.Position;
        float w = a.Size.X;
        float h = a.Size.Y;
        int seed = detail.Seed;
        switch (detail.Kind)
        {
            case SurfaceDetailKind.Plank:
                Shade(layer, a, detail.Tone);
                layer.DrawRect(new Rect2(at, new Vector2(1f, h)), new Color(0f, 0f, 0f, 0.42f));
                if (w > 2f)
                {
                    layer.DrawRect(new Rect2(at.X + 1f, at.Y, 1f, h), new Color(1f, 1f, 1f, 0.08f));
                }

                // A knot or a long streak of grain on a few boards.
                if (seed % 5 == 0 && w > 20f && h >= 3f)
                {
                    float x = at.X + 4f + (seed / 7 % (int)(w - 14f));
                    layer.DrawRect(new Rect2(x, at.Y + MathF.Floor(h / 2f), 3f + (seed % 9), 1f), new Color(0f, 0f, 0f, 0.18f));
                }

                break;
            case SurfaceDetailKind.PlankGap:
                layer.DrawRect(a, new Color(0.07f, 0.05f, 0.05f, 0.92f));
                layer.DrawRect(new Rect2(at.X, at.Y + h - 1f, w, 1f), new Color(0.55f, 0.42f, 0.28f, 0.7f));

                // The broken ends are ragged.
                for (int y = 0; y < (int)h; y++)
                {
                    int left = (seed >> (y % 12)) & 3;
                    int right = (seed >> ((y + 5) % 12)) & 3;
                    layer.DrawRect(new Rect2(at.X - left, at.Y + y, left, 1f), new Color(0.07f, 0.05f, 0.05f, 0.92f));
                    layer.DrawRect(new Rect2(at.X + w, at.Y + y, right, 1f), new Color(0.07f, 0.05f, 0.05f, 0.92f));
                }

                break;
            case SurfaceDetailKind.PieceTone or SurfaceDetailKind.PieceBoard:
                if (detail.Tone != 0f)
                {
                    Block(layer, detail, PieceLook.Face, 0, detail.Tone < 0f ? new Color(0.04f, 0.02f, 0.02f, -detail.Tone * 1.35f) : new Color(1f, 0.94f, 0.82f, detail.Tone));
                }

                if (detail.Kind == SurfaceDetailKind.PieceBoard)
                {
                    Block(layer, detail, PieceLook.Joint, 0, Colors.White);
                }

                break;
            case SurfaceDetailKind.PieceCrack:
                Block(layer, detail, PieceLook.Crack, seed % 3, Colors.White);
                break;
            case SurfaceDetailKind.PieceChip:
                Block(layer, detail, PieceLook.Chip, seed % 4, Colors.White);
                break;
            case SurfaceDetailKind.PieceGone:
                Block(layer, detail, PieceLook.Gone, 0, Colors.White);
                break;
            case SurfaceDetailKind.PieceLoose:
                Block(layer, detail, PieceLook.Loose, 0, Colors.White);
                break;
            case SurfaceDetailKind.Tile:
                Shade(layer, new Rect2(at + Vector2.One, a.Size - Vector2.One), detail.Tone);
                break;
            case SurfaceDetailKind.TileCrack:
                Crack(layer, a, seed);
                break;
            case SurfaceDetailKind.TileChip:
                {
                    int corner = seed % 4;
                    int reach = Math.Max(3, (int)(Math.Min(w, h) / 2f) - (seed % 2));
                    for (int row = 0; row < reach; row++)
                    {
                        float length = reach - row;
                        float x = corner % 2 == 0 ? at.X + 1f : at.X + w - length;
                        float y = corner < 2 ? at.Y + 1f + row : at.Y + h - 1f - row;
                        layer.DrawRect(new Rect2(x, y, length, 1f), screed.Shadowed(0.15f));
                        layer.DrawRect(new Rect2(corner % 2 == 0 ? x + length : x - 1f, y, 1f, 1f), new Color(0f, 0f, 0f, 0.35f));
                    }

                    break;
                }

            case SurfaceDetailKind.TileGone:
                layer.DrawRect(a, screed);
                layer.DrawRect(new Rect2(at, new Vector2(w, 1f)), new Color(0f, 0f, 0f, 0.5f));
                layer.DrawRect(new Rect2(at, new Vector2(1f, h)), new Color(0f, 0f, 0f, 0.4f));
                layer.DrawRect(new Rect2(at.X, at.Y + h - 1f, w, 1f), new Color(1f, 1f, 1f, 0.14f));
                for (int i = 0; i < (int)(w * h / 16f); i++)
                {
                    int bits = (seed * (i + 3)) & 0xffff;
                    layer.DrawRect(new Rect2(at.X + 2f + (bits % Math.Max(1, (int)w - 4)), at.Y + 2f + (bits / 64 % Math.Max(1, (int)h - 4)), 1f + (bits % 2), 1f), (bits & 1) == 0 ? new Color(0f, 0f, 0f, 0.28f) : new Color(1f, 1f, 1f, 0.14f));
                }

                break;
            case SurfaceDetailKind.Blotch or SurfaceDetailKind.Wear:
                layer.DrawTextureRect(Patch(seed % shapes), a, false, detail.Tone < 0f ? new Color(0.05f, 0.03f, 0.04f, -detail.Tone * 1.3f) : new Color(1f, 0.95f, 0.85f, detail.Tone * 1.1f));
                break;
            case SurfaceDetailKind.Threadbare:
                {
                    Color backing = new(0.72f, 0.66f, 0.54f, 0.3f);
                    layer.DrawTextureRect(Patch(seed % shapes), a, false, backing);
                    layer.DrawTextureRect(Patch((seed + 1) % shapes), a.Grow(-Math.Max(2f, h / 4f)), false, backing);
                    // Flecks of the weave showing through, off any line.
                    for (int i = 0; i < (int)(w * h / 24f); i++)
                    {
                        int bits = (seed * (i + 11)) & 0xffff;
                        float x = at.X + (w * 0.2f) + (bits % Math.Max(1, (int)(w * 0.6f)));
                        float y = at.Y + (h * 0.2f) + (bits / 97 % Math.Max(1, (int)(h * 0.6f)));
                        layer.DrawRect(new Rect2(MathF.Floor(x), MathF.Floor(y), 1f + (bits % 2), 1f), new Color(0.2f, 0.15f, 0.1f, 0.4f));
                    }

                    break;
                }

            case SurfaceDetailKind.Torn:
                {
                    // The hole narrows toward its ends, and a flap of the sheet curls back along the top.
                    for (int row = 0; row < (int)h; row++)
                    {
                        float t = Math.Abs(((row + 0.5f) / h * 2f) - 1f);
                        float length = MathF.Floor(w * (1f - (t * t * 0.7f)));
                        float x = at.X + MathF.Floor((w - length) / 2f) + ((seed >> (row % 14)) & 3) - 1f;
                        layer.DrawRect(new Rect2(x, at.Y + row, length, 1f), (row & 1) == 0 ? screed : screed.Shadowed(0.08f));
                        layer.DrawRect(new Rect2(x - 1f, at.Y + row, 1f, 1f), new Color(0f, 0f, 0f, 0.45f));
                        layer.DrawRect(new Rect2(x + length, at.Y + row, 1f, 1f), new Color(1f, 1f, 1f, 0.3f));
                    }

                    float flap = MathF.Floor(w * 0.45f);
                    layer.DrawRect(new Rect2(at.X + (seed % Math.Max(1, (int)(w - flap))), at.Y - 2f, flap, 3f), new Color(0.82f, 0.77f, 0.64f, 0.85f));
                    break;
                }

            case SurfaceDetailKind.Seam:
                layer.DrawRect(new Rect2(at, new Vector2(1f, h)), new Color(0f, 0f, 0f, 0.3f));
                layer.DrawRect(new Rect2(at.X + 1f, at.Y, 1f, h), new Color(1f, 1f, 1f, 0.1f));
                break;
            case SurfaceDetailKind.EdgeDirt:
                for (int row = 0; row < (int)h; row++)
                {
                    float fade = 1f - (row / h);
                    float inset = ((seed >> (row % 14)) & 7) + row;
                    if (w > inset * 2f)
                    {
                        layer.DrawRect(new Rect2(at.X + inset, at.Y + row, w - (inset * 2f), 1f), new Color(0.05f, 0.04f, 0.03f, -detail.Tone * 1.2f * fade));
                    }
                }

                for (int i = 0; i < (int)(w / 6f); i++)
                {
                    int bits = (seed * (i + 7)) & 0xffff;
                    layer.DrawRect(new Rect2(at.X + (bits % (int)w), at.Y + (bits / 128 % (int)h), 1f + (bits % 2), 1f), new Color(0.08f, 0.06f, 0.05f, 0.5f));
                }

                break;
            case SurfaceDetailKind.Drop:
                Shade(layer, a, detail.Tone);
                layer.DrawRect(new Rect2(at, new Vector2(1f, h)), new Color(0f, 0f, 0f, 0.16f));
                break;
            case SurfaceDetailKind.PictureGhost:
                layer.DrawRect(a, new Color(1f, 0.97f, 0.9f, detail.Tone));
                layer.DrawRect(new Rect2(at.X, at.Y + h, w, 1f), new Color(0f, 0f, 0f, 0.28f));
                layer.DrawRect(new Rect2(at.X + w, at.Y + 1f, 1f, h), new Color(0f, 0f, 0f, 0.2f));
                layer.DrawRect(new Rect2(at.X, at.Y - 1f, w, 1f), new Color(0f, 0f, 0f, 0.14f));
                layer.DrawRect(new Rect2(at.X + MathF.Floor(w / 2f), at.Y - 4f, 1f, 2f), new Color(0.1f, 0.08f, 0.08f, 0.8f));
                break;
            case SurfaceDetailKind.TideMark:
                for (int column = 0; column < (int)w; column += 2)
                {
                    float wave = MathF.Sin((column + (seed % 50)) * 0.11f) + MathF.Sin((column + (seed % 31)) * 0.29f);
                    float ends = Math.Min(1f, Math.Min(column, w - column) / 12f);
                    float reach = MathF.Floor((h - 3f + (wave * 1.6f)) * ends);
                    if (reach < 2f)
                    {
                        continue;
                    }

                    float top = at.Y + h - reach;
                    layer.DrawRect(new Rect2(at.X + column, top, 2f, reach), new Color(0.16f, 0.15f, 0.08f, -detail.Tone * 0.9f));
                    layer.DrawRect(new Rect2(at.X + column, top, 2f, 1f), new Color(0.22f, 0.17f, 0.07f, -detail.Tone * 2f));
                }

                break;
            case SurfaceDetailKind.Scuff:
                layer.DrawRect(new Rect2(at, new Vector2(w, 1f)), new Color(0.06f, 0.05f, 0.06f, -detail.Tone * 1.3f));
                layer.DrawRect(new Rect2(at.X + 2f, at.Y + 1f, MathF.Max(1f, w - 5f), 1f), new Color(0.06f, 0.05f, 0.06f, -detail.Tone * 0.7f));
                break;
            case SurfaceDetailKind.Brick:
                Shade(layer, new Rect2(at.X + 1f, at.Y + 1f, w - 1f, h - 1f), detail.Tone * 1.3f);
                break;
            case SurfaceDetailKind.WallTileGone:
                layer.DrawRect(a, screed.Shadowed(0.2f));
                layer.DrawRect(new Rect2(at, new Vector2(w, 1f)), new Color(0f, 0f, 0f, 0.5f));
                layer.DrawRect(new Rect2(at, new Vector2(1f, h)), new Color(0f, 0f, 0f, 0.4f));
                for (float y = at.Y + 2f; y < at.Y + h - 1f; y += 2f)
                {
                    layer.DrawRect(new Rect2(at.X + 1f, y, w - 2f, 1f), new Color(1f, 1f, 1f, 0.12f));
                }

                break;
            case SurfaceDetailKind.Rust:
                layer.DrawRect(new Rect2(at.X, at.Y, w, 2f), new Color(0.42f, 0.2f, 0.08f, 0.55f));
                for (int column = 0; column < (int)w; column++)
                {
                    float run = MathF.Floor(h * (0.3f + (0.7f * (((seed >> (column * 3)) & 7) / 7f))));
                    layer.DrawRect(new Rect2(at.X + column, at.Y + 2f, 1f, run * 0.5f), new Color(0.46f, 0.23f, 0.09f, 0.34f));
                    layer.DrawRect(new Rect2(at.X + column, at.Y + 2f + (run * 0.5f), 1f, run * 0.5f), new Color(0.46f, 0.23f, 0.09f, 0.16f));
                }

                break;
        }
    }

    // The part of a block that is on the floor, from its small shared texture.
    private static void Block(CanvasItem layer, SurfaceDetail detail, PieceLook look, int variant, Color tint)
    {
        (FloorPattern, int, PieceLook, int) key = (detail.Pattern, detail.Shape, look, variant);
        if (!pieces.TryGetValue(key, out Texture2D? texture))
        {
            texture = PaintBlock(detail.Pattern, detail.Shape, look, variant).ToTexture();
            pieces[key] = texture;
        }

        layer.DrawTextureRectRegion(texture, detail.Area, new Rect2(detail.Area.Position - detail.Origin, detail.Area.Size), tint);
    }

    private static PixelCanvas PaintBlock(FloorPattern pattern, int index, PieceLook look, int variant)
    {
        FloorPieceShape shape = FloorPatterns.Shapes(pattern)[index];
        bool wood = FloorPatterns.IsWood(pattern);
        PixelCanvas c = new(shape.Width, shape.Height + (look == PieceLook.Loose ? 3 : 0));
        List<(int X, int Y)> face = [];
        for (int y = 0; y < shape.Height; y++)
        {
            for (int x = 0; x < shape.Width; x++)
            {
                if (shape.Face[(y * shape.Width) + x])
                {
                    face.Add((x, y));
                }
            }
        }

        switch (look)
        {
            case PieceLook.Face:
                foreach ((int x, int y) in face)
                {
                    c.Put(x, y, Colors.White);
                }

                break;
            case PieceLook.Joint:
                // The square end of a diagonal board.
                int first = face.Min(p => p.X - p.Y);
                foreach ((int x, int y) in face.Where(p => p.X - p.Y < first + 2))
                {
                    c.Put(x, y, new Color(0f, 0f, 0f, 0.45f));
                }

                break;
            case PieceLook.Gone:
                for (int y = 0; y < shape.Height; y++)
                {
                    for (int x = 0; x < shape.Width; x++)
                    {
                        if (!shape.Has(x, y))
                        {
                            continue;
                        }

                        bool lip = !shape.Has(x, y - 1) || !shape.Has(x - 1, y);
                        bool sill = !shape.Has(x, y + 1);
                        Color ground = wood ? new Color(0.11f, 0.08f, 0.07f) : screed.Shadowed(((x * 7) + (y * 13)) % 11 == 0 ? 0.25f : 0.04f);
                        c.Put(x, y, lip ? ground.Shadowed(0.45f) : sill ? (wood ? new Color(0.47f, 0.35f, 0.23f) : ground.Highlighted(0.2f)) : ground);
                    }
                }

                break;
            case PieceLook.Crack:
                {
                    // Wood splits along its length; tile cracks across.
                    int low = face.Min(p => p.X + p.Y);
                    int high = face.Max(p => p.X + p.Y);
                    bool along = shape.Width >= shape.Height;
                    int wander = ((along ? shape.Height : shape.Width) / 2) + variant - 1;
                    int length = along ? shape.Width : shape.Height;
                    for (int i = 0; i < length; i++)
                    {
                        wander += (i * (variant + 3)) % 5 == 0 ? 1 : ((i * (variant + 2)) % 7 == 3 ? -1 : 0);
                        (int x, int y) = pattern == FloorPattern.Diagonal
                            ? ((low + high) / 2 - i + (variant % 2), i)
                            : (along ? (i, wander) : (wander, i));
                        if (face.Contains((x, y)))
                        {
                            c.Put(x, y, new Color(0.07f, 0.05f, 0.05f, 0.72f));
                        }
                    }

                    break;
                }

            case PieceLook.Chip:
                {
                    int sx = variant % 2 == 0 ? 1 : -1;
                    int sy = variant < 2 ? 1 : -1;
                    (int cx, int cy) = face.MinBy(p => (p.X * sx) + (p.Y * sy));
                    int reach = Math.Clamp(face.Count / 12, 2, 5);
                    foreach ((int x, int y) in face)
                    {
                        int away = Math.Abs(x - cx) + Math.Abs(y - cy);
                        if (away < reach)
                        {
                            c.Put(x, y, wood ? new Color(0.14f, 0.1f, 0.08f, 0.9f) : screed.Shadowed(0.15f));
                        }
                        else if (away == reach)
                        {
                            c.Put(x, y, wood ? new Color(0.8f, 0.66f, 0.46f, 0.55f) : new Color(0f, 0f, 0f, 0.35f));
                        }
                    }

                    break;
                }

            case PieceLook.Loose:
                foreach ((int x, int y) in face)
                {
                    c.Put(x, y + 3, new Color(0f, 0f, 0f, 0.38f));
                }

                foreach ((int x, int y) in face)
                {
                    bool top = !shape.Has(x, y - 1);
                    bool under = !shape.Has(x, y + 1);
                    Color board = new(0.5f, 0.36f, 0.23f);
                    c.Put(x, y, top ? board.Highlighted(0.22f) : under ? board.Shadowed(0.35f) : ((x + (y * 3)) % 7 == 0 ? board.Shadowed(0.14f) : board));
                }

                break;
        }

        return c;
    }

    private static void Shade(CanvasItem layer, Rect2 area, float tone)
    {
        if (tone != 0f)
        {
            layer.DrawRect(area, tone < 0f ? new Color(0.04f, 0.02f, 0.02f, -tone * 1.35f) : new Color(1f, 0.94f, 0.82f, tone));
        }
    }

    private static void Crack(CanvasItem layer, Rect2 tile, int seed)
    {
        Color dark = new(0.08f, 0.06f, 0.07f, 0.6f);
        int w = (int)tile.Size.X;
        int h = (int)tile.Size.Y;
        bool across = seed % 2 == 0;
        int length = across ? w : h;
        int wander = 2 + (seed % Math.Max(1, (across ? h : w) - 4));
        for (int i = 1; i < length; i++)
        {
            wander = Math.Clamp(wander + (((seed >> (i % 16)) & 3) == 0 ? 1 : (((seed >> ((i + 7) % 16)) & 3) == 0 ? -1 : 0)), 1, (across ? h : w) - 1);
            Vector2 pixel = across ? new Vector2(i, wander) : new Vector2(wander, i);
            layer.DrawRect(new Rect2(tile.Position + pixel, Vector2.One), dark);
        }
    }

    // A rounded, ragged patch of white pixels, thinned by dithering toward its edge, which the caller tints.
    private static Texture2D Patch(int shape)
    {
        if (patches.TryGetValue(shape, out Texture2D? texture))
        {
            return texture;
        }

        int width = 48;
        int height = 24;
        PixelCanvas canvas = new(width, height);
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float nx = (x + 0.5f - (width / 2f)) / (width / 2f);
                float ny = (y + 0.5f - (height / 2f)) / (height / 2f);
                float angle = MathF.Atan2(ny, nx);
                float edge = 0.82f + (0.12f * MathF.Sin((angle * (3 + shape)) + shape)) + (0.06f * MathF.Sin((angle * (7 + shape)) + (shape * 2)));
                float d = MathF.Sqrt((nx * nx) + (ny * ny)) / edge;
                float alpha = d < 0.55f ? 1f : (d < 0.8f ? (((x + y) & 1) == 0 ? 1f : 0.6f) : (d < 1f ? (((x + y) & 1) == 0 ? 0.5f : 0f) : 0f));
                if (alpha > 0f)
                {
                    canvas.Set(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
        }

        texture = canvas.ToTexture();
        patches[shape] = texture;
        return texture;
    }
}
