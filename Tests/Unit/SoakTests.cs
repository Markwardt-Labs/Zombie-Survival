namespace Markwardt.ZombieSurvival;

public class SoakTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [12345, 7];

    private static bool StandableAround(ZoneInfo zone, Vector2 center, float halfWidth, float halfHeight)
    {
        for (float y = -halfHeight; y <= halfHeight; y += 3f)
        {
            for (float x = -halfWidth; x <= halfWidth; x += 3f)
            {
                if (zone.CanStand(center + new Vector2(x, y)))
                {
                    return true;
                }
            }
        }

        return false;
    }

    [Test]
    public void ATallPanelKeepsAReadableScaleAndScrollsWhileOneThatFitsIsLeftAlone()
    {
        Vector2 screen = new(640f, 360f);
        ModalPanel.FitScale(new Vector2(400f, 200f), screen).ShouldBe(1f);
        float tall = ModalPanel.FitScale(new Vector2(500f, 450f), screen);
        tall.ShouldBeGreaterThanOrEqualTo(ModalPanel.MinimumScale);
        tall.ShouldBeLessThanOrEqualTo(1f);
        float wide = ModalPanel.FitScale(new Vector2(700f, 300f), screen);
        wide.ShouldBeLessThan(1f);
        (700f * wide).ShouldBeLessThanOrEqualTo(640f);
        ModalPanel.FitScale(new Vector2(900f, 300f), screen).ShouldBe(ModalPanel.MinimumScale);
        ModalPanel.FitScale(Vector2.Zero, screen).ShouldBe(1f);
    }

    [Test]
    public void EveryGateArrivesOnGroundThatCanBeStoodOn()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            foreach (GateInfo gate in city.Gates)
            {
                GateInfo other = city.Other(gate);
                ZoneInfo zone = city.Zones[other.ZoneId];
                zone.CanStand(zone.Arrival(other), true).ShouldBeTrue($"seed {seed} gate {gate.Id} {gate.Kind} arrives inside a blocker of {zone.Name}");
            }
        }
    }

    [Test]
    public void EveryGateOfATunnelCanBeWalkedToFromEveryOtherGate()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            foreach (ZoneInfo tunnel in city.Zones.Where(z => z.Kind == ZoneKind.Tunnel))
            {
                tunnel.Gates.Count.ShouldBeGreaterThan(1, $"tunnel {tunnel.Name} is a dead end");
                foreach (GateInfo from in tunnel.Gates)
                {
                    foreach (GateInfo to in tunnel.Gates.Where(g => g.Id != from.Id))
                    {
                        city.Navigation(tunnel.Id).FindPath(tunnel.Arrival(from), tunnel.Standing(to), 200000).ShouldNotBeNull($"seed {seed} tunnel {tunnel.Name} gate {from.Id} to {to.Id}");
                    }
                }
            }
        }
    }

    [Test]
    public void EveryContainerHasSomewhereToStandInsideItsSearchWindow()
    {
        CityMap city = TestCities.Get(seeds[0]);
        foreach (ZoneInfo room in city.Zones.Where(z => z.IsRoom))
        {
            foreach (ContainerInfo container in room.Containers)
            {
                PlacedProp prop = room.Props[container.PropIndex];
                StandableAround(room, container.UsePoint, (prop.Def.Width / 2f) + 10f, 15f).ShouldBeTrue($"{container.Name} in room {room.Id}");
            }
        }
    }

    [Test]
    public void EveryItemThatContainersAndEventsCanHoldExistsInTheCatalog()
    {
        foreach (ContainerKind kind in Enum.GetValues<ContainerKind>().Where(k => k != ContainerKind.None))
        {
            foreach ((string id, float weight) in LootTable.Entries(kind))
            {
                ItemCatalog.Exists(id).ShouldBeTrue($"{kind} holds unknown item {id}");
                weight.ShouldBeGreaterThan(0f);
            }
        }

        foreach (District district in Enum.GetValues<District>())
        {
            foreach ((string id, float _) in LootTable.DistrictPool(district))
            {
                ItemCatalog.Exists(id).ShouldBeTrue($"{district} holds unknown item {id}");
            }

            foreach ((string id, int count) in LootTable.Event(SeededRandom.From(3, 4), district, 6))
            {
                ItemCatalog.Exists(id).ShouldBeTrue($"{district} event gives unknown item {id}");
                count.ShouldBeGreaterThan(0);
            }
        }
    }

    [Test]
    public void RollsForEveryKindBuildingAndDistrictOnlyGiveKnownItemsInPositiveCounts()
    {
        for (int seed = 0; seed < 3; seed++)
        {
            foreach (ContainerKind kind in Enum.GetValues<ContainerKind>().Where(k => k != ContainerKind.None))
            {
                foreach (BuildingType building in Enum.GetValues<BuildingType>())
                {
                    foreach (District district in Enum.GetValues<District>())
                    {
                        foreach ((string id, int count) in LootTable.Roll(SeededRandom.From(seed, 9), kind, building, district))
                        {
                            ItemCatalog.Exists(id).ShouldBeTrue($"{kind} in {building} ({district}) rolled unknown item {id}");
                            count.ShouldBeGreaterThan(0);
                        }
                    }
                }
            }
        }
    }

    [Test]
    public void ACampaignSurvivesAJsonRoundTripThroughTheSaveFile()
    {
        CityMap city = CityMap.Generate(seeds[0]);
        CampaignState campaign = new(city.Sources, city.OutpostPoint) { NodeCount = city.Nodes.Count };
        BuildingInfo home = city.Buildings.First(b => !b.IsManor);
        campaign.SetBase(home.Id);
        campaign.AddOutpost(city.Nodes[0].Id).ShouldBeTrue();
        campaign.Block(city.Nodes[0].Id).ShouldBeTrue();
        campaign.AddProject(BaseProjects.Kitchen).ShouldBeTrue();
        campaign.AddProject(BaseProjects.VehicleBay).ShouldBeTrue();
        SaveData save = new() { Seed = seeds[0], Campaign = campaign.ToData(), Stash = new Dictionary<string, int> { ["beans"] = 4 }, Searched = ["3:1"], ClearedRubble = [0] };
        string json = JsonSerializer.Serialize(save);
        SaveData back = JsonSerializer.Deserialize<SaveData>(json)!;
        JsonSerializer.Serialize(back).ShouldBe(json);
        CampaignState restored = new(city.Sources, city.OutpostPoint) { NodeCount = city.Nodes.Count };
        restored.Load(back.Campaign, city.Buildings.Count);
        restored.Base.ShouldBe(home.Id);
        restored.Outposts.ShouldBe(campaign.Outposts, ignoreOrder: true);
        restored.Blocked.ShouldBe(campaign.Blocked, ignoreOrder: true);
        restored.Projects.ShouldBe(campaign.Projects, ignoreOrder: true);
    }
}
