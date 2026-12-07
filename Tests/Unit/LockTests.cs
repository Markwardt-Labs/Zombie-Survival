namespace Markwardt.ZombieSurvival;

public class LockTests(Node testScene) : TestClass(testScene)
{
    private static Func<string, int> Bag(params string[] ids)
        => id => ids.Count(i => i == id);

    [Test]
    public void TheLockPlanIsTheSameEveryTimeAndDiffersBetweenContainers()
    {
        for (int i = 0; i < 200; i++)
        {
            LockPlan.KindOf(77, 5, i, District.Downtown, ContainerKind.Desk).ShouldBe(LockPlan.KindOf(77, 5, i, District.Downtown, ContainerKind.Desk));
        }

        List<LockKind> kinds = Enumerable.Range(0, 400).Select(i => LockPlan.KindOf(77, 5, i, District.Downtown, ContainerKind.Desk)).ToList();
        kinds.ShouldContain(LockKind.Pick);
        kinds.ShouldContain(LockKind.None);
        Enumerable.Range(0, 400).Select(i => LockPlan.KindOf(78, 5, i, District.Downtown, ContainerKind.Desk)).SequenceEqual(kinds).ShouldBeFalse();
    }

    [Test]
    public void AboutTwelvePercentAreLockedInDistrictsAndSixPercentInSuburbsAndMidtown()
    {
        float Rate(District district)
        {
            int locked = 0;
            int total = 0;
            for (int zone = 0; zone < 60; zone++)
            {
                for (int container = 0; container < 100; container++)
                {
                    total++;
                    locked += LockPlan.KindOf(4242, zone, container, district, ContainerKind.Cabinet) == LockKind.Pick ? 1 : 0;
                }
            }

            return locked / (float)total;
        }

        Rate(District.Suburbs).ShouldBeInRange(0.045f, 0.075f);
        Rate(District.Midtown).ShouldBeInRange(0.045f, 0.075f);
        foreach (District district in new[] { District.Downtown, District.Medical, District.Military, District.Industrial, District.Waterfront, District.OldTown })
        {
            Rate(district).ShouldBeInRange(0.10f, 0.14f);
        }
    }

    [Test]
    public void OpenFurnitureIsNeverLockedAndSafesAlwaysNeedAKey()
    {
        foreach (ContainerKind kind in new[] { ContainerKind.Fridge, ContainerKind.Shelf, ContainerKind.Bookcase, ContainerKind.Counter })
        {
            LockLoop(kind).ShouldBe(LockKind.None);
        }

        LockLoop(ContainerKind.Safe).ShouldBe(LockKind.Key);
        LockPlan.Lockable(ContainerKind.Safe).ShouldBeFalse();
        LockPlan.Lockable(ContainerKind.Locker).ShouldBeTrue();
    }

    private static LockKind LockLoop(ContainerKind kind)
    {
        HashSet<LockKind> seen = [];
        for (int i = 0; i < 300; i++)
        {
            seen.Add(LockPlan.KindOf(9, 3, i, District.OldTown, kind));
        }

        seen.Count.ShouldBe(1);
        return seen.First();
    }

    [Test]
    public void ASafeNeedsItsOwnKeyAndNothingElseOpensIt()
    {
        string keyId = LockPlan.KeyFor(5, 8, 2);
        LockPlan.KeyIds.ShouldContain(keyId);
        keyId.ShouldBe(LockPlan.KeyFor(5, 8, 2));
        string other = LockPlan.KeyIds.First(k => k != keyId);
        LockRules.MethodFor(LockKind.Key, keyId, Bag(keyId), null).ShouldBe(LockMethod.Key);
        LockRules.MethodFor(LockKind.Key, keyId, Bag(other), null).ShouldBe(LockMethod.None);
        LockRules.MethodFor(LockKind.Key, keyId, Bag("oldkey", "lockpick"), "crowbar").ShouldBe(LockMethod.None);
        Enumerable.Range(0, 100).Select(i => LockPlan.KeyFor(5, 8, i)).Distinct().Count().ShouldBe(LockPlan.KeyIds.Length);
        LockPlan.IsKey("key_a").ShouldBeTrue();
        LockPlan.IsKey("oldkey").ShouldBeFalse();
        ItemCatalog.Exists("key_a").ShouldBeTrue();
        ItemCatalog.Exists("key_b").ShouldBeTrue();
    }

