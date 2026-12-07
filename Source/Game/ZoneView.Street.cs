namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private static readonly int fenceFoot = CityMap.ZoneHeight - 2;

    private void BuildStreet()
    {
        sky = new SkyView(Zone.Width);
        AddChild(sky);
        AddChild(new DrawLayer(PaintStreet, -5));
        AddChild(Entities);
        foreach (BuildingInfo building in world.City.Buildings.Where(b => b.Street == Zone.Id && !b.IsManor))
        {
            FacadeInfo facade = ArtLibrary.Facade(building);
            AddSprite(facade.Texture, new Vector2(building.CenterX, CityMap.BaseY));
        }

        foreach (GateInfo gate in Zone.Gates)
        {
            switch (gate.Kind)
            {
                case GateKind.FrontDoor:
                    BuildingInfo building = world.City.Buildings[gate.BuildingId];
                    float half = building.DoorWidth / 2f;
                    AddGateVisual(gate, GateStyle.Facade, new Vector2(gate.Position, CityMap.BaseY + 1), new Rect2(-half + 1, -45, building.DoorWidth - 2, 45), Vector2.Zero);
                    break;
                case GateKind.Alley when gate.Side == GateSide.North:
                    AddSprite(ArtLibrary.AlleyNorth(gate.Id), new Vector2(gate.Position, CityMap.BaseY));
                    break;
                case GateKind.Alley:
                    AddSprite(ArtLibrary.FenceGapAlley(gate.Id), new Vector2(gate.Position, fenceFoot));
                    break;
                case GateKind.BackDoor:
                    AddSprite(ArtLibrary.FenceGapService(gate.Id), new Vector2(gate.Position, fenceFoot));
                    AddGateVisual(gate, GateStyle.FenceDoor, new Vector2(gate.Position, fenceFoot), new Rect2(-13, -34, 26, 34), Vector2.Zero);
                    break;
            }
        }

        foreach (StreetProp prop in Zone.StreetProps)
        {
            StreetPropDef def = StreetPropCatalog.Get(prop.Id);
            AddShadowed(ArtLibrary.StreetProp(prop.Id, prop.Seed), prop.Position, def.FootWidth, prop.Flip);
            if (prop.Id == "trash_can" && SeededRandom.From(prop.Seed, 77).Chance(0.4f))
            {
                AddFire(Entities, prop.Position, 100f, 1f, false, prop.Seed);
            }
        }

        AddSprite(ArtLibrary.StreetEnd(Zone.Id), new Vector2(32, fenceFoot));
        AddSprite(ArtLibrary.StreetEnd(Zone.Id + 1), new Vector2(Zone.Width - 32, fenceFoot), true);
        float[] gaps = Zone.Gates.Where(g => g.Side == GateSide.South).Select(g => g.Position).ToArray();
        for (float x = 0; x < Zone.Width; x += 32)
        {
            float center = x + 16;
            if (gaps.Any(g => Math.Abs(g - center) < 56))
            {
                continue;
            }

            AddSprite(ArtLibrary.FenceTile((int)(x / 32f)), new Vector2(center, fenceFoot));
        }

        if (Zone.Id == world.City.Manor.StreetZone)
        {
            BuildManorFrontage();
        }
    }

    private void PaintStreet(DrawLayer layer)
    {
        GroundSet ground = ArtLibrary.Ground;
        float width = Zone.Width;
        float baseY = CityMap.BaseY;
        SeededRandom random = SeededRandom.From(Zone.Seed, 11);
        float x = 0;
        while (x < width)
        {
            float x1 = Math.Min(width, x + random.Range(90, 280));
            float top = MathF.Round(random.Range(40, 112));
            float height = baseY - top;
            for (float tx = MathF.Floor(x / 128f) * 128f; tx < x1; tx += 128f)
            {
                float left = Math.Max(x, tx);
                float right = Math.Min(x1, tx + 128f);
                Texture2D tile = ArtLibrary.AlleyWall((int)(tx / 128f));
                layer.DrawTextureRectRegion(tile, new Rect2(left, top, right - left, height), new Rect2(left - tx, tile.GetHeight() - height, right - left, height));
            }

            layer.DrawRect(new Rect2(x, top - 3, x1 - x, 3), new Color(0.2f, 0.18f, 0.22f));
            layer.DrawRect(new Rect2(x, top - 3, x1 - x, 1), new Color(0.38f, 0.34f, 0.38f));
            x = x1;
        }

        layer.DrawTextureRect(ground.Sidewalk, new Rect2(0, baseY, width, 36), true);
        layer.DrawRect(new Rect2(0, baseY, width, 3), new Color(0, 0, 0, 0.45f));
        layer.DrawTextureRect(ground.Curb, new Rect2(0, baseY + 36, width, 12), true);
        layer.DrawTextureRect(ground.Asphalt, new Rect2(0, baseY + 48, width, 64), true);
        layer.DrawRect(new Rect2(0, baseY + 50, width, 2), new Color(0, 0, 0, 0.25f));
        layer.DrawTextureRect(ground.Curb, new Rect2(0, baseY + 112, width, 12), true);
        layer.DrawTextureRect(ground.Sidewalk, new Rect2(0, baseY + 124, width, 26), true);
        for (float dash = 20; dash < width; dash += 64)
        {
            layer.DrawTextureRect(ground.RoadDash, new Rect2(dash, baseY + 78, 28, 3), false);
        }

        Texture2D[] decals = ground.Decals;
        SeededRandom scatter = SeededRandom.From(Zone.Seed, 44);
        for (int i = 0; i < 70 && decals.Length > 0; i++)
        {
            Texture2D decal = scatter.Pick(decals);
            Vector2 at = new(scatter.Range(60, width - 60), scatter.Range(CityMap.FloorTop + 6, CityMap.FloorBottom - 6));
            layer.DrawTexture(decal, at - (decal.GetSize() / 2f));
        }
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
