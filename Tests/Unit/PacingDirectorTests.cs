namespace Markwardt.ZombieSurvival;

public class PacingDirectorTests(Node testScene) : TestClass(testScene)
{
    private static List<DirectorEvent> Run(PacingDirector director, float seconds, int alive = 0, HordeProfile? profile = null)
    {
        List<DirectorEvent> all = [];
        for (float t = 0; t < seconds; t += 0.5f)
        {
            all.AddRange(director.Update(0.5f, alive, 1, profile));
        }

        return all;
    }

    [Test]
    public void StartsQuietThenBringsSmallGroups()
    {
        PacingDirector director = new(3);
        Run(director, 30);
        director.Phase.ShouldBe(DirectorPhase.Grace);
        List<DirectorEvent> events = Run(director, 400);
        events.Count(e => e.Kind == DirectorEventKind.SpawnSkirmish).ShouldBeGreaterThan(2);
        events.Any(e => e.Kind == DirectorEventKind.PhaseChanged && e.Count == (int)DirectorPhase.Quiet).ShouldBeTrue();
    }

    [Test]
    public void TheFirstSmallGroupsOfAGameAreOnesAndTwos()
    {
        for (int seed = 1; seed <= 30; seed++)
        {
            PacingDirector director = new(seed);
            int first = 0;
            for (float t = 0; t < 600f && director.Cycle == 0; t += 0.5f)
            {
                foreach (DirectorEvent e in director.Update(0.5f, 0, 1).Where(e => e.Kind == DirectorEventKind.SpawnSkirmish))
                {
                    e.Count.ShouldBeInRange(1, 2);
                    first += e.Count;
                }
            }

            director.Cycle.ShouldBe(1);
            first.ShouldBeInRange(1, 8);
        }
    }

    [Test]
    public void ScreamWarnsBeforeTheHordeArrives()
    {
        PacingDirector director = new(11);
        List<DirectorEvent> events = Run(director, 3000, 10, HordeScaling.For(5, 5));
        int scream = events.FindIndex(e => e.Kind == DirectorEventKind.Scream);
        int horde = events.FindIndex(e => e.Kind == DirectorEventKind.SpawnHorde);
        scream.ShouldBeGreaterThanOrEqualTo(0);
        horde.ShouldBeGreaterThan(scream);
    }

    [Test]
    public void HordeEndsOnceItIsDefeated()
    {
        PacingDirector director = new(5, 1f);
        List<DirectorEvent> events = [];
        director.Force(DirectorPhase.Horde, 175f, events);
        for (float t = 0; t < 40; t += 0.5f)
        {
            events.AddRange(director.Update(0.5f, 20, 1));
        }

        director.Phase.ShouldBe(DirectorPhase.Horde);
        events.AddRange(director.Update(0.5f, 2, 1));
        director.Phase.ShouldBe(DirectorPhase.Quiet);
        events.Any(e => e.Kind == DirectorEventKind.HordeEnded).ShouldBeTrue();
        director.HordesSurvived.ShouldBe(1);
    }

    // Plays street time with a horde that is put down 60 s after it starts, and returns when each horde was sent.
    private static List<float> HordeTimes(int seed, float seconds, HordeProfile profile)
    {
        PacingDirector director = new(seed);
        List<float> times = [];
        for (float t = 0; t < seconds; t += 0.5f)
        {
            int alive = director.Phase == DirectorPhase.Horde && director.PhaseTime > 60f ? 0 : 10;
            if (director.Update(0.5f, alive, 1, profile).Any(e => e.Kind == DirectorEventKind.SpawnHorde))
            {
                times.Add(t);
            }
        }

        return times;
    }

    [Test]
    public void NoHordeComesInTheFirstFifteenMinutesOfTheFirstDistrict()
    {
        for (int seed = 1; seed <= 30; seed++)
        {
            foreach (float time in HordeTimes(seed, 3600f, HordeScaling.For(0, 1)))
            {
                time.ShouldBeGreaterThanOrEqualTo(900f);
            }
        }
    }

    [Test]
    public void LaterDistrictsHaveManyMoreHordesThanTheFirst()
    {
        double first = Enumerable.Range(1, 30).Average(seed => HordeTimes(seed, 3600f, HordeScaling.For(0, 1)).Count);
        double middle = Enumerable.Range(1, 30).Average(seed => HordeTimes(seed, 3600f, HordeScaling.For(3, 4)).Count);
        double last = Enumerable.Range(1, 30).Average(seed => HordeTimes(seed, 3600f, HordeScaling.For(5, 5)).Count);
        first.ShouldBeInRange(1.5, 4.5);
        last.ShouldBeInRange(9.0, 16.0);
        (middle * 1.2).ShouldBeGreaterThan(first * 2.0);
        last.ShouldBeGreaterThan(middle);
        (last / first).ShouldBeGreaterThan(3.0);
    }

    [Test]
    public void TheFirstDistrictHasHordesLessOftenThanTheOldCadence()
    {
        // The old director had a horde chance of 0.3 a cycle and forced one 400 s after the last.
        float old = (HordeScaling.CycleSeconds / 0.3f) + HordeScaling.HordeSeconds;
        HordeScaling.For(0, 1).MeanInterval.ShouldBeGreaterThan(old * 1.8f);
        HordeScaling.For(7, 5).MeanInterval.ShouldBeLessThan(old);
    }

    [Test]
    public void DifficultyMakesHordesComeSoonerOrLater()
    {
        HordeProfile normal = HordeScaling.For(2, 3);
        HordeProfile hard = normal.Frequent(DifficultyRules.For(DifficultyLevel.Hard).HordeFrequency);
        HordeProfile easy = normal.Frequent(DifficultyRules.For(DifficultyLevel.Easy).HordeFrequency);
        hard.MeanInterval.ShouldBeLessThan(normal.MeanInterval);
        easy.MeanInterval.ShouldBeGreaterThan(normal.MeanInterval);
        hard.FirstHordeSeconds.ShouldBeLessThan(normal.FirstHordeSeconds);
        normal.Frequent(1f).ShouldBe(normal);
    }

    [Test]
    public void TheHordePhaseLastsAsLongAsTheRolledHorde()
    {
        PacingDirector director = new(5, 1f);
        List<DirectorEvent> events = [];
        director.Force(DirectorPhase.Horde, 200f, events);
        director.SetHordeLength(75f);
        for (float t = 0; t < 74f; t += 0.5f)
        {
            director.Update(0.5f, 20, 1);
        }

        director.Phase.ShouldBe(DirectorPhase.Horde);
        director.Update(1f, 20, 1);
        director.Phase.ShouldBe(DirectorPhase.Quiet);
    }
}
