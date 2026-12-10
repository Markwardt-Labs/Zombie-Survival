namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Tells the other peers about a one off tell that played on the local figure (flakes of armor, a snapped blade, a rattle of gear, a vehicle giving up), so they see it on that player too.</summary>
    public void SharePulse(TellPulse pulse, int amount)
    {
        if (!built || !HasPeers)
        {
            return;
        }

        if (IsHost)
        {
            Rpc(nameof(RpcPulseShown), Local.PeerId, (int)pulse, amount);
        }
        else
        {
            RpcId(1, nameof(RpcPulse), (int)pulse, amount);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Unreliable, TransferChannel = 1)]
    private void RpcPulse(int pulse, int amount)
    {
        int peer = Multiplayer.GetRemoteSenderId();
        if (!IsHost || !built || !Enum.IsDefined((TellPulse)pulse) || (TellPulse)pulse == TellPulse.Notice || amount is < 1 or > 12 || !Players.TryGetValue(peer, out PlayerActor? player))
        {
            return;
        }

        player.ShowPulse((TellPulse)pulse, amount);
        foreach (int other in Players.Keys)
        {
            if (other != Local.PeerId && other != peer)
            {
                RpcId(other, nameof(RpcPulseShown), peer, pulse, amount);
            }
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Unreliable, TransferChannel = 1)]
    private void RpcPulseShown(int peer, int pulse, int amount)
    {
        if (built && !IsHost && peer != Local.PeerId && Enum.IsDefined((TellPulse)pulse) && amount is >= 1 and <= 12 && Players.TryGetValue(peer, out PlayerActor? player))
        {
            player.ShowPulse((TellPulse)pulse, amount);
        }
    }

    /// <summary>Tells the other peers that the local player is handing something over or taking it, so they see it in that player's hand.</summary>
    public void ShareHandOver(string item, bool receive)
    {
        if (!built || !HasPeers)
        {
            return;
        }

        if (IsHost)
        {
            Rpc(nameof(RpcHandOverShown), Local.PeerId, item, receive);
        }
        else
        {
            RpcId(1, nameof(RpcHandOver), item, receive);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcHandOver(string item, bool receive)
    {
        int peer = Multiplayer.GetRemoteSenderId();
        if (!IsHost || !built || !ItemCatalog.Exists(item) || !Players.TryGetValue(peer, out PlayerActor? player))
        {
            return;
        }

        player.ShowHandOver(item, receive);
        foreach (int other in Players.Keys)
        {
            if (other != Local.PeerId && other != peer)
            {
                RpcId(other, nameof(RpcHandOverShown), peer, item, receive);
            }
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcHandOverShown(int peer, string item, bool receive)
    {
        if (built && !IsHost && peer != Local.PeerId && Players.TryGetValue(peer, out PlayerActor? player))
        {
            player.ShowHandOver(item, receive);
        }
    }

    /// <summary>Raises the dust where a heavy blow lands on the ground, on this machine only: every peer sees the swing and raises its own.</summary>
    public void SpawnImpactDust(int zone, Vector2 position)
        => SpawnFxLocal(zone, position, FxKind.Dust);

    /// <summary>Plays the sound of a deed of the local player (a search, a lock, a hammer, a door) and lets the other peers in the zone hear it too, with the distance falloff of any sound.</summary>
    public void PlayOwn(string name, float volume = 1f)
    {
        PlaySound(name, Local.Position, Local.Zone, volume);
        if (!built || !HasPeers || !OwnSoundRules.Passes(name))
        {
            return;
        }

        if (IsHost)
        {
            ShareSound(name, Local.Zone, Local.Position, Local.PeerId);
        }
        else
        {
            RpcId(1, nameof(RpcOwnSound), name, Local.Zone, Local.Position);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Unreliable, TransferChannel = 1)]
    private void RpcOwnSound(string name, int zone, Vector2 position)
    {
        int peer = Multiplayer.GetRemoteSenderId();
        if (IsHost && built && zone >= 0 && zone < City.Zones.Count && OwnSoundRules.Passes(name) && Players.ContainsKey(peer))
        {
            ShareSound(name, zone, position, peer);
        }
    }
}
