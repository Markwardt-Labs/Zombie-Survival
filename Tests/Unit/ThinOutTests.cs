namespace Markwardt.ZombieSurvival;

public class ThinOutTests(Node testScene) : TestClass(testScene)
{
    private static ThinCandidate Zombie(int id, float distance, bool attacking = false, bool seen = false, bool isProtected = false, bool canLeave = true)
        => new(id, distance, attacking, seen, isProtected, canLeave);

    [Test]
    public void TheCrowdFallsToAQuarterAfterThreeMinutesAndToAFewAfterSevenAndNeverRises()
    {
        ThinOutRules.Remaining(24, 0f).ShouldBe(24);
        ThinOutRules.Remaining(24, ThinOutRules.QuarterAt).ShouldBe(6);
        ThinOutRules.Remaining(24, ThinOutRules.FewAt).ShouldBe(3);
        ThinOutRules.Remaining(24, 3600f).ShouldBe(3);
        ThinOutRules.QuarterAt.ShouldBe(180f);
        ThinOutRules.FewAt.ShouldBe(420f);
        foreach (int crowd in new[] { 4, 5, 9, 13, 24, 60, 200 })
        {
            int last = crowd;
            for (float t = 0f; t <= 600f; t += 1f)
            {
                int now = ThinOutRules.Remaining(crowd, t);
                now.ShouldBeLessThanOrEqualTo(last, $"crowd {crowd} at {t}");
                now.ShouldBeGreaterThanOrEqualTo(Math.Min(crowd, ThinOutRules.FewCount), $"crowd {crowd} at {t}");
                last = now;
            }

            ThinOutRules.Remaining(crowd, ThinOutRules.QuarterAt).ShouldBe(ThinOutRules.Quarter(crowd));
            ThinOutRules.Remaining(crowd, ThinOutRules.FewAt).ShouldBe(3);
        }
    }

    [Test]
    public void AQuarterIsAQuarterForABigCrowdAndAlwaysMoreThanAFewForASmallOne()
    {
        ThinOutRules.Quarter(100).ShouldBe(25);
        ThinOutRules.Quarter(24).ShouldBe(6);
        ThinOutRules.Quarter(13).ShouldBe(4);
        ThinOutRules.Quarter(8).ShouldBe(4);
        ThinOutRules.Quarter(5).ShouldBe(4);
        ThinOutRules.Quarter(4).ShouldBe(4);
        for (int crowd = 1; crowd <= 3; crowd++)
        {
            ThinOutRules.Quarter(crowd).ShouldBe(crowd);
        }
    }

    [Test]
    public void ACrowdOfAFewIsNeverThinnedAndGetsNoNote()
    {
        for (int crowd = 1; crowd <= 3; crowd++)
        {
            ThinOutRules.Remaining(crowd, 1000f).ShouldBe(crowd);
            ThinOutRules.Stage(crowd, crowd).ShouldBe(0);
        }

        ThinOutRules.Remaining(4, 1000f).ShouldBe(3);
        ThinOutRules.Stage(4, 4).ShouldBe(0);
        ThinOutRules.Stage(4, 3).ShouldBe(2);
    }

    [Test]
    public void TheNotesComeAtAQuarterAndAtAFew()
    {
        ThinOutRules.Stage(24, 24).ShouldBe(0);
        ThinOutRules.Stage(24, 7).ShouldBe(0);
        ThinOutRules.Stage(24, 6).ShouldBe(1);
        ThinOutRules.Stage(24, 4).ShouldBe(1);
        ThinOutRules.Stage(24, 3).ShouldBe(2);
        ThinOutRules.Stage(24, 0).ShouldBe(2);
        ThinOutRules.Message(1).ShouldBe("The zombies sound quieter.");
        ThinOutRules.Message(2).ShouldBe("It is very quiet.");
        ThinOutRules.Message(0).ShouldBeEmpty();
        ThinOutRules.Note(1).Chime.ShouldBeFalse();
        ThinOutRules.Note(1).Caption.ShouldBeNull();
    }

    [Test]
    public void EachNoteIsGivenOnceWhateverHappensToTheCrowdAfter()
    {
        ThinOutState state = new();
        state.Begin(Enumerable.Range(1, 24), 5);
        state.Reach(24).ShouldBe(0);
        state.Reach(6).ShouldBe(1);
        state.Reach(6).ShouldBe(0);
        state.Reach(5).ShouldBe(0);
        state.Reach(3).ShouldBe(2);
        state.Reach(3).ShouldBe(0);
        state.Reach(0).ShouldBe(0);
        state.Stage.ShouldBe(2);
    }

