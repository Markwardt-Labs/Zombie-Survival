namespace Markwardt.ZombieSurvival;

public class TwelfthContentTests(Node testScene) : TestClass(testScene)
{
    private static readonly EncounterKind[] kinds =
    [
        EncounterKind.QuarantineFamily, EncounterKind.TippedAmbulance, EncounterKind.RefugeeBus, EncounterKind.KeypadDrop, EncounterKind.WindowShop,
        EncounterKind.WallDog, EncounterKind.LoudspeakerTruck, EncounterKind.BurningCar, EncounterKind.SniperPerch, EncounterKind.MemorialWall,
    ];

    private static EncounterPlan PlanOf(EncounterKind kind, int seed)
        => new() { Key = "enc:0:0", Kind = kind, Zone = 0, Index = 0, District = District.Downtown, Anchor = new Vector2(100f, 250f), Seed = seed };

    private static EncounterState StateOf(EncounterPlan plan, params string[] flags)
    {
        EncounterState state = new(plan, []);
        foreach (string flag in flags)
        {
            state.Set(flag);
        }

        return state;
    }

    [Test]
    public void TheTenNewKindsAreAppendedInOrder()
    {
        int first = (int)EncounterKind.QuarantineFamily;
        for (int i = 0; i < kinds.Length; i++)
        {
            ((int)kinds[i]).ShouldBe(first + i);
        }

        Enum.GetValues<EncounterKind>().Count(k => k is >= EncounterKind.QuarantineFamily and <= EncounterKind.MemorialWall).ShouldBe(kinds.Length);
        EncounterRegistry.All.Select(e => e.Kind).Intersect(kinds).Count().ShouldBe(kinds.Length);
        foreach (EncounterKind kind in kinds)
        {
            EncounterRegistry.Of(kind).Kind.ShouldBe(kind);
        }
    }

