namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly List<Campfire> campfires = [];

    private readonly Dictionary<int, CampfireActor> campfireActors = [];

    private int nextCampfireId = 1;

    private float campfireHealTimer;

    private bool campfiresDirty;

    private int campfireZone = -1;

    private bool sitting;

    /// <summary>Gets the campfires burning now in every street.</summary>
    public IReadOnlyList<Campfire> Campfires => campfires;

    /// <summary>Gets whether the local player sits by a campfire.</summary>
    public bool IsSitting => sitting;

    /// <summary>Returns the direction a wandering zombie in a zone should walk after the glare of the campfires has turned it aside.</summary>
    public Vector2 CampfireDeflect(int zone, Vector2 position, Vector2 direction)
        => campfires.Count == 0 ? direction : CampfireRules.Deflect(position, direction, campfires.Where(f => f.Zone == zone).Select(f => f.Position));

    /// <summary>Spawns a walker that wanders about, not hunting anybody, for automated runs.</summary>
    public ZombieActor DebugWanderer(int zone, Vector2 position)
        => SpawnZombie(ZombieKind.Walker, zone, position);

    /// <summary>Sits the local player down by the nearest campfire, for automated runs.</summary>
    public void DebugSit()
        => SitDown();

    // Uses a bag item that is not food, medicine, a weapon or a tool: for now only the campfire kit does something.
    private bool TryUseTradeItem(ItemDef def, int slot)
    {
        if (def.Id != ItemCatalogTrade.CampfireKit)
        {
            return false;
        }

        PlaceCampfire(slot);
        return true;
    }

    private void PlaceCampfire(int slot)
    {
        ZoneInfo zone = City.Zones[Local.Zone];
        HashSet<int> hidden = City.HiddenProps(zone);
        List<(Vector2 Foot, float Width, float Height)> standing = zone.StreetProps.Where((p, i) => !hidden.Contains(i) && !StreetPropCatalog.IsDecal(p.Id)).Select(p => (p.Position, (float)StreetPropCatalog.Get(p.Id).Width, (float)StreetPropCatalog.Get(p.Id).Height)).ToList();
        IReadOnlyList<ForageSite> sites = SitesIn(zone.Id);
        standing.AddRange(sites.Where(s => s.Kind is ForageKind.Plant or ForageKind.Barrel).Select(s => (s.Position, s.HalfWidth * 2f, 24f)));
        Vector2 point = CampfireRules.PlaceSpot(Local.Position, Local.FacingRight, p => zone.CanStand(p) && !sites.Any(s => ForageRules.InWater(s, p)), standing);

        string? blocker = CampfireRules.PlaceBlocker(zone.Kind, lighting.Cycle.Hour, point, campfires.Where(f => f.Zone == zone.Id).Select(f => f.Position), campfires.Count);
        if (blocker != null)
        {
            return;
        }

        Local.Bag.TakeOne(slot);
        BagChanged();
        Local.StartWork(CrewTool.Coil, FieldUseLook.SetSeconds);
        Hud.CloseOpenPanel();
        if (IsHost)
        {
            HostPlaceCampfire(Local.PeerId, zone.Id, point);
        }
        else
        {
            RpcId(1, nameof(RpcPlaceCampfire), zone.Id, point);
        }
    }

    // The kit has already left the placer's bag: light the fire, or give the kit back with the reason.
    private void HostPlaceCampfire(int peer, int zoneId, Vector2 point)
    {
        bool allowed;
        if (zoneId < 0 || zoneId >= City.Zones.Count || !Players.TryGetValue(peer, out PlayerActor? player) || player.Dead || player.Zone != zoneId || player.Position.DistanceTo(point) > 120f || !City.Zones[zoneId].CanStand(point))
        {
            allowed = false;
        }
        else
        {
            allowed = CampfireRules.PlaceBlocker(City.Zones[zoneId].Kind, lighting.Cycle.Hour, point, campfires.Where(f => f.Zone == zoneId).Select(f => f.Position), campfires.Count) == null;
        }

        if (allowed)
        {
            HostAddCampfire(zoneId, point);
            return;
        }

        SendGrant(peer, ItemCatalogTrade.CampfireKit, 1);
    }

    private void HostAddCampfire(int zoneId, Vector2 point)
    {
        campfires.Add(new Campfire { Id = nextCampfireId++, Zone = zoneId, X = point.X, Y = point.Y, Left = CampfireRules.BurnSeconds });
        BroadcastCampfires();
        BroadcastSound("flare", zoneId, point);
    }

    private void HostCampfireTick(float dt)
    {
        if (campfires.Count == 0)
        {
            return;
        }

        foreach (Campfire fire in campfires)
        {
            fire.Left -= dt * (1f / WeatherRules.FireFactor(eventKind));
            Cook(fire, dt);
        }

        HostCookingTick(dt);
        if (campfires.RemoveAll(f => f.Left <= 0f) > 0)
        {
            BroadcastCampfires();
        }

        campfireHealTimer += dt;
        if (campfireHealTimer < CampfireRules.HealInterval)
        {
            return;
        }

        campfireHealTimer = 0f;
        foreach (PlayerActor player in Players.Values.Where(p => !p.Dead && p.Health < MaxHealthNow && campfires.Any(f => f.Zone == p.Zone && CampfireRules.Heals(p.Position, f.Position))).ToList())
        {
            SendGrantHeal(player.PeerId, 1f);
        }
    }

    private void BroadcastCampfires()
    {
        OnCampfiresChanged();
        if (HasPeers)
        {
            Rpc(nameof(RpcCampfires), Campfire.ToJson(campfires));
        }
    }

    private void OnCampfiresChanged()
        => campfiresDirty = true;

    // Keeps a picture of every campfire in the local street, and the local player's seat by one.
    private void UpdateCampfires(float dt)
    {
        // The host owns the burn time; the others count it down alike between its lists so their fires sink with it.
        if (!IsHost)
        {
            foreach (Campfire fire in campfires)
            {
                fire.Left = Math.Max(0f, fire.Left - (dt / WeatherRules.FireFactor(eventKind)));
                Cook(fire, dt);
            }
        }

        if (campfiresDirty || campfireZone != Local.Zone)
        {
            campfiresDirty = false;
            campfireZone = Local.Zone;
            foreach (int id in campfireActors.Keys.Where(id => campfires.All(f => f.Id != id || f.Zone != campfireZone)).ToList())
            {
                CampfireActor gone = campfireActors[id];
                campfireActors.Remove(id);
                gone.GetParent()?.RemoveChild(gone);
                gone.QueueFree();
            }

            foreach (Campfire fire in campfires.Where(f => f.Zone == campfireZone))
            {
                if (campfireActors.TryGetValue(fire.Id, out CampfireActor? standing))
                {
                    standing.Campfire = fire;
                    continue;
                }

                CampfireActor actor = new(this, fire);
                campfireActors[fire.Id] = actor;
                EntityParent(fire.Zone).AddChild(actor);
            }
        }

        if (sitting)
        {
            UpdateSitting(dt);
        }
    }

    private void SitDown()
    {
        sitting = true;
        Local.Busy = true;
        Local.SetSitting(true);
        if (campfires.Where(f => f.Zone == Local.Zone).MinBy(f => Local.Position.DistanceTo(f.Position)) is { } fire)
        {
            Local.FaceRight(fire.Position.X >= Local.Position.X);
        }
    }

    private void StandUp()
    {
        sitting = false;
        Local.Busy = false;
        Local.SetSitting(false);
    }

    // Sitting by the fire recovers stamina fast and adds a little healing to the fire's own. Moving, a panel, dying or the fire going out ends it.
    private void UpdateSitting(float dt)
    {
        bool fireNear = campfires.Any(f => f.Zone == Local.Zone && Local.Position.DistanceTo(f.Position) <= CampfireRules.SitRadius + 24f);
        if (Local.Dead || Hud.AnyPanelOpen || !fireNear || Input.GetVector(GameInput.Left, GameInput.Right, GameInput.Up, GameInput.Down).LengthSquared() > 0.04f)
        {
            StandUp();
            return;
        }

        Local.Stamina = Math.Min(PlayerActor.MaxStamina, Local.Stamina + (35f * dt));
        Local.Heal(0.5f * dt);
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcPlaceCampfire(int zone, Vector2 point)
    {
        if (IsHost && built)
        {
            HostPlaceCampfire(Multiplayer.GetRemoteSenderId(), zone, point);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcCampfires(string json)
    {
        if (built && !IsHost)
        {
            campfires.Clear();
            campfires.AddRange(Campfire.FromJson(json));
            OnCampfiresChanged();
        }
    }
}
