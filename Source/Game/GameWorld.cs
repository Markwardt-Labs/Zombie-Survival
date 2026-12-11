namespace Markwardt.ZombieSurvival;

/// <summary>The running game: city, interiors, players, zombies and the rules that tie them together. Hosts simulate, clients mirror.</summary>
public sealed partial class GameWorld : Node2D
{
    private readonly GameSession session;

    private readonly Dictionary<int, DoorState> doors = [];

    private readonly Dictionary<int, ZoneView> views = [];

    private readonly Dictionary<int, List<ZombieActor>> zoneZombies = [];

    private readonly Camera2D camera = new();

    private Vector2 cameraSmooth;

    private readonly List<ZombieActor> emptyZombies = [];

    private bool built;

    private float shakeTime;

    private float shakeStrength;

    private double playTime;

    public GameWorld(GameSession session)
    {
        this.session = session;
        Name = "GameWorld";
    }

    /// <summary>Gets the city.</summary>
    public CityMap City { get; private set; } = null!;

    /// <summary>Gets the shared manor state.</summary>
    public ManorState Manor { get; } = new();

    /// <summary>Gets the player controlled on this machine.</summary>
    public PlayerActor Local { get; private set; } = null!;

    /// <summary>Gets all players by network id.</summary>
    public Dictionary<int, PlayerActor> Players { get; } = [];

    /// <summary>Gets all zombies by id.</summary>
    public Dictionary<int, ZombieActor> Zombies { get; } = [];

    /// <summary>Gets the user interface.</summary>
    public GameHud Hud { get; private set; } = null!;

    /// <summary>Gets whether this machine runs the simulation.</summary>
    public bool IsHost => session.Mode == SessionMode.Host;

    /// <summary>Gets the world seed.</summary>
    public int Seed { get; private set; }

    /// <summary>Gets all players.</summary>
    public IEnumerable<PlayerActor> AllPlayers => Players.Values;

    /// <summary>Gets whether game input should be ignored because a panel is open or the player is occupied.</summary>
    public bool InputBlocked => !built || !load.IsDone || Hud.AnyPanelOpen || Local.Dead || Local.IsHiding || transitioning;

    /// <summary>Gets whether the game started from the menu is ready to play.</summary>
    public bool IsReady => built;

    public override void _Ready()
    {
        StartupTrace.Mark("GameWorld._Ready");
        using (StartupTrace.Begin("GameInput.Register"))
        {
            GameInput.Register();
        }

        using (StartupTrace.Begin("SetupLighting"))
        {
            SetupLighting();
        }

        using (StartupTrace.Begin("Settings.Apply"))
        {
            GameSettings.Current.Apply();
        }

        TextureFilter = TextureFilterEnum.Nearest;
        AddChild(camera);
        camera.MakeCurrent();
        using (StartupTrace.Begin("GameHud"))
        {
            Hud = new GameHud(this);
            AddChild(Hud);
        }

        using (StartupTrace.Begin("SetupNetwork"))
        {
            SetupNetwork();
        }

        if (IsHost)
        {
            Difficulty = DifficultyRules.For(session.Save?.Difficulty ?? session.Difficulty);
            Seed = session.Save?.Seed ?? (session.Seed != 0 ? session.Seed : (int)(Time.GetTicksUsec() % 1000000007) + 1);
            BeginCityLoad(Seed);
            _ = SaveStore.Warm();
        }
        else
        {
            Hud.ShowConnecting("Connecting...");
        }
    }

