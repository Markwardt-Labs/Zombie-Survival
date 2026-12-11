namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private readonly Dictionary<int, MarkerSet> markers = [];

    private readonly List<MarkerGlow> glows = [];

    /// <summary>Draws the banner and additions of the base, the flags of the outposts, the lanterns of the stations and the red cross of lost outposts that stand in this zone, and removes the ones that no longer apply. A marker is only rebuilt when what it shows changed, and no chunk is rebuilt.</summary>
    public void RefreshBaseMarkers()
    {
        if (world.Campaign == null || !world.IsReady)
        {
            return;
        }

        CampaignState campaign = world.Campaign;
        HashSet<int> wanted = [];
        if (campaign.Base >= 0)
        {
            wanted.Add(campaign.Base);
        }

        wanted.UnionWith(campaign.Outposts);
        wanted.UnionWith(campaign.Lost);
        Dictionary<int, bool> sources = BaseMarkerPlan.ConnectedSources(campaign);
        wanted.UnionWith(sources.Keys);
        IReadOnlySet<int> network = campaign.Network();
        foreach (int id in wanted)
        {
            if (!InThisZone(id))
            {
                continue;
            }

            bool isBase = id == campaign.Base;
            bool lost = campaign.Lost.Contains(id);
            bool manned = campaign.IsManned(id);
            List<MarkerPiece> pieces = lost ? BaseMarkerPlan.ForLost() : isBase ? BaseMarkerPlan.ForBase(campaign.Projects) : sources.TryGetValue(id, out bool complete) && !campaign.Outposts.Contains(id) ? BaseMarkerPlan.ForSource(complete) : BaseMarkerPlan.ForOutpostOf(campaign, id, network, world.FortifiedLevel);
            string signature = BaseMarkerPlan.Signature(pieces, manned);
            if (markers.TryGetValue(id, out MarkerSet? existing))
            {
                if (existing.Signature == signature)
                {
                    continue;
                }

                ClearMarker(id);
            }

            MarkerSet set = new(signature);
            markers[id] = set;
            BuildMarker(id, pieces, manned, set);
        }

        foreach (int id in markers.Keys.Where(id => !wanted.Contains(id)).ToList())
        {
            ClearMarker(id);
        }
    }

    private bool InThisZone(int id)
        => world.City.NodeOf(id) is { } node ? node.Zone == Zone.Id : world.City.Buildings[id].Street == Zone.Id;

    private void ClearMarker(int id)
    {
        if (!markers.Remove(id, out MarkerSet? set))
        {
            return;
        }

        foreach (Node2D node in set.Nodes)
        {
            node.QueueFree();
        }

        foreach (MarkerGlow glow in set.Glows)
        {
            glows.Remove(glow);
        }
    }

    private void BuildMarker(int id, List<MarkerPiece> pieces, bool manned, MarkerSet set)
    {
        MarkerFrame frame = FrameOf(id);
        foreach (MarkerPiece piece in pieces)
        {
            AddPiece(piece, frame, manned, set);
        }
    }

    private MarkerFrame FrameOf(int id)
    {
        if (world.City.NodeOf(id) is { } node)
        {
            bool tunnel = Zone.Kind == ZoneKind.Tunnel;
            float y = tunnel ? Zone.Floor.Position.Y + 34f : CityMap.BaseY + 34f;
            return new MarkerFrame { CenterX = node.X, Left = node.X - 30f, Right = node.X + 30f, DoorX = node.X, DoorWidth = 30, RoofY = y - 40f, DoorTopY = y - 40f, GroundY = y, Node = true, Tunnel = tunnel };
        }

        BuildingInfo building = world.City.Buildings[id];
        if (building.IsManor)
        {
            ManorGrounds manor = world.City.Manor;
            float roof = CityMap.BaseY - 120f;
            return new MarkerFrame { CenterX = manor.StreetGateX, Left = manor.StreetGateX - 130f, Right = manor.StreetGateX + 130f, DoorX = manor.StreetGateX, DoorWidth = 96, RoofY = roof, DoorTopY = CityMap.BaseY - 60f, GroundY = CityMap.BaseY + 4f, Manor = true };
        }

        FacadeInfo facade = ArtLibrary.Facade(building);
        RoofLine roofLine = facade.Painted.BaseRoof;
        float top = RoofStand.Wall(roofLine);
        float doorTop = CityMap.BaseY - facade.Height + facade.DoorOpening.Position.Y;
        return new MarkerFrame { CenterX = building.CenterX, Left = building.CenterX - (building.WallWidth / 2f), Right = building.CenterX + (building.WallWidth / 2f), DoorX = building.DoorX, DoorWidth = building.DoorWidth, RoofY = top, DoorTopY = doorTop, GroundY = CityMap.BaseY, Roof = roofLine, PictureLeft = building.CenterX - (roofLine.Width / 2) };
    }

    private void AddPiece(MarkerPiece piece, MarkerFrame f, bool manned, MarkerSet set)
    {
        MarkerGround ground = new(Zone.Id, f.Left, f.Right, f.DoorX, f.DoorWidth, f.GroundY, f.Manor, f.Node);
        if (ground.OnGround(piece))
        {
            foreach ((Vector2 foot, bool flip) in ground.Feet(piece))
            {
                switch (piece)
                {
                    case MarkerPiece.Lamp:
                        AddLamp(set, foot);
                        break;
                    case MarkerPiece.Lantern:
                        AddLantern(set, foot, f.Tunnel);
                        break;
                    default:
                        Put(set, piece, foot, flip, piece != MarkerPiece.Flag || manned);
                        break;
                }
            }

            return;
        }

        float width = f.Right - f.Left;
        switch (piece)
        {
            case MarkerPiece.Banner:
                Put(set, piece, new Vector2(f.Left + 14f, Math.Max(f.RoofY + 44f, f.DoorTopY - 10f)));
                break;
            case MarkerPiece.Turret when !f.Manor:
                Put(set, piece, OnRoof(f, piece, f.CenterX - (width * 0.26f)));
                break;
            case MarkerPiece.WatchPost when !f.Manor:
                Put(set, piece, OnRoof(f, piece, f.Right - 20f));
                break;
            case MarkerPiece.Antenna when !f.Manor:
                AddAntenna(set, OnRoof(f, piece, f.CenterX + (width * 0.28f)));
                break;
            case MarkerPiece.Beacon when !f.Manor:
                AddBeacon(set, OnRoof(f, piece, f.CenterX));
                break;
            case MarkerPiece.Siren when !f.Manor:
                Put(set, piece, OnRoof(f, piece, f.CenterX + 22f));
                break;
            case MarkerPiece.SourceSign:
                AddSourceSign(set, new Vector2(f.DoorX + (f.DoorWidth / 2f) + 18f, f.DoorTopY + 22f));
                break;
            case MarkerPiece.SourceBanner:
                Put(set, piece, new Vector2(f.Right - 14f, f.RoofY + 34f));
                break;
            case MarkerPiece.LostCross when f.Node:
                Put(set, piece, new Vector2(f.CenterX, f.GroundY - 20f));
                break;
            case MarkerPiece.LostCross:
                // Daubed across the door itself, not on the wall above it.
                Put(set, piece, new Vector2(f.DoorX, BaseMarkerPlan.LostCrossFoot(f.DoorTopY, f.GroundY)));
                break;
        }
    }

    private static Vector2 OnRoof(MarkerFrame f, MarkerPiece piece, float x)
    {
        Texture2D texture = BaseMarkerArt.Get(piece, true);
        return new Vector2(x, f.Feet(x, texture.GetWidth(), texture.GetHeight()));
    }

    private Sprite2D Put(MarkerSet set, MarkerPiece piece, Vector2 foot, bool flip = false, bool manned = true)
    {
        Texture2D texture = BaseMarkerArt.Get(piece, manned);
        // Things that hang on a facade sort in front of it, since the facade and its street share one sorting pass.
        float sortY = piece is MarkerPiece.Banner or MarkerPiece.LostCross or MarkerPiece.SourceSign or MarkerPiece.SourceBanner && foot.Y < CityMap.BaseY + 1 && Zone.Kind == ZoneKind.Street ? CityMap.BaseY + 1 : foot.Y;
        Node2D holder = new() { Position = new Vector2(MathF.Round(foot.X), MathF.Round(sortY)) };
        Sprite2D sprite = new() { Texture = texture, Centered = false, Position = new Vector2(-(texture.GetWidth() / 2), -texture.GetHeight() - MathF.Round(sortY - foot.Y)), FlipH = flip };
        holder.AddChild(sprite);
        Entities.AddChild(holder);
        set.Nodes.Add(holder);
        return sprite;
    }

    private void AddGlow(MarkerSet set, Node2D holder, Vector2 at, int size, Color color, float radius, float energy, bool always)
    {
        MarkerGlow glow = new(BaseMarkerArt.Bulb(size, color), color, radius, energy, always) { Position = at };
        holder.AddChild(glow);
        glows.Add(glow);
        set.Glows.Add(glow);
    }

    private void AddLamp(MarkerSet set, Vector2 foot)
    {
        Sprite2D sprite = Put(set, MarkerPiece.Lamp, foot);
        Node2D holder = (Node2D)sprite.GetParent();
        AddGlow(set, holder, new Vector2(-14f, -34f), 5, new Color(1f, 0.85f, 0.5f), 150f, 1f, false);
    }

    private void AddSourceSign(MarkerSet set, Vector2 foot)
    {
        Sprite2D sprite = Put(set, MarkerPiece.SourceSign, foot);
        Node2D holder = (Node2D)sprite.GetParent();
        AddGlow(set, holder, new Vector2(5f, -19f), 3, new Color(0.4f, 1f, 0.55f), 80f, 0.7f, false);
    }

    private void AddAntenna(MarkerSet set, Vector2 foot)
    {
        Sprite2D sprite = Put(set, MarkerPiece.Antenna, foot);
        Node2D holder = (Node2D)sprite.GetParent();
        Sprite2D blink = new() { Texture = BaseMarkerArt.Bulb(3, new Color(1f, 0.2f, 0.15f)), Position = new Vector2(0f, -49f), LightMask = 2 };
        holder.AddChild(blink);
        Tween tween = blink.CreateTween().SetLoops();
        tween.TweenProperty(blink, "modulate:a", 0.15f, 0.7);
        tween.TweenProperty(blink, "modulate:a", 1f, 0.7);
    }

    private void AddBeacon(MarkerSet set, Vector2 foot)
    {
        Sprite2D sprite = Put(set, MarkerPiece.Beacon, foot);
        Node2D holder = (Node2D)sprite.GetParent();
        AddGlow(set, holder, new Vector2(0f, -56f), 6, new Color(1f, 0.7f, 0.2f), 260f, 1.3f, false);
    }

    private void AddLantern(MarkerSet set, Vector2 foot, bool always)
    {
        Sprite2D sprite = Put(set, MarkerPiece.Lantern, foot);
        Node2D holder = (Node2D)sprite.GetParent();
        AddGlow(set, holder, new Vector2(5f, -29f), 5, new Color(1f, 0.74f, 0.35f), 170f, 1f, always);
    }

    private sealed class MarkerSet(string signature)
    {
        public string Signature { get; } = signature;

        public List<Node2D> Nodes { get; } = [];

        public List<MarkerGlow> Glows { get; } = [];
    }

    private sealed class MarkerFrame
    {
        public float CenterX { get; init; }

        public float Left { get; init; }

        public float Right { get; init; }

        public float DoorX { get; init; }

        public int DoorWidth { get; init; }

        public float RoofY { get; init; }

        public float DoorTopY { get; init; }

        public float GroundY { get; init; }

        public bool Node { get; init; }

        public bool Tunnel { get; init; }

        public bool Manor { get; init; }

        /// <summary>Gets the roof line of the building's picture, or null for the manor and route nodes.</summary>
        public RoofLine? Roof { get; init; }

        public float PictureLeft { get; init; }

        /// <summary>Returns the y something of a size stands at on the roof at an x.</summary>
        public float Feet(float x, int width, int height)
            => Roof is { } line ? RoofStand.Feet(line, (int)MathF.Floor(x - PictureLeft), width, height) : RoofY + 6f;
    }
}
