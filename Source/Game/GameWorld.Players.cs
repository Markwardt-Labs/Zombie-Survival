namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly Dictionary<string, PlayerSave> savedPlayers = [];

    private readonly Dictionary<int, string> peerNames = [];

    private bool transitioning;

    private int lastCameraZone = -1;

    private float syncInventoryTimer;

    private bool inventoryDirty;

    private float deathTimer;

    /// <summary>Marks the local bag as changed so it is sent to the host soon and the hotbar redraws.</summary>
    public void BagChanged()
    {
        inventoryDirty = true;
        Hud.RefreshBag(Local.Bag);
        Local.RefreshFrames();
    }

    private void AddLocalPlayer()
    {
        int peer = Multiplayer.GetUniqueId();
        SurvivorLook look = SurvivorLook.For(session.PlayerName, session.Shirt, session.Hair);
        Local = new PlayerActor(this, peer, session.PlayerName, look, true) { Zone = 0 };
        Players[peer] = Local;
        peerNames[peer] = session.PlayerName;
        cityEntities.AddChild(Local);
        PlayerSave? saved = savedPlayers.GetValueOrDefault(session.PlayerName);
        ApplyPlayerSave(saved);
        Hud.RefreshBag(Local.Bag);
        ApplyLocalZone();
        Hud.SetObjective(ObjectiveText());
    }

    private void ApplyPlayerSave(PlayerSave? saved)
    {
        if (saved == null)
        {
            Local.Position = City.Start + new Vector2(0, 0);
            Local.Bag.Add("bat", 1);
            Local.Bag.Equip(0);
            Local.Bag.Add("bandage", 2);
            Local.Health = PlayerActor.MaxHealth;
        }
        else
        {
            Local.Bag.Load(saved.Inventory);
            Local.Health = Math.Max(30f, saved.Health);
            Vector2 position = new(saved.X, saved.Y);
            Local.Position = City.CanStand(position) ? position : City.Start;
            if (Local.Bag.Equipped == null && Local.Bag.CountOf("bat") == 0 && Local.Bag.Slots.All(s => s == null || !s.Def.IsWeapon))
            {
                Local.Bag.Add("bat", 1);
                Local.Bag.Equip(Array.FindIndex(Local.Bag.Slots, s => s != null && s.Id == "bat"));
            }
        }

        Local.RefreshFrames();
    }

    private PlayerActor CreateRemotePlayer(int peer, string name, SurvivorLook look)
    {
        if (Players.TryGetValue(peer, out PlayerActor? existing))
        {
            return existing;
        }

        PlayerActor player = new(this, peer, name, look, false) { Zone = 0 };
        Players[peer] = player;
        peerNames[peer] = name;
        cityEntities.AddChild(player);
        return player;
    }

    private void RemovePlayer(int peer)
    {
        if (Players.Remove(peer, out PlayerActor? player))
        {
            Notice($"{player.DisplayName} left");
            player.QueueFree();
        }
    }

    /// <summary>Gets a player by network id.</summary>
    public PlayerActor? GetPlayer(int peer)
        => Players.GetValueOrDefault(peer);

    /// <summary>Returns the players in a zone.</summary>
    public IEnumerable<PlayerActor> PlayersInZone(int zone)
        => Players.Values.Where(p => p.Zone == zone);

    /// <summary>Estimates how loud a player is, which decides how far zombies notice them.</summary>
    public float NoiseOf(PlayerActor player)
    {
        if (player.IsLocal)
        {
            return player.Noise;
        }

        return player.Dead ? 0 : player.Clip switch
        {
            AnimClip.Attack => 240,
            AnimClip.Run => 150,
            AnimClip.Walk => 80,
            _ => 36,
        };
    }

    /// <summary>Returns whether floodlights hide a player from a zombie.</summary>
    public bool Floodlit(PlayerActor player, ZombieActor zombie)
        => Manor.Upgrades.Contains(ManorUpgrade.Floodlights) && player.Zone == 0 && zombie.Zone == 0 && InYard(player.Position) && InYard(zombie.Position);

    /// <summary>Called on the machine of a player when they have just been killed.</summary>
    public void OnLocalPlayerDied(PlayerActor player)
    {
        deathTimer = 5f;
        Hud.ShowDeath(true, deathTimer);
        PlaySound("hurt", player.Position, player.Zone, 1f);
        Shake(4f, 0.4f);
        BroadcastNotice($"{player.DisplayName} was killed");
    }

    private void UpdateDeath(float dt)
    {
        if (!Local.Dead)
        {
            return;
        }

        deathTimer -= dt;
        Hud.ShowDeath(true, Math.Max(0, deathTimer));
        if (deathTimer <= 0f)
        {
            Respawn();
        }
    }

    private void Respawn()
    {
        foreach (string id in Local.Bag.Slots.Where(s => s != null && !s.Def.IsWeapon).Select(s => s!.Id).Distinct().ToList())
        {
            int count = Local.Bag.CountOf(id);
            Local.Bag.Remove(id, count / 2);
        }

        if (Local.Bag.Equipped == null)
        {
            int slot = Array.FindIndex(Local.Bag.Slots, s => s != null && s.Def.IsWeapon);
            if (slot >= 0)
            {
                Local.Bag.Equip(slot);
            }
            else
            {
                Local.Bag.Add("bat", 1);
                Local.Bag.Equip(Array.FindIndex(Local.Bag.Slots, s => s != null && s.Id == "bat"));
            }
        }

        Vector2 point = Manor.Reached ? new Vector2(City.Manor.GateX, City.Manor.FenceY - 70) : City.Start;
        MoveActor(Local, 0, point);
        Local.Revive(point, 0, 70f);
        Hud.ShowDeath(false, 0);
        BagChanged();
        ApplyLocalZone();
        snapCamera = true;
    }

    private bool snapCamera;

    private void ClientTick(float dt)
    {
        UpdateDeath(dt);
        if (lastCameraZone != Local.Zone)
        {
            lastCameraZone = Local.Zone;
            snapCamera = true;
        }

        if (snapCamera)
        {
            snapCamera = false;
            camera.Position = new Vector2(-9999, -9999);
        }

        syncInventoryTimer -= dt;
        if (syncInventoryTimer <= 0f && inventoryDirty && !IsHost)
        {
            syncInventoryTimer = 1.5f;
            inventoryDirty = false;
            SendInventory();
        }

        TickNetwork(dt);
        if (IsHost)
        {
            UpdateWatchtower(dt);
        }

        Manor.GateHealth = Math.Max(0f, Manor.GateHealth);
        if (Manor.Reached && Manor.Upgrades.Contains(ManorUpgrade.Garden) && IsHost)
        {
            gardenTimer += dt;
            if (gardenTimer > 75f)
            {
                gardenTimer = 0;
                Manor.Deposit("beans", 1);
                BroadcastManor();
            }
        }
    }

    private float gardenTimer;

    private void StartHostSystems()
    {
        director = new PacingDirector(Seed ^ 0x5bd1e995)
        {
            Cycle = session.Save?.DirectorCycle ?? 0,
            HordesSurvived = session.Save?.HordesSurvived ?? 0,
        };
        saveTimer = 90f;
    }

    private void FadeThrough(Action middle)
    {
        if (transitioning)
        {
            return;
        }

        transitioning = true;
        Tween tween = CreateTween();
        tween.TweenMethod(Callable.From<float>(Hud.SetFade), 0f, 1f, 0.12f);
        tween.TweenCallback(Callable.From(() =>
        {
            middle();
            snapCamera = true;
        }));
        tween.TweenMethod(Callable.From<float>(Hud.SetFade), 1f, 0f, 0.16f);
        tween.TweenCallback(Callable.From(() => transitioning = false));
    }

    /// <summary>Shows a message to the local player.</summary>
    public void Notice(string text)
        => Hud.Toast(text);
}
