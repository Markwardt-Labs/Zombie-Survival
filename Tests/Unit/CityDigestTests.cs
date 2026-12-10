namespace Markwardt.ZombieSurvival;

/// <summary>Guards that the generator keeps producing the same city for a seed: the hashes cover every zone, gate, building, room prop, street prop, set piece, container, window, source and encounter plan, so a faster generator that moves a prop or renumbers a container shows here. When generated content is changed on purpose (a new prop, a changed layout) take the new hashes from the CITYDIGEST lines the test prints.</summary>
public class CityDigestTests(Node testScene) : TestClass(testScene)
{
    private static readonly Dictionary<int, string> expected = new()
    {
        [4] = "CE930C03D2217F944A24406F0E030657BFDDB308FEF64CE438CE4BC93FA319A5",
        [15] = "6C7C5E00AAFAC232ADFEB0057F912EBDFE03D9499CC6BBE47ED48F50071EFBB9",
        [12345] = "F428CFBDF7181036E012B358C24496C060D38FB4773CAB4F72B80CBDF45173BA",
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
