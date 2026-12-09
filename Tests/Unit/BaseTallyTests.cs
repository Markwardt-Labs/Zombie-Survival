namespace Markwardt.ZombieSurvival;

public class BaseTallyTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void DaysAndKillsBecomeMarks()
    {
        BaseTally.DayMarks(1).ShouldBe(0);
        BaseTally.DayMarks(8).ShouldBe(7);
        BaseTally.DayMarks(500).ShouldBe(BaseTally.Capacity);
        BaseTally.KillMarks(9).ShouldBe(0);
        BaseTally.KillMarks(250).ShouldBe(25);
        BaseTally.KillMarks(-3).ShouldBe(0);
        BaseTally.KillMarks(int.MaxValue).ShouldBe(BaseTally.Capacity);
    }

    [Test]
    public void FiveMarksMakeAGroupWithASlantedStroke()
    {
        IReadOnlyList<TallyStroke> strokes = BaseTally.Strokes(5, 4, 4);
        strokes.Count.ShouldBe(5);
        strokes.Take(4).ShouldAllBe(s => s.X0 == s.X1);
        strokes[4].X0.ShouldNotBe(strokes[4].X1);
        BaseTally.Strokes(0, 4, 4).ShouldBeEmpty();
        BaseTally.Strokes(1000, 4, 4).Count.ShouldBe(BaseTally.Capacity);
    }

    [Test]
    public void TheTallyStaysInsideTheSlate()
    {
        BasePropInfo slate = BaseCatalog.Info(BaseProp.TallyWall);
        foreach (int origin in new[] { 4, 23 })
        {
            foreach (TallyStroke stroke in BaseTally.Strokes(BaseTally.Capacity, 4, origin))
            {
                Math.Min(stroke.X0, stroke.X1).ShouldBeGreaterThanOrEqualTo(2);
                Math.Max(stroke.X0, stroke.X1).ShouldBeLessThan(slate.Width - 2);
                Math.Min(stroke.Y0, stroke.Y1).ShouldBeGreaterThanOrEqualTo(2);
                Math.Max(stroke.Y0, stroke.Y1).ShouldBeLessThan(slate.Height - 2);
            }
        }
    }

    [Test]
    public void TheDaysAndTheKillsDoNotOverlapOnTheSlate()
    {
        int lowestDay = BaseTally.Strokes(BaseTally.Capacity, 4, 4).Max(s => Math.Max(s.Y0, s.Y1));
        int highestKill = BaseTally.Strokes(BaseTally.Capacity, 4, 23).Min(s => Math.Min(s.Y0, s.Y1));
        lowestDay.ShouldBeLessThan(highestKill);
        lowestDay.ShouldBeLessThan((BaseCatalog.Info(BaseProp.TallyWall).Height / 2) - 1);
    }

    [Test]
    public void PinnedNotesAreBoundedAndFitTheBoard()
    {
        BaseTally.Pins(0).ShouldBe(0);
        BaseTally.Pins(5).ShouldBe(5);
        BaseTally.Pins(80).ShouldBe(BaseTally.MaxPins);
        BasePropInfo board = BaseCatalog.Info(BaseProp.PinBoard);
        for (int i = 0; i < BaseTally.MaxPins; i++)
        {
            (int x, int y, int tilt) = BaseTally.PinSlot(i, 321);
            (x + 7).ShouldBeLessThan(board.Width - 2);
            (y + 7).ShouldBeLessThan(board.Height - 2);
            tilt.ShouldBeInRange(0, 2);
            BaseTally.PinSlot(i, 321).ShouldBe((x, y, tilt));
        }
    }

    [Test]
    public void TheBenchGrowsWithTheStationsAroundIt()
    {
        BaseTally.BenchTier([]).ShouldBe(0);
        BaseTally.BenchTier([BaseProjects.Workbench, BaseProjects.Kitchen]).ShouldBe(0);
        BaseTally.BenchTier([BaseProjects.Workbench, BaseProjects.Forge]).ShouldBe(1);
        BaseTally.BenchTier([BaseProjects.Workbench, BaseProjects.Forge, BaseProjects.Foundry]).ShouldBe(2);
        BaseTally.BenchTier([BaseProjects.HeavyArmory]).ShouldBe(2);
        BasePropArt.Stages(BaseProp.Workbench).ShouldBe(9);
    }

    [Test]
    public void EveryBenchLookPaints()
    {
        for (int tier = 0; tier < BasePropArt.Stages(BaseProp.Workbench); tier++)
        {
            BasePropArt.Paint(BaseProp.Workbench, 0, tier).ShouldNotBeNull();
        }

        BasePropArt.Paint(BaseProp.TallyWall).ShouldNotBeNull();
        BasePropArt.Paint(BaseProp.PinBoard).ShouldNotBeNull();
    }

    [Test]
    public void EveryTakenBaseGetsTheSlateAndTheBoardWithoutMovingAnythingElse()
    {
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap city = TestCities.Get(seed);
            BaseLayout manor = BaseLayoutPlan.ForCity(city, city.Manor.BuildingId, [BaseProjects.Kitchen, BaseProjects.Workbench], seed);
            manor.Spots.Count(s => s.Prop == BaseProp.TallyWall).ShouldBe(1, $"seed {seed}");
            manor.Spots.Count(s => s.Prop == BaseProp.PinBoard).ShouldBe(1, $"seed {seed}");
            manor.Spots.Where(s => s.Prop is BaseProp.TallyWall or BaseProp.PinBoard).ShouldAllBe(s => s.Info.Stand == BaseStand.Wall && s.Blocker == null);
            manor.Skipped.ShouldBeEmpty();
        }
    }
}
