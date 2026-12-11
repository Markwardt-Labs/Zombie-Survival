namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly List<Node2D> errandNodes = [];

    private readonly HashSet<int> errandBlockZones = [];

    private string errandStamp = string.Empty;

    private string errandBlockStamp = string.Empty;

    /// <summary>Gets the request the local player's compass points at, an errand or one about a building, or zero.</summary>
    public int TrackedErrand { get; private set; }

    /// <summary>Points the compass at a request that has a place, or stops with zero. The needle is shared with the locations, so a tracked location is let go.</summary>
    public void TrackErrand(int id)
    {
        TrackedErrand = Requests.Find(id) is { } request && RequestRules.CanTrack(request) ? id : 0;
        if (TrackedErrand != 0)
        {
            Locations.Track(null);
            Hud.RefreshLocations();
        }

        profileDirty = true;
        UpdateCompass();
        Hud.RefreshJournal();
    }

    // Returns where the needle points and the name under it: the nearest spot of the tracked errand still to be done, or the door of the building asked about.
    private (Vector2 Point, string Name)? TrackedRequestMark()
    {
        if (TrackedErrand == 0 || Local == null || Requests.Find(TrackedErrand) is not { } request || !RequestRules.CanTrack(request))
        {
            return null;
        }

        if (!ErrandRules.IsErrand(request.Kind))
        {
            // A keepsake in the bag has been found, so the needle leads home with it.
            if (request.Kind == RequestKind.Recover && Local.Bag.CountOf(request.Item) > 0 && Campaign.Base >= 0 && Campaign.Base < City.Buildings.Count)
            {
                BuildingInfo home = City.Buildings[Campaign.Base];
                return (City.ZonePoint(home.Street, home.DoorX), "Keepsake to storage");
            }

            if (request.Building >= City.Buildings.Count)
            {
                return null;
            }

            BuildingInfo building = City.Buildings[request.Building];
            return (City.ZonePoint(building.Street, building.DoorX), RequestRules.BuildingCompassName(request.Kind, building.Name));
        }

        Vector2 here = City.ZonePoint(Local.Zone, Local.Position.X);
        ContractSpot? spot = ErrandRules.Nearest(request.Spots, s => City.ZonePoint(s.Zone, s.X).DistanceSquaredTo(here));
        return spot == null ? null : (City.ZonePoint(spot.Zone, spot.X), ErrandRules.CompassName(request.Kind, request.Subject));
    }

    /// <summary>Returns the words for where a request takes place: the street of an errand or the building of the others.</summary>
    public string RequestPlace(SurvivorRequest request)
    {
        if (!ErrandRules.IsErrand(request.Kind) || request.Spots.Count == 0)
        {
            return PlaceName(request.Building);
        }

        List<ContractSpot> open = request.Spots.Where(s => !s.Done).ToList();
        ContractSpot first = (open.Count > 0 ? open : request.Spots)[0];
        ZoneInfo zone = City.Zones[first.Zone];
        string ends = string.Join(" and ", (open.Count > 0 ? open : request.Spots).Where(s => s.Zone == zone.Id).Select(s => ErrandRules.Whereabouts(s.X, zone.Width)).Distinct());
        return $"{zone.Name} (toward {ends})";
    }

    // Everything else that holds a point of a street, so an errand is never set down on top of it.
    private List<Vector2> ErrandMarks(ZoneInfo zone)
    {
        List<Vector2> marks = [.. DogSpots.Where(d => d.Zone == zone.Id).Select(d => d.Position)];
        marks.AddRange(SitesIn(zone.Id).Select(s => s.Position));
        marks.AddRange(contractSites.Values.SelectMany(v => v).Where(s => s.Zone == zone.Id).Select(s => s.Point));
        marks.AddRange(Haul.Carts.Where(c => c.Zone == zone.Id).Select(c => c.Position));
        marks.AddRange(Haul.Piles.Where(p => p.Zone == zone.Id).Select(p => p.Position));
        marks.AddRange(Garden.Planters.Where(p => p.Zone == zone.Id).Select(p => p.Position));
        marks.AddRange(dailySites.GetValueOrDefault(zone.Id, []));
        marks.AddRange(OutpostWorkGround().Where(s => s.Zone == zone.Id).Select(s => s.Position));
        marks.AddRange(Requests.Works.Where(w => w.Zone == zone.Id).Select(w => w.Point));
        marks.AddRange(Requests.Active.SelectMany(r => r.Spots).Where(s => s.Zone == zone.Id).Select(s => s.Point));
        return marks;
    }

    // Errands are only asked in the streets of the districts the players have got to.
    private List<ContractSpot> ErrandSpotsNow(SeededRandom random)
    {
        IEnumerable<District> known = Players.Values.Select(p => City.Zones[p.Zone].District);
        if (Campaign.Base >= 0)
        {
            known = known.Append(City.Zones[City.Buildings[Campaign.Base].Street].District);
        }

        District reach = known.Append(District.Midtown).Max();
        return City.Zones.Where(z => z.Kind == ZoneKind.Street && z.District <= reach).SelectMany(z => ErrandSites.In(City, z, ErrandMarks(z), random)).ToList();
    }

    private Interaction? ErrandInteraction(ZoneInfo zone, Vector2 position)
    {
        if (zone.Kind != ZoneKind.Street)
        {
            return null;
        }

        foreach (SurvivorRequest request in Requests.Active.Where(r => ErrandRules.IsErrand(r.Kind)))
        {
            for (int i = 0; i < request.Spots.Count; i++)
            {
                ContractSpot spot = request.Spots[i];
                if (spot.Done || spot.Zone != zone.Id || !AtErrand(position, spot.Point))
                {
                    continue;
                }

                int index = i;
                ActionAnchor anchor = new(spot.Point, 30f);
                if (ErrandRules.Cost(request.Kind).Any(c => Local.Bag.CountOf(c.Item) < c.Count))
                {
                    return new Interaction { Prompt = $"This takes {ErrandRules.CostText(request.Kind)}", Primary = () => PlaySound("click", Local.Position, Local.Zone, 0.5f), Icon = ActionIcon.Take, Anchor = anchor, IsRefused = true };
                }

                RequestKind kind = request.Kind;
                int id = request.Id;
                CrewTool tool = kind == RequestKind.Burial ? CrewTool.Hoe : CrewTool.Hammer;
                string sound = kind is RequestKind.Notices or RequestKind.Lantern ? "hammer" : "search";
                return new Interaction { Prompt = ErrandRules.Prompt(kind, request.Subject), Primary = () => BeginHold(() => FinishErrand(id, kind, index), ErrandRules.Seconds(kind) * SearchTimeFactor, tool, sound), Icon = ActionIcon.Take, Anchor = anchor };
            }
        }

        // A grave, a notice and a lantern ask nothing more of anyone; only a filled pump does, and a drawn one shows its empty bucket.
        ErrandWork? pump = Requests.Works.FirstOrDefault(w => w.Kind == RequestKind.Pump && !w.Dry && w.Zone == zone.Id && AtErrand(position, w.Point));
        if (pump == null)
        {
            return null;
        }

        float x = pump.X;
        return new Interaction { Prompt = "E  Hold to pump water", Primary = () => BeginHold(() => SendErrandDraw(zone.Id, x), 1.8f, FieldUseLook.Drawing), Icon = ActionIcon.Take, Anchor = new ActionAnchor(pump.Point, 30f) };
    }

    private static bool AtErrand(Vector2 position, Vector2 spot)
        => Math.Abs(position.X - spot.X) <= ErrandRules.ReachX && Math.Abs(position.Y - spot.Y) <= ErrandRules.ReachY;

    private void FinishErrand(int id, RequestKind kind, int spot)
    {
        if (ErrandRules.Cost(kind).Any(c => Local.Bag.CountOf(c.Item) < c.Count))
        {
            return;
        }

        foreach ((string item, int count) in ErrandRules.Cost(kind))
        {
            Local.Bag.Remove(item, count);
        }

        BagChanged();
        Local.HandOver(ErrandRules.Cost(kind)[0].Item);
        if (IsHost)
        {
            HostErrand(Local.PeerId, id, (int)kind, spot);
        }
        else
        {
            RpcId(1, nameof(RpcErrand), id, (int)kind, spot);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcErrand(int id, int kind, int spot)
    {
        if (IsHost && built)
        {
            HostErrand(Multiplayer.GetRemoteSenderId(), id, kind, spot);
        }
    }

    private void HostErrand(int peer, int id, int kindNumber, int spotIndex)
    {
        RequestKind kind = (RequestKind)kindNumber;
        if (!ErrandRules.IsErrand(kind))
        {
            return;
        }

        SurvivorRequest? request = Requests.Find(id);
        ContractSpot? spot = request != null && request.Kind == kind && spotIndex >= 0 && spotIndex < request.Spots.Count ? request.Spots[spotIndex] : null;
        if (request == null || spot == null || spot.Done)
        {
            // Somebody else got there first, or the asker gave up: what was brought goes back.
            SendLoot(peer, ErrandRules.Cost(kind).ToList());
            return;
        }

        spot.Done = true;
        Requests.Build(new ErrandWork { Kind = kind, Zone = spot.Zone, X = spot.X, Y = spot.Y, Subject = request.Subject });
        BroadcastSound(kind == RequestKind.Burial ? "search" : "hammer", spot.Zone, spot.Point);
        if (kind is RequestKind.Burial or RequestKind.Pump)
        {
            // Digging and hammering on iron carry along the street.
            LureZombies(spot.Zone, spot.Point, 420f, spot.Point, 4f);
        }

        BroadcastRequests();
        requestCheck = 0f;
    }

    private void SendErrandDraw(int zone, float x)
    {
        PlayOwn("splash", 0.7f);
        if (IsHost)
        {
            HostErrandDraw(Local.PeerId, zone, x);
        }
        else
        {
            RpcId(1, nameof(RpcErrandDraw), zone, x);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcErrandDraw(int zone, float x)
    {
        if (IsHost && built)
        {
            HostErrandDraw(Multiplayer.GetRemoteSenderId(), zone, x);
        }
    }

    private void HostErrandDraw(int peer, int zone, float x)
    {
        ErrandWork? pump = Requests.Works.FirstOrDefault(w => w.Kind == RequestKind.Pump && w.Zone == zone && Math.Abs(w.X - x) < 1f && !w.Dry);
        if (pump == null)
        {
            return;
        }

        pump.Dry = true;
        pump.ReadyAt = PlayedSeconds + ErrandRules.PumpRefill;
        SendLoot(peer, [ErrandRules.PumpWater]);
        BroadcastRequests();
    }

    /// <summary>Fills the drawn pumps whose day is over (host only). Returns whether any changed.</summary>
    private bool HostRefillPumps()
    {
        bool changed = false;
        foreach (ErrandWork pump in Requests.Works.Where(w => w.Dry && PlayedSeconds >= w.ReadyAt))
        {
            pump.Dry = false;
            changed = true;
        }

        return changed;
    }

    // Posts and pumps are solid in every street, wherever anyone looks, since the host walks the dead through all of them.
    private void SyncErrandBlocks()
    {
        string stamp = string.Join(",", Requests.Works.Where(w => w.Kind is RequestKind.Lantern or RequestKind.Pump or RequestKind.Notices).Select(w => $"{w.Zone}:{w.X}"));
        if (stamp == errandBlockStamp)
        {
            return;
        }

        errandBlockStamp = stamp;
        foreach (int zone in errandBlockZones)
        {
            SetWorldBlocks($"errand:{zone}", zone, []);
        }

        errandBlockZones.Clear();
        foreach (IGrouping<int, ErrandWork> street in Requests.Works.Where(w => w.Kind is RequestKind.Lantern or RequestKind.Pump or RequestKind.Notices).GroupBy(w => w.Zone))
        {
            if (street.Key >= 0 && street.Key < City.Zones.Count)
            {
                errandBlockZones.Add(street.Key);
                SetWorldBlocks($"errand:{street.Key}", street.Key, street.Select(w => new Rect2(w.X - 4f, w.Y - 3f, 8f, 5f)).ToList());
            }
        }
    }

    private void SyncErrandNodes()
    {
        SyncErrandBlocks();
        ZoneInfo zone = City.Zones[Local.Zone];
        List<(RequestKind Kind, bool Done, string Subject, bool Dry, Vector2 Point)> wanted = [];
        if (zone.Kind == ZoneKind.Street)
        {
            wanted.AddRange(Requests.Works.Where(w => w.Zone == zone.Id).Select(w => (w.Kind, true, w.Subject, w.Dry, w.Point)));
            foreach (SurvivorRequest request in Requests.Active.Where(r => ErrandRules.IsErrand(r.Kind)))
            {
                wanted.AddRange(request.Spots.Where(s => s.Zone == zone.Id && !s.Done).Select(s => (request.Kind, false, request.Subject, false, s.Point)));
            }
        }

        string stamp = wanted.Count == 0 ? string.Empty : $"{zone.Id}|{string.Join(",", wanted.Select(w => $"{(int)w.Kind}:{w.Done}:{w.Dry}:{w.Point.X}"))}";
        if (stamp == errandStamp && errandNodes.All(IsInstanceValid))
        {
            return;
        }

        errandStamp = stamp;
        foreach (Node2D node in errandNodes.Where(IsInstanceValid))
        {
            node.GetParent()?.RemoveChild(node);
            node.QueueFree();
        }

        errandNodes.Clear();
        foreach ((RequestKind kind, bool done, string subject, bool dry, Vector2 point) in wanted)
        {
            Node2D holder = new() { Position = point, Name = $"Errand{kind}{(done ? "Done" : "Open")}{(int)point.X}" };
            Texture2D texture = ErrandArt.Texture(kind, done, subject, dry);
            holder.AddChild(new Sprite2D { Texture = ArtLibrary.Shadow(texture.GetWidth() + 6), Position = new Vector2(0, -2), ZIndex = -1, Modulate = new Color(1, 1, 1, 0.7f) });
            holder.AddChild(new Sprite2D { Texture = texture, Centered = false, Position = new Vector2(-(texture.GetWidth() / 2), -texture.GetHeight()), TextureFilter = CanvasItem.TextureFilterEnum.Nearest });
            if (done && kind == RequestKind.Lantern)
            {
                holder.AddChild(new PointLight2D { Texture = LightTextures.Radial, TextureScale = 110f / 64f, Color = new Color(1f, 0.74f, 0.36f), Energy = 1f, Position = ErrandArt.LanternGlow });
            }
            else if (done && kind == RequestKind.Burial)
            {
                holder.AddChild(new PointLight2D { Texture = LightTextures.Radial, TextureScale = 26f / 64f, Color = new Color(1f, 0.74f, 0.36f), Energy = 0.6f, Position = new Vector2(11f, -12f) });
            }

            EntityParent(zone.Id).AddChild(holder);
            errandNodes.Add(holder);
        }
    }
}
