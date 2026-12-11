namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    /// <summary>How far down the sky of the manor yard hangs.</summary>
    private static readonly float yardSkyDrop = 90f;

    /// <summary>The height at which the shade under the back trees of the yard begins.</summary>
    private static readonly float yardShadeTop = 232f;

    /// <summary>How far behind the street's building line the front of the manor stands.</summary>
    private static readonly float manorSetBack = 34f;

    private void BuildYard()
    {
        ManorGrounds manor = world.City.Manor;
        ManorArt art = ArtLibrary.ManorExterior(world.Seed);
        // The sky is that of the street the yard lies behind. The camera never sees the top of the yard, so the sky is let down to bring its horizon, sun and moon into the strip above the trees.
        sky = new SkyView(Zone.Width, world.City.Zones[manor.StreetZone].District) { Position = new Vector2(0f, yardSkyDrop), ZIndex = -6 };
        AddChild(sky);
        AddChild(new DrawLayer(PaintYard, -5));
        AddChild(new DrawLayer(PaintTreeShade, -2));
        AddChild(Entities);
        SeededRandom random = SeededRandom.From(Zone.Seed, 12);
        for (float x = 10; x < Zone.Width; x += random.Range(48, 84))
        {
            if (Math.Abs(x - manor.HouseX) < 270)
            {
                continue;
            }

            AddSprite(art.Trees[random.Int(0, art.Trees.Length)], new Vector2(x, manor.HouseBaseY - 6 + random.Range(-4, 8)), random.Chance(0.5f)).Modulate = new Color(0.55f, 0.6f, 0.62f);
        }

        AddSprite(art.House, new Vector2(manor.HouseX, manor.HouseBaseY));
        Node2D braziers = new();
        Entities.AddChild(braziers);
        Vector2[] brazierSpots = YardScenery.Braziers(manor);
        for (int i = 0; i < brazierSpots.Length; i++)
        {
            AddFire(braziers, brazierSpots[i], 170f, 1.3f, true, i + 5, 1.5f);
        }

        world.RegisterBraziers(braziers);
        GateInfo house = world.City.Gates[manor.HouseGate];
        BuildingInfo building = world.City.Buildings[manor.BuildingId];
        float half = building.DoorWidth / 2f;
        AddGateVisual(house, GateStyle.Facade, new Vector2(house.Position, manor.HouseBaseY + 1), new Rect2(-half + 1, -45, building.DoorWidth - 2, 45), Vector2.Zero);
        foreach (YardDecor decor in manor.Scenery)
        {
            switch (decor.Kind)
            {
                case "fountain":
                    AddWater(-1, AddSprite(art.Fountain, decor.Foot));
                    break;
                case "statue":
                    AddSprite(art.Statue, decor.Foot, decor.Flip);
                    break;
                case "tree":
                    AddSprite(art.Trees[decor.Variant % art.Trees.Length], decor.Foot);
                    break;
                case "lamp":
                    AddSprite(art.LampPost, decor.Foot);
                    break;
                case "hedge":
                    AddSprite(art.HedgeLook(HedgeShape(manor, decor.Foot)), decor.Foot);
                    break;
            }
        }

        BuildFences(manor, art);
        fireflies = new FireflyView([.. manor.Scenery.Where(d => d.Kind is "tree" or "hedge").Select(d => d.Foot)]);
        AddChild(fireflies);
        world.RegisterOverlays(
            AddSprite(art.WatchtowerOverlay, YardScenery.Tower(Zone.Width, manor)),
            AddSprite(art.WorkshopOverlay, YardScenery.Workshop(manor)),
            AddSprite(art.GardenOverlay, YardScenery.Garden(Zone.Width, manor)));
        world.RefreshManorVisuals();
    }

    private void BuildFences(ManorGrounds manor, ManorArt art)
    {
        float gateHalf = 48;
        int seed = Zone.Seed;
        AddFrontFence(art, 20, manor.YardGateX - gateHalf - 4, manor.FenceY + 2, seed);
        AddFrontFence(art, manor.YardGateX + gateHalf + 4, Zone.Width - 20, manor.FenceY + 2, seed + 1);

        Texture2D post = art.FencePost;
        AddSprite(post, new Vector2(manor.YardGateX - gateHalf - 6, manor.FenceY + 4));
        AddSprite(post, new Vector2(manor.YardGateX + gateHalf + 6, manor.FenceY + 4));
        AddSprite(post, new Vector2(20, manor.FenceY + 4));
        AddSprite(post, new Vector2(Zone.Width - 20, manor.FenceY + 4));
        AddSideFence(art, manor, 22, seed + 2);
        AddSideFence(art, manor, Zone.Width - 22, seed + 3);
        world.RegisterGate(AddSprite(art.GateClosed[0], new Vector2(manor.YardGateX, manor.FenceY + 3)));
    }

    // A stretch of the front fence: segments in their dressings, with a pillar now and then between them.
    private void AddFrontFence(ManorArt art, float from, float to, float y, int seed)
    {
        float step = art.FenceSegments[0].GetWidth();
        int count = (int)MathF.Ceiling((to - from) / step);
        IReadOnlyList<int> looks = ManorFencePlan.Segments(seed, count);
        for (int i = 0; i < count; i++)
        {
            world.RegisterFence(AddSprite(art.FenceSegment(0, looks[i]), new Vector2(from + (i * step) + (step / 2f), y)), looks[i]);
        }

        foreach (int at in ManorFencePlan.Posts(seed, count))
        {
            AddSprite(art.FencePostLook(ManorFencePlan.PostLook(seed, at)), new Vector2(from + (at * step), y + 2));
        }
    }

    // The fence down a side of the yard, seen along its length: a narrow run of bars between pillars set well apart.
    private void AddSideFence(ManorArt art, ManorGrounds manor, float x, int seed)
    {
        float top = manor.HouseBaseY + 24;
        float bottom = manor.FenceY + 2;
        int count = (int)((bottom - top) / ManorFencePlan.SideStep) + 1;
        IReadOnlyList<int> looks = ManorFencePlan.Pieces(seed, count);
        for (int i = 0; i < count; i++)
        {
            // Counted up from the corner, so the run meets its pillar there whatever the depth of the yard.
            world.RegisterFence(AddSprite(art.FenceSide(0, looks[i]), new Vector2(x, bottom - (i * ManorFencePlan.SideStep))), looks[i], true);
        }

        IReadOnlyList<float> posts = ManorFencePlan.SidePosts(seed, top, manor.FenceY);
        for (int i = 0; i < posts.Count; i++)
        {
            AddSprite(art.FencePostLook(ManorFencePlan.PostLook(seed, i)), new Vector2(x, posts[i] + 1));
        }
    }

    // The dark under the trees at the back of the yard, in front of the sky's far towers, which would otherwise stand as a wall behind the trunks.
    private void PaintTreeShade(DrawLayer layer)
    {
        float top = yardShadeTop;
        float bottom = world.City.Manor.HouseBaseY - 20;
        Color dark = new(0.07f, 0.1f, 0.09f);
        Color rim = new(0.12f, 0.17f, 0.13f);
        Color leaf = new(0.11f, 0.17f, 0.12f);
        layer.DrawRect(new Rect2(0, top, Zone.Width, bottom - top), dark);
        SeededRandom random = SeededRandom.From(Zone.Seed, 13);

        // Crowns stand along the top of the shade, so it reads as a thicket behind the grounds and not as a black wall.
        for (float x = 0f; x < Zone.Width; x += random.Range(14f, 30f))
        {
            float radius = random.Range(9f, 19f);
            float sunk = random.Range(0f, 5f);
            for (float dx = -radius; dx < radius; dx += 2f)
            {
                float rise = MathF.Round((MathF.Sqrt((radius * radius) - (dx * dx)) * 0.75f) - sunk);
                if (rise > 0f)
                {
                    float jag = MathF.Abs((x + dx) % 6f) < 2f ? 1f : 0f;
                    layer.DrawRect(new Rect2(MathF.Round(x + dx), top - rise - jag, 2f, rise + jag + 1f), dark);
                    layer.DrawRect(new Rect2(MathF.Round(x + dx), top - rise - jag, 2f, 1f), rim);
                }
            }
        }

        for (float x = 6f; x < Zone.Width; x += random.Range(4f, 9f))
        {
            float y = MathF.Round(random.Range(top - 3f, bottom - 10f));
            layer.DrawRect(new Rect2(MathF.Round(x), y, 3f, 1f), leaf);
            layer.DrawRect(new Rect2(MathF.Round(x) + 1f, y - 1f, 2f, 1f), leaf);
        }

        // Low shrubs stand along the foot, so the shade does not end in a ruled line on the grass.
        Color shrub = new(0.1f, 0.16f, 0.11f);
        Color shrubRim = new(0.16f, 0.24f, 0.15f);
        for (float x = 4f; x < Zone.Width; x += random.Range(10f, 22f))
        {
            float radius = random.Range(6f, 12f);
            for (float dx = -radius; dx < radius; dx += 2f)
            {
                float rise = MathF.Round(MathF.Sqrt((radius * radius) - (dx * dx)) * 0.7f);
                float jag = MathF.Abs((x + dx) % 5f) < 2f ? 1f : 0f;
                layer.DrawRect(new Rect2(MathF.Round(x + dx), bottom - rise - jag + 1f, 2f, rise + jag + 1f), shrub);
                layer.DrawRect(new Rect2(MathF.Round(x + dx), bottom - rise - jag + 1f, 2f, 1f), shrubRim);
            }
        }
    }

    private void PaintYard(DrawLayer layer)
    {
        GroundSet ground = ArtLibrary.Ground;
        ManorGrounds manor = world.City.Manor;
        layer.DrawTextureRect(ground.Grass, new Rect2(0, manor.HouseBaseY - 20, Zone.Width, Zone.Height - manor.HouseBaseY + 20), true);
        float gx = manor.YardGateX;
        float length = manor.FenceY - manor.HouseBaseY + 10;
        layer.DrawTextureRect(ground.Gravel, new Rect2(gx - 36, manor.HouseBaseY + 4, 72, length), true);
        layer.DrawRect(new Rect2(gx - 36, manor.HouseBaseY + 4, 2, length), new Color(0, 0, 0, 0.3f));
        layer.DrawRect(new Rect2(gx + 34, manor.HouseBaseY + 4, 2, length), new Color(0, 0, 0, 0.3f));
        Rect2 path = new(gx - 36, manor.HouseBaseY + 4, 72, length);
        // From the steps of the house to the foot of the zone, with the path left to its own wear.
        Rect2 lawn = new(0, manor.HouseBaseY + 8, Zone.Width, Zone.Height - manor.HouseBaseY - 8);
        YardDetailArt.Draw(layer, YardDetailPlan.Lawn(Zone.Seed, lawn, path.Grow(4f)));
        YardDetailArt.Draw(layer, YardDetailPlan.Path(Zone.Seed, path));
    }

    // The blocks of a row take the shapes in turn, so no two neighbours match.
    private int HedgeShape(ManorGrounds manor, Vector2 foot)
        => ((int)MathF.Floor((foot.X - manor.HouseX) / 50f) + 16 + (Zone.Seed & 3)) % ManorScenery.HedgeLooks;
}
