namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private float routeTimer = -1f;

    private RouteIncident? routePending;

    private int routeNode = -1;

    private int routeCount;

    private float routeClock;

    /// <summary>Gets the node the local player stands at, or null.</summary>
    public RouteNode? NodeHere
        => Local == null ? null : City.NodeNear(Local.Zone, Local.Position.X, RoutePlan.ClaimReach);

    /// <summary>Returns the name of an outpost, a building or a station.</summary>
    public string OutpostName(int id)
        => City.OutpostName(id);

    /// <summary>Returns how well an outpost or the base is watched: the keeper of an outpost, and a share of the guards at the base.</summary>
    public int WatchOf(int id)
        => id == Campaign.Base ? Math.Min(2, Survivors.GuardStrength / 2) : Survivors.OutpostWatch(id) + (OutpostWorks.At(id)?.Lit == true ? OutpostWorkRules.FireWatch : 0);

    /// <summary>Returns the risk of a link of the routes: the access and district, less the watch of both ends, more for an end with no keeper.</summary>
    public int RiskOf(RouteLink link)
    {
        int unmanned = (link.From != Campaign.Base && !Survivors.IsManned(link.From) ? 1 : 0) + (link.To != Campaign.Base && !Survivors.IsManned(link.To) ? 1 : 0);
        return RoutePlan.LinkRisk(City.OutpostAccess(link.From), City.OutpostAccess(link.To), City.OutpostDistrict(link.From), City.OutpostDistrict(link.To), WatchOf(link.From), WatchOf(link.To), unmanned);
    }

    /// <summary>Returns the risk of reaching an outpost, from the link that hangs it on the network, or minus one when it has none.</summary>
    public int RiskTo(int outpost)
        => Campaign.Links(true).FirstOrDefault(l => l.To == outpost) is { } link ? RiskOf(link) : -1;

    /// <summary>Returns the worst risk of any link of the network, or zero without links.</summary>
    public int WorstRisk()
        => Campaign.Links().Select(RiskOf).DefaultIfEmpty(0).Max();

    /// <summary>Returns the fortified level of a station outpost.</summary>
    public int FortifiedLevel
        => RoutePlan.Fortified(Campaign.IsConnected(SourceKind.Materials));

    /// <summary>Returns why a station cannot be claimed or retaken now, or null when it can.</summary>
    public string? NodeBlocker(RouteNode node)
    {
        if (Campaign.Base < 0)
        {
            return "Pick a base first";
        }

        if (Campaign.Outposts.Contains(node.Id))
        {
            return "Already an outpost";
        }

        if (Campaign.Lost.Contains(node.Id))
        {
            return Hostiles.Values.Any(h => h.Alive && h.Zone == node.Zone && Math.Abs(h.Position.X - node.X) < 400f) ? "Hostile survivors still hold this place" : null;
        }

        return RoutePlan.ClaimCost(Local.Bag.CountOf) == null ? $"Needs {RoutePlan.ClaimText()} in the bag" : null;
    }

    /// <summary>Claims or retakes the station the local player stands at, paying the barricade from the bag.</summary>
    public void ClaimNode(int id)
    {
        if (Local.Dead || City.NodeOf(id) is not { } node || Local.Zone != node.Zone || Math.Abs(Local.Position.X - node.X) > RoutePlan.ClaimReach + 30f)
        {
            return;
        }

        string? blocker = NodeBlocker(node);
        if (blocker != null)
        {
            return;
        }

        if (!Campaign.Lost.Contains(id) && RoutePlan.ClaimCost(Local.Bag.CountOf) is { } cost)
        {
            foreach (KeyValuePair<string, int> item in cost)
            {
                Local.Bag.Remove(item.Key, item.Value);
            }

            BagChanged();
            PlayOwn("hammer");
        }

        CampaignAction($"claimnode:{id}");
    }

    /// <summary>Gives a station outpost up.</summary>
    public void ReleaseNode(int id)
        => CampaignAction($"releasenode:{id}");

    private bool HostNodeAction(PlayerActor player, string action)
    {
        string[] parts = action.Split(':');
        if (parts.Length != 2 || parts[0] is not ("claimnode" or "releasenode") || !int.TryParse(parts[1], System.Globalization.CultureInfo.InvariantCulture, out int id) || City.NodeOf(id) is not { } node)
        {
            return false;
        }

        if (player.Zone != node.Zone || Math.Abs(player.Position.X - node.X) > RoutePlan.ClaimReach + 60f)
        {
            return true;
        }

        if (parts[0] == "releasenode")
        {
            if (Campaign.Outposts.Contains(id))
            {
                ChangeCampaign(() => Campaign.RemoveOutpost(id));
            }
        }
        else if (Campaign.Base < 0)
        {
            return true;
        }
        else if (Campaign.Lost.Contains(id))
        {
            if (!Hostiles.Values.Any(h => h.Alive && h.Zone == node.Zone && Math.Abs(h.Position.X - node.X) < 400f))
            {
                ChangeCampaign(() => Campaign.RetakeOutpost(id));
                BroadcastCue("claimed");
            }
        }
        else if (!Campaign.Outposts.Contains(id))
        {
            ChangeCampaign(() => Campaign.AddOutpost(id));
            BroadcastCue("claimed");
        }

        return true;
    }

    private Interaction? RouteInteraction(ZoneInfo zone, Vector2 position)
    {
        foreach (int id in Campaign.Blocked.Order())
        {
            (int where, float x) = City.OutpostSpot(id);
            if (where == zone.Id && Math.Abs(position.X - x) <= RoutePlan.ClearReach)
            {
                int outpost = id;
                return new Interaction
                {
                    Prompt = $"E  Hold to clear the blockage at {OutpostName(outpost)}",
                    Icon = ActionIcon.Smash,
                    Anchor = new ActionAnchor(new Vector2(x, position.Y), 30f),
                    Primary = () =>
                    {
                        if (!InputBlocked && !Local.Busy && !searching)
                        {
                            BeginHold(() => RequestClearBlock(outpost), RoutePlan.ClearSeconds, CrewTool.Shovel);
                        }
                    },
                };
            }
        }

        if (City.NodeNear(zone.Id, position.X, RoutePlan.ClaimReach) is { } node && !Campaign.Outposts.Contains(node.Id))
        {
            return new Interaction
            {
                Prompt = $"E  Base at {node.Name}: claim it as an outpost",
                Icon = ActionIcon.Use,
                Anchor = new ActionAnchor(new Vector2(node.X, position.Y), 40f),
                Primary = () =>
                {
                    Discover(DiscoveryFlag.Base);
                    Hud.ToggleBase();
                },
            };
        }

        return null;
    }

    private void RequestClearBlock(int id)
    {
        if (IsHost)
        {
            HostClearBlock(Local.PeerId, id);
        }
        else
        {
            RpcId(1, nameof(RpcClearBlock), id);
        }
    }

    private void HostClearBlock(int peer, int id)
    {
        if (!Campaign.Blocked.Contains(id) || !Players.TryGetValue(peer, out PlayerActor? player) || player.Dead)
        {
            return;
        }

        (int zone, float x) = City.OutpostSpot(id);
        if (player.Zone != zone || Math.Abs(player.Position.X - x) > RoutePlan.ClearReach + 60f)
        {
            return;
        }

        ChangeCampaign(() => Campaign.Unblock(id));
        NoteProgress(ProgressEvent.Blockage);
        BroadcastSound("unblock", zone, new Vector2(x, CityMap.LaneY));
        SpawnRouteZombies(zone, x, RoutePlan.ClearCount(spawnRandom.Float()));
    }

    private void SpawnRouteZombies(int zone, float x, int count)
    {
        count = CoopRules.Scale(count, Players.Count);
        for (int i = 0; i < count; i++)
        {
            Vector2? point = City.FindStreetPoint(spawnRandom, zone, new Vector2(x, CityMap.LaneY), 160f, 460f);
            if (point == null)
            {
                continue;
            }

            ZombieActor zombie = SpawnZombie(RollKind(ZombieSetting.Horde, zone), zone, point.Value);
            zombie.Aggro = true;
        }
    }

    /// <summary>Runs the route incident timer on the host: every three to six minutes, shortened by risk, a link of the longest route may suffer an ambush, a blockage or a theft.</summary>
    private void HostRouteTick(float dt)
    {
        if (Campaign.Base < 0 || Campaign.Beacon != BeaconPhase.Idle || Players.Count == 0)
        {
            routeTimer = -1f;
            routePending = null;
            return;
        }

        if (routePending != null)
        {
            routeClock -= dt;
            if (routeClock <= 0f)
            {
                routePending = null;
                (int zone, float x) = City.OutpostSpot(routeNode);
                SpawnRouteZombies(zone, x, routeCount);
            }

            return;
        }

        if (routeTimer > dt)
        {
            routeTimer -= dt;
            return;
        }

        List<int> route = Campaign.LongestRoute();
        if (route.Count < 2)
        {
            routeTimer = -1f;
            return;
        }

        if (routeTimer < 0f)
        {
            routeTimer = RoutePlan.Cooldown(WorstRisk(), spawnRandom.Float());
        }

        routeTimer -= dt;
        if (routeTimer <= 0f)
        {
            routeTimer = -1f;
            int at = spawnRandom.Int(1, route.Count);
            TryRouteIncident(new RouteLink(route[at - 1], route[at]));
        }
    }

    private void TryRouteIncident(RouteLink link)
    {
        int risk = RiskOf(link);
        if (spawnRandom.Chance(RoutePlan.Chance(risk)))
        {
            StartRouteIncident(RoutePlan.Pick(ZombieGroup, spawnRandom.Float()), link.To, risk);
        }
    }

    /// <summary>Starts an incident on the link that ends at an outpost now (host only).</summary>
    private void StartRouteIncident(RouteIncident kind, int node, int risk)
    {
        string name = OutpostName(node);
        switch (kind)
        {
            case RouteIncident.Ambush:
                NoteProgress(ProgressEvent.Ambush);
                routePending = RouteIncident.Ambush;
                routeNode = node;
                routeCount = RoutePlan.AmbushCount(risk, ZombieGroup);
                routeClock = RoutePlan.WarningSeconds;
                District district = City.OutpostDistrict(node);
                (int ambushZone, float ambushX) = City.OutpostSpot(node);
                BroadcastScene(WorldSceneKind.AmbushDust, ambushZone, new Vector2(ambushX, CityMap.LaneY));
                foreach (PlayerActor player in Players.Values.Where(p => City.Zones[p.Zone].District == district))
                {
                    CueTo(player.PeerId, "drum");
                }

                break;
            case RouteIncident.Blocked when !Campaign.Blocked.Contains(node) && Campaign.Outposts.Contains(node):
                ChangeCampaign(() => Campaign.Block(node));
                break;
            case RouteIncident.Theft:
                int lost = 0;
                float share = RoutePlan.TheftShare(spawnRandom.Float());
                foreach (string id in Manor.Stash.Where(s => s.Value > 0).Select(s => s.Key).ToList())
                {
                    lost += Manor.Take(id, (int)MathF.Ceiling(Manor.Stash[id] * share));
                }

                if (lost > 0)
                {
                    BroadcastManor();
                    (int theftZone, float theftX) = City.OutpostSpot(node);
                    List<float> heaps = City.Rubble.Where(r => r.Zone == theftZone && !RubbleCleared(r.Id)).Select(r => r.X)
                        .Concat(City.Zones[theftZone].StreetProps.Where(p => p.Id == "rubble_heap").Select(p => p.Position.X)).ToList();
                    float cratesX = RoutePlan.TheftCratesX(theftX, heaps, City.Zones[theftZone].Width);
                    BroadcastScene(WorldSceneKind.TheftCrates, theftZone, new Vector2(cratesX, WorldSceneRules.YOf(SceneAnchor.Facade)));
                }

                break;
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcClearBlock(int id)
    {
        if (IsHost && built)
        {
            HostClearBlock(Multiplayer.GetRemoteSenderId(), id);
        }
    }
}
