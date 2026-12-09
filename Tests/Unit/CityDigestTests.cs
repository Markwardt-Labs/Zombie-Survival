namespace Markwardt.ZombieSurvival;

/// <summary>Guards that the generator keeps producing the same city for a seed: the hashes cover every zone, gate, building, room prop, street prop, set piece, container, window, source and encounter plan, so a faster generator that moves a prop or renumbers a container shows here. When generated content is changed on purpose (a new prop, a changed layout) take the new hashes from the CITYDIGEST lines the test prints.</summary>
public class CityDigestTests(Node testScene) : TestClass(testScene)
{
    private static readonly Dictionary<int, string> expected = new()
    {
        [4] = "F2983CDEC1768F57B3F56EDC391F2905E7DA1094AE88BE50446C14DF8D391DD0",
        [15] = "7CD01395914FA586811E8E6AA7A93378712C1268CEE0DCC1746095AFAD776601",
        [12345] = "300DFAD450935E018DE21817A81020B1BD3F9D28C64A0C79A47E7CC58B17EE9D",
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
