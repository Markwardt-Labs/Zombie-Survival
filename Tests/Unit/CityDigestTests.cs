namespace Markwardt.ZombieSurvival;

/// <summary>Guards that the generator keeps producing the same city for a seed: the hashes cover every zone, gate, building, room prop, street prop, set piece, container, window, source and encounter plan, so a faster generator that moves a prop or renumbers a container shows here. When generated content is changed on purpose (a new prop, a changed layout) take the new hashes from the CITYDIGEST lines the test prints.</summary>
public class CityDigestTests(Node testScene) : TestClass(testScene)
{
    private static readonly Dictionary<int, string> expected = new()
    {
        [4] = "F1A247E3095865A6304142B7DE1C715FA119EB2CEE378B747C29FF8E6447C3D2",
        [15] = "8C23233195BDB41B0DB3D75C3AFD942C88F17BC7531C23344EFB0ED2DBE17218",
        [12345] = "1D7DA3BF5DB7FBC65A86A010FA220EF54732D60C1F9DBE41079D9D08E35681C8",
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
