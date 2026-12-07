namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private static readonly int fenceFoot = CityMap.ZoneHeight - 2;

    private readonly Dictionary<int, StreetChunk> chunks = [];

    private float lastFocus;

    private void BuildStreet()
    {
        sky = new SkyView(Zone.Width);
        AddChild(sky);
        skyline = new SkylineView(Zone.Width, Zone.Seed);
        AddChild(skyline);
        AddChild(Entities);
        if (Zone.Id == world.City.Manor.StreetZone)
        {
            BuildManorFrontage();
        }
    }

    /// <summary>Gets how many chunks of a street are built right now.</summary>
    public int LoadedChunks => chunks.Count;

    /// <summary>Builds the stretch of street around a player and drops the stretch far behind. The first call after the view was empty, or after a jump, builds everything wanted at once; otherwise one chunk is built per call so walking never stalls.</summary>
    public void UpdateChunks(float focusX)
    {
        if (!Zone.IsStreetLike)
        {
            return;
        }

        bool snap = chunks.Count == 0 || Math.Abs(focusX - lastFocus) > StreetChunking.Ahead;
        lastFocus = focusX;
        (int keepFirst, int keepLast) = StreetChunking.Kept(focusX, Zone.Width);
        foreach (int index in chunks.Keys.Where(i => i < keepFirst || i > keepLast).ToList())
        {
            UnloadChunk(index);
        }

        (int first, int last) = StreetChunking.Wanted(focusX, Zone.Width);
        int focus = StreetChunking.IndexOf(focusX, Zone.Width);
        foreach (int index in Enumerable.Range(first, last - first + 1).Where(i => !chunks.ContainsKey(i)).OrderBy(i => Math.Abs(i - focus)))
        {
            BuildChunk(index);
            if (!snap)
            {
                break;
            }
        }
    }

    /// <summary>Drops every built chunk, used when the street is left.</summary>
    public void UnloadChunks()
    {
        foreach (int index in chunks.Keys.ToList())
        {
            UnloadChunk(index);
        }
    }

    private void UnloadChunk(int index)
    {
        StreetChunk chunk = chunks[index];
        foreach (FireLight fire in chunk.Fires)
        {
            fires.Remove(fire);
        }

        chunk.Ground.QueueFree();
        chunk.Items.QueueFree();
        chunks.Remove(index);
    }

    private void BuildChunk(int index)
    {
        if (Zone.Kind == ZoneKind.Tunnel)
        {
            BuildTunnelChunk(index);
            return;
        }

        (float x0, float x1) = StreetChunking.Span(index, Zone.Width);
        DrawLayer ground = new(layer => PaintChunk(layer, index, x0, x1), -5);
        AddChild(ground);
        MoveChild(ground, 0);
        Node2D items = new() { YSortEnabled = true };
        Entities.AddChild(items);
        StreetChunk chunk = new() { Ground = ground, Items = items };
        chunks[index] = chunk;
        bool Inside(float x)
            => StreetChunking.IndexOf(x, Zone.Width) == index;

        foreach (BuildingInfo building in world.City.Buildings.Where(b => b.Street == Zone.Id && !b.IsManor && Inside(b.CenterX)))
        {
            FacadeInfo facade = ArtLibrary.Facade(building);
            AddSprite(facade.Texture, new Vector2(building.CenterX, CityMap.BaseY), false, items);
        }

        foreach (GateInfo gate in Zone.Gates.Where(g => Inside(g.Position)))
        {
            switch (gate.Kind)
            {
                case GateKind.FrontDoor:
                    BuildingInfo building = world.City.Buildings[gate.BuildingId];
                    FacadeInfo doorFacade = ArtLibrary.Facade(building);
                    Rect2I leaf = doorFacade.DoorOpening;
                    Rect2 doorHole = new(leaf.Position.X - doorFacade.DoorCenterX, leaf.Position.Y - doorFacade.Texture.GetHeight() - 1, leaf.Size.X, leaf.Size.Y);
                    AddGateVisual(gate, GateStyle.Facade, new Vector2(gate.Position, CityMap.BaseY + 1), doorHole, Vector2.Zero, false, items);
                    break;
                case GateKind.Alley when gate.Side == GateSide.North:
                    AddSprite(ArtLibrary.AlleyNorth((world.City.Seed * 31) + (gate.Id / 2)), new Vector2(gate.Position, CityMap.BaseY), false, items);
                    break;
                case GateKind.Alley:
                    AddSprite(ArtLibrary.FenceGapAlley((world.City.Seed * 31) + (gate.Id / 2)), new Vector2(gate.Position, fenceFoot), false, items);
                    break;
                case GateKind.BackDoor:
                    AddGateVisual(gate, GateStyle.Flush, new Vector2(gate.Position, fenceFoot), new Rect2(-18, -24, 36, 14), Vector2.Zero, false, items);
                    items.GetChild(items.GetChildCount() - 1).Set("z_index", -1);
                    break;
                case GateKind.SubwayEntrance or GateKind.StationStairs or GateKind.RubbleEdge or GateKind.Manhole or GateKind.LargeSewer or GateKind.Catacomb:
                    AddAccessGate(gate, items);
                    break;
            }
        }

        AddRubble(items, Inside);

        foreach (StreetProp prop in Zone.StreetProps.Where(p => Inside(p.Position.X)))
        {
            StreetPropDef def = StreetPropCatalog.Get(prop.Id);
            AddShadowed(ArtLibrary.StreetProp(prop.Id, prop.Seed), prop.Position, def.FootWidth, prop.Flip, items);
            TagStreetContainer(items, prop);
            if (prop.Id == "trash_can" && SeededRandom.From(prop.Seed, 77).Chance(0.4f))
            {
                chunk.Fires.Add(AddFire(items, prop.Position, 100f, 1f, false, prop.Seed));
            }
            else if (prop.Id == "fire_barrel" && Zone.District >= District.Downtown)
            {
                AddBarrelFire(chunk, items, prop);
            }
        }

        if (index == 0)
        {
            AddSprite(ArtLibrary.StreetEnd(Zone.Id), new Vector2(32, fenceFoot), false, items);
        }

        if (index == StreetChunking.Count(Zone.Width) - 1)
        {
            AddSprite(ArtLibrary.StreetEnd(Zone.Id + 1), new Vector2(Zone.Width - 32, fenceFoot), true, items);
        }

        float[] gaps = Zone.Gates.Where(g => g.Side == GateSide.South).Select(g => g.Position).ToArray();
        for (float x = x0; x < x1; x += 32)
        {
            float center = x + 16;
            if (gaps.Any(g => Math.Abs(g - center) < 56))
            {
                continue;
            }

            AddSprite(ArtLibrary.FenceTile((int)(x / 32f)), new Vector2(center, fenceFoot), false, items);
        }
    }

    private static void Fade(DrawLayer layer, float x, float y, float width, int rows, float from, float to)
    {
        for (int i = 0; i < rows; i++)
        {
            float alpha = Mathf.Lerp(from, to, (i + 0.5f) / rows);
            layer.DrawRect(new Rect2(x, y + i, width, 1), new Color(0.03f, 0.02f, 0.07f, alpha));
        }
    }

    private void PaintChunk(DrawLayer layer, int index, float x0, float x1)
    {
        GroundSet ground = ArtLibrary.Ground;
        float width = x1 - x0;
        float baseY = CityMap.BaseY;
        SeededRandom random = SeededRandom.From(Zone.Seed, 11, index);
        float x = x0;
        while (x < x1)
        {
            float end = Math.Min(x1, x + random.Range(90, 280));
            float top = MathF.Round(random.Range(40, 112));
            float height = baseY - top;
            for (float tx = MathF.Floor(x / 128f) * 128f; tx < end; tx += 128f)
            {
                float left = Math.Max(x, tx);
                float right = Math.Min(end, tx + 128f);
                Texture2D tile = ArtLibrary.AlleyWall((int)(tx / 128f));
                layer.DrawTextureRectRegion(tile, new Rect2(left, top, right - left, height), new Rect2(left - tx, tile.GetHeight() - height, right - left, height));
            }

            layer.DrawRect(new Rect2(x, top - 3, end - x, 3), new Color(0.2f, 0.18f, 0.22f));
            layer.DrawRect(new Rect2(x, top - 3, end - x, 1), new Color(0.38f, 0.34f, 0.38f));
            x = end;
        }

        layer.DrawTextureRect(ground.Sidewalk, new Rect2(x0, baseY, width, 36), true);
        // Shadow of the buildings across the pavement, fading with distance from the wall.
        Fade(layer, x0, baseY, width, 12, 0.5f, 0f);
        layer.DrawTextureRect(ground.Curb, new Rect2(x0, baseY + 36, width, 12), true);
        layer.DrawTextureRect(ground.Asphalt, new Rect2(x0, baseY + 48, width, 64), true);
        // The curb shades the road beside it, and the road darkens toward the foreground fence.
        Fade(layer, x0, baseY + 50, width, 10, 0.34f, 0f);
        Fade(layer, x0, baseY + 80, width, 32, 0f, 0.2f);
        Fade(layer, x0, baseY + 124, width, 26, 0f, 0.14f);
        layer.DrawTextureRect(ground.Curb, new Rect2(x0, baseY + 112, width, 12), true);
        layer.DrawTextureRect(ground.Sidewalk, new Rect2(x0, baseY + 124, width, 26), true);
        for (float dash = x0 + 20; dash < x1; dash += 64)
        {
            layer.DrawTextureRect(ground.RoadDash, new Rect2(dash, baseY + 78, 28, 3), false);
        }

        Texture2D[] decals = ground.Decals;
        SeededRandom scatter = SeededRandom.From(Zone.Seed, 44, index);
        int count = (int)MathF.Round(70f * width / Zone.Width);
        float low = Math.Max(x0, 60f);
        float high = Math.Min(x1, Zone.Width - 60f);
        for (int i = 0; i < count && decals.Length > 0 && high > low; i++)
        {
            Texture2D decal = scatter.Pick(decals);
            Vector2 at = new(scatter.Range(low, high), scatter.Range(CityMap.FloorTop + 6, CityMap.FloorBottom - 6));
            layer.DrawTexture(decal, at - (decal.GetSize() / 2f));
        }

        PaintDistrictGround(layer, index, x0, x1);
    }

    private void BuildManorFrontage()
    {
        ManorGrounds manor = world.City.Manor;
        ManorArt art = ArtLibrary.ManorExterior(world.Seed);
        float span = (manor.SpanX0 + manor.SpanX1) / 2f;
        Sprite2D house = AddSprite(art.House, new Vector2(span, CityMap.BaseY - 34));
        house.Modulate = new Color(0.5f, 0.5f, 0.6f);
        Texture2D segment = art.FenceSegments[0];
        float step = segment.GetWidth();
        for (float x = manor.SpanX0; x < manor.StreetGateX - 48 - 4; x += step)
        {
            world.RegisterFence(AddSprite(segment, new Vector2(x + (step / 2f), CityMap.BaseY + 3)));
        }

        for (float x = manor.StreetGateX + 48 + 4; x < manor.SpanX1 - 4; x += step)
        {
            world.RegisterFence(AddSprite(segment, new Vector2(x + (step / 2f), CityMap.BaseY + 3)));
        }

        AddSprite(art.FencePost, new Vector2(manor.StreetGateX - 54, CityMap.BaseY + 5));
        AddSprite(art.FencePost, new Vector2(manor.StreetGateX + 54, CityMap.BaseY + 5));
        AddSprite(art.FencePost, new Vector2(manor.SpanX0 + 6, CityMap.BaseY + 5));
        AddSprite(art.FencePost, new Vector2(manor.SpanX1 - 6, CityMap.BaseY + 5));
        foreach (float side in new[] { -1f, 1f })
        {
            AddSprite(art.LampPost, new Vector2(manor.StreetGateX + (side * 90), CityMap.FloorTop + 14));
        }

        world.RegisterGate(AddSprite(art.GateClosed[0], new Vector2(manor.StreetGateX, CityMap.BaseY + 4)));
        world.RefreshManorVisuals();
    }
}

public sealed partial class ZoneView
{
    private sealed class StreetChunk
    {
        public required DrawLayer Ground { get; init; }

        public required Node2D Items { get; init; }

        public List<FireLight> Fires { get; } = [];
    }
}
