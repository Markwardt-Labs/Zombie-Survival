namespace Markwardt.ZombieSurvival;

public class LocationTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    // The kinds and buildings a player searches at an ordinary rate: a spread of everything that holds papers and a good share that holds none.
    private static readonly (ContainerKind Kind, BuildingType Building)[] searches =
    [
        (ContainerKind.Bookcase, BuildingType.House), (ContainerKind.Desk, BuildingType.Office), (ContainerKind.Drawers, BuildingType.Apartments), (ContainerKind.Bookcase, BuildingType.Library),
        (ContainerKind.Cabinet, BuildingType.Clinic), (ContainerKind.Lab, BuildingType.Hospital), (ContainerKind.Mailbox, BuildingType.Manor), (ContainerKind.Kiosk, BuildingType.Manor),
        (ContainerKind.Locker, BuildingType.PoliceStation), (ContainerKind.Counter, BuildingType.CornerShop), (ContainerKind.Shelf, BuildingType.Supermarket), (ContainerKind.Fridge, BuildingType.House),
        (ContainerKind.Wardrobe, BuildingType.House), (ContainerKind.Tools, BuildingType.Garage), (ContainerKind.Dumpster, BuildingType.Manor), (ContainerKind.Vehicle, BuildingType.Manor),
    ];

    private static LocationDirectory Directory(int seed)
    {
        CityMap city = TestCities.Get(seed);
        List<SurvivorEncounter> survivors = SurvivorPlanner.Plan(city.Buildings, city.Zones, seed);
        List<SurvivorEncounter> specialists = SpecialistPlanner.Plan(city.Buildings, city.Zones, seed, city.DistrictOf, survivors.Select(e => e.Id).ToHashSet());
        HashSet<int> excluded = [.. survivors.Select(e => e.Id), .. specialists.Select(e => e.Building), .. city.Sources.Values];
        return new LocationDirectory(city, survivors, specialists, SpecialPlanner.Plan(city.Buildings, city.Zones, seed, city.DistrictOf, excluded));
    }

    private static LocationGate Tier(int group)
        => new(group, group >= SpecialistCatalog.Group, group >= 3 ? 7 : group);

    private static LocationInfo Fake(LocationKind kind, int value, int group = 0, District district = District.Suburbs)
        => new() { Id = new LocationId(kind, value), Name = "x", Noun = "x", Zone = 0, X = 0f, Point = Vector2.Zero, District = district, Group = group };

    [Test]
    public void EveryKindOfLocationIdSurvivesItsSavedText()
    {
        foreach (LocationId id in new[] { LocationId.Of(SourceKind.Fuel), LocationId.Of(Specialist.Scout), LocationId.OfPlace(12), LocationId.OfSurvivor(40), LocationId.BaseId, new LocationId(LocationKind.Outpost, 7), new LocationId(LocationKind.Node, CampaignState.NodeBase + 2) })
        {
            LocationId.TryParse(id.Key, out LocationId back).ShouldBeTrue(id.Key);
            back.ShouldBe(id);
        }

        LocationId.OfPlace(12).Key.ShouldBe("Place:12");
        LocationId.Of(SourceKind.Food).Key.ShouldBe("Source:Food");
        LocationId.TryParse("Source:Nonsense", out _).ShouldBeFalse();
        LocationId.TryParse("Nonsense:3", out _).ShouldBeFalse();
        LocationId.TryParse("", out _).ShouldBeFalse();
        LocationId.TryParse(null, out _).ShouldBeFalse();
    }

    [Test]
    public void TheGateKeepsSourcesAndSpecialistsToTheTierAndPlacesToTheDistrictsReached()
    {
        LocationInfo source = Fake(LocationKind.Source, 0, 3);
        LocationDiscoveryRules.IsEligible(source, new LocationGate(2, false, 7)).ShouldBeFalse();
        LocationDiscoveryRules.IsEligible(source, new LocationGate(3, false, 0)).ShouldBeTrue();
        LocationInfo specialist = Fake(LocationKind.Specialist, 0, SpecialistCatalog.Group);
        LocationDiscoveryRules.IsEligible(specialist, new LocationGate(5, false, 7)).ShouldBeFalse();
        LocationDiscoveryRules.IsEligible(specialist, new LocationGate(SpecialistCatalog.Group - 1, true, 7)).ShouldBeFalse();
        LocationDiscoveryRules.IsEligible(specialist, new LocationGate(SpecialistCatalog.Group, true, 0)).ShouldBeTrue();
        LocationInfo place = Fake(LocationKind.Place, 3, 0, District.Downtown);
        LocationDiscoveryRules.IsEligible(place, new LocationGate(5, true, (int)District.Midtown)).ShouldBeTrue();
        LocationDiscoveryRules.IsEligible(place, new LocationGate(5, true, (int)District.Suburbs)).ShouldBeFalse();
        LocationDiscoveryRules.IsEligible(Fake(LocationKind.Survivor, 5), new LocationGate(1, false, 0)).ShouldBeTrue();
    }

    [Test]
    public void EveryRouteOfDiscoveryOnlyNamesWhatTheTierAllows()
    {
        foreach (int seed in seeds)
        {
            LocationDirectory directory = Directory(seed);
            CityMap city = TestCities.Get(seed);
            foreach (int group in new[] { 1, 2, 3, 4, 5 })
            {
                LocationGate gate = Tier(group);
                List<LocationInfo> pool = LocationDiscoveryRules.Pool(directory, _ => false, gate);
                pool.ShouldNotBeEmpty($"seed {seed} group {group}");
                pool.ShouldAllBe(l => LocationDiscoveryRules.IsEligible(l, gate) && l.Id.Kind != LocationKind.Survivor);
                pool.Where(l => l.Id.Kind == LocationKind.Source).ShouldAllBe(l => l.Group <= group);
                pool.Where(l => l.Id.Kind == LocationKind.Specialist).ShouldAllBe(l => group >= SpecialistCatalog.Group);

                // A search, a map, a parchment map and a rumour all draw from the pool, so none can name more.
                for (int i = 0; i < 40; i++)
                {
                    SeededRandom random = SeededRandom.From(seed, group, i);
                    if (InformationRules.Roll(random, 2f, 40f, pool, District.Suburbs).Found is { } hit)
                    {
                        pool.ShouldContain(hit);
                    }

                    LocationDiscoveryRules.FragmentPicks(random, pool, District.Midtown, i % 2 == 0).ShouldAllBe(l => pool.Contains(l));
                    pool.ShouldContain(InformationRules.Pick(random, pool, District.Downtown));
                }

                // Entering a building and the reach of an outpost only name eligible locations too.
                foreach (BuildingInfo building in city.Buildings.Where(b => directory.InBuilding(b.Id).Any()))
                {
                    LocationDiscoveryRules.OnEntering(directory, building.Id, _ => false, gate).ShouldAllBe(l => LocationDiscoveryRules.IsEligible(l, gate));
                }

                foreach (LocationInfo anchor in directory.All.Take(30))
                {
                    LocationDiscoveryRules.Neighbours(directory, anchor.Point, CampaignState.OutpostRange, _ => false, gate).ShouldAllBe(l => LocationDiscoveryRules.IsEligible(l, gate) && l.Point.DistanceTo(anchor.Point) <= CampaignState.OutpostRange);
                }
            }

            // Nothing of a later group is named at the first tier by any route.
            LocationGate first = Tier(1);
            LocationDiscoveryRules.Pool(directory, _ => false, first).Where(l => l.Id.Kind is LocationKind.Source or LocationKind.Specialist).ShouldAllBe(l => l.Id.Kind == LocationKind.Source && l.Group == 1);
            foreach (LocationInfo late in directory.All.Where(l => l.Id.Kind is LocationKind.Source or LocationKind.Specialist && l.Group > 1))
            {
                LocationDiscoveryRules.OnEntering(directory, late.Building, _ => false, first).ShouldNotContain(late);
                LocationDiscoveryRules.Neighbours(directory, late.Point, 10f, _ => false, first).ShouldNotContain(late);
            }
        }
    }

    [Test]
    public void ReachingTheNextTierMakesNewLocationsPossibleButDoesNotRevealThem()
    {
        LocationDirectory directory = Directory(4);
        HashSet<LocationId> known = [];
        List<LocationInfo> first = LocationDiscoveryRules.Pool(directory, known.Contains, Tier(1));
        known.UnionWith(first.Select(l => l.Id));
        LocationDiscoveryRules.Pool(directory, known.Contains, Tier(1)).ShouldBeEmpty();
        List<LocationInfo> next = LocationDiscoveryRules.Pool(directory, known.Contains, Tier(2));
        next.ShouldNotBeEmpty();
        next.ShouldAllBe(l => !known.Contains(l.Id));
        next.Where(l => l.Id.Kind == LocationKind.Source).ShouldAllBe(l => l.Group == 2);
    }

    [Test]
    public void OnlyContainersThatHoldPapersCanNameALocationAndPlacesThatKeepRecordsHoldMore()
    {
        InformationRules.Weight(ContainerKind.Fridge, BuildingType.House).ShouldBe(0f);
        InformationRules.Weight(ContainerKind.Vending, BuildingType.Manor).ShouldBe(0f);
        InformationRules.Weight(ContainerKind.Bookcase, BuildingType.House).ShouldBe(1f);
        InformationRules.Weight(ContainerKind.Bookcase, BuildingType.Library).ShouldBeGreaterThan(InformationRules.Weight(ContainerKind.Bookcase, BuildingType.House));
        InformationRules.Weight(ContainerKind.Desk, BuildingType.Office).ShouldBeGreaterThan(InformationRules.Weight(ContainerKind.Desk, BuildingType.House));
        InformationRules.Weight(ContainerKind.Locker, BuildingType.PoliceStation).ShouldBeGreaterThan(InformationRules.Weight(ContainerKind.Locker, BuildingType.House));
        foreach (ContainerKind kind in Enum.GetValues<ContainerKind>())
        {
            InformationRules.KindWeight(kind).ShouldBeInRange(0f, 1f);
        }

        InformationRules.KindWeight(ContainerKind.None).ShouldBe(0f);
    }

    [Test]
    public void TheChanceRisesWithPityNeverFallsAndStopsAtTheCap()
    {
        foreach (float weight in new[] { 0.1f, 0.5f, 1f, 2f })
        {
            float previous = 0f;
            for (float pity = 0f; pity < 60f; pity += 0.5f)
            {
                float chance = InformationRules.Chance(weight, pity);
                chance.ShouldBeGreaterThanOrEqualTo(previous);
                chance.ShouldBeLessThanOrEqualTo(InformationRules.MaxChance);
                previous = chance;
            }

            if (weight >= 1f)
            {
                previous.ShouldBe(InformationRules.MaxChance, 0.0001f);
            }
        }

        InformationRules.Chance(0f, 100f).ShouldBe(0f);
        InformationRules.Chance(1f, 0f).ShouldBe(InformationRules.BaseChance, 0.0001f);
        InformationRules.Chance(1f, -5f).ShouldBe(InformationRules.BaseChance, 0.0001f);
    }

    [Test]
    public void AMissRaisesThePityAFindResetsItAndAnEmptySearchChangesNothing()
    {
        LocationDirectory directory = Directory(4);
        List<LocationInfo> pool = LocationDiscoveryRules.Pool(directory, _ => false, Tier(1));
        float pity = 0f;
        bool found = false;
        for (int i = 0; i < 400 && !found; i++)
        {
            InformationResult result = InformationRules.Roll(SeededRandom.From(4, 8800, i), 1f, pity, pool, District.Suburbs);
            if (result.Found == null)
            {
                result.Pity.ShouldBeGreaterThan(pity);
                result.Pity.ShouldBe(InformationRules.Fruitless(1f, pity), 0.0001f);
            }
            else
            {
                result.Pity.ShouldBe(0f);
                found = true;
            }

            pity = result.Pity;
        }

        found.ShouldBeTrue();
        InformationRules.Roll(SeededRandom.From(4, 1), 0f, 3f, pool, District.Suburbs).ShouldBe(new InformationResult(null, 3f));
        InformationRules.Roll(SeededRandom.From(4, 1), 1f, 3f, [], District.Suburbs).ShouldBe(new InformationResult(null, 3f));
        InformationRules.Fruitless(0.1f, 2f).ShouldBe(2.1f, 0.0001f);
        InformationRules.Fruitless(5f, 2f).ShouldBe(3f, 0.0001f);
    }

    [Test]
    public void ARollIsTheSameForTheSameStreamAndStateAndNothingDecidesItButTheStream()
    {
        LocationDirectory directory = Directory(15);
        List<LocationInfo> pool = LocationDiscoveryRules.Pool(directory, _ => false, Tier(2));
        for (int i = 0; i < 60; i++)
        {
            InformationRules.Roll(SeededRandom.From(15, 8800, i), 1.2f, 3f, pool, District.Midtown).ShouldBe(InformationRules.Roll(SeededRandom.From(15, 8800, i), 1.2f, 3f, pool, District.Midtown));
        }

        // The same container gives different answers to players who know different things.
        HashSet<LocationId> seen = [];
        for (int i = 0; i < 200; i++)
        {
            if (InformationRules.Roll(SeededRandom.From(15, 8800, i), 2f, 50f, pool, District.Midtown).Found is { } hit)
            {
                seen.Add(hit.Id);
            }
        }

        seen.Count.ShouldBeGreaterThan(5);
    }

    [Test]
    public void SourcesWeighMoreThanSpecialistsAndPlacesAndNearAndRequiredOnesFirstButNothingWeighsZero()
    {
        LocationInfo source = Fake(LocationKind.Source, 0, 1, District.Midtown);
        LocationInfo late = Fake(LocationKind.Source, 1, 2, District.Midtown);
        LocationInfo specialist = Fake(LocationKind.Specialist, 0, 3, District.Midtown);
        LocationInfo place = Fake(LocationKind.Place, 1, 0, District.Midtown);
        InformationRules.PickWeight(source, District.Midtown, 1).ShouldBeGreaterThan(InformationRules.PickWeight(late, District.Midtown, 1));
        InformationRules.PickWeight(late, District.Midtown, 1).ShouldBeGreaterThan(InformationRules.PickWeight(specialist, District.Midtown, 1));
        InformationRules.PickWeight(specialist, District.Midtown, 1).ShouldBeGreaterThan(InformationRules.PickWeight(place, District.Midtown, 1));
        InformationRules.PickWeight(place, District.Midtown, 1).ShouldBeGreaterThan(InformationRules.PickWeight(place, District.Waterfront, 1));
        InformationRules.PickWeight(place, District.Suburbs, 1).ShouldBeGreaterThan(InformationRules.PickWeight(place, District.Waterfront, 1));
        foreach (LocationInfo each in new[] { source, late, specialist, place })
        {
            foreach (District here in Enum.GetValues<District>())
            {
                InformationRules.PickWeight(each, here, 1).ShouldBeGreaterThan(0f);
            }
        }

        // Over many draws every member of a pool is named by some search.
        List<LocationInfo> pool = [source, late, specialist, place];
        HashSet<LocationId> named = [];
        for (int i = 0; i < 400; i++)
        {
            named.Add(InformationRules.Pick(SeededRandom.From(1, i), pool, District.Midtown).Id);
        }

        named.Count.ShouldBe(4);
    }

    [Test]
    public void AMapFragmentNamesOneOrTwoNewLocationsAndNeverRepeatsOne()
    {
        LocationDirectory directory = Directory(12345);
        List<LocationInfo> pool = LocationDiscoveryRules.Pool(directory, _ => false, Tier(1));
        int twos = 0;
        for (int i = 0; i < 300; i++)
        {
            List<LocationInfo> picks = LocationDiscoveryRules.FragmentPicks(SeededRandom.From(12345, 8803, i), pool, District.Suburbs, false);
            picks.Count.ShouldBeInRange(1, 2);
            picks.Distinct().Count().ShouldBe(picks.Count);
            twos += picks.Count == 2 ? 1 : 0;
        }

        twos.ShouldBeGreaterThan(0);
        twos.ShouldBeLessThan(300);
        LocationDiscoveryRules.FragmentPicks(SeededRandom.From(1, 1), [], District.Suburbs, true).ShouldBeEmpty();
        LocationDiscoveryRules.FragmentPicks(SeededRandom.From(1, 1), pool.Take(1).ToList(), District.Suburbs, true).Count.ShouldBe(1);
    }

    [Test]
    public void SearchingAtAPlausibleRateFindsEverySourceAndSpecialistQuicklyAndEveryPlaceEventuallyAtEveryTier()
    {
        foreach (int seed in seeds)
        {
            LocationDirectory directory = Directory(seed);
            for (int group = 1; group <= SourceCatalog.GroupCount; group++)
            {
                LocationGate gate = Tier(group);
                List<int> importantRolls = [];
                List<int> allRolls = [];
                for (int trial = 0; trial < 30; trial++)
                {
                    SeededRandom pace = SeededRandom.From(seed, group, trial);
                    HashSet<LocationId> known = [];
                    float pity = 0f;
                    int rolls = 0;
                    int important = -1;
                    while (rolls < 4000)
                    {
                        List<LocationInfo> pool = LocationDiscoveryRules.Pool(directory, known.Contains, gate);
                        if (pool.Count == 0)
                        {
                            break;
                        }

                        if (important < 0 && !pool.Any(l => l.Id.Kind != LocationKind.Place))
                        {
                            important = rolls;
                        }

                        (ContainerKind kind, BuildingType building) = searches[pace.Int(0, searches.Length)];
                        float weight = InformationRules.Weight(kind, building);
                        District here = (District)pace.Int(0, Math.Min(8, group + 2));
                        InformationResult result = InformationRules.Roll(pace, weight, pity, pool, here);
                        pity = result.Pity;
                        if (weight > 0f)
                        {
                            rolls++;
                        }

                        if (result.Found is { } found)
                        {
                            LocationDiscoveryRules.IsEligible(found, gate).ShouldBeTrue();
                            known.Add(found.Id).ShouldBeTrue();
                        }
                    }

                    LocationDiscoveryRules.Pool(directory, known.Contains, gate).ShouldBeEmpty($"seed {seed} group {group} trial {trial}");
                    allRolls.Add(rolls);
                    importantRolls.Add(important < 0 ? rolls : important);
                }

                Percentile(importantRolls, 0.95f).ShouldBeLessThanOrEqualTo(group == 1 ? 70 : 260, $"seed {seed} group {group} sources and specialists");
                Percentile(allRolls, 0.95f).ShouldBeLessThanOrEqualTo(400, $"seed {seed} group {group} everything");
            }
        }
    }

    [Test]
    public void TheFirstSourcesOfTheFirstTierComeWithinAFewDozenSearchesForAlmostEveryPlayer()
    {
        LocationDirectory directory = Directory(4);
        LocationGate gate = Tier(1);
        List<int> firstThree = [];
        for (int trial = 0; trial < 200; trial++)
        {
            SeededRandom pace = SeededRandom.From(4, 77, trial);
            HashSet<LocationId> known = [];
            float pity = 0f;
            int rolls = 0;
            while (directory.All.Count(l => l.Id.Kind == LocationKind.Source && l.Group == 1 && !known.Contains(l.Id)) > 0 && rolls < 2000)
            {
                (ContainerKind kind, BuildingType building) = searches[pace.Int(0, searches.Length)];
                float weight = InformationRules.Weight(kind, building);
                InformationResult result = InformationRules.Roll(pace, weight, pity, LocationDiscoveryRules.Pool(directory, known.Contains, gate), District.Suburbs);
                pity = result.Pity;
                rolls += weight > 0f ? 1 : 0;
                if (result.Found != null)
                {
                    known.Add(result.Found.Id);
                }
            }

            firstThree.Add(rolls);
        }

        Percentile(firstThree, 0.95f).ShouldBeLessThanOrEqualTo(70);
        Percentile(firstThree, 0.5f).ShouldBeLessThanOrEqualTo(40);
    }

    [Test]
    public void TheBookKeepsWhatWasFoundInOrderAndNeverTheBaseOrOutposts()
    {
        LocationBook book = new();
        book.Add(LocationId.Of(SourceKind.Fuel)).ShouldBeTrue();
        book.Add(LocationId.Of(SourceKind.Fuel)).ShouldBeFalse();
        book.Add(LocationId.OfPlace(4)).ShouldBeTrue();
        book.Add(LocationId.BaseId).ShouldBeFalse();
        book.Add(new LocationId(LocationKind.Outpost, 3)).ShouldBeFalse();
        book.Add(new LocationId(LocationKind.Node, CampaignState.NodeBase)).ShouldBeFalse();
        book.Pity = 2.5f;
        book.Track(LocationId.OfPlace(4));
        LocationData data = JsonSerializer.Deserialize<LocationData>(JsonSerializer.Serialize(book.ToData()))!;
        LocationBook again = new();
        again.Load(data);
        again.Known.ShouldBe([LocationId.Of(SourceKind.Fuel), LocationId.OfPlace(4)]);
        again.Pity.ShouldBe(2.5f);
        again.Tracked.ShouldBe(LocationId.OfPlace(4));
        again.Load(null);
        again.Known.ShouldBeEmpty();
        again.Tracked.ShouldBeNull();
        again.Load(new LocationData { Known = ["Source:Food", "Garbage", "Place:x", "Source:Food"], Tracked = "Garbage", Pity = -4f });
        again.Known.ShouldBe([LocationId.Of(SourceKind.Food)]);
        again.Tracked.ShouldBeNull();
        again.Pity.ShouldBe(0f);
    }

    [Test]
    public void MergingATwinCopyOnlyAddsAndTakesTheTrackingOfTheClient()
    {
        LocationBook host = new();
        host.Add(LocationId.Of(SourceKind.Food));
        host.Pity = 4f;
        LocationBook client = new();
        client.Add(LocationId.Of(SourceKind.Fuel));
        client.Track(LocationId.Of(SourceKind.Fuel));
        host.Merge(client.ToData());
        host.Known.ShouldBe([LocationId.Of(SourceKind.Food), LocationId.Of(SourceKind.Fuel)]);
        host.Pity.ShouldBe(4f);
        host.Tracked.ShouldBe(LocationId.Of(SourceKind.Fuel));
        host.Merge(null);
        host.Known.Count.ShouldBe(2);
    }

    [Test]
    public void AnOldSaveKeepsItsSourcesPlacesRumoursSurvivorsAndTrackedSource()
    {
        LocationDirectory directory = Directory(4);
        SourceKind[] revealed = [SourceKind.Food, SourceKind.Fuel, SourceKind.Materials];
        SpecialLocation place = SpecialCatalog.All[2];
        LocationInfo hiding = directory.All.First(l => l.Id.Kind == LocationKind.Survivor);
        LocationInfo noteTarget = directory.All.Where(l => l.Id.Kind == LocationKind.Survivor).Skip(1).First();
        LocationInfo fuel = directory.Find(LocationId.Of(SourceKind.Fuel))!;
        List<HeardRumor> heard =
        [
            new() { Key = place.RumorKey, Place = 3, Label = RumorCatalog.Seen },
            new() { Key = "survivor", Place = hiding.Building },
            new() { Key = "source", Place = fuel.Building, Label = "Fuel" },
            new() { Key = "loot", Place = 1 },
        ];
        LocationData data = LocationDiscoveryRules.FromOldSave(directory, revealed, true, [Specialist.Engineer], heard, [noteTarget.Building, -1], "Fuel");
        List<LocationId> known = data.Known.Select(k => LocationId.TryParse(k, out LocationId id) ? id : default).ToList();
        known.ShouldContain(LocationId.Of(SourceKind.Food));
        known.ShouldContain(LocationId.Of(SourceKind.Fuel));
        known.ShouldContain(LocationId.Of(SourceKind.Materials));
        known.ShouldNotContain(LocationId.Of(SourceKind.LightWeapons));
        known.ShouldContain(LocationId.OfPlace(place.Id));
        known.ShouldContain(hiding.Id);
        known.ShouldContain(noteTarget.Id);
        foreach (Specialist each in Enum.GetValues<Specialist>().Where(s => directory.Find(LocationId.Of(s)) != null))
        {
            known.ShouldContain(LocationId.Of(each));
        }

        known.Distinct().Count().ShouldBe(known.Count);
        data.Tracked.ShouldBe("Source:Fuel");
        LocationDiscoveryRules.FromOldSave(directory, [], false, [], [], [], "").Known.ShouldBeEmpty();
        LocationDiscoveryRules.FromOldSave(directory, [], false, [], [], [], "Nonsense").Tracked.ShouldBeEmpty();
    }

    [Test]
    public void AnOldPlayerSaveHasNoLocationsAndANewOneRoundTrips()
    {
        PlayerSave old = JsonSerializer.Deserialize<PlayerSave>("{\"Health\":55,\"Tracking\":\"Food\"}")!;
        old.Locations.ShouldBeNull();
        old.Tracking.ShouldBe("Food");
        PlayerSave save = new() { Locations = new LocationData { Known = ["Source:Food", "Place:3"], Pity = 1.5f, Tracked = "Place:3" } };
        PlayerSave back = JsonSerializer.Deserialize<PlayerSave>(JsonSerializer.Serialize(save))!;
        back.Locations!.Known.ShouldBe(["Source:Food", "Place:3"]);
        back.Locations.Tracked.ShouldBe("Place:3");
        PlayerSave left = PlayerSave.Departed(save, null, [], [], 80f, 1, Vector2.Zero, -1);
        left.Locations.ShouldBe(save.Locations);
        PlayerSave fresh = PlayerSave.Departed(save, null, [], [], 80f, 1, Vector2.Zero, -1, null, null, new LocationData { Known = ["Source:Fuel"] });
        fresh.Locations!.Known.ShouldBe(["Source:Fuel"]);
    }

    [Test]
    public void EveryKindOfLocationResolvesToAValidPointForTheCompass()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            LocationDirectory directory = Directory(seed);
            CampaignState campaign = new(city.Sources, city.OutpostPoint) { NodeCount = city.Nodes.Count };
            BuildingInfo home = city.Buildings.First(b => !b.IsManor && b.Rooms.Count > 0);
            BuildingInfo post = city.Buildings.First(b => !b.IsManor && b.Rooms.Count > 0 && b.Id != home.Id);
            campaign.SetBase(home.Id);
            campaign.AddOutpost(post.Id);
            campaign.AddOutpost(city.Nodes[0].Id);
            List<LocationInfo> all = [.. directory.All];
            all.Add(directory.Resolve(LocationId.BaseId, campaign)!);
            all.Add(directory.Resolve(new LocationId(LocationKind.Outpost, post.Id), campaign)!);
            all.AddRange(city.Nodes.Select(n => directory.Resolve(new LocationId(LocationKind.Node, n.Id), campaign)!));
            foreach (LocationInfo info in all)
            {
                info.ShouldNotBeNull();
                info.Zone.ShouldBeInRange(0, city.Zones.Count - 1);
                float.IsFinite(info.Point.X).ShouldBeTrue(info.Id.Key);
                float.IsFinite(info.Point.Y).ShouldBeTrue(info.Id.Key);
                float.IsFinite(CampaignState.Bearing(city.ZonePoint(city.StartZone, 100f), info.Point)).ShouldBeTrue(info.Id.Key);
                info.Name.ShouldNotBeNullOrEmpty();
                if (info.Building >= 0)
                {
                    info.Building.ShouldBeInRange(0, city.Buildings.Count - 1);
                }
            }

            directory.Resolve(new LocationId(LocationKind.Outpost, 99999), campaign).ShouldBeNull();
            directory.Resolve(new LocationId(LocationKind.Node, 3), campaign).ShouldBeNull();
            directory.Resolve(new LocationId(LocationKind.Base, 0), new CampaignState(city.Sources, city.OutpostPoint)).ShouldBeNull();
            CampaignState.Bearing(Vector2.Zero, new Vector2(10f, 0f)).ShouldBe(0f, 0.0001f);
            CampaignState.Bearing(new Vector2(3f, 3f), new Vector2(3f, 3f)).ShouldBe(0f);
        }
    }

    [Test]
    public void EverySourceSpecialistAndPlaceOfAWorldIsInADifferentRealBuilding()
    {
        foreach (int seed in seeds)
        {
            LocationDirectory directory = Directory(seed);
            directory.All.Count(l => l.Id.Kind == LocationKind.Source).ShouldBe(TestCities.Get(seed).Sources.Count);
            directory.All.Count(l => l.Id.Kind == LocationKind.Specialist).ShouldBe(4);
            directory.All.Count(l => l.Id.Kind == LocationKind.Place).ShouldBeGreaterThan(10);
            List<LocationInfo> places = directory.All.Where(l => l.Id.Kind == LocationKind.Place).ToList();
            places.Select(l => l.Building).Distinct().Count().ShouldBe(places.Count, $"seed {seed}");
            List<LocationInfo> sources = directory.All.Where(l => l.Id.Kind == LocationKind.Source).ToList();
            sources.Select(l => l.Building).Distinct().Count().ShouldBe(sources.Count, $"seed {seed}");
            HashSet<int> taken = directory.All.Where(o => o.Id.Kind == LocationKind.Source || o.Id.Kind == LocationKind.Specialist).Select(o => o.Building).ToHashSet();
            places.Any(p => taken.Contains(p.Building)).ShouldBeFalse();
            directory.Find(LocationId.Of(SourceKind.Food)).ShouldNotBeNull();
            directory.Find(LocationId.BaseId).ShouldBeNull();
        }
    }

    [Test]
    public void TheSpecialistGroupIsTheGroupOfCommunications()
    {
        SpecialistCatalog.Group.ShouldBe(SourceCatalog.Of(SourceKind.Communications).Group);
    }

    [Test]
    public void SourcesOfARevealedGroupAreEligibleButNotKnownUntilFound()
    {
        Dictionary<SourceKind, int> sites = new() { [SourceKind.Food] = 0, [SourceKind.LightWeapons] = 1 };
        CampaignState campaign = new(sites, id => new Vector2(id * 100f, 0f));
        LocationGate gate = LocationGate.Of(campaign, 0);
        gate.RevealedGroups.ShouldBe(1);
        gate.SpecialistsKnown.ShouldBeFalse();
        campaign.Revealed().Select(d => d.Kind).ShouldBe([SourceKind.Food]);
        new LocationBook().Known.ShouldBeEmpty();
    }

    [Test]
    public void ATypicalSearchRateKeepsTheNumberOfInformationRollsPerMinuteModest()
    {
        double weighted = searches.Sum(s => InformationRules.Weight(s.Kind, s.Building)) / searches.Length;
        weighted.ShouldBeInRange(0.2, 0.7);
        (InformationRules.BaseChance * weighted).ShouldBeLessThan(0.2f);
    }

    private static int Percentile(List<int> values, float fraction)
    {
        List<int> sorted = values.Order().ToList();
        return sorted[Math.Min(sorted.Count - 1, (int)MathF.Ceiling(fraction * sorted.Count) - 1)];
    }
}