    public override void _Process(double delta)
    {
        if (!built)
        {
            TickLoading();
            return;
        }

        float dt = (float)delta;
        playTime += delta;
        using (StartupTrace.Begin("tick systems"))
        {
            UpdateMusic(dt);
            UpdateManorGate();
            UpdateSurvivors(dt);
            UpdateTradeSystems(dt);
            UpdatePlaces(dt);
            UpdateLocations(dt);
            UpdateTransport();
            UpdateParty(dt);
            UpdateAnimals(dt);
            UpdatePets(dt);
            UpdateForaging(dt);
            SyncCatchBoard();
            UpdateGarden(dt);
            UpdateOutpostWorks(dt);
            UpdateSignal();
            UpdateHaul(dt);
            UpdateStreetHazards(dt);
            UpdateIndoorHazards(dt);
            UpdateFerals();
            UpdateDefenders(dt);
            UpdateWardens(dt);
            UpdateRanged(dt);
            UpdateDialogue();
            UpdateSpills();
            UpdateInteraction(dt);
            UpdateSocialVisuals(dt);
            UpdateWorldObjects(dt);
            TickLiveScenes();
        }

        bool screenReady;
        using (StartupTrace.Begin("EnsureView+UpdateChunks"))
        {
            screenReady = EnsureView(Local.Zone).UpdateChunks(Local.Position.X);
        }

        TickReveal(screenReady);

        using (StartupTrace.Begin("tick camera light hud"))
        {
            UpdateCamera(dt);
            UpdateLighting(dt);
            UpdateFlashlight(dt);
            UpdateHud();
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        if (!built)
        {
            return;
        }

        float dt = (float)delta;
        if (IsHost)
        {
            using (StartupTrace.Begin("physics host"))
            {
                HostTick(dt);
                HostHostileTick(dt);
                HostPartyTick(dt);
                HostSurvivorFigureTick(dt);
                HostNpcTick(dt);
                HostAnimalTick(dt);
                HostForageTick(dt);
                HostGardenTick(dt);
                HostOutpostWorkTick(dt);
                HostHaulTick(dt);
                HostFeralTick(dt);
                CompanionsAgainstFerals();
                HostSignalTick(dt);
            }
        }

        using (StartupTrace.Begin("physics client"))
        {
            // The host indexes as it thinks; a joined machine has to as well, or nothing there knows which dead share a zone.
            if (!IsHost)
            {
                IndexZombies();
            }

            ClientTick(dt);
            TickGadgets(dt);
            TickWorldEvents(dt);
            TickEncounters(dt);
            TickContracts(dt);
            TickFieldItems(dt);
            UpdateRestKits(dt);
            UpdateFieldDressings(dt);
        }
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!built)
        {
            return;
        }

        if (@event.IsActionPressed(GameInput.Pause))
        {
            Hud.TogglePause();
            GetViewport().SetInputAsHandled();
        }
        else if (@event.IsActionPressed(GameInput.Menu) && !Local.Dead)
        {
            Hud.ToggleMenu();
            GetViewport().SetInputAsHandled();
        }
        else if (@event.IsActionPressed(GameInput.Inventory) && !Local.Dead)
        {
            Hud.ToggleInventory();
            GetViewport().SetInputAsHandled();
        }
        else if (@event.IsActionPressed(GameInput.Survey) && !Local.Dead)
        {
            Hud.ToggleLocations();
            GetViewport().SetInputAsHandled();
        }
        else if (@event.IsActionPressed(GameInput.People) && !Local.Dead)
        {
            Hud.TogglePeople();
            GetViewport().SetInputAsHandled();
        }
        else if (@event.IsActionPressed(GameInput.Skills) && !Local.Dead)
        {
            Hud.ToggleSkills();
            GetViewport().SetInputAsHandled();
        }
        else if (@event.IsActionPressed(GameInput.Journal) && !Local.Dead)
        {
            Hud.ToggleJournal();
            GetViewport().SetInputAsHandled();
        }
        else if (@event.IsActionPressed(GameInput.Base) && !Local.Dead)
        {
            Hud.ToggleBase();
            GetViewport().SetInputAsHandled();
        }
        else if (@event.IsActionPressed(GameInput.Party) && !InputBlocked)
        {
            TogglePartyHold();
            GetViewport().SetInputAsHandled();
        }
        else if (@event.IsActionPressed(GameInput.Flashlight) && !InputBlocked)
        {
            ToggleFlashlight();
            GetViewport().SetInputAsHandled();
        }
        else if (@event.IsActionPressed(GameInput.QuickHeal) && !InputBlocked)
        {
            QuickHeal();
            GetViewport().SetInputAsHandled();
        }
        else if (@event is InputEventKey { Pressed: true, Echo: false } key && !InputBlocked)
        {
            int slot = (int)key.PhysicalKeycode - (int)Key.Key1;
            if (slot >= 0 && slot < 8)
            {
                UseSlot(slot);
            }
        }
    }

