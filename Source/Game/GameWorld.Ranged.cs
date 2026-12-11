namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private bool reloading;

    private float reloadProgress;

    private float reloadSeconds;

    private int reloadSlot;

    private bool reloadMidSounded;

    private readonly Dictionary<int, double> lastShots = [];

    /// <summary>Gets whether the local player is in the middle of a reload.</summary>
    public bool Reloading => reloading;

    private void UpdateRanged(float dt)
    {
        if (Local == null)
        {
            return;
        }

        if (reloading)
        {
            TickReload(dt);
        }
        else if (!Local.Dead && !InputBlocked && Input.IsActionJustPressed(GameInput.Reload))
        {
            StartReload();
        }
    }

    /// <summary>Starts reloading the held firearm or bow from the ammunition in the bag; it takes the weapon's reload time and shows as the crouch animation and a progress bar.</summary>
    public void StartReload()
    {
        if (Local.Dead || reloading || searching || Local.IsHiding || Local.Busy || Local.HeldRanged is not { } spec)
        {
            return;
        }

        ItemStack held = Local.Bag.Equipped!;
        int magazine = ModRules.Magazine(spec, held.Mods);
        if (held.Loaded >= magazine)
        {
            return;
        }

        if (Local.Bag.CountOf(spec.Ammo) <= 0)
        {
            PlayOwn("dryfire", 0.6f);
            return;
        }

        reloading = true;
        reloadProgress = 0f;
        reloadSeconds = spec.Reload * SkillRules.ReloadTime(Skills.Level(SkillKind.Marksmanship));
        reloadSlot = Local.Bag.HeldSlot;
        reloadMidSounded = false;
        Local.Busy = true;
        Local.StartWork(FieldUseLook.Reload(spec.Id), reloadSeconds, false);
        PlayOwn("reload_out", 0.8f);
    }

    private void TickReload(float dt)
    {
        ItemStack? held = reloadSlot >= 0 ? Local.Bag.Slots[reloadSlot] : null;
        if (Local.Dead || Local.IsHiding || Local.Bag.HeldSlot != reloadSlot || held == null || RangedRules.Of(held.Id) == null)
        {
            CancelReload();
            return;
        }

        reloadProgress += dt / Math.Max(0.1f, reloadSeconds);
        Hud.SetSearch(reloadProgress);
        if (!reloadMidSounded && reloadProgress >= 0.55f)
        {
            reloadMidSounded = true;
            PlayOwn("reload_in", 0.8f);
        }

        if (reloadProgress < 1f)
        {
            return;
        }

        RangedSpec spec = RangedRules.Of(held.Id)!;
        int magazine = ModRules.Magazine(spec, held.Mods);
        int moved = RangedRules.ReloadAmount(held.Loaded, magazine, Local.Bag.CountOf(spec.Ammo));
        CancelReload();
        if (moved <= 0 || !Local.Bag.Remove(spec.Ammo, moved))
        {
            return;
        }

        // Removing from the bag never moves the weapon, so the slot is still the one that was held.
        Local.Bag.Slots[reloadSlot] = held with { Loaded = held.Loaded + moved };
        PlayOwn("reload_done", 0.8f);
        BagChanged();
    }

    private void CancelReload()
    {
        if (!reloading)
        {
            return;
        }

        reloading = false;
        if (FieldUseLook.IsReload(Local.WorkTool))
        {
            Local.StopWork();
        }

        if (!searching)
        {
            Local.Busy = false;
            Hud.SetSearch(null);
        }
    }

    /// <summary>Called when the trigger is pulled on an empty weapon: a click, and a reload at once when the bag holds ammunition.</summary>
    public void OnDryFire(PlayerActor player, RangedSpec spec)
    {
        PlayOwn("dryfire", 0.8f);
        if (player.Bag.CountOf(spec.Ammo) > 0)
        {
            StartReload();
        }
    }

    /// <summary>Fires the held weapon on the local machine: uses a round and some of the weapon's condition, shows the muzzle flash and casing, and sends the shot to the host, which finds what it hits.</summary>
    public void FireHeld(PlayerActor player, RangedSpec spec)
    {
        int slot = player.Bag.HeldSlot;
        ItemStack? held = player.Bag.Equipped;
        if (slot < 0 || held == null)
        {
            return;
        }

        ItemStack after = held with { Loaded = Math.Max(0, held.Loaded - 1) };
        player.Bag.Slots[slot] = after;
        string encoded = ModRules.Encode(after);
        bool facingRight = player.FacingRight;
        if (player.Bag.Wear(1))
        {
            PlayOwn("break");
        }

        Vector2 muzzle = MuzzleOf(player.Position, facingRight, held.Def.Style, held.Def.Id);
        SpawnShotLocal(Local.PeerId, player.Zone, muzzle, null, spec.Id, true);
        if (IsHost)
        {
            HostResolveShot(player.PeerId, player.Zone, player.Position, facingRight, encoded);
        }
        else
        {
            RpcId(1, nameof(RpcShoot), player.Zone, player.Position, facingRight, encoded);
        }

        BagChanged();
    }

    private static Vector2 MuzzleOf(Vector2 feet, bool right, WeaponStyle style, string? itemId = null)
    {
        Vector2 offset = ShotLook.Muzzle(style, itemId);
        return feet + new Vector2((right ? 1f : -1f) * offset.X, -offset.Y);
    }

    /// <summary>Resolves a shot on the host: finds the zombies and hostile survivors in its path, hurts them, draws the tracer on every machine and draws wandering zombies toward the noise.</summary>
    public int HostResolveShot(int attacker, int zone, Vector2 position, bool right, string encoded)
    {
        (string id, string mods) = ModRules.Split(encoded);
        if (RangedRules.Of(id) is not { } spec || zone < 0 || zone >= City.Zones.Count)
        {
            return 0;
        }

        PlayerActor? shooter = GetPlayer(attacker);
        double now = Time.GetTicksMsec() / 1000.0;
        if (shooter == null || shooter.Dead || now - lastShots.GetValueOrDefault(attacker) < spec.Cooldown * 0.6)
        {
            return 0;
        }

        lastShots[attacker] = now;
        float facing = right ? 1f : -1f;
        int marksmanship = SkillsOf(attacker).Level(SkillKind.Marksmanship);
        float range = spec.Range * ModRules.Range(mods) * SkillRules.RangeFactor(marksmanship);
        List<ZombieActor> zombies = ZombieList(zone).Where(z => z.Targetable).ToList();
        List<HostileActor> hostiles = HostilesInZone(zone).Where(h => h.Alive && Hostiles.ContainsKey(h.Id)).ToList();
        List<FeralActor> ferals = LivingFerals(zone).ToList();
        List<ShotTarget> targets = [];
        for (int i = 0; i < zombies.Count; i++)
        {
            targets.Add(new ShotTarget(i, (zombies[i].Position.X - position.X) * facing, zombies[i].Position.Y - position.Y));
        }

        for (int i = 0; i < hostiles.Count; i++)
        {
            targets.Add(new ShotTarget(zombies.Count + i, (hostiles[i].Position.X - position.X) * facing, hostiles[i].Position.Y - position.Y));
        }

        for (int i = 0; i < ferals.Count; i++)
        {
            targets.Add(new ShotTarget(zombies.Count + hostiles.Count + i, (ferals[i].Position.X - position.X) * facing, ferals[i].Position.Y - position.Y));
        }

        float knock = ItemCatalog.Get(spec.Id).Knockback;
        List<ShotHit> hits = RangedRules.Resolve(spec, range, 1f, targets, spawnRandom);
        Vector2 muzzle = MuzzleOf(position, right, ItemCatalog.Get(spec.Id).Style, spec.Id);
        Vector2 end = new(position.X + (facing * range), muzzle.Y);
        foreach (ShotHit hit in hits)
        {
            float dealt = hit.Damage * spawnRandom.Range(0.9f, 1.1f) * SkillRules.RangedDamage(marksmanship);
            Vector2 impulse = new(facing * knock, 0f);
            if (hit.Id < zombies.Count)
            {
                ZombieActor zombie = zombies[hit.Id];
                bool killed = zombie.TakeHit(dealt, impulse, attacker);
                BroadcastFx(zone, zombie.Position + new Vector2(-facing * 4f, -22f), zombie.Stats.Armor > 0f && dealt / Math.Max(1, hit.Pellets) < ZombieStats.HeavyHit ? ZombieRules.Soaked(zombie.Kind) : HitSprayRules.Shot(facing > 0f));
                if (killed)
                {
                    OnZombieKilled(zombie);
                }
                else if (spec.PinSeconds > 0f && !zombie.Elite && zombie.Kind != ZombieKind.HiveMother)
                {
                    if (zombie.Pin(spec.PinSeconds))
                    {
                        CountLiving("pinned");
                    }
                }

                end = zombie.Position + new Vector2(0f, -22f);
            }
            else if (hit.Id >= zombies.Count + hostiles.Count)
            {
                FeralActor dog = ferals[hit.Id - zombies.Count - hostiles.Count];
                BroadcastFx(zone, dog.Position + new Vector2(-facing * 4f, -10f), HitSprayRules.Shot(facing > 0f));
                StrikeFeral(dog, dealt, facing * knock, attacker);
                end = dog.Position + new Vector2(0f, -10f);
            }
            else
            {
                HostileActor hostile = hostiles[hit.Id - zombies.Count];
                bool killed = hostile.TakeHit(dealt, impulse, attacker);
                BroadcastFx(zone, hostile.Position + new Vector2(-facing * 4f, -22f), FxKind.Blood);
                if (killed)
                {
                    OnHostileKilled(hostile, attacker);
                }
                else
                {
                    BroadcastSound("hostilegrunt", zone, hostile.Position);
                }

                end = hostile.Position + new Vector2(0f, -22f);
            }
        }

        if ((end.X - muzzle.X) * facing < 0f)
        {
            end = muzzle;
        }

        if (hits.Count > 0)
        {
            HostGrantXp(attacker, SkillKind.Marksmanship, SkillRules.ShotXp * hits.Count);
            for (int i = 0; i < hits.Count; i++)
            {
                bool recovered = RangedRules.Recovered(spec.Ammo, SkillRules.RecoveryBonus(marksmanship), spawnRandom.Float());
                if (recovered)
                {
                    SendGrant(attacker, spec.Ammo, 1);
                    CountLiving("recovered");
                }

                if (RangedRules.RecoveryChance(spec.Ammo) > 0f)
                {
                    BroadcastFx(zone, end + new Vector2(facing * (i * 4f), 12f + (i * 2f)), recovered ? FxKind.AmmoKept : FxKind.AmmoLost);
                }
            }
        }

        BroadcastShot(attacker, zone, muzzle, end, spec.Id);
        float stop = hits.Count > spec.Pierce ? hits.Max(h => h.Ahead) + 24f : range;
        ShootHazards(attacker, zone, position, right, spec, stop);
        float radius = RangedRules.LureRadius(ModRules.ShotNoise(spec, mods)) * WeatherRules.NoiseFactor(eventKind);
        if (radius > 0f)
        {
            LureZombies(zone, position, radius, position, RangedRules.LureSeconds);
            LoudNoise(zone, position, radius);
        }

        return hits.Count;
    }

    /// <summary>Gets a number that goes up with every shot fired in the zone of the local player, which the street birds watch to break cover.</summary>
    public int ShotStamp { get; private set; }

    /// <summary>Gets where the muzzle of the last shot in the zone of the local player was.</summary>
    public Vector2 LastShotAt { get; private set; }

    private void BroadcastShot(int shooter, int zone, Vector2 from, Vector2 to, string weaponId)
    {
        SpawnShotLocal(shooter, zone, from, to, weaponId, false);
        if (HasPeers)
        {
            Rpc(nameof(RpcShotFx), shooter, zone, from, to, weaponId);
        }
    }

    // The shooter's own machine shows the flash, casing and sound the moment the trigger is pulled (immediate); the host's broadcast brings the tracer to everyone, and the rest of the shot to everyone else.
    private void SpawnShotLocal(int shooter, int zone, Vector2 from, Vector2? tracerEnd, string weaponId, bool immediate)
    {
        if (Local == null || zone != Local.Zone || RangedRules.Of(weaponId) is not { } spec)
        {
            return;
        }

        ShotStamp++;
        LastShotAt = from;
        bool shooterFx = immediate || shooter != Local.PeerId;
        if (shooterFx)
        {
            PlaySound(spec.Sound, from, zone, spec.Silent ? 0.7f : 1f);
        }

        float facing = tracerEnd is { } end ? (end.X >= from.X ? 1f : -1f) : (Local.FacingRight ? 1f : -1f);
        bool flash = shooterFx && !spec.Silent && spec.Id != "nailgun";
        if (tracerEnd == null && !flash)
        {
            return;
        }

        EntityParent(zone).AddChild(new ShotEffect(from, tracerEnd, facing, flash, flash, weaponId is "shotgun" or "sawedoff", weaponId is "crossbow" or "pistolcrossbow" or "bow" or "compoundbow" or "nailgun", from.Y + 31f));
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcShoot(int zone, Vector2 position, bool right, string item)
    {
        if (IsHost && built)
        {
            HostResolveShot(Multiplayer.GetRemoteSenderId(), zone, position, right, item);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Unreliable)]
    private void RpcShotFx(int shooter, int zone, Vector2 from, Vector2 to, string weaponId)
    {
        if (built)
        {
            SpawnShotLocal(shooter, zone, from, to, weaponId, false);
        }
    }
}
