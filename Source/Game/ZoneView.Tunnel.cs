namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private static readonly Color ceiling = new(0.025f, 0.028f, 0.04f);

    private static readonly Color ledge = new(0.07f, 0.07f, 0.09f);

    private void BuildTunnel()
    {
        AddChild(new DrawLayer(layer => layer.DrawRect(new Rect2(-400, -200, Zone.Width + 800, CityMap.ZoneHeight + 400), new Color(0.012f, 0.013f, 0.02f)), -9));
        AddChild(Entities);
        AddChild(new AmbientLife(world, this, Zone));
    }

    private List<TunnelMark>? wallWear;

    private List<TunnelMark> WallWear => wallWear ??= TunnelWearPlan.Wall(Zone.Seed, Zone.Access, Zone.Width, Zone.Floor.Position.Y);

    // The wear of one band of floor within a chunk.
    private void PaintFloorWear(DrawLayer layer, float x0, float x1, float top, float bottom)
        => new TunnelWearArt(layer, Zone.Access, x0, x1).Draw(TunnelWearPlan.Floor(Zone.Seed, Zone.Width, top, bottom));

    private void PaintWallWear(DrawLayer layer, float x0, float x1)
        => new TunnelWearArt(layer, Zone.Access, x0, x1).Draw(WallWear);

    // The scattered streaks and ripples are counted from the start of a chunk, so each chunk draws its own.
    private float Scatter(int i, int salt, float x0)
        => Hash(i + ((int)x0 * 7), salt);

    private float Hash(int x, int y)
        => (((((x * 73856093) ^ (y * 19349663) ^ (Zone.Seed * 83492791)) >> 4) & 1023) / 1023f);

    private void BuildTunnelChunk(int index)
    {
        (float x0, float x1) = StreetChunking.Span(index, Zone.Width);
        DrawLayer ground = new(layer => PaintTunnelChunk(layer, x0, x1), -5);
        AddChild(ground);
        MoveChild(ground, 0);

        // The wall pieces go over every ground chunk, so a neighbour painted later never cuts one that reaches across the seam.
        List<TunnelWallPiece> pieces = [.. WallPieces.Where(p => StreetChunking.IndexOf(p.At.X, Zone.Width) == index)];
        List<StreetProp> pipes = [.. Zone.StreetProps.Where(p => p.Id == "drip_pipe" && StreetChunking.IndexOf(p.Position.X, Zone.Width) == index)];
        // The runs of the drip pipes go behind whatever is hung on the wall, also a piece that reaches over from the next chunk,
        // so they share the depth of the ground and are added after every ground chunk.
        DrawLayer risers = new(layer => PaintPipeRisers(layer, pipes), -5);
        AddChild(risers);
        DrawLayer wall = new(layer => PaintWallPieces(layer, pieces), -4);
        AddChild(wall);
        Node2D items = new() { YSortEnabled = true };
        Entities.AddChild(items);
        StreetChunk chunk = new() { Ground = ground, Items = items, Wall = wall, Risers = risers };
        chunks[index] = chunk;
        bool Inside(float x)
            => StreetChunking.IndexOf(x, Zone.Width) == index;

        foreach (GateInfo gate in Zone.Gates.Where(g => Inside(g.Position)))
        {
            AddAccessGate(gate, items);
        }

        AddTunnelLamps(chunk, items, Inside);

        // As on a street, a tag or pipe run that would be painted over an earlier one is left unpainted.
        HashSet<int> overpainted = StreetPropCatalog.Overpainted(Zone.StreetProps);
        foreach ((StreetProp prop, int propIndex) in Zone.StreetProps.Select((p, i) => (p, i)).Where(t => Inside(t.p.Position.X) && !overpainted.Contains(t.i)))
        {
            StreetPropDef def = StreetPropCatalog.Get(prop.Id);
            Texture2D texture = prop.Id == "tunnel_pillar" ? ArtLibrary.TunnelPillar(Zone.Access, prop.Seed) : ArtLibrary.StreetProp(prop.Id, StreetLooks.Seed(Zone.StreetProps, propIndex));
            Vector2 at = TagPlaces.TryGetValue(propIndex, out float tagX) ? new Vector2(tagX, prop.Position.Y) : prop.Position;
            Sprite2D propSprite = AddShadowed(texture, at, def.FootWidth, prop.Flip, items);
            RegisterStreetContainer(propIndex, prop, propSprite, chunk);
            if (def.Height >= 10 && TunnelWater.At(Zone, prop.Position))
            {
                AddWaterline(propSprite, prop.Flip);
            }

            RegisterCan(propIndex, prop, propSprite, prop.Seed % StreetArt.Variants(prop.Id), chunk);

            if (prop.Id == "fire_barrel")
            {
                AddBarrelFire(chunk, items, prop);
            }
            else if (AddPropFire(items, prop) is { } fire)
            {
                chunk.Fires.Add(fire);
            }
        }

        if (Zone.Access == AccessType.Catacomb)
        {
            for (float x = 200f; x < Zone.Width - 100f; x += 400f)
            {
                if (Inside(x))
                {
                    chunk.Fires.Add(AddFire(items, new Vector2(x, Zone.Floor.Position.Y - 62f), 190f, 0.9f, false, (int)x));
                }
            }
        }
    }

    // The water is a child of the holder after the sprite, so it covers the foot of the prop and nothing else.
    private static void AddWaterline(Sprite2D sprite, bool flip)
    {
        if (WaterlineArt.Foot(sprite.Texture, flip) is { } foot)
        {
            sprite.GetParent().AddChild(new DrawLayer(layer => WaterlineArt.Draw(layer, foot.Left, foot.Right), 0));
        }
    }

    private List<TunnelLight>? tunnelLights;

    private Dictionary<int, float>? tagPlaces;

    private Dictionary<int, float> TagPlaces => tagPlaces ??= TunnelDecor.TagPlaces(Zone, WallPieces);

    private void AddTunnelLamps(StreetChunk chunk, Node2D items, Func<float, bool> inside)
    {
        tunnelLights ??= TunnelDecor.Lights(Zone, WallPieces);
        foreach (TunnelLight source in tunnelLights.Where(l => inside(l.At.X)))
        {
            // Only a hole in the road overhead lets a beam be seen; stairs just spill light at their foot.
            bool open = source.Kind == TunnelLightKind.Shaft && Zone.Gates.Any(g => g.Position == source.At.X && g.Side == GateSide.North && g.Kind is GateKind.Manhole or GateKind.LargeSewer);
            TunnelLampNode lamp = new(source.Kind, source.At, open ? source.At.Y - tunnelCeiling : 0f);
            // A beam hangs in front of the ladder it falls past, everything else is part of the wall.
            if (open)
            {
                lamp.ZIndex = 1;
            }

            items.AddChild(lamp);
            chunk.Lamps.Add(lamp);
        }
    }

    // Where a tunnel's wall meets the black of its ceiling.
    private static readonly float tunnelCeiling = 40f;

    // A drip pipe comes down out of the ceiling; without the run above it the prop would start in thin air.
    private static void PaintPipeRisers(DrawLayer layer, List<StreetProp> pipes)
    {
        foreach (StreetProp prop in pipes)
        {
            float top = prop.Position.Y - StreetPropCatalog.Get(prop.Id).Height;
            int height = (int)(top - tunnelCeiling);
            if (height > 0)
            {
                // The pipe of the prop is centred on the middle of its sprite, either way round.
                layer.DrawTexture(ArtLibrary.PipeRiser(height), new Vector2(prop.Position.X - 4f, tunnelCeiling));
            }
        }
    }

    private List<TunnelWallPiece>? wallPieces;

    private List<TunnelWallPiece> WallPieces => wallPieces ??= TunnelWall.Plan(Zone);

    private static void PaintWallPieces(DrawLayer layer, List<TunnelWallPiece> pieces)
    {
        foreach (TunnelWallPiece piece in pieces)
        {
            layer.DrawTexture(ArtLibrary.TunnelWallPiece(piece.Id, piece.Seed), piece.Rect.Position);
        }
    }

    /// <summary>Gets how far below the foot of a burning barrel the position of its fire is put, so the flame starts at the rim of the barrel.</summary>
    public static readonly float BarrelFireDrop = -1f;

    private void AddBarrelFire(StreetChunk chunk, Node2D items, StreetProp prop)
    {
        // The flame of a fire starts 22 px above its position, so this puts it on the rim of the barrel instead of floating above the painted fire.
        FireLight fire = AddFire(items, prop.Position + new Vector2(0, BarrelFireDrop), 140f, 1f, false, prop.Seed);
        chunk.Fires.Add(fire);
    }

    private void PaintTunnelChunk(DrawLayer layer, float x0, float x1)
    {
        float width = x1 - x0;
        float top = Zone.Floor.Position.Y;
        float bottom = Zone.Floor.End.Y;
        layer.DrawRect(new Rect2(x0, 0, width, 60), ceiling);
        switch (Zone.Access)
        {
            case AccessType.Subway:
                PaintSubway(layer, x0, x1, top, bottom);
                break;
            case AccessType.Sewer:
                PaintSewer(layer, x0, x1, top, bottom);
                break;
            case AccessType.LargeSewer:
                PaintLargeSewer(layer, x0, x1, top, bottom);
                break;
            default:
                PaintCatacomb(layer, x0, x1, top, bottom);
                break;
        }

        // The ceiling and the far corners of the view fall into black.
        Fade(layer, x0, 40, width, 90, 0.9f, 0f);
        layer.DrawRect(new Rect2(x0, bottom, width, CityMap.ZoneHeight - bottom), ledge);
        layer.DrawRect(new Rect2(x0, bottom, width, 1), new Color(0.28f, 0.28f, 0.32f));
        Fade(layer, x0, bottom - 14, width, 14, 0f, 0.5f);
    }

    private void PaintSubway(DrawLayer layer, float x0, float x1, float top, float bottom)
    {
        float width = x1 - x0;
        layer.DrawRect(new Rect2(x0, 60, width, top - 60), new Color(0.2f, 0.27f, 0.27f));
        for (float x = x0 - (x0 % 16f); x < x1; x += 16f)
        {
            for (float y = 60; y < top; y += 10f)
            {
                float h = Hash((int)(x / 16f), (int)(y / 10f));
                if (h < 0.35f)
                {
                    layer.DrawRect(new Rect2(x, y, 16, 10), new Color(0.2f, 0.27f, 0.27f).Lightened((h - 0.17f) * 0.5f));
                }
            }

            layer.DrawRect(new Rect2(x, 60, 1, top - 60), new Color(0.1f, 0.14f, 0.14f));
        }

        for (float y = 60; y < top; y += 10f)
        {
            layer.DrawRect(new Rect2(x0, y, width, 1), new Color(0.1f, 0.14f, 0.14f));
        }

        layer.DrawRect(new Rect2(x0, 166, width, 7), TunnelWearPlan.Band(Zone.Seed));
        layer.DrawRect(new Rect2(x0, 173, width, 2), new Color(0.12f, 0.1f, 0.06f));
        PaintWallWear(layer, x0, x1);
        for (float x = x0 - (x0 % 160f); x < x1; x += 160f)
        {
            layer.DrawRect(new Rect2(x, 40, 12, top - 40), new Color(0.07f, 0.09f, 0.1f));
            layer.DrawRect(new Rect2(x, 40, 2, top - 40), new Color(0.3f, 0.34f, 0.34f));
            layer.DrawRect(new Rect2(x - 4, top - 10, 20, 10), new Color(0.1f, 0.12f, 0.13f));
        }

        // Streaks of water and grime down the tiles.
        for (int i = 0; i < (int)(width / 40f); i++)
        {
            float x = x0 + (Scatter(i, 7, x0) * width);
            layer.DrawRect(new Rect2(x, 70 + (Scatter(i, 9, x0) * 40f), 2, 60 + (Scatter(i, 3, x0) * 70f)), new Color(0.02f, 0.03f, 0.03f, 0.3f));
        }

        float platformEnd = top + 34f;
        PaintFloorTiles(layer, x0, x1, top, platformEnd, new Color(0.3f, 0.31f, 0.33f));
        PaintFloorWear(layer, x0, x1, top, platformEnd - 5f);
        layer.DrawRect(new Rect2(x0, platformEnd - 5f, width, 3), new Color(0.66f, 0.55f, 0.14f));
        layer.DrawRect(new Rect2(x0, platformEnd - 2f, width, 3), new Color(0.12f, 0.12f, 0.14f));
        float trackTop = platformEnd + 1f;
        float trackBottom = bottom - 22f;
        layer.DrawRect(new Rect2(x0, trackTop, width, trackBottom - trackTop), new Color(0.11f, 0.1f, 0.1f));
        for (float x = x0 - (x0 % 18f); x < x1; x += 18f)
        {
            layer.DrawRect(new Rect2(x, trackTop + 8, 5, trackBottom - trackTop - 14), new Color(0.2f, 0.14f, 0.1f));
            layer.DrawRect(new Rect2(x, trackTop + 8, 1, trackBottom - trackTop - 14), new Color(0.3f, 0.22f, 0.16f));
        }

        foreach (float y in new[] { trackTop + 14f, trackBottom - 18f })
        {
            layer.DrawRect(new Rect2(x0, y, width, 3), new Color(0.52f, 0.54f, 0.58f));
            layer.DrawRect(new Rect2(x0, y + 3, width, 2), new Color(0.1f, 0.1f, 0.12f));
        }

        for (int i = 0; i < (int)(width / 12f); i++)
        {
            layer.DrawRect(new Rect2(x0 + (Scatter(i, 21, x0) * width), trackTop + (Scatter(i, 22, x0) * (trackBottom - trackTop)), 3, 2), new Color(0.2f, 0.19f, 0.18f));
        }

        layer.DrawRect(new Rect2(x0, trackBottom, width, 3), new Color(0.66f, 0.55f, 0.14f));
        PaintFloorTiles(layer, x0, x1, trackBottom + 3f, bottom, new Color(0.26f, 0.27f, 0.29f));
        PaintFloorWear(layer, x0, x1, trackBottom + 3f, bottom - 2f);
        foreach (GateInfo gate in Zone.Gates.Where(g => g.Side == GateSide.North && g.Kind == GateKind.StationStairs))
        {
            float sx = gate.Position - 70f;
            if (sx + 140f < x0 || sx > x1)
            {
                continue;
            }

            layer.DrawRect(new Rect2(sx, 100, 140, 24), new Color(0.04f, 0.05f, 0.05f));
            layer.DrawRect(new Rect2(sx + 2, 102, 136, 20), new Color(0.12f, 0.3f, 0.26f));
            for (int i = 0; i < 6; i++)
            {
                layer.DrawRect(new Rect2(sx + 12 + (i * 17f), 108, 11, 7), new Color(0.82f, 0.84f, 0.74f));
            }

            layer.DrawRect(new Rect2(sx + 2, 122, 136, 2), new Color(0.78f, 0.62f, 0.14f));
        }
    }

    private void PaintFloorTiles(DrawLayer layer, float x0, float x1, float y0, float y1, Color color)
    {
        layer.DrawRect(new Rect2(x0, y0, x1 - x0, y1 - y0), color);
        for (float x = x0 - (x0 % 24f); x < x1; x += 24f)
        {
            layer.DrawRect(new Rect2(x, y0, 1, y1 - y0), color.Darkened(0.35f));
        }

        for (float y = y0 + 12f; y < y1; y += 12f)
        {
            layer.DrawRect(new Rect2(x0, y, x1 - x0, 1), color.Darkened(0.3f));
        }

        for (float x = x0 - (x0 % 24f); x < x1; x += 24f)
        {
            for (float y = y0; y < y1; y += 12f)
            {
                float h = Hash((int)(x / 24f), (int)(y / 12f) + 40);
                if (h < 0.22f)
                {
                    layer.DrawRect(new Rect2(x + 1, y + 1, 23, 11), color.Lightened((h - 0.11f) * 0.8f));
                }
            }
        }
    }

    private void PaintSewer(DrawLayer layer, float x0, float x1, float top, float bottom)
    {
        float width = x1 - x0;
        Color mortar = new(0.07f, 0.06f, 0.06f);
        layer.DrawRect(new Rect2(x0, 60, width, top - 60), mortar);
        for (float y = 60; y < top; y += 8f)
        {
            int row = (int)(y / 8f);
            for (float x = x0 - (x0 % 16f) - ((row % 2) * 8f); x < x1; x += 16f)
            {
                float h = Hash((int)(x / 16f), row);
                Color brick = new(0.24f + (h * 0.1f), 0.17f + (h * 0.07f), 0.14f + (h * 0.05f));
                layer.DrawRect(new Rect2(x + 1, y + 1, 14, 6), brick);
                layer.DrawRect(new Rect2(x + 1, y + 1, 14, 1), brick.Lightened(0.18f));
            }
        }

        PaintWallWear(layer, x0, x1);
        foreach ((float y, float thick) in new[] { (96f, 12f), (126f, 7f) })
        {
            layer.DrawRect(new Rect2(x0, y, width, thick), new Color(0.3f, 0.2f, 0.14f));
            layer.DrawRect(new Rect2(x0, y, width, 2), new Color(0.52f, 0.36f, 0.24f));
            layer.DrawRect(new Rect2(x0, y + thick - 2, width, 2), new Color(0.12f, 0.08f, 0.06f));
            for (float x = x0 - (x0 % 110f); x < x1; x += 110f)
            {
                layer.DrawRect(new Rect2(x, y - 2, 6, thick + 4), new Color(0.18f, 0.13f, 0.1f));
            }
        }

        for (float x = x0 - (x0 % 380f) + 120f; x < x1; x += 380f)
        {
            layer.DrawRect(new Rect2(x, 108, 9, top - 108), new Color(0.26f, 0.2f, 0.16f));
            layer.DrawRect(new Rect2(x, 108, 2, top - 108), new Color(0.46f, 0.36f, 0.28f));
        }

        for (int i = 0; i < (int)(width / 30f); i++)
        {
            float x = x0 + (Scatter(i, 5, x0) * width);
            float h = 40 + (Scatter(i, 6, x0) * 80f);
            layer.DrawRect(new Rect2(x, top - h, 3 + (Scatter(i, 8, x0) * 4f), h), new Color(0.12f, 0.2f, 0.12f, 0.35f));
        }

        PaintFloorTiles(layer, x0, x1, top, top + 36f, new Color(0.17f, 0.17f, 0.19f));
        PaintFloorWear(layer, x0, x1, top, top + 36f);
        float waterTop = top + TunnelWater.ChannelTop;
        float waterBottom = waterTop + TunnelWater.ChannelDepth;
        layer.DrawRect(new Rect2(x0, waterTop, width, waterBottom - waterTop), new Color(0.06f, 0.12f, 0.1f));
        for (int i = 0; i < (int)(width / 10f); i++)
        {
            float x = x0 + (Scatter(i, 31, x0) * width);
            float y = waterTop + 4f + (Scatter(i, 32, x0) * (waterBottom - waterTop - 8f));
            layer.DrawRect(new Rect2(x, y, 8 + (Scatter(i, 33, x0) * 14f), 1), new Color(0.36f, 0.52f, 0.46f, 0.5f));
        }

        layer.DrawRect(new Rect2(x0, waterTop, width, 2), new Color(0.04f, 0.05f, 0.05f));
        layer.DrawRect(new Rect2(x0, waterBottom, width, 2), new Color(0.32f, 0.32f, 0.34f));
        PaintFloorTiles(layer, x0, x1, waterBottom + 2f, bottom, new Color(0.19f, 0.19f, 0.21f));
        for (int i = 0; i < (int)(width / 50f); i++)
        {
            float x = x0 + (Scatter(i, 41, x0) * width);
            layer.DrawRect(new Rect2(x, waterBottom + 6f + (Scatter(i, 42, x0) * 30f), 16 + (Scatter(i, 43, x0) * 18f), 3), new Color(0.1f, 0.18f, 0.16f, 0.8f));
        }

        PaintFloorWear(layer, x0, x1, waterBottom + 3f, bottom - 2f);
    }

    private void PaintLargeSewer(DrawLayer layer, float x0, float x1, float top, float bottom)
    {
        float width = x1 - x0;
        layer.DrawRect(new Rect2(x0, 60, width, top - 60), new Color(0.2f, 0.22f, 0.24f));
        for (float x = x0 - (x0 % 96f); x < x1; x += 96f)
        {
            layer.DrawRect(new Rect2(x, 60, 2, top - 60), new Color(0.09f, 0.1f, 0.11f));
            layer.DrawRect(new Rect2(x + 2, 60, 1, top - 60), new Color(0.32f, 0.34f, 0.36f));
        }

        // Each poured panel has its own shade and the holes its formwork was tied through.
        for (float x = x0 - (x0 % 96f); x < x1; x += 96f)
        {
            float h = Hash((int)(x / 96f), 55);
            float left = Math.Max(x0, x + 3);
            float right = Math.Min(x1, x + 96);
            if (right > left)
            {
                layer.DrawRect(new Rect2(left, 60, right - left, top - 60), h < 0.5f ? new Color(0f, 0f, 0f, (0.5f - h) * 0.3f) : new Color(1f, 1f, 1f, (h - 0.5f) * 0.09f));
            }

            foreach (float tx in new[] { x + 18f, x + 74f })
            {
                foreach (float ty in new[] { 108f, 156f })
                {
                    if (tx >= x0 && tx + 3 <= x1)
                    {
                        layer.DrawRect(new Rect2(tx, ty, 3, 3), new Color(0.06f, 0.07f, 0.08f));
                        layer.DrawRect(new Rect2(tx, ty + 3, 3, 1), new Color(0.36f, 0.38f, 0.4f));
                    }
                }
            }
        }

        PaintWallWear(layer, x0, x1);
        layer.DrawRect(new Rect2(x0, 184, width, 8), new Color(0.6f, 0.5f, 0.14f));
        for (float x = x0 - (x0 % 24f); x < x1; x += 24f)
        {
            layer.DrawRect(new Rect2(x, 184, 12, 8), new Color(0.1f, 0.1f, 0.12f));
        }

        for (float x = x0 - (x0 % 300f) + 140f; x < x1; x += 300f)
        {
            layer.DrawCircle(new Vector2(x, 128), 26, new Color(0.04f, 0.05f, 0.07f));
            layer.DrawCircle(new Vector2(x, 128), 20, new Color(0.012f, 0.015f, 0.025f));
            layer.DrawRect(new Rect2(x - 14, 148, 28, top - 148), new Color(0.05f, 0.11f, 0.14f, 0.5f));
            layer.DrawRect(new Rect2(x - 6, 148, 3, top - 148), new Color(0.4f, 0.55f, 0.62f, 0.35f));
            layer.DrawRect(new Rect2(x - 30, 100, 60, 4), new Color(0.3f, 0.32f, 0.34f));
        }

        for (float x = x0 - (x0 % 160f); x < x1; x += 160f)
        {
            layer.DrawRect(new Rect2(x + 70, 40, 14, top - 40), new Color(0.07f, 0.08f, 0.09f));
        }

        float dock = TunnelWater.Dock;
        float waterTop = top + TunnelWater.CulvertTop;
        layer.DrawRect(new Rect2(x0, waterTop, width, bottom - waterTop), new Color(0.04f, 0.09f, 0.13f));
        for (int i = 0; i < (int)(width / 8f); i++)
        {
            float x = x0 + (Scatter(i, 51, x0) * width);
            float y = waterTop + 6f + (Scatter(i, 52, x0) * (bottom - waterTop - 10f));
            layer.DrawRect(new Rect2(x, y, 10 + (Scatter(i, 53, x0) * 24f), 1), new Color(0.3f, 0.46f, 0.56f, 0.45f));
        }

        PaintFloorTiles(layer, x0, x1, top, waterTop, new Color(0.22f, 0.23f, 0.26f));
        PaintFloorWear(layer, x0, x1, top, waterTop - 2f);
        foreach ((float from, float to) in new[] { (0f, dock), (Zone.Width - dock, Zone.Width) })
        {
            float a = Math.Max(x0, from);
            float b = Math.Min(x1, to);
            if (b > a)
            {
                PaintFloorTiles(layer, a, b, top, bottom, new Color(0.24f, 0.25f, 0.28f));
                float edge = from == 0f ? to : from;
                if (edge >= x0 - 8 && edge <= x1)
                {
                    layer.DrawRect(new Rect2(edge - 3, top, 6, bottom - top), new Color(0.56f, 0.46f, 0.12f));
                    layer.DrawRect(new Rect2(edge + (from == 0f ? 3 : -9), top, 6, bottom - top), new Color(0.04f, 0.09f, 0.13f));
                }
            }
        }
    }

    private void PaintCatacomb(DrawLayer layer, float x0, float x1, float top, float bottom)
    {
        float width = x1 - x0;
        float wallTop = 70f;
        layer.DrawRect(new Rect2(x0, wallTop, width, top - wallTop), new Color(0.15f, 0.13f, 0.11f));
        for (float y = wallTop; y < top; y += 14f)
        {
            int row = (int)(y / 14f);
            for (float x = x0 - (x0 % 28f) - ((row % 2) * 14f); x < x1; x += 28f)
            {
                float h = Hash((int)(x / 28f), row);
                Color stone = new(0.27f + (h * 0.08f), 0.24f + (h * 0.07f), 0.2f + (h * 0.05f));
                layer.DrawRect(new Rect2(x + 1, y + 1, 26, 12), stone);
                layer.DrawRect(new Rect2(x + 1, y + 1, 26, 1), stone.Lightened(0.15f));
            }
        }

        PaintWallWear(layer, x0, x1);
        for (float x = x0 - (x0 % 256f); x < x1; x += 256f)
        {
            layer.DrawRect(new Rect2(x, 50, 20, top - 50), new Color(0.12f, 0.1f, 0.09f));
            layer.DrawRect(new Rect2(x, 50, 3, top - 50), new Color(0.36f, 0.32f, 0.27f));
            layer.DrawRect(new Rect2(x - 5, 46, 30, 8), new Color(0.2f, 0.17f, 0.14f));
        }

        for (float x = 200f; x < Zone.Width - 100f; x += 400f)
        {
            if (x > x0 - 20 && x < x1 + 20)
            {
                layer.DrawRect(new Rect2(x - 6, top - 74f, 12, 6), new Color(0.12f, 0.1f, 0.09f));
                layer.DrawRect(new Rect2(x - 3, top - 70f, 6, 14), new Color(0.2f, 0.17f, 0.15f));
            }
        }

        layer.DrawRect(new Rect2(x0, top, width, bottom - top), new Color(0.16f, 0.14f, 0.12f));
        for (float x = x0 - (x0 % 40f); x < x1; x += 40f)
        {
            for (float y = top; y < bottom; y += 22f)
            {
                float h = Hash((int)(x / 40f), (int)(y / 22f) + 70);
                layer.DrawRect(new Rect2(x + (h * 6f), y + 1, 34, 19), new Color(0.2f + (h * 0.06f), 0.18f + (h * 0.05f), 0.15f + (h * 0.04f)));
            }
        }

        for (int i = 0; i < (int)(width / 14f); i++)
        {
            layer.DrawRect(new Rect2(x0 + (Scatter(i, 61, x0) * width), top + (Scatter(i, 62, x0) * (bottom - top)), 3 + (Scatter(i, 63, x0) * 3f), 1), new Color(0.6f, 0.56f, 0.46f, 0.6f));
        }

        PaintFloorWear(layer, x0, x1, top, bottom - 2f);

        layer.DrawRect(new Rect2(x0, bottom, width, 34), new Color(0.1f, 0.09f, 0.08f));
        for (float x = x0 - (x0 % 28f); x < x1; x += 28f)
        {
            layer.DrawRect(new Rect2(x + 1, bottom + 2, 26, 12), new Color(0.15f, 0.13f, 0.11f).Lightened(Hash((int)(x / 28f), 4) * 0.1f));
        }
    }
}