    /// <summary>Returns the entity parent that draws in front or behind by y for a zone. A zone whose view was dropped gets a hidden stand-in, so something moving far away does not build a room nobody looks at.</summary>
    public Node2D EntityParent(int zone)
        => dropped.Contains(zone) ? Waiting(zone) : EnsureView(zone).Entities;

    /// <summary>Returns whether something standing at a place in a zone is allowed there.</summary>
    public bool CanStand(int zone, Vector2 point, bool zombie)
    {
        _ = zombie;
        return City.Zones[zone].CanStand(point);
    }

    /// <summary>Returns whether something walking from a place to another in a zone may take the step: its body, not only its foot, must stay clear of props.</summary>
    public bool CanMove(int zone, Vector2 from, Vector2 to, bool zombie)
    {
        _ = zombie;
        return City.Zones[zone].CanMoveBody(from, to);
    }

    /// <summary>Returns the gate with an id.</summary>
    public GateInfo Gate(int id)
        => City.Gates[id];

    /// <summary>Returns the door with an id, creating its state the first time.</summary>
    public DoorState Door(int doorId)
    {
        if (!doors.TryGetValue(doorId, out DoorState? door))
        {
            if (City.DoorwayOf(doorId) != null)
            {
                door = new DoorState(doorwayHealth) { Open = StartsOpen(doorId) };
                doors[doorId] = door;
                return door;
            }

            GateInfo gate = City.Gates[doorId];
            if (gate.IsStairs)
            {
                door = new DoorState(doorwayHealth) { Open = StartsOpen(doorId) };
                doors[doorId] = door;
                return door;
            }

            BuildingInfo? building = gate.BuildingId >= 0 ? City.Buildings[gate.BuildingId] : null;
            float health = gate.Kind switch
            {
                GateKind.HouseDoor => 520f,
                GateKind.FrontDoor => 100f - ((building?.Ruin ?? 0) * 8f),
                GateKind.BackDoor => 90f - ((building?.Ruin ?? 0) * 6f),
                _ => 60f,
            };
            door = new DoorState(health);
            doors[doorId] = door;
        }

        return door;
    }

    /// <summary>Returns the view of a zone, creating it the first time.</summary>
    public ZoneView EnsureView(int zone)
    {
        if (!views.TryGetValue(zone, out ZoneView? view))
        {
            ZoneInfo info = City.Zones[zone];
            using (StartupTrace.Begin($"new ZoneView {info.Kind}"))
            {
                view = new ZoneView(this, info) { Visible = Local != null && Local.Zone == zone };
            }

            AddChild(view);
            views[zone] = view;
            view.SetShown(view.Visible);
            BringBackWaiting(view);
            if (blockerOverlay)
            {
                view.AddChild(new BlockerOverlay(info));
            }
        }

        return view;
    }

    /// <summary>Moves an actor into the node tree of a zone.</summary>
    public void OnActorZoneChanged(Node2D actor, int zone)
    {
        if (actor is PlayerActor player)
        {
            NotePlaceEntry(player, zone);
        }

        Vector2 position = actor.Position;
        Node2D parent = EntityParent(zone);
        if (actor.GetParent() == parent)
        {
            return;
        }

        actor.GetParent()?.RemoveChild(actor);
        parent.AddChild(actor);
        actor.Position = position;
        if (actor == Local)
        {
            ApplyLocalZone();
        }
    }

    /// <summary>Teleports an actor to a place in a zone.</summary>
    public void MoveActor(Node2D actor, int zone, Vector2 position)
    {
        switch (actor)
        {
            case PlayerActor player:
                player.Zone = zone;
                break;
            case ZombieActor zombie:
                zombie.Zone = zone;
                break;
        }

        OnActorZoneChanged(actor, zone);
        actor.Position = position;
    }

