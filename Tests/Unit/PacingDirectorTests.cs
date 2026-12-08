namespace Markwardt.ZombieSurvival;

public class PacingDirectorTests(Node testScene) : TestClass(testScene)
{
    private static List<DirectorEvent> Run(PacingDirector director, float seconds, int alive = 0)
    {
        List<DirectorEvent> all = [];
        for (float t = 0; t < seconds; t += 0.5f)
        {
            all.AddRange(director.Update(0.5f, alive, 1, 1));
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
    public void ScreamWarnsBeforeTheHordeArrives()
    {
        PacingDirector director = new(11);
        List<DirectorEvent> events = Run(director, 1800, 10);
        int scream = events.FindIndex(e => e.Kind == DirectorEventKind.Scream);
        int horde = events.FindIndex(e => e.Kind == DirectorEventKind.SpawnHorde);
        scream.ShouldBeGreaterThanOrEqualTo(0);
        horde.ShouldBeGreaterThan(scream);
        events[horde].Count.ShouldBeGreaterThanOrEqualTo(8);
    }

    [Test]
    public void HordeEndsOnceItIsDefeated()
    {
        PacingDirector director = new(5, 1f);
        List<DirectorEvent> events = [];
        director.Force(DirectorPhase.Horde, 175f, events);
        for (float t = 0; t < 40; t += 0.5f)
        {
            events.AddRange(director.Update(0.5f, 20, 1, 1));
        }

        director.Phase.ShouldBe(DirectorPhase.Horde);
        events.AddRange(director.Update(0.5f, 2, 1, 1));
        director.Phase.ShouldBe(DirectorPhase.Quiet);
        events.Any(e => e.Kind == DirectorEventKind.HordeEnded).ShouldBeTrue();
        director.HordesSurvived.ShouldBe(1);
    }

    [Test]
    public void LargeHordesAreMuchRarerThanSmallOnes()
    {
        int large = 0;
        int small = 0;
        for (int seed = 1; seed <= 20; seed++)
        {
            PacingDirector director = new(seed);
            foreach (DirectorEvent e in Run(director, 8000, 10).Where(e => e.Kind == DirectorEventKind.SpawnHorde))
            {
                if (e.Count >= 30)
                {
                    large++;
                }
                else
                {
                    small++;
                }
            }
        }

        small.ShouldBeGreaterThan(0);
        (large * 3).ShouldBeLessThan(small);
    }

    [Test]
    public void SmallHordesAreSmallerThanLargeOnes()
    {
        PacingDirector.HordeSize(false, 10, 1).ShouldBeLessThan(PacingDirector.HordeSize(true, 4, 1));
        PacingDirector.HordeSize(false, 10, 4).ShouldBe(PacingDirector.HordeSize(false, 10, 1) * 5 / 2);
        PacingDirector.HordeSize(false, 10, 2).ShouldBe(PacingDirector.HordeSize(false, 10, 1) * 3 / 2);
    }
}
