namespace Markwardt.ZombieSurvival;

public sealed partial class GameWorld
{
    private readonly List<GroundPatch> patches = [];

    private readonly Dictionary<GroundPatch, Node2D> patchNodes = [];

    private void HostStartPatch(int zone, Vector2 point, int kind)
    {
        bool fire = kind == GadgetRules.ThrowMolotov;
        float seconds = fire ? GadgetRules.FireSeconds * WeatherRules.FireFactor(eventKind) : GadgetRules.SmokeSeconds;
        AddPatch(zone, point, kind, seconds, seconds);
        if (HasPeers)
        {
            Rpc(nameof(RpcPatch), zone, point, kind, seconds, seconds);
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

    private void AddPatch(int zone, Vector2 point, int kind, float seconds, float left)
        => patches.Add(new GroundPatch { Zone = zone, Position = point, Kind = kind, Seconds = seconds, Left = left });

    // Every machine keeps every patch and draws the ones of the zone it looks at, so whoever walks in (or joins) while one lasts sees it at the right age.
    private void SyncPatchVisuals()
    {
        if (patches.Count == 0 && patchNodes.Count == 0)
        {
            return;
        }

        foreach ((GroundPatch patch, Node2D node) in patchNodes.ToList())
        {
            if (!IsInstanceValid(node))
            {
                patchNodes.Remove(patch);
            }
            else if (patch.Zone != Local.Zone || !patches.Contains(patch))
            {
                node.GetParent()?.RemoveChild(node);
                node.QueueFree();
                patchNodes.Remove(patch);
            }
        }

        foreach (GroundPatch patch in patches)
        {
            if (patch.Zone != Local.Zone || patchNodes.ContainsKey(patch))
            {
                continue;
            }

            Node2D node = patch.Kind == GadgetRules.ThrowPipeBomb ? new LitBomb(patch.Position, patch.Seconds, patch.Seconds - patch.Left) : new PatchVisual(patch.Position, patch.Kind == GadgetRules.ThrowMolotov, patch.Seconds, patch.Seconds - patch.Left);
            EntityParent(patch.Zone).AddChild(node);
            patchNodes[patch] = node;
        }
    }

    private void TickPatches(float dt)
    {
        for (int i = patches.Count - 1; i >= 0; i--)
        {
            GroundPatch patch = patches[i];
            patch.Left -= dt;
            patch.Pulse -= dt;
            if (patch.Left <= 0f)
            {
                patches.RemoveAt(i);
                if (IsHost && patch.Kind == GadgetRules.ThrowPipeBomb)
                {
                    HostExplode(patch);
                }

                continue;
            }

            if (!IsHost || patch.Pulse > 0f || patch.Kind == GadgetRules.ThrowPipeBomb)
            {
                continue;
            }

            patch.Pulse = GadgetRules.PatchPulse;
            bool fire = patch.Kind == GadgetRules.ThrowMolotov;
            float radius = fire ? GadgetRules.FireRadius : GadgetRules.SmokeRadius;
            if (fire)
            {
                BurnFerals(patch.Zone, p => p.DistanceTo(patch.Position) <= radius, GadgetRules.FireDamage, -1);
            }

            foreach (ZombieActor zombie in ZombiesInZone(patch.Zone).ToList())
            {
                if (zombie.State is ZombieState.Dead or ZombieState.Dormant or ZombieState.Rising || (fire ? zombie.Position.DistanceTo(patch.Position) > radius : !GadgetRules.InSmoke(zombie.Position, patch.Position)))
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

        SyncPatchVisuals();
    }

    /// <summary>Returns whether a flare or a smoke cloud keeps a zombie from seeing. Flares and clouds are known to every machine, so each draws it alike.</summary>
    public bool IsBlinded(ZombieActor zombie)
    {
        if ((flares.Count == 0 && patches.Count == 0) || zombie.Elite)
        {
            return false;
        }

        if (InFlareGlare(zombie))
        {
            return true;
        }

        foreach (GroundPatch patch in patches)
        {
            if (patch.Kind == GadgetRules.ThrowSmoke && patch.Zone == zombie.Zone && GadgetRules.InSmoke(zombie.Position, patch.Position))
            {
                return true;
            }
        }

        return false;
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcPatch(int zone, Vector2 point, int kind, float seconds, float left)
    {
        if (built && zone >= 0 && zone < City.Zones.Count)
        {
            AddPatch(zone, point, kind, seconds, left);
        }
    }
}
