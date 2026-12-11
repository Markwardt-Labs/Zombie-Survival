namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private readonly List<Node2D> manorHomeNodes = [];

    private IReadOnlyList<ManorKeepsake> manorKeepsakes = [];

    private string manorHomeKey = "\u0001";

    /// <summary>Gets the keepsakes of the manor shown in this zone.</summary>
    public IReadOnlyList<ManorKeepsake> Keepsakes => manorKeepsakes;

    /// <summary>Draws the keepsakes of the manor in its yard and rooms, only again when something they show or the props of the base change.</summary>
    public void RefreshManorHome()
    {
        if (world.Campaign == null || !world.IsReady)
        {
            return;
        }

        ManorGrounds manor = world.City.Manor;
        bool yard = Zone.Id == manor.YardZone;
        if (!yard && !(Zone.IsRoom && Zone.BuildingId == manor.BuildingId))
        {
            return;
        }

        ManorHomeState state = world.ManorHome;
        string key = $"{state.Key}#{world.BaseDressKey}#{(yard ? string.Join(',', world.Manor.Upgrades.Order()) : string.Empty)}";
        if (key == manorHomeKey)
        {
            return;
        }

        manorHomeKey = key;
        sightItems.RemoveAll(i => manorHomeNodes.Contains(i.Node));
        foreach (Node2D node in manorHomeNodes)
        {
            node.QueueFree();
        }

        manorHomeNodes.Clear();
        manorKeepsakes = yard
            ? ManorHomePlan.Yard(ManorYard(), state, world.Seed)
            : [.. ManorHomePlan.Rooms(ManorHomeSpaces.Rooms(world.City, world.BaseSpots, world.BoardX, floor => world.CatchBoardSpot is { } hung && hung.Zone == floor.Id ? new Vector2(hung.X, hung.Bottom) : null), state, world.Seed).Where(k => k.Zone == Zone.Id)];
        foreach (ManorKeepsake keepsake in manorKeepsakes)
        {
            AddKeepsake(keepsake);
        }
    }

    private void AddKeepsake(ManorKeepsake keepsake)
    {
        Rect2 area = keepsake.Area;
        float sort = keepsake.Mount switch
        {
            ManorMount.Wall => ZoneInfo.FloorTop - 1.5f,
            ManorMount.House => world.City.Manor.HouseBaseY + 0.5f,
            ManorMount.Post => world.City.Manor.FenceY + 4.5f,
            ManorMount.Stand => area.End.Y,
            _ => area.GetCenter().Y,
        };
        Node2D holder = new() { Position = new Vector2(area.Position.X, sort), ZIndex = keepsake.Mount == ManorMount.Floor ? -1 : 0 };
        Texture2D texture = ManorKeepsakeArt.Get(keepsake.Kind, keepsake.Amount, keepsake.Look);
        if (keepsake.Mount == ManorMount.Wall)
        {
            // A thin shadow under it, so it reads as standing proud of the wall.
            holder.AddChild(new Sprite2D { Texture = texture, Centered = false, Position = new Vector2(2f, area.Position.Y - sort + 2f), Modulate = new Color(0f, 0f, 0f, 0.28f) });
        }
        else if (keepsake.Mount == ManorMount.Stand)
        {
            holder.AddChild(new Sprite2D { Texture = ArtLibrary.Shadow((int)area.Size.X), ZIndex = -1, Position = new Vector2(area.Size.X / 2f, -2f) });
        }

        holder.AddChild(new Sprite2D { Texture = texture, Centered = false, Position = new Vector2(0f, area.Position.Y - sort) });
        Entities.AddChild(holder);
        manorHomeNodes.Add(holder);
        if (Zone.IsRoom)
        {
            Bind(holder, area.GetCenter().X, keepsake.Mount == ManorMount.Wall ? ZoneInfo.FloorTop + 2 : area.GetCenter().Y);
        }
    }

    private ManorYardSpace ManorYard()
    {
        ManorGrounds manor = world.City.Manor;
        ManorArt art = ArtLibrary.ManorExterior(world.Seed);
        List<Rect2> taken = [];
        Rect2 Standing(Texture2D texture, Vector2 foot)
            => new(foot.X - (texture.GetWidth() / 2f), foot.Y - texture.GetHeight(), texture.GetWidth(), texture.GetHeight());
        foreach (YardDecor decor in manor.Scenery)
        {
            Texture2D? texture = decor.Kind switch
            {
                "fountain" => art.Fountain,
                "statue" => art.Statue,
                "tree" => art.Trees[decor.Variant % art.Trees.Length],
                "lamp" => art.LampPost,
                _ => null,
            };
            if (texture != null)
            {
                taken.Add(Standing(texture, decor.Foot));
            }
        }

        if (world.Manor.Upgrades.Contains(ManorUpgrade.Watchtower))
        {
            taken.Add(Standing(art.WatchtowerOverlay, YardScenery.Tower(Zone.Width, manor)));
        }

        if (world.Manor.Upgrades.Contains(ManorUpgrade.Workshop))
        {
            taken.Add(Standing(art.WorkshopOverlay, YardScenery.Workshop(manor)));
        }

        if (world.Manor.Upgrades.Contains(ManorUpgrade.Garden))
        {
            taken.Add(Standing(art.GardenOverlay, YardScenery.Garden(Zone.Width, manor)));
        }

        taken.AddRange(world.BaseSpotsIn(Zone.Id).Select(ManorHomeSpaces.BaseRect));
        return new ManorYardSpace(Zone.Id, manor.HouseX, manor.HouseBaseY, manor.YardGateX, manor.FenceY, Zone.Width, taken);
    }
}
