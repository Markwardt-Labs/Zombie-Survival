namespace Markwardt.ZombieSurvival;

public class ElitesTests(Node testScene) : TestClass(testScene)
{
    private static readonly CityMap city = CityMap.Generate(5);

    [Test]
    public void EverySourceHasOneEliteInItsBuildingAndThePlanIsTheSameEveryTime()
    {
        List<EliteSpawn> plan = ElitePlan.Plan(city.Sources, 5);
        plan.Count.ShouldBe(city.Sources.Count);
        plan.Select(e => e.Source).ShouldBe(city.Sources.Keys.OrderBy(k => (int)k));
        foreach (EliteSpawn spawn in plan)
        {
            spawn.Building.ShouldBe(city.Sources[spawn.Source]);
            spawn.District.ShouldBe(SourceCatalog.Of(spawn.Source).District);
        }

        ElitePlan.Plan(city.Sources, 5).ShouldBe(plan);
    }

    [Test]
    public void EachDistrictIsGuardedByItsCharacteristicKind()
    {
        ElitePlan.KindFor(SourceKind.Food, District.Suburbs, 1).ShouldBe(ZombieKind.Brute);
        ElitePlan.KindFor(SourceKind.Water, District.Midtown, 1).ShouldBe(ZombieKind.Riot);
        ElitePlan.KindFor(SourceKind.Power, District.Downtown, 1).ShouldBe(ZombieKind.Stalker);
        ElitePlan.KindFor(SourceKind.HeavyWeapons, District.Military, 1).ShouldBe(ZombieKind.Soldier);
        ElitePlan.KindFor(SourceKind.BeaconPower, District.Waterfront, 1).ShouldBe(ZombieKind.Grinder);
        ElitePlan.KindFor(SourceKind.AlarmHardware, District.OldTown, 1).ShouldBe(ZombieKind.Warden);
        ElitePlan.KindFor(SourceKind.Labs, District.Medical, 1).ShouldBeOneOf(ZombieKind.Bloater, ZombieKind.Burned, ZombieKind.Crawler);
        ElitePlan.KindFor(SourceKind.HeavyIndustry, District.Industrial, 1).ShouldBeOneOf(ZombieKind.HiveMother, ZombieKind.Brute);
        HashSet<ZombieKind> medical = Enumerable.Range(1, 60).Select(seed => ElitePlan.KindFor(SourceKind.Labs, District.Medical, seed)).ToHashSet();
        medical.Count.ShouldBeGreaterThan(1);
        Enumerable.Range(1, 60).Select(seed => ElitePlan.KindFor(SourceKind.HeavyIndustry, District.Industrial, seed)).ToHashSet().Count.ShouldBe(2);
        foreach (int seed in Enumerable.Range(1, 20))
        {
            ElitePlan.KindFor(SourceKind.Labs, District.Medical, seed).ShouldBe(ElitePlan.KindFor(SourceKind.Labs, District.Medical, seed));
        }
    }

    [Test]
    public void OnlyTheAlarmHardwareHasAWardenAndTheTownKeepsItsRevenants()
    {
        foreach (EliteSpawn spawn in ElitePlan.Plan(city.Sources, 5).Where(e => e.District == District.OldTown))
        {
            spawn.Kind.ShouldBe(spawn.Source == SourceKind.AlarmHardware ? ZombieKind.Warden : ZombieKind.Revenant);
        }

        ElitePlan.Plan(city.Sources, 5).Count(e => e.Kind == ZombieKind.Warden).ShouldBeLessThanOrEqualTo(1);
    }

