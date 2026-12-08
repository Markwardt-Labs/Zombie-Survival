namespace Markwardt.ZombieSurvival;

public class UiMetricsTests(Node testScene) : TestClass(testScene)
{
    private static readonly Vector2 baseSize = new(640f, 360f);

    [Test]
    public void TheStretchIsTheSmallerAxisRatio()
    {
        UiMetrics.Stretch(new Vector2(1280f, 720f), baseSize).ShouldBe(2f);
        UiMetrics.Stretch(new Vector2(960f, 540f), baseSize).ShouldBe(1.5f);
        UiMetrics.Stretch(new Vector2(2560f, 1080f), baseSize).ShouldBe(3f);
        UiMetrics.Stretch(new Vector2(1000f, 1000f), baseSize).ShouldBe(1.5625f);
        UiMetrics.Stretch(new Vector2(400f, 300f), baseSize).ShouldBe(0.625f);
        UiMetrics.Stretch(new Vector2(800f, 600f), Vector2.Zero).ShouldBe(1f);
    }

    [Test]
    public void AtTheDefaultWindowTheInterfaceIsExactlyTheBaseCanvas()
    {
        Vector2 window = new(1280f, 720f);
        float pixels = UiMetrics.PixelScale(window, baseSize, 1f);
        pixels.ShouldBe(2f);
        UiMetrics.LayerScale(pixels, UiMetrics.Stretch(window, baseSize)).ShouldBe(1f);
        UiMetrics.Logical(window, pixels).ShouldBe(baseSize);
    }

    [Test]
    public void AnInterfaceUnitIsTheSameNumberOfPixelsAtEveryWindowLargeEnough()
    {
        foreach (Vector2 window in new[] { new Vector2(1280f, 720f), new Vector2(1600f, 900f), new Vector2(1920f, 1080f), new Vector2(2560f, 1440f), new Vector2(2560f, 1080f), new Vector2(3840f, 2160f), new Vector2(1280f, 1280f) })
        {
            UiMetrics.PixelScale(window, baseSize, 1f).ShouldBe(2f);
            UiMetrics.PixelScale(window, baseSize, 1.25f).ShouldBe(2.5f);
            UiMetrics.PixelScale(window, baseSize, 1.5f).ShouldBe(3f);
        }
    }

    [Test]
    public void ASmallWindowLowersTheScaleSoTheBaseCanvasStillFits()
    {
        Vector2 window = new(960f, 540f);
        float pixels = UiMetrics.PixelScale(window, baseSize, 1f);
        pixels.ShouldBe(1.5f);
        UiMetrics.Logical(window, pixels).ShouldBe(baseSize);
        Vector2 tiny = new(400f, 300f);
        float small = UiMetrics.PixelScale(tiny, baseSize, 1f);
        small.ShouldBe(0.625f);
        UiMetrics.Logical(tiny, small).X.ShouldBeGreaterThanOrEqualTo(640f);
        UiMetrics.Logical(tiny, small).Y.ShouldBeGreaterThanOrEqualTo(360f);
        Vector2 tall = new(1000f, 1000f);
        UiMetrics.Logical(tall, UiMetrics.PixelScale(tall, baseSize, 1f)).X.ShouldBe(640f, 0.01f);
    }

    [Test]
    public void ABiggerSettingMakesTheInterfaceUnitsBiggerAndTheViewSmaller()
    {
        Vector2 window = new(1280f, 720f);
        UiMetrics.Logical(window, UiMetrics.PixelScale(window, baseSize, 1.25f)).ShouldBe(new Vector2(512f, 288f));
        UiMetrics.Logical(window, UiMetrics.PixelScale(window, baseSize, 1.5f)).X.ShouldBe(1280f / 3f, 0.01f);
        Vector2 small = new(960f, 540f);
        UiMetrics.PixelScale(small, baseSize, 1.5f).ShouldBe(2.25f);
    }

    [Test]
    public void TheInterfaceCoversTheWholeWindowIncludingTheBars()
    {
        Vector2 window = new(2560f, 1080f);
        float pixels = UiMetrics.PixelScale(window, baseSize, 1f);
        Vector2 logical = UiMetrics.Logical(window, pixels);
        logical.ShouldBe(new Vector2(1280f, 540f));
        logical.X.ShouldBeGreaterThan(640f);
        UiMetrics.LayerScale(pixels, UiMetrics.Stretch(window, baseSize)).ShouldBe(2f / 3f, 0.0001f);
    }

