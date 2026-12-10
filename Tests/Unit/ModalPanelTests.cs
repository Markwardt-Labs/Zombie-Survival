namespace Markwardt.ZombieSurvival;

public class ModalPanelTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void TallContentScrollsInsteadOfShrinkingThePanel()
    {
        float room = ModalPanel.ScrollRoom(500f, 80f, 240f, 1f);
        room.ShouldBeLessThan(500f);
        (room + 80f).ShouldBeLessThanOrEqualTo(240f);
        ModalPanel.ScrollRoom(100f, 80f, 240f, 1f).ShouldBe(100f);
    }

    [Test]
    public void TheScrollAreaNeverGetsTooSmall()
    {
        ModalPanel.ScrollRoom(500f, 400f, 240f, 1f).ShouldBeGreaterThanOrEqualTo(80f);
    }

    [Test]
    public void PanelsShrinkForWidthOnlyDownToTheMinimum()
    {
        Vector2 screen = new(548f, 240f);
        ModalPanel.FitScale(new Vector2(400f, 100f), screen).ShouldBe(1f);
        ModalPanel.FitScale(new Vector2(592f, 100f), screen).ShouldBeGreaterThanOrEqualTo(ModalPanel.MinimumScale);
        ModalPanel.FitScale(new Vector2(2000f, 100f), screen).ShouldBe(ModalPanel.MinimumScale);
    }

    [Test]
    public void AFractionOfAPixelNeverBringsASidewaysScrollBar()
    {
        Vector2 size = ModalPanel.ScrollSize(new Vector2(340.6667f, 65f), 65f, 386.6f);
        size.X.ShouldBeGreaterThanOrEqualTo(340.6667f);
        size.Y.ShouldBe(65f);
        ModalPanel.ScrollSize(new Vector2(340f, 200f), 90.4f, 386f).ShouldBe(new Vector2(350f, 90f));
    }
}
