namespace Markwardt.ZombieSurvival;

public class NameTagArtTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void TextIsUpperCaseFittedAndNeverEmpty()
    {
        NameTagArt.TextOf("Maria").ShouldBe("MARIA");
        NameTagArt.TextOf("A very long player name").Length.ShouldBeLessThanOrEqualTo(NameTagArt.MaxLetters);
        NameTagArt.TextOf("   ").ShouldBe("-");
        NameTagArt.TextOf("中文").ShouldBe("-");
    }

    [Test]
    public void AccentIsStablePerNameAndPlatesAreWideEnoughForTheirText()
    {
        NameTagArt.AccentOf("Maria").ShouldBe(NameTagArt.AccentOf("Maria"));
        Enumerable.Range(0, 40).Select(i => NameTagArt.AccentOf($"Player{i}")).Distinct().Count().ShouldBeGreaterThan(2);
        foreach (string name in new[] { "Q", "Maria", "Longname Max" })
        {
            PixelCanvas plate = NameTagArt.Paint(name);
            (plate.Width, plate.Height).ShouldBe((NameTagArt.Width(name), NameTagArt.Height));
            plate.Width.ShouldBeGreaterThanOrEqualTo(PixelFont.Measure(NameTagArt.TextOf(name)) + 6);
        }
    }

    [Test]
    public void PlatesAreCachedPerName()
    {
        Texture2D a = ArtLibrary.NameTag("Maria");
        ArtLibrary.NameTag("Maria").ShouldBeSameAs(a);
        ArtLibrary.NameTag("Max").ShouldNotBeSameAs(a);
    }
}
