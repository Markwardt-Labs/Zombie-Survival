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

    [Test]
    public void TheScreenIsInsideTheWantedStretch()
    {
        foreach (float x in new[] { 0f, 100f, 3000f, 3300f, width - 100f, width })
        {
            (int first, int last) = StreetChunking.Wanted(x, width);
            (int visibleFirst, int visibleLast) = StreetChunking.Visible(x, width);
            visibleFirst.ShouldBeGreaterThanOrEqualTo(first);
            visibleLast.ShouldBeLessThanOrEqualTo(last);
            (visibleLast - visibleFirst + 1).ShouldBeLessThanOrEqualTo(3);
            StreetChunking.Span(visibleFirst, width).Start.ShouldBeLessThanOrEqualTo(Math.Max(0f, x - StreetChunking.ScreenHalf));
            StreetChunking.Span(visibleLast, width).End.ShouldBeGreaterThanOrEqualTo(Math.Min(width, x + StreetChunking.ScreenHalf));
        }
    }

    [Test]
    public void MissingChunksComeNearestFirstAndSkipTheLoadedOnes()
    {
        float x = 6000f;
        int focus = StreetChunking.IndexOf(x, width);
        List<int> all = StreetChunking.Missing(x, width, _ => false);
        (int first, int last) = StreetChunking.Wanted(x, width);
        all.Count.ShouldBe(last - first + 1);
        all.Select(i => Math.Abs(i - focus)).ShouldBe(all.Select(i => Math.Abs(i - focus)).Order());
        List<int> some = StreetChunking.Missing(x, width, i => i == focus);
        some.ShouldNotContain(focus);
        some.Count.ShouldBe(all.Count - 1);
        StreetChunking.Missing(x, width, _ => true).ShouldBeEmpty();
    }

    [Test]
    public void ChunksOnScreenAreAlwaysBuiltAndTheRestWaitForTime()
    {
        StreetChunking.ShouldBuild(true, 5, false).ShouldBeTrue();
        StreetChunking.ShouldBuild(false, 1, true).ShouldBeTrue();
        StreetChunking.ShouldBuild(false, 1, false).ShouldBeFalse();
        StreetChunking.ShouldBuild(false, 0, false).ShouldBeTrue();
    }

    [Test]
    public void TheChunkBeyondTheWantedStretchFollowsTheHeading()
    {
        float x = width / 2f;
        (int first, int last) = StreetChunking.Wanted(x, width);
        StreetChunking.Beyond(x, width, 1f).ShouldBe(last + 1);
        StreetChunking.Beyond(x, width, -1f).ShouldBe(first - 1);
        StreetChunking.Beyond(width, width, 1f).ShouldBe(-1);
        StreetChunking.Beyond(0f, width, -1f).ShouldBe(-1);
    }
}
