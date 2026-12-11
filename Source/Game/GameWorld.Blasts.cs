namespace Markwardt.ZombieSurvival;

public sealed partial class GameWorld
{
    private readonly Dictionary<GroundPatch, int> bombOwners = [];

    // A flash dazes every zombie and hostile survivor close to it: they reel where they stand, and the dead forget who they were after (host only).
    private void HostFlashbang(int zone, Vector2 point)
    {
        ShowBlast(zone, point, true);
        if (HasPeers)
        {
            Rpc(nameof(RpcBlast), zone, point, true);
        }

        BroadcastSound("flashbang", zone, point);
        LureZombies(zone, point, GadgetRules.FlashNoise, point, GadgetRules.FirecrackerSeconds);
        LoudNoise(zone, point, GadgetRules.FlashNoise);
        foreach (ZombieActor zombie in ZombiesInZone(zone).Where(z => z.Position.DistanceTo(point) <= GadgetRules.FlashRadius).ToList())
        {
            float seconds = GadgetRules.StunSeconds(zombie.Kind, zombie.Elite);
            if (seconds > 0f && zombie.Alive && zombie.State is not (ZombieState.Dormant or ZombieState.Rising))
            {
                zombie.Daze(seconds);
                CountLiving("dazed");
            }
        }

        foreach (HostileActor hostile in HostilesInZone(zone).Where(h => h.Alive && h.Position.DistanceTo(point) <= GadgetRules.FlashRadius).ToList())
        {
            hostile.Daze(GadgetRules.DazeSeconds(hostile.Kind), true);
        }
    }

    // A pipe bomb comes to rest and sputters: wanderers walk up to the hiss before it goes off (host only).
    private void HostDropBomb(int zone, Vector2 point, int owner)
    {
        AddPatch(zone, point, GadgetRules.ThrowPipeBomb, GadgetRules.FuseSeconds, GadgetRules.FuseSeconds);
        bombOwners[patches[^1]] = owner;
        if (HasPeers)
        {
            Rpc(nameof(RpcPatch), zone, point, GadgetRules.ThrowPipeBomb, GadgetRules.FuseSeconds, GadgetRules.FuseSeconds);
        }

        BroadcastSound("fuse", zone, point);
        LureZombies(zone, point, GadgetRules.FuseRadius, point, GadgetRules.FuseSeconds + 1f);
    }

    // Like every trap and thrown thing of the players, the blast spares players, their party and their dogs (host only).
    private void HostExplode(GroundPatch bomb)
    {
        int owner = bombOwners.Remove(bomb, out int thrower) && GetPlayer(thrower) != null ? thrower : -1;
        ShowBlast(bomb.Zone, bomb.Position, false);
        if (HasPeers)
        {
            Rpc(nameof(RpcBlast), bomb.Zone, bomb.Position, false);
        }

        BroadcastSound("explosion", bomb.Zone, bomb.Position);
        LandOnHazards(bomb.Zone, bomb.Position, GadgetRules.ThrowMolotov);
        foreach (ZombieActor zombie in ZombiesInZone(bomb.Zone).ToList())
        {
            Vector2 away = zombie.Position - bomb.Position;
            float damage = GadgetRules.BlastAt(away.Length());
            if (damage > 0f && zombie.TakeHit(damage, new Vector2(away.X >= 0f ? 220f : -220f, 0f), owner))
            {
                CountLiving("bombkills");
                OnZombieKilled(zombie);
            }
        }

        foreach (HostileActor hostile in HostilesInZone(bomb.Zone).Where(h => h.Alive && Hostiles.ContainsKey(h.Id) && h.Position.DistanceTo(bomb.Position) <= GadgetRules.BlastRadius).ToList())
        {
            if (hostile.TakeHit(GadgetRules.BlastAt(hostile.Position.DistanceTo(bomb.Position)), new Vector2(hostile.Position.X >= bomb.Position.X ? 220f : -220f, 0f), owner))
            {
                OnHostileKilled(hostile, owner);
            }
        }

        BurnFerals(bomb.Zone, p => p.DistanceTo(bomb.Position) <= GadgetRules.BlastRadius, GadgetRules.BlastRimDamage, owner);
        LureZombies(bomb.Zone, bomb.Position, GadgetRules.BlastNoise, bomb.Position, GadgetRules.FirecrackerSeconds);
        LoudNoise(bomb.Zone, bomb.Position, GadgetRules.BlastNoise);
    }

    private void ShowBlast(int zone, Vector2 point, bool flash)
    {
        if (zone != Local.Zone)
        {
            return;
        }

        EntityParent(zone).AddChild(new BlastEffect(point, flash));
        SpawnFxLocal(zone, point + new Vector2(0f, -4f), FxKind.Spark);
        SpawnFxLocal(zone, point, FxKind.Dust);
        if (!flash && Local.Position.DistanceTo(point) < 320f)
        {
            Shake(5f, 0.35f);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcBlast(int zone, Vector2 point, bool flash)
    {
        if (built && zone >= 0 && zone < City.Zones.Count)
        {
            ShowBlast(zone, point, flash);
        }
    }
}