    [Test]
    public void EliteHealthIsTripleAtTheFirstGroupAndGrowsFortyPercentPerGroup()
    {
        ElitePlan.HealthFactor(ZombieKind.Brute, 1).ShouldBe(3f, 0.0001f);
        ElitePlan.HealthFactor(ZombieKind.Brute, 2).ShouldBe(4.2f, 0.0001f);
        ElitePlan.HealthFactor(ZombieKind.Riot, 3).ShouldBe(5.4f, 0.0001f);
        ElitePlan.HealthFactor(ZombieKind.Riot, 99).ShouldBe(ElitePlan.HealthFactor(ZombieKind.Riot, 5));
        ElitePlan.HealthFactor(ZombieKind.Warden, 5).ShouldBe(1f);
        ElitePlan.HealthFactor(ZombieKind.Grinder, 1).ShouldBeLessThan(3f);
        ElitePlan.DamageFactor.ShouldBe(1.4f);
        float eliteBrute = ZombieStats.For(ZombieKind.Brute, 1).Health * ElitePlan.HealthFactor(ZombieKind.Brute, 1);
        eliteBrute.ShouldBe(ZombieStats.For(ZombieKind.Brute).Health * 3f, 0.001f);
    }

    [Test]
    public void EveryEliteDropsMedkitsHeavyPartsAndOnlyRealItems()
    {
        foreach (ZombieKind kind in Enum.GetValues<ZombieKind>())
        {
            List<(string Id, int Count)> loot = ElitePlan.Loot(kind, 5);
            loot.ShouldContain(l => l.Id == "medkit" && l.Count == 2);
            loot.Count.ShouldBeGreaterThanOrEqualTo(2);
            foreach ((string id, int count) in loot)
            {
                ItemCatalog.Exists(id).ShouldBeTrue();
                count.ShouldBeInRange(1, ItemCatalog.Get(id).MaxStack);
            }

            ElitePlan.Loot(kind, 5).ShouldBe(loot);
        }
    }

    [Test]
    public void ASourceStaysGuardedUntilItsEliteDiesAndTheStateRoundTrips()
    {
        EliteRoster roster = new(ElitePlan.Plan(city.Sources, 5));
        SourceKind source = city.Sources.Keys.First();
        roster.Guarded(source).ShouldBeTrue();
        roster.Kill(source).ShouldBeTrue();
        roster.Kill(source).ShouldBeFalse();
        roster.Guarded(source).ShouldBeFalse();
        roster.IsKilled(source).ShouldBeTrue();
        roster.Guarded(city.Sources.Keys.Last()).ShouldBeTrue();

        EliteRoster loaded = new(ElitePlan.Plan(city.Sources, 5));
        loaded.Load(new EliteData { Killed = [.. roster.ToData().Killed, "Nonsense", nameof(SourceKind.Food) + "x"] });
        loaded.Killed.ShouldBe([source]);
        roster.In(city.Sources[source])!.Source.ShouldBe(source);
        roster.In(-5).ShouldBeNull();
    }

    [Test]
    public void AGuardedSourceCannotBeConnectedUntilItsEliteIsDead()
    {
        CampaignState campaign = new(new Dictionary<SourceKind, int> { [SourceKind.Food] = 1 }, id => new Vector2(id * 100f, 0));
        campaign.SetBase(0);
        campaign.IsConnected(SourceKind.Food).ShouldBeTrue();
        EliteRoster roster = new([new EliteSpawn(SourceKind.Food, 1, ZombieKind.Brute, District.Suburbs)]);
        campaign.GuardedByElite = roster.Guarded;
        campaign.IsConnected(SourceKind.Food).ShouldBeFalse();
        campaign.IsComplete(1).ShouldBeFalse();
        roster.Kill(SourceKind.Food);
        campaign.IsConnected(SourceKind.Food).ShouldBeTrue();
        campaign.IsComplete(1).ShouldBeTrue();
    }

    [Test]
    public void TheEliteSpotIsOnTheFloorNearTheMiddleAndNeverChanges()
    {
        foreach (EliteSpawn spawn in ElitePlan.Plan(city.Sources, 5))
        {
            BuildingInfo building = city.Buildings[spawn.Building];
            ZoneInfo room = city.Zones[building.Rooms[0]];
            Vector2 spot = GameWorld.EliteSpot(room);
            spot.ShouldBe(GameWorld.EliteSpot(room));
            room.CanStand(spot).ShouldBeTrue();
            Math.Abs(spot.X - (room.Width / 2f)).ShouldBeLessThan(room.Width / 2f);
        }
    }
}
