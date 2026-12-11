namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private float stateTimer;

    private float connectTimer;

    private bool connected;

    /// <summary>Gets whether other machines are connected.</summary>
    public bool HasPeers => Multiplayer.MultiplayerPeer is ENetMultiplayerPeer && Multiplayer.GetPeers().Length > 0;

    private void SetupNetwork()
    {
        Multiplayer.PeerDisconnected += OnPeerDisconnected;
        Multiplayer.ConnectedToServer += OnConnectedToServer;
        Multiplayer.ConnectionFailed += OnConnectionFailed;
        Multiplayer.ServerDisconnected += OnServerDisconnected;
        if (IsHost && session.OpenToNetwork)
        {
            AllowJoining(session.Port);
        }
        else if (!IsHost)
        {
            ENetMultiplayerPeer peer = new();
            Error error = peer.CreateClient(session.Address, session.Port);
            if (error != Error.Ok)
            {
                LeaveToMenu("Could not connect");
                return;
            }

            Multiplayer.MultiplayerPeer = peer;
            connectTimer = 12f;
        }
    }

    private void OnConnectedToServer()
    {
        connected = true;
        RpcId(1, nameof(RpcWantSeed));
    }

    /// <summary>A client asks the host for the world seed first, so it can generate the city in the background while it waits, and joins once the city is ready.</summary>
    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcWantSeed()
    {
        if (IsHost)
        {
            RpcId(Multiplayer.GetRemoteSenderId(), nameof(RpcSeed), Seed);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcSeed(int seed)
    {
        if (!IsHost && !built && load.Stage == LoadStage.Idle)
        {
            Seed = seed;
            BeginCityLoad(seed);
        }
    }

    private void OnConnectionFailed()
        => LeaveToMenu("Could not connect to the host");

    private void OnServerDisconnected()
        => LeaveToMenu("The host closed the game");

    private void OnPeerDisconnected(long id)
    {
        int peer = (int)id;
        if (IsHost && Players.TryGetValue(peer, out PlayerActor? player))
        {
            (int zone, Vector2 spot) = SavedSpot(player);
            InventoryData bag = HostSettleOwed(player);
            savedPlayers[player.DisplayName] = PlayerSave.Departed(savedPlayers.GetValueOrDefault(player.DisplayName), bag, SavedSkills(player), SavedNotes(player), player.Health, zone, spot, SavedRespawn(player), SavedHeard(player), BedrollRules.ToSave(traps.BedrollOf(peer)), SavedLocations(player), SavedLook(player), SavedFuel(player), SavedBedrollWait(player));
            Rpc(nameof(RpcPlayerLeft), peer);
            HostDropCart(player);
        }

        remoteBags.Remove(peer);
        DropAngler(peer);
        RemovePlayer(peer);
    }

    /// <summary>Returns to the main menu, optionally showing why.</summary>
    public void LeaveToMenu(string? message = null)
    {
        if (IsHost && built)
        {
            SaveGame();
        }

        GoOffline(Multiplayer);
        Boot? boot = GetParent() as Boot;
        boot?.ShowMenu(message);
        QueueFree();
    }

    /// <summary>Closes a hosted game or a connection and goes offline. Replacing the peer alone keeps the port taken and leaves the others waiting for a timeout.</summary>
    public static void GoOffline(MultiplayerApi multiplayer)
    {
        if (multiplayer.MultiplayerPeer is ENetMultiplayerPeer open)
        {
            open.Close();
        }

        multiplayer.MultiplayerPeer = new OfflineMultiplayerPeer();
    }

    private void TickNetwork(float dt)
    {
        if (!IsHost && !connected && !built)
        {
            connectTimer -= dt;
            if (connectTimer <= 0f)
            {
                LeaveToMenu("Could not connect to the host");
            }

            return;
        }

        if (!built)
        {
            return;
        }

        stateTimer -= dt;
        if (stateTimer > 0f)
        {
            return;
        }

        stateTimer = 0.05f;
        if (IsHost)
        {
            if (HasPeers)
            {
                Rpc(nameof(RpcPlayers), EncodePlayers());
            }
        }
        else
        {
            RpcId(1, nameof(RpcState), Local.Zone, Local.Position, Local.FacingRight, (int)Local.WireClip | (Local.IsHiding ? 0x100 : 0) | (Local.Crouched ? 0x200 : 0) | ((int)Local.Weapon << 10) | (ModLook.ToWire(Local.WeaponCode) << 15), Local.Health, Local.WorkWire, unchecked((int)Local.WireTells), unchecked((int)(uint)Local.Kit), (int)LocalViewWidth, (int)Local.WireNeeds);
        }
    }

    // What has just left or entered the bag must reach the host before the word of what was done with it, or a save in between would keep both or neither.
    private void SendInventoryNow()
    {
        if (!IsHost)
        {
            inventoryDirty = false;
            SendInventory();
        }
    }

    private void SendInventory()
    {
        string json = JsonSerializer.Serialize(Local.Bag.ToData());
        RpcId(1, nameof(RpcInventory), json);
    }

    private readonly Dictionary<int, InventoryData> remoteBags = [];

    private byte[] EncodePlayers()
    {
        using MemoryStream stream = new();
        using BinaryWriter writer = new(stream);
        writer.Write((byte)Players.Count);
        foreach (PlayerActor player in Players.Values)
        {
            new PlayerWire(player.PeerId, player.Zone, player.Position, player.FacingRight, player.Dead ? AnimClip.Die : player.WireClip, (player.IsHiding ? 1 : 0) | (player.Crouched ? 2 : 0) | (poisoned.ContainsKey(player.PeerId) ? 4 : 0), player.Weapon, ModLook.ToWire(player.WeaponCode), player.Health, player.WorkWire, player.WireTells, (uint)player.Kit, (ushort)(player.IsLocal ? LocalViewWidth : player.ViewWidth), player.WireNeeds).Write(writer);
        }

        return stream.ToArray();
    }

    private void DecodePlayers(byte[] data)
    {
        using MemoryStream stream = new(data);
        using BinaryReader reader = new(stream);
        int count = reader.ReadByte();
        for (int i = 0; i < count; i++)
        {
            PlayerWire wire = PlayerWire.Read(reader);
            if (wire.Peer == Local.PeerId || wire.Zone < 0 || wire.Zone >= City.Zones.Count)
            {
                continue;
            }

            if (Players.TryGetValue(wire.Peer, out PlayerActor? player))
            {
                player.ApplyState(wire.Zone, wire.Position, wire.FacingRight, wire.Clip, wire.Health, (wire.Flags & 1) != 0, (wire.Flags & 2) != 0, wire.Weapon, ModLook.FromWire(wire.WeaponWire), wire.Work, wire.Tells, wire.Kit, wire.Needs);
                if (!player.IsLocal)
                {
                    player.ViewWidth = CameraRules.WidthShown(wire.View);
                }

                if ((wire.Flags & 4) != 0)
                {
                    player.SetConditionTells(player.ConditionTells | FigureTell.Poisoned);
                }
            }
        }
    }

    private void BroadcastDoor(int doorId)
    {
        if (HasPeers)
        {
            DoorState door = Door(doorId);
            Rpc(nameof(RpcDoor), doorId, door.Health, door.Barricade, door.Open, door.BraceProp, door.BraceSide, door.WreckedProp);
        }
    }

    private void BroadcastManor()
    {
        Hud.RefreshManor();
        RefreshManorVisuals();
        if (HasPeers)
        {
            Rpc(nameof(RpcManor), Manor.Serialize());
        }
    }

    private void BroadcastSearched(int zoneId, int containerId)
    {
        MarkSearched(zoneId, containerId);
        if (HasPeers)
        {
            Rpc(nameof(RpcSearched), zoneId, containerId);
        }
    }

    private void BroadcastPhase()
    {
        if (HasPeers)
        {
            Rpc(nameof(RpcPhase), (int)Phase);
        }
    }

    private void BroadcastScream(HordeSpec spec)
    {
        hordeAnnounced = true;
        OnScream((int)spec.Kind, spec.Large);
        if (HasPeers)
        {
            Rpc(nameof(RpcScream), (int)spec.Kind, spec.Large);
        }
    }

    // Only a horde that was warned of is said to be gone: with the beacon won the director still turns its phases, but no horde comes.
    private void BroadcastHordeGone()
    {
        if (!hordeAnnounced)
        {
            return;
        }

        hordeAnnounced = false;
        Hud.AnnounceHorde(false);
        if (HasPeers)
        {
            Rpc(nameof(RpcHordeGone));
        }
    }

    // The warning before a horde is a corner note, sound and a shake: a roar, by the kind of horde a rising howl, a deep groan or a pack's moan, and a low rumble from far off when it is large.
    private void OnScream(int kind, bool large)
    {
        foreach (string sound in HordeSpec.WarningSounds(Enum.IsDefined((HordeKind)kind) ? (HordeKind)kind : HordeKind.Mixed, large))
        {
            PlaySound(sound, Local.Position, Local.Zone, sound == "rumble" ? 0.8f : 1f, true);
        }

        Shake(3f, 1.4f);
        Hud.AnnounceHorde(true);
    }

    private void BroadcastFx(int zone, Vector2 position, FxKind kind)
    {
        SpawnFxLocal(zone, position, kind);
        if (HasPeers)
        {
            Rpc(nameof(RpcFx), zone, position, (int)kind);
        }
    }

    private void BroadcastSound(string name, int zone, Vector2 position)
    {
        PlaySound(name, position, zone);
        ShowFarGunfire(name, zone, position);
        if (HasPeers)
        {
            Rpc(nameof(RpcSound), name, zone, position);
        }
    }

    // A sound a player's own machine already played for them (their blow landing, their cry when hurt): every other peer hears it, the player does not hear it twice.
    private void ShareSound(string name, int zone, Vector2 position, int exceptPeer)
    {
        if (exceptPeer != Local.PeerId)
        {
            PlaySound(name, position, zone);
        }

        if (!IsHost || !HasPeers)
        {
            return;
        }

        foreach (int peer in Players.Keys)
        {
            if (peer != Local.PeerId && peer != exceptPeer)
            {
                RpcId(peer, nameof(RpcSound), name, zone, position);
            }
        }
    }

    private void SendZombieSnapshot()
        => Rpc(nameof(RpcZombies), EncodeZombies());

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcJoin(string name, string look)
    {
        if (!IsHost)
        {
            return;
        }

        int peer = Multiplayer.GetRemoteSenderId();
        if (!built)
        {
            pendingJoins.Add((peer, name, look));
            return;
        }

        HostJoin(peer, name, look);
    }

    private void HostJoin(int peer, string name, string look)
    {
        name = PlayerNames.Unique(name, Players.Values.Where(p => p.PeerId != peer).Select(p => p.DisplayName));
        PlayerSave? saved = savedPlayers.GetValueOrDefault(name);
        // A name this game already knows keeps the character it had here.
        string shown = saved?.Look ?? look;
        PlayerActor player = CreateRemotePlayer(peer, name, SurvivorLook.Decode(shown));
        // Until their machine says otherwise the gauge reads what was kept, not a full tank that a save in between would store.
        player.SetFuel(FuelGauge.Stage(saved?.Fuel ?? 0f), false);
        HostProfileJoined(peer, saved);
        HostClaimTraps(peer, name);
        RestoreBedroll(peer, saved);
        remoteBags[peer] = saved?.Inventory ?? new InventoryData();
        List<string[]> roster = Players.Values.Select(p => new[] { p.PeerId.ToString(System.Globalization.CultureInfo.InvariantCulture), p.DisplayName, p.Look.Encode(), p.FlashlightOn ? "1" : "0" }).ToList();
        WelcomeData welcome = new()
        {
            Seed = Seed,
            Name = name,
            Manor = Manor.Serialize(),
            Searched = searchedSet.ToList(),
            WaterDrawn = waterDrawn.ToDictionary(),
            TippedCans = tippedCans.ToList(),
            Doors = doors.ToDictionary(d => d.Key, d => d.Value.ToSave()),
            Roster = roster,
            Player = saved,
            Phase = (int)Phase,
            HordeComing = hordeAnnounced,
            Hour = lighting.Cycle.Hour,
            Cleared = clearedBuildings.ToList(),
            ClearedRubble = clearedRubble.Order().ToList(),
            Campaign = Campaign.ToData(),
            Survivors = Survivors.ToData(),
            Hostiles = HostileCamps.ToData(),
            Elites = Elites.ToData(),
            Events = EventsToData(),
            Sites = EventSitesToSync(),
            Scenes = ScenesToSync(),
            Requests = Requests.ToData(),
            Contracts = Contracts.ToData(),
            Dialogue = Dialogue.ToData(),
            Difficulty = (int)Difficulty.Level,
            Progress = ProgressToSync(),
            Dressing = DressingToData(),
            Ground = GroundToData(),
        };
        RpcId(peer, nameof(RpcWelcome), welcome.ToJson());
        SendTradeState(peer);
        HostSendNatureState(peer);
        HostSendGadgetState(peer);
        HostSendStoryState(peer);
        HostSendStatus(peer);
        HostSendRestMarks(peer);
        HostSendLasting(peer);
        foreach (int other in Multiplayer.GetPeers())
        {
            if (other != peer)
            {
                RpcId(other, nameof(RpcPlayerJoined), peer, name, shown);
            }
        }
    }

    // What lies about for a while and was only told of as it happened: fires, smoke and gas on the ground, the litter of field dressings and the lures on fishing lines.
    private void HostSendLasting(int peer)
    {
        foreach (GroundPatch patch in patches)
        {
            RpcId(peer, nameof(RpcPatch), patch.Zone, patch.Position, patch.Kind, patch.Seconds, patch.Left);
        }

        foreach (HazardPatch hazard in hazards.Where(h => IsInstanceValid(h) && h.Active))
        {
            RpcId(peer, nameof(RpcHazard), (int)hazard.Kind, hazard.Zone, hazard.Position, hazard.Seed, hazard.Age);
        }

        foreach ((int zone, Vector2 position, double born) in skyFlares)
        {
            RpcId(peer, nameof(RpcSignalFlare), zone, position, (float)(playTime - born));
        }

        foreach ((int patient, int zone, Vector2 position, double until) in dressings)
        {
            RpcId(peer, nameof(RpcDressing), patient, zone, position, (float)(until - playTime));
        }

        foreach (int fisher in luredPeers)
        {
            RpcId(peer, nameof(RpcForageLure), fisher, true);
        }

        RpcId(peer, nameof(RpcSpills), JsonSerializer.Serialize(spills.ToData()));
        RpcId(peer, nameof(RpcStreetHazards), JsonSerializer.Serialize(StreetHazards.ToSync()));
        RpcId(peer, nameof(RpcIndoorHazards), JsonSerializer.Serialize(IndoorHazards.ToSync()));
        HostSendFerals(peer);
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcWelcome(string json)
    {
        WelcomeData? welcome = WelcomeData.FromJson(json);
        if (welcome == null || built)
        {
            return;
        }

        Seed = welcome.Seed;
        Difficulty = DifficultyRules.For(welcome.Difficulty);
        StartupTrace.Mark("client welcome received");
        BuildWorld(welcome.Seed, null);
        Manor.Apply(welcome.Manor);
        Campaign.Load(welcome.Campaign, City.Buildings.Count);
        Survivors.Load(welcome.Survivors);
        HostileCamps.Load(welcome.Hostiles);
        Elites.Load(welcome.Elites);
        LoadEvents(welcome.Events);
        LoadEventSites(welcome.Sites);
        LoadScenes(welcome.Scenes);
        Requests.Load(welcome.Requests);
        Contracts.Load(welcome.Contracts);
        Dialogue.Load(welcome.Dialogue);
        LoadProgressSync(welcome.Progress);
        LoadDressing(welcome.Dressing);
        LoadWater(welcome.WaterDrawn);
        LoadTippedCans(welcome.TippedCans);
        foreach (string key in welcome.Searched)
        {
            searchedSet.Add(key);
        }

        foreach (KeyValuePair<int, DoorSave> door in welcome.Doors)
        {
            if (City.HasDoor(door.Key))
            {
                Door(door.Key).Load(door.Value);
                SyncBrace(door.Key);
            }
        }

        foreach (int id in welcome.Cleared)
        {
            clearedBuildings.Add(id);
        }

        LoadClearedRubble(welcome.ClearedRubble);

        Phase = (DirectorPhase)welcome.Phase;
        lighting.Cycle.Set(welcome.Hour);
        if (welcome.Name.Length > 0)
        {
            hostGivenName = welcome.Name;
        }

        if (welcome.Player != null)
        {
            savedPlayers[LocalName] = welcome.Player;
            bedrollLeft = welcome.Player.BedrollWait;
        }

        StowRoomScenes();
        AddLocalPlayer();
        LoadGround(welcome.Ground);
        foreach (string[] entry in welcome.Roster)
        {
            int peer = int.Parse(entry[0], System.Globalization.CultureInfo.InvariantCulture);
            if (peer != Local.PeerId)
            {
                CreateRemotePlayer(peer, entry[1], SurvivorLook.Decode(entry[2])).SetFlashlight(entry.Length > 3 && entry[3] == "1");
            }
        }

        RefreshManorVisuals();
        if (welcome.HordeComing)
        {
            Hud.AnnounceHorde(true);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcLook(string look)
    {
        if (IsHost && built)
        {
            HostLookChanged(Multiplayer.GetRemoteSenderId(), SurvivorLook.Decode(look));
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcLookChanged(int peer, string look)
    {
        if (built && Players.TryGetValue(peer, out PlayerActor? player) && player != Local)
        {
            player.SetLook(SurvivorLook.Decode(look));
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcFlashlight(bool on)
    {
        if (IsHost && built)
        {
            HostFlashlightChanged(Multiplayer.GetRemoteSenderId(), on);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcFlashlightChanged(int peer, bool on)
    {
        if (built && Players.TryGetValue(peer, out PlayerActor? player) && player != Local)
        {
            player.SetFlashlight(on);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcPlayerJoined(int peer, string name, string look)
    {
        if (built)
        {
            CreateRemotePlayer(peer, name, SurvivorLook.Decode(look));
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcPlayerLeft(int peer)
    {
        if (!IsHost)
        {
            RemovePlayer(peer);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.UnreliableOrdered, TransferChannel = 1)]
    private void RpcState(int zone, Vector2 position, bool faceRight, int clip, float health, int work, int tells, int kit, int view, int needs)
    {
        if (!IsHost || !built)
        {
            return;
        }

        int peer = Multiplayer.GetRemoteSenderId();
        if (Players.TryGetValue(peer, out PlayerActor? player) && zone >= 0 && zone < City.Zones.Count)
        {
            player.ApplyState(zone, position, faceRight, (AnimClip)(clip & 0xFF), health, (clip & 0x100) != 0, (clip & 0x200) != 0, (WeaponStyle)((clip >> 10) & 0x1F), ModLook.FromWire(clip >> 15), work, unchecked((uint)tells), unchecked((uint)kit), unchecked((byte)needs));
            player.ViewWidth = CameraRules.WidthShown(view);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.UnreliableOrdered, TransferChannel = 1)]
    private void RpcPlayers(byte[] data)
    {
        if (built)
        {
            DecodePlayers(data);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.UnreliableOrdered, TransferChannel = 2)]
    private void RpcZombies(byte[] data)
    {
        if (built && !IsHost)
        {
            DecodeZombies(data);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcAttack(int zone, Vector2 position, bool right, string item)
    {
        if (IsHost && built)
        {
            HostResolveAttack(Multiplayer.GetRemoteSenderId(), zone, position, right, item);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcHurt(float damage, float directionX)
        => ApplyLocalHurt(damage, directionX);

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcReveal()
    {
        if (built)
        {
            LeaveShelter();
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcShove(int zone, Vector2 position)
    {
        if (built && !IsHost && Local != null && Local.Zone == zone)
        {
            Local.Position = position;
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcDoor(int doorId, float health, int barricade, bool open, int braceProp, int braceSide, int wreckedProp)
    {
        if (!built || !City.HasDoor(doorId))
        {
            return;
        }

        DoorState door = Door(doorId);
        door.Barricade = barricade;
        door.BraceProp = braceProp;
        door.BraceSide = braceSide;
        door.WreckedProp = wreckedProp;
        if (health < door.Health && barricade > 0)
        {
            door.Press(Time.GetTicksMsec() / 1000.0);
        }

        door.Health = health;
        door.Open = open;
        SyncBrace(doorId);
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcManor(string json)
    {
        if (!built)
        {
            return;
        }

        float gateBefore = Manor.GateHealth;
        Manor.Apply(json);
        if (Manor.GateHealth < gateBefore)
        {
            gatePress.Press(Time.GetTicksMsec() / 1000.0);
        }

        Hud.RefreshManor();
        RefreshManorVisuals();
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcSearch(int zoneId, int containerId)
    {
        // Only somebody in the zone can have searched there; the search takes long enough for the host to know where they stand.
        if (IsHost && built && Players.TryGetValue(Multiplayer.GetRemoteSenderId(), out PlayerActor? player) && player.Zone == zoneId)
        {
            HostSearch(player.PeerId, zoneId, containerId);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcSearched(int zoneId, int containerId)
    {
        if (built)
        {
            MarkSearched(zoneId, containerId);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcHeal(float amount)
    {
        Local.Heal(amount);
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcPhase(int phase)
    {
        Phase = (DirectorPhase)phase;
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcScream(int kind, bool large)
    {
        if (built)
        {
            OnScream(kind, large);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcHordeGone()
    {
        if (built)
        {
            Hud.AnnounceHorde(false);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Unreliable)]
    private void RpcFx(int zone, Vector2 position, int kind)
    {
        if (built)
        {
            SpawnFxLocal(zone, position, (FxKind)kind);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Unreliable)]
    private void RpcSound(string name, int zone, Vector2 position)
    {
        if (built)
        {
            PlaySound(name, position, zone);
            ShowFarGunfire(name, zone, position);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcEntered(int zoneId)
    {
        if (IsHost && built && zoneId >= 0 && zoneId < City.Zones.Count && City.Zones[zoneId].IsRoom)
        {
            HostEnsureSpawned(City.Buildings[City.Zones[zoneId].BuildingId]);
        }
        else if (IsHost && built && zoneId >= 0 && zoneId < City.Zones.Count && City.Zones[zoneId].IsRoof)
        {
            HostEnsureRoofSpawned(City.Zones[zoneId]);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcDoorAction(int doorId, int action)
    {
        if (IsHost && built && City.HasDoor(doorId) && Enum.IsDefined((DoorAction)action))
        {
            HostDoorAction(doorId, (DoorAction)action, Players.GetValueOrDefault(Multiplayer.GetRemoteSenderId()));
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcManorAction(string action, string argument, int count)
    {
        if (IsHost && built)
        {
            HostManorAction(Multiplayer.GetRemoteSenderId(), action, argument, count);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcManorReached()
    {
        if (IsHost && built)
        {
            HostManorReached();
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcInventory(string json)
    {
        if (!IsHost || !built)
        {
            return;
        }

        int peer = Multiplayer.GetRemoteSenderId();
        InventoryData? data = JsonSerializer.Deserialize<InventoryData>(json);
        if (data != null)
        {
            remoteBags[peer] = data;
        }
    }
}
