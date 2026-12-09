namespace Markwardt.ZombieSurvival;

public sealed partial class GameWorld
{
    private readonly List<GroundPatch> patches = [];

    private void HostStartPatch(int zone, Vector2 point, int kind)
    {
        bool fire = kind == GadgetRules.ThrowMolotov;
        float seconds = fire ? GadgetRules.FireSeconds * WeatherRules.FireFactor(eventKind) : GadgetRules.SmokeSeconds;
        patches.Add(new GroundPatch { Zone = zone, Position = point, Kind = kind, Left = seconds });
        ShowPatch(zone, point, kind, seconds);
        if (HasPeers)
        {
            Rpc(nameof(RpcPatch), zone, point, kind, seconds);
        }

        BroadcastSound(fire ? "fireburst" : "smokepuff", zone, point);
        if (fire)
        {
            BroadcastSound("glassbreak", zone, point);
            BroadcastFx(zone, point + new Vector2(0f, -20f), FxKind.Shards);
        }
        if (fire)
        {
            LureZombies(zone, point, GadgetRules.FireRadius * 4f, point, 6f);
        }
    }

    // The burning patches a client was told about, so the dead it sees huddle round a fire the host owns; the host reads its own patches.
    private readonly List<(int Zone, Vector2 Point, double Until)> seenFires = [];

    private void ShowPatch(int zone, Vector2 point, int kind, float seconds)
    {
        if (!IsHost && kind == GadgetRules.ThrowMolotov)
        {
            seenFires.Add((zone, point, (Time.GetTicksMsec() / 1000.0) + seconds));
        }

        if (zone == Local.Zone)
        {
            EntityParent(zone).AddChild(new PatchVisual(point, kind == GadgetRules.ThrowMolotov, seconds));
        }
    }

    private void TickPatches(float dt)
    {
        if (!IsHost)
        {
            return;
        }

        for (int i = patches.Count - 1; i >= 0; i--)
        {
            GroundPatch patch = patches[i];
            patch.Left -= dt;
            patch.Pulse -= dt;
            if (patch.Left <= 0f)
            {
                patches.RemoveAt(i);
                continue;
            }

            if (patch.Pulse > 0f)
            {
                continue;
            }

            patch.Pulse = GadgetRules.PatchPulse;
            bool fire = patch.Kind == GadgetRules.ThrowMolotov;
            float radius = fire ? GadgetRules.FireRadius : GadgetRules.SmokeRadius;
            foreach (ZombieActor zombie in ZombiesInZone(patch.Zone).ToList())
            {
                if (zombie.State is ZombieState.Dead or ZombieState.Dormant or ZombieState.Rising || zombie.Position.DistanceTo(patch.Position) > radius)
                {
                    continue;
                }

                if (!fire)
                {
                    zombie.LoseTrack();
                }
                else if (zombie.TakeHit(GadgetRules.FireDamage, Vector2.Zero, -1))
                {
                    OnZombieKilled(zombie);
                }
            }
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcPatch(int zone, Vector2 point, int kind, float seconds)
    {
        if (built && zone >= 0 && zone < City.Zones.Count)
        {
            ShowPatch(zone, point, kind, seconds);
        }
    }
}
