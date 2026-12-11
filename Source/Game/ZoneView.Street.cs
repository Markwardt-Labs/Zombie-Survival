namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private static readonly int fenceFoot = CityMap.ZoneHeight - 2;

    private readonly Dictionary<int, StreetChunk> chunks = [];

    private readonly HashSet<int> prefetched = [];

    private AmbientLife? ambient;

    private float lastFocus;

    private float heading = 1f;

    private void BuildStreet()
    {
        sky = new SkyView(Zone.Width, Zone.District);
        AddChild(sky);
        skyline = new SkylineView(Zone.Width, Zone.Seed, Zone.District);
        AddChild(skyline);
        AddChild(Entities);
        ambient = new AmbientLife(world, this, Zone);
        AddChild(ambient);
        fireflies = new FireflyView(FireflyView.Greenery(Zone.StreetProps));
        AddChild(fireflies);
        if (Zone.Id == world.City.Manor.StreetZone)
        {
            BuildManorFrontage();
        }
    }

    /// <summary>Darkens the street props and facades with the ground wetness and bends the trees and bushes in a strong wind. Both ease with the weather already modelled, so a street dries out and stills by itself; chunks only do work while there is something to undo.</summary>
    private void UpdateWeatherLook(float daylight)
    {
        float wet = ambient?.Wetness ?? 0f;
        float wind = ambient?.Wind ?? 0f;
        float windTime = ambient?.WindTime ?? 0f;
        Color shade = WeatherRules.WetShade(wet, daylight);
        foreach (StreetChunk chunk in chunks.Values)
        {
            chunk.Items.Modulate = shade;
            bool sway = wind >= WeatherRules.SwayThreshold;
            if (!sway && !chunk.Swaying)
            {
                continue;
            }

            foreach ((Node2D node, string id, int seed) in chunk.Swayers)
            {
                node.Skew = WeatherRules.SwayAngle(id, wind, windTime, seed);
            }

            chunk.Swaying = sway;
        }
    }

    /// <summary>Returns the picture of a parked vehicle while its stretch of street is built, or null.</summary>
    public Sprite2D? VehicleSprite(StreetProp prop)
    {
        if (!chunks.TryGetValue(StreetChunking.IndexOf(prop.Position.X, Zone.Width), out StreetChunk? chunk))
        {
            return null;
        }

        foreach ((Sprite2D sprite, StreetProp parked) in chunk.Vehicles)
        {
            if (parked == prop)
            {
                return sprite;
            }
        }

        return null;
    }

    /// <summary>Gets how many chunks of a street are built right now.</summary>
    public int LoadedChunks => chunks.Count;

    /// <summary>Builds the stretch of street around a player and drops the stretch far behind. The chunks the screen shows are built at once, however long that takes; the rest of the wanted stretch is built nearest first while the frame's time budget lasts (at least one chunk per call), so entering a street or jumping to a far spot never builds everything in one frame. The art of chunks that are still to come is painted in the background meanwhile. Returns whether every chunk the screen shows is built.</summary>
    public bool UpdateChunks(float focusX)
    {
        if (!Zone.IsStreetLike)
        {
            return true;
        }

        float moved = focusX - lastFocus;
        if (Math.Abs(moved) > 0.5f)
        {
            heading = moved;
        }

        lastFocus = focusX;
        (int keepFirst, int keepLast) = StreetChunking.Kept(focusX, Zone.Width);
        foreach (int index in chunks.Keys.Where(i => i < keepFirst || i > keepLast).ToList())
        {
            UnloadChunk(index);
        }

        (int visibleFirst, int visibleLast) = StreetChunking.Visible(focusX, Zone.Width);
        BuildBudget budget = new(BuildBudget.FrameMilliseconds);
        int built = 0;
        List<int> missing = StreetChunking.Missing(focusX, Zone.Width, chunks.ContainsKey);
        foreach (int index in missing)
        {
            if (!StreetChunking.ShouldBuild(index >= visibleFirst && index <= visibleLast, built, budget.HasTime))
            {
                PrefetchChunkOnce(index);
                continue;
            }

            using (StartupTrace.Begin($"BuildChunk {Zone.Kind} {index}"))
            {
                BuildChunk(index);
            }

            built++;
        }

        int beyond = StreetChunking.Beyond(focusX, Zone.Width, heading);
        if (beyond >= 0)
        {
            PrefetchChunkOnce(beyond);
        }

        return missing.All(i => i < visibleFirst || i > visibleLast || chunks.ContainsKey(i));
    }

    /// <summary>Starts painting the art of every chunk wanted around a spot in the background, for a view that is about to be built.</summary>
    public void PrefetchAround(float focusX)
        => PrefetchAround(world.City, Zone, focusX);

    /// <summary>Starts painting the art of every chunk wanted around a spot of a street in the background, before its view exists, so building the first chunks later only has to make textures.</summary>
    public static void PrefetchAround(CityMap city, ZoneInfo zone, float focusX)
    {
        if (!zone.IsStreetLike)
        {
            return;
        }

        (int first, int last) = StreetChunking.Wanted(focusX, zone.Width);
        for (int index = first; index <= last; index++)
        {
            PrefetchChunk(city, zone, index);
        }
    }

    /// <summary>Starts painting the street art of a chunk that is not built yet in the background, once, so building it later only has to make textures.</summary>
    private void PrefetchChunkOnce(int index)
    {
        if (prefetched.Add(index))
        {
            PrefetchChunk(world.City, Zone, index);
        }
    }

    private static BarrierStyle BarrierAt(ZoneInfo zone, float x)
        => StreetBarrierPlan.StyleAt(zone.District, zone.Seed, (int)(x / 32f));

    private static void PrefetchChunk(CityMap city, ZoneInfo zone, int index)
    {
        if (zone.Kind == ZoneKind.Tunnel)
        {
            return;
        }

        for (int i = 0; i < zone.StreetProps.Count; i++)
        {
            StreetProp prop = zone.StreetProps[i];
            if (StreetChunking.IndexOf(prop.Position.X, zone.Width) == index)
            {
                ArtLibrary.PrepareStreetPropIn(StreetPropCatalog.DrawnId(zone.StreetProps, i), StreetLooks.Seed(zone.StreetProps, i), zone.District);
                ArtLibrary.PrepareShadow(Math.Max(10, StreetPropCatalog.Get(prop.Id).FootWidth));
            }
        }

        foreach (GateInfo gate in zone.Gates)
        {
            if (gate.Kind == GateKind.Alley && StreetChunking.IndexOf(gate.Position, zone.Width) == index)
            {
                int style = (city.Seed * 31) + (gate.Id / 2);
                ArtLibrary.PrepareAlleyNorth(style);
                ArtLibrary.PrepareFenceGapAlley(style, BarrierAt(zone, gate.Position));
            }
        }

        ArtLibrary.PrepareGroundDetail(zone.District);
        ArtLibrary.PrepareSkies(zone.District);
        (float x0, float x1) = StreetChunking.Span(index, zone.Width);
        for (float x = x0; x < x1; x += 32)
        {
            ArtLibrary.PrepareFenceTile(StreetBarrierPlan.At(zone.District, zone.Seed, (int)(x / 32f)));
        }

        for (int wall = 0; wall < 3; wall++)
        {
            ArtLibrary.PrepareAlleyWall(wall);
        }

        foreach (bool left in new[] { true, false })
        {
            if (index == (left ? 0 : StreetChunking.Count(zone.Width) - 1) && StreetEnds.Building(city, zone, left) is { } end)
            {
                ArtLibrary.PrepareStreetEndBuilding(end.Spec);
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

        foreach (FacadeGlow glow in chunk.Glows)
        {
            facadeGlows.Remove(glow);
        }

        foreach (int building in chunk.Marked)
        {
            facadeMarks.Remove(building);
            if (returnees.Remove(building, out ReturneeActor? gone))
            {
                gone.QueueFree();
            }
        }

        UnregisterContainers(chunk.Containers);
        UnregisterCans(chunk.Cans);

        foreach (HomeFront front in chunk.Homes)
        {
            homeFronts.Remove(front);
        }

        chunk.Ground.QueueFree();
        chunk.Items.QueueFree();
        chunk.Wall?.QueueFree();
        chunk.Risers?.QueueFree();
        chunks.Remove(index);
    }

    // The light over a door needs a lamp to come from, by day as well.
    private void AddEntranceLamp(GateInfo gate, FacadeInfo facade, Node2D items)
    {
        if (LampPlan.All(Zone).FirstOrDefault(l => l.Entrance && l.Position.X == gate.Position) is not { } lamp)
        {
            return;
        }

        Sprite2D fixture = AddSprite(AmbientArt.Texture(AmbientArt.Fixture(lamp.Tone)), new Vector2(gate.Position, CityMap.BaseY + 2), false, items);
        Vector2 spot = EntranceLampRules.Spot(facade);
        fixture.Position = new Vector2(fixture.Position.X + spot.X, -spot.Y - 9f);
    }

    /// <summary>Returns where the light of a street lamp is drawn: at the fixture for the lamp over a door, which rises with a tall door.</summary>
    public Vector2 LampHead(LampGlow lamp)
    {
        if (!lamp.Entrance || Zone.Gates.FirstOrDefault(g => g.Kind == GateKind.FrontDoor && g.Position == lamp.Position.X) is not { } gate)
        {
            return lamp.Position;
        }

        Vector2 spot = EntranceLampRules.Spot(ArtLibrary.Facade(world.City.Buildings[gate.BuildingId]));
        return new Vector2(lamp.Position.X + spot.X, CityMap.BaseY - spot.Y);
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
            Sprite2D facadeSprite = AddSprite(facade.Texture, new Vector2(building.CenterX, CityMap.BaseY), false, items);
            AddFacadeGlow(facadeSprite, building, facade, chunk);
            AddFacadeMarks(facadeSprite, building, facade, chunk);
            AddHomeFront(facadeSprite, building, facade, chunk);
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
                    AddEntranceLamp(gate, doorFacade, items);
                    break;
                case GateKind.Alley when gate.Side == GateSide.North:
                    AddSprite(ArtLibrary.AlleyNorth((world.City.Seed * 31) + (gate.Id / 2)), new Vector2(gate.Position, CityMap.BaseY), false, items);
                    break;
                case GateKind.Alley:
                    AddSprite(ArtLibrary.FenceGapAlley((world.City.Seed * 31) + (gate.Id / 2), BarrierAt(Zone, gate.Position)), new Vector2(gate.Position, fenceFoot), false, items);
                    break;
                case GateKind.BackDoor:
                    AddGateVisual(gate, GateStyle.Flush, new Vector2(gate.Position, fenceFoot), new Rect2(-18, -24, 36, 14), Vector2.Zero, false, items);
                    items.GetChild(items.GetChildCount() - 1).Set("z_index", -1);
                    break;
                case GateKind.BackLadder:
                    // The wall it is fixed to is behind the viewer, so only the ladder and its cage stand up from the edge of the street.
                    AddSprite(ArtLibrary.BackLadder(), new Vector2(gate.Position, fenceFoot), false, items).GetParent().SetMeta(seeThroughMeta, true);
                    break;
                case GateKind.RoofLadder:
                    AddSprite(ArtLibrary.RoofLadder(RoofArt.FacadeLadderHeight, false), new Vector2(gate.Position, CityMap.BaseY + 1), false, items);
                    AddSignOverLadder(world.City.Buildings[gate.BuildingId], gate.Position, items);
                    break;
                case GateKind.SubwayEntrance or GateKind.StationStairs or GateKind.RubbleEdge or GateKind.Manhole or GateKind.LargeSewer or GateKind.Catacomb:
                    AddAccessGate(gate, items);
                    break;
            }
        }

        AddRubble(items, Inside);

        HashSet<int> overpainted = world.City.HiddenProps(Zone);
        foreach ((StreetProp prop, int propIndex) in Zone.StreetProps.Select((p, i) => (p, i)).Where(t => Inside(t.p.Position.X) && !overpainted.Contains(t.i)))
        {
            StreetPropDef def = StreetPropCatalog.Get(prop.Id);
            string drawnId = StreetPropCatalog.DrawnId(Zone.StreetProps, propIndex);
            // What stands in for a clock may carry lettering the clock does not.
            bool flip = prop.Flip && PropLettering.CanFlipStreet(drawnId);
            Texture2D propTexture = ArtLibrary.StreetPropIn(drawnId, StreetLooks.Seed(Zone.StreetProps, propIndex), Zone.District);
            Sprite2D propSprite = StreetPropCatalog.IsDecal(prop.Id)
                ? AddDecal(propTexture, prop.Position, flip, items)
                : AddShadowed(propTexture, prop.Position, def.FootWidth, flip, items);
            if (world.City.Staged.FrontOf(Zone.Id, propIndex) is { } front)
            {
                SortAt(propSprite.GetParent<Node2D>(), front);
            }

            RegisterStreetContainer(propIndex, prop, propSprite, chunk);
            AddWater(propIndex, propSprite);
            RegisterCan(propIndex, prop, propSprite, StreetLivery.Look(prop.Id, StreetLooks.Seed(Zone.StreetProps, propIndex), Zone.District), chunk);
            if (SocialVisualRules.CueOf(prop.Id) == HideCue.Vehicle)
            {
                chunk.Vehicles.Add((propSprite, prop));
            }
            if (WeatherRules.SwaysInWind(prop.Id) && propSprite.GetParent() is Node2D holder)
            {
                // The sprite hangs from a node at its foot, so a skew bends the crown and leaves the trunk where it stands.
                Node2D swayer = new();
                holder.RemoveChild(propSprite);
                holder.AddChild(swayer);
                swayer.AddChild(propSprite);
                chunk.Swayers.Add((swayer, prop.Id, prop.Seed));
            }

            if (prop.Id == TrashCanRules.PropId && TrashCanRules.Burns(prop.Seed))
            {
                chunk.Fires.Add(AddFire(items, prop.Position, 100f, 1f, false, prop.Seed));
            }
            else if (prop.Id == "fire_barrel")
            {
                AddBarrelFire(chunk, items, prop);
            }
            else if (AddPropFire(items, prop) is { } fire)
            {
                chunk.Fires.Add(fire);
            }
        }

        foreach (bool left in new[] { true, false })
        {
            if (index == (left ? 0 : StreetChunking.Count(Zone.Width) - 1) && StreetEnds.Building(world.City, Zone, left) is { } end)
            {
                AddSprite(ArtLibrary.StreetEndBuilding(end.Spec).Texture, new Vector2(end.CenterX, CityMap.BaseY), false, items);
            }
        }

        (float Position, float Half)[] gaps = Zone.Gates.Where(g => g.Side == GateSide.South).Select(g => (g.Position, g.IsBackLadder ? 30f : 56f)).ToArray();
        for (float x = x0; x < x1; x += 32)
        {
            float center = x + 16;
            if (gaps.Any(g => Math.Abs(g.Position - center) < g.Half))
            {
                continue;
            }

            // The barriers are see-through as they are.
            AddSprite(ArtLibrary.FenceTile(StreetBarrierPlan.At(Zone.District, Zone.Seed, (int)(x / 32f))), new Vector2(center, fenceFoot), false, items).GetParent().SetMeta(seeThroughMeta, true);
        }

        DressChunkForCampaign(index, chunk);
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

        List<GroundSegment> segments = GroundPlan.Segments(Zone.Seed, x0, x1, Zone.Width, Zone.District);
        PaintSidewalks(layer, segments, baseY, 36f);
        // Shadow of the buildings across the pavement, fading with distance from the wall.
        Fade(layer, x0, baseY, width, 12, 0.5f, 0f);
        PaintCurbs(layer, segments, baseY + 36);
        layer.DrawTextureRect(ground.Asphalt, new Rect2(x0, baseY + 48, width, 64), true);
        // The curb shades the road beside it, and the road darkens toward the foreground fence.
        Fade(layer, x0, baseY + 50, width, 10, 0.34f, 0f);
        Fade(layer, x0, baseY + 80, width, 32, 0f, 0.2f);
        Fade(layer, x0, baseY + 124, width, 26, 0f, 0.14f);
        PaintCurbs(layer, segments, baseY + 112);
        PaintSidewalks(layer, segments, baseY + 124, 26f);
        PaintLane(layer, x0, x1);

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

        PaintGroundDetail(layer, index, x0, x1);
        PaintDistrictGround(layer, index, x0, x1);
    }

    // The house stands back from the pavement, so a lawn and a path carry the ground from the fence to its steps; without them the far city shows under the house.
    private void PaintManorForecourt(DrawLayer layer)
    {
        ManorGrounds manor = world.City.Manor;
        GroundSet ground = ArtLibrary.Ground;
        float top = CityMap.BaseY - manorSetBack - 4f;
        float depth = CityMap.BaseY - top;
        Rect2 lawn = new(manor.SpanX0, top, manor.SpanX1 - manor.SpanX0, depth);
        layer.DrawTextureRect(ground.Grass, lawn, true, new Color(0.56f, 0.6f, 0.62f));
        layer.DrawTextureRect(ground.Gravel, new Rect2(manor.StreetGateX - 36f, top, 72f, depth), true, new Color(0.6f, 0.58f, 0.62f));
        layer.DrawRect(new Rect2(lawn.Position, new Vector2(lawn.Size.X, 6f)), new Color(0.02f, 0.03f, 0.05f, 0.4f));
    }

    private void BuildManorFrontage()
    {
        ManorGrounds manor = world.City.Manor;
        ManorArt art = ArtLibrary.ManorExterior(world.Seed);
        float span = (manor.SpanX0 + manor.SpanX1) / 2f;
        Sprite2D house = AddSprite(art.House, new Vector2(span, CityMap.BaseY - manorSetBack));
        house.Modulate = new Color(0.5f, 0.5f, 0.6f);
        AddChild(new DrawLayer(PaintManorForecourt, -1));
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
        foreach (Vector2 lamp in YardScenery.StreetLamps(manor.StreetGateX))
        {
            AddSprite(art.LampPost, lamp);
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

        public DrawLayer? Wall { get; init; }

        public DrawLayer? Risers { get; init; }

        public List<FireLight> Fires { get; } = [];

        public List<TunnelLampNode> Lamps { get; } = [];

        public List<(Node2D Node, string Id, int Seed)> Swayers { get; } = [];

        public bool Swaying { get; set; }

        public List<FacadeGlow> Glows { get; } = [];

        public List<int> Marked { get; } = [];

        public List<HomeFront> Homes { get; } = [];

        public List<int> Containers { get; } = [];

        public List<int> Cans { get; } = [];

        public List<(Sprite2D Sprite, StreetProp Prop)> Vehicles { get; } = [];

        public int VehicleStage { get; set; } = -1;

        public DrawLayer? Decay { get; set; }

        public string DecayKey { get; set; } = string.Empty;

        public int Stage { get; set; }

        public List<(float From, float To)> Swept { get; set; } = [];

        public List<(float X, int Look)> Drags { get; set; } = [];
    }
}
