namespace Markwardt.ZombieSurvival;

public class NpcPanelLayoutTests(Node testScene) : TestClass(testScene)
{
    private static readonly Vector2[] windows = [new(1280f, 720f), new(1920f, 1080f), new(2560f, 1080f), new(1024f, 768f), new(960f, 540f), new(800f, 600f), new(1680f, 720f), new(960f, 720f), new(640f, 360f)];

    private static readonly float[] settings = [1f, 1.25f, 1.5f];

    private static readonly Vector2[] wanted = [new(560f, 300f), new(520f, 290f), new(500f, 290f)];

    private static readonly Vector2 least = new(300f, 150f);

    private static Vector2 LogicalOf(Vector2 window, float setting)
        => UiMetrics.Logical(window, UiMetrics.PixelScale(window, UiMetrics.BaseSize, setting));

    [Test]
    public void EveryPanelFitsInsideTheInterfaceAtEveryWindowAndScale()
    {
        foreach (Vector2 window in windows)
        {
            foreach (float setting in settings)
            {
                Vector2 screen = LogicalOf(window, setting);
                foreach (Vector2 size in wanted)
                {
                    PanelFit fit = NpcPanelLayout.Fit(screen, size, least);
                    Rect2 area = fit.Area;
                    string where = $"{window} {setting} {size}";
                    area.Position.X.ShouldBeGreaterThanOrEqualTo(0f, where);
                    area.Position.Y.ShouldBeGreaterThanOrEqualTo(0f, where);
                    area.End.X.ShouldBeLessThanOrEqualTo(screen.X + 0.01f, where);
                    area.End.Y.ShouldBeLessThanOrEqualTo(screen.Y + 0.01f, where);
                    fit.Scale.ShouldBeInRange(NpcPanelLayout.LeastScale, 1f);
                    fit.Size.X.ShouldBeGreaterThanOrEqualTo(Math.Min(least.X, screen.X - 12f) / fit.Scale - 0.01f, where);
                }
            }
        }
    }

    [Test]
    public void APanelKeepsItsWantedSizeWhereThereIsRoomAndScalesDownOnlyBelowItsLeast()
    {
        PanelFit roomy = NpcPanelLayout.Fit(new Vector2(640f, 360f), new Vector2(560f, 300f), least);
        roomy.Scale.ShouldBe(1f);
        roomy.Size.ShouldBe(new Vector2(560f, 300f));
        roomy.Position.ShouldBe(new Vector2(40f, 30f));
        PanelFit tight = NpcPanelLayout.Fit(new Vector2(427f, 240f), new Vector2(560f, 300f), least);
        tight.Scale.ShouldBe(1f);
        tight.Size.X.ShouldBe(415f);
        tight.Size.Y.ShouldBe(228f);
        PanelFit tiny = NpcPanelLayout.Fit(new Vector2(200f, 120f), new Vector2(560f, 300f), least);
        tiny.Scale.ShouldBeLessThan(1f);
        tiny.Area.End.X.ShouldBeLessThanOrEqualTo(200.01f);
    }

    [Test]
    public void TheBagSitsBesideTheGoodsOnlyWhenThereIsWidthForBoth()
    {
        NpcPanelLayout.Columns(540f).ShouldBeTrue();
        NpcPanelLayout.Columns(NpcPanelLayout.ColumnsFrom).ShouldBeTrue();
        NpcPanelLayout.Columns(399f).ShouldBeFalse();
        foreach (float width in new[] { 430f, 480f, 540f, 600f })
        {
            (float goods, float bag) = NpcPanelLayout.Split(width, 8f);
            (goods + 8f + bag).ShouldBe(width);
            bag.ShouldBeInRange(140f, 190f);
            goods.ShouldBeGreaterThan(bag);
        }
    }

    [Test]
    public void TheConversationBoxScalesAndSitsAtTheBottomInsideTheInterface()
    {
        foreach (Vector2 window in windows)
        {
            foreach (float setting in settings)
            {
                Vector2 screen = LogicalOf(window, setting);
                foreach (Vector2 size in new[] { new Vector2(520f, 150f), new Vector2(420f, 190f), new Vector2(330f, 210f) })
                {
                    float scale = DialogueLayout.BoxScale(screen, size, 6f);
                    scale.ShouldBeInRange(0.5f, 1f);
                    Vector2 shown = size * scale;
                    Vector2 position = DialogueLayout.BoxPosition(screen, shown, 6f);
                    position.X.ShouldBeGreaterThanOrEqualTo(0f, $"{window} {setting} {size}");
                    (position.Y + shown.Y).ShouldBeLessThanOrEqualTo(screen.Y, $"{window} {setting} {size}");
                    if (scale > 0.5f)
                    {
                        (position.X + shown.X).ShouldBeLessThanOrEqualTo(screen.X + 0.01f, $"{window} {setting} {size}");
                        position.Y.ShouldBeGreaterThanOrEqualTo(screen.Y * 0.3f, $"{window} {setting} {size}");
                    }
                }
            }
        }
    }

    [Test]
    public void ALongLineIsSetSmallerInsteadOfBeingCutOff()
    {
        NpcPanelLayout.QuoteStyle(2).ShouldBe((11, 3));
        NpcPanelLayout.QuoteStyle(3).ShouldBe((11, 3));
        NpcPanelLayout.QuoteStyle(4).ShouldBe((9, 4));
    }
}
