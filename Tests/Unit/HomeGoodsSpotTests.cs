namespace Markwardt.ZombieSurvival;

public class HomeGoodsSpotTests(Node testScene) : TestClass(testScene)
{
    private static Image Solid(int width, int height)
    {
        Image image = Image.CreateEmpty(width, height, false, Image.Format.Rgba8);
        image.Fill(Colors.White);
        return image;
    }

    [Test]
    public void GoodsGoUpOnAShelfOnlyWhenTheGroundIsCovered()
    {
        Image goods = Solid(10, 20);
        HomeGoodsSpot.Place([0, 30], _ => new HomeGoodsSpot(200, 50, 20), goods, 80).ShouldBe((80, 0));
        HomeGoodsSpot Cluttered(int lift)
        {
            HomeGoodsSpot spot = new(200, 80 - lift, 20);
            spot.Block(new Rect2I(0, 70, 200, 30), HomeGoodsSpot.Hidden);
            return spot;
        }

        HomeGoodsSpot.Place([0, 30], Cluttered, goods, 80).ShouldBe((80, 30));
    }

    [Test]
    public void AClearFrontKeepsThePreferredSpot()
        => new HomeGoodsSpot(200, 50, 20).Find(Solid(10, 20), 80).ShouldBe(80);

    [Test]
    public void TheGoodsStepAsideFromWhatStandsInFrontAndStayWhereTheFrontIsAllCovered()
    {
        HomeGoodsSpot spot = new(200, 50, 20);
        spot.Block(Solid(30, 40), new Vector2I(70, 40), false, HomeGoodsSpot.Hidden);
        spot.Find(Solid(10, 20), 82).ShouldBe(100);

        HomeGoodsSpot crowded = new(40, 0, 20);
        crowded.Block(new Rect2I(0, 0, 40, 20), HomeGoodsSpot.Hidden);
        crowded.Find(Solid(10, 20), 5).ShouldBe(5);
    }

    [Test]
    public void OnlyTheBandOfTheGoodsCountsAndClearPixelsDoNotHide()
    {
        HomeGoodsSpot spot = new(200, 50, 20);
        spot.Block(new Rect2I(0, 0, 200, 50), HomeGoodsSpot.Hidden);
        Image clear = Image.CreateEmpty(200, 20, false, Image.Format.Rgba8);
        spot.Block(clear, new Vector2I(0, 50), false, HomeGoodsSpot.Doorway);
        spot.Find(Solid(10, 20), 60).ShouldBe(60);
    }

    [Test]
    public void AFrontTooNarrowForTheGoodsStillGivesASpotOnIt()
        => new HomeGoodsSpot(8, 0, 20).Find(Solid(10, 20), 4).ShouldBe(0);
}
