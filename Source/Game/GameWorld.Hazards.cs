namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly List<HazardPatch> hazards = [];

    // The puddles and clouds a client was told of in zones it did not look at, drawn when it gets there.
    private readonly List<(HazardKind Kind, int Zone, Vector2 Position, int Seed, double Born)> unseenHazards = [];

    private float filterLeft;

    private readonly Dictionary<int, (float Left, float Tick, float Rate)> poisoned = [];

    /// <summary>Gets how far the campaign has come in zombie terms: the number of revealed source groups.</summary>
    public int ZombieGroup => DebugGroup ?? Campaign?.RevealedGroups() ?? 1;

    /// <summary>Leaves a patch of gas or fire on the ground for every player to see; the host also uses it to hurt players standing in it.</summary>
    public void SpawnHazard(HazardKind kind, int zone, Vector2 position)
    {
        int seed = spawnRandom.Int(1, 1000000);
        AddHazard(kind, zone, position, seed);
        if (HasPeers)
        {
            Rpc(nameof(RpcHazard), (int)kind, zone, position, seed, 0f);
        }
    }

    private void AddHazard(HazardKind kind, int zone, Vector2 position, int seed, float age = 0f)
    {
        if (age >= HazardPatch.LifeOf(kind))
        {
            return;
        }

        if (!IsHost && zone != Local.Zone)
        {
            unseenHazards.Add((kind, zone, position, seed, playTime - age));
            return;
        }

        HazardPatch patch = new(kind, zone, position, seed, age);
        EntityParent(zone).AddChild(patch);
        if (IsHost)
        {
            hazards.Add(patch);
        }
    }

    private void SyncHazardVisuals()
    {
        for (int i = unseenHazards.Count - 1; i >= 0; i--)
        {
            (HazardKind kind, int zone, Vector2 position, int seed, double born) = unseenHazards[i];
            float age = (float)(playTime - born);
            if (age >= HazardPatch.LifeOf(kind) || zone == Local.Zone)
            {
                unseenHazards.RemoveAt(i);
                if (zone == Local.Zone)
                {
                    AddHazard(kind, zone, position, seed, age);
                }
            }
        }
    }

    /// <summary>Poisons a player: they take some damage every second for some seconds, a new dose replacing a weaker one that is still working. The host runs it for every player.</summary>
    public void PoisonPlayer(PlayerActor player, float perSecond, float seconds)
    {
        if (poisoned.TryGetValue(player.PeerId, out (float Left, float Tick, float Rate) current) && current.Left * current.Rate > seconds * perSecond)
        {
            return;
        }

        poisoned[player.PeerId] = (seconds, 0f, perSecond);
    }

    private void TickPoison(float dt)
    {
        foreach (int peer in poisoned.Keys.ToList())
        {
            (float left, float tick, float rate) = poisoned[peer];
            PlayerActor? player = GetPlayer(peer);
            left -= dt;
            tick -= dt;
            if (player == null || player.Dead || left <= 0f)
            {
                poisoned.Remove(peer);
                continue;
            }

            if (tick <= 0f)
            {
                tick = 1f;
                HurtOverTime(player, rate, HazardKind.Gas);
            }

            poisoned[peer] = (left, tick, rate);
        }
    }

    private void TickHazards(float dt)
    {
        TickPoison(dt);
        hazards.RemoveAll(h => !IsInstanceValid(h));
        foreach (HazardPatch patch in hazards)
        {
            if (!patch.Advance(dt))
            {
                continue;
            }

            foreach (PlayerActor player in Players.Values)
            {
                if (!player.Dead && player.Zone == patch.Zone && patch.Contains(player.Position))
                {
                    HurtOverTime(player, HazardPatch.DamageOf(patch.Kind), patch.Kind);
                }
            }
        }
    }

    private void HurtOverTime(PlayerActor player, float damage, HazardKind kind)
    {
        if (player.IsLocal)
        {
            ApplyLocalPoison(damage, (int)kind);
        }
        else
        {
            RpcId(player.PeerId, nameof(RpcPoison), damage, (int)kind);
        }
    }

    private void ApplyLocalPoison(float damage, int kind)
    {
        if (Local.Dead)
        {
            return;
        }

        List<string?> worn = Local.Bag.Worn.Select(w => w?.Id).ToList();
        float protection = GearRules.GasProtection(worn, kind == (int)HazardKind.Gas, kind == (int)HazardKind.Fire);
        Local.Damage(damage * (1f - protection));
        filterLeft = GearRules.GasProtection(worn, kind == (int)HazardKind.Gas) > 0f ? 1.6f : 0f;
        float strength = 1f - (protection * 1.2f);
        Hud.Flash(kind is (int)HazardKind.Gas or (int)HazardKind.Acid ? new Color(0.3f, 0.7f, 0.1f, 0.3f * strength) : new Color(1f, 0.4f, 0.05f, 0.3f * strength));
        PlaySound("hurt", Local.Position, Local.Zone, 0.5f);
    }

    /// <summary>Slows a player down for some seconds, wherever their machine is.</summary>
    public void SlowPlayer(PlayerActor player, float seconds)
    {
        if (player.IsLocal)
        {
            Local.Slow(seconds);
        }
        else
        {
            RpcId(player.PeerId, nameof(RpcSlow), seconds);
        }
    }

    /// <summary>A spitter's glob lands: the sound goes out and a puddle of acid is left where the target stood.</summary>
    public void SpitAcid(ZombieActor spitter, Vector2 target)
    {
        BroadcastSound("spit", spitter.Zone, spitter.Position);
        SpawnHazard(HazardKind.Acid, spitter.Zone, target);
        BroadcastSound("acid", spitter.Zone, target);
    }

    /// <summary>Calls every zombie close to a screamer to hunt a player; returns how many it called.</summary>
    public int AlertZombies(ZombieActor source, int peer, float radius)
    {
        int alerted = 0;
        foreach (ZombieActor zombie in ZombiesInZone(source.Zone))
        {
            if (zombie != source && zombie.Alive && zombie.State != ZombieState.Dormant && zombie.Position.DistanceTo(source.Position) <= radius)
            {
                zombie.Alert(peer);
                alerted++;
            }
        }

        BroadcastSound(source.Kind == ZombieKind.Howler ? "howl" : "scream", source.Zone, source.Position);
        BroadcastFx(source.Zone, source.Position + new Vector2(0, -30), FxKind.Scare);
        return alerted;
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcHazard(int kind, int zone, Vector2 position, int seed, float age)
    {
        if (built && Enum.IsDefined((HazardKind)(byte)kind) && zone >= 0 && zone < City.Zones.Count)
        {
            AddHazard((HazardKind)(byte)kind, zone, position, seed, age);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcPoison(float damage, int kind)
        => ApplyLocalPoison(damage, kind);

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcSlow(float seconds)
        => Local.Slow(seconds);
}