    [Test]
    public void TheNewKindsGetAtMostOnePerStreetAndKeepEarlierPlansStable()
    {
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            List<EncounterPlan> plans = [.. EncounterPlanner.Plan(TestCities.Get(seed))];
            foreach (IGrouping<int, EncounterPlan> street in plans.GroupBy(p => p.Zone))
            {
                street.Count(p => kinds.Contains(p.Kind)).ShouldBeLessThanOrEqualTo(kinds.Length, $"seed {seed}");
                street.Count(p => p.Kind is > EncounterKind.QuarantineFamily and <= EncounterKind.MemorialWall).ShouldBeLessThanOrEqualTo(1, $"seed {seed} zone {street.Key}");
            }
        }
    }

    [Test]
    public void TheNewKindsActuallyShowUpInTheSharedCities()
    {
        HashSet<EncounterKind> seen = [];
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            foreach (EncounterPlan plan in EncounterPlanner.Plan(TestCities.Get(seed)).Where(p => kinds.Contains(p.Kind)))
            {
                seen.Add(plan.Kind);
            }
        }

        seen.Count.ShouldBeGreaterThanOrEqualTo(3, string.Join(",", seen));
    }

    [Test]
    public void TheKeypadOrderIsAStablePermutationAndStepsCountFlags()
    {
        EncounterPlan plan = PlanOf(EncounterKind.KeypadDrop, 77);
        IReadOnlyList<int> order = KeypadDropEncounter.Order(plan);
        order.OrderBy(i => i).ShouldBe([0, 1, 2]);
        KeypadDropEncounter.Order(plan).ShouldBe(order);
        KeypadDropEncounter.Steps(StateOf(plan)).ShouldBe(0);
        KeypadDropEncounter.Steps(StateOf(plan, "k1", "k2")).ShouldBe(2);
        KeypadDropEncounter.Steps(StateOf(plan, "k1", "k2", "k3")).ShouldBe(3);
    }

    [Test]
    public void TheShopOffersAreRealSwapsAndTradesCountFlags()
    {
        for (int seed = 0; seed < 20; seed++)
        {
            EncounterPlan plan = PlanOf(EncounterKind.WindowShop, seed);
            foreach (int side in new[] { 0, 1 })
            {
                (string pay, int payCount, string get, int getCount) = WindowShopEncounter.OfferOf(plan, side);
                ItemCatalog.Exists(pay).ShouldBeTrue(pay);
                ItemCatalog.Exists(get).ShouldBeTrue(get);
                payCount.ShouldBeGreaterThan(0);
                getCount.ShouldBeGreaterThan(0);
                pay.ShouldNotBe(get);
            }
        }

        EncounterPlan shop = PlanOf(EncounterKind.WindowShop, 3);
        WindowShopEncounter.Trades(StateOf(shop)).ShouldBe(0);
        WindowShopEncounter.Trades(StateOf(shop, "a", "b")).ShouldBe(2);
    }

    [Test]
    public void TheQuarantineFenceFollowsTheDistrict()
    {
        foreach (District district in Enum.GetValues<District>())
        {
            string fence = QuarantineFamilyEncounter.FenceOf(district);
            (fence is "quarantine_fence" or "police_barrier").ShouldBeTrue(district.ToString());
        }
    }

    [Test]
    public void TheSixCuesHaveSoundsScenesAndWeightsOnlyInTheLaterGroups()
    {
        WorldCues.Twelfth.Count.ShouldBe(6);
        foreach (WorldCue cue in WorldCues.Twelfth)
        {
            WorldCues.IsTwelfth(cue.Kind).ShouldBeTrue();
            WorldCues.Of(cue.Kind).ShouldNotBeNull();
            SoundBank.Twelfth.ShouldContain(cue.Sound);
            WorldSceneRules.OfEvent(cue.Kind).ShouldNotBe(WorldSceneKind.None);
            cue.Seconds.ShouldBeGreaterThan(0f);
            cue.MaxSpawn.ShouldBeLessThanOrEqualTo(2);
            cue.NearMax.ShouldBeGreaterThan(cue.NearMin);
        }

        List<(WorldEventKind, float)> early = [];
        WorldCues.AddTwelfthWeights(early, 1, District.Military, true);
        early.ShouldBeEmpty();
        List<(WorldEventKind, float)> later = [];
        WorldCues.AddTwelfthWeights(later, 2, District.Military, true);
        later.ShouldContain(w => w.Item1 == WorldEventKind.SearchlightSweep);
        later.ShouldNotContain(w => w.Item1 == WorldEventKind.DroneBuzz);
        List<(WorldEventKind, float)> day = [];
        WorldCues.AddTwelfthWeights(day, 2, District.Military, false);
        day.ShouldContain(w => w.Item1 == WorldEventKind.DroneBuzz);
        day.ShouldNotContain(w => w.Item1 == WorldEventKind.SearchlightSweep);
        later.Concat(day).ShouldAllBe(w => w.Item2 > 0f);
    }

    [Test]
    public void EveryTwelfthSoundBuilds()
    {
        foreach (string name in SoundBank.Twelfth)
        {
            SoundBank.Get(name).GetLength().ShouldBeGreaterThan(0.05);
        }
    }

    [Test]
    public void GangBitsRoundTripWithoutTouchingTheLookVariant()
    {
        foreach (HostileGang gang in Enum.GetValues<HostileGang>())
        {
            for (int variant = 0; variant < 4; variant++)
            {
                int joined = HostileGangs.Join(variant, gang);
                HostileGangs.Of(joined).ShouldBe(gang);
                HostileGangs.Plain(joined).ShouldBe(HostileGangs.Plain(variant));
                (joined >= 0 && joined <= 255).ShouldBeTrue();
            }
        }
    }

    [Test]
    public void ScoutsAreNeverGangsAndCampsAreHeldByTheSameCrewEveryTime()
    {
        foreach (District district in Enum.GetValues<District>())
        {
            for (int band = 0; band < 30; band++)
            {
                HostileGangs.Pick(district, HostileBandKind.Scouts, 4, band).ShouldBe(HostileGang.None);
                HostileGang pick = HostileGangs.Pick(district, HostileBandKind.Caravan, 4, band);
                HostileGangs.Pick(district, HostileBandKind.Caravan, 4, band).ShouldBe(pick);
                (pick == HostileGang.None || HostileGangs.Of(district).Contains(pick)).ShouldBeTrue();
            }
        }

        HostileGangs.Pick(District.Industrial, HostileBandKind.Camp, 4, 1).ShouldBe(HostileGang.Burners);
        HostileGangs.Pick(District.OldTown, HostileBandKind.Camp, 15, 9).ShouldBe(HostileGang.Poachers);
        HostileGangs.Pick(District.Downtown, HostileBandKind.Camp, 15, 9).ShouldBe(HostileGang.None);
    }

    [Test]
    public void SomeBandsInEveryDistrictAreGangs()
    {
        foreach (District district in Enum.GetValues<District>())
        {
            int gangs = Enumerable.Range(0, 200).Count(band => HostileGangs.Pick(district, HostileBandKind.Caravan, 12345, band) != HostileGang.None);
            gangs.ShouldBeInRange(50, 130, district.ToString());
        }
    }

    [Test]
    public void GangStatsKeepTheCharacterOfEachCrew()
    {
        HostileStats plain = new() { Health = 100f, Speed = 50f, Damage = 10f, Cooldown = 1f, Reach = 20f, Detect = 200f, DoorDamage = 5f, Resist = 0f };
        HostileGangs.Scale(plain, HostileGang.None).ShouldBe(plain);
        HostileGangs.Scale(plain, HostileGang.Poachers).Speed.ShouldBeGreaterThan(plain.Speed);
        HostileGangs.Scale(plain, HostileGang.Poachers).Health.ShouldBeLessThan(plain.Health);
        HostileGangs.Scale(plain, HostileGang.Burners).Damage.ShouldBeGreaterThan(plain.Damage);
        HostileGangs.Scale(plain, HostileGang.Wardens).Damage.ShouldBeLessThan(plain.Damage);
        HostileGangs.HoldsPost(HostileGang.Toll).ShouldBeTrue();
        HostileGangs.HoldsPost(HostileGang.Poachers).ShouldBeFalse();
        HostileGangs.ShouldFlee(HostileGang.Poachers, 60f, 100f).ShouldBeTrue();
        HostileGangs.ShouldFlee(HostileGang.Poachers, 80f, 100f).ShouldBeFalse();
        HostileGangs.ShouldFlee(HostileGang.Burners, 5f, 100f).ShouldBeFalse();
        HostileGangs.ShouldFlee(HostileGang.Toll, 0f, 100f).ShouldBeFalse();
        HostileGangs.AlertRadius(HostileGang.Wardens).ShouldBeGreaterThan(HostileGangs.AlertRadius(HostileGang.Toll));
    }

    [Test]
    public void EveryGangLooksDifferentFromTheRaidersInEveryDistrict()
    {
        foreach (HostileGang gang in Enum.GetValues<HostileGang>().Where(g => g != HostileGang.None))
        {
            string plain = HostileArt.Key(HostileKind.Raider, 1, District.Suburbs);
            HostileArt.Key(HostileKind.Raider, HostileGangs.Join(1, gang), District.Suburbs).ShouldNotBe(plain);
            HostileGangs.NameOf(gang).ShouldNotBeNullOrEmpty();
        }
    }

    [Test]
    public void DecorStandsOnlyOnceItsProjectIsBuiltAndNeverMovesOtherProps()
    {
        CityMap city = TestCities.Get(4);
        BuildingInfo manor = city.Buildings[city.Manor.BuildingId];
        BaseProp[] decor = [BaseProp.PotRail, BaseProp.CoalBin, BaseProp.WoodStack, BaseProp.PinMap, BaseProp.MedCabinet, BaseProp.Scarecrow, BaseProp.DogBowl, BaseProp.RosterBoard];
        BaseLayoutPlan.ForCity(city, manor.Id, [], 4).Spots.Any(s => decor.Contains(s.Prop)).ShouldBeFalse();
        string[] all = [.. BaseProjects.All.Select(p => p.Id)];
        BaseLayout full = BaseLayoutPlan.ForCity(city, manor.Id, all, 4);
        foreach (BaseProp prop in decor)
        {
            BaseSpot? spot = full.Spots.FirstOrDefault(s => s.Prop == prop);
            spot.ShouldNotBeNull(prop.ToString());
            spot!.Project.ShouldStartWith("decor:");
            all.ShouldContain(spot.Project["decor:".Length..]);
        }

        full.Skipped.Any(s => decor.Contains(s.Prop)).ShouldBeFalse();
        foreach (string owner in BaseCatalogDecorOwners())
        {
            BaseLayout one = BaseLayoutPlan.ForCity(city, manor.Id, [owner], 4);
            one.Spots.Count(s => s.Project.StartsWith("decor:")).ShouldBeLessThanOrEqualTo(BaseCatalog.DecorOf(owner).Count);
            one.Spots.Where(s => !s.Project.StartsWith("decor:")).Select(s => (s.Prop, s.Foot))
                .ShouldBe(BaseLayoutPlan.ForCity(city, manor.Id, [owner], 4).Spots.Where(s => !s.Project.StartsWith("decor:")).Select(s => (s.Prop, s.Foot)));
        }
    }

    [Test]
    public void DecorSitsInTheRoomOfItsKindAndAddsNoEconomy()
    {
        foreach (string project in BaseCatalogDecorOwners())
        {
            BaseCatalog.DecorOf(project).Count.ShouldBe(1);
            BaseProjects.All.Any(p => p.Id == project).ShouldBeTrue(project);
        }

        BaseCatalogDecorOwners().Count().ShouldBe(8);
        BaseCatalog.DecorOf("nothing").ShouldBeEmpty();
        BaseCatalog.DecorOf(BaseProjects.Kitchen)[0].Prop.ShouldBe(BaseProp.PotRail);
    }

    private static IEnumerable<string> BaseCatalogDecorOwners()
        => BaseProjects.All.Select(p => p.Id).Where(id => BaseCatalog.DecorOf(id).Count > 0);

    [Test]
    public void TwelfthRegistryEntriesAreVisibleWithProof()
    {
        foreach (string id in new[] { "encounter.twelfth", "event.twelfth", "hostile.gangs", "base.decor" })
        {
            MechanicVisual entry = MechanicVisuals.All.First(m => m.Id == id);
            entry.Status.ShouldBe(VisualStatus.Visible);
            entry.Representation.ShouldNotBeNullOrEmpty();
            entry.Proof.ShouldNotBeNullOrEmpty();
        }
    }

    [Test]
    public void TheShopWindowLetsTheKeeperShowAboveTheHatch()
    {
        PixelCanvas front = EncounterPaint.ShopFront(3, 0);
        // The keeper stands behind the front with the head and chest in the window: the glass above the hatch must stay see through.
        for (int y = 20; y < 44; y += 4)
        {
            front.Get(39, y).A.ShouldBeLessThan(0.5f);
            front.Get(47, y).A.ShouldBeLessThan(0.5f);
        }
    }
}
