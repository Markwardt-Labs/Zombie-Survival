namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private readonly Dictionary<int, FacadeMarkSlot> facadeMarks = [];

    private readonly Dictionary<int, RouteMarkSlot> routeMarks = [];

    /// <summary>Returns the mark a built building front shows, or none when its chunk is not built.</summary>
    public FacadeMark FacadeMarkShown(int building)
        => facadeMarks.TryGetValue(building, out FacadeMarkSlot? slot) ? slot.Shown : FacadeMark.None;

    /// <summary>Gets how many route props (blockage piles and risk lanterns) stand in the zone.</summary>
    public int RouteMarkCount
        => routeMarks.Count;

    // Gives a building front its holder for the mark: a child of the facade sprite, drawn in texture pixels, so it sorts with the front and goes when its chunk goes.
    private void AddFacadeMarks(Sprite2D facadeSprite, BuildingInfo building, FacadeInfo facade, StreetChunk chunk)
    {
        Node2D care = new();
        facadeSprite.AddChild(care);
        Node2D holder = new();
        facadeSprite.AddChild(holder);
        FacadeMarkSlot slot = new(holder, care, building, facade);
        facadeMarks[building.Id] = slot;
        chunk.Marked.Add(building.Id);
        ApplyFacadeMark(slot);
    }

    /// <summary>Redraws the mark of one building front after its dead were cleared.</summary>
    public void RefreshFacadeMark(int building)
    {
        if (facadeMarks.TryGetValue(building, out FacadeMarkSlot? slot) && IsInstanceValid(slot.Holder))
        {
            ApplyFacadeMark(slot);
        }
    }

    private void ApplyFacadeMark(FacadeMarkSlot slot)
    {
        FacadeMark mark = world.MarkOf(slot.Building);
        if (mark == slot.Shown)
        {
            return;
        }

        slot.Shown = mark;
        foreach (Node child in slot.Holder.GetChildren())
        {
            child.QueueFree();
        }

        if (mark == FacadeMark.None)
        {
            return;
        }

        FacadeInfo facade = slot.Facade;
        Rect2I door = facade.DoorOpening;
        int seed = slot.Building.Seed;
        bool right = (seed & 1) == 0;
        if (mark == FacadeMark.Cleared)
        {
            Texture2D chalk = WorldMarkArt.Texture(WorldMarkArt.Chalk(seed / 3));
            int x = WorldMarkRules.BesideDoor(door.Position.X, door.End.X, facade.Width, chalk.GetWidth(), right);
            AddMark(slot.Holder, chalk, WorldMarkRules.ClearOfPlate(new Vector2(x, door.Position.Y + 6), chalk.GetSize(), facade.NumberPlate));
            return;
        }

        bool heavy = mark == FacadeMark.Cracked;
        Texture2D scratches = WorldMarkArt.Texture(WorldMarkArt.Scratches(seed / 3, heavy));
        int at = WorldMarkRules.ClearOfTags(door.Position.X, door.End.X, facade.Width, scratches.GetSize(), door.Position.Y + 4, right, facade.Tags);
        AddMark(slot.Holder, scratches, WorldMarkRules.ClearOfPlate(new Vector2(at, door.Position.Y + 4), scratches.GetSize(), facade.NumberPlate));
        if (heavy && PickWindow(facade, seed) is { } window)
        {
            Texture2D crack = WorldMarkArt.Texture(WorldMarkArt.Crack(seed / 5));
            AddMark(slot.Holder, crack, new Vector2(window.CenterX - (crack.GetWidth() / 2), window.Top + Math.Max(0, (window.Height - crack.GetHeight()) / 2)));
        }
    }

    private static FacadeOpening? PickWindow(FacadeInfo facade, int seed)
    {
        List<FacadeOpening> ground = [.. facade.Openings.Where(o => o.Floor == 0 && !o.Barred && o.Width >= 8 && o.Height >= 8)];
        return ground.Count == 0 ? null : ground[Math.Abs(seed) % ground.Count];
    }

    private static void AddMark(Node2D holder, Texture2D texture, Vector2 at)
        => holder.AddChild(new Sprite2D { Texture = texture, Centered = false, Position = at });

    /// <summary>Draws the props of the supply routes that stand in this zone: the pile of rubble where a route is blocked and a lantern post at each linked outpost, green, amber or red by the risk of its link. Props are only rebuilt when what they show changed.</summary>
    public void RefreshRouteMarks()
    {
        if (world.Campaign == null || !world.IsReady || Zone.Kind is ZoneKind.Room or ZoneKind.Roof or ZoneKind.Yard)
        {
            return;
        }

        CampaignState campaign = world.Campaign;
        Dictionary<int, (WorldMarkKind Kind, int Look)> wanted = [];
        foreach (int id in campaign.Outposts)
        {
            if (!InThisZone(id) || id == campaign.Base)
            {
                continue;
            }

            if (campaign.Blocked.Contains(id))
            {
                wanted[(id * 2) + 1] = (WorldMarkKind.Pile, Math.Abs(id) % WorldMarkArt.Variants);
            }
            else
            {
                int risk = world.RiskTo(id);
                if (risk >= 0)
                {
                    wanted[id * 2] = (WorldMarkKind.Post, WorldMarkRules.PostLook(RoutePlan.Rate(risk)));
                }
            }
        }

        foreach (int key in routeMarks.Keys.ToList())
        {
            if (!wanted.TryGetValue(key, out (WorldMarkKind Kind, int Look) want) || routeMarks[key].Look != want.Look)
            {
                routeMarks[key].Node.QueueFree();
                routeMarks.Remove(key);
            }
        }

        foreach ((int key, (WorldMarkKind kind, int look)) in wanted)
        {
            if (routeMarks.ContainsKey(key))
            {
                continue;
            }

            int outpost = key / 2;
            (int _, float x) = world.City.OutpostSpot(outpost);
            Node2D node = new();
            if (kind == WorldMarkKind.Pile)
            {
                Texture2D pile = WorldMarkArt.Texture(WorldMarkArt.Pile(look));
                float y = Zone.Floor.GetCenter().Y + 12f;
                node.Position = new Vector2(x, y);
                node.AddChild(new Sprite2D { Texture = pile, Centered = false, Position = new Vector2(-(pile.GetWidth() / 2f), -pile.GetHeight() + 3f) });
            }
            else
            {
                Texture2D post = WorldMarkArt.Texture(WorldMarkArt.Post(look));
                BuildingInfo? building = outpost < world.City.Buildings.Count ? world.City.Buildings[outpost] : null;
                float at = building != null ? building.DoorX - (building.DoorWidth / 2f) - 14f : x - 40f;
                node.Position = new Vector2(at, (building != null ? CityMap.BaseY : Zone.Floor.GetCenter().Y) + 22f);
                node.AddChild(new Sprite2D { Texture = post, Centered = false, Position = new Vector2(-(post.GetWidth() / 2f), -post.GetHeight()) });
                node.AddChild(new Sprite2D { Texture = ArtLibrary.Shadow(8), Position = new Vector2(0, -1), ZIndex = -1, Modulate = new Color(1, 1, 1, 0.7f) });
            }

            Entities.AddChild(node);
            routeMarks[key] = new RouteMarkSlot(node, kind, look);
        }
    }

    private enum WorldMarkKind
    {
        Pile,
        Post,
    }

    private sealed class FacadeMarkSlot(Node2D holder, Node2D care, BuildingInfo building, FacadeInfo facade)
    {
        public Node2D Holder { get; } = holder;

        public Node2D Care { get; } = care;

        public FrontDressing? Dressed { get; set; }

        public FrontCare DaysCare { get; set; }

        public int Homecoming { get; set; }

        public BuildingInfo Building { get; } = building;

        public FacadeInfo Facade { get; } = facade;

        public FacadeMark Shown { get; set; }
    }

    private sealed class RouteMarkSlot(Node2D node, WorldMarkKind kind, int look)
    {
        public Node2D Node { get; } = node;

        public WorldMarkKind Kind { get; } = kind;

        public int Look { get; } = look;
    }
}
