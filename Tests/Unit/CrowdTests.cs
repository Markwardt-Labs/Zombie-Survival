namespace Markwardt.ZombieSurvival;

public class CrowdTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void ATickAnswersOnlyItsBudgetOfLooks()
    {
        CrowdBudget budget = new(3, 0.5f);
        Enumerable.Range(0, 10).Count(_ => budget.Grant(0f)).ShouldBe(3);
        budget.NewTick();
        budget.Grant(0f).ShouldBeTrue();
    }

    [Test]
    public void SomeoneTurnedAwayTooLongIsAnsweredAnyway()
    {
        CrowdBudget budget = new(1, 0.5f);
        budget.Grant(0f).ShouldBeTrue();
        budget.Grant(0.4f).ShouldBeFalse();
        budget.Grant(0.5f).ShouldBeTrue();
    }

    [Test]
    public void ACrowdOfTheRespawnSizeFitsTheLookBudget()
    {
        // Looks asked per second by a crowd of 150 never pass what the ticks of a second answer.
        (150f / CrowdRules.NextLook(0.5f)).ShouldBeLessThan(CrowdRules.LooksPerTick * 60f);
    }

    [Test]
    public void ALookHoldsUntilItIsOldOrTheGoalMoves()
    {
        Vector2 goal = new(100f, 200f);
        CrowdRules.NeedsLook(false, 0.1f, 0.2f, goal, goal).ShouldBeFalse();
        CrowdRules.NeedsLook(false, 0.2f, 0.2f, goal, goal).ShouldBeTrue();
        CrowdRules.NeedsLook(false, 0f, 0.2f, goal, goal + new Vector2(CrowdRules.GoalMoved + 1f, 0f)).ShouldBeTrue();
        CrowdRules.NeedsLook(true, 0f, 0.2f, goal, goal).ShouldBeTrue();
        CrowdRules.NextLook(1f).ShouldBeLessThan(0.35f);
    }

    [Test]
    public void TheColumnsAnswerLikeEveryBlockerOfTheStreet()
    {
        ZoneInfo street = TestCities.Get(4).Zones.Where(z => z.Kind == ZoneKind.Street).OrderByDescending(z => z.Blockers.Count).First();
        SeededRandom random = SeededRandom.From(7, 1);
        for (int i = 0; i < 400; i++)
        {
            Vector2 point = new(random.Range(street.Floor.Position.X, street.Floor.End.X), random.Range(street.Floor.Position.Y, street.Floor.End.Y));
            float brute = 0f;
            foreach (Rect2 blocker in street.Blockers)
            {
                Rect2 reach = street.BodyReach(blocker);
                if (reach.HasPoint(point))
                {
                    brute = Math.Max(brute, Math.Min(Math.Min(point.X - reach.Position.X, reach.End.X - point.X), Math.Min(point.Y - reach.Position.Y, reach.End.Y - point.Y)) + 0.001f);
                }
            }

            street.BodyPenetration(point, true).ShouldBe(brute);
            street.CanStand(point, true).ShouldBe(!street.Blockers.Any(b => b.HasPoint(point)));
        }
    }

    [Test]
    public void ABlockerAddedOrTakenAwayIsSeenAtOnce()
    {
        ZoneInfo zone = new() { Id = 0, Kind = ZoneKind.Street, Width = 2000f, Height = 360f, Floor = new Rect2(0f, 200f, 2000f, 100f) };
        Rect2 crate = new(1500f, 240f, 20f, 10f);
        zone.BodyLineClear(new Vector2(1400f, 245f), new Vector2(1600f, 245f)).ShouldBeTrue();
        zone.Blockers.Add(crate);
        zone.BodyLineClear(new Vector2(1400f, 245f), new Vector2(1600f, 245f)).ShouldBeFalse();
        zone.LineClear(new Vector2(1400f, 245f), new Vector2(1600f, 245f)).ShouldBeFalse();
        zone.Blockers.Remove(crate);
        zone.BodyLineClear(new Vector2(1400f, 245f), new Vector2(1600f, 245f)).ShouldBeTrue();
    }

    [Test]
    public void ARouteSearchedTwiceIsTheSame()
    {
        ZoneInfo street = TestCities.Get(4).Zones.First(z => z.Kind == ZoneKind.Street && z.Blockers.Count > 10);
        NavGrid grid = TestCities.Get(4).Navigation(street.Id);
        Vector2 from = street.NearestStandable(new Vector2(200f, street.Floor.Position.Y + 10f)) ?? Vector2.Zero;
        Vector2 to = street.NearestStandable(new Vector2(600f, street.Floor.End.Y - 10f)) ?? Vector2.Zero;
        List<Vector2>? first = grid.FindPath(from, to);
        grid.FindPath(to, from);
        grid.FindPath(from, to).ShouldBe(first);
    }

    [Test]
    public void TheSheetCacheDropsTheOldestButGivesBackOneStillShown()
    {
        SheetCache<object> cache = new(2);
        object shown = new();
        cache.Add("a", shown);
        cache.Add("b", new object());
        cache.TryGet("a", out _).ShouldBeTrue();
        cache.Add("c", new object());
        cache.Count.ShouldBe(2);
        cache.Dropped.ShouldBe(1);
        cache.Add("d", new object());
        cache.Dropped.ShouldBe(2);
        cache.TryGet("a", out object? again).ShouldBeTrue();
        again.ShouldBeSameAs(shown);
        cache.Count.ShouldBe(2);
        GC.KeepAlive(shown);
    }
}
