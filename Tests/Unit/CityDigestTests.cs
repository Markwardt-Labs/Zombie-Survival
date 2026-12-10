namespace Markwardt.ZombieSurvival;

/// <summary>Guards that the generator keeps producing the same city for a seed: the hashes cover every zone, gate, building, room prop, street prop, set piece, container, window, source and encounter plan, so a faster generator that moves a prop or renumbers a container shows here. When generated content is changed on purpose (a new prop, a changed layout) take the new hashes from the CITYDIGEST lines the test prints.</summary>
public class CityDigestTests(Node testScene) : TestClass(testScene)
{
    private static readonly Dictionary<int, string> expected = new()
    {
        [4] = "C67ECF3646E11038E6F258ACD27E0460FE0C604F7BA4FDBB025E5D1D9BD2EFC7",
        [15] = "6C7C5E00AAFAC232ADFEB0057F912EBDFE03D9499CC6BBE47ED48F50071EFBB9",
        [12345] = "A853784AA2E692FB8C2E5D235DEFAA42F83727C1012BD8F9D433C96EC21A8E4A",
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
