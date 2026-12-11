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
        List<ManorRoomSpace> rooms = yard ? [] : ManorHomeSpaces.Rooms(world.City, world.BaseSpots, world.BoardX, floor => world.CatchBoardSpot is { } hung && hung.Zone == floor.Id ? new Vector2(hung.X, hung.Bottom) : null);
        manorKeepsakes = yard
            ? ManorHomePlan.Yard(ManorYard(), state, world.Seed)
            : [.. ManorHomePlan.Rooms(rooms, state, world.Seed).Where(k => k.Zone == Zone.Id)];
        if (!yard)
        {
            AddManorWalls();
        }

        foreach (ManorKeepsake keepsake in manorKeepsakes)
        {
            AddKeepsake(keepsake);
        }
    }

    // Portraits, damage and repairs on the back wall. They are planned around what the house was built with, and whatever the base or the keepsakes hang there later takes the place of a piece without moving the others.
    private void AddManorWalls()
    {
        List<Rect2> built = RoomFittings.Taken(Zone, WallDecorRules.Offsets(Zone), [], true);
        built.AddRange(Zone.Doorways.Select(d => new Rect2(d.X - 22f, 0f, 44f, ZoneInfo.FloorTop)));
        List<Rect2> later = [.. manorKeepsakes.Select(k => k.Area), .. world.BaseSpots.Where(s => s.Zone == Zone.Id).Select(ManorHomeSpaces.BaseRect)];
        if (world.BoardX(Zone) is { } board)
        {
            later.Add(new Rect2(board - 34f, 0f, 68f, ZoneInfo.FloorTop));
        }

        if (world.ContactRadioX(Zone) is { } radio)
        {
            later.Add(new Rect2(radio - 26f, 0f, 52f, ZoneInfo.FloorTop));
        }

        if (world.CatchBoardSpot is { } hung && hung.Zone == Zone.Id)
        {
            later.Add(CatchWall.Rect(new Vector2(hung.X, hung.Bottom)));
        }

        foreach (RoomSection section in Zone.Sections.Where(s => s.Row == 0))
        {
            foreach (ManorWallPiece piece in ManorWallPlan.Plan(section.X0, section.X1, section.Seed, built))
            {
                if (later.Any(r => r.Intersects(piece.Area)))
                {
                    continue;
                }

                Node2D holder = new() { Position = new Vector2(piece.Area.Position.X, ZoneInfo.FloorTop - 2f) };
                Texture2D texture = ManorWallArt.Get(piece);
                float drop = piece.Area.Position.Y - holder.Position.Y;
                if (piece.Kind is ManorWallKind.Portrait or ManorWallKind.Landscape or ManorWallKind.Sconce)
                {
                    holder.AddChild(new Sprite2D { Texture = texture, Centered = false, Position = new Vector2(2f, drop + 2f), Modulate = new Color(0f, 0f, 0f, 0.28f) });
                }

                holder.AddChild(new Sprite2D { Texture = texture, Centered = false, Position = new Vector2(0f, drop) });
                Entities.AddChild(holder);
                manorHomeNodes.Add(holder);
                Bind(holder, piece.Area.GetCenter().X, ZoneInfo.FloorTop + 2);
            }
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
