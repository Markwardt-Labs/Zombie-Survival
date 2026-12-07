namespace Markwardt.ZombieSurvival;

/// <summary>The running game: city, interiors, players, zombies and the rules that tie them together. Hosts simulate, clients mirror.</summary>
public partial class GameWorld : Node2D
{
    private readonly GameSession session;

    private readonly Dictionary<int, DoorState> doors = [];

    private readonly Dictionary<int, (InteriorLayout Layout, InteriorView? View)> interiors = [];

    private readonly Dictionary<int, Sprite2D> facadeSprites = [];

    private readonly Dictionary<int, List<ZombieActor>> zoneZombies = [];

    private readonly Camera2D camera = new();

    private readonly List<ZombieActor> emptyZombies = [];

    private Node2D cityEntities = null!;

    private GroundLayer groundLayer = null!;

    private Node2D cityView = null!;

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
    public bool InputBlocked => !built || Hud.AnyPanelOpen || Local.Dead || transitioning;

    /// <summary>Gets whether the game started from the menu is ready to play.</summary>
    public bool IsReady => built;

    public override void _Ready()
    {
        GameInput.Register();
        GameSettings.Current.Apply();
        TextureFilter = TextureFilterEnum.Nearest;
        AddChild(camera);
        camera.MakeCurrent();
        Hud = new GameHud(this);
        AddChild(Hud);
        SetupNetwork();
        if (IsHost)
        {
            Seed = session.Save?.Seed ?? (session.Seed != 0 ? session.Seed : (int)(Time.GetTicksUsec() % 1000000007) + 1);
            BuildWorld(Seed, session.Save);
            AddLocalPlayer();
            StartHostSystems();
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
            return;
        }

        float dt = (float)delta;
        playTime += delta;
        UpdateStreaming();
        UpdateMusic(dt);
        UpdateManorGate();
        UpdateInteraction(dt);
        UpdateCamera(dt);
        UpdateHud();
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
            HostTick(dt);
        }

