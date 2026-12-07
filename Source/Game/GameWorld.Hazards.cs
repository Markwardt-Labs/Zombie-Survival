namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly List<HazardPatch> hazards = [];

    /// <summary>Gets how far the campaign has come in zombie terms: the number of revealed source groups.</summary>
    public int ZombieGroup => Campaign?.RevealedGroups() ?? 1;

    /// <summary>Leaves a patch of gas or fire on the ground for every player to see; the host also uses it to hurt players standing in it.</summary>
    public void SpawnHazard(HazardKind kind, int zone, Vector2 position)
    {
        int seed = spawnRandom.Int(1, 1000000);
        AddHazard(kind, zone, position, seed);
        if (HasPeers)
        {
            Rpc(nameof(RpcHazard), (int)kind, zone, position, seed);
        }
    }

    private void AddHazard(HazardKind kind, int zone, Vector2 position, int seed)
    {
        if (!IsHost && zone != Local.Zone)
        {
            return;
        }

        HazardPatch patch = new(kind, zone, position, seed);
        EntityParent(zone).AddChild(patch);
        if (IsHost)
        {
            hazards.Add(patch);
        }
    }

    private void TickHazards(float dt)
    {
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

        Local.Damage(damage);
        Hud.Flash(kind == (int)HazardKind.Gas ? new Color(0.3f, 0.7f, 0.1f, 0.3f) : new Color(1f, 0.4f, 0.05f, 0.3f));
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

        BroadcastSound("roar", source.Zone, source.Position);
        BroadcastFx(source.Zone, source.Position + new Vector2(0, -30), FxKind.Scare);
        return alerted;
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcHazard(int kind, int zone, Vector2 position, int seed)
    {
        if (built && Enum.IsDefined((HazardKind)(byte)kind) && zone >= 0 && zone < City.Zones.Count)
        {
            AddHazard((HazardKind)(byte)kind, zone, position, seed);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcPoison(float damage, int kind)
        => ApplyLocalPoison(damage, kind);

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcSlow(float seconds)
        => Local.Slow(seconds);
}
