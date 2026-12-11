namespace Markwardt.ZombieSurvival;

/// <summary>The wear and dressing that keep large surfaces from reading as one tile: roofs, parapets, the manor grounds, tunnels and the posts of alley gaps.</summary>
public sealed class SurfaceVarietyTests(Node testScene) : TestClass(testScene)
{
    private static readonly float width = 900f;

    private static readonly float height = 400f;

    [Test]
    public void RoofMarksArePlannedFromTheSeedAlone()
    {
        for (int style = 0; style < RoofArt.SurfaceStyles; style++)
        {
            List<RoofMark> marks = RoofSurfacePlan.Surface(77, style, width, height);

            marks.ShouldNotBeEmpty();
            RoofSurfacePlan.Surface(77, style, width, height).ShouldBe(marks);
            RoofSurfacePlan.Surface(78, style, width, height).ShouldNotBe(marks);
            Rect2 area = RoofSurfacePlan.SurfaceOf(width, height);
            marks.ShouldAllBe(m => area.Encloses(m.Rect));
        }
    }

    [Test]
    public void ARoofIsNotTheSameFromOneEndToTheOther()
    {
        for (int style = 0; style < RoofArt.SurfaceStyles; style++)
        {
            List<RoofMark> marks = RoofSurfacePlan.Surface(5, style, width, height);

            string Third(float from) => string.Join(';', marks.Where(m => m.Rect.Position.X >= from && m.Rect.Position.X < from + 192f).Select(m => $"{m.Kind}{m.Rect.Position - new Vector2(from, 0f)}"));
            Third(192f).ShouldNotBe(Third(384f), $"style {style}");
        }
    }

    [Test]
    public void ParapetMarksStayOnTheirStripAndTheTwoDiffer()
    {
        List<RoofMark> back = RoofSurfacePlan.Parapet(9, 0, width, 82f);
        List<RoofMark> front = RoofSurfacePlan.Parapet(9, 1, width, 82f);

        back.ShouldNotBe(front);
        Rect2 strip = new(0f, 82f, width, RoofSurfacePlan.ParapetHeight);
        back.ShouldAllBe(m => strip.Encloses(m.Rect));
        back.Select(m => m.Kind).Distinct().Count().ShouldBeGreaterThan(3);
    }

    [Test]
    public void TheLawnLeavesThePathClearAndThePathHasItsOwnWear()
    {
        Rect2 area = new(0f, 300f, 1200f, 400f);
        Rect2 path = new(560f, 300f, 80f, 400f);

        List<YardMark> lawn = YardDetailPlan.Lawn(3, area, path);

        lawn.ShouldBe(YardDetailPlan.Lawn(3, area, path));
        lawn.ShouldAllBe(m => area.Encloses(m.Rect) && !m.Rect.Intersects(path));
        lawn.Select(m => m.Kind).Distinct().Count().ShouldBeGreaterThan(4);
        YardDetailPlan.Path(3, path).ShouldAllBe(m => m.Kind == YardMarkKind.PathEdge || m.Kind == YardMarkKind.Rut);
        YardDetailPlan.Path(3, path).ShouldNotBeEmpty();
    }

    [Test]
    public void TunnelWearIsOnTheWallOrWithinItsBandOfFloor()
    {
        foreach (AccessType access in new[] { AccessType.Subway, AccessType.Sewer, AccessType.LargeSewer, AccessType.Catacomb })
        {
            List<TunnelMark> wall = TunnelWearPlan.Wall(12, access, 3000f, 216f);

            wall.ShouldBe(TunnelWearPlan.Wall(12, access, 3000f, 216f));
            wall.ShouldAllBe(m => m.Rect.Position.Y >= 70f && m.Rect.End.Y <= 216f);
            wall.ShouldContain(m => m.Kind == TunnelMarkKind.Shade);
        }

        List<TunnelMark> floor = TunnelWearPlan.Floor(12, 3000f, 216f, 252f);
        floor.ShouldNotBeEmpty();
        floor.ShouldAllBe(m => m.Rect.Position.Y >= 216f && m.Rect.End.Y <= 252f);
    }

    [Test]
    public void SubwayLinesDoNotAllWearTheSameBand()
        => Enumerable.Range(1, 30).Select(TunnelWearPlan.Band).Distinct().Count().ShouldBeGreaterThan(3);

    [Test]
    public void TheGroundPicturesAreTooLargeToShowStripes()
    {
        PixelCanvas grass = GroundTiles.Grass(1);
        PixelCanvas gravel = GroundTiles.Gravel(1);

        new Vector2I(grass.Width, grass.Height).ShouldBe(new Vector2I(GroundTiles.GrassWidth, GroundTiles.GrassHeight));
        gravel.Width.ShouldBe(GroundTiles.GravelSize);
        gravel.Height.ShouldBe(GroundTiles.GravelSize);
    }

    [Test]
    public void HedgeBlocksComeInDifferentShapes()
        => Enumerable.Range(0, ManorScenery.HedgeLooks)
            .Select(look => Convert.ToBase64String(ManorScenery.Hedge(ManorPalette.Random(4), look).Image.GetData()))
            .Distinct()
            .Count()
            .ShouldBe(ManorScenery.HedgeLooks);

    [Test]
    public void EveryBarrierEndsAnAlleyGapOnItsOwnPosts()
    {
        List<string> posts = [.. Enum.GetValues<BarrierStyle>().Select(style =>
        {
            PixelCanvas gap = BackdropArt.FenceGapAlley(5, style);
            gap.Get(2, 40).A.ShouldBeGreaterThan(0f, style.ToString());
            gap.Get(77, 40).A.ShouldBeGreaterThan(0f, style.ToString());
            return string.Join(',', Enumerable.Range(0, gap.Height).Select(y => gap.Get(1, y).ToRgba32()));
        })];

        posts.Distinct().Count().ShouldBe(posts.Count);
    }
}
