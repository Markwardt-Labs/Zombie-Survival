namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private ManorArt? manorArt;

    private readonly List<Sprite2D> fenceSprites = [];

    private Sprite2D? gateSprite;

    private Sprite2D? towerSprite;

    private Sprite2D? workshopSprite;

    private Sprite2D? gardenSprite;

    private Sprite2D? glowSprite;

    private bool gateOpenShown;

    private void BuildManorVisuals()
    {
        manorArt = ManorArt.Build(Seed);
        ManorGrounds manor = City.Manor;
        BuildingInfo house = City.Buildings[manor.BuildingId];
        Texture2D houseTexture = manorArt.House;
        house.DoorX = manor.HouseX - (houseTexture.GetWidth() / 2f) + manorArt.HouseDoorCenterX;
        house.DoorWidth = manorArt.HouseDoorWidth;
        house.Name = "The Manor";
        house.Height = houseTexture.GetHeight();
        AddEntity(houseTexture, new Vector2(manor.HouseX, manor.HouseBaseY));
        glowSprite = AddEntity(manorArt.FloodlightGlow, new Vector2(manor.HouseX, manor.HouseBaseY));
        glowSprite.ZIndex = 3;
        glowSprite.Visible = false;
        glowSprite.Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add };
        facadeSprites[house.Id] = glowSprite;
        DoorOverlay doorOverlay = new(Door(house.Id), house.DoorWidth) { Position = new Vector2(house.DoorX, house.BaseY + 1) };
        cityEntities.AddChild(doorOverlay);
        AddEntity(manorArt.Path, new Vector2(manor.GateX, manor.HouseBaseY + manorArt.Path.GetHeight() + 4));
        AddEntity(manorArt.Fountain, new Vector2(manor.GateX, manor.HouseBaseY + 190));
        City.AddObstacle(new Rect2(manor.GateX - 22, manor.HouseBaseY + 176, 44, 14));
        AddEntity(manorArt.Statue, new Vector2(manor.GateX - 130, manor.HouseBaseY + 160));
        City.AddObstacle(new Rect2(manor.GateX - 138, manor.HouseBaseY + 154, 16, 8));
        AddEntity(manorArt.Statue, new Vector2(manor.GateX + 130, manor.HouseBaseY + 160)).FlipH = true;
        City.AddObstacle(new Rect2(manor.GateX + 122, manor.HouseBaseY + 154, 16, 8));
        Vector2[] trees = [new(manor.X0 + 60, manor.HouseBaseY + 110), new(manor.X1 - 60, manor.HouseBaseY + 100), new(manor.X0 + 70, manor.FenceY - 40), new(manor.X1 - 90, manor.FenceY - 36)];
        for (int i = 0; i < trees.Length; i++)
        {
            AddEntity(manorArt.Trees[i % manorArt.Trees.Length], trees[i]);
            City.AddObstacle(new Rect2(trees[i].X - 7, trees[i].Y - 7, 14, 7));
        }

        foreach (float side in new[] { -1f, 1f })
        {
            AddEntity(manorArt.LampPost, new Vector2(manor.GateX + (side * 62), manor.FenceY - 24));
            AddEntity(manorArt.LampPost, new Vector2(manor.GateX + (side * 62), manor.HouseBaseY + 150));
            for (int i = 1; i <= 4; i++)
            {
                float x = manor.HouseX + (side * (houseTexture.GetWidth() / 2f - 20 - ((i - 1) * 50)));
                AddEntity(manorArt.Hedge, new Vector2(x, manor.HouseBaseY + 30));
            }
        }

        BuildFences(manor);
        towerSprite = AddEntity(manorArt.WatchtowerOverlay, new Vector2(manor.X1 - 70, manor.HouseBaseY + 80));
        workshopSprite = AddEntity(manorArt.WorkshopOverlay, new Vector2(manor.X0 + 110, manor.HouseBaseY + 100));
        gardenSprite = AddEntity(manorArt.GardenOverlay, new Vector2(manor.X1 - 150, manor.HouseBaseY + 220));
        towerSprite.GetParent<Node2D>().Visible = false;
        workshopSprite.GetParent<Node2D>().Visible = false;
        gardenSprite.GetParent<Node2D>().Visible = false;
        RefreshManorVisuals();
    }

    private void BuildFences(ManorGrounds manor)
    {
        Texture2D post = manorArt!.FencePost;
        Texture2D segment = manorArt.FenceSegments[0];
        float step = segment.GetWidth();
        for (float x = manor.X0; x < manor.GateLeft - 4; x += step)
        {
            fenceSprites.Add(AddEntity(segment, new Vector2(x + (step / 2f), manor.FenceY + 2)));
        }

        for (float x = manor.GateRight + 4; x < manor.X1 - 4; x += step)
        {
            fenceSprites.Add(AddEntity(segment, new Vector2(x + (step / 2f), manor.FenceY + 2)));
        }

        AddEntity(post, new Vector2(manor.GateLeft - 6, manor.FenceY + 4));
        AddEntity(post, new Vector2(manor.GateRight + 6, manor.FenceY + 4));
        AddEntity(post, new Vector2(manor.X0 + 6, manor.FenceY + 4));
        AddEntity(post, new Vector2(manor.X1 - 6, manor.FenceY + 4));
        for (float y = manor.HouseBaseY + 24; y < manor.FenceY - 10; y += 26)
        {
            AddEntity(post, new Vector2(manor.X0 + 10, y));
            AddEntity(post, new Vector2(manor.X1 - 10, y));
        }

        gateSprite = AddEntity(manorArt.GateClosed[0], new Vector2(manor.GateX, manor.FenceY + 3));
    }

    private Sprite2D AddEntity(Texture2D texture, Vector2 foot)
    {
        Node2D holder = new() { Position = foot };
        Sprite2D sprite = new() { Texture = texture, Centered = false, Position = new Vector2(-texture.GetWidth() / 2f, -texture.GetHeight()) };
        holder.AddChild(sprite);
        cityEntities.AddChild(holder);
        return sprite;
    }

    private void RefreshManorVisuals()
    {
        if (manorArt == null || gateSprite == null)
        {
            return;
        }

        int wall = Math.Clamp(Manor.WallLevel, 0, manorArt.FenceSegments.Length - 1);
        foreach (Sprite2D sprite in fenceSprites)
        {
            sprite.Texture = manorArt.FenceSegments[wall];
            sprite.Position = new Vector2(-sprite.Texture.GetWidth() / 2f, -sprite.Texture.GetHeight());
        }

        UpdateGate(gateOpenShown);
        towerSprite!.GetParent<Node2D>().Visible = Manor.Upgrades.Contains(ManorUpgrade.Watchtower);
        workshopSprite!.GetParent<Node2D>().Visible = Manor.Upgrades.Contains(ManorUpgrade.Workshop);
        gardenSprite!.GetParent<Node2D>().Visible = Manor.Upgrades.Contains(ManorUpgrade.Garden);
        glowSprite!.Visible = Manor.Upgrades.Contains(ManorUpgrade.Floodlights);
    }

    private void UpdateGate(bool open)
    {
        if (manorArt == null || gateSprite == null)
        {
            return;
        }

        Texture2D texture = Manor.GateBroken
            ? manorArt.GateBroken
            : (open ? manorArt.GateOpen : manorArt.GateClosed)[Math.Clamp(Manor.GateLevel, 0, 2)];
        gateSprite.Texture = texture;
        gateSprite.Position = new Vector2(-texture.GetWidth() / 2f, -texture.GetHeight());
    }

    private void UpdateManorGate()
    {
        if (manorArt == null)
        {
            return;
        }

        ManorGrounds manor = City.Manor;
        bool near = Players.Values.Any(p => p.Zone == 0 && Math.Abs(p.Position.X - manor.GateX) < 64 && Math.Abs(p.Position.Y - manor.FenceY) < 40);
        if (near != gateOpenShown)
        {
            gateOpenShown = near;
            UpdateGate(near);
        }
    }

    private void UpdateWatchtower(float dt)
    {
        if (!Manor.Upgrades.Contains(ManorUpgrade.Watchtower))
        {
            return;
        }

        towerTimer -= dt;
        if (towerTimer > 0f)
        {
            return;
        }

        towerTimer = 1.6f;
        ManorGrounds manor = City.Manor;
        Vector2 tower = new(manor.X1 - 70, manor.HouseBaseY + 80);
        ZombieActor? target = Zombies.Values
            .Where(z => z.Zone == 0 && z.Targetable && z.Position.X > manor.X0 - 160 && z.Position.X < manor.X1 + 160 && z.Position.Y > manor.HouseBaseY - 40 && z.Position.Y < manor.FenceY + 160)
            .OrderBy(z => z.Position.DistanceTo(tower))
            .FirstOrDefault();
        if (target != null && target.Position.DistanceTo(tower) < 380f)
        {
            BroadcastFx(0, target.Position + new Vector2(0, -20), FxKind.Blood);
            BroadcastSound("hit", 0, target.Position);
            if (target.TakeHit(16f, Vector2.Zero, -1))
            {
                OnZombieKilled(target);
            }
        }
    }

    private float towerTimer;
}
