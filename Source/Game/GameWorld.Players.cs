namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly Dictionary<string, PlayerSave> savedPlayers = [];

    private readonly Dictionary<int, string> peerNames = [];

    private bool transitioning;

    private int lastCameraZone = -1;

    private float syncInventoryTimer;

    // The host gives a joiner another name when someone playing already has theirs.
    private string? hostGivenName;

    private string LocalName => hostGivenName ?? session.PlayerName;

    private bool inventoryDirty;

    private static readonly float respawnDelay = 1.5f;

    private float deathTimer;

    /// <summary>Marks the local bag as changed: the hotbar redraws and the host is told at once, so it never keeps an item that has left the bag or misses one that came in. <paramref name="report"/> is false when the caller tells the host itself.</summary>
    public void BagChanged(bool report = true)
    {
        inventoryDirty = true;
        ObserveDiscovery();
        Hud.RefreshBag(Local.Bag);
        Local.RefreshFrames();
        RefreshWornLook();
        if (report)
        {
            SendInventoryNow();
        }
    }

    private void AddLocalPlayer()
    {
        int peer = Multiplayer.GetUniqueId();
        PlayerSave? saved = savedPlayers.GetValueOrDefault(LocalName);
        SurvivorLook look = saved?.Look is { } kept ? SurvivorLook.Decode(kept) : session.Look;
        Local = new PlayerActor(this, peer, LocalName, look, true) { Zone = City.StartZone };
        Players[peer] = Local;
        peerNames[peer] = LocalName;
        List<ItemStack> unfitted = ApplyPlayerSave(saved);
        if (IsHost)
        {
            HostClaimTraps(peer, LocalName);
            RestoreBedroll(peer, saved);
        }

        EntityParent(Local.Zone).AddChild(Local);
        Hud.RefreshBag(Local.Bag);
        ApplyLocalZone();
        if (unfitted.Count > 0)
        {
            SettleLoot(0, unfitted);
        }
    }

    private List<ItemStack> ApplyPlayerSave(PlayerSave? saved)
    {
        LoadDiscovery(saved);
        List<ItemStack> unfitted = [];
        if (saved == null)
        {
            Local.Zone = City.StartZone;
            Local.Position = City.Start;
            Local.Health = PlayerActor.MaxHealth;
        }
        else
        {
            unfitted = Local.Bag.Load(saved.Inventory);
            Local.Health = Math.Max(30f, saved.Health);
            localRespawn = saved.Respawn;
            Barter.Load(saved.Barter);
            Illness.Load(saved.Sick);
            Survival.Load(saved.Survival);
            fuelLeft = Math.Clamp(saved.Fuel, 0f, VehicleRules.FuelSeconds);
            LoadProfile(saved);
            Vector2 position = new(saved.X, saved.Y);
            bool valid = saved.Zone >= 0 && saved.Zone < City.Zones.Count && City.Zones[saved.Zone].CanStand(position);
            Local.Zone = valid ? saved.Zone : City.StartZone;
            Local.Position = valid ? position : City.Start;
        }

        Local.RefreshFrames();
        RefreshWornLook();
        return unfitted;
    }

    // The character as saved with the game: what the editor chose, without the armor that comes from the bag.
    private static string SavedLook(PlayerActor player)
        => (player.Look with { Helmet = 0, Vest = 0 }).Encode();

    /// <summary>Changes the local character's look at any time and tells the other players; the game's save remembers it.</summary>
    public void ChangeLook(SurvivorLook look)
    {
        look = look.Normalized();
        look = look with { Helmet = Local.Look.Helmet, Vest = Local.Look.Vest };
        Local.SetLook(look);
        if (IsHost)
        {
            HostLookChanged(Local.PeerId, look);
        }
        else
        {
            RpcId(1, nameof(RpcLook), look.Encode());
        }
    }

    private void HostLookChanged(int peer, SurvivorLook look)
    {
        if (peer != Local.PeerId && Players.TryGetValue(peer, out PlayerActor? player))
        {
            player.SetLook(look);
        }

        foreach (int other in Multiplayer.GetPeers())
        {
            if (other != peer)
            {
                RpcId(other, nameof(RpcLookChanged), peer, look.Encode());
            }
        }
    }

    private PlayerActor CreateRemotePlayer(int peer, string name, SurvivorLook look)
    {
        if (Players.TryGetValue(peer, out PlayerActor? existing))
        {
            return existing;
        }

        PlayerActor player = new(this, peer, name, look, false) { Zone = City.StartZone };
        Players[peer] = player;
        peerNames[peer] = name;
        EntityParent(player.Zone).AddChild(player);
        return player;
    }

    private void RemovePlayer(int peer)
    {
        strides.Remove(peer);
        if (Players.Remove(peer, out PlayerActor? player))
        {
            player.QueueFree();
        }
    }

    /// <summary>Gets a player by network id.</summary>
    public PlayerActor? GetPlayer(int peer)
        => Players.GetValueOrDefault(peer);

    /// <summary>Returns the zone and spot to store for a player so they come back somewhere safe and sensible.</summary>
    public (int Zone, Vector2 Position) SavedSpot(PlayerActor player)
    {
        ZoneInfo zone = City.Zones[player.Zone];
        if (!(zone.IsRoom || zone.IsRoof) || City.Buildings[zone.BuildingId].IsManor)
        {
            return (zone.Id, player.Position);
        }

        BuildingInfo building = City.Buildings[zone.BuildingId];
        GateInfo front = City.Gates[building.FrontGate];
        return (front.ZoneId, City.Zones[front.ZoneId].Arrival(front));
    }

    /// <summary>Returns the players in a zone.</summary>
    public IEnumerable<PlayerActor> PlayersInZone(int zone)
        => Players.Values.Where(p => p.Zone == zone);

    /// <summary>Estimates how loud a player is, which decides how far zombies notice them.</summary>
    public float NoiseOf(PlayerActor player)
    {
        if (player.IsLocal)
        {
            if (Haul.HeldBy(player.PeerId) is { } held && player.Clip is AnimClip.Walk or AnimClip.Run)
            {
                return HaulRules.Noise(held.Loads.Count);
            }

            return player.Noise;
        }

        float crouch = player.Crouched ? StealthRules.StepNoise(true, false) : 1f;
        if (Haul.HeldBy(player.PeerId) is { } cart && player.Clip is AnimClip.Walk or AnimClip.Run)
        {
            return HaulRules.Noise(cart.Loads.Count);
        }

        return player.Dead || player.IsHiding ? 0 : player.Clip switch
        {
            AnimClip.Attack => ModRules.AttackNoise(HeldBy(player)),
            AnimClip.Run => 150 * Campaign.NoiseMultiplier * NoiseSkillOf(player) * GroundNoise(player) * crouch,
            AnimClip.Walk => 80 * Campaign.NoiseMultiplier * NoiseSkillOf(player) * GroundNoise(player) * crouch,
            _ => 36,
        };
    }

    // Taken the moment of death, so quitting or dropping the connection before respawning does not get round it.
    private void LoseHalfBag()
    {
        List<(string Id, ItemKind Kind)> lost = [];
        foreach (string id in Local.Bag.Slots.Where(s => s != null && !s.Def.IsWeapon).Select(s => s!.Id).Distinct().ToList())
        {
            int count = Local.Bag.CountOf(id);
            Local.Bag.Remove(id, count / 2);
            if (count >= 2)
            {
                lost.Add((id, ItemCatalog.Get(id).Kind));
            }
        }

        // Where they fell the pack lies spilled.
        LeaveLostPack(Local.Zone, Local.Position, LostPackRules.Of(lost));
        BagChanged();
    }

    /// <summary>Returns whether the glare of the braziers hides a player from a zombie.</summary>
    public bool Floodlit(PlayerActor player, ZombieActor zombie)
        => (Manor.Upgrades.Contains(ManorUpgrade.Braziers) && player.Zone == City.Manor.YardZone && zombie.Zone == City.Manor.YardZone) || InFlareGlare(zombie);

    /// <summary>Called on the machine of a player when they have just been killed.</summary>
    public void OnLocalPlayerDied(PlayerActor player)
    {
        // What was killing the survivor ends here, so a save or a profile sent while they lie dead does not bring it back.
        Survival.Revive();
        deathTimer = 0f;
        LoseHalfBag();
        NoteDeath(player);
        NoteProgress(ProgressEvent.Death);
        EndTalk(null);
        CloseNpcPanel();
        Hud.CloseForDeath();
        Hud.ShowDeath(true, false);
        PlaySound("hurt", player.Position, player.Zone, 1f);
        Shake(4f, 0.4f);
    }

    private void UpdateDeath(float dt)
    {
        if (!Local.Dead)
        {
            return;
        }

        deathTimer += dt;
        bool ready = deathTimer >= respawnDelay;
        Hud.ShowDeath(true, ready);
        if (ready && Input.IsActionJustPressed(GameInput.Interact))
        {
            RespawnLocal();
        }
    }

    /// <summary>Brings the local player back at the start (or the manor yard once it is reached) when they choose to, after the short delay that keeps a button mash from skipping the death.</summary>
    public void RespawnLocal()
    {
        if (Local == null || !Local.Dead || deathTimer < respawnDelay)
        {
            return;
        }

        if (Local.Bag.Equipped == null)
        {
            int slot = Array.FindIndex(Local.Bag.Slots, s => s != null && s.Def.IsWeapon);
            if (slot >= 0)
            {
                Local.Bag.Equip(slot);
            }
        }

        int zone = Manor.Reached ? City.Manor.YardZone : City.StartZone;
        Vector2 point = Manor.Reached ? new Vector2(City.Manor.YardGateX, City.Manor.FenceY - 70) : City.Start;
        if (SafehouseRespawn() is { } safehouse)
        {
            zone = safehouse.Zone;
            point = safehouse.SpawnPoint;
        }

        if (localRespawn == BedrollRules.RespawnMarker && LocalBedroll is { } bedroll)
        {
            zone = bedroll.Zone;
            point = bedroll.Position + new Vector2(0f, 4f);
        }

        if (CotHolds(localRespawn) && OutpostWorkSpot(OutpostWorkRules.RespawnOutpost(localRespawn)) is { } cot)
        {
            // A step in front of the cot, out of its reach, so the key that brought them back does not also use it.
            zone = cot.Zone;
            point = City.Zones[zone].NearestStandable(cot.Foot + new Vector2(0f, 28f)) ?? City.Zones[zone].Arrival(City.Zones[zone].Gates[0]);
        }

        if (InfirmaryRespawn())
        {
            zone = Local.Zone;
            point = Local.Position;
        }

        MoveActor(Local, zone, point);
        Local.Revive(point, zone, 70f);
        Survival.Revive();
        Hud.ShowDeath(false, false);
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
        ResumeHorde(session.Save?.Lying.Horde);
        HostPlanHaul();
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
            SnapCameraNow();
        }));
        tween.TweenInterval(0.04);
        tween.TweenMethod(Callable.From<float>(Hud.SetFade), 1f, 0f, 0.16f);
        tween.TweenCallback(Callable.From(() => transitioning = false));
    }
}
