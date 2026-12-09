namespace Markwardt.ZombieSurvival;

/// <summary>Guards that the generator keeps producing the same city for a seed: the hashes cover every zone, gate, building, room prop, street prop, set piece, container, window, source and encounter plan, so a faster generator that moves a prop or renumbers a container shows here. When generated content is changed on purpose (a new prop, a changed layout) take the new hashes from the CITYDIGEST lines the test prints.</summary>
public class CityDigestTests(Node testScene) : TestClass(testScene)
{
    private static readonly Dictionary<int, string> expected = new()
    {
        [4] = "3A8E3E503D87214DA9BD5792BCDDB90805B5013E27AB3AEC8AB5BFAF79886049",
        [15] = "4B7D9E4340CA629793F9C18924610EF911E3E24CBEAF73D307BB2D2007C6995D",
        [12345] = "A595C796CBBE868B37C1F50C167592406F2A69F34030681ABD2AD88A69D36E03",
    };

    [Test]
    public void TheSharedCitiesKeepTheirExactContent()
    {
        Dictionary<int, string> actual = expected.Keys.ToDictionary(seed => seed, seed => CityDigest.Hash(TestCities.Get(seed)));
        foreach ((int seed, string hash) in actual)
        {
            GD.Print($"CITYDIGEST {seed} {hash}");
        }

        actual.ShouldBe(expected);
    }
}