    [Test]
    public void AFewLeftAtOnceGivesOnlyTheLastNote()
    {
        ThinOutState state = new();
        state.Begin(Enumerable.Range(1, 24), 5);
        state.Reach(2).ShouldBe(2);
        state.Reach(1).ShouldBe(0);
    }

    [Test]
    public void OnlyAChaseWithinTwoMinutesCountsAndNothingIsCountedWithoutOne()
    {
        ThinOutState state = new();
        state.NoteChasing(1, 0f);
        state.NoteChasing(2, 100f);
        state.NoteChasing(3, 100f);
        state.Chasers(119f).Order().ShouldBe([1, 2, 3]);
        state.Chasers(121f).Order().ShouldBe([2, 3]);
        state.NoteChasing(2, 200f);
        state.Chasers(300f).ShouldBe([2]);
        state.Chasers(400f).ShouldBeEmpty();
    }

    [Test]
    public void HidingCountsACrowdOnceAndOnlyHiddenSecondsCount()
    {
        ThinOutState state = new();
        state.Update(false, 5f).ShouldBe(ThinOutEdge.None);
        state.Update(true, 0.5f).ShouldBe(ThinOutEdge.NeedsCrowd);
        state.Begin([1, 2, 3, 4, 5], 9);
        state.Update(true, 0.5f).ShouldBe(ThinOutEdge.None);
        state.HiddenSeconds.ShouldBe(0.5f);
        state.Update(false, 30f);
        state.Update(false, 30f);
        state.HiddenSeconds.ShouldBe(0.5f);
        state.Active.ShouldBeTrue();
        state.Update(true, 0.5f).ShouldBe(ThinOutEdge.Resumed);
        state.HiddenSeconds.ShouldBe(1f);
        state.AwaySeconds.ShouldBe(0f);
    }

    [Test]
    public void TwoMinutesOutOfHidingForgetsTheCrowdAndHidingAgainCountsANewOne()
    {
        ThinOutState state = new();
        state.Update(true, 1f);
        state.Begin([1, 2, 3, 4, 5], 9);
        state.Update(true, 100f);
        state.Update(false, ThinOutRules.ResetAfter - 1f);
        state.Active.ShouldBeTrue();
        state.Update(false, 2f);
        state.Active.ShouldBeFalse();
        state.CrowdSize.ShouldBe(0);
        state.HiddenSeconds.ShouldBe(0f);
        state.Update(true, 1f).ShouldBe(ThinOutEdge.NeedsCrowd);
    }

    [Test]
    public void AnEmptyCrowdStartsNothing()
    {
        ThinOutState state = new();
        state.Begin([], 1);
        state.Active.ShouldBeFalse();
    }

    [Test]
    public void ZombiesSentAwayAreCountedWhenTheyAreGoneAndLeftAloneWhenGivenUpOn()
    {
        ThinOutState state = new();
        state.Begin([1, 2, 3, 4, 5], 1);
        state.Send(1, 10f);
        state.Send(2, 10f);
        state.Leaving.Count.ShouldBe(2);
        state.Finish(1);
        state.Removed.ShouldBe(1);
        state.Keep(2);
        state.IsKept(2).ShouldBeTrue();
        state.Leaving.ShouldBeEmpty();
        state.Finish(2);
        state.Removed.ShouldBe(1);
        state.Send(3, 11f);
        state.Drop(3);
        state.Removed.ShouldBe(1);
        state.IsMember(4).ShouldBeTrue();
        state.IsMember(99).ShouldBeFalse();
    }

    [Test]
    public void TheFarthestLeaveFirstAndTheOrderInABandComesFromTheSeed()
    {
        List<ThinCandidate> crowd = [Zombie(1, 100f), Zombie(2, 700f), Zombie(3, 400f), Zombie(4, 705f), Zombie(5, 720f)];
        List<int> order = ThinOutRules.Order(crowd, 7, 5);
        order.Take(3).Order().ShouldBe([2, 4, 5]);
        order.Skip(3).ShouldBe([3, 1]);
        ThinOutRules.Order(crowd, 7, 5).ShouldBe(order);
        List<int> other = ThinOutRules.Order(crowd, 8, 5);
        other.Skip(3).ShouldBe([3, 1]);
        Enumerable.Range(0, 40).Select(seed => string.Join(",", ThinOutRules.Order(crowd, seed, 3))).Distinct().Count().ShouldBeGreaterThan(1);
        ThinOutRules.Order(crowd, 7, 2).Count.ShouldBe(2);
        ThinOutRules.Order(crowd, 7, 0).ShouldBeEmpty();
    }