        ClientTick(dt);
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
        else if (@event.IsActionPressed(GameInput.Inventory) && !Local.Dead)
        {
            Hud.ToggleInventory();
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

    /// <summary>Returns the entity parent that draws in front or behind by y for a zone.</summary>
    public Node2D EntityParent(int zone)
    {
        if (zone == 0)
        {
            return cityEntities;
        }

        BuildingInfo building = City.Buildings[zone - 1];
        return EnsureView(building).Entities;
    }

    /// <summary>Returns whether something standing at a place in a zone is allowed there.</summary>
    public bool CanStand(int zone, Vector2 point, bool zombie)
    {
        if (zone == 0)
        {
            return City.CanStand(point, zombie, Manor.GateBroken);
        }

        return Interior(City.Buildings[zone - 1]).CanStand(point);
    }

    /// <summary>Returns whether a point is inside the manor yard.</summary>
    public bool InYard(Vector2 point)
        => City.Manor.Yard.HasPoint(point);

    /// <summary>Returns the door of a building.</summary>
    public DoorState Door(int buildingId)
    {
        if (!doors.TryGetValue(buildingId, out DoorState? door))
        {
            BuildingInfo building = City.Buildings[buildingId];
            float health = building.IsManor ? 520f : 100f - (building.Ruin * 8f);
            door = new DoorState(health);
            doors[buildingId] = door;
        }

        return door;
    }

    /// <summary>Returns the interior plan of a building, creating it the first time.</summary>
    public InteriorLayout Interior(BuildingInfo building)
    {
        if (!interiors.TryGetValue(building.Id, out (InteriorLayout Layout, InteriorView? View) entry))
        {
            entry = (InteriorGenerator.Generate(building), null);
            interiors[building.Id] = entry;
        }

        return entry.Layout;
    }

    /// <summary>Returns the interior view of a building, creating it the first time.</summary>
    public InteriorView EnsureView(BuildingInfo building)
    {
        InteriorLayout layout = Interior(building);
        (InteriorLayout Layout, InteriorView? View) entry = interiors[building.Id];
        if (entry.View == null)
        {
            InteriorView view = new(building, layout) { Visible = false };
            AddChild(view);
            foreach (ContainerInfo container in layout.Containers)
            {
                if (searchedSet.Contains(ContainerKey(building.Id, container.Id)))
                {
                    view.MarkSearched(container.Id);
                }
            }

            interiors[building.Id] = (layout, view);
            return view;
        }

        return entry.View;
    }

    /// <summary>Paints the front of a building if that has not been done yet.</summary>
    public void EnsureFacade(BuildingInfo building)
    {
        if (facadeSprites.ContainsKey(building.Id) || building.IsManor)
        {
            return;
        }

        FacadeInfo info = ArtLibrary.Facade(building);
        building.DoorX = building.CenterX - (building.Width / 2f) + info.DoorCenterX;
        building.DoorWidth = info.DoorWidth;
        building.Name = info.Name;
        building.Height = info.Texture.GetHeight();
        Node2D holder = new() { Position = new Vector2(building.CenterX, building.BaseY) };
        Sprite2D sprite = new() { Texture = info.Texture, Centered = false, Position = new Vector2(-info.Texture.GetWidth() / 2f, -info.Texture.GetHeight()) };
        holder.AddChild(sprite);
        cityEntities.AddChild(holder);
        facadeSprites[building.Id] = sprite;
    }

    /// <summary>Moves an actor into the node tree of a zone.</summary>
    public void OnActorZoneChanged(Node2D actor, int zone)
    {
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

    private void BuildWorld(int seed, SaveData? save)
    {
        Seed = seed;
        City = CityMap.Generate(seed);
        cityView = new Node2D();
        AddChild(cityView);
        groundLayer = new GroundLayer(City);
        cityView.AddChild(groundLayer);
        cityEntities = new Node2D { YSortEnabled = true };
        cityView.AddChild(cityEntities);
        BuildStreetProps();
        BuildManorVisuals();
        if (save != null)
        {
            ApplySave(save);
        }

        built = true;
    }

    private void BuildStreetProps()
    {
        foreach (StreetProp prop in City.Props)
        {
            StreetPropDef def = StreetPropCatalog.Get(prop.Id);
            Texture2D texture = ArtLibrary.StreetProp(prop.Id, prop.Seed);
            Node2D holder = new() { Position = prop.Position };
            holder.AddChild(new Sprite2D { Texture = ArtLibrary.Shadow(Math.Max(10, def.FootWidth)), Position = new Vector2(0, -2), ZIndex = -1, Modulate = new Color(1, 1, 1, 0.8f) });
            holder.AddChild(new Sprite2D { Texture = texture, Centered = false, Position = new Vector2(-def.Width / 2f, -def.Height), FlipH = prop.Flip });
            cityEntities.AddChild(holder);
        }
    }

    private void UpdateStreaming()
    {
        Vector2 center = Local.Zone == 0 ? Local.Position : Vector2.Zero;
        int painted = 0;
        foreach (BuildingInfo building in City.Buildings)
        {
            if (building.IsManor || facadeSprites.ContainsKey(building.Id))
            {
                continue;
            }

            if (Local.Zone == 0 && Math.Abs(building.CenterX - center.X) < 760 && Math.Abs(building.BaseY - center.Y) < 520)
            {
                EnsureFacade(building);
                painted++;
                if (painted >= 2)
                {
                    break;
                }
            }
        }
    }

    private void UpdateCamera(float dt)
    {
        Vector2 target;
        if (Local.Zone == 0)
        {
            Rect2 bounds = City.Bounds;
            float x = Math.Clamp(Local.Position.X, bounds.Position.X + 320, bounds.End.X - 320);
            float y = Math.Clamp(Local.Position.Y - 26, bounds.Position.Y + 180, bounds.End.Y - 180);
            target = new Vector2(x, y);
        }
        else
        {
            InteriorLayout layout = Interior(City.Buildings[Local.Zone - 1]);
            float x = layout.Width <= 640 ? layout.Width / 2f : Math.Clamp(Local.Position.X, 320, layout.Width - 320);
            target = new Vector2(x, 128);
        }

        Vector2 current = camera.Position;
        Vector2 next = current.DistanceTo(target) > 400 ? target : current.Lerp(target, Math.Min(1f, dt * 9f));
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

        camera.Position = new Vector2(MathF.Round(next.X), MathF.Round(next.Y));
        camera.Offset = new Vector2(MathF.Round(shake.X), MathF.Round(shake.Y));
    }

    private void ApplyLocalZone()
    {
        int zone = Local.Zone;
        cityView.Visible = zone == 0;
        foreach ((int id, (InteriorLayout Layout, InteriorView? View) entry) in interiors)
        {
            if (entry.View != null)
            {
                entry.View.Visible = id + 1 == zone;
            }
        }

        Hud.SetIndoors(zone != 0);
        camera.ForceUpdateScroll();
    }

    private IReadOnlyList<ZombieActor> ZombieList(int zone)
        => zoneZombies.TryGetValue(zone, out List<ZombieActor>? list) ? list : emptyZombies;

    /// <summary>Returns the zombies currently in a zone.</summary>
    public IReadOnlyList<ZombieActor> ZombiesInZone(int zone)
        => ZombieList(zone);
}