    [Test]
    public void AnOrdinaryLockTakesTheOldKeyThenALockpickThenAForcingTool()
    {
        LockRules.MethodFor(LockKind.Pick, string.Empty, Bag("oldkey", "lockpick"), "crowbar").ShouldBe(LockMethod.Key);
        LockRules.MethodFor(LockKind.Pick, string.Empty, Bag("lockpick"), "crowbar").ShouldBe(LockMethod.Lockpick);
        LockRules.MethodFor(LockKind.Pick, string.Empty, Bag(), "crowbar").ShouldBe(LockMethod.Force);
        LockRules.MethodFor(LockKind.Pick, string.Empty, Bag(), "hammer").ShouldBe(LockMethod.Force);
        LockRules.MethodFor(LockKind.Pick, string.Empty, Bag(), "screwdriver").ShouldBe(LockMethod.Force);
        LockRules.MethodFor(LockKind.Pick, string.Empty, Bag(), "bat").ShouldBe(LockMethod.None);
        LockRules.MethodFor(LockKind.Pick, string.Empty, Bag(), null).ShouldBe(LockMethod.None);
        LockRules.MethodFor(LockKind.None, string.Empty, Bag("lockpick"), null).ShouldBe(LockMethod.None);
    }

    [Test]
    public void PickingTakesFiveSecondsForcingEightAndForcingWearsTheToolBy20()
    {
        LockRules.SecondsOf(LockMethod.Lockpick).ShouldBe(5f);
        LockRules.SecondsOf(LockMethod.Force).ShouldBe(8f);
        LockRules.SecondsOf(LockMethod.Key).ShouldBeLessThan(2f);
        LockRules.ForceWear.ShouldBe(20);
        LockRules.ConsumedBy(LockMethod.Key, "key_a", false).ShouldBe("key_a");
        LockRules.ConsumedBy(LockMethod.Key, "key_a", true).ShouldBe("oldkey");
        LockRules.ConsumedBy(LockMethod.Lockpick, string.Empty, true).ShouldBeNull();
        LockRules.ConsumedBy(LockMethod.Force, string.Empty, true).ShouldBeNull();
    }

    [Test]
    public void ThePromptsNameWhatIsNeededAndWhatWillBeUsed()
    {
        LockRules.Prompt(LockKind.Pick, LockMethod.Lockpick, string.Empty, "Cabinet", null).ShouldBe("E  Pick the lock (lockpick set)");
        LockRules.Prompt(LockKind.Pick, LockMethod.None, string.Empty, "Cabinet", null).ShouldBe("Locked: needs a lockpick set or a key");
        LockRules.Prompt(LockKind.Pick, LockMethod.Force, string.Empty, "Cabinet", "Crowbar").ShouldContain("Crowbar");
        LockRules.Prompt(LockKind.Key, LockMethod.None, "key_a", "Safe", null).ShouldContain("brass key");
        LockRules.Prompt(LockKind.Key, LockMethod.Key, "key_b", "Safe", null).ShouldContain("iron key");
    }

    [Test]
    public void ALockedContainerKeepsTheBestOfSeveralLootRolls()
    {
        List<(string Id, int Count)> junk = [("cloth", 1)];
        List<(string Id, int Count)> good = [("machete", 1), ("medkit", 1)];
        LockRules.Best([junk, good, junk]).ShouldBe(good);
        LockRules.Best([good, junk]).ShouldBe(good);
        LockRules.Value(good).ShouldBeGreaterThan(LockRules.Value(junk));
        double plain = 0;
        double locked = 0;
        for (int i = 0; i < 300; i++)
        {
            SeededRandom a = SeededRandom.From(8, i);
            plain += LockRules.Value(LootTable.Roll(a, ContainerKind.Desk, BuildingType.Office));
            SeededRandom b = SeededRandom.From(8, i);
            List<List<(string Id, int Count)>> rolls = [];
            for (int r = 0; r < LockRules.BetterRolls; r++)
            {
                rolls.Add(LootTable.Roll(b, ContainerKind.Desk, BuildingType.Office));
            }

            locked += LockRules.Value(LockRules.Best(rolls));
        }

        locked.ShouldBeGreaterThan(plain);
    }

