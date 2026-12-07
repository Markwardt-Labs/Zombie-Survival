namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly Dictionary<int, float> hurtCooldowns = [];

    private readonly HashSet<int> spawnedBuildings = [];

    private readonly HashSet<int> clearedBuildings = [];

    private readonly SeededRandom spawnRandom = new(System.Environment.TickCount);

    private PacingDirector director = new(1);

    private int nextZombieId = 1;

    private int hordeQueue;

    private float hordeSpawnTimer;

    private float snapshotTimer;

    private float playersTimer;

    private float saveTimer = 90f;

    private float despawnTimer;

    private int kills;

    /// <summary>Gets the current stage of the pacing cycle.</summary>
    public DirectorPhase Phase { get; private set; } = DirectorPhase.Grace;

    /// <summary>Gets how many horde zombies are still alive.</summary>
    public int HordeAlive => Zombies.Values.Count(z => z.Horde && z.Alive);

    private void HostTick(float dt)
    {
        zoneZombies.Clear();
        foreach (ZombieActor zombie in Zombies.Values)
        {
            if (!zoneZombies.TryGetValue(zombie.Zone, out List<ZombieActor>? list))
            {
                list = [];
                zoneZombies[zombie.Zone] = list;
            }

            list.Add(zombie);
        }

        foreach (ZombieActor zombie in Zombies.Values.ToList())
        {
            zombie.HostThink(dt);
            if (zombie.State == ZombieState.Dead && zombie.DeadAge > 40f)
            {
                RemoveZombie(zombie);
            }
        }

        foreach (int peer in hurtCooldowns.Keys.ToList())
        {
            hurtCooldowns[peer] = Math.Max(0, hurtCooldowns[peer] - dt);
        }

        HandleDirector(dt);
        despawnTimer -= dt;
        if (despawnTimer <= 0f)
        {
            despawnTimer = 3f;
            DespawnFar();
        }

        snapshotTimer -= dt;
        if (snapshotTimer <= 0f && HasPeers)
        {
            snapshotTimer = 1f / 15f;
            SendZombieSnapshot();
        }

        saveTimer -= dt;
        if (saveTimer <= 0f)
        {
            saveTimer = 90f;
            SaveGame();
        }
    }

    private void HandleDirector(float dt)
    {
        int outdoors = Players.Values.Count(p => p.Zone == 0 && !p.Dead);
        List<DirectorEvent> events = director.Update(dt, HordeAlive, outdoors, Players.Count);
        foreach (DirectorEvent directorEvent in events)
        {
            switch (directorEvent.Kind)
            {
                case DirectorEventKind.PhaseChanged:
                    Phase = (DirectorPhase)directorEvent.Count;
                    BroadcastPhase();
                    break;
                case DirectorEventKind.SpawnSkirmish:
                    SpawnSkirmish(directorEvent.Count);
                    break;
                case DirectorEventKind.Scream:
                    BroadcastScream();
                    break;
                case DirectorEventKind.SpawnHorde:
                    hordeQueue = directorEvent.Count;
                    break;
                case DirectorEventKind.HordeEnded:
                    foreach (ZombieActor zombie in Zombies.Values.Where(z => z.Horde))
                    {
                        zombie.Horde = false;
                        zombie.Aggro = false;
                    }

                    BroadcastNotice("The horde disperses");
                    break;
            }
        }

        if (hordeQueue > 0)
        {
            hordeSpawnTimer -= dt;
            if (hordeSpawnTimer <= 0f)
            {
                hordeSpawnTimer = 0.28f;
                for (int i = 0; i < 2 && hordeQueue > 0; i++)
                {
                    hordeQueue--;
                    SpawnHordeZombie();
                }
            }
        }
    }

    private ZombieKind RollKind(float runner, float brute)
    {
        float roll = spawnRandom.Float();
        return roll < brute ? ZombieKind.Brute : roll < brute + runner ? ZombieKind.Runner : ZombieKind.Walker;
    }

    private void SpawnSkirmish(int count)
    {
        PlayerActor[] targets = Players.Values.Where(p => p.Zone == 0 && !p.Dead).ToArray();
        if (targets.Length == 0 || Zombies.Count(z => z.Value.Zone == 0 && z.Value.Alive) > 70)
        {
            return;
        }

        PlayerActor anchor = spawnRandom.Pick(targets);
        for (int i = 0; i < count; i++)
        {
            Vector2? point = City.FindStreetPoint(spawnRandom, anchor.Position, 340, 520);
            if (point == null)
            {
                continue;
            }

            ZombieActor zombie = SpawnZombie(RollKind(0.18f, 0.03f), 0, point.Value, true);
            zombie.Aggro = true;
        }
    }

    private void SpawnHordeZombie()
    {
        PlayerActor[] targets = Players.Values.Where(p => !p.Dead).ToArray();
        if (targets.Length == 0)
        {
            return;
        }

        PlayerActor anchor = spawnRandom.Pick(targets);
        Vector2 around = anchor.Zone == 0 ? anchor.Position : City.Buildings[anchor.Zone - 1].DoorPosition;
        Vector2? point = City.FindStreetPoint(spawnRandom, around, 480, 900);
        if (point == null)
        {
            return;
        }

        ZombieActor zombie = SpawnZombie(RollKind(0.22f, 0.07f), 0, point.Value, true);
        zombie.Aggro = true;
        zombie.Horde = true;
    }

    /// <summary>Creates a zombie on the host.</summary>
    public ZombieActor SpawnZombie(ZombieKind kind, int zone, Vector2 position, bool awake)
    {
        int id = nextZombieId++;
        ZombieActor zombie = new(this, id, kind, SeededRandom.From(id, 4).Int(0, 5), zone, false) { Position = position };
        Zombies[id] = zombie;
        EntityParent(zone).AddChild(zombie);
        zombie.Position = position;
        _ = awake;
        return zombie;
    }

    private void RemoveZombie(ZombieActor zombie)
    {
        Zombies.Remove(zombie.Id);
        zombie.QueueFree();
    }

    private void DespawnFar()
    {
        foreach (ZombieActor zombie in Zombies.Values.ToList())
        {
            if (zombie.Zone != 0 || zombie.Horde || zombie.Aggro || zombie.State == ZombieState.Dormant)
            {
                continue;
            }

            bool near = Players.Values.Any(p => p.Zone == 0 && p.Position.DistanceTo(zombie.Position) < 1100f);
            if (!near)
            {
                RemoveZombie(zombie);
            }
        }

        foreach (ZombieActor zombie in Zombies.Values.ToList())
        {
            if (zombie.Zone == 0 && zombie.Aggro && !zombie.Horde && zombie.State == ZombieState.Wander)
            {
                zombie.Aggro = false;
            }
        }
    }

    /// <summary>Places the zombies of a building the first time someone goes inside.</summary>
    public void HostEnsureSpawned(BuildingInfo building)
    {
        if (building.IsManor || !spawnedBuildings.Add(building.Id) || clearedBuildings.Contains(building.Id))
        {
            return;
        }

        InteriorLayout layout = Interior(building);
        SeededRandom random = spawnRandom;
        int count = building.Infestation switch
        {
            Infestation.Few => random.Int(2, 5),
            Infestation.Hidden => random.Int(2, 5),
            Infestation.Horde => Math.Clamp(layout.Width / 38, 11, 20),
            _ => 0,
        };
        List<PlacedProp> hiding = layout.Props.Where(p => p.Def.Hiding).ToList();
        random.Shuffle(hiding);
        for (int i = 0; i < count; i++)
        {
            float roll = random.Float();
            ZombieKind kind = building.Infestation == Infestation.Horde && i == 0 && random.Chance(0.35f)
                ? ZombieKind.Brute
                : roll < 0.15f ? ZombieKind.Runner : ZombieKind.Walker;
            Vector2? point = null;
            for (int attempt = 0; attempt < 30 && point == null; attempt++)
            {
                Vector2? candidate = layout.FreePoint(random, 0, layout.Width);
                if (candidate != null && Math.Abs(candidate.Value.X - layout.DoorX) > 140)
                {
                    point = candidate;
                }
            }

            if (point == null)
            {
                continue;
            }

            ZombieActor zombie = SpawnZombie(kind, building.Zone, point.Value, true);
            zombie.HomeBuilding = building.Id;
            if (building.Infestation == Infestation.Hidden && i < Math.Max(2, count - 1))
            {
                if (hiding.Count > 0)
                {
                    PlacedProp prop = hiding[i % hiding.Count];
                    zombie.Position = new Vector2(prop.X, Math.Min(prop.FootY + 6, InteriorLayout.FloorTop + InteriorLayout.FloorDepth - 8));
                    zombie.HidingProp = prop.Index;
                    zombie.MakeDormant(true);
                }
                else
                {
                    zombie.MakeDormant(false);
                }
            }
        }
    }

    /// <summary>Called when a zombie springs out at a player.</summary>
    public void OnAmbush(ZombieActor zombie, PlayerActor player)
        => BroadcastFx(zombie.Zone, zombie.Position, FxKind.Scare);

    /// <summary>Moves a zombie from one zone to another through a door.</summary>
    public void ZombieEnter(ZombieActor zombie, int zone, Vector2 position)
    {
        MoveActor(zombie, zone, position);
        if (zone != 0)
        {
            zombie.HomeBuilding = -1;
        }
    }

    /// <summary>Wakes the hidden zombies of a searched piece of furniture.</summary>
    public void HostSearchTriggers(BuildingInfo building, ContainerInfo container, int peer)
    {
        foreach (ZombieActor zombie in Zombies.Values.Where(z => z.Zone == building.Zone && z.State == ZombieState.Dormant && z.HidingProp == container.PropIndex).ToList())
        {
            zombie.Wake();
            zombie.AssignTarget(peer);
            BroadcastFx(zombie.Zone, zombie.Position, FxKind.Scare);
        }
    }

    /// <summary>Resolves a melee swing on the host.</summary>
    public int HostResolveAttack(int attacker, int zone, Vector2 position, bool right, string itemId)
    {
        ItemDef? def = itemId.Length > 0 && ItemCatalog.Exists(itemId) ? ItemCatalog.Get(itemId) : null;
        float damage = def?.Damage ?? 5f;
        float reach = def?.Reach ?? 20f;
        float knock = def?.Knockback ?? 25f;
        int maxHits = def?.Style is WeaponStyle.FireAxe or WeaponStyle.Machete or WeaponStyle.Bat or WeaponStyle.HockeyStick ? 3 : 2;
        float facing = right ? 1f : -1f;
        int hits = 0;
        foreach (ZombieActor zombie in ZombieList(zone).Where(z => z.Targetable).OrderBy(z => z.Position.DistanceTo(position)).ToList())
        {
            float dx = (zombie.Position.X - position.X) * facing;
            float dy = Math.Abs(zombie.Position.Y - position.Y);
            if (dx < -10f || dx > reach + 8f || dy > 18f)
            {
                continue;
            }

            float dealt = damage * spawnRandom.Range(0.85f, 1.2f);
            bool killed = zombie.TakeHit(dealt, new Vector2(facing * knock, 0), attacker);
            hits++;
            BroadcastFx(zone, zombie.Position + new Vector2(-facing * 4, -22), FxKind.Blood);
            if (killed)
            {
                OnZombieKilled(zombie);
            }

            if (hits >= maxHits)
            {
                break;
            }
        }

        return hits;
    }

    private void OnZombieKilled(ZombieActor zombie)
    {
        kills++;
        BroadcastSound("die", zombie.Zone, zombie.Position);
        if (zombie.HomeBuilding >= 0 && !Zombies.Values.Any(z => z.HomeBuilding == zombie.HomeBuilding && z.Alive))
        {
            clearedBuildings.Add(zombie.HomeBuilding);
        }
    }

    /// <summary>Called on the swinging machine when the blow of a local attack lands.</summary>
    public void OnLocalAttackHit(PlayerActor player)
    {
        string item = player.Bag.Equipped?.Id ?? string.Empty;
        ItemDef? def = player.Bag.Equipped?.Def;
        float reach = def?.Reach ?? 20f;
        float facing = player.FacingRight ? 1f : -1f;
        bool willHit = Zombies.Values.Any(z => z.Zone == player.Zone && z.Targetable && z.Visible && (z.Position.X - player.Position.X) * facing is > -10f && (z.Position.X - player.Position.X) * facing < reach + 8f && Math.Abs(z.Position.Y - player.Position.Y) < 18f);
        if (IsHost)
        {
            HostResolveAttack(player.PeerId, player.Zone, player.Position, player.FacingRight, item);
        }
        else
        {
            RpcId(1, nameof(RpcAttack), player.Zone, player.Position, player.FacingRight, item);
        }

        if (willHit)
        {
            PlaySound("hit", player.Position, player.Zone);
            if (player.Bag.Wear(1))
            {
                Notice("Your weapon broke");
                PlaySound("break", player.Position, player.Zone);
            }

            BagChanged();
        }
    }

    /// <summary>Hurts a player, wherever their machine is.</summary>
    public void HurtPlayer(PlayerActor player, float damage, float directionX)
    {
        if (hurtCooldowns.GetValueOrDefault(player.PeerId) > 0f)
        {
            return;
        }

        hurtCooldowns[player.PeerId] = 0.5f;
        if (player.IsLocal)
        {
            ApplyLocalHurt(damage, directionX);
        }
        else
        {
            RpcId(player.PeerId, nameof(RpcHurt), damage, directionX);
        }
    }

    private void ApplyLocalHurt(float damage, float directionX)
    {
        if (Local.Dead)
        {
            return;
        }

        Local.Hurt(damage, directionX);
        Hud.Flash(new Color(0.8f, 0.05f, 0.05f, 0.35f));
        PlaySound("hurt", Local.Position, Local.Zone, 0.8f);
        Shake(2.2f, 0.2f);
    }

    /// <summary>Applies damage to a door on the host.</summary>
    public void BashDoor(int buildingId, float damage, Vector2 position)
    {
        DoorState door = Door(buildingId);
        BuildingInfo building = City.Buildings[buildingId];
        bool broke = door.Hit(damage);
        BroadcastDoor(buildingId);
        BroadcastSound("bash", 0, position);
        BroadcastFx(0, building.DoorPosition + new Vector2(0, -16), FxKind.Wood);
        if (broke)
        {
            BroadcastSound("crash", 0, position);
            BroadcastNotice($"The door of {(building.Name.Length > 0 ? building.Name : "a building")} was broken");
        }
    }

    /// <summary>Applies damage to the manor gate on the host.</summary>
    public void BashGate(float damage, Vector2 position)
    {
        bool broke = Manor.HitGate(damage);
        BroadcastSound("bash", 0, position);
        if (Manor.WallLevel >= 1)
        {
            ZombieActor? nearest = Zombies.Values.Where(z => z.Zone == 0 && z.Targetable).OrderBy(z => z.Position.DistanceTo(position)).FirstOrDefault();
            if (nearest != null && nearest.Position.DistanceTo(position) < 20f && nearest.TakeHit(6f, Vector2.Zero, -1))
            {
                OnZombieKilled(nearest);
            }
        }

        gateDirty = true;
        if (broke)
        {
            BroadcastSound("crash", 0, position);
            BroadcastNotice("The manor gate has fallen");
            BroadcastManor();
        }
    }

    private bool gateDirty;

    private byte[] EncodeZombies()
    {
        using MemoryStream stream = new();
        using BinaryWriter writer = new(stream);
        ZombieActor[] visible = Zombies.Values.Where(z => !z.InHiding).ToArray();
        writer.Write((short)visible.Length);
        foreach (ZombieActor zombie in visible)
        {
            writer.Write(zombie.Id);
            writer.Write((byte)zombie.Kind);
            writer.Write((byte)zombie.Variant);
            writer.Write((short)zombie.Zone);
            writer.Write(zombie.Position.X);
            writer.Write(zombie.Position.Y);
            writer.Write((byte)zombie.State);
            writer.Write(zombie.FacingRight);
            writer.Write((byte)Math.Clamp((int)(zombie.Health / zombie.MaxHealth * 255f), 0, 255));
        }

        return stream.ToArray();
    }

    private void DecodeZombies(byte[] data)
    {
        using MemoryStream stream = new(data);
        using BinaryReader reader = new(stream);
        int count = reader.ReadInt16();
        HashSet<int> seen = [];
        for (int i = 0; i < count; i++)
        {
            int id = reader.ReadInt32();
            ZombieKind kind = (ZombieKind)reader.ReadByte();
            int variant = reader.ReadByte();
            int zone = reader.ReadInt16();
            Vector2 position = new(reader.ReadSingle(), reader.ReadSingle());
            ZombieState state = (ZombieState)reader.ReadByte();
            bool right = reader.ReadBoolean();
            float health = reader.ReadByte() / 255f;
            seen.Add(id);
            if (zone < 0 || zone > City.Buildings.Count)
            {
                continue;
            }

            if (!Zombies.TryGetValue(id, out ZombieActor? zombie))
            {
                zombie = new ZombieActor(this, id, kind, variant, zone, true) { Position = position };
                Zombies[id] = zombie;
                EntityParent(zone).AddChild(zombie);
                zombie.Position = position;
            }

            zombie.ApplySnapshot(position, zone, state, right, health);
        }

        foreach (ZombieActor gone in Zombies.Values.Where(z => !seen.Contains(z.Id)).ToList())
        {
            RemoveZombie(gone);
        }
    }

    private void SpawnFxLocal(int zone, Vector2 position, FxKind kind)
    {
        if (zone != Local.Zone && kind != FxKind.Scare)
        {
            return;
        }

        if (zone != Local.Zone)
        {
            return;
        }

        if (kind == FxKind.Scare)
        {
            Shake(3.5f, 0.3f);
            PlaySound("scare", position, zone, 1f);
            Hud.Flash(new Color(1f, 1f, 1f, 0.18f));
            return;
        }

        BurstEffect burst = new(kind, new SeededRandom(System.Environment.TickCount + (int)position.X)) { Position = position };
        EntityParent(zone).AddChild(burst);
    }
}
