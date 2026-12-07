namespace Markwardt.ZombieSurvival;

public class StartupTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void ABudgetHasTimeUntilItsMillisecondsAreUsed()
    {
        double now = 100.0;
        BuildBudget budget = new(5.0, () => now);
        budget.HasTime.ShouldBeTrue();
        now = 104.0;
        budget.HasTime.ShouldBeTrue();
        budget.Used.ShouldBe(4.0);
        now = 105.0;
        budget.HasTime.ShouldBeFalse();
        budget.Begin();
        budget.HasTime.ShouldBeTrue();
    }

    [Test]
    public void LoadingMovesForwardOneStageAtATime()
    {
        LoadSequence load = new();
        load.Stage.ShouldBe(LoadStage.Idle);
        load.CityReady();
        load.WorldBuilt();
        load.ScreenReady();
        load.Stage.ShouldBe(LoadStage.Idle);
        load.Start();
        load.Stage.ShouldBe(LoadStage.Generating);
        load.ScreenReady();
        load.WorldBuilt();
        load.Stage.ShouldBe(LoadStage.Generating);
        load.CityReady();
        load.Stage.ShouldBe(LoadStage.Building);
        load.WorldBuilt();
        load.Stage.ShouldBe(LoadStage.Revealing);
        load.IsDone.ShouldBeFalse();
        load.ScreenReady();
        load.Stage.ShouldBe(LoadStage.Done);
        load.IsDone.ShouldBeTrue();
        load.Start();
        load.Stage.ShouldBe(LoadStage.Done);
    }

    [Test]
    public void LoadingProgressNeverGoesBackAndEndsAtOne()
    {
        LoadSequence load = new();
        load.Progress.ShouldBe(0f);
        load.Start();
        List<float> seen = [load.Progress];
        load.ReportGeneration(0.4f);
        seen.Add(load.Progress);
        load.ReportGeneration(0.2f);
        seen.Add(load.Progress);
        load.ReportGeneration(2f);
        seen.Add(load.Progress);
        load.CityReady();
        seen.Add(load.Progress);
        load.ReportBuilding(0.5f);
        seen.Add(load.Progress);
        load.ReportBuilding(0.1f);
        seen.Add(load.Progress);
        load.WorldBuilt();
        seen.Add(load.Progress);
        load.ScreenReady();
        seen.Add(load.Progress);
        for (int i = 1; i < seen.Count; i++)
        {
            seen[i].ShouldBeGreaterThanOrEqualTo(seen[i - 1]);
        }

        seen[^1].ShouldBe(1f);
        seen.ShouldAllBe(p => p >= 0f && p <= 1f);
    }

    [Test]
    public void EveryLoadingStageHasAMessageExceptTheEnds()
    {
        LoadSequence load = new();
        load.Message.ShouldBe(string.Empty);
        load.Start();
        load.Message.ShouldNotBeEmpty();
        load.CityReady();
        load.Message.ShouldNotBeEmpty();
        load.WorldBuilt();
        load.Message.ShouldNotBeEmpty();
        load.ScreenReady();
        load.Message.ShouldBe(string.Empty);
    }

    [Test]
    public void ProgressReportedByAWorkerOnlyGrows()
    {
        LoadProgress progress = new();
        progress.Report(0.5f);
        progress.Report(0.3f);
        progress.Fraction.ShouldBe(0.5f);
        progress.Report(7f);
        progress.Fraction.ShouldBe(1f);
    }

    [Test]
    public void PrewarmStartsAFewItemsAndFinishesTheReadyOnesInOrder()
    {
        PrewarmQueue queue = new();
        List<string> log = [];
        HashSet<int> done = [];
        for (int i = 0; i < 5; i++)
        {
            int id = i;
            queue.Add(() => log.Add($"start{id}"), () => done.Contains(id), () => log.Add($"finish{id}"));
        }

        double now = 0;
        BuildBudget budget = new(5.0, () => now);
        queue.Tick(budget, 2).ShouldBe(0);
        log.ShouldBe(["start0", "start1"]);
        queue.Painting.ShouldBe(2);

        done.Add(1);
        queue.Tick(budget, 2).ShouldBe(1);
        log.ShouldBe(["start0", "start1", "finish1", "start2"]);
        queue.Remaining.ShouldBe(4);

        done.Add(0);
        done.Add(2);
        queue.Tick(budget, 2).ShouldBe(2);
        log.Skip(4).ShouldBe(["finish0", "finish2", "start3", "start4"]);
        queue.Remaining.ShouldBe(2);
    }

    [Test]
    public void PrewarmStopsFinishingWhenTheBudgetIsSpent()
    {
        PrewarmQueue queue = new();
        double now = 0;
        int finished = 0;
        for (int i = 0; i < 4; i++)
        {
            queue.Add(() => { }, () => true, () =>
            {
                now += 3.0;
                finished++;
            });
        }

        BuildBudget budget = new(5.0, () => now);
        queue.Tick(budget, 4).ShouldBe(0);
        queue.Tick(budget, 4).ShouldBe(2);
        finished.ShouldBe(2);
        budget.Begin();
        queue.Tick(budget, 4).ShouldBe(2);
        queue.Remaining.ShouldBe(0);
    }

    [Test]
    public void ATraceCollectsTheSlowScopesOnlyWhenSwitchedOn()
    {
        StartupTrace.Configure([]);
        StartupTrace.Enabled.ShouldBeFalse();
        using (StartupTrace.Begin("off"))
        {
        }

        StartupTrace.TakeRecent().ShouldBeEmpty();
        StartupTrace.Configure(["--trace-startup"]);
        StartupTrace.Enabled.ShouldBeTrue();
        using (StartupTrace.Begin("outer"))
        {
            using (StartupTrace.Begin("inner"))
            {
            }
        }

        List<(string Name, double Milliseconds)> recent = StartupTrace.TakeRecent();
        recent.Select(r => r.Name).ShouldContain("outer");
        StartupTrace.TakeRecent().ShouldBeEmpty();
        StartupTrace.Configure([]);
    }
}