    [Test]
    public void ZombiesThatAttackAreSeenOrHaveNoWayOutAreNotChosen()
    {
        List<ThinCandidate> crowd =
        [
            Zombie(1, 500f, attacking: true),
            Zombie(2, 500f, seen: true),
            Zombie(3, 500f, isProtected: true),
            Zombie(4, 500f, canLeave: false),
            Zombie(5, 100f),
        ];
        ThinOutRules.Order(crowd, 1, 10).ShouldBe([5]);
    }

    [Test]
    public void BossesAndGuardiansStayAndOrdinaryKindsGo()
    {
        foreach (ZombieKind kind in new[] { ZombieKind.HiveMother, ZombieKind.Warden, ZombieKind.Juggernaut, ZombieKind.Grinder })
        {
            ThinOutRules.Thins(kind).ShouldBeFalse(kind.ToString());
        }

        foreach (ZombieKind kind in new[] { ZombieKind.Walker, ZombieKind.Runner, ZombieKind.Brute, ZombieKind.Screamer, ZombieKind.Crawler, ZombieKind.Howler })
        {
            ThinOutRules.Thins(kind).ShouldBeTrue(kind.ToString());
        }
    }

    [Test]
    public void AZombieVanishesOnlyOutsideTheViewWithItsMargin()
    {
        Vector2 camera = new(1000f, 180f);
        ThinOutRules.OutOfView(camera, camera).ShouldBeFalse();
        ThinOutRules.OutOfView(camera + new Vector2(CameraRules.ViewSize.X / 2f, 0f), camera).ShouldBeFalse();
        ThinOutRules.OutOfView(camera + new Vector2(CameraRules.ViewSize.X / 2f + ThinOutRules.ViewMargin, 0f), camera).ShouldBeFalse();
        ThinOutRules.OutOfView(camera + new Vector2(ThinOutRules.ViewHalfWidth + ThinOutRules.ViewMargin + 1f, 0f), camera).ShouldBeTrue();
        ThinOutRules.OutOfView(camera - new Vector2(ThinOutRules.ViewHalfWidth + ThinOutRules.ViewMargin + 1f, 0f), camera).ShouldBeTrue();
        ThinOutRules.OutOfView(camera + new Vector2(0f, CameraRules.ViewSize.Y / 2f + ThinOutRules.ViewMargin), camera).ShouldBeFalse();
        ThinOutRules.OutOfView(camera + new Vector2(0f, ThinOutRules.ViewHalfHeight + ThinOutRules.ViewMargin + 1f), camera).ShouldBeTrue();
        ThinOutRules.ViewHalfWidth.ShouldBeGreaterThanOrEqualTo(CameraRules.ViewSize.X / 2f);
        ThinOutRules.ViewHalfHeight.ShouldBeGreaterThanOrEqualTo(CameraRules.ViewSize.Y / 2f);
    }

    [Test]
    public void ACrowdLeavesAtTheRateOfTheCurveWhenLookedAtTwiceASecond()
    {
        ThinOutState state = new();
        state.Update(true, 0.5f);
        state.Begin(Enumerable.Range(1, 24), 3);
        HashSet<int> alive = [.. Enumerable.Range(1, 24)];
        List<int> notes = [];
        for (int step = 1; step <= 960; step++)
        {
            state.Update(true, 0.5f);
            int need = alive.Count - ThinOutRules.Remaining(state.CrowdSize, state.HiddenSeconds);
            List<int> go = ThinOutRules.Order(alive.Select(id => Zombie(id, id * 30f)), state.Seed, Math.Min(need, ThinOutRules.PerLook));
            foreach (int id in go)
            {
                alive.Remove(id);
            }

            if (state.Reach(alive.Count) is int stage and > 0)
            {
                notes.Add(stage);
            }

            if (step == 360)
            {
                alive.Count.ShouldBe(6);
            }
        }

        alive.Count.ShouldBe(3);
        notes.ShouldBe([1, 2]);
    }
}
