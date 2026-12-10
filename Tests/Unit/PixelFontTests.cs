namespace Markwardt.ZombieSurvival;

public sealed class PixelFontTests(Node testScene) : TestClass(testScene)
{
    private static readonly string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    [Test]
    public void EveryLetterAndDigitHasItsOwnShapeOfOneHeight()
    {
        Dictionary<string, char> seen = [];
        foreach (char c in alphabet)
        {
            string[] rows = PixelFont.Rows(c).ShouldNotBeNull($"{c}");
            rows.Length.ShouldBe(PixelFont.Height, $"{c}");
            rows.ShouldAllBe(row => row.Length == PixelFont.GlyphWidth(c), $"{c}");
            // O and zero are one shape.
            if (c != '0')
            {
                seen.TryAdd(string.Join('/', rows), c).ShouldBeTrue($"{c} looks like {seen.GetValueOrDefault(string.Join('/', rows))}");
            }
        }

        // Three pixels are too few for these: N then reads as a doorway and M as an H.
        PixelFont.GlyphWidth('N').ShouldBeGreaterThan(3);
        PixelFont.GlyphWidth('M').ShouldBeGreaterThan(PixelFont.GlyphWidth('N'));
        PixelFont.Measure("MAN").ShouldBe(PixelFont.GlyphWidth('M') + PixelFont.GlyphWidth('A') + PixelFont.GlyphWidth('N') + 2);
    }

    [Test]
    public void NoSignOfAnyBuildingIsCutInTheMiddleOfAWord()
    {
        int before = FacadeNames.Clipped;
        foreach (BuildingKind kind in Enum.GetValues<BuildingKind>())
        {
            Vector2I range = FacadePainter.WidthRange(kind);
            foreach (District district in Enum.GetValues<District>())
            {
                for (int seed = 0; seed < 3; seed++)
                {
                    int width = range.X + ((range.Y - range.X) * seed / 2);
                    FacadePainter.Compose(new FacadeSpec { Kind = kind, Seed = (seed * 131) + (int)district, Width = width, District = district });
                    FacadeNames.Clipped.ShouldBe(before, $"{kind} {district} {seed}");
                }
            }
        }
    }

    [Test]
    public void PaintedWordsStayOnTheirBoards()
    {
        // Fixed words and the width of the board each is painted on.
        (string Text, int Width)[] boards = [("NO VACANCY", 42), ("EMERGENCY", 96), ("ON AIR", 24), ("MOTEL", 44), ("PARK RD", 30), ("PINE LN", 30), ("CITY HALL", 68), ("MARKET ST", 72), ("UNION SQ", 72)];
        foreach ((string text, int width) in boards)
        {
            PixelFont.Measure(text).ShouldBeLessThanOrEqualTo(width, text);
        }
    }
}
