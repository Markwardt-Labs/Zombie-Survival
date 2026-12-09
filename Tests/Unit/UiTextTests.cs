namespace Markwardt.ZombieSurvival;

public class UiTextTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] designSizes = [8, 9, 10, 11, 12, 13, 14, 15, 16, 18, 20];

    [Test]
    public void TabPageFontsAreAQuarterSmallerInWholePixelsAndNeverUnderTheMinimum()
    {
        UiText.Page(18).ShouldBe(14);
        UiText.Page(16).ShouldBe(12);
        UiText.Page(14).ShouldBe(11);
        UiText.Page(13).ShouldBe(10);
        UiText.Page(12).ShouldBe(9);
        UiText.Page(11).ShouldBe(8);
        UiText.Page(10).ShouldBe(8);
        foreach (int size in designSizes)
        {
            UiText.Page(size).ShouldBeLessThanOrEqualTo(size);
            UiText.Page(size).ShouldBeGreaterThanOrEqualTo(Math.Min(size, UiText.MinimumFont));
        }
    }

    [Test]
    public void BiggerDesignSizesNeverShrinkBelowSmallerOnes()
    {
        for (int i = 1; i < designSizes.Length; i++)
        {
            UiText.Page(designSizes[i]).ShouldBeGreaterThanOrEqualTo(UiText.Page(designSizes[i - 1]));
        }

        UiText.Page(13).ShouldBeGreaterThan(UiText.Page(10), "a name stays larger than the muted line under it");
        UiText.Page(18).ShouldBeGreaterThan(UiText.Page(13), "a heading stays larger than the rows");
    }

    [Test]
    public void ThePageSizesAreOnlyUsedWhileATabPageIsBuilt()
    {
        UiText.InPage.ShouldBeFalse();
        UiText.Font(13).ShouldBe(13);
        UiText.ButtonHeight(24).ShouldBe(24);
        UiText.ButtonWidth(64).ShouldBe(64);
        using (UiText.Begin())
        {
            UiText.InPage.ShouldBeTrue();
            UiText.Font(13).ShouldBe(10);
            UiText.ButtonHeight(24).ShouldBe(18);
            UiText.ButtonWidth(64).ShouldBe(51);
            using (UiText.Begin())
            {
                UiText.InPage.ShouldBeTrue();
            }

            UiText.InPage.ShouldBeTrue("an inner page does not end the outer one");
        }

        UiText.InPage.ShouldBeFalse();
    }

    [Test]
    public void ButtonsKeepAReadableHeightAndAnAutoWidthStaysAuto()
    {
        using (UiText.Begin())
        {
            UiText.ButtonHeight(10).ShouldBe(UiText.MinimumButton);
            UiText.ButtonHeight(0).ShouldBe(0);
            UiText.ButtonWidth(0).ShouldBe(0);
            foreach (int height in new[] { 20, 22, 24, 26, 28 })
            {
                UiText.ButtonHeight(height).ShouldBeLessThan(height);
                UiText.ButtonHeight(height).ShouldBeGreaterThanOrEqualTo(UiText.MinimumButton);
            }
        }
    }

    [Test]
    public void GapsTightenButSmallOnesAndOverlapsStay()
    {
        UiText.Gap(10).ShouldBe(7);
        UiText.Gap(6).ShouldBe(4);
        UiText.Gap(4).ShouldBe(3);
        UiText.Gap(3).ShouldBe(2);
        UiText.Gap(2).ShouldBe(2);
        UiText.Gap(1).ShouldBe(1);
        UiText.Gap(-1).ShouldBe(-1);
        UiText.Gap(0).ShouldBe(0);
    }

    [Test]
    public void TheBuiltControlsOfAPageUseTheSmallSizes()
    {
        Label outside = UiKit.Label("x", 13);
        outside.GetThemeFontSize("font_size").ShouldBe(Accessibility.FontSize(13, GameSettings.Current.LargeText));
        Label inside;
        Button button;
        using (UiText.Begin())
        {
            inside = UiKit.Label("x", 13);
            button = UiKit.Button("y", () => { }, 64, 24);
        }

        inside.GetThemeFontSize("font_size").ShouldBe(Accessibility.FontSize(10, GameSettings.Current.LargeText));
        button.CustomMinimumSize.ShouldBe(new Vector2(51f, 18f));
        outside.QueueFree();
        inside.QueueFree();
        button.QueueFree();
    }

    [Test]
    public void TighteningLowersTheGapsOfBoxesFlowsAndGrids()
    {
        VBoxContainer box = new();
        box.AddThemeConstantOverride("separation", 10);
        HFlowContainer flow = new();
        flow.AddThemeConstantOverride("h_separation", 6);
        flow.AddThemeConstantOverride("v_separation", 2);
        GridContainer grid = new();
        grid.AddThemeConstantOverride("h_separation", 8);
        box.AddChild(flow);
        box.AddChild(grid);
        UiText.Tighten(box);
        box.GetThemeConstant("separation").ShouldBe(7);
        flow.GetThemeConstant("h_separation").ShouldBe(4);
        flow.GetThemeConstant("v_separation").ShouldBe(2);
        grid.GetThemeConstant("h_separation").ShouldBe(5);
        box.QueueFree();
    }
}
