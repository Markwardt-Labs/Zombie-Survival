namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly Dictionary<int, DefenderActor> defenders = [];

    private bool raidOnSent;

    private bool raidOnClient;

    private float raidStateTimer;

    private float defenderLookTimer;

    private float turretTimer;

    private float fenceTimer;

    private int defenderZone = -1;

    private int strikesShown;

    // The host's count of the blows of the defense, which picks the swing of every guard.
    private int defenseBlows;

    /// <summary>Gets the guards drawn in front of the base now, by roster id.</summary>
    public IReadOnlyDictionary<int, DefenderActor> Defenders => defenders;

    /// <summary>Gets whether a raid or the final raid is on, as far as this machine knows (the host knows by itself, others are told).</summary>
    public bool RaidVisible => FinalRaidActive || (IsHost ? RaidActive : raidOnClient);

    /// <summary>Returns the street zone and door position of the base front, or null without a base.</summary>
    public (int Zone, float DoorX)? BaseStreetFront
        => BaseFront() is { } front ? (front.Zone, front.DoorX) : null;

    /// <summary>Returns where the street front of the base is: its zone, door, ends and the muzzle of its turret, or null without a base.</summary>
    private (int Zone, float DoorX, float Left, float Right, Vector2 Muzzle)? BaseFront()
    {
        if (Campaign.Base < 0 || Campaign.Base >= City.Buildings.Count)
        {
            return null;
        }

        BuildingInfo building = City.Buildings[Campaign.Base];
        if (building.IsManor)
        {
            ManorGrounds manor = City.Manor;
            // The manor's turret stands on the house behind the wall, so from the street it fires over the gate.
            return (manor.StreetZone, manor.StreetGateX, manor.StreetGateX - 130f, manor.StreetGateX + 130f, new Vector2(manor.StreetGateX - 52f, CityMap.BaseY - 62f));
        }

        RoofLine roof = ArtLibrary.Facade(building).Painted.BaseRoof;
        float turretX = building.CenterX - (building.WallWidth * 0.26f);
        Texture2D turret = BaseMarkerArt.Get(MarkerPiece.Turret, true);
        float feet = RoofStand.Feet(roof, (int)MathF.Floor(turretX - building.CenterX + (roof.Width / 2)), turret.GetWidth(), turret.GetHeight());
        return (building.Street, building.DoorX, building.CenterX - (building.WallWidth / 2f), building.CenterX + (building.WallWidth / 2f), new Vector2(turretX + 15f, feet - 11f));
    }

    /// <summary>Keeps the guards standing in front of the base while a raid is on, and plays the turret and electric fence (every machine, each frame).</summary>
    private void UpdateDefenders(float dt)
    {
        if (IsHost)
        {
            TellRaidState(dt);
        }

        (int Zone, float DoorX, float Left, float Right, Vector2 Muzzle)? front = BaseFront();
        if (front is not { } place || !DefenderPlan.Visible(IsHost ? RaidActive : raidOnClient, FinalRaidActive, Local.Zone == place.Zone))
        {
            ClearDefenders();
            return;
        }

        SyncDefenders(place.Zone, place.DoorX);
        defenderLookTimer -= dt;
        if (defenderLookTimer <= 0f)
        {
            defenderLookTimer = 0.25f;
            ZombieActor? nearest = NearestRaider(place.Zone, place.DoorX);
            foreach (DefenderActor defender in defenders.Values)
            {
                defender.LookAt(nearest?.Position.X ?? WatchX(place.DoorX, defender.Position.X));
            }
        }

        TickDefenseVisuals(dt, place.Zone, place.DoorX, place.Left, place.Right, place.Muzzle);
    }

    // Before the raiders are in the street the guards face the side the torches come from.
    private float WatchX(float doorX, float own)
    {
        int side = RaidLook.Side(status.Raid, DayNumber, Seed);
        int dir = side == 2 ? (own < doorX ? -1 : 1) : (side == 0 ? -1 : 1);
        return doorX + (dir * 200f);
    }

    private void TellRaidState(float dt)
    {
        bool on = RaidActive;
        raidStateTimer -= dt;
        if (on != raidOnSent || (on && raidStateTimer <= 0f))
        {
            raidOnSent = on;
            raidStateTimer = 2f;
            if (HasPeers)
            {
                Rpc(nameof(RpcRaidState), on);
            }
        }
    }

    private void SyncDefenders(int zone, float doorX)
    {
        List<SurvivorMember> wanted = DefenderPlan.Select(Survivors.Members);
        if (defenderZone != zone)
        {
            ClearDefenders();
            defenderZone = zone;
        }

        foreach (int gone in defenders.Keys.Where(id => wanted.All(m => m.Id != id)).ToList())
        {
            defenders[gone].QueueFree();
            defenders.Remove(gone);
        }

        for (int i = 0; i < wanted.Count; i++)
        {
            Vector2 slot = DefenderPlan.Slot(i, wanted.Count, doorX, CityMap.BaseY);
            if (defenders.TryGetValue(wanted[i].Id, out DefenderActor? existing))
            {
                existing.Position = slot;
                continue;
            }

            DefenderActor defender = new(this, wanted[i], zone, slot);
            EntityParent(zone).AddChild(defender);
            defenders[wanted[i].Id] = defender;
            ZombieActor? nearest = NearestRaider(zone, doorX);
            defender.LookAt(nearest?.Position.X ?? slot.X + 100f);
        }
    }

    private void ClearDefenders()
    {
        foreach (DefenderActor defender in defenders.Values)
        {
            defender.QueueFree();
        }

        defenders.Clear();
        defenderZone = -1;
    }

    private ZombieActor? NearestRaider(int zone, float x)
        => Zombies.Values.Where(z => z.Zone == zone && z.Alive && z.State != ZombieState.Dormant).OrderBy(z => Math.Abs(z.Position.X - x)).FirstOrDefault();

    /// <summary>Plays the idle turret and fence of the base against the nearest raider, between the blows the host reports.</summary>
    private void TickDefenseVisuals(float dt, int zone, float doorX, float left, float right, Vector2 muzzle)
    {
        turretTimer -= dt;
        fenceTimer -= dt;
        if (turretTimer <= 0f && Campaign.HasProject(BaseProjects.Turret))
        {
            turretTimer = 1.1f;
            ZombieActor? target = NearestRaider(zone, doorX);
            if (target != null && Math.Abs(target.Position.X - doorX) < 900f)
            {
                FireTurret(zone, target.Position, muzzle);
            }
        }

        if (fenceTimer <= 0f && Campaign.HasProject(BaseProjects.ElectricFence) && FenceHasPower)
        {
            fenceTimer = 0.3f;
            ZombieActor? target = Zombies.Values.Where(z => z.Zone == zone && z.Alive && z.Position.X > left - 70f && z.Position.X < right + 70f).OrderBy(z => Math.Abs(z.Position.Y - FenceY)).FirstOrDefault();
            if (target != null && Math.Abs(target.Position.Y - FenceY) < 70f)
            {
                SparkFence(zone, Math.Clamp(target.Position.X, left + 10f, right - 10f));
            }
        }
    }

    private static float FenceY => CityMap.BaseY + 41f;

    private void SparkFence(int zone, float x)
    {
        Node2D parent = EntityParent(zone);
        Vector2 foot = new(x, FenceY);
        parent.AddChild(new DefenderEffect(DefenderEffectKind.Arc, foot + new Vector2(-6f, -4f), foot + new Vector2(8f, -22f)));
        parent.AddChild(new DefenderEffect(DefenderEffectKind.Arc, foot + new Vector2(10f, -4f), foot + new Vector2(-4f, -18f)));
        SpawnFxLocal(zone, foot + new Vector2(0f, -12f), FxKind.Spark);
    }

    private void FireTurret(int zone, Vector2 target, Vector2 muzzle)
    {
        Node2D parent = EntityParent(zone);
        parent.AddChild(new DefenderEffect(DefenderEffectKind.Flash, muzzle, muzzle));
        parent.AddChild(new DefenderEffect(DefenderEffectKind.Tracer, muzzle, target + new Vector2(0f, -14f)));
    }

    /// <summary>Plays the guards, the turret and the fence landing a blow on a raider at a place (every machine).</summary>
    private void PlayDefenderStrike(int zone, Vector2 target, int blow)
    {
        if (zone != Local.Zone || BaseFront() is not { } front)
        {
            return;
        }

        strikesShown++;
        Node2D parent = EntityParent(zone);
        Vector2 chest = target + new Vector2(0f, -14f);
        List<DefenderActor> guards = [.. defenders.Values.OrderBy(d => d.Id)];
        foreach (int index in DefenderPlan.Nearest(guards.Select(d => d.Position.X).ToList(), target.X, 2))
        {
            DefenderActor guard = guards[index];
            bool melee = DefenderPlan.IsMelee(guard.Position.DistanceTo(target));
            guard.Strike(target.X, !melee, blow);
            float side = target.X >= guard.Position.X ? 1f : -1f;
            if (melee)
            {
                parent.AddChild(new DefenderEffect(DefenderEffectKind.Slash, chest, chest + new Vector2(side, 0f)));
            }
            else
            {
                Vector2 muzzle = guard.Position + DefenderPlan.Muzzle(side);
                parent.AddChild(new DefenderEffect(DefenderEffectKind.Flash, muzzle, muzzle));
                parent.AddChild(new DefenderEffect(DefenderEffectKind.Tracer, muzzle, chest));
            }
        }

        SpawnFxLocal(zone, chest, FxKind.Blood);
        if (Campaign.HasProject(BaseProjects.Turret))
        {
            FireTurret(zone, target, front.Muzzle);
        }

        if (Campaign.HasProject(BaseProjects.ElectricFence) && FenceHasPower && Math.Abs(target.X - front.DoorX) < ((front.Right - front.Left) / 2f) + 120f)
        {
            SparkFence(zone, Math.Clamp(target.X, front.Left + 10f, front.Right - 10f));
        }
    }

    /// <summary>Lets the defense kill a raider the way a blow would, so it falls with its death animation and leaves a corpse, and shows the blow everywhere (host only).</summary>
    private void DefenderKill(ZombieActor zombie)
    {
        int blow = defenseBlows++;
        PlayDefenderStrike(zombie.Zone, zombie.Position, blow);
        if (HasPeers)
        {
            Rpc(nameof(RpcDefenderStrike), zombie.Zone, zombie.Position, blow);
        }

        if (zombie.TakeHit(10000f, Vector2.Zero, -1))
        {
            OnZombieKilled(zombie);
        }
        else if (zombie.Alive)
        {
            RemoveZombie(zombie);
        }
    }

    /// <summary>Returns how far a raider stands from the base door, for picking the nearest ones first (host only).</summary>
    private float RaiderDistance(int id)
        => Zombies.TryGetValue(id, out ZombieActor? zombie) && BaseFront() is { } front ? Math.Abs(zombie.Position.X - front.DoorX) : float.MaxValue;

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcRaidState(bool on)
    {
        if (built && !IsHost)
        {
            raidOnClient = on;
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Unreliable)]
    private void RpcDefenderStrike(int zone, Vector2 position, int blow)
    {
        if (built && !IsHost)
        {
            PlayDefenderStrike(zone, position, blow);
        }
    }
}
