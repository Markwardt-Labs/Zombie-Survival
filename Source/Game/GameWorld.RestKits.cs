namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly Dictionary<int, RestKit> restKits = [];

    private List<RestMark> restMarks = [];

    private int[] restSent = [];

    private float restClock;

    /// <summary>Gets where every player in the game will wake, for those with a bed or bedroll of their own.</summary>
    public IReadOnlyList<RestMark> RestMarks => restMarks;

    /// <summary>Gets the belongings now laid out in the zone of the local player.</summary>
    public IReadOnlyCollection<RestKit> RestKits => restKits.Values;

    // Works the marks out on the host, sends them when they change and lays out the belongings of the zone on every machine.
    private void UpdateRestKits(float dt)
    {
        restClock -= dt;
        if (restClock > 0f || Local == null)
        {
            return;
        }

        restClock = 0.5f;
        if (IsHost)
        {
            restMarks = [.. Players.Values.Select(p => new RestMark(p.PeerId, SavedRespawn(p))).Where(m => m.Building == BedrollRules.RespawnMarker || safehouseByBuilding.ContainsKey(m.Building)).OrderBy(m => m.Peer)];
            int[] data = RestKitRules.Encode(restMarks);
            if (!data.AsSpan().SequenceEqual(restSent))
            {
                restSent = data;
                if (HasPeers)
                {
                    Rpc(nameof(RpcRestMarks), data);
                }
            }
        }

        SyncRestKits();
    }

    private void SyncRestKits()
    {
        Dictionary<int, (int Zone, Vector2 Position)> spots = [];
        Dictionary<int, int> sleepers = [];
        foreach (RestMark mark in restMarks)
        {
            if (!Players.ContainsKey(mark.Peer))
            {
                continue;
            }

            if (mark.Building == BedrollRules.RespawnMarker)
            {
                if (traps.BedrollOf(mark.Peer) is { } roll)
                {
                    spots[mark.Peer] = (roll.Zone, roll.Position + RestKitRules.BedrollOffset);
                }
            }
            else if (safehouseByBuilding.TryGetValue(mark.Building, out SafehousePlan? plan))
            {
                int index = sleepers.GetValueOrDefault(mark.Building);
                sleepers[mark.Building] = index + 1;
                Vector2 at = plan.Bed + RestKitRules.BedOffset(index);
                at.X = Math.Clamp(at.X, 18f, City.Zones[plan.Zone].Width - 18f);
                spots[mark.Peer] = (plan.Zone, at);
            }
        }

        foreach (int peer in restKits.Keys.ToList())
        {
            RestKit kit = restKits[peer];
            if (!IsInstanceValid(kit))
            {
                restKits.Remove(peer);
            }
            else if (!spots.TryGetValue(peer, out (int Zone, Vector2 Position) spot) || spot.Zone != Local.Zone || kit.GetParent() != EntityParent(spot.Zone) || kit.Position != spot.Position || kit.Shirt != Players[peer].Look.Shirt)
            {
                kit.GetParent()?.RemoveChild(kit);
                kit.QueueFree();
                restKits.Remove(peer);
            }
        }

        foreach ((int peer, (int zone, Vector2 position)) in spots)
        {
            if (zone == Local.Zone && !restKits.ContainsKey(peer))
            {
                RestKit kit = new(peer, Players[peer].Look.Shirt) { Position = position };
                EntityParent(zone).AddChild(kit);
                restKits[peer] = kit;
            }
        }
    }

    // The marks as they stand, for a client who joins between two sendings (host side).
    private void HostSendRestMarks(int peer)
    {
        if (restSent.Length > 0)
        {
            RpcId(peer, nameof(RpcRestMarks), restSent);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcRestMarks(int[] data)
    {
        if (built && !IsHost)
        {
            restMarks = RestKitRules.Decode(data);
            restClock = 0f;
        }
    }
}
