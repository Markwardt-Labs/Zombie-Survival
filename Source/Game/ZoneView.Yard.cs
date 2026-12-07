namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private void BuildYard()
    {
        ManorGrounds manor = world.City.Manor;
        ManorArt art = ArtLibrary.ManorExterior(world.Seed);
        sky = new SkyView(Zone.Width);
        AddChild(sky);
        AddChild(new DrawLayer(PaintYard, -5));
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
        Vector2[] brazierSpots =
        [
            new(manor.HouseX - 150, manor.HouseBaseY + 70),
            new(manor.HouseX + 150, manor.HouseBaseY + 70),
            new(manor.YardGateX - 70, manor.FenceY - 130),
            new(manor.YardGateX + 70, manor.FenceY - 130),
        ];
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
                    AddSprite(art.Fountain, decor.Foot);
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
                    AddSprite(art.Hedge, decor.Foot);
                    break;
            }
        }

        BuildFences(manor, art);
        world.RegisterOverlays(
            AddSprite(art.WatchtowerOverlay, new Vector2(Zone.Width - 120, manor.HouseBaseY + 90)),
            AddSprite(art.WorkshopOverlay, new Vector2(110, manor.HouseBaseY + 110)),
            AddSprite(art.GardenOverlay, new Vector2(Zone.Width - 150, manor.HouseBaseY + 240)));
        world.RefreshManorVisuals();
    }

    private void BuildFences(ManorGrounds manor, ManorArt art)
    {
        Texture2D post = art.FencePost;
        Texture2D segment = art.FenceSegments[0];
        float step = segment.GetWidth();
        float gateHalf = 48;
        for (float x = 20; x < manor.YardGateX - gateHalf - 4; x += step)
        {
            world.RegisterFence(AddSprite(segment, new Vector2(x + (step / 2f), manor.FenceY + 2)));
        }

        for (float x = manor.YardGateX + gateHalf + 4; x < Zone.Width - 20; x += step)
        {
            world.RegisterFence(AddSprite(segment, new Vector2(x + (step / 2f), manor.FenceY + 2)));
        }

        AddSprite(post, new Vector2(manor.YardGateX - gateHalf - 6, manor.FenceY + 4));
        AddSprite(post, new Vector2(manor.YardGateX + gateHalf + 6, manor.FenceY + 4));
        AddSprite(post, new Vector2(20, manor.FenceY + 4));
        AddSprite(post, new Vector2(Zone.Width - 20, manor.FenceY + 4));
        for (float y = manor.HouseBaseY + 24; y < manor.FenceY - 10; y += 26)
        {
            AddSprite(post, new Vector2(22, y));
            AddSprite(post, new Vector2(Zone.Width - 22, y));
        }

        world.RegisterGate(AddSprite(art.GateClosed[0], new Vector2(manor.YardGateX, manor.FenceY + 3)));
    }

    private void PaintYard(DrawLayer layer)
    {
        GroundSet ground = ArtLibrary.Ground;
        ManorGrounds manor = world.City.Manor;
        layer.DrawRect(new Rect2(0, 130, Zone.Width, manor.HouseBaseY - 130), new Color(0.07f, 0.1f, 0.09f));
        layer.DrawTextureRect(ground.Grass, new Rect2(0, manor.HouseBaseY - 20, Zone.Width, Zone.Height - manor.HouseBaseY + 20), true);
        float gx = manor.YardGateX;
        float length = manor.FenceY - manor.HouseBaseY + 10;
        layer.DrawTextureRect(ground.Gravel, new Rect2(gx - 36, manor.HouseBaseY + 4, 72, length), true);
        layer.DrawRect(new Rect2(gx - 36, manor.HouseBaseY + 4, 2, length), new Color(0, 0, 0, 0.3f));
        layer.DrawRect(new Rect2(gx + 34, manor.HouseBaseY + 4, 2, length), new Color(0, 0, 0, 0.3f));
    }
}