    [Test]
    public void ThePictureIsTheCentredBaseCanvasOfTheView()
    {
        Vector2 window = new(2560f, 1080f);
        float stretch = UiMetrics.Stretch(window, baseSize);
        Vector2 visible = UiMetrics.Visible(window, stretch);
        visible.X.ShouldBe(2560f / 3f, 0.01f);
        visible.Y.ShouldBe(360f, 0.01f);
        Rect2 picture = UiMetrics.Picture(visible, baseSize);
        picture.Size.ShouldBe(baseSize);
        picture.Position.X.ShouldBe((visible.X - 640f) / 2f, 0.01f);
        picture.Position.Y.ShouldBe(0f);
        Rect2 inInterface = UiMetrics.PictureLogical(window, baseSize, 2f);
        inInterface.Size.ShouldBe(new Vector2(960f, 540f));
        inInterface.Position.X.ShouldBe(160f, 0.01f);
        UiMetrics.Picture(new Vector2(640f, 360f), baseSize).ShouldBe(new Rect2(0f, 0f, 640f, 360f));
    }

    [Test]
    public void DocksHugTheEdgesOfAnyParentSize()
    {
        Vector2 parent = new(1280f, 540f);
        UiMetrics.DockOffset(parent, baseSize, DockAlign.Start, DockAlign.Start).ShouldBe(Vector2.Zero);
        UiMetrics.DockOffset(parent, baseSize, DockAlign.End, DockAlign.Start).ShouldBe(new Vector2(640f, 0f));
        UiMetrics.DockOffset(parent, baseSize, DockAlign.Center, DockAlign.End).ShouldBe(new Vector2(320f, 180f));
        UiMetrics.DockOffset(baseSize, baseSize, DockAlign.End, DockAlign.End).ShouldBe(Vector2.Zero);
        UiMetrics.DockOffset(new Vector2(512f, 288f), baseSize, DockAlign.End, DockAlign.End).ShouldBe(new Vector2(-128f, -72f));
    }

    [Test]
    public void PanelsAreFitToTheLogicalInterfaceSize()
    {
        Vector2 logical = new(512f, 288f);
        ModalPanel.FitScale(new Vector2(300f, 200f), logical).ShouldBe(1f);
        ModalPanel.FitScale(new Vector2(500f, 450f), logical).ShouldBe(ModalPanel.MinimumScale);
        ModalPanel.FitScale(new Vector2(500f, 450f), baseSize).ShouldBeGreaterThan(0.75f);
    }

    [Test]
    public void ABlockShrinksOnlyWhenTheParentIsSmallerThanTheDesign()
    {
        UiMetrics.FitScale(baseSize, baseSize).ShouldBe(1f);
        UiMetrics.FitScale(new Vector2(1280f, 540f), baseSize).ShouldBe(1f);
        UiMetrics.FitScale(new Vector2(512f, 288f), baseSize).ShouldBe(0.8f);
        UiMetrics.FitScale(new Vector2(1024f / 2.4f, 768f / 2.4f), baseSize).ShouldBe((1024f / 2.4f) / 640f, 0.0001f);
        UiMetrics.FitScale(Vector2.Zero, baseSize).ShouldBe(1f);
        float shrunk = UiMetrics.FitScale(new Vector2(426f, 240f), baseSize);
        (baseSize * shrunk).X.ShouldBeLessThanOrEqualTo(426f);
        (baseSize * shrunk).Y.ShouldBeLessThanOrEqualTo(240f);
    }

    [Test]
    public void AShrunkBlockIsCentredByItsDrawnSize()
    {
        Vector2 parent = new(426f, 240f);
        float scale = UiMetrics.FitScale(parent, baseSize);
        Vector2 offset = UiMetrics.DockOffset(parent, baseSize * scale, DockAlign.Center, DockAlign.Center);
        (offset + (baseSize * scale / 2f)).X.ShouldBe(parent.X / 2f, 1f);
        (offset + (baseSize * scale / 2f)).Y.ShouldBe(parent.Y / 2f, 1f);
    }

    [Test]
    public void TheCharacterEditorPicksItsLayoutFromTheRoomItHas()
    {
        CharacterEditor.LayoutFor(1000f).ShouldBe((false, false));
        CharacterEditor.LayoutFor(560f).ShouldBe((true, false));
        CharacterEditor.LayoutFor(432f).ShouldBe((true, true));
        CharacterEditor.LayoutFor(ModalPanel.ContentRoom(new Vector2(640f, 360f))).Compact.ShouldBeTrue();
        CharacterEditor.LayoutFor(ModalPanel.ContentRoom(new Vector2(1280f, 540f))).ShouldBe((false, false));
    }
}
