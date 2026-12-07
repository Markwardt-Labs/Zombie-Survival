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
        foreach (int id in wanted)
        {
            if (!InThisZone(id))
            {
                continue;
            }

            bool isBase = id == campaign.Base;
            bool lost = campaign.Lost.Contains(id);
            bool manned = campaign.IsManned(id);
            List<MarkerPiece> pieces = lost ? BaseMarkerPlan.ForLost() : isBase ? BaseMarkerPlan.ForBase(campaign.Projects) : BaseMarkerPlan.ForOutpost(CampaignState.IsRouteNode(id));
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
        float top = CityMap.BaseY - facade.Texture.GetHeight();
        float doorTop = CityMap.BaseY - facade.Texture.GetHeight() + facade.DoorOpening.Position.Y;
        return new MarkerFrame { CenterX = building.CenterX, Left = building.CenterX - (building.WallWidth / 2f), Right = building.CenterX + (building.WallWidth / 2f), DoorX = building.DoorX, DoorWidth = building.DoorWidth, RoofY = top, DoorTopY = doorTop, GroundY = CityMap.BaseY };
    }

    private void AddPiece(MarkerPiece piece, MarkerFrame f, bool manned, MarkerSet set)
    {
        float width = f.Right - f.Left;
        float sideGap = (f.DoorWidth / 2f) + 6f;
        switch (piece)
        {
            case MarkerPiece.Banner when f.Manor:
                Put(set, piece, new Vector2(f.DoorX - 74f, f.GroundY + 8f));
                Put(set, piece, new Vector2(f.DoorX + 74f, f.GroundY + 8f), true);
                break;
            case MarkerPiece.Banner:
                Put(set, piece, new Vector2(f.Left + 14f, Math.Max(f.RoofY + 44f, f.DoorTopY - 10f)));
                break;
            case MarkerPiece.Sandbags:
                Put(set, piece, new Vector2(f.DoorX - sideGap - 24f, f.GroundY + 26f));
                Put(set, piece, new Vector2(f.DoorX + sideGap + 24f, f.GroundY + 26f), true);
                break;
            case MarkerPiece.Palisade when !f.Manor:
                for (float x = f.Left + 24f; x < f.Right - 10f; x += 48f)
                {
                    if (Math.Abs(x - f.DoorX) > sideGap + 28f)
                    {
                        Put(set, piece, new Vector2(x, f.GroundY + 36f));
                    }
                }

                break;
            case MarkerPiece.Fence when !f.Manor:
                for (float x = f.Left + 24f; x < f.Right - 10f; x += 48f)
                {
                    if (Math.Abs(x - f.DoorX) > sideGap + 28f)
                    {
                        Put(set, piece, new Vector2(x, f.GroundY + 41f));
                    }
                }

                break;
            case MarkerPiece.Planters:
                Put(set, piece, new Vector2(f.DoorX - sideGap - 40f, f.GroundY + 46f));
                break;
            case MarkerPiece.Lamp:
                AddLamp(set, new Vector2(f.DoorX + sideGap + 56f, f.GroundY + 28f));
                break;
            case MarkerPiece.CrossSign:
                Put(set, piece, new Vector2(f.DoorX - sideGap - 14f, f.GroundY + 22f));
                break;
            case MarkerPiece.Turret when !f.Manor:
                Put(set, piece, new Vector2(f.CenterX - (width * 0.26f), f.RoofY + 6f));
                break;
            case MarkerPiece.WatchPost when !f.Manor:
                Put(set, piece, new Vector2(f.Right - 20f, f.RoofY + 7f));
                break;
            case MarkerPiece.Antenna when !f.Manor:
                AddAntenna(set, new Vector2(f.CenterX + (width * 0.28f), f.RoofY + 6f));
                break;
            case MarkerPiece.Beacon when !f.Manor:
                AddBeacon(set, new Vector2(f.CenterX, f.RoofY + 6f));
                break;
            case MarkerPiece.Siren when !f.Manor:
                Put(set, piece, new Vector2(f.CenterX + 22f, f.RoofY + 6f));
                break;
            case MarkerPiece.Flag when f.Node:
                Put(set, piece, new Vector2(f.CenterX + 16f, f.GroundY + 2f), false, manned);
                break;
            case MarkerPiece.Flag:
                Put(set, piece, new Vector2(f.DoorX + sideGap + 8f, f.GroundY + 24f), false, manned);
                break;
            case MarkerPiece.Lantern:
                AddLantern(set, new Vector2(f.CenterX - 8f, f.GroundY + 2f), f.Tunnel);
                break;
            case MarkerPiece.LostCross when f.Node:
                Put(set, piece, new Vector2(f.CenterX, f.GroundY - 20f));
                break;
            case MarkerPiece.LostCross:
                Put(set, piece, new Vector2(f.DoorX, f.DoorTopY - 4f));
                break;
        }
    }

    private Sprite2D Put(MarkerSet set, MarkerPiece piece, Vector2 foot, bool flip = false, bool manned = true)
    {
        Texture2D texture = BaseMarkerArt.Get(piece, manned);
        // Things that hang on a facade sort in front of it, since the facade and its street share one sorting pass.
        float sortY = piece is MarkerPiece.Banner or MarkerPiece.LostCross && foot.Y < CityMap.BaseY + 1 && Zone.Kind == ZoneKind.Street ? CityMap.BaseY + 1 : foot.Y;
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
    }
}
