namespace Markwardt.ZombieSurvival;

// The lost half of a bag shows where its owner fell: the host and every peer lay the same spill, and it is kept with the ground.
public partial class GameWorld
{
    private readonly List<LostPack> lostPacks = [];

    /// <summary>Gets the lostPacks lying anywhere now.</summary>
    public IReadOnlyList<LostPack> LostPacks
    {
        get
        {
            DropGoneLostPacks();
            return lostPacks;
        }
    }

    /// <summary>Leaves the spill of what the local player lost where they fell, and tells the others.</summary>
    public void LeaveLostPack(int zone, Vector2 position, LostKinds kinds)
    {
        if (kinds == LostKinds.None)
        {
            return;
        }

        int look = (int)(GD.Randi() % 4u);
        LayLostPack(zone, position, kinds, look, 0f);
        if (!HasPeers)
        {
            return;
        }

        if (IsHost)
        {
            Rpc(nameof(RpcLostPackShown), Local.PeerId, zone, position, (int)kinds, look);
        }
        else
        {
            RpcId(1, nameof(RpcLostPack), zone, position, (int)kinds, look);
        }
    }

    private void LayLostPack(int zone, Vector2 position, LostKinds kinds, int look, float age)
    {
        if (zone < 0 || zone >= City.Zones.Count || age < 0f || age >= LostPackRules.Lifetime)
        {
            return;
        }

        DropGoneLostPacks();
        while (lostPacks.Count >= LostPackRules.Most)
        {
            lostPacks[0].QueueFree();
            lostPacks.RemoveAt(0);
        }

        LostPack pack = new(zone, position, kinds, look, age);
        lostPacks.Add(pack);
        HoldParent(zone).AddChild(pack);
    }

    private void DropGoneLostPacks()
        => lostPacks.RemoveAll(s => !GodotObject.IsInstanceValid(s) || s.IsQueuedForDeletion());

    private static bool LostPackValid(int kinds)
        => kinds > 0 && kinds < 32;

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcLostPack(int zone, Vector2 position, int kinds, int look)
    {
        int peer = Multiplayer.GetRemoteSenderId();
        if (!IsHost || !built || !LostPackValid(kinds) || !position.IsFinite() || !Players.ContainsKey(peer))
        {
            return;
        }

        LayLostPack(zone, position, (LostKinds)kinds, look, 0f);
        foreach (int other in Players.Keys)
        {
            if (other != Local.PeerId && other != peer)
            {
                RpcId(other, nameof(RpcLostPackShown), peer, zone, position, kinds, look);
            }
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcLostPackShown(int peer, int zone, Vector2 position, int kinds, int look)
    {
        if (built && !IsHost && peer != Local.PeerId && LostPackValid(kinds))
        {
            LayLostPack(zone, position, (LostKinds)kinds, look, 0f);
        }
    }
}
