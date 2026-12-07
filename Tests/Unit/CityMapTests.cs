namespace Markwardt.ZombieSurvival;

public class CityMapTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void SameSeedGivesSameCity()
    {
        CityMap a = CityMap.Generate(42);
        CityMap b = CityMap.Generate(42);
        a.Buildings.Count.ShouldBe(b.Buildings.Count);
        a.Buildings.Select(x => $"{x.Type}{x.Width}{x.CenterX}").ShouldBe(b.Buildings.Select(x => $"{x.Type}{x.Width}{x.CenterX}"));
    }

    [Test]
    public void DifferentSeedsGiveDifferentCities()
    {
        CityMap a = CityMap.Generate(1);
        CityMap b = CityMap.Generate(2);
        a.Buildings.Select(x => x.Type).ShouldNotBe(b.Buildings.Select(x => x.Type));
    }

    [Test]
    public void BuildingsOnARowDoNotOverlap()
    {
        CityMap map = CityMap.Generate(7);
        foreach (IGrouping<int, BuildingInfo> row in map.Buildings.Where(b => !b.IsManor).GroupBy(b => b.Row))
        {
            BuildingInfo[] sorted = row.OrderBy(b => b.CenterX).ToArray();
            for (int i = 1; i < sorted.Length; i++)
            {
                float gap = (sorted[i].CenterX - (sorted[i].Width / 2f)) - (sorted[i - 1].CenterX + (sorted[i - 1].Width / 2f));
                gap.ShouldBeGreaterThanOrEqualTo(0f);
            }
        }
    }

    [Test]
    public void CityHasPlentyOfVariedBuildings()
    {
        CityMap map = CityMap.Generate(99);
        map.Buildings.Count.ShouldBeGreaterThan(80);
        map.Buildings.Select(b => b.Type).Distinct().Count().ShouldBeGreaterThan(12);
        map.Buildings.Select(b => b.Width).Distinct().Count().ShouldBeGreaterThan(40);
        map.Buildings.Select(b => b.Infestation).Distinct().Count().ShouldBe(4);
    }

    [Test]
    public void ManorGateIsReachableFromStartOnFoot()
    {
        foreach (int seed in new[] { 1, 5, 12345 })
        {
            CityMap map = CityMap.Generate(seed);
            map.CanStand(map.Start).ShouldBeTrue();
            Vector2 goal = new(map.Manor.GateX, map.Manor.FenceY - 30);
            Reachable(map, map.Start, goal, false).ShouldBeTrue();
        }
    }

    [Test]
    public void IntactGateStopsZombiesButNotPeople()
    {
        CityMap map = CityMap.Generate(3);
        Vector2 inside = new(map.Manor.GateX, map.Manor.FenceY - 30);
        Vector2 outside = new(map.Manor.GateX, map.Manor.FenceY + 30);
        Reachable(map, outside, inside, false).ShouldBeTrue();
        Reachable(map, outside, inside, true).ShouldBeFalse();
    }

    [Test]
    public void PathsFollowTheStreets()
    {
        CityMap map = CityMap.Generate(5);
        Vector2 goal = new(map.Manor.GateX, map.Manor.FenceY + 30);
        List<Vector2> path = map.FindPath(map.Start, goal, true);
        path.Count.ShouldBeGreaterThan(2);
        Vector2 at = map.Start;
        foreach (Vector2 point in path)
        {
            map.LineClear(at, point, true).ShouldBeTrue($"segment {at} to {point} of {path.Count}");
            at = point;
        }
    }

    private static bool Reachable(CityMap map, Vector2 from, Vector2 to, bool zombie)
    {
        int step = 8;
        Dictionary<(int, int), bool> seen = [];
        Queue<(int X, int Y)> queue = new();
        (int X, int Y) start = ((int)(from.X / step), (int)(from.Y / step));
        (int X, int Y) goal = ((int)(to.X / step), (int)(to.Y / step));
        queue.Enqueue(start);
        seen[start] = true;
        while (queue.Count > 0)
        {
            (int x, int y) = queue.Dequeue();
            if (Math.Abs(x - goal.X) <= 1 && Math.Abs(y - goal.Y) <= 1)
            {
                return true;
            }

            foreach ((int dx, int dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
            {
                (int, int) next = (x + dx, y + dy);
                if (seen.ContainsKey(next) || !map.CanStand(new Vector2(next.Item1 * step, next.Item2 * step), zombie))
                {
                    continue;
                }

                seen[next] = true;
                queue.Enqueue(next);
            }
        }

        return false;
    }
}