    [Test]
    public void AKeyPlanPicksTheSameCandidateEveryTimeAndNothingFromNothing()
    {
        List<(int Zone, int Container)> candidates = Enumerable.Range(0, 50).Select(i => (i / 5, i % 5)).ToList();
        (int Zone, int Container)? pick = KeyPlan.Place(3, District.Military, "key_a", candidates);
        pick.ShouldNotBeNull();
        candidates.ShouldContain(pick!.Value);
        KeyPlan.Place(3, District.Military, "key_a", candidates).ShouldBe(pick);
        KeyPlan.Place(3, District.Military, "key_a", []).ShouldBeNull();
        KeyPlan.Needed(["key_b", "key_a", "key_b"]).ShouldBe(new[] { "key_a", "key_b" });
    }

    [Test]
    public void EverySafeOfACityHasItsKeyInAnOrdinaryContainerOfTheSameDistrict()
    {
        foreach (int seed in new[] { 12345, 777 })
        {
            CityMap city = CityMap.Generate(seed);
            Dictionary<(int Zone, int Container), string> placed = KeyPlan.PlanAll(city, seed);
            foreach (ZoneInfo room in city.Zones.Where(z => z.IsRoom && !city.Buildings[z.BuildingId].IsManor))
            {
                foreach (ContainerInfo safe in room.Containers.Where(c => c.Kind == ContainerKind.Safe))
                {
                    string keyId = LockPlan.KeyFor(seed, room.Id, safe.Id);
                    KeyValuePair<(int Zone, int Container), string> entry = placed.First(p => p.Value == keyId && city.Zones[p.Key.Zone].District == room.District);
                    (int Zone, int Container) at = entry.Key;
                    ZoneInfo keyRoom = city.Zones[at.Zone];
                    keyRoom.Containers[at.Container].Kind.ShouldNotBe(ContainerKind.Safe);
                    LockPlan.KindOf(seed, keyRoom.Id, at.Container, keyRoom.District, keyRoom.Containers[at.Container].Kind).ShouldBe(LockKind.None);
                }
            }
        }
    }

    [Test]
    public void ARealCityLocksSomeContainersAndMoreOutsideTheSuburbs()
    {
        CityMap city = CityMap.Generate(12345);
        int lockedBasic = 0;
        int totalBasic = 0;
        int lockedDistrict = 0;
        int totalDistrict = 0;
        foreach (ZoneInfo room in city.Zones.Where(z => z.IsRoom && !city.Buildings[z.BuildingId].IsManor))
        {
            foreach (ContainerInfo container in room.Containers.Where(c => c.Kind != ContainerKind.Safe))
            {
                bool locked = LockPlan.KindOf(12345, room.Id, container.Id, room.District, container.Kind) == LockKind.Pick;
                if (room.District <= District.Midtown)
                {
                    totalBasic++;
                    lockedBasic += locked ? 1 : 0;
                }
                else
                {
                    totalDistrict++;
                    lockedDistrict += locked ? 1 : 0;
                }
            }
        }

        totalBasic.ShouldBeGreaterThan(50);
        lockedBasic.ShouldBeGreaterThan(0);
        if (totalDistrict > 50)
        {
            (lockedDistrict / (float)totalDistrict).ShouldBeGreaterThan(lockedBasic / (float)totalBasic * 0.9f);
        }
    }

    [Test]
    public void FurnitureYouCanStillSearchBeatsAStaircaseInReachButSearchedFurnitureDoesNot()
    {
        Vector2 use = new(300f, 200f);
        ContainerReach.Reaches(use, 40f, new Vector2(300f, 200f)).ShouldBeTrue();
        ContainerReach.Reaches(use, 40f, new Vector2(329f, 214f)).ShouldBeTrue();
        ContainerReach.Reaches(use, 40f, new Vector2(331f, 200f)).ShouldBeFalse();
        ContainerReach.Reaches(use, 40f, new Vector2(300f, 216f)).ShouldBeFalse();
        ContainerReach.BeatsStairs(true, false).ShouldBeTrue();
        ContainerReach.BeatsStairs(true, true).ShouldBeFalse();
        ContainerReach.BeatsStairs(false, false).ShouldBeFalse();
        ContainerReach.Score(use, new Vector2(310f, 205f)).ShouldBeLessThan(ContainerReach.Score(use, new Vector2(320f, 210f)));
    }

    [Test]
    public void TheCrowbarAndHammerHaveRecipesSoForcingToolsCanBeMade()
    {
        Recipes.Find("crowbar").ShouldNotBeNull();
        Recipes.Find("hammer").ShouldNotBeNull();
        Recipes.Find("lockpick").ShouldNotBeNull();
    }
}
