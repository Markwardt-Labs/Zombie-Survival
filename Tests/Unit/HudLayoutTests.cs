namespace Markwardt.ZombieSurvival;

public class HudLayoutTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void AnEmptyColumnPutsTheCompassUnderTheToolbar()
    {
        (float partyY, float compassY) = HudLayout.RightColumn(0f, 0f);
        partyY.ShouldBe(HudLayout.Top);
        compassY.ShouldBe(HudLayout.CompassTop);
    }

    [Test]
    public void EachBlockSitsUnderTheOneAbove()
    {
        (float partyY, float compassY) = HudLayout.RightColumn(30f, 40f);
        partyY.ShouldBe(HudLayout.Top + 30f + HudLayout.Gap);
        compassY.ShouldBe(partyY + 40f + HudLayout.Gap);
        (float onlyParty, float compassAfterParty) = HudLayout.RightColumn(0f, 40f);
        onlyParty.ShouldBe(HudLayout.Top);
        compassAfterParty.ShouldBe(HudLayout.Top + 40f + HudLayout.Gap);
    }

    [Test]
    public void TheCompassNeverCoversTheBlocksAboveHowManyPeopleThereAre()
    {
        for (int others = 0; others <= 3; others++)
        {
            for (int party = 0; party <= 4; party++)
            {
                float roster = others * 18f;
                float partyHeight = party * 18f;
                (float partyY, float compassY) = HudLayout.RightColumn(roster, partyHeight);
                compassY.ShouldBeGreaterThanOrEqualTo(HudLayout.Top + roster + partyHeight);
                partyY.ShouldBeGreaterThanOrEqualTo(HudLayout.Top + roster);
            }
        }
    }

    [Test]
    public void TheMarkerStaysInsideThePictureWhateverTheWindowShows()
    {
        Rect2 picture = ActionMarkerLayout.ViewOf(new Vector2(1000f, 180f), CameraRules.ViewSize, Vector2.One);
        picture.Size.ShouldBe(CameraRules.ViewSize);
        Vector2 size = new(40f, 16f);
        foreach (float x in new[] { 600f, 700f, 1000f, 1300f, 1400f })
        {
            Vector2 spot = ActionMarkerLayout.Place(new ActionAnchor(new Vector2(x, 250f), 40f), size, picture);
            spot.X.ShouldBeGreaterThanOrEqualTo(picture.Position.X + (size.X / 2f));
            spot.X.ShouldBeLessThanOrEqualTo(picture.End.X - (size.X / 2f));
        }
    }
}
