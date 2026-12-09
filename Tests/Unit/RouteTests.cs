namespace Markwardt.ZombieSurvival;

public class RouteTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [7, 123, 31];

    private static readonly Dictionary<int, CityMap> cache = [];

    private static CityMap City(int seed)
    {
        if (!cache.TryGetValue(seed, out CityMap? map))
        {
            map = TestCities.Get(seed);
            cache[seed] = map;
        }

        return map;
    }

    private static CampaignState Line(int count, float step)
        => new(new Dictionary<SourceKind, int>(), id => new Vector2(id * step, 0f));

    [Test]
    public void TheftCratesLieClearOfRubble()
    {
        RoutePlan.TheftCratesX(500f, [], 2000f).ShouldBe(570f);
        RoutePlan.TheftCratesX(500f, [580f], 2000f).ShouldBe(430f);
        RoutePlan.TheftCratesX(500f, [570f, 430f], 2000f).ShouldBe(670f);
    }

    [Test]
    public void AccessSetsTheRiskOfALinkAndTheWatchAtBothEndsLowersIt()
    {
        RoutePlan.AccessRisk(AccessType.Street).ShouldBe(1);
        RoutePlan.AccessRisk(AccessType.Subway).ShouldBe(2);
        RoutePlan.AccessRisk(AccessType.Rubble).ShouldBe(3);
        RoutePlan.AccessRisk(AccessType.Sewer).ShouldBe(3);
        RoutePlan.AccessRisk(AccessType.LargeSewer).ShouldBe(4);
        RoutePlan.AccessRisk(AccessType.Catacomb).ShouldBe(4);
        int bare = RoutePlan.LinkRisk(AccessType.Sewer, AccessType.Sewer, District.Military, District.Military, 0, 0, 0);
        bare.ShouldBe(5);
        RoutePlan.LinkRisk(AccessType.Sewer, AccessType.Sewer, District.Military, District.Military, 1, 1, 0).ShouldBe(3);
        RoutePlan.LinkRisk(AccessType.Sewer, AccessType.Sewer, District.Military, District.Military, 2, 2, 0).ShouldBe(1);
        RoutePlan.LinkRisk(AccessType.Sewer, AccessType.Sewer, District.Military, District.Military, 1, 0, 1).ShouldBe(6);
        RoutePlan.LinkRisk(AccessType.Street, AccessType.Street, District.Suburbs, District.Suburbs, 3, 3, 0).ShouldBe(0);
        RoutePlan.LinkRisk(AccessType.Catacomb, AccessType.Catacomb, District.OldTown, District.OldTown, 0, 0, 2).ShouldBe(8);
    }

    [Test]
    public void TheWorseEndSetsAccessAndDistrict()
    {
        RoutePlan.LinkRisk(AccessType.Street, AccessType.Subway, District.Midtown, District.Downtown, 0, 0, 0).ShouldBe(3);
        RoutePlan.GroupRisk(District.Suburbs).ShouldBe(0);
        RoutePlan.GroupRisk(District.Downtown).ShouldBe(1);
        RoutePlan.GroupRisk(District.OldTown).ShouldBe(2);
    }

    [Test]
    public void RisksAreRatedLowMediumAndHigh()
    {
        RoutePlan.Rate(0).ShouldBe(RouteRating.Low);
        RoutePlan.Rate(1).ShouldBe(RouteRating.Low);
        RoutePlan.Rate(2).ShouldBe(RouteRating.Medium);
        RoutePlan.Rate(3).ShouldBe(RouteRating.Medium);
        RoutePlan.Rate(4).ShouldBe(RouteRating.High);
        RoutePlan.Rate(8).ShouldBe(RouteRating.High);
    }

    [Test]
    public void TheCooldownIsThreeToSixMinutesAndShorterForRiskyRoutes()
    {
        RoutePlan.Cooldown(0, 0f).ShouldBe(180f);
        RoutePlan.Cooldown(0, 1f).ShouldBe(360f);
        RoutePlan.Cooldown(5, 0f).ShouldBe(90f);
        RoutePlan.Cooldown(9, 1f).ShouldBe(180f);
        for (int risk = 1; risk <= 5; risk++)
        {
            RoutePlan.Cooldown(risk, 0.5f).ShouldBeLessThan(RoutePlan.Cooldown(risk - 1, 0.5f));
        }
    }

    [Test]
    public void IncidentsGetLikelierWithRiskButNeverCertain()
    {
        RoutePlan.Chance(0).ShouldBe(0.1f, 0.0001f);
        RoutePlan.Chance(4).ShouldBe(0.7f, 0.0001f);
        RoutePlan.Chance(20).ShouldBe(0.85f, 0.0001f);
        for (int risk = 1; risk < 6; risk++)
        {
            RoutePlan.Chance(risk).ShouldBeGreaterThan(RoutePlan.Chance(risk - 1));
        }
    }

    [Test]
    public void TheftOnlyHappensFromGroupThree()
    {
        for (float roll = 0f; roll <= 1f; roll += 0.01f)
        {
            RoutePlan.Pick(2, roll).ShouldNotBe(RouteIncident.Theft);
        }

        RoutePlan.Pick(1, 0f).ShouldBe(RouteIncident.Ambush);
        RoutePlan.Pick(1, 0.7f).ShouldBe(RouteIncident.Blocked);
        RoutePlan.Pick(3, 0.99f).ShouldBe(RouteIncident.Theft);
        RoutePlan.Pick(3, 0.5f).ShouldBe(RouteIncident.Blocked);
        Enumerable.Range(0, 100).Select(i => RoutePlan.Pick(3, i / 100f)).Distinct().Count().ShouldBe(3);
    }

    [Test]
    public void AmbushesGrowWithRiskAndGroupWithinBounds()
    {
        RoutePlan.AmbushCount(0, 1).ShouldBe(3);
        RoutePlan.AmbushCount(4, 1).ShouldBe(5);
        RoutePlan.AmbushCount(4, 5).ShouldBe(7);
        RoutePlan.AmbushCount(8, 9).ShouldBe(10);
        RoutePlan.ClearCount(0.1f).ShouldBe(2);
        RoutePlan.ClearCount(0.9f).ShouldBe(3);
        RoutePlan.TheftShare(0f).ShouldBe(0.06f, 0.0001f);
        RoutePlan.TheftShare(1f).ShouldBe(0.12f, 0.0001f);
    }

    [Test]
    public void ClaimingAStationTakesPlanksNailsAndSandbagsOrScrap()
    {
        Dictionary<string, int> bag = new() { ["planks"] = 5, ["nails"] = 4, ["sandbags"] = 3, ["scrap"] = 9 };
        Dictionary<string, int>? cost = RoutePlan.ClaimCost(id => bag.GetValueOrDefault(id));
        cost.ShouldNotBeNull();
        cost["planks"].ShouldBe(4);
        cost["nails"].ShouldBe(4);
        cost["sandbags"].ShouldBe(2);
        cost.ContainsKey("scrap").ShouldBeFalse();

        bag["sandbags"] = 1;
        cost = RoutePlan.ClaimCost(id => bag.GetValueOrDefault(id));
        cost.ShouldNotBeNull();
        cost["sandbags"].ShouldBe(1);
        cost["scrap"].ShouldBe(1);

        bag["sandbags"] = 0;
        bag["scrap"] = 1;
        RoutePlan.ClaimCost(id => bag.GetValueOrDefault(id)).ShouldBeNull();
        bag["scrap"] = 2;
        RoutePlan.ClaimCost(id => bag.GetValueOrDefault(id)).ShouldNotBeNull();
        bag["nails"] = 3;
        RoutePlan.ClaimCost(id => bag.GetValueOrDefault(id)).ShouldBeNull();
        RoutePlan.Fortified(false).ShouldBe(2);
        RoutePlan.Fortified(true).ShouldBe(3);
    }

    [Test]
    public void ABlockedOutpostDropsOutOfTheNetworkUntilItIsCleared()
    {
        CampaignState state = Line(3, 900f);
        state.SetBase(0);
        state.AddOutpost(1);
        state.AddOutpost(2);
        state.Network().ShouldBe([0, 1, 2], ignoreOrder: true);
        state.Block(1).ShouldBeTrue();
        state.Block(1).ShouldBeFalse();
        state.Network().ShouldBe([0]);
        state.Unblock(1).ShouldBeTrue();
        state.Unblock(1).ShouldBeFalse();
        state.Network().ShouldBe([0, 1, 2], ignoreOrder: true);
        state.Block(5).ShouldBeFalse();
    }

    [Test]
    public void BlockedLinksAreSavedLostWithTheOutpostAndIgnoredWhenNotAnOutpost()
    {
        CampaignState state = Line(4, 900f);
        state.NodeCount = 2;
        state.SetBase(0);
        state.AddOutpost(1);
        state.AddOutpost(CampaignState.NodeBase + 1);
        state.Block(CampaignState.NodeBase + 1);
        CampaignData data = state.ToData();
        data.Blocked.ShouldBe([CampaignState.NodeBase + 1]);
        data.Outposts.ShouldBe([1, CampaignState.NodeBase + 1]);

        CampaignState loaded = Line(4, 900f);
        loaded.NodeCount = 2;
        loaded.Load(data, 4);
        loaded.Outposts.ShouldBe([1, CampaignState.NodeBase + 1], ignoreOrder: true);
        loaded.Blocked.ShouldBe([CampaignState.NodeBase + 1]);

        CampaignState fewer = Line(4, 900f);
        fewer.NodeCount = 1;
        fewer.Load(data, 4);
        fewer.Outposts.ShouldBe([1]);
        fewer.Blocked.ShouldBeEmpty();

        loaded.LoseOutpost(CampaignState.NodeBase + 1);
        loaded.Blocked.ShouldBeEmpty();
        loaded.Lost.ShouldContain(CampaignState.NodeBase + 1);
        loaded.Block(1);
        loaded.RemoveOutpost(1);
        loaded.Blocked.ShouldBeEmpty();
    }

    [Test]
    public void TheLongestRouteIsTheChainFromTheBaseToTheFarthestLink()
    {
        CampaignState state = Line(5, 1000f);
        state.SetBase(0);
        state.LongestRoute().ShouldBe([0]);
        state.AddOutpost(1);
        state.AddOutpost(2);
        state.AddOutpost(4);
        state.LongestRoute().ShouldBe([0, 1, 2]);
        state.Links().Select(l => (l.From, l.To)).ShouldBe([(0, 1), (1, 2)]);
        state.Links().Count.ShouldBe(2);
        state.IsManned = id => id != 2;
        state.Links().Select(l => l.To).ShouldBe([1]);
        state.Links(true).Select(l => l.To).ShouldContain(2);
        state.LongestRoute().ShouldBe([0, 1]);
    }

    [Test]
    public void TheNodesAreTheStationsTheCheckpointAndTheTunnelJunctions()
    {
        foreach (int seed in seeds)
        {
            CityMap map = City(seed);
            IReadOnlyList<RouteNode> nodes = map.Nodes;
            int stations = map.Zones[map.TunnelInto(District.Downtown)].Gates.Count(g => g.Kind == GateKind.StationStairs);
            nodes.Count.ShouldBe(stations + 5, $"seed {seed}");
            nodes.Select(n => n.Id).ShouldBe(Enumerable.Range(CampaignState.NodeBase, nodes.Count));
            nodes.Select(n => n.Name).Distinct().Count().ShouldBe(nodes.Count);
            nodes.Count(n => n.Kind == RouteNodeKind.Station).ShouldBe(stations);
            nodes.Count(n => n.Kind == RouteNodeKind.Checkpoint).ShouldBe(1);
            nodes.Count(n => n.Kind == RouteNodeKind.Junction).ShouldBe(4);
            nodes.Where(n => n.Kind == RouteNodeKind.Station).ShouldAllBe(n => n.Zone == map.TunnelInto(District.Downtown) && n.Name.EndsWith("Station", StringComparison.Ordinal));
            nodes.Single(n => n.Kind == RouteNodeKind.Checkpoint).Zone.ShouldBe(CityMap.StreetZoneOf(District.Medical));
            nodes.Where(n => n.Kind == RouteNodeKind.Junction).Select(n => n.Name).ShouldBe(["Mercy Sewer Junction", "Harrow Sewer Junction", "Basin Culvert Junction", "Catacombs Junction"]);
            foreach (RouteNode node in nodes)
            {
                ZoneInfo zone = map.Zones[node.Zone];
                node.X.ShouldBeGreaterThan(zone.Floor.Position.X);
                node.X.ShouldBeLessThan(zone.Floor.End.X);
                map.NodeOf(node.Id).ShouldBe(node);
                map.OutpostPoint(node.Id).ShouldBe(node.Plane);
                map.OutpostName(node.Id).ShouldBe(node.Name);
                map.OutpostDistrict(node.Id).ShouldBe(zone.District);
                map.OutpostAccess(node.Id).ShouldBe(zone.Access);
                map.NodeNear(node.Zone, node.X + 20f, RoutePlan.ClaimReach).ShouldBe(node);
                map.NodeNear(node.Zone, node.X + 400f, RoutePlan.ClaimReach).ShouldBeNull();
            }

            map.NodeOf(0).ShouldBeNull();
            map.NodeOf(CampaignState.NodeBase + nodes.Count).ShouldBeNull();
        }
    }

    [Test]
    public void BuildingsKeepTheirPointsAndOutpostsResolveBothKinds()
    {
        CityMap map = City(7);
        BuildingInfo building = map.Buildings.First(b => !b.IsManor);
        map.OutpostPoint(building.Id).ShouldBe(map.BuildingPoint(building.Id));
        map.OutpostName(building.Id).ShouldBe(building.Name);
        map.OutpostSpot(building.Id).ShouldBe((building.Street, building.DoorX));
        map.OutpostSpot(CampaignState.NodeBase).Zone.ShouldBe(map.Nodes[0].Zone);
    }

    [Test]
    public void EveryNodeLiesWithinOneOutpostReachOfTheDistrictsOnBothSides()
    {
        foreach (int seed in seeds)
        {
            CityMap map = City(seed);
            foreach (RouteNode node in map.Nodes)
            {
                District here = map.Zones[node.Zone].District;
                float Nearest(District district)
                    => map.Buildings.Where(b => !b.IsManor && map.DistrictOf(b.Street) == district).Min(b => map.BuildingPoint(b.Id).DistanceTo(node.Plane));
                Nearest(here).ShouldBeLessThanOrEqualTo(CampaignState.OutpostRange, $"seed {seed} {node.Name}");
                Nearest(here - 1).ShouldBeLessThanOrEqualTo(CampaignState.OutpostRange, $"seed {seed} {node.Name} before");
                if (node.Kind != RouteNodeKind.Checkpoint && here != District.OldTown)
                {
                    Nearest(here + 1).ShouldBeLessThanOrEqualTo(CampaignState.OutpostRange, $"seed {seed} {node.Name} after");
                }
            }
        }
    }

    [Test]
    public void AStationOutpostLinksMidtownToDowntownAndNodesJoinTheChain()
    {
        CityMap map = City(7);
        RouteNode station = map.Nodes[0];
        CampaignState state = new(map.Sources, map.OutpostPoint) { NodeCount = map.Nodes.Count };
        BuildingInfo start = map.Buildings.Where(b => !b.IsManor && map.DistrictOf(b.Street) == District.Midtown).OrderBy(b => map.BuildingPoint(b.Id).DistanceTo(station.Plane)).First();
        state.SetBase(start.Id);
        state.AddOutpost(station.Id).ShouldBeTrue();
        state.Network().ShouldContain(station.Id);
        BuildingInfo downtown = map.Buildings.Where(b => !b.IsManor && map.DistrictOf(b.Street) == District.Downtown).OrderBy(b => map.BuildingPoint(b.Id).DistanceTo(station.Plane)).First();
        map.BuildingPoint(downtown.Id).DistanceTo(station.Plane).ShouldBeLessThanOrEqualTo(CampaignState.OutpostRange);
        state.AddOutpost(downtown.Id).ShouldBeTrue();
        state.Network().ShouldContain(downtown.Id);
        state.LongestRoute().Count.ShouldBeGreaterThanOrEqualTo(2);
    }

    [Test]
    public void AChainThroughStationsAndJunctionsReachesEverySource()
    {
        CityMap map = City(7);
        BuildingInfo start = map.Buildings.Where(b => !b.IsManor && map.DistrictOf(b.Street) == District.Suburbs).OrderBy(b => map.BuildingPoint(b.Id).DistanceTo(map.BuildingPoint(map.Sources[SourceKind.Food]))).First();
        CampaignState state = new(map.Sources, map.OutpostPoint) { NodeCount = map.Nodes.Count };
        state.SetBase(start.Id);
        foreach (District district in new[] { District.Suburbs, District.Midtown, District.Downtown, District.Medical, District.Military, District.Industrial, District.Waterfront, District.OldTown })
        {
            int added = 0;
            while (SourceCatalog.All.Where(d => d.District == district).Any(d => !state.IsConnected(d.Kind)) && added < 14)
            {
                Vector2 target = SourceCatalog.All.Where(d => d.District == district && !state.IsConnected(d.Kind)).Select(d => map.BuildingPoint(map.Sources[d.Kind])).First();
                List<int> options = map.Buildings.Where(b => !b.IsManor && map.DistrictOf(b.Street) >= district - 1 && map.DistrictOf(b.Street) <= district).Select(b => b.Id).Concat(map.Nodes.Select(n => n.Id)).Where(id => !state.IsNode(id)).ToList();
                int? hop = options
                    .Where(id => state.Network().Any(n => map.OutpostPoint(n).DistanceTo(map.OutpostPoint(id)) <= Math.Min(n == state.Base ? CampaignState.BaseRange : CampaignState.OutpostRange, CampaignState.OutpostRange)))
                    .OrderBy(id => map.OutpostPoint(id).DistanceTo(target))
                    .Select(id => (int?)id)
                    .FirstOrDefault();
                hop.ShouldNotBeNull($"{district} cannot be reached");
                state.AddOutpost(hop.Value);
                added++;
            }

            added.ShouldBeLessThan(14, $"{district}");
        }

        SourceCatalog.All.ShouldAllBe(d => state.IsConnected(d.Kind));
        state.RevealedGroups().ShouldBe(SourceCatalog.GroupCount);
    }

    [Test]
    public void VehiclesOnlyWorkOnOpenStreetsOfStreetDistricts()
    {
        VehicleRules.Ride(ZoneKind.Street, AccessType.Street, true, false, false).ShouldBe(RideKind.Car);
        VehicleRules.Ride(ZoneKind.Street, AccessType.Street, true, true, false).ShouldBe(RideKind.UpgradedCar);
        VehicleRules.Ride(ZoneKind.Street, AccessType.Street, false, false, false).ShouldBe(RideKind.None);
        VehicleRules.Ride(ZoneKind.Street, AccessType.Street, true, true, true).ShouldBe(RideKind.None);
        VehicleRules.Ride(ZoneKind.Room, AccessType.Street, true, true, false).ShouldBe(RideKind.None);
        VehicleRules.Ride(ZoneKind.Yard, AccessType.Street, true, true, false).ShouldBe(RideKind.None);
        VehicleRules.Ride(ZoneKind.Tunnel, AccessType.Street, true, true, false).ShouldBe(RideKind.None);
        foreach (AccessType access in new[] { AccessType.Subway, AccessType.Rubble, AccessType.Sewer, AccessType.LargeSewer, AccessType.Catacomb })
        {
            VehicleRules.Ride(ZoneKind.Street, access, true, true, false).ShouldBe(RideKind.None);
        }

        VehicleRules.BurnsFuel(RideKind.Car).ShouldBeTrue();
        VehicleRules.BurnsFuel(RideKind.UpgradedCar).ShouldBeTrue();
        VehicleRules.BurnsFuel(RideKind.Handcar).ShouldBeFalse();
        VehicleRules.BurnsFuel(RideKind.Boat).ShouldBeFalse();
        TransportRules.Factor(RideKind.Car).ShouldBe(1.5f);
        TransportRules.Factor(RideKind.UpgradedCar).ShouldBe(1.8f);
        VehicleRules.FuelSeconds.ShouldBe(400f);
    }

    [Test]
    public void TheVehicleProjectsNeedFuelPartsAndTheWorkbench()
    {
        BaseProject bay = BaseProjects.Find(BaseProjects.VehicleBay)!;
        bay.Requires.ShouldBe(SourceKind.Fuel);
        bay.Cost["fuel"].ShouldBe(4);
        BaseProject upgrade = BaseProjects.Find(BaseProjects.VehicleUpgrade)!;
        upgrade.Requires.ShouldBe(SourceKind.Parts);
        upgrade.NeedsProject.ShouldBe(BaseProjects.VehicleBay);
        upgrade.AlsoNeedsProject.ShouldBe(BaseProjects.Workbench);

        CampaignState state = new(new Dictionary<SourceKind, int> { [SourceKind.Fuel] = 0, [SourceKind.Parts] = 0 }, id => new Vector2(id * 100f, 0f));
        state.SetBase(0);
        Dictionary<string, int> stash = new() { ["scrap"] = 99, ["planks"] = 99, ["nails"] = 99, ["fuel"] = 4, ["gears"] = 9, ["springs"] = 9, ["fittings"] = 9 };
        state.ProjectBlocker(bay, stash).ShouldBeNull();
        state.ProjectBlocker(upgrade, stash).ShouldBe("Build the Vehicle Bay first");
        state.AddProject(BaseProjects.VehicleBay);
        state.ProjectBlocker(upgrade, stash).ShouldBe("Build the Advanced Workbench first");
        state.AddProject(BaseProjects.Workbench);
        state.ProjectBlocker(upgrade, stash).ShouldBeNull();
        stash["fuel"] = 0;
        state.ProjectBlocker(bay, stash).ShouldBe("Already built");
    }
}
