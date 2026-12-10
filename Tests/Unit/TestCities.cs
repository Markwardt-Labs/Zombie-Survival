namespace Markwardt.ZombieSurvival;

/// <summary>Shares generated cities between tests: building one costs a second or so, and most tests only read it. A test that changes the city or checks that generation repeats must call <see cref="CityMap.Generate"/> itself.</summary>
public static class TestCities
{
    private static readonly int[] shared = [4, 15, 12345];

    private static readonly System.Collections.Concurrent.ConcurrentDictionary<int, Lazy<CityMap>> cache = [];

    private static int started;

    /// <summary>Returns the shared city of a seed, building it the first time. Do not change it. The first request for one of the three shared seeds also starts building the other two on the thread pool, so the tests that come later find them done.</summary>
    public static CityMap Get(int seed)
    {
        if (shared.Contains(seed) && Interlocked.Exchange(ref started, 1) == 0)
        {
            foreach (int other in shared.Where(s => s != seed))
            {
                // On the art pool, which the game stops and waits for as it exits: a city still being built while the engine shuts down crashes it.
                WorkerPool.Art.Run(() => For(other).Value);
            }
        }

        return For(seed).Value;
    }

    /// <summary>Returns the shared cities of several seeds, building the missing ones side by side.</summary>
    public static CityMap[] Get(IEnumerable<int> seeds)
    {
        int[] list = [.. seeds];
        CityMap[] cities = new CityMap[list.Length];
        Parallel.For(0, list.Length, i => cities[i] = For(list[i]).Value);
        return cities;
    }

    private static Lazy<CityMap> For(int seed)
        => cache.GetOrAdd(seed, s => new Lazy<CityMap>(() => CityMap.Generate(s, new LoadProgress { Cooperative = !WorkerPool.Art.Stopping }), LazyThreadSafetyMode.ExecutionAndPublication));
}