    /// <summary>Shakes the camera.</summary>
    public void Shake(float strength, float seconds)
    {
        if (!GameSettings.Current.ScreenShake)
        {
            return;
        }

        shakeStrength = Math.Max(shakeStrength, strength);
        shakeTime = Math.Max(shakeTime, seconds);
    }

    private Vector2 CameraTarget(ZoneInfo zone)
        => CameraTarget(zone, Local.Position);

    // Where a camera looks for a player at a position, which the host also uses to know what any player can see.
    private static Vector2 CameraTarget(ZoneInfo zone, Vector2 position)
        => zone.Kind switch
        {
            ZoneKind.Street or ZoneKind.Tunnel => new Vector2(CameraRules.Axis(zone.Width, position.X, CameraRules.ViewSize.X), CityMap.ZoneHeight / 2f),
            ZoneKind.Yard or ZoneKind.Roof => CameraRules.Target(zone.Width, zone.Height, position, CameraRules.ViewSize, CameraRules.YardLift),
            _ => CameraRules.Target(zone.Width, zone.Height, position, CameraRules.ViewSize, CameraRules.RoomLift),
        };

    /// <summary>Puts the camera on the local player at once, so the next drawn frame already looks at the right place: the physics tick that snaps the camera after a zone change can run a frame later than the frame the swap shows in.</summary>
    private void SnapCameraNow()
    {
        Vector2 target = CameraTarget(City.Zones[Local.Zone]);
        cameraSmooth = target;
        camera.Position = new Vector2(MathF.Round(target.X), MathF.Round(target.Y));
        camera.Offset = Vector2.Zero;
        camera.ForceUpdateScroll();
        lastCameraZone = Local.Zone;
        snapCamera = false;
        SetWeatherView();
    }

    // The weather lives in the world, so its overlays are told where the picture looks: the camera as it is drawn, shake included.
    private void SetWeatherView()
    {
        Vector2 topLeft = CameraRules.TopLeft(camera.Position, camera.Offset);
        if (skyOverlay != null)
        {
            skyOverlay.View = topLeft;
        }

        if (rain != null)
        {
            rain.View = topLeft;
        }
    }

    private void UpdateCamera(float dt)
    {
        ZoneInfo zone = City.Zones[Local.Zone];
        Vector2 target = CameraTarget(zone);

        // Anything that moved the camera itself (a zone change) wins over the smoothed centre.
        Vector2 current = camera.Position.DistanceTo(cameraSmooth.Round()) > 1f ? camera.Position : cameraSmooth;
        Vector2 next = CameraRules.Step(current, target, dt);
        cameraSmooth = next;
        Vector2 shake = Vector2.Zero;
        if (shakeTime > 0f)
        {
            shakeTime -= dt;
            shake = new Vector2((float)GD.RandRange(-1.0, 1.0), (float)GD.RandRange(-1.0, 1.0)) * shakeStrength;
            if (shakeTime <= 0f)
            {
                shakeStrength = 0f;
            }
        }

        Vector2 shown = new(MathF.Round(next.X), MathF.Round(next.Y));
        shake = CameraRules.ClampShake(shown, shake, new Vector2(zone.Width, zone.Height), CameraRules.ViewSize);
        camera.Position = shown;
        camera.Offset = new Vector2(MathF.Round(shake.X), MathF.Round(shake.Y));
        SetWeatherView();
    }

    private void ApplyLocalZone()
    {
        int zone = Local.Zone;
        EnsureView(zone);
        foreach ((int id, ZoneView view) in views)
        {
            view.SetShown(id == zone);
            if (id != zone)
            {
                view.UnloadChunks();
            }
        }

        DropFarViews(zone);

        Hud.SetIndoors(City.Zones[zone].IsRoom || City.Zones[zone].Kind == ZoneKind.Tunnel);
        camera.ForceUpdateScroll();
        if (built)
        {
            LightArrival();
        }
    }

    private IReadOnlyList<ZombieActor> ZombieList(int zone)
        => zoneZombies.TryGetValue(zone, out List<ZombieActor>? list) ? list : emptyZombies;

    /// <summary>Returns the zombies currently in a zone.</summary>
    public IReadOnlyList<ZombieActor> ZombiesInZone(int zone)
        => ZombieList(zone);
}
