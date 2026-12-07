namespace Markwardt.ZombieSurvival;

public class StreetChunkingTests(Node testScene) : TestClass(testScene)
{
    private static readonly float width = CityMap.StreetWidth;

    [Test]
    public void ChunksCoverTheWholeStreetWithoutGaps()
    {
        int count = StreetChunking.Count(width);
        (float firstStart, _) = StreetChunking.Span(0, width);
        (_, float lastEnd) = StreetChunking.Span(count - 1, width);
        firstStart.ShouldBe(0f);
        lastEnd.ShouldBe(width);
        for (int i = 1; i < count; i++)
        {
            StreetChunking.Span(i, width).Start.ShouldBe(StreetChunking.Span(i - 1, width).End);
        }

        StreetChunking.IndexOf(-50f, width).ShouldBe(0);
        StreetChunking.IndexOf(width + 50f, width).ShouldBe(count - 1);
        StreetChunking.IndexOf(StreetChunking.Size, width).ShouldBe(1);
    }

    [Test]
    public void ChunksAreLoadedAheadOnBothSidesOfThePlayer()
    {
        float x = 3000f;
        (int first, int last) = StreetChunking.Wanted(x, width);
        StreetChunking.Span(first, width).Start.ShouldBeLessThanOrEqualTo(x - StreetChunking.ScreenHalf - StreetChunking.Ahead);
        StreetChunking.Span(last, width).End.ShouldBeGreaterThanOrEqualTo(x + StreetChunking.ScreenHalf + StreetChunking.Ahead);
        (last - first + 1).ShouldBeLessThan(StreetChunking.Count(width));
        first.ShouldBeLessThan(StreetChunking.IndexOf(x, width));
        last.ShouldBeGreaterThan(StreetChunking.IndexOf(x, width));
    }

    [Test]
    public void TheWindowStaysInsideTheStreetAndKeepsAMargin()
    {
        foreach (float x in new[] { 0f, 100f, 3000f, width - 100f, width })
        {
            (int first, int last) = StreetChunking.Wanted(x, width);
            (int keepFirst, int keepLast) = StreetChunking.Kept(x, width);
            first.ShouldBeGreaterThanOrEqualTo(0);
            last.ShouldBeLessThan(StreetChunking.Count(width));
            keepFirst.ShouldBeLessThanOrEqualTo(first);
            keepLast.ShouldBeGreaterThanOrEqualTo(last);
            keepFirst.ShouldBeGreaterThanOrEqualTo(0);
            keepLast.ShouldBeLessThan(StreetChunking.Count(width));
        }
    }
}
