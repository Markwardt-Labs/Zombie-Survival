namespace Markwardt.ZombieSurvival;

public class WorldObjectTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void AnUnsearchedUnlockedContainerShowsNothing()
    {
        ContainerLook look = ContainerLooks.Of(ContainerKind.Drawers, LockKind.None, false, false);
        look.Opened.ShouldBeFalse();
        look.Padlock.ShouldBe(PadlockState.None);
        look.Key.ShouldBe(0);
    }

    [Test]
    public void ALockedContainerWearsAShutPadlockThatHangsOpenOncePicked()
    {
        ContainerLooks.Of(ContainerKind.Locker, LockKind.Pick, false, false).Padlock.ShouldBe(PadlockState.Shut);
        ContainerLook picked = ContainerLooks.Of(ContainerKind.Locker, LockKind.Pick, true, false);
        picked.Padlock.ShouldBe(PadlockState.Open);
        picked.Opened.ShouldBeTrue();
    }

    [Test]
    public void ASafeHasADoorInsteadOfAPadlockAndItSwingsAfterTheKey()
    {
        ContainerLooks.Of(ContainerKind.Safe, LockKind.Key, false, false).Padlock.ShouldBe(PadlockState.None);
        ContainerLooks.Of(ContainerKind.Safe, LockKind.Key, true, false).Opened.ShouldBeTrue();
        ContainerLooks.OpeningOf(ContainerKind.Safe).ShouldBe(ContainerOpening.Safe);
    }

    [Test]
    public void TheSafehouseCacheIsFullUntilSearchedAndFullAgainAfterTheRefill()
    {
        ContainerLooks.Of(ContainerKind.Crate, LockKind.None, false, true).Full.ShouldBeTrue();
        ContainerLooks.Of(ContainerKind.Crate, LockKind.None, true, true).Full.ShouldBeFalse();
        ContainerLooks.Of(ContainerKind.Crate, LockKind.None, false, true).Full.ShouldBeTrue();
        ContainerLooks.Of(ContainerKind.Crate, LockKind.None, false, false).Full.ShouldBeFalse();
    }

    [Test]
    public void EveryStateOfAContainerHasItsOwnKey()
    {
        HashSet<int> keys = [];
        foreach (bool searched in new[] { false, true })
        {
            foreach (LockKind lockKind in new[] { LockKind.None, LockKind.Pick })
            {
                keys.Add(ContainerLooks.Of(ContainerKind.Cabinet, lockKind, searched, false).Key);
            }
        }

        keys.Count.ShouldBe(4);
    }

    [Test]
    public void EveryKindOfContainerOpensWithARoomForItsDrawing()
    {
        foreach (ContainerKind kind in Enum.GetValues<ContainerKind>())
        {
            ContainerOpening opening = ContainerLooks.OpeningOf(kind);
            ContainerLooks.Lift(opening).ShouldBeInRange(0, 8);
            ContainerLooks.Pad(opening).ShouldBeInRange(0, 8);
        }

        ContainerLooks.OpeningOf(ContainerKind.Crate).ShouldBe(ContainerOpening.Lid);
        ContainerLooks.OpeningOf(ContainerKind.Fridge).ShouldBe(ContainerOpening.Door);
        ContainerLooks.OpeningOf(ContainerKind.Desk).ShouldBe(ContainerOpening.Drawer);
    }

    [Test]
    public void EveryPlannedLockOfACityMatchesItsPadlock()
    {
        CityMap city = TestCities.Get(15);
        int locked = 0;
        foreach (ZoneInfo zone in city.Zones)
        {
            foreach (ContainerInfo box in zone.Containers)
            {
                LockKind lockKind = LockPlan.KindOf(15, zone.Id, box.Id, zone.District, box.Kind);
                PadlockState shut = ContainerLooks.Of(box.Kind, lockKind, false, false).Padlock;
                (shut == PadlockState.Shut).ShouldBe(lockKind == LockKind.Pick);
                locked += shut == PadlockState.Shut ? 1 : 0;
            }
        }

        locked.ShouldBeGreaterThan(0);
    }

    [Test]
    public void APickedPlantShowsBareUntilItRegrowsAndABarrelShowsItsWater()
    {
        ForageState state = new();
        ForageLook.PlantPicked(state, 5, 0.0).ShouldBeFalse();
        state.Pick(5, 100.0).ShouldBeTrue();
        ForageLook.PlantPicked(state, 5, 101.0).ShouldBeTrue();
        ForageLook.PlantPicked(state, 5, 100.0 + ForageRules.RegrowSeconds + 1.0).ShouldBeFalse();
        ForageLook.BarrelLevel(-3).ShouldBe(0);
        ForageLook.BarrelLevel(99).ShouldBe(ForageRules.BarrelCapacity);
        ForageSite barrel = new() { Id = 9, Zone = 0, Kind = ForageKind.Barrel, Position = Vector2.Zero, District = District.Suburbs };
        state.SetWater(9, 3);
        ForageLook.Key(barrel, state, 0.0).ShouldBe(3);
    }

    [Test]
    public void ASecretPieceSlidesAsideAndLeavesAGapInsideItsPicture()
    {
        foreach (SecretKind kind in Enum.GetValues<SecretKind>())
        {
            Vector2 size = new(40f, 30f);
            (Vector2 shift, Rect2 gap) = SecretMoves.Move(kind, size);
            shift.X.ShouldBeInRange(5f, 16f);
            shift.Y.ShouldBe(0f);
            gap.Position.X.ShouldBe(0f);
            (gap.Position.Y + gap.Size.Y).ShouldBe(size.Y);
            gap.Size.X.ShouldBeGreaterThan(shift.X);
        }
    }

    [Test]
    public void PayCratesGrowWithDoneJobsUpToThree()
    {
        ContractRules.PayoutCrates(0).ShouldBe(0);
        ContractRules.PayoutCrates(2).ShouldBe(2);
        ContractRules.PayoutCrates(40).ShouldBe(3);
    }

    [Test]
    public void TheLastDealOfAVisitTravelsToEveryMachine()
    {
        TradeVisit visit = new() { Id = 3, LastOffer = 2, Deals = 4 };
        TradeVisit? copy = TradeVisit.FromJson(visit.ToJson());
        copy.ShouldNotBeNull();
        copy.LastOffer.ShouldBe(2);
        copy.Deals.ShouldBe(4);
        new TradeVisit().LastOffer.ShouldBe(-1);
    }
}
