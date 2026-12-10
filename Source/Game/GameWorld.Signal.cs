namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private double signalReadyAt;

    private float signalWaiting;

    private int signalZone;

    private Vector2 signalPoint;

    private int signalVariant;

    // The flares burning in the sky on this machine, with when each was fired, so one is seen by whoever comes into its zone or joins while it burns.
    private readonly List<(int Zone, Vector2 Position, double Born)> skyFlares = [];

    private readonly Dictionary<(int Zone, double Born), SkyFlare> skyFlareNodes = [];

    /// <summary>Gets the seconds until the plane comes over for the last flare, zero when nobody waits for it (host only).</summary>
    public float SignalWaiting => signalWaiting;

    private SignalData SignalToData()
        => new() { ReadyAt = signalReadyAt, Waiting = signalWaiting, Zone = signalZone, X = signalPoint.X, Y = signalPoint.Y, Variant = signalVariant };

    private void LoadSignal(SignalData data)
    {
        signalReadyAt = data.ReadyAt;
        bool known = data.Zone >= 0 && data.Zone < City.Zones.Count;
        signalWaiting = known ? Math.Clamp(data.Waiting, 0f, SignalRules.AnswerSeconds) : 0f;
        signalZone = known ? data.Zone : 0;
        signalPoint = new Vector2(data.X, data.Y);
        signalVariant = Math.Clamp(data.Variant, 0, 3);
        // The flare of a call still waiting burns on after a load.
        if (signalWaiting > 0f)
        {
            skyFlares.Add((signalZone, signalPoint, playTime - (SignalRules.AnswerSeconds - signalWaiting)));
        }
    }

    // The number key of the pistol: a flare goes up if the sky is open and one is in the bag.
    private bool TryUseSignalItem(ItemDef def)
    {
        if (def.Id != SignalRules.Pistol)
        {
            return false;
        }

        if (Local.Busy || Local.IsHiding || searching)
        {
            return true;
        }

        if (SignalRules.Refusal(City.Zones[Local.Zone].Kind, Local.Bag.CountOf(SignalRules.Flare)) is { } refusal)
        {
            LocalSay(refusal);
            return true;
        }

        if (!Local.Bag.Remove(SignalRules.Flare, 1))
        {
            return true;
        }

        BagChanged();
        if (IsHost)
        {
            HostSignal(Local.PeerId);
        }
        else
        {
            RpcId(1, nameof(RpcSignalAsk));
        }

        return true;
    }

    // The sender has already taken the flare out of the bag, so a refusal gives it back.
    private void HostSignal(int peer)
    {
        PlayerActor? player = GetPlayer(peer);
        if (player == null)
        {
            return;
        }

        if (player.Dead)
        {
            SendGrant(peer, SignalRules.Flare, 1);
            return;
        }

        ZoneInfo zone = City.Zones[player.Zone];
        Vector2? point = SignalRules.CanFireIn(zone.Kind) && PlayedSeconds >= signalReadyAt && signalWaiting <= 0f ? DropPoint(zone, player.Position) : null;
        if (point == null)
        {
            SendGrant(peer, SignalRules.Flare, 1);
            string answer = PlayedSeconds < signalReadyAt || signalWaiting > 0f ? "The plane has flown already. Tomorrow, maybe." : "There is nowhere to put a crate down here.";
            if (peer == Multiplayer.GetUniqueId())
            {
                LocalSay(answer);
            }
            else
            {
                RpcId(peer, nameof(RpcSignalRefused), answer);
            }

            return;
        }

        signalReadyAt = PlayedSeconds + SignalRules.FlightGap;
        signalWaiting = SignalRules.AnswerSeconds;
        signalZone = player.Zone;
        signalPoint = player.Position;
        signalVariant = spawnRandom.Int(0, 4);
        ShowSignalShot(peer, player.Zone, player.Position);
        if (HasPeers)
        {
            Rpc(nameof(RpcSignalShot), peer, player.Zone, player.Position);
        }

        CountLiving("supplycalls");
        BroadcastSound("flarelaunch", player.Zone, player.Position);
        LureZombies(player.Zone, player.Position, SignalRules.LureRadius, player.Position, SignalRules.LureSeconds);
    }

    // Open ground for the crate a little way from the one who called for it, so there is a walk to it, and clear of everyone standing about.
    private Vector2? DropPoint(ZoneInfo zone, Vector2 around)
    {
        if (zone.Kind == ZoneKind.Street)
        {
            for (int i = 0; i < 8; i++)
            {
                if (City.FindStreetPoint(spawnRandom, zone.Id, around, 70f, i < 5 ? 170f : 320f) is { } found && ClearForCrate(zone, found))
                {
                    return found;
                }
            }

            return null;
        }

        foreach (float offset in new[] { 80f, -80f, 50f, -50f })
        {
            if (zone.NearestStandable(around + new Vector2(offset, 0f), 40f) is { } point && ClearForCrate(zone, point))
            {
                return point;
            }
        }

        return null;
    }

    // A crate comes down on nobody, on no planter box and not in a way out.
    private bool ClearForCrate(ZoneInfo zone, Vector2 point)
        => Players.Values.All(p => p.Zone != zone.Id || p.Position.DistanceTo(point) > 44f)
            && Garden.Apart(zone.Id, point)
            && !zone.Gates.Any(g => zone.NearGate(g, point, 8f));

    private void HostSignalTick(float dt)
    {
        if (signalWaiting <= 0f)
        {
            return;
        }

        signalWaiting -= dt;
        if (signalWaiting > 0f)
        {
            return;
        }

        signalWaiting = 0f;
        // The spot is picked as the plane arrives, so the crate never comes down on top of somebody.
        ZoneInfo zone = City.Zones[signalZone];
        Vector2 spot = DropPoint(zone, signalPoint) ?? zone.NearestStandable(signalPoint) ?? signalPoint;
        AddSite(EventSiteKind.Crate, signalZone, spot, "supply_crate", EventSite.AirdropSeed + signalVariant);
        BroadcastSound("plane", signalZone, spot);
    }

    // A falling crate thumps down where every machine can hear it, and in a street the noise brings company.
    private void HostLandCrate(EventSite site)
    {
        BroadcastSound("thud", site.Zone, site.Position);
        BroadcastSound("flare", site.Zone, site.Position);
        ZoneInfo zone = City.Zones[site.Zone];
        if (zone.Kind == ZoneKind.Street)
        {
            SpawnAround(site.Zone, site.Position, Difficulty.Zombies(ZombieRoster.Scale(spawnRandom.Int(3, 6), ZombieGroup, 8, zone.District, Players.Count)), 220f, 420f, false);
        }

        LureZombies(site.Zone, site.Position, SignalRules.LureRadius, site.Position, SignalRules.LureSeconds);
    }

    // The pistol goes up over the head of whoever fired and the flare climbs from there.
    private void ShowSignalShot(int peer, int zone, Vector2 position)
    {
        if (Players.TryGetValue(peer, out PlayerActor? shooter))
        {
            shooter.StartWork(CrewTool.SignalPistol, 1.4f, false);
        }

        skyFlares.Add((zone, position, playTime));
    }

    // Keeps a node for each flare burning over the local zone, as old as the flare is, and none for the others.
    private void UpdateSignal()
    {
        skyFlares.RemoveAll(f => playTime - f.Born >= SignalRules.FlareSeconds);
        foreach ((int Zone, double Born) key in skyFlareNodes.Keys.ToList())
        {
            SkyFlare node = skyFlareNodes[key];
            if (!IsInstanceValid(node) || key.Zone != Local.Zone || playTime - key.Born >= SignalRules.FlareSeconds)
            {
                skyFlareNodes.Remove(key);
                if (IsInstanceValid(node))
                {
                    node.QueueFree();
                }
            }
        }

        foreach ((int zone, Vector2 position, double born) in skyFlares)
        {
            if (zone == Local.Zone && !skyFlareNodes.ContainsKey((zone, born)))
            {
                SkyFlare node = new(() => lighting.Ambient, (float)(playTime - born)) { Position = position };
                EntityParent(zone).AddChild(node);
                skyFlareNodes[(zone, born)] = node;
            }
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcSignalAsk()
    {
        if (IsHost && built)
        {
            HostSignal(Multiplayer.GetRemoteSenderId());
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcSignalShot(int peer, int zone, Vector2 position)
    {
        if (built)
        {
            ShowSignalShot(peer, zone, position);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcSignalFlare(int zone, Vector2 position, float age)
    {
        if (built && !IsHost && zone >= 0 && zone < City.Zones.Count)
        {
            skyFlares.Add((zone, position, playTime - age));
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcSignalRefused(string answer)
    {
        if (built)
        {
            LocalSay(answer);
        }
    }
}
