#if DEBUG
namespace Markwardt.ZombieSurvival;

/// <summary>Shares generated cities between tests: building one costs a second or more, and most tests only read it. A test that changes the city or checks that generation repeats must call <see cref="CityMap.Generate"/> itself.</summary>
public static class TestCities
{
    private static readonly Dictionary<int, CityMap> Cache = [];

    /// <summary>Returns the shared city of a seed, building it the first time. Do not change it.</summary>
    public static CityMap Get(int seed)
    {
        if (!Cache.TryGetValue(seed, out CityMap? city))
        {
            city = CityMap.Generate(seed);
            Cache[seed] = city;
        }

        return city;
    }
}
#endif
